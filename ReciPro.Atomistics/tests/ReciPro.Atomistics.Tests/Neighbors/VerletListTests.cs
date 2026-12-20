using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Neighbors;

/// <summary>261216Cl 追加 (M2a): Verlet の近接リスト (固定セル)。リストでの LJ の評価が全対の評価と一致すること (作った直後・再使用中・作り直した直後)、
/// 作り直しの条件 (誤差の項・いまの座標の a・基準を進めない)、I6-D の反例、周期境界の通過と格子ベクトルの並進、試行の Prepare/Commit/Discard、入力の検査。
/// 境界の具体値は codex2 I8-P §6、試行と所有の試験は I8-D §7 の案</summary>
public class VerletListTests
{
    static readonly LennardJonesTS Ar = new(LennardJonesScale.Argon);
    static readonly LennardJonesTS Reduced = new(new LennardJonesScale(1, 1, 1)); // r_c = 2.5 Å

    /// <summary>静的 FCC の a₀ (Å) と既定の skin 0.3σ (Å)</summary>
    const double A0 = 5.276399659024653;
    static readonly double ArSkin = 0.3 * LennardJonesScale.Argon.SigmaA;

    /// <summary>I5-P の反例 ② (RoundingImageTests と同じ)</summary>
    const double A = 2097156.0825829045, K = 2097152;

    /// <summary>原子の折り返した直交座標と、試験の側で移動量を測るための整数像 (連続の位置 = r + H·I。リストには渡さない)</summary>
    sealed class Atoms(int n)
    {
        public readonly double[] X = new double[n], Y = new double[n], Z = new double[n];
        public readonly int[] Ix = new int[n], Iy = new int[n], Iz = new int[n];
        public int Count => X.Length;

        public static Atoms From(IReadOnlyList<Vec3d> positions)
        {
            var atoms = new Atoms(positions.Count);
            for (var i = 0; i < positions.Count; i++) (atoms.X[i], atoms.Y[i], atoms.Z[i]) = positions[i];
            return atoms;
        }

        public Atoms Copy()
        {
            var copy = new Atoms(Count);
            X.CopyTo(copy.X); Y.CopyTo(copy.Y); Z.CopyTo(copy.Z);
            Ix.CopyTo(copy.Ix); Iy.CopyTo(copy.Iy); Iz.CopyTo(copy.Iz);
            return copy;
        }

        public ForceInput Input(Cell cell) => new(cell, X, Y, Z);

        /// <summary>立方のセル (一辺 length) で原子 i を d だけ動かし、[0, length) へ折り返して整数像を更新する</summary>
        public void MoveAndWrap(int i, Vec3d d, double length)
        {
            (X[i], Ix[i]) = Wrap(X[i] + d.X, Ix[i]);
            (Y[i], Iy[i]) = Wrap(Y[i] + d.Y, Iy[i]);
            (Z[i], Iz[i]) = Wrap(Z[i] + d.Z, Iz[i]);
            (double, int) Wrap(double x, int image) => x < 0 ? (x + length, image - 1) : x >= length ? (x - length, image + 1) : (x, image);
        }

        /// <summary>立方のセルでの連続の位置</summary>
        public Vec3d Continuous(int i, double length) => new(X[i] + length * Ix[i], Y[i] + length * Iy[i], Z[i] + length * Iz[i]);
    }

    static (ForceResult Result, double[] F) Evaluate(LennardJonesTS lj, in ForceInput input, in NeighborView view, double fill = 0)
    {
        var n = input.X.Length;
        var f = Enumerable.Repeat(fill, 3 * n).ToArray();
        var result = lj.Evaluate(input, view, new ForceOutput(f.AsSpan(0, n), f.AsSpan(n, n), f.AsSpan(2 * n, n)));
        return (result, f);
    }

    /// <summary>近接情報での評価が全対の評価と丸めの範囲で一致する (数えた対の数は同じ)。返り値は全対の結果</summary>
    static ForceResult AssertSameAsAllPairs(LennardJonesTS lj, in ForceInput input, in NeighborView view, string what)
    {
        var (all, fAll) = Evaluate(lj, input, NeighborView.AllPairs);
        var (list, fList) = Evaluate(lj, input, view);
        Assert.Equal(all.PairsWithinCutoff, list.PairsWithinCutoff);
        Near.Absolute(all.PotentialEv, list.PotentialEv, 1e-12 * Math.Max(1, Math.Abs(all.PotentialEv)), what + " U");
        Near.Absolute(all.VirialEv!.Value, list.VirialEv!.Value, 1e-12 * Math.Max(1, Math.Abs(all.VirialEv.Value)), what + " W");
        var scale = Math.Max(1, fAll.Select(Math.Abs).DefaultIfEmpty(0).Max()); // 原子数 0 も比べる
        for (var k = 0; k < fAll.Length; k++) Near.Absolute(fAll[k], fList[k], 1e-12 * scale, $"{what} F[{k}]");
        return all;
    }

    static List<(int, int)> PairsOf(in NeighborView view)
    {
        var pairs = new List<(int, int)>();
        for (var k = 0; k < view.First.Length; k++) pairs.Add((view.First[k], view.Second[k]));
        return pairs;
    }

    /// <summary>一般の最小像の探索 (Cell.NearestImage、別の経路) で距離が radius 未満の対</summary>
    static List<(int, int)> PairsWithin(Cell cell, Atoms atoms, double radius)
    {
        var pairs = new List<(int, int)>();
        for (var i = 0; i < atoms.Count; i++)
            for (var j = i + 1; j < atoms.Count; j++)
            {
                var ds = cell.InverseH * new Vec3d(atoms.X[i] - atoms.X[j], atoms.Y[i] - atoms.Y[j], atoms.Z[i] - atoms.Z[j]);
                if (cell.NearestImage(ds).DisplacementA.LengthSquared < radius * radius) pairs.Add((i, j));
            }
        return pairs;
    }

    static (Cell Cell, Atoms Atoms) ArFcc()
    {
        var fcc = FccLattice.Build(A0, 5, 5, 5);
        return (fcc.Cell, Atoms.From(fcc.PositionsA));
    }

