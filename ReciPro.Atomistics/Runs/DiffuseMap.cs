using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261219Cl 追加 (A3a、設計書 §8.19、codex2 I84-D D595・D600): 散漫の図に使う配置の組 (窓を開いた時点で固定する。延長の間引きや Shuffle again で替えない)。
/// Available は区間の (b, ThroughStep] にあった保持の枚数、Frames は採った枚数 (多ければ等間隔に間引いた、決定的な選び方)</summary>
internal sealed record DiffuseSample(RunSegment Segment, long BaseStep, long ThroughStep, int Available, IReadOnlyList<ConfigurationFrame> Frames)
{
    /// <summary>261219Cl 追加: view の (b, throughStep] のフレームを選ぶ。少なすぎれば InvalidOperationException</summary>
    public static DiffuseSample Select(ConfigurationView view, long throughStep, int maxFrames = DiffuseMap.MaxFrames)
    {
        if (view.Segment is not (RunSegment.LowStatistics or RunSegment.HighStatistics)) throw new ArgumentException("Only a statistics interval has a diffuse map.", nameof(view));
        ArgumentOutOfRangeException.ThrowIfLessThan(maxFrames, DiffuseMap.MinimumFrames);
        var all = new List<ConfigurationFrame>();
        for (var j = 0; j < view.Count; j++)
            if (view[j].Step > view.BaseStep && view[j].Step <= throughStep) all.Add(view[j]);
        if (all.Count < DiffuseMap.MinimumFrames)
            throw new InvalidOperationException($"The interval holds {all.Count} stored configurations up to step {throughStep:N0}; at least {DiffuseMap.MinimumFrames} are needed.");
        var chosen = all;
        if (all.Count > maxFrames)
        {
            chosen = new List<ConfigurationFrame>(maxFrames);
            for (var j = 0; j < maxFrames; j++) chosen.Add(all[(int)((long)j * all.Count / maxFrames)]);
        }
        return new DiffuseSample(view.Segment, view.BaseStep, throughStep, all.Count, chosen.AsReadOnly());
    }
}

/// <summary>261219Cl 追加 (A3a、設計書 §1.5「シャッフル」「独立変位の対照」・§8.19、codex2 I84): 親の (hk0) 面の強度の図と Bragg の強度。
/// 添字は超格子の指数 H, K ∈ [−M, M] で <c>(K + M)·Size + (H + M)</c>。規格化 (I84-D §2): pᵢ = wᵢ/Σw、zᵢ = exp(−2πi G·sᵢ)、S = Σ pᵢzᵢ、
/// Coherent = N|S̄|²、Diffuse = N⟨|S − S̄|²⟩ (分母は標本数、シャッフル後も元の S̄ を共通に使う)、Independent = N Σ pᵢ²(1 − |z̄ᵢ|²)。原点は Coherent = N、散漫 0</summary>
internal sealed record DiffuseMapResult(RunSegment Segment, long BaseStep, long ThroughStep, int CellsPerEdge, int HalfWidth, int Available, int FrameCount, int ShuffleNumber,
    bool Weighted, double[] Coherent, double[] CoherentShuffled, double[] Diffuse, double[] DiffuseShuffled, double[] DiffuseIndependent)
{
    /// <summary>261219Cl 追加: 一辺の点の数 2M + 1</summary>
    public int Size => 2 * HalfWidth + 1;

    /// <summary>261219Cl 追加: 親の指数の範囲 (±M/nc)</summary>
    public double ParentRange => (double)HalfWidth / CellsPerEdge;

    /// <summary>261219Cl 追加: 超格子の指数 (H, K) の値</summary>
    public double At(double[] map, int h, int k) => map[(k + HalfWidth) * Size + h + HalfWidth];
}

