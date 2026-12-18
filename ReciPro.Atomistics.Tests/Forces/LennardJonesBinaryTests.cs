using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Forces;

/// <summary>261218Cl 追加 (多元素化 E1、codex2 I75-P P432): 2 種の LJ。人工の対 AA (σ 2 Å・ε 0.1 eV・r_c 5 Å)・AB (混合則で σ 2.5・ε 0.2・r_c 6.25)・BB (σ 3・ε 0.4・r_c 7.5)。
/// AB を r = 2.5 Å に置くと U = 0.0032633782272 eV・W = 4.8 eV・|F| = 1.92 eV/Å (I75-P の値。q = 1、q_c = 2.5⁻⁶)</summary>
public class LennardJonesBinaryTests
{
    static readonly LjModel Model = new(new LjSpecies("Ne", new LennardJonesScale(2.0, 0.1, 20)), new LjSpecies("Xe", new LennardJonesScale(3.0, 0.4, 131)));

    static (ForceResult Result, Vec3d[] Forces) Evaluate(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions) => Evaluate(lj, cell, positions, NeighborView.AllPairs);

    static (ForceResult Result, Vec3d[] Forces) Evaluate(LennardJonesTS lj, Cell cell, IReadOnlyList<Vec3d> positions, NeighborView view)
    {
        var n = positions.Count;
        double[] x = new double[n], y = new double[n], z = new double[n], fx = new double[n], fy = new double[n], fz = new double[n];
        for (var i = 0; i < n; i++) (x[i], y[i], z[i]) = positions[i];
        var result = lj.Evaluate(new ForceInput(cell, x, y, z), view, new ForceOutput(fx, fy, fz));
        var forces = new Vec3d[n];
        for (var i = 0; i < n; i++) forces[i] = new Vec3d(fx[i], fy[i], fz[i]);
        return (result, forces);
    }

    static Cell Box(double l) => Cell.Create(Matrix3d.Diagonal(l, l, l));

