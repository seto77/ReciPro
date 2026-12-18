using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Model;

/// <summary>261218Cl 追加 (多元素化 E2、作者 12-18「規則合金 (L1₂・B2) まで」): 立方の超格子の種類。どれも格子定数 1 つ (等方 NPT のまま)</summary>
public enum LatticeKind
{
    /// <summary>単元素の FCC (従来の標準)</summary>
    Fcc,
    /// <summary>FCC の置換型固溶体 (B の個数を先に決めて乱数で割り当てる)</summary>
    SolidSolution,
    /// <summary>L1₂ (Cu₃Au 型)。角 (0,0,0) が B、面心 3 つが A</summary>
    L12,
    /// <summary>B2 (CsCl 型)。(0,0,0) が A、(½,½,½) が B</summary>
    B2,
}

/// <summary>261218Cl 追加 (多元素化 E2、codex2 I75-D D517・D521・I75-P P431): 立方の超格子 (セル diag(nc·a)) と原子 ID ごとの種の番号 (0 = A、1 = B)。
/// FCC・固溶体・L1₂ の原子の並び (= ID) は <see cref="FccLattice.Build"/> と同じ (a/2 を単位の整数座標で z が最も速い)。
/// B2 も同じ回し方で、x・y・z の偶奇がそろう点 (すべて偶数 = A、すべて奇数 = B) を採る。
/// 固溶体は B の個数 round(x_B·N) を先に決め、系列 <see cref="RandomStreams.Arrangement"/> の部分 Fisher–Yates で ID を選ぶ (古典的な遊びの模型なので、剰余の偏りは気にしない)</summary>
public static class CubicLattice
{
    /// <summary>261218Cl 追加: 単位胞の原子数 (FCC・固溶体・L1₂ は 4、B2 は 2)</summary>
    public static int AtomsPerCell(LatticeKind kind) => kind == LatticeKind.B2 ? 2 : 4;

    /// <summary>261218Cl 追加: 種の数 (FCC は 1、ほかは 2)</summary>
    public static int SpeciesCount(LatticeKind kind) => kind == LatticeKind.Fcc ? 1 : 2;

    /// <summary>261218Cl 追加: 既定の観測の対の 2 原子目 (原子 0 の最近接。FCC 系は nc = (0, a/2, a/2)、B2 は nc² = (a/2, a/2, a/2) の B)</summary>
    public static int DefaultPairB(LatticeKind kind, int nc) => kind == LatticeKind.B2 ? nc * nc : nc;

    /// <summary>261218Cl 追加 (I78-D D556): 種ごとの原子数 (配置を作らずに式で。FCC は [N]、L1₂ は [3N/4, N/4]、B2 は [N/2, N/2]、固溶体は [N − round(xN), round(xN)])</summary>
    public static int[] SpeciesCounts(LatticeKind kind, int atomCount, double fractionB = 0) => kind switch
    {
        LatticeKind.Fcc => [atomCount],
        LatticeKind.L12 => [atomCount - atomCount / 4, atomCount / 4],
        LatticeKind.B2 => [atomCount / 2, atomCount / 2],
        LatticeKind.SolidSolution => SolidSolutionCount(fractionB, atomCount) is var b ? [atomCount - b, b] : [],
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown lattice."),
    };

    /// <summary>261218Cl 追加 (I76-D D540): 固溶体の B の個数 round(x·N)。1 個以上 N − 1 個以下でなければ (丸めで単元素になる) ArgumentOutOfRangeException</summary>
    public static int SolidSolutionCount(double fractionB, int atomCount)
    {
        if (!(fractionB > 0 && fractionB < 1)) throw new ArgumentOutOfRangeException(nameof(fractionB), fractionB, "The fraction of B in a solid solution must be between 0 and 1.");
        var count = (int)Math.Round(fractionB * atomCount, MidpointRounding.AwayFromZero);
        if (count < 1 || count >= atomCount) throw new ArgumentOutOfRangeException(nameof(fractionB), fractionB, $"{count} of {atomCount} atoms would be B; a solid solution needs both elements.");
        return count;
    }

    /// <summary>261218Cl 追加: 格子定数 a (Å)・各方向 nc 個の単位胞の超格子と種の番号。fractionB と seed は固溶体だけが使う (0 &lt; x_B &lt; 1)</summary>
    public static (LatticeConfiguration Lattice, int[] Species) Build(LatticeKind kind, double latticeConstantA, int nc, double fractionB = 0, ulong seed = 0)
    {
        if (kind != LatticeKind.B2)
        {
            var fcc = FccLattice.Build(latticeConstantA, nc, nc, nc);
            var n = fcc.PositionsA.Length;
            var species = new int[n];
            if (kind == LatticeKind.L12)
            {
                var id = 0;
                for (var x = 0; x < 2 * nc; x++)
                    for (var y = 0; y < 2 * nc; y++)
                        for (var z = 0; z < 2 * nc; z++)
                            if (((x + y + z) & 1) == 0)
                                species[id++] = (x & 1) == 0 && (y & 1) == 0 && (z & 1) == 0 ? 1 : 0;
            }
            else if (kind == LatticeKind.SolidSolution)
            {
                if (!(fractionB > 0 && fractionB < 1)) throw new ArgumentOutOfRangeException(nameof(fractionB), fractionB, "The fraction of B in a solid solution must be between 0 and 1.");
                var count = SolidSolutionCount(fractionB, n);
                var ids = new int[n];
                for (var i = 0; i < n; i++) ids[i] = i;
                var random = RandomStream.Create(seed, RandomStreams.Arrangement);
                for (var k = 0; k < count; k++)
                {
                    var j = k + (int)(random.NextUInt64() % (ulong)(n - k));
                    (ids[k], ids[j]) = (ids[j], ids[k]);
                    species[ids[k]] = 1;
                }
            }
            else if (kind != LatticeKind.Fcc) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown lattice.");
            return (fcc, species);
        }

        if (!(double.IsFinite(latticeConstantA) && latticeConstantA > 0)) throw new ArgumentOutOfRangeException(nameof(latticeConstantA), latticeConstantA, "Lattice constant must be positive and finite.");
        if (nc < 1 || (Int128)2 * nc * nc * nc > FccLattice.MaxAtoms) throw new ArgumentOutOfRangeException(nameof(nc), nc, "Unit cells per edge are out of range.");
        var cell = Cell.Create(Matrix3d.Diagonal(nc * latticeConstantA, nc * latticeConstantA, nc * latticeConstantA));
        var half = latticeConstantA / 2;
        var positions = new Vec3d[2 * nc * nc * nc];
        var b2 = new int[positions.Length];
        var k2 = 0;
        for (var x = 0; x < 2 * nc; x++)
            for (var y = 0; y < 2 * nc; y++)
                for (var z = 0; z < 2 * nc; z++)
                    if ((x & 1) == (y & 1) && (y & 1) == (z & 1))
                    {
                        b2[k2] = x & 1;
                        positions[k2++] = new Vec3d(half * x, half * y, half * z);
                    }
        return (new LatticeConfiguration(cell, positions), b2);
    }
}