    [Fact] // 261216Cl 追加
    public void ConstructorRejectsBadRadii()
    {
        foreach (var cutoff in new[] { 0, -1, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(cutoff, 1));
        foreach (var skin in new[] { 0, -1, double.NaN, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(2.5, skin));
        Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(2.5, 1e-17)); // r_c + skin = r_c
        Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(1e200, 1)); // 1e200 + 1 = 1e200 で、和の検査で拒む
        Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(1e200, 1e200)); // 和は増えるが r_list² が桁あふれ (I9-D D05)
        var list = new VerletList(Ar.CutoffA, ArSkin);
        Assert.Equal(9.534, list.ListRadiusA, 12);
        Assert.False(list.HasList);
        Assert.Equal(0, list.PairCount);
    }

    /// <summary>静的 FCC 500: 作った直後の候補は一般の最小像で数えた r &lt; r_list の 21,500 対と同じ集合 (辞書順)、LJ は 19,500 対で全対と一致、すぐ再使用できる</summary>
    [Fact] // 261216Cl 追加
    public void BuildMatchesAllPairs()
    {
        var (cell, atoms) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        Assert.True(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 0);
        Assert.True(list.PreparedRebuild);
        Assert.False(list.HasList); // 確定はまだ
        Assert.Equal(NeighborMode.Pairs, view.Mode);
        Assert.Equal(Ar.CutoffA, view.GuaranteedRadiusA);
        Assert.Equal(500, view.AtomCount);
        var pairs = PairsOf(view);
        Assert.Equal(21_500, pairs.Count);
        Assert.Equal(PairsWithin(cell, atoms, list.ListRadiusA), pairs);
        Assert.Equal(19_500, AssertSameAsAllPairs(Ar, atoms.Input(cell), view, "static FCC").PairsWithinCutoff);
        list.Commit();
        Assert.False(list.PreparedRebuild);
        Assert.True(list.HasList);
        Assert.Equal(1, list.Generation);
        Assert.Equal(0, list.BuiltAtStep);
        Assert.Equal(21_500, list.PairCount);
        Assert.False(list.NeedsRebuild(atoms.Input(cell))); // 作った直後は再使用できる (I8-D §4.2)
    }

    /// <summary>乱数の歩みで、毎歩リストでの評価が全対と一致し、作り直しの判定が作ってからの移動量 (連続の位置で測る) と合う</summary>
    [Fact] // 261216Cl 追加
    public void ReusedListAgreesWithAllPairsAlongARandomWalk()
    {
        var (cell, atoms) = ArFcc();
        var length = cell.H.M00;
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var random = new Random(261216);
        var origin = new Vec3d[atoms.Count];
        int rebuilds = 0, reuses = 0, crossings = 0;
        for (var step = 0; step < 60; step++)
        {
            if (step > 0)
                for (var i = 0; i < atoms.Count; i++)
                {
                    var before = (atoms.Ix[i], atoms.Iy[i], atoms.Iz[i]);
                    atoms.MoveAndWrap(i, 0.06 * new Vec3d(2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1, 2 * random.NextDouble() - 1), length);
                    if (before != (atoms.Ix[i], atoms.Iy[i], atoms.Iz[i])) crossings++;
                }
            var view = list.Prepare(atoms.Input(cell), step);
            AssertSameAsAllPairs(Ar, atoms.Input(cell), view, $"step {step}");
            var rebuilt = list.PreparedRebuild;
            if (step > 0)
            {
                var moved = 0.0;
                for (var i = 0; i < atoms.Count; i++) moved = Math.Max(moved, (atoms.Continuous(i, length) - origin[i]).Length);
                if (Math.Abs(2 * moved - ArSkin) > 1e-9) Assert.True(rebuilt == (2 * moved > ArSkin), $"step {step}: rebuilt {rebuilt}, 2 max δ = {2 * moved}");
                if (rebuilt) rebuilds++; else reuses++;
            }
            list.Commit();
            if (rebuilt)
                for (var i = 0; i < atoms.Count; i++) origin[i] = atoms.Continuous(i, length);
        }
        Assert.True(rebuilds >= 2 && reuses >= 20 && crossings > 0, $"rebuilds {rebuilds}, reuses {reuses}, crossings {crossings}");
    }

    /// <summary>作り直しの境界 (codex2 I8-P §6.1、一辺 12 Å、r_c = 2.5・skin = 0.3)。基準の距離はちょうど r_list で一覧の外。両端を d ずつ近づける。
    /// 0.149999999995 と 0.1499999999957 は再使用、0.1499999999958 以上は作り直し、0.2 は有効な対が 1 つ。閾値は d* ≈ 0.14999999999577573 (I9 のワークフローの二分法) で、入れ子になっている:
    /// すぐ上の 0.1499999999958 は 8u·m・Δ・E_b・E_t・余裕のどれを落としても再使用に変わり、すぐ下の 0.1499999999957 は E_t を r_list で作ると作り直しに変わる。
    /// 判定の規約を固定する試験 (d ≤ 0.149999999996 では全対でも対は 0 で、力の誤りは見ない。それは <see cref="ErrorTermsPreventAMissedPair"/>)。
    /// 式の係数を変えたら値を作り直す (演算の順の違いでは d* は 10⁻¹⁵ ほどしか動かない)</summary>
    [Theory] // 261216Cl 追加
    [InlineData(0.149999999995, false)]
    [InlineData(0.1499999999957, false)] // E_t を R = r_list で作ると作り直しになる (I9-D D03)
    [InlineData(0.1499999999958, true)]
    [InlineData(0.149999999996, true)]
    [InlineData(0.2, true)]
    public void RebuildThresholdIncludesRoundingMargins(double d, bool rebuild)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(8, 9, 9), new(5.2, 9, 9)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        atoms.X[0] -= d;
        atoms.X[1] += d;
        Assert.Equal(rebuild, list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.Equal(rebuild, list.PreparedRebuild);
        var all = AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"d = {d}");
        Assert.Equal(d == 0.2 ? 1 : 0, all.PairsWithinCutoff);
    }

    /// <summary>E_t はいまの座標の a で作る (codex2 I8-P §6.2): 折り返さない遠い座標 (分率 10⁶) では距離の丸めの余裕が 1.7×10⁻⁷ Å に育ち、
    /// 作ったときの a で作ると再使用と誤る。原子 0 は 10⁶ 個の格子ベクトルと 0.15 Å ほど動いた (リストは格子ベクトルの分を移動に数えない)。
    /// 遠い成分を x・y・z のそれぞれに置く (a を 1 成分だけから取る誤りを捕まえる)。閾値 d* ≈ 0.149999893 の両側 (I9 のワークフロー): 0.1499998 は再使用、
    /// 0.1499999 は作り直し (8u·m や、m の H·J の項を落とすと再使用に変わる)、0.14999992 は作り直し (E_t を作ったときの a で作ると再使用に変わる)。
    /// 判定の規約を固定する試験で、全対でも対は 0</summary>
    [Theory] // 261216Cl 追加
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TimeErrorUsesCurrentPositions(int axis)
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(1, 9, 9), new(3.8, 9, 9)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        foreach (var (d, rebuild) in new[] { (0.1499998, false), (0.1499999, true), (0.14999992, true) })
        {
            atoms.X[0] = axis == 0 ? 12_000_001 + d : 1 + d;
            atoms.Y[0] = axis == 1 ? 9 + 12_000_000 : 9;
            atoms.Z[0] = axis == 2 ? 9 + 12_000_000 : 9;
            atoms.X[1] = 3.8 - d;
            Assert.True(rebuild == list.NeedsRebuild(atoms.Input(cell)), $"d = {d}");
        }
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(0, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"far coordinates on axis {axis}").PairsWithinCutoff);
    }

    /// <summary>E_t の RoundingImage は r_c で作る (codex2 I9-D D03): 一辺 5.60000001 Å (2 r_list = 5.6 にごく近い) で原子 0 を 10⁶ 個の格子ベクトルだけ遠くへ並進すると、
    /// r_list の幅の検査は遠い座標の余裕 (約 8×10⁻⁸ Å) で通らないが、r_c では通る。移動は丸めだけなので再使用し、全対と一致する</summary>
    [Fact] // 261216Cl 追加
    public void TimeErrorIsTakenAtTheCutoff()
    {
        var length = 5.60000001;
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var atoms = Atoms.From([new(0, 1, 1), new(1.25, 1, 1)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        atoms.X[0] = 1e6 * length;
        Assert.Throws<ArgumentException>(() => new RoundingImage(cell, list.ListRadiusA, 1e6)); // 前提: いまの座標では r_list の幅が足りない
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "far translation").PairsWithinCutoff);
        list.Discard();
    }

    /// <summary>E_t の幅の検査はいまの座標と r_c で (codex2 I9-P P11 の反例 B): 一辺 5.60000000000575 Å (h_safe = 5.60000000000572 Å)、折り返した座標で原子 0 を面の外へ 0.05 Å (L − 0.05 へ)。
    /// 移動は 0.05 Å なので再使用して 1 対。E_t を r_list で作ると、いまの座標 (a ≈ 0.99) の幅の検査 (余裕 2.9×10⁻¹² Å) で ArgumentException になる</summary>
    [Fact] // 261216Cl 追加
    public void WrappedMoveNearTheWidthLimitIsReused()
    {
        var length = 5.60000000000575;
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var atoms = Atoms.From([new(0, 0, 0), new(2.4, 0, 0)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        atoms.X[0] = length - 0.05;
        Assert.Throws<ArgumentException>(() => new RoundingImage(cell, list.ListRadiusA, (length - 0.05) / length)); // 前提: いまの座標では r_list の幅が足りない
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "wrapped move").PairsWithinCutoff);
        list.Discard();
    }

    /// <summary>δ̄ の最後の倍率 (1 + 16u) まで判定に効く (codex2 I9-P P12 の境界例): 一辺 12 Å、基準 (0, 0, 0)・(2.8, 0, 0)、原子 0 の x を 0.14999999999586436 Å にすると作り直し
    /// (倍率を落とすと再使用)。判定の規約を固定する試験で、式の演算の順を変えたら値を作り直す</summary>
    [Fact] // 261216Cl 追加
    public void DeltaBoundIncludesTheFinalFactor()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(0, 0, 0), new(2.8, 0, 0)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        atoms.X[0] = 0.14999999999586436;
        Assert.True(list.NeedsRebuild(atoms.Input(cell)));
        atoms.X[0] = 0.1499999999958; // 少し手前は再使用
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
    }

    /// <summary>誤差の項 E_b・E_t が要ることを力で示す (I9 の Claude のワークフロー P9・P10): 悪条件のセル (反例 ②) の 3 原子。原子 0・1 は格子ベクトルだけ並進しつつわずかに近づき、
    /// 原子 2 は動かない。261216Cl 変更 (I10-D・I10-P P17): 以前は「原子 2 が a を大きくする」と書いたが、a (≈ 3068) を決めるのは原子 0 (原子 2 を除いても同じ結果)。
    /// 対 (0, 1) は、作ったときの計算した距離 0.93958157 Å が r_list = 0.93958140 Å をわずかに超えて一覧の外。いまの真の距離 0.82727250 Å は r_c の外 (3.4×10⁻⁷ Å) だが、
    /// LJ が計算する距離 0.82727210 Å は r_c の内 (6.0×10⁻⁸ Å) なので、全対の LJ は 1 対を数える (この差を覆うのが E_t)。
    /// E 項なしの条件 r_list − 2δ̄ &gt; r_c なら再使用して 1 対を落とす配置 (E 項を落とす変異で確かめる) だが、実際の条件は作り直す。
    /// 座標は E 項なしの判定の境界を探して得た値 (式の係数を変えたら作り直す)</summary>
    [Fact] // 261216Cl 追加
    public void ErrorTermsPreventAMissedPair()
    {
        var cell = Cell.Create(Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A)));
        const double cutoff = 0.8272721649145488, skin = 0.11230923387990366;
        var sigma = cutoff / 2.5; // r_c = 2.5σ がちょうど cutoff になる σ を ulp で合わせる
        var lj = new LennardJonesTS(new LennardJonesScale(sigma, 1, 1));
        for (var k = 0; k < 8 && lj.CutoffA != cutoff; k++)
        {
            sigma = lj.CutoffA < cutoff ? Math.BitIncrement(sigma) : Math.BitDecrement(sigma);
            lj = new LennardJonesTS(new LennardJonesScale(sigma, 1, 1));
        }
        Assert.Equal(cutoff, lj.CutoffA);
        double[] bx = [6980920.250355749, 702035.1875033802, -5389731470.390071], by = [7002068.794751185, 699184.9808170837, -5389724449.056713], bz = [6997356.401011891, 704745.0300497478, -5389715204.7023535];
        double[] x = [4883768.290063033, 4896339.147796096, -5389731470.390071], y = [4904916.7550439015, 4893493.103107272, -5389724449.056713], z = [4900200.318428986, 4899053.112632652, -5389715204.7023535];
        var list = new VerletList(lj.CutoffA, skin);
        list.Prepare(new ForceInput(cell, bx, by, bz), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        var input = new ForceInput(cell, x, y, z);
        Assert.Equal(0L, Evaluate(lj, input, NeighborView.Pairs([], [], lj.CutoffA, 3)).Result.PairsWithinCutoff); // 古い (空の) 一覧のままなら 0 対で誤る
        Assert.True(list.NeedsRebuild(input));
        var view = list.Prepare(input, 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(lj, input, view, "E terms").PairsWithinCutoff);
        list.Discard();
    }

    /// <summary>E_b は作ったときの値を保つ (I9 のワークフローの T8): 遠い座標 (分率 10⁶) で作り、原子 0 を折り返して戻してから判定する。E_b は作ったときの遠い座標の余裕
    /// (約 1.7×10⁻⁷ Å) のまま。閾値 d* ≈ 0.149999893 の上の 0.14999995 は作り直し、下の 0.1499998 は再使用 (E_b をいまの a で作り直す、Build の a を 0 にすると 0.14999995 を再使用と誤る)。
    /// 判定の規約を固定する試験</summary>
    [Fact] // 261216Cl 追加
    public void BuildErrorIsKeptFromBuildTime()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(1 + 12_000_000, 9, 9), new(3.8, 9, 9)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        foreach (var (d, rebuild) in new[] { (0.14999995, true), (0.1499998, false) })
        {
            (atoms.X[0], atoms.X[1]) = (1 + d, 3.8 - d);
            Assert.True(rebuild == list.NeedsRebuild(atoms.Input(cell)), $"d = {d}");
        }
    }

    /// <summary>codex2 I6-D §5.2 の反例 (反例 ② の H を 2 倍、r_list = 2.8・r_c = 2.5): 分率の差を H で直交に戻す変位では再使用と誤り、1 対を落とした。
    /// 直交座標の差から格子ベクトルの分を除いて測る変位なら作り直し、有効な対が 1 つ</summary>
    [Fact] // 261216Cl 追加
    public void FractionalDisplacementCounterexampleRebuilds()
    {
        var h = Matrix3d.FromColumns(new(2 * A, 2 * K, 2 * K), new(2 * K, 2 * A, 2 * K), new(2 * K, 2 * K, 2 * A));
        var cell = Cell.Create(h);
        var e = new Vec3d(1, -1, 0) / Math.Sqrt(2);
        var b0 = h * new Vec3d(0.25, 0.25, 0.25);
        var b1 = b0 + 2.8000002 * e;
        var atoms = Atoms.From([b0, b1]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount); // 2.800000200219612 Å で一覧の外
        (atoms.X[0], atoms.Y[0], atoms.Z[0]) = b0 + 0.1500003 * e;
        (atoms.X[1], atoms.Y[1], atoms.Z[1]) = b1 - 0.1500003 * e;
        Assert.True(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "I6-D").PairsWithinCutoff);
    }

    /// <summary>悪条件のセル (反例 ②、真の幅 5.0001) で、作るときは確かめる道 (R = r_list。前提を確かめる)、LJ は自分の R = r_c の RoundingImage (道は確かめない)。
    /// 2 原子の組を散らし、乱数の歩みで毎歩全対と一致。最後に、格子ベクトル H·(1, −1, 2) だけの並進 (J ≠ 0) を移動に数えないことも確かめる (I9 のワークフロー)</summary>
    [Fact] // 261216Cl 追加
    public void IllConditionedCellAgreesWithAllPairs()
    {
        var h = Matrix3d.FromColumns(new(A, K, K), new(K, A, K), new(K, K, A));
        var cell = Cell.Create(h);
        var lj = new LennardJonesTS(new LennardJonesScale(0.8, 1, 1)); // r_c = 2.0 Å
        var list = new VerletList(lj.CutoffA, 0.5); // r_list = 2.5 Å (2 r_list が真の幅 5.0001 にごく近い。2.45 では速い道に入る)
        Assert.True(new RoundingImage(cell, list.ListRadiusA, 1).Checked); // 前提: 作るときは確かめる道
        var random = new Random(26121608);
        var positions = new List<Vec3d>();
        for (var c = 0; c < 30; c++)
        {
            var center = h * new Vec3d(0.05 + 0.9 * random.NextDouble(), 0.05 + 0.9 * random.NextDouble(), 0.05 + 0.9 * random.NextDouble());
            var direction = new Vec3d(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5);
            positions.Add(center);
            positions.Add(center + (1.8 + 0.8 * random.NextDouble()) * (direction / direction.Length));
        }
        var atoms = Atoms.From(positions);
        int rebuilds = 0, reuses = 0;
        long counted = 0;
        for (var step = 0; step < 30; step++)
        {
            if (step > 0)
                for (var i = 0; i < atoms.Count; i++)
                {
                    atoms.X[i] += 0.04 * (2 * random.NextDouble() - 1);
                    atoms.Y[i] += 0.04 * (2 * random.NextDouble() - 1);
                    atoms.Z[i] += 0.04 * (2 * random.NextDouble() - 1);
                }
            var view = list.Prepare(atoms.Input(cell), step);
            counted += AssertSameAsAllPairs(lj, atoms.Input(cell), view, $"step {step}").PairsWithinCutoff;
            if (list.PreparedRebuild) rebuilds++; else reuses++;
            list.Commit();
        }
        Assert.True(rebuilds >= 2 && reuses >= 5 && counted > 0, $"rebuilds {rebuilds}, reuses {reuses}, counted {counted}");

        // 悪条件のセルでも、格子ベクトルだけの並進は移動に数えない (J を分率の差の丸めで選ぶ。B の誤差は J の選び方にしか効かない)
        list.Invalidate();
        list.Prepare(atoms.Input(cell), 30);
        list.Commit();
        var shift = h * new Vec3d(1, -1, 2);
        (atoms.X[0], atoms.Y[0], atoms.Z[0]) = (atoms.X[0] + shift.X, atoms.Y[0] + shift.Y, atoms.Z[0] + shift.Z);
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
        var shifted = list.Prepare(atoms.Input(cell), 31);
        Assert.False(list.PreparedRebuild);
        AssertSameAsAllPairs(lj, atoms.Input(cell), shifted, "lattice shift");
        list.Discard();
    }

    /// <summary>斜めのセルでも、格子ベクトル H·J だけ並進した原子は移動 0 (J を分率の差の丸めで選び、長さは直交座標で測る)。0.05 Å 動いた原子と合わせて再使用し、全対と一致</summary>
    [Fact] // 261216Cl 追加
    public void LatticeTranslationInSkewedCellIsNotMovement()
    {
        var h = Matrix3d.FromColumns(new(12, 0.5, -0.7), new(3, 11, 0.4), new(-2, 4, 10));
        var cell = Cell.Create(h);
        var atoms = Atoms.From([h * new Vec3d(0.1, 0.2, 0.3), h * new Vec3d(0.25, 0.25, 0.35), h * new Vec3d(0.6, 0.7, 0.1), h * new Vec3d(0.9, 0.5, 0.8)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        (atoms.X[0], atoms.Y[0], atoms.Z[0]) = new Vec3d(atoms.X[0], atoms.Y[0], atoms.Z[0]) + h * new Vec3d(1, -2, 3) + new Vec3d(0.05, 0, 0);
        (atoms.X[2], atoms.Y[2], atoms.Z[2]) = new Vec3d(atoms.X[2], atoms.Y[2], atoms.Z[2]) + h * new Vec3d(-40, 0, 7);
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        Assert.True(AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "skewed").PairsWithinCutoff >= 1);
        list.Discard();
    }

    /// <summary>折り返しで加わる格子ベクトルの分と、格子ベクトルだけの並進 (折り返さない座標) は移動に数えない (整数像なしで。型の説明の証明)。
    /// 境界を越えた原子の実際の移動 (ここでは 0.11 Å) は数えるが skin/2 より小さいので再使用する</summary>
    [Fact] // 261216Cl 追加
    public void PeriodicCrossingAndLatticeTranslationAreNotMovement()
    {
        var (cell, atoms) = ArFcc();
        var length = cell.H.M00;
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(new Vec3d(0, 0, 0), new Vec3d(atoms.X[0], atoms.Y[0], atoms.Z[0])); // FCC の原子 0 は原点
        atoms.MoveAndWrap(0, new(-0.1, -0.05, 0.02), length);
        Assert.Equal((-1, -1, 0), (atoms.Ix[0], atoms.Iy[0], atoms.Iz[0])); // x・y の面を越えて反対側へ
        atoms.X[7] += 3 * length; // 格子ベクトル 3 つ分 (折り返さない)
        atoms.Z[9] -= 1000 * length;
        Assert.False(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        AssertSameAsAllPairs(Ar, atoms.Input(cell), view, "crossing");
        list.Discard();
    }

    /// <summary>境界を越えた原子の実際の移動は数える (codex2 I9-D §4): 一辺 12 Å で x = 0.1 → 11.78 (折り返した後の移動 −0.32 Å)、もう一方は 9.29 のまま。
    /// 距離は 2.81 → 2.49 Å なので作り直して 1 対を拾う (折り返しを移動 0 とみなすと落とす)</summary>
    [Fact] // 261216Cl 追加
    public void CrossingMovementIsCounted()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(0.1, 6, 6), new(9.29, 6, 6)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        atoms.X[0] = 11.78;
        Assert.True(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "crossing").PairsWithinCutoff);
        list.Commit();
    }

    /// <summary>再使用の Commit は基準を進めない (codex2 I8-D §3.2): 2.81 → 2.65 → 2.49 Å と両端を 0.08 ずつ近づける。
    /// 1 歩目は再使用、2 歩目は作ってから 0.16 動いたので作り直して 1 対 (基準を進めると 0.08 と数えて対を落とす)</summary>
    [Fact] // 261216Cl 追加
    public void ReuseDoesNotAdvanceReference()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(20, 20, 20));
        var atoms = Atoms.From([new(10, 10, 10), new(12.81, 10, 10)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        for (var step = 1; step <= 2; step++)
        {
            atoms.X[0] += 0.08;
            atoms.X[1] -= 0.08;
            var view = list.Prepare(atoms.Input(cell), step);
            Assert.Equal(step == 2, list.PreparedRebuild);
            Assert.Equal(step == 2 ? 1 : 0, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"step {step}").PairsWithinCutoff);
            list.Commit();
            Assert.Equal(step == 2 ? 2 : 1, list.Generation);
            Assert.Equal(step == 2 ? 2 : 0, list.BuiltAtStep);
        }
    }

    /// <summary>試行: 作り直した候補を Discard すれば確定は不変、Commit で入れ替わる。手順の誤りは InvalidOperationException で、先の試行を壊さない (codex2 X2-D §1.2・I8-D §3・§5)</summary>
    [Fact] // 261216Cl 追加
    public void TrialStepsKeepTheCommittedList()
    {
        var (cell, a) = ArFcc();
        var length = cell.H.M00;
        var list = new VerletList(Ar.CutoffA, ArSkin);
        Assert.Throws<InvalidOperationException>(() => list.Commit()); // Prepare の前
        list.Discard(); // 試行が無くても呼んでよい
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        var pairs = list.PairCount;

        var b = a.Copy();
        for (var i = 0; i < b.Count; i += 7) b.MoveAndWrap(i, new(0.4, -0.3, 0.2), length); // 0.54 Å > skin/2
        list.Prepare(b.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Throws<InvalidOperationException>(() => { _ = list.Prepare(a.Input(cell), 1); }); // 2 度目の Prepare
        Assert.Throws<InvalidOperationException>(() => list.Invalidate()); // 試行の途中
        Assert.True(list.PreparedRebuild); // 先の試行はそのまま
        list.Discard();
        list.Discard();
        Assert.False(list.PreparedRebuild);
        Assert.Equal((1L, 0L, pairs), (list.Generation, list.BuiltAtStep, list.PairCount));
        Assert.False(list.NeedsRebuild(a.Input(cell))); // 基準は a のまま
        Assert.True(list.NeedsRebuild(b.Input(cell)));

        // 力の評価が成功した後に (後半のキックなどで) 捨てても、確定は不変 (I8-D §7)
        var view = list.Prepare(b.Input(cell), 2);
        AssertSameAsAllPairs(Ar, b.Input(cell), view, "trial b");
        list.Discard();
        Assert.Equal((1L, 0L), (list.Generation, list.BuiltAtStep));

        // 2 度目の Prepare の誤りの後も、先の試行を Commit できる
        list.Prepare(b.Input(cell), 3);
        Assert.Throws<InvalidOperationException>(() => { _ = list.Prepare(a.Input(cell), 3); });
        list.Commit();
        Assert.Equal((2L, 3L), (list.Generation, list.BuiltAtStep));
        Assert.False(list.NeedsRebuild(b.Input(cell)));
        Assert.True(list.NeedsRebuild(a.Input(cell)));

        // Invalidate の後は必ず作り直す。世代は続きから
        list.Invalidate();
        Assert.False(list.HasList);
        Assert.Equal(0, list.PairCount);
        Assert.True(list.NeedsRebuild(b.Input(cell)));
        list.Prepare(b.Input(cell), 4);
        Assert.True(list.PreparedRebuild);
        list.Commit();
        Assert.Equal((3L, 4L), (list.Generation, list.BuiltAtStep));
    }

    /// <summary>力の評価が重なりで失敗した試行を捨てても、確定したリストと基準は不変 (codex2 I8-D §7)</summary>
    [Fact] // 261216Cl 追加
    public void FailedTrialAfterForceEvaluation()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        var b = a.Copy();
        (b.X[1], b.Y[1], b.Z[1]) = (b.X[0], b.Y[0], b.Z[0]); // 原子 1 を原子 0 に重ねる
        var view = list.Prepare(b.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        var n = b.Count;
        var f = new double[3 * n];
        ForceEvaluationException? ex = null;
        try { Ar.Evaluate(b.Input(cell), view, new ForceOutput(f.AsSpan(0, n), f.AsSpan(n, n), f.AsSpan(2 * n, n))); }
        catch (ForceEvaluationException e) { ex = e; }
        Assert.Equal(ForceFailureKind.Overlap, ex?.Kind);
        list.Discard();
        Assert.Equal((1L, 0L, 21_500), (list.Generation, list.BuiltAtStep, list.PairCount));
        Assert.False(list.NeedsRebuild(a.Input(cell)));
    }

    /// <summary>再使用の試行で力の評価が失敗 (重なり) しても、Discard の後に同じ歩をやり直せる。確定・基準・世代は不変 (codex2 I9-D §2.3)</summary>
    [Fact] // 261216Cl 追加
    public void FailedForceOnReusedViewAndRetry()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(5, 6, 6), new(5.8, 6, 6), new(9, 6, 6)]);
        var list = new VerletList(Reduced.CutoffA, 1.0);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        var bad = atoms.Copy();
        bad.X[0] += 0.4; // 原子 0 と 1 が重なる (r = 0)。2δ = 0.8 < skin なので再使用
        bad.X[1] -= 0.4;
        var view = list.Prepare(bad.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        var f = new double[9];
        ForceEvaluationException? ex = null;
        try { Reduced.Evaluate(bad.Input(cell), view, new ForceOutput(f.AsSpan(0, 3), f.AsSpan(3, 3), f.AsSpan(6, 3))); }
        catch (ForceEvaluationException e) { ex = e; }
        Assert.Equal(ForceFailureKind.Overlap, ex?.Kind);
        list.Discard();
        var good = atoms.Copy();
        good.X[0] += 0.2;
        good.X[1] -= 0.2;
        view = list.Prepare(good.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, good.Input(cell), view, "retry").PairsWithinCutoff);
        list.Commit();
        Assert.Equal((1L, 0L, 2), (list.Generation, list.BuiltAtStep, list.PairCount)); // (0,1) と (1,2) (3.2 Å < r_list = 3.5 Å)
    }

    /// <summary>Prepare が例外 (非有限の座標・小さすぎるセル) で終われば、呼ばなかったのと同じ状態 (確定は不変、試行中でない)</summary>
    [Fact] // 261216Cl 追加
    public void FailedPrepareLeavesStateUnchanged()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();

        var bad = a.Copy();
        bad.Y[3] = double.NaN;
        var ex = Assert.Throws<ForceEvaluationException>(() => { _ = list.Prepare(bad.Input(cell), 1); });
        Assert.Equal((ForceFailureKind.NonFiniteInput, 3), (ex.Kind, ex.Atom));
        Assert.True(double.IsNaN(ex.Value));
        Assert.True(list.NeedsRebuild(bad.Input(cell)));

        var small = FccLattice.Build(A0, 3, 3, 3); // 一辺 15.8 Å < 2 r_list
        var smallAtoms = Atoms.From(small.PositionsA);
        Assert.Throws<ArgumentException>(() => { _ = list.Prepare(smallAtoms.Input(small.Cell), 1); });

        Assert.False(list.PreparedRebuild);
        Assert.Equal((true, 1L, 0L, 21_500), (list.HasList, list.Generation, list.BuiltAtStep, list.PairCount));
        list.Prepare(a.Input(cell), 2); // 試行中に取り残されていない
        Assert.False(list.PreparedRebuild);
        list.Discard();
    }

    /// <summary>基準は写して持つ: Commit の後に入力の配列を書き換えても (積分器の配列の使い回し)、判定は写しに対して行う (X2-D・I8-D §3.3)</summary>
    [Fact] // 261216Cl 追加
    public void ReferenceIsCopiedFromTheInputArrays()
    {
        var (cell, a) = ArFcc();
        var length = cell.H.M00;
        var original = a.Copy();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        for (var i = 0; i < a.Count; i++) a.MoveAndWrap(i, new(2, 0, 0), length); // 同じ配列を次の配置に使い回す
        Assert.True(list.NeedsRebuild(a.Input(cell)));
        Assert.False(list.NeedsRebuild(original.Input(cell)));
    }

    /// <summary>座標が同じでも H が変われば作り直し、新しい周期像の対を拾う (古いリストのままなら 1 対を落とす。I9 のワークフローの T2)</summary>
    [Fact] // 261216Cl 追加
    public void ChangedCellPicksUpNewImages()
    {
        var atoms = Atoms.From([new(1, 5, 5), new(15.5, 5, 5)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(Cell.Create(Matrix3d.Diagonal(20, 20, 20))), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount); // 最小像 5.5 Å
        var small = Cell.Create(Matrix3d.Diagonal(16, 20, 20)); // 最小像 1.5 Å
        var view = list.Prepare(atoms.Input(small), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal([(0, 1)], PairsOf(view));
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(small), view, "shrunk").PairsWithinCutoff);
        list.Commit();
    }

    // /// <summary>同じ H の別の Cell は再使用、H の 1 成分が 1 ulp でも違えば作り直す、同じ体積のせん断も作り直す (M2a は伸縮での再使用をしない。I8-D §1.1)</summary> // 261216Cl 変更前 (M4c)
    /// <summary>同じ H の別の Cell は再使用。261216Cl 変更 (M4c): セルが変わっても、H_t ≈ λH_b のずれ β (型の説明) が skin に収まれば再使用する
    /// (1 ulp の違い・小さなせん断)。大きなせん断は β が大きく作り直す。<see cref="VerletList.AllowCellChange"/> が false なら M2a・M4b と同じく 1 ulp でも作り直す</summary>
    [Fact] // 261216Cl 追加
    public void EquivalentCellAndChangedCell()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        Assert.False(list.NeedsRebuild(a.Input(Cell.Create(cell.H))));
        var l = cell.H.M00;
        //Assert.True(list.NeedsRebuild(a.Input(Cell.Create(Matrix3d.Diagonal(Math.BitIncrement(l), l, l))))); // 261216Cl 変更前 (M4c)
        //Assert.True(list.NeedsRebuild(a.Input(Cell.Create(Matrix3d.FromRows(new(l, 1e-3, 0), new(0, l, 0), new(0, 0, l))))));
        var ulp = Cell.Create(Matrix3d.Diagonal(Math.BitIncrement(l), l, l));
        var smallShear = Cell.Create(Matrix3d.FromRows(new(l, 1e-3, 0), new(0, l, 0), new(0, 0, l)));
        Assert.False(list.NeedsRebuild(a.Input(ulp)));
        Assert.False(list.NeedsRebuild(a.Input(smallShear)));
        Assert.True(list.NeedsRebuild(a.Input(Cell.Create(Matrix3d.FromRows(new(l, 0.2 * l, 0), new(0, l, 0), new(0, 0, l))))));
        list.AllowCellChange = false;
        Assert.True(list.NeedsRebuild(a.Input(ulp)));
        Assert.True(list.NeedsRebuild(a.Input(smallShear)));
        Assert.False(list.NeedsRebuild(a.Input(Cell.Create(cell.H))));
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I20-P P75 §7.3): 原子を動かさず毎歩 0.999 倍に縮める (セルは ScaleIsotropically、座標も 0.999 倍)。
    /// (λ − β)(r_list − E_b) は 0.999¹¹³·2.8 = 2.50068 > 2.5 で 113 歩目まで再使用、0.999¹¹⁴·2.8 = 2.49818 で 114 歩目に作り直す。10 歩ごとと 112 歩目からは毎歩、全対と同じ対・U・W・F</summary>
    [Fact]
    public void UniformCompressionReusesUntilTheSkinIsUsedUp()
    {
        var lattice = FccLattice.Build(1.7, 5, 5, 5);
        var (cell, atoms) = (lattice.Cell, Atoms.From(lattice.PositionsA));
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        var rebuilds = new List<int>();
        for (var k = 1; k <= 120; k++)
        {
            cell = cell.ScaleIsotropically(0.999);
            for (var i = 0; i < atoms.Count; i++) (atoms.X[i], atoms.Y[i], atoms.Z[i]) = (0.999 * atoms.X[i], 0.999 * atoms.Y[i], 0.999 * atoms.Z[i]);
            var view = list.Prepare(atoms.Input(cell), k);
            if (list.PreparedRebuild) rebuilds.Add(k);
            if (k % 10 == 0 || k >= 112) AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"step {k}");
            list.Commit();
        }
        Assert.Equal([114], rebuilds);
        Assert.Equal(2, list.Generation);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I20-D D62 §3 の反例): 立方 10 → 9.5 で座標はそのまま (x = 0 と 7.1)。最小像の距離は 2.9 → 2.4 で、
    /// 原子 2 の非アフィンの移動 0.355 を「座標が同じなら 0」と数えると 0.95·2.8 = 2.66 > 2.5 で再使用し、有効な対を落とす。正しくは作り直して 1 対</summary>
    [Fact]
    public void UnchangedCoordinatesCanBecomeNeighborsUnderCompression()
    {
        var atoms = Atoms.From([new(0, 0, 0), new(7.1, 0, 0)]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(Cell.Create(Matrix3d.Diagonal(10, 10, 10))), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        var compressed = Cell.Create(Matrix3d.Diagonal(9.5, 9.5, 9.5));
        Assert.True(list.NeedsRebuild(atoms.Input(compressed)));
        var view = list.Prepare(atoms.Input(compressed), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(compressed), view, "D62").PairsWithinCutoff);
        // 捨てれば基準 (10 の立方・0 対) のまま: 元のセルで再使用
        list.Discard();
        Assert.Equal(1, list.Generation);
        Assert.False(list.NeedsRebuild(atoms.Input(Cell.Create(Matrix3d.Diagonal(10, 10, 10)))));
    }

    /// <summary>261216Cl 追加 (M4c): I6-D の悪条件のセル (反例 ② の H を 2 倍) を毎歩 0.999 倍に縮める。r_list の外 (2.8000002 Å) の 2 原子が
    /// 114 歩目に r_c の内側へ入る。毎歩、全対と同じ対 (λ・β が悪条件のセルでも正しい側)</summary>
    [Fact]
    public void IllConditionedCellUnderCompression()
    {
        var h = Matrix3d.FromColumns(new(2 * A, 2 * K, 2 * K), new(2 * K, 2 * A, 2 * K), new(2 * K, 2 * K, 2 * A));
        var cell = Cell.Create(h);
        var e = new Vec3d(1, -1, 0) / Math.Sqrt(2);
        var b0 = h * new Vec3d(0.25, 0.25, 0.25);
        var atoms = Atoms.From([b0, b0 + 2.8000002 * e]);
        var list = new VerletList(Reduced.CutoffA, 0.3);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        var pairs = 0L;
        for (var k = 1; k <= 116; k++)
        {
            cell = cell.ScaleIsotropically(0.999);
            for (var i = 0; i < atoms.Count; i++) (atoms.X[i], atoms.Y[i], atoms.Z[i]) = (0.999 * atoms.X[i], 0.999 * atoms.Y[i], 0.999 * atoms.Z[i]);
            var view = list.Prepare(atoms.Input(cell), k);
            pairs = AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"step {k}").PairsWithinCutoff;
            list.Commit();
        }
        Assert.Equal(1, pairs);
    }

    /// <summary>261216Cl 追加 (M4c): 立方 L₀ の基準で作ったリストを、立方 L のセルと座標 x で Prepare する (y = z = 0、r_list 2.8・r_c 2.5)。作り直したか・全対と同じ r_c 内の対の数</summary>
    static (bool Rebuilt, long Pairs) CubeStep(VerletList list, double length, double x0, double x1, long step)
    {
        var atoms = Atoms.From([new(x0, 0, 0), new(x1, 0, 0)]);
        var cell = Cell.Create(Matrix3d.Diagonal(length, length, length));
        var view = list.Prepare(atoms.Input(cell), step);
        var result = (list.PreparedRebuild, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"L {length}").PairsWithinCutoff);
        list.Commit();
        return result;
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D83): 判定の基準はリストを作ったときのセルで、直前の歩のセルではない。10 で作り (0・7.1、0 対)、9.5 で縮めた座標 (0・6.745) を再使用、
    /// 次に 9.5 のまま座標を作ったときと同じ 0・7.1 に戻す (最小像の距離 2.4)。直前のセルと同じでも基準のセルとは違うので伸縮の判定で作り直して 1 対
    /// (直前のセル・基準を進めた再使用の Commit なら「座標が同じなら移動 0」で対を落とす)</summary>
    [Fact]
    public void ReferenceCellIsTheLastBuiltCell()
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        Assert.Equal((true, 0L), CubeStep(list, 10, 0, 7.1, 0));
        Assert.Equal((false, 0L), CubeStep(list, 9.5, 0, 6.745, 1));
        Assert.Equal((true, 1L), CubeStep(list, 9.5, 0, 7.1, 2));
        Assert.Equal(2, list.Generation);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D85・I22-P P91): β を使う 2 つの項がどちらも要る配置 (座標や基準のずれで LJ の 1 対を落とす変異を捕まえる)。
    /// (a) diag(6.1, 1000, 1000) → diag(5.7, …)、座標 ±1.625 はそのまま (2.85 → 2.45)。(b) diag(5.65, 100, 100) → diag(5.61, …)、x 0・2.845 → 5.466・2.969 (2.805 → 2.497、λ − β の β が要る)。
    /// (c) diag(10, 100, 100) → diag(9.5, …)、x 0・7.1 のまま (2.9 → 2.4、δ̄ の β‖r_b‖₁ が要る)。どれも作り直して 1 対</summary>
    [Theory]
    [InlineData(6.1, 1000, 5.7, -1.625, 1.625, -1.625, 1.625)]
    [InlineData(5.65, 100, 5.61, 0, 2.845, 5.466, 2.969)]
    [InlineData(10, 100, 9.5, 0, 7.1, 0, 7.1)]
    public void AnisotropicChangeCountsBothBetaTerms(double lb, double wide, double lt, double xb0, double xb1, double xt0, double xt1)
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        var before = Atoms.From([new(xb0, 0, 0), new(xb1, 0, 0)]);
        list.Prepare(before.Input(Cell.Create(Matrix3d.Diagonal(lb, wide, wide))), 0);
        list.Commit();
        Assert.Equal(0, list.PairCount);
        var after = Atoms.From([new(xt0, 0, 0), new(xt1, 0, 0)]);
        var cell = Cell.Create(Matrix3d.Diagonal(lt, wide, wide));
        var view = list.Prepare(after.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, after.Input(cell), view, "beta").PairsWithinCutoff);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-P P92 §6.1・§6.2): (a) 距離 2.801 の二原子を毎歩 0.999 倍: 113 歩目まで再使用 (0 対、距離 2.50157)、114 歩目に作り直して 1 対 (2.49907)。
    /// (b) 10 → 9.5 に縮めた上で互いに d ずつ近づける: 圧縮だけ (0.95·2.8 = 2.66) でも移動だけでも再使用できるが、d = 0.079 は再使用 (0 対)、0.081 は作り直し (1 対)</summary>
    [Fact]
    public void CompressionAndMotionTogether()
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        var (length, x0, x1) = (10.0, 1.0, 3.801);
        CubeStep(list, length, x0, x1, 0);
        for (var k = 1; k <= 114; k++)
        {
            (length, x0, x1) = (0.999 * length, 0.999 * x0, 0.999 * x1);
            var (rebuilt, pairs) = CubeStep(list, length, x0, x1, k);
            Assert.Equal((k == 114, k == 114 ? 1L : 0L), (rebuilt, pairs));
        }
        foreach (var (d, expected) in new[] { (0.079, (false, 0L)), (0.081, (true, 1L)) })
        {
            var moved = new VerletList(Reduced.CutoffA, 0.3);
            CubeStep(moved, 10, 1, 3.801, 0);
            Assert.Equal(expected, CubeStep(moved, 9.5, 0.95 + d, 0.95 * 3.801 - d, 1));
        }
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-P P90 §4.1): 再使用できることと、いまの配置で作り直せることは別。skin 7.77·10⁻¹² Å のリストを辺 10 で作り (x 1・9)、
    /// 1.1 倍に膨らむ (x 1.1・9.9)。再使用の余裕は 0.25 Å あるので再使用する (いまのセルで新しく作ると skin の余裕が 1.1·10⁻¹⁴ Å 足りず拒まれる)</summary>
    [Fact]
    public void ReuseDoesNotRequireThatTheListCouldBeRebuilt()
    {
        var list = new VerletList(Reduced.CutoffA, 7.77e-12);
        CubeStep(list, 10, 1, 9, 0);
        var atoms = Atoms.From([new(1.1, 0, 0), new(9.9, 0, 0)]);
        var cell = Cell.Create(Matrix3d.Diagonal(11, 11, 11));
        Assert.Throws<ArgumentException>(() => { _ = new VerletList(Reduced.CutoffA, 7.77e-12).Prepare(atoms.Input(cell), 0); });
        var view = list.TryPrepare(atoms.Input(cell), 1, out var problem);
        Assert.Equal(ListBuildProblem.None, problem);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "reuse").PairsWithinCutoff);
        list.Commit();
        // 作り直しが要る配置 (近づける) では、作れない理由を返して試行を始めない
        var closer = Atoms.From([new(1.1, 0, 0), new(10.95, 0, 0)]); // 分率 0.995 (面に近いほど丸めの余裕が育つ)
        _ = list.TryPrepare(closer.Input(cell), 2, out problem);
        Assert.Equal(ListBuildProblem.SkinTooSmall, problem);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, list.Generation);
        Assert.Throws<ArgumentException>(() => { _ = list.Prepare(closer.Input(cell), 2); });
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-P P88 の反例): H_b の非対角に 2⁻¹⁰⁷⁴ があり、H_t = 0.5·H_b でそれが 0 に丸まる。真の D₀₁ = −2⁻¹⁰⁷⁵ は FMA で −0 になるが、
    /// β は非正規数の絶対の丸めを覆う: 真の ‖D·H_b⁻¹‖₂ ≈ 2⁻¹⁰⁷⁵/h_b は、幅 16 では最後の 1 ulp (2⁻¹⁰⁷⁴) に収まるが、幅 0.01 では約 50·2⁻¹⁰⁷⁴ で、
    /// sum の 16·2⁻¹⁰⁷⁴ が無いと覆えない (変異 no_subnormal_beta)。幅 64 では真の値 2⁻¹⁰⁸¹ &gt; 0 が、16·2⁻¹⁰⁷⁴/64 も 0 に丸まるので最後の 1 ulp だけで正に保たれる
    /// (変異 no_beta_bitincrement。codex2 I24-P P102。この幅では右辺の 2⁻¹⁰⁷⁴/(2·width) も 0 に丸まるので β &gt; 0 を別に確かめる)。
    /// H が同じなら λ = 1 (正確) で、β は正の余裕だけの非正規数 (<see cref="VerletList"/> の CanReuse の同じセルの経路では β を使わず 0。I24-P P103)</summary>
    [Theory]
    [InlineData(16.0)]
    [InlineData(0.01)]
    [InlineData(64.0)]
    public void BetaCoversSubnormalRounding(double width)
    {
        var hb = Matrix3d.FromRows(new(width, double.Epsilon, 0), new(0, width, 0), new(0, 0, width));
        var cell = Cell.Create(hb);
        var half = cell.ScaleIsotropically(0.5);
        Assert.Equal(0.0, half.H.M01);
        Assert.True(VerletList.ScaleAgainst(half.H, hb, cell.SafeMinHeightA, out var lambda, out var beta));
        Assert.Equal(0.5, lambda);
        Assert.True(beta >= double.Epsilon / (2 * width), $"beta {beta:R} must cover 2^-1075/{width}"); // 真の |D₀₁| = 2⁻¹⁰⁷⁵、H_b⁻¹ の (1,1) = 1/width (0.5·2⁻¹⁰⁷⁴ と書くと 0 に丸まる)
        Assert.True(beta > 0, $"beta {beta:R} must stay positive for width {width}"); // 真の値は正 (I24-P P102)
        Assert.True(VerletList.ScaleAgainst(hb, hb, cell.SafeMinHeightA, out lambda, out beta));
        Assert.Equal(1.0, lambda);
        Assert.True(beta < 1e-300);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I23-D D92): 縮んだセル (5.8 → 5.51) はリストの半径 2.8 の像の幅に足りない (作り直せない) が、
    /// 座標がセルと一緒に縮んだだけ (0.58・2.32 → 0.551・2.204) なので確定したリストを再使用でき、問題は None で 1 対。
    /// 再使用の前に r_c でなく r_list の幅を確かめる誤りを捕まえる</summary>
    [Fact]
    public void ReuseDoesNotRequireThatTheListRadiusFits()
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        Assert.Equal((true, 1L), CubeStep(list, 5.8, 0.58, 2.32, 0));
        var atoms = Atoms.From([new(0.551, 0, 0), new(2.204, 0, 0)]);
        var cell = Cell.Create(Matrix3d.Diagonal(5.51, 5.51, 5.51));
        Assert.False(RoundingImage.Fits(cell, list.ListRadiusA, 0.4));
        var view = list.TryPrepare(atoms.Input(cell), 1, out var problem);
        Assert.Equal(ListBuildProblem.None, problem);
        Assert.False(list.PreparedRebuild);
        Assert.Equal(1, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "shrunk").PairsWithinCutoff);
        list.Discard();
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I23-D D91 §4.3・§4.4): 終わりの比較の余裕の境目。辺 10 で 0・3 に作り、
    /// (1) 辺 20 (λ = 2) で x₀ を境目に寄せる: 余裕を r_list だけで数える (λ·r_list に合わせない) と、また bound の最後の 1 ulp (と非正規数の余裕) を外すと再使用になる、
    /// (2) 辺 9.5 (λ &lt; 1、余裕は r_list) の圧縮の側の境目: bound の最後の 1 ulp を外すと再使用になる。どれも 1 ulp を争う境目で、有効な対を落とす例ではない</summary>
    [Theory]
    [InlineData(20.0, 1.549999999994, 6.0)]
    [InlineData(20.0, 1.5499999999930012, 6.0)]
    [InlineData(9.5, 0.07999999999595077, 2.85)]
    public void ScaledComparisonKeepsItsMargins(double length, double x0, double x1)
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        Assert.Equal((true, 0L), CubeStep(list, 10, 0, 3, 0));
        Assert.True(list.NeedsRebuild(Atoms.From([new(x0, 0, 0), new(x1, 0, 0)]).Input(Cell.Create(Matrix3d.Diagonal(length, length, length)))));
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I23-D D91 §4.5): <see cref="VerletList.ScaleAgainst"/> は縮めの下限 λ − β が正のときだけ true。
    /// diag(10, 10, 10) → diag(6, 6, 20) は λ ≈ 1.067・β ≈ 1.867 で false (後の shrink &gt; 0 でも拒むが、内部の契約として)</summary>
    [Fact]
    public void ScaleAgainstRequiresAPositiveShrink()
    {
        var hb = Matrix3d.Diagonal(10, 10, 10);
        Assert.False(VerletList.ScaleAgainst(Matrix3d.Diagonal(6, 6, 20), hb, Cell.Create(hb).SafeMinHeightA, out var lambda, out var beta));
        Assert.InRange(lambda - beta, -0.81, -0.79);
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I24-D D96): 非正規数の領域では 32u の相対の余裕が丸めで消える。H_b = diag(64, 64, 64)、H_t は M01 だけ 65·2⁻¹⁰⁷⁴ で、
    /// 真の ‖D·H_b⁻¹‖₂ = 65·2⁻¹⁰⁷⁴/64 &gt; 2⁻¹⁰⁷⁴。最後の 1 ulp が無いと β = 2⁻¹⁰⁷⁴ で足りない</summary>
    [Fact]
    public void BetaKeepsItsLastUlpForSubnormalDifferences()
    {
        var hb = Matrix3d.Diagonal(64, 64, 64);
        var ht = Matrix3d.FromRows(new(64, 65 * double.Epsilon, 0), new(0, 64, 0), new(0, 0, 64));
        Assert.True(VerletList.ScaleAgainst(ht, hb, Cell.Create(hb).SafeMinHeightA, out var lambda, out var beta));
        Assert.Equal(1.0, lambda);
        Assert.True(beta >= 2 * double.Epsilon, $"beta {beta:R}");
    }

    /// <summary>261216Cl 追加 (M4c、変異 no_beta_margin): <see cref="VerletList.ScaleAgainst"/> の約束 β·h_safe,b ≥ Σ|H_t − λH_b| (真の値) を、
    /// 倍精度の値を 2 進の整数に直して丸めなしに確かめる。H_b は乱数の斜めのセル、H_t は λ₀H_b に相対 10⁻¹⁶〜10⁻³ のずれを足したもの (等方の伸縮そのものも含む)。
    /// 丸めの覆い (1 + 32u と最後の 1 ulp) が無いと、計算した和と割り算が真の値より下に丸まる場合がある</summary>
    [Fact]
    public void BetaBoundsTheExactDifference()
    {
        static System.Numerics.BigInteger Exact(double x) // x·2²¹⁰⁰ (x は有限)。仮数 m と指数 e で x = m·2^(e − 1075)
        {
            var bits = BitConverter.DoubleToInt64Bits(x);
            var e = (int)((bits >> 52) & 0x7FF);
            var m = bits & 0xFFFFFFFFFFFFFL;
            if (e == 0) e = 1; else m |= 1L << 52;
            var v = (System.Numerics.BigInteger)m << (e - 1075 + 2100);
            return bits < 0 ? -v : v;
        }
        var random = new Random(261216);
        var failures = 0;
        for (var trial = 0; trial < 4000; trial++)
        {
            double R(double a) => (2 * random.NextDouble() - 1) * a;
            var hb = Matrix3d.FromRows(new(8 + R(4), R(2), R(2)), new(R(2), 8 + R(4), R(2)), new(R(2), R(2), 8 + R(4)));
            var cell = Cell.Create(hb);
            var lambda0 = 1 + R(0.05);
            var size = trial % 4 == 0 ? 0 : Math.Pow(10, -16 + 13 * random.NextDouble());
            var ht = Matrix3d.FromRows(
                new(lambda0 * hb.M00 + R(size), lambda0 * hb.M01 + R(size), lambda0 * hb.M02 + R(size)),
                new(lambda0 * hb.M10 + R(size), lambda0 * hb.M11 + R(size), lambda0 * hb.M12 + R(size)),
                new(lambda0 * hb.M20 + R(size), lambda0 * hb.M21 + R(size), lambda0 * hb.M22 + R(size)));
            if (!VerletList.ScaleAgainst(ht, hb, cell.SafeMinHeightA, out var lambda, out var beta)) continue;
            double[] t = [ht.M00, ht.M01, ht.M02, ht.M10, ht.M11, ht.M12, ht.M20, ht.M21, ht.M22];
            double[] b = [hb.M00, hb.M01, hb.M02, hb.M10, hb.M11, hb.M12, hb.M20, hb.M21, hb.M22];
            var sum = System.Numerics.BigInteger.Zero; // Σ|t − λb|·2⁴²⁰⁰
            for (var k = 0; k < 9; k++) sum += System.Numerics.BigInteger.Abs((Exact(t[k]) << 2100) - Exact(lambda) * Exact(b[k]));
            if (Exact(beta) * Exact(cell.SafeMinHeightA) < sum) failures++;
        }
        Assert.Equal(0, failures);
    }

    /// <summary>261216Cl 追加 (M4c): β の幅は作ったときのセルの幅 h_safe,b で割る (真の H_b⁻¹ の行の長さ ≤ 1/h_safe,b)。x の軸だけ 5.7 → 6.0 に伸ばし (β ≈ 0.3/5.7)、
    /// y 方向に並ぶ ±1.425 の二原子を互いに 0.005 ずつ近づける: 正しい β では作り直し、いまのセルの幅 6.0 で割ると β を小さく見て再使用になる (膨らむ向きで安全側でない)</summary>
    [Fact]
    public void BetaUsesTheBuiltCellHeight()
    {
        var list = new VerletList(Reduced.CutoffA, 0.3);
        var before = Atoms.From([new(0, -1.425, 0), new(0, 1.425, 0)]);
        list.Prepare(before.Input(Cell.Create(Matrix3d.Diagonal(5.7, 1000, 1000))), 0);
        list.Commit();
        var after = Atoms.From([new(0, -1.42, 0), new(0, 1.42, 0)]);
        var cell = Cell.Create(Matrix3d.Diagonal(6.0, 1000, 1000));
        var view = list.Prepare(after.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(0, AssertSameAsAllPairs(Reduced, after.Input(cell), view, "height").PairsWithinCutoff);
    }

    /// <summary>原子数が変われば作り直し、古い対を残さない</summary>
    [Fact] // 261216Cl 追加
    public void RebuildWithDifferentAtomCount()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        var fewer = new Atoms(499);
        for (var i = 0; i < 499; i++) (fewer.X[i], fewer.Y[i], fewer.Z[i]) = (a.X[i], a.Y[i], a.Z[i]);
        Assert.True(list.NeedsRebuild(fewer.Input(cell)));
        var view = list.Prepare(fewer.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(499, view.AtomCount);
        Assert.Equal(PairsWithin(cell, fewer, list.ListRadiusA), PairsOf(view));
        AssertSameAsAllPairs(Ar, fewer.Input(cell), view, "499 atoms");
        list.Commit();
    }

    /// <summary>配列の使い回しと増加 (I9 のワークフローの T5): 前の作り直しで 21,500 対を持った候補の配列へ 499 原子のリストを作る (古い対を残さない)、
    /// どちらの基準の配列にも収まらない 501 原子へ増やす (基準の配列を大きくし、最後の原子まで写す)。対の集合は一般の最小像で数えたものと同じ</summary>
    [Fact] // 261216Cl 追加
    public void BuffersAreReusedAndGrown()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        list.Invalidate();
        list.Prepare(a.Input(cell), 1);
        list.Commit(); // 候補の側に 21,500 対の古い配列が残る
        var fewer = Atoms.From(Enumerable.Range(0, 499).Select(i => new Vec3d(a.X[i], a.Y[i], a.Z[i])).ToList());
        var view = list.Prepare(fewer.Input(cell), 2);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(PairsWithin(cell, fewer, list.ListRadiusA), PairsOf(view));
        list.Commit();
        var more = Atoms.From([.. Enumerable.Range(0, 500).Select(i => new Vec3d(a.X[i], a.Y[i], a.Z[i])), new Vec3d(1.3, 1.3, 1.3)]);
        view = list.Prepare(more.Input(cell), 3);
        Assert.True(list.PreparedRebuild);
        Assert.Equal(PairsWithin(cell, more, list.ListRadiusA), PairsOf(view));
        AssertSameAsAllPairs(Ar, more.Input(cell), view, "501 atoms");
        list.Commit();
        Assert.False(list.NeedsRebuild(more.Input(cell)));
        more.X[500] += 0.6; // 最後の原子だけ 0.6 Å (2δ > skin)
        Assert.True(list.NeedsRebuild(more.Input(cell)));
    }

    /// <summary>遠すぎる座標 (格子ベクトル 2×10¹³ 個の並進で、像の誤差の見積もりが幅を超える) でも状態は変わらない (I9 のワークフローの T6)。
    /// 261216Cl 変更 (I23-D D87): 再使用の判定は E_t の像を作れなければ「作り直しが要る」(true) で、公開の Prepare は作り直しの幅の ArgumentException (以前は判定そのものが ArgumentException)</summary>
    [Fact] // 261216Cl 追加
    public void FarCoordinatesThrowFromTheReuseCheckWithoutChangingState()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        var far = a.Copy();
        far.X[5] += 2e13 * cell.H.M00;
        //Assert.Throws<ArgumentException>(() => { _ = list.NeedsRebuild(far.Input(cell)); }); // 261216Cl 変更前 (I23-D D87)
        Assert.True(list.NeedsRebuild(far.Input(cell)));
        Assert.Throws<ArgumentException>(() => { _ = list.Prepare(far.Input(cell), 1); });
        Assert.False(list.PreparedRebuild);
        Assert.Equal((true, 1L, 0L, 21_500), (list.HasList, list.Generation, list.BuiltAtStep, list.PairCount));
        list.Prepare(a.Input(cell), 2);
        Assert.False(list.PreparedRebuild);
        list.Discard();
    }

    /// <summary>保証の半径 (リストの r_c) より小さいカットオフの力場にも渡せる (E(R) = R·10⁻¹² + Δ は R に増加。codex2 I9-D §1.3)。
    /// 乱数の歩みで毎歩全対と一致。原子数 1・0 にも作り直せる (§4 の 5)</summary>
    [Fact] // 261216Cl 追加
    public void SmallerCutoffAndTinySystems()
    {
        var (cell, atoms) = ArFcc();
        var length = cell.H.M00;
        var small = new LennardJonesTS(new LennardJonesScale(3.0, LennardJonesScale.Argon.EpsilonEv, LennardJonesScale.Argon.MassU)); // r_c = 7.5 Å < 8.5125 Å
        var list = new VerletList(Ar.CutoffA, ArSkin);
        var random = new Random(26121609);
        int rebuilds = 0, reuses = 0;
        for (var step = 0; step < 12; step++)
        {
            if (step > 0)
                for (var i = 0; i < atoms.Count; i++)
                    atoms.MoveAndWrap(i, new(0.12 * (2 * random.NextDouble() - 1), 0.12 * (2 * random.NextDouble() - 1), 0.12 * (2 * random.NextDouble() - 1)), length);
            var view = list.Prepare(atoms.Input(cell), step);
            AssertSameAsAllPairs(small, atoms.Input(cell), view, $"step {step}");
            if (list.PreparedRebuild) rebuilds++; else reuses++;
            list.Commit();
        }
        Assert.True(rebuilds >= 2 && reuses >= 2, $"rebuilds {rebuilds}, reuses {reuses}");

        // 逆に、r_list が力場の r_c を超えていても、保証 (リストの r_c) が足りなければ力場は拒む (I9 のワークフローの T3)
        var narrow = new VerletList(small.CutoffA, 1.5); // r_list = 9.0 Å > 8.5125 Å、保証は 7.5 Å
        var narrowView = narrow.Prepare(atoms.Input(cell), 0);
        var f = new double[3 * atoms.Count];
        ArgumentException? rejected = null;
        try { Ar.Evaluate(atoms.Input(cell), narrowView, new ForceOutput(f.AsSpan(0, atoms.Count), f.AsSpan(atoms.Count, atoms.Count), f.AsSpan(2 * atoms.Count, atoms.Count))); }
        catch (ArgumentException e) { rejected = e; }
        Assert.NotNull(rejected);
        narrow.Discard();

        foreach (var (tiny, step) in new[] { (Atoms.From([new(1, 2, 3)]), 12L), (Atoms.From([]), 13L) })
        {
            var view = list.Prepare(tiny.Input(cell), step);
            Assert.True(list.PreparedRebuild);
            AssertSameAsAllPairs(Ar, tiny.Input(cell), view, $"{tiny.Count} atoms");
            list.Commit();
            Assert.Equal((0, step), (list.PairCount, list.BuiltAtStep));
            Assert.False(list.NeedsRebuild(tiny.Input(cell)));
        }
    }

    /// <summary>格子ベクトルの分を除いた移動で判定する: 一辺 12 Å で 10⁶ 個の格子ベクトルと 0.2 Å 動いた原子は 0.2 Å の移動 (2δ &gt; skin で作り直し)、
    /// 0.1 Å なら再使用。分率の差を丸めた整数で格子ベクトルを選ぶが、長さは直交座標の差から測る (I6-D の反例の式ではない)。判定の試験で、全対でも対は 0</summary>
    [Fact] // 261216Cl 追加
    public void MovementIsMeasuredModuloTheLattice()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        foreach (var (move, rebuild) in new[] { (0.1, false), (0.2, true) })
        {
            var atoms = Atoms.From([new(1, 9, 9), new(6, 9, 9)]);
            var list = new VerletList(Reduced.CutoffA, 0.3);
            list.Prepare(atoms.Input(cell), 0);
            list.Commit();
            atoms.X[0] = 1 + move - 12e6;
            Assert.Equal(rebuild, list.NeedsRebuild(atoms.Input(cell)));
            var view = list.Prepare(atoms.Input(cell), 1);
            Assert.Equal(0, AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"move {move}").PairsWithinCutoff);
            list.Commit();
        }
    }

    /// <summary>skin が丸めの余裕 E_b + E_t + 余裕より小さいと作れない。わずかに大きければ作れて、すぐ再使用できる (codex2 I8-P §4.2 の配置)</summary>
    [Fact] // 261216Cl 追加
    public void TinySkinIsRejectedOrImmediatelyReusable()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(10, 10, 10), new(7, 10, 10)]);
        var tight = new VerletList(Reduced.CutoffA, 7.83e-12);
        tight.Prepare(atoms.Input(cell), 0);
        tight.Commit();
        Assert.False(tight.NeedsRebuild(atoms.Input(cell)));
        var tooTight = new VerletList(Reduced.CutoffA, 7.7e-12);
        Assert.Throws<ArgumentException>(() => { _ = tooTight.Prepare(atoms.Input(cell), 0); });
        Assert.False(tooTight.HasList);
        Assert.False(tooTight.PreparedRebuild);
    }

    /// <summary>候補に対と基準を写した後の検査 (作った直後の判定) で失敗しても、確定したリストは不変で、元の配置で再使用でき、別の原子数でも作り直せる (codex2 I9-D §2.2・§4 の 1)。
    /// skin は TinySkin の作れる値 (7.83×10⁻¹² Å)。原子 0 を 10⁶ 個の格子ベクトルだけ遠くへ並進すると、移動は丸めだけだが遠い座標の E_t (約 10⁻⁷ Å) が skin を超える</summary>
    [Fact] // 261216Cl 追加
    public void FailedPostBuildCheckKeepsTheCommittedList()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(10, 10, 10), new(7, 10, 10)]);
        var list = new VerletList(Reduced.CutoffA, 7.83e-12);
        list.Prepare(atoms.Input(cell), 0);
        list.Commit();
        var far = atoms.Copy();
        far.X[0] += 12e6;
        Assert.Throws<ArgumentException>(() => { _ = list.Prepare(far.Input(cell), 1); });
        Assert.False(list.PreparedRebuild);
        Assert.Equal((true, 1L, 0L, 0), (list.HasList, list.Generation, list.BuiltAtStep, list.PairCount));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.False(list.PreparedRebuild);
        AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, "after the failed build");
        list.Discard();
        var three = Atoms.From([new(10, 10, 10), new(7, 10, 10), new(1, 1, 1)]);
        list.Prepare(three.Input(cell), 2);
        Assert.True(list.PreparedRebuild);
        list.Commit();
        Assert.Equal((2L, 2L), (list.Generation, list.BuiltAtStep));
    }

    /// <summary>入力の検査: 座標の長さ、セルが null</summary>
    [Fact] // 261216Cl 追加
    public void InputArraysAreChecked()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        double[] x = [1, 2], y = [1, 1], z = [1, 1], shortZ = [1];
        var list = new VerletList(Reduced.CutoffA, 0.3);
        Assert.Throws<ArgumentException>(() => { _ = list.Prepare(new ForceInput(cell, x, y, shortZ), 0); });
        Assert.Throws<ArgumentException>(() => { _ = list.NeedsRebuild(new ForceInput(cell, x, shortZ, z)); });
        Assert.Throws<ArgumentNullException>(() => { _ = list.Prepare(new ForceInput(null!, x, y, z), 0); });
        Assert.False(list.PreparedRebuild);
        list.Prepare(new ForceInput(cell, x, y, z), 0);
        list.Commit();
        Assert.Equal(1, list.PairCount);
    }

    /// <summary>LJ の対の一覧の検査 (出力を書く前): 保証の半径・原子数・範囲・辞書順・重複。生成の口の検査 (長さ・半径)。
    /// 空の一覧・対の無い i・最後の i に対が無い場合も正しく回る</summary>
    [Fact] // 261216Cl 追加
    public void PairsViewIsChecked()
    {
        var cell = Cell.Create(Matrix3d.Diagonal(12, 12, 12));
        var atoms = Atoms.From([new(1, 1, 1), new(3, 1, 1), new(3, 3, 1), new(8, 8, 8)]);
        var input = atoms.Input(cell);
        var r = Reduced.CutoffA;
        void Rejected(int[] first, int[] second, double radius, int count)
        {
            var f = Enumerable.Repeat(7.0, 12).ToArray();
            Assert.Throws<ArgumentException>(() => { Reduced.Evaluate(atoms.Input(cell), NeighborView.Pairs(first, second, radius, count), new ForceOutput(f.AsSpan(0, 4), f.AsSpan(4, 4), f.AsSpan(8, 4))); });
            Assert.All(f, v => Assert.Equal(7.0, v)); // 出力は書かれていない
        }
        Rejected([0, 0], [2, 1], r, 4); // 辞書順でない
        Rejected([0, 0], [1, 1], r, 4); // 重複
        Rejected([1], [1], r, 4); // i = j
        Rejected([2], [1], r, 4); // i > j
        Rejected([0], [4], r, 4); // j ≥ N
        Rejected([-1], [2], r, 4); // i < 0
        Rejected([0], [1], r * (1 - 1e-15), 4); // 保証が r_c に足りない
        Rejected([0], [1], r, 5); // 別の原子数の近接情報
        Assert.Throws<ArgumentException>(() => { _ = NeighborView.Pairs([0, 1], [1], r, 4); });
        foreach (var radius in new[] { double.NaN, 0, -1, double.PositiveInfinity })
            Assert.Throws<ArgumentOutOfRangeException>(() => { _ = NeighborView.Pairs([0], [1], radius, 4); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = NeighborView.Pairs([0], [1], r, -1); });

        // 必要な対 (0,1)・(1,2) を含めば全対と一致 ((0,2) は √8 Å で r_c の外。(0,3) とともに余分な対でよい)。原子 3 と最後の i に対が無い (I9-D D05)
        AssertSameAsAllPairs(Reduced, input, NeighborView.Pairs([0, 0, 0, 1], [1, 2, 3, 2], r, 4), "pairs");
        AssertSameAsAllPairs(Reduced, input, NeighborView.Pairs([0, 0, 1], [1, 2, 2], 2 * r, 4), "larger guarantee");
        // LJ は渡された対だけを数える (一覧の完全性は近接リストの責任。形式の検査を残して評価の内側だけ全対に戻す誤りを捕まえる。I9-P P12)
        var near = Atoms.From([new(1, 1, 1), new(3, 1, 1)]);
        Assert.Equal(0L, Evaluate(Reduced, near.Input(cell), NeighborView.Pairs([], [], r, 2)).Result.PairsWithinCutoff);
        Assert.Equal(1L, Evaluate(Reduced, near.Input(cell), NeighborView.Pairs([0], [1], r, 2)).Result.PairsWithinCutoff);
        var far = Atoms.From([new(1, 1, 1), new(5, 1, 1), new(9, 1, 1), new(1, 6, 6)]);
        var (empty, f0) = Evaluate(Reduced, far.Input(cell), NeighborView.Pairs([], [], r, 4), fill: 7);
        Assert.Equal((0.0, 0.0, 0L), (empty.PotentialEv, empty.VirialEv!.Value, empty.PairsWithinCutoff));
        Assert.All(f0, v => Assert.Equal(0.0, v)); // 対が無くても出力は 0 にする
    }
}