/// <summary>261219Cl 追加 (A3a): 固定した配置の組から、MD の散漫・原子ごとに独立にフレームを並べ替えた (シャッフル) 後の散漫・独立変位の対照を計算する。
/// 変位は観測者 (<see cref="HeatingObserver"/>) と同じ: 超格子の分率 sᵢ = H⁻¹rᵢ + (像 − 原子 0 の像) − s⁰ᵢ から、そのフレームの質量の重心を引いた uᵢ(t)。
/// シャッフルは原子ごとの置換 πᵢ (乱数の系列 4。原子 ID の順に Fisher–Yates、xyz と全点で共有) で uᵢ(πᵢ(t)) を並べる (並べた後は重心を引き直さない)。
/// 置換は全単射なので原子ごとの位相の平均 z̄ᵢ と平均振幅 S̄ は丸めの範囲で変わらず (Bragg は同じ)、原子間の相関から来る散漫だけが変わる。
/// 置換について平均すると、シャッフル後の散漫の期待値は独立変位の対照に等しい (1 回のシャッフルでは一致しない。I84-D §3)。
/// 独立変位の対照は各原子の変位の分布 (ガウスとは限らない) を保って原子間を独立にした値で、ADP だけで決まる値ではない (D596)。
/// 散漫は時間変動からの成分だけ: 固溶体の固定した元素の配置や静的なずれによる強度は時間平均の振幅の側に入る (D604)</summary>
internal static class DiffuseMap
{
    /// <summary>261219Cl 追加: 使うフレームの上限 (多ければ等間隔に間引く)</summary>
    public const int MaxFrames = 512;

    /// <summary>261219Cl 追加: 使うフレームの下限</summary>
    public const int MinimumFrames = 16;

    /// <summary>261219Cl 追加: 親の指数の範囲の既定 (±4)</summary>
    public const int DefaultParentRange = 4;

    /// <summary>261219Cl 追加 (I89-D D653、Compute から出した): 原子ごとの置換の逆 τᵢ = πᵢ⁻¹。target[i][t] は、元のフレーム t の原子 i の寄与を足すシャッフル後のフレーム。
    /// 系列 4 (Shuffle) の乱数で原子 0 から順に Fisher–Yates を shuffleNumber 回 (前の回の乱数を読み飛ばすため、毎回最初から作り直す)</summary>
    internal static int[][] ShuffleTargets(ulong seed, int atoms, int frames, int shuffleNumber, CancellationToken cancellation = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(shuffleNumber, 1); // 261219Cl 追加 (I90-D D666): 0 回では置換にならない
        var target = new int[atoms][];
        var order = new int[frames];
        var random = RandomStream.Create(seed, RandomStreams.Shuffle);
        for (var i = 0; i < atoms; i++) target[i] = new int[frames];
        for (var round = 0; round < shuffleNumber; round++)
        {
            cancellation.ThrowIfCancellationRequested(); // 各 round で取り消しを見る (I85-D D617)
            for (var i = 0; i < atoms; i++)
            {
                for (var t = 0; t < frames; t++) order[t] = t;
                for (var t = frames - 1; t > 0; t--)
                {
                    var j = (int)(random.NextUInt64() % (ulong)(t + 1));
                    (order[t], order[j]) = (order[j], order[t]);
                }
                for (var t = 0; t < frames; t++) target[i][order[t]] = t; // シャッフル後のフレーム t は元のフレーム order[t] = πᵢ(t)
            }
        }
        return target;
    }

