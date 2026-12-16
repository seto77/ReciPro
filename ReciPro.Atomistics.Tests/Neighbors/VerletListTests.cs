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
        var scale = Math.Max(1, fAll.Max(Math.Abs));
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
        Assert.Throws<ArgumentOutOfRangeException>(() => new VerletList(1e200, 1)); // r_list² が桁あふれ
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
    /// 0.149999999995 は再使用、0.1499999999958 は丸めの項 8u·Σm まで入れて作り直し、0.149999999996 は E_b・E_t・余裕の項で作り直し、0.2 は有効な対が 1 つ。
    /// 判定の規約を固定する試験 (誤差の項を落とすと必ず力が誤るという意味ではない)。式の演算の順を変えたら値を作り直す</summary>
    [Theory] // 261216Cl 追加
    [InlineData(0.149999999995, false)]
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
    /// 遠い成分を x・y・z のそれぞれに置く (a を 1 成分だけから取る誤りを捕まえる)</summary>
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
        atoms.X[0] = axis == 0 ? 12_000_001 + 0.14999992 : 1 + 0.14999992;
        if (axis == 1) atoms.Y[0] += 12_000_000;
        if (axis == 2) atoms.Z[0] += 12_000_000;
        atoms.X[1] = 3.8 - 0.14999992;
        Assert.True(list.NeedsRebuild(atoms.Input(cell)));
        var view = list.Prepare(atoms.Input(cell), 1);
        Assert.True(list.PreparedRebuild);
        AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"far coordinates on axis {axis}");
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

    /// <summary>悪条件のセル (反例 ②、真の幅 5.0001) で、作るときは確かめる道 (R = r_list)、評価は別の R の RoundingImage。2 原子の組を散らし、乱数の歩みで毎歩全対と一致</summary>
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

    /// <summary>境界を越えて折り返した原子・格子ベクトルだけ並進した原子 (折り返さない座標) は、移動に数えず作り直さない (整数像なしで。型の説明の証明)</summary>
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

    /// <summary>同じ H の別の Cell は再使用、H の 1 成分が 1 ulp でも違えば作り直す、同じ体積のせん断も作り直す (M2a は伸縮での再使用をしない。I8-D §1.1)</summary>
    [Fact] // 261216Cl 追加
    public void EquivalentCellAndChangedCell()
    {
        var (cell, a) = ArFcc();
        var list = new VerletList(Ar.CutoffA, ArSkin);
        list.Prepare(a.Input(cell), 0);
        list.Commit();
        Assert.False(list.NeedsRebuild(a.Input(Cell.Create(cell.H))));
        var l = cell.H.M00;
        Assert.True(list.NeedsRebuild(a.Input(Cell.Create(Matrix3d.Diagonal(Math.BitIncrement(l), l, l)))));
        Assert.True(list.NeedsRebuild(a.Input(Cell.Create(Matrix3d.FromRows(new(l, 1e-3, 0), new(0, l, 0), new(0, 0, l))))));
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

    /// <summary>格子ベクトルの分を除いた移動で判定する: 一辺 12 Å で 10⁶ 個の格子ベクトルと 0.2 Å 動いた原子は 0.2 Å の移動 (2δ &gt; skin で作り直し)、
    /// 0.1 Å なら再使用。分率の差を丸めた整数で格子ベクトルを選ぶが、長さは直交座標の差から測る (I6-D の反例の式ではない)</summary>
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
            AssertSameAsAllPairs(Reduced, atoms.Input(cell), view, $"move {move}");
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

        // 必要な対 (0,1)・(0,2)・(1,2) を含めば全対と一致。原子 3 と最後の i に対が無い。余分な対 (0,3) はよい
        AssertSameAsAllPairs(Reduced, input, NeighborView.Pairs([0, 0, 0, 1], [1, 2, 3, 2], r, 4), "pairs");
        AssertSameAsAllPairs(Reduced, input, NeighborView.Pairs([0, 0, 1], [1, 2, 2], 2 * r, 4), "larger guarantee");
        var far = Atoms.From([new(1, 1, 1), new(5, 1, 1), new(9, 1, 1), new(1, 6, 6)]);
        var (empty, f0) = Evaluate(Reduced, far.Input(cell), NeighborView.Pairs([], [], r, 4), fill: 7);
        Assert.Equal((0.0, 0.0, 0L), (empty.PotentialEv, empty.VirialEv!.Value, empty.PairsWithinCutoff));
        Assert.All(f0, v => Assert.Equal(0.0, v)); // 対が無くても出力は 0 にする
    }
}
