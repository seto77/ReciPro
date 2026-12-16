namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 単原子の面心立方 (FCC) の超格子を作る。
/// 原子の並び (= ID) は次で固定する (初期速度の乱数の割り当て・参照値がこの順に依存するので変えない)。
/// a/2 を単位とする整数座標 (x, y, z) を各方向 0〜2nₖ−1 で回し、x+y+z が偶数の点を採る。z が最も速く、次に y、最後に x が変わる。
/// 採った順に 0 から ID を振り、直交座標は (a/2)·(x, y, z)。セルは diag(nₓa, n_y a, n_z a)</summary>
public static class FccLattice
{
    /// <summary>261216Cl 追加: 作れる原子数の上限 (配列の大きさとして安全な範囲)</summary>
    public const int MaxAtoms = 1 << 26;

    /// <summary>261216Cl 追加: 格子定数 a (Å)、各方向の単位胞の数 (nₓ, n_y, n_z) の FCC。原子数は 4nₓn_y n_z</summary>
    public static LatticeConfiguration Build(double latticeConstantA, int nx, int ny, int nz)
    {
        if (!(double.IsFinite(latticeConstantA) && latticeConstantA > 0)) throw new ArgumentOutOfRangeException(nameof(latticeConstantA), latticeConstantA, "Lattice constant must be positive and finite.");
        if (nx < 1 || ny < 1 || nz < 1) throw new ArgumentOutOfRangeException(nameof(nx), $"Repetitions must be at least 1 ({nx}, {ny}, {nz}).");
        // 261216Cl 変更 (M1d): 4L * nx * ny * nz では long を超えうる (2²¹ の 3 乗で 0 に戻り、長さ 0 の配列に書こうとした。2³⁰ では原子 0 個の FCC を返した。codex2 I3-D R02・I3-P P03)。
        // 正の int 3 つと 4 の積は Int128 に必ず収まる。上限を通れば 2nₖ なども int に収まる
        var count = (Int128)4 * nx * ny * nz;
        if (count > MaxAtoms) throw new ArgumentOutOfRangeException(nameof(nx), $"Too many atoms ({count}).");

        var cell = Cell.Create(Matrix3d.Diagonal(nx * latticeConstantA, ny * latticeConstantA, nz * latticeConstantA));
        var half = latticeConstantA / 2;
        var positions = new Vec3d[(int)count]; // 261216Cl 変更 (M1d)
        var id = 0;
        for (var x = 0; x < 2 * nx; x++)
            for (var y = 0; y < 2 * ny; y++)
                for (var z = 0; z < 2 * nz; z++)
                    if (((x + y + z) & 1) == 0)
                        positions[id++] = new Vec3d(half * x, half * y, half * z);
        return new LatticeConfiguration(cell, positions);
    }
}

/// <summary>261216Cl 追加: セルと原子の位置 (Å)。配列の添字が原子の ID</summary>
public sealed record LatticeConfiguration(Cell Cell, Vec3d[] PositionsA);