    [Fact]
    public void MixingRuleAndOverrides()
    {
        Assert.Equal((2.5, 0.2), Model.Pair(0, 1));
        Assert.Equal(Model.Pair(0, 1), Model.Pair(1, 0));
        Assert.Equal((2.0, 0.1), Model.Pair(0, 0));
        Assert.Equal((3.0, 0.4), Model.Pair(1, 1));
        var tuned = new LjModel(Model.Species[0], Model.Species[1], sigmaABA: 0.94 * 2.5);
        Assert.Equal((0.94 * 2.5, 0.2), tuned.Pair(1, 0));
        Assert.Equal((2.5, 0.05), new LjModel(Model.Species[0], Model.Species[1], epsilonABEv: 0.05).Pair(0, 1));
        Assert.Throws<ArgumentException>(() => new LjModel(Model.Species[0], new LjSpecies("Ne", new LennardJonesScale(3, 0.4, 131))));
        Assert.Throws<ArgumentException>(() => new LjModel(Model.Species[0], sigmaABA: 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LjModel(Model.Species[0], Model.Species[1], sigmaABA: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Model.Pair(0, 2));
    }

    [Fact]
    public void UnlikePairAtSigmaMatchesTheAnalyticValues()
    {
        var lj = new LennardJonesTS(Model, [0, 1]);
        var (result, forces) = Evaluate(lj, Box(40), [new(0, 0, 0), new(2.5, 0, 0)]);
        Near.Absolute(0.0032633782272, result.PotentialEv, 1e-15, "U_AB");
        Near.Absolute(4.8, result.VirialEv!.Value, 1e-13, "W_AB");
        Near.Absolute(-1.92, forces[0].X, 1e-13, "F_A (repulsive at r = σ)");
        Near.Absolute(1.92, forces[1].X, 1e-13, "F_B");
        // 種の並びを入れ替えても (BA) 同じ
        var (swapped, swappedForces) = Evaluate(new LennardJonesTS(Model, [1, 0]), Box(40), [new(0, 0, 0), new(2.5, 0, 0)]);
        Assert.Equal(result.PotentialEv, swapped.PotentialEv);
        Assert.Equal(forces[0].X, swappedForces[0].X);
    }

    [Fact]
    public void EachPairUsesItsOwnCutoff()
    {
        // r = 6.5 Å: BB (r_c 7.5) だけが働き、AB (6.25)・AA (5.0) は 0
        Cell cell = Box(40);
        Vec3d[] two = [new(0, 0, 0), new(6.5, 0, 0)];
        Assert.Equal(1, Evaluate(new LennardJonesTS(Model, [1, 1]), cell, two).Result.PairsWithinCutoff);
        Assert.Equal(0, Evaluate(new LennardJonesTS(Model, [0, 1]), cell, two).Result.PairsWithinCutoff);
        Assert.Equal(0, Evaluate(new LennardJonesTS(Model, [0, 0]), cell, two).Result.PairsWithinCutoff);
        // 切断のちょうどと 1 ulp 内側 (AB)
        var ab = new LennardJonesTS(Model, [0, 1]);
        Assert.Equal(0, Evaluate(ab, cell, [new(0, 0, 0), new(6.25, 0, 0)]).Result.PairsWithinCutoff);
        Assert.Equal(1, Evaluate(ab, cell, [new(0, 0, 0), new(Math.BitDecrement(6.25), 0, 0)]).Result.PairsWithinCutoff);
    }

    [Fact]
    public void CutoffIsTheLargestPairThatCanOccur()
    {
        Assert.Equal(5.0, new LennardJonesTS(Model, [0, 0, 0]).CutoffA);
        Assert.Equal(6.25, new LennardJonesTS(Model, [0, 1, 0]).CutoffA); // B が 1 つ: BB の対は無い
        Assert.Equal(7.5, new LennardJonesTS(Model, [0, 1, 1]).CutoffA);
        Assert.Equal(5.0, new LennardJonesTS(Model).CutoffA); // null = 全原子が種 0
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(Model, [0, 2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesTS(LjModel.Single(new LennardJonesScale(2, 0.1, 20)), [0, 1]));
        var lj = new LennardJonesTS(Model, [0, 1, 1]);
        Assert.Throws<ArgumentException>(() => Evaluate(lj, Box(40), [new(0, 0, 0), new(3, 0, 0)])); // 種は 3 原子分
    }

    [Fact]
    public void SpeciesArrayIsCopied()
    {
        int[] species = [0, 1];
        var lj = new LennardJonesTS(Model, species);
        species[1] = 0;
        Assert.Equal([0, 1], lj.SpeciesByAtom!);
    }

    [Fact]
    public void SingleElementModelIsBitwiseTheOldForce()
    {
        // 従来の入口 (尺度) と単元素の模型・種の配列つきが、乱した配置でビットで同じ (標準の Ar の軌跡を変えない。I75-D D518)
        var ar = LennardJonesScale.Argon;
        var a = 4 * 5.276399659024653;
        var cell = Box(a);
        var random = new Random(261218);
        var positions = new List<Vec3d>();
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                for (int k = 0; k < 4; k++)
                    foreach (var b in (Vec3d[])[new(0, 0, 0), new(0, 0.5, 0.5), new(0.5, 0, 0.5), new(0.5, 0.5, 0)])
                        positions.Add(new Vec3d((i + b.X) * a / 4 + 0.3 * (random.NextDouble() - 0.5), (j + b.Y) * a / 4 + 0.3 * (random.NextDouble() - 0.5), (k + b.Z) * a / 4 + 0.3 * (random.NextDouble() - 0.5)));
        var old = Evaluate(new LennardJonesTS(ar, 2.5, 0.7), cell, positions);
        var single = Evaluate(new LennardJonesTS(LjModel.Single(ar), new int[positions.Count], 2.5, 0.7), cell, positions);
        Assert.Equal(old.Result, single.Result);
        Assert.Equal(old.Forces, single.Forces);
    }

    [Fact]
    public void IdenticalSpeciesGiveTheSameForcesWhateverTheAssignment()
    {
        // A と B の値を完全に同じにすると、種の割り当てを替えても力・U・W がビットで同じ (I75-P P417 の強い検査。√(ε²) = ε)
        var same = new LjModel(new LjSpecies("Ar", LennardJonesScale.Argon), new LjSpecies("Kr", LennardJonesScale.Argon));
        var cell = Box(30);
        var random = new Random(7);
        var positions = Enumerable.Range(0, 60).Select(i => new Vec3d((i % 4) * 7.4 + random.NextDouble(), (i / 4 % 4) * 7.4 + random.NextDouble(), (i / 16) * 7.4 + random.NextDouble())).ToList();
        var reference = Evaluate(new LennardJonesTS(same, new int[60]), cell, positions);
        var mixed = Evaluate(new LennardJonesTS(same, [.. Enumerable.Range(0, 60).Select(i => random.Next(2))]), cell, positions);
        Assert.Equal(reference.Result, mixed.Result);
        Assert.Equal(reference.Forces, mixed.Forces);
    }

    [Fact]
    public void ForcesAreTheEnergyGradientAndTheListMatchesAllPairs()
    {
        var random = new Random(3);
        var cell = Box(24);
        var positions = new List<Vec3d>();
        while (positions.Count < 40)
        {
            var p = new Vec3d(24 * random.NextDouble(), 24 * random.NextDouble(), 24 * random.NextDouble());
            if (positions.All(q => Distance(cell, p, q) > 2.6)) positions.Add(p);
        }
        int[] species = [.. Enumerable.Range(0, 40).Select(i => i % 3 == 0 ? 1 : 0)];
        var lj = new LennardJonesTS(Model, species);
        var (result, forces) = Evaluate(lj, cell, positions);
        const double h = 1e-5;
        for (var i = 0; i < 40; i += 7)
        {
            var plus = positions.ToList(); plus[i] += new Vec3d(h, 0, 0);
            var minus = positions.ToList(); minus[i] -= new Vec3d(h, 0, 0);
            var fd = -(Evaluate(lj, cell, plus).Result.PotentialEv - Evaluate(lj, cell, minus).Result.PotentialEv) / (2 * h);
            Near.Absolute(fd, forces[i].X, 1e-6 + 1e-5 * Math.Abs(fd), $"F_x of atom {i}");
        }
        // 最大の r_c + skin で作った近接リストは全対と同じ
        var list = new VerletList(lj.CutoffA, 0.5);
        double[] x = [.. positions.Select(p => p.X)], y = [.. positions.Select(p => p.Y)], z = [.. positions.Select(p => p.Z)];
        var view = list.Prepare(new ForceInput(cell, x, y, z), 0);
        var (listed, listedForces) = Evaluate(lj, cell, positions, view);
        Near.Absolute(result.PotentialEv, listed.PotentialEv, 1e-12, "U");
        Assert.Equal(result.PairsWithinCutoff, listed.PairsWithinCutoff);
        for (var i = 0; i < 40; i++) Near.Absolute(forces[i].X, listedForces[i].X, 1e-12, $"F_x {i}");
        // 最小の r_c (AA) で作ったリストは保証が足りず拒まれる
        var shortList = new VerletList(5.0, 0.5);
        Assert.Throws<ArgumentException>(() => Evaluate(lj, cell, positions, shortList.Prepare(new ForceInput(cell, x, y, z), 0)));
    }

    static double Distance(Cell cell, Vec3d a, Vec3d b)
    {
        var l = cell.H.M00;
        double dx = a.X - b.X, dy = a.Y - b.Y, dz = a.Z - b.Z;
        dx -= l * Math.Round(dx / l); dy -= l * Math.Round(dy / l); dz -= l * Math.Round(dz / l);
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}