    /// <summary>261219Cl 追加: 固定した配置の組から計算する。shuffleNumber は何回目のシャッフルか (1 から。系列 4 を順に進める)。progress は 0〜1</summary>
    public static DiffuseMapResult Compute(StandardHeatingPlan plan, DiffuseSample sample, int shuffleNumber = 1, int parentRange = DefaultParentRange,
        CancellationToken cancellation = default, IProgress<double>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(sample);
        ArgumentOutOfRangeException.ThrowIfLessThan(shuffleNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(parentRange, 1);
        var n = plan.AtomCount;
        var frames = sample.Frames.Count;
        if (frames < MinimumFrames) throw new ArgumentException($"The sample holds {frames} configurations; at least {MinimumFrames} are needed.", nameof(sample));
        foreach (var f in sample.Frames)
            if (f.AtomCount != n) throw new ArgumentException($"A configuration has {f.AtomCount} atoms; the plan has {n}.", nameof(sample));
        var nc = plan.CellsPerEdge;
        var m = checked(nc * parentRange);
        var size = 2 * m + 1;
        var points = size * size;

        // 基準の格子点・質量・重み pᵢ = wᵢ/Σw (単元素は 1/N。質量が違えば質量)
        var (lattice, species) = plan.Build();
        var scale = nc * plan.LatticeConstantA;
        var s0 = new Vec3d[n];
        for (var i = 0; i < n; i++) s0[i] = lattice.PositionsA[i] / scale;
        var mass = plan.MassesU(species);
        //var totalMass = mass.Sum(); // 261219Cl 変更前
        var totalSum = new CompensatedSum(); // 261219Cl 変更 (I85-D D615): 観測者 (StructureProbe) と同じ補償和
        foreach (var x in mass) totalSum.Add(x);
        var totalMass = totalSum.Value;
        var weighted = Array.Exists(mass, x => x != mass[0]);
        var p = new double[n];
        for (var i = 0; i < n; i++) p[i] = weighted ? mass[i] / totalMass : 1.0 / n;

        // 重心を引いた分率の変位 (観測者と同じ。像は原子 0 からの差を long で。D599)。
        // 261219Cl 変更 (I85-D D615): 位相に使う座標は観測者と同じく折り返した分率 s から c − round(c) を引く (大きな像の差を足してから格子点を足し戻すと下位桁を失う。整数の差は位相を変えない)
        var ux = new double[frames][];
        var uy = new double[frames][];
        for (var t = 0; t < frames; t++)
        {
            cancellation.ThrowIfCancellationRequested();
            var f = sample.Frames[t];
            var inverse = Cell.Create(f.H).InverseH;
            var r = f.PositionsA;
            var img = f.Images;
            var (dx, dy) = (new double[n], new double[n]);
            var (wx, wy) = (new double[n], new double[n]); // 261219Cl 追加 (I85-D D615): 折り返した分率
            CompensatedSum cx = new(), cy = new();
            for (var i = 0; i < n; i++)
            {
                var s = inverse * new Vec3d(r[3 * i], r[3 * i + 1], r[3 * i + 2]);
                (dx[i], dy[i]) = (s.X - s0[i].X + ((long)img[3 * i] - img[0]), s.Y - s0[i].Y + ((long)img[3 * i + 1] - img[1]));
                (wx[i], wy[i]) = (s.X, s.Y);
                if (!(double.IsFinite(dx[i]) && double.IsFinite(dy[i]) && double.IsFinite(s.Z))) throw new InvalidOperationException($"Atom {i + 1} has a non-finite position at step {f.Step}.");
                cx.Add(mass[i] * dx[i]);
                cy.Add(mass[i] * dy[i]);
            }
            double c0 = cx.Value / totalMass, c1 = cy.Value / totalMass;
            //for (var i = 0; i < n; i++) (dx[i], dy[i]) = (dx[i] - c0, dy[i] - c1); // 261219Cl 変更前
            double p0 = c0 - Math.Round(c0), p1 = c1 - Math.Round(c1);
            for (var i = 0; i < n; i++) (dx[i], dy[i]) = (wx[i] - p0, wy[i] - p1);
            (ux[t], uy[t]) = (dx, dy);
        }

        // 原子ごとの置換の逆 τᵢ = πᵢ⁻¹: 元のフレーム t の原子 i の寄与は、シャッフル後のフレーム τᵢ(t) へ足す (位相は一度だけ計算する。D607)
        //var target = new int[n][]; // 261219Cl 変更前 (I89-D D653: 置換の組み立てを ShuffleTargets へ出して直接試す)
        //var order = new int[frames];
        //var random = RandomStream.Create(plan.Seed, RandomStreams.Shuffle);
        //for (var i = 0; i < n; i++) target[i] = new int[frames];
        //for (var round = 0; round < shuffleNumber; round++)
        //{
        //    cancellation.ThrowIfCancellationRequested(); // 261219Cl 追加 (I85-D D617): 各 round で取り消しを見る
        //    for (var i = 0; i < n; i++)
        //    {
        //        for (var t = 0; t < frames; t++) order[t] = t;
        //        for (var t = frames - 1; t > 0; t--)
        //        {
        //            var j = (int)(random.NextUInt64() % (ulong)(t + 1));
        //            (order[t], order[j]) = (order[j], order[t]);
        //        }
        //        for (var t = 0; t < frames; t++) target[i][order[t]] = t; // シャッフル後のフレーム t は元のフレーム order[t] = πᵢ(t)
        //    }
        //}
        var target = ShuffleTargets(plan.Seed, n, frames, shuffleNumber, cancellation); // 261219Cl 変更 (I89-D D653)

        // 振幅 S(t) と S′(t) を全フレーム分持つ (フレーム × 点 × 2)。原子ごとの位相の和 Σₜ zᵢ も (原子 × 点)
        var sRe = new double[(long)frames * points];
        var sIm = new double[(long)frames * points];
        var shRe = new double[(long)frames * points];
        var shIm = new double[(long)frames * points];
        var zRe = new double[(long)n * points];
        var zIm = new double[(long)n * points];
        var exRe = new double[n * size];
        var exIm = new double[n * size];
        var eyRe = new double[n * size];
        var eyIm = new double[n * size];
        var options = new ParallelOptions { CancellationToken = cancellation, MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 2, 1, 8) };
        for (var t = 0; t < frames; t++)
        {
            cancellation.ThrowIfCancellationRequested();
            for (var i = 0; i < n; i++)
            {
                //Powers(s0[i].X + ux[t][i], exRe, exIm, i * size); // 261219Cl 変更前 (I85-D D615: ux・uy は位相の座標そのもの)
                //Powers(s0[i].Y + uy[t][i], eyRe, eyIm, i * size);
                Powers(ux[t][i], exRe, exIm, i * size);
                Powers(uy[t][i], eyRe, eyIm, i * size);
            }
            var frame = (long)t * points;
            Parallel.For(0, size, options, row =>
            {
                var o = row * size;
                for (var i = 0; i < n; i++)
                {
                    double yr = eyRe[i * size + row], yi = eyIm[i * size + row], pi = p[i];
                    var b = i * size;
                    var a = (long)i * points + o;
                    var f0 = frame + o;
                    var f1 = (long)target[i][t] * points + o;
                    for (var h = 0; h < size; h++)
                    {
                        double er = exRe[b + h] * yr - exIm[b + h] * yi, ei = exRe[b + h] * yi + exIm[b + h] * yr;
                        sRe[f0 + h] += pi * er;
                        sIm[f0 + h] += pi * ei;
                        shRe[f1 + h] += pi * er;
                        shIm[f1 + h] += pi * ei;
                        zRe[a + h] += er;
                        zIm[a + h] += ei;
                    }
                }
            });
            progress?.Report((t + 1) / (frames + 1.0));
        }

        // 平均と中心化した二乗平均 (大きい値どうしの引き算を避ける。D597)
        var coherent = new double[points];
        var coherentShuffled = new double[points];
        var diffuse = new double[points];
        var diffuseShuffled = new double[points];
        var independent = new double[points];
        Parallel.For(0, points, options, q =>
        {
            CompensatedSum mr = new(), mi = new(), mr2 = new(), mi2 = new();
            for (var t = 0; t < frames; t++)
            {
                mr.Add(sRe[(long)t * points + q]);
                mi.Add(sIm[(long)t * points + q]);
                mr2.Add(shRe[(long)t * points + q]);
                mi2.Add(shIm[(long)t * points + q]);
            }
            double re = mr.Value / frames, im = mi.Value / frames, re2 = mr2.Value / frames, im2 = mi2.Value / frames;
            coherent[q] = n * (re * re + im * im);
            coherentShuffled[q] = n * (re2 * re2 + im2 * im2);
            CompensatedSum d = new(), d2 = new();
            for (var t = 0; t < frames; t++)
            {
                double ar = sRe[(long)t * points + q] - re, ai = sIm[(long)t * points + q] - im;
                double br = shRe[(long)t * points + q] - re, bi = shIm[(long)t * points + q] - im; // 共通の平均 S̄ (元の並び)
                d.Add(ar * ar + ai * ai);
                d2.Add(br * br + bi * bi);
            }
            diffuse[q] = n * d.Value / frames;
            diffuseShuffled[q] = n * d2.Value / frames;
            var x = new CompensatedSum();
            for (var i = 0; i < n; i++)
            {
                double zr = zRe[(long)i * points + q] / frames, zi = zIm[(long)i * points + q] / frames;
                x.Add(p[i] * p[i] * Math.Max(0, 1 - (zr * zr + zi * zi))); // |zᵢ| = 1 なので ⟨|zᵢ − z̄ᵢ|²⟩ = 1 − |z̄ᵢ|²
            }
            independent[q] = n * x.Value;
        });
        progress?.Report(1);
        return new DiffuseMapResult(sample.Segment, sample.BaseStep, sample.ThroughStep, nc, m, sample.Available, frames, shuffleNumber, weighted,
            coherent, coherentShuffled, diffuse, diffuseShuffled, independent);

        // exp(−2πi k x) (k = −M..M) を offset から書く。k = ±1 は SinCos、ほかは掛け算で (誤差は M·2⁻⁵³ の程度)
        void Powers(double x, double[] re, double[] im, int offset)
        {
            var (sin, cos) = Math.SinCos(-2 * Math.PI * (x - Math.Round(x)));
            re[offset + m] = 1;
            im[offset + m] = 0;
            double r = 1, s = 0;
            for (var k = 1; k <= m; k++)
            {
                (r, s) = (r * cos - s * sin, r * sin + s * cos);
                (re[offset + m + k], im[offset + m + k]) = (r, s);
                (re[offset + m - k], im[offset + m - k]) = (r, -s);
            }
        }
    }
}
