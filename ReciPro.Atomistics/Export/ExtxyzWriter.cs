using System.Globalization;
using System.Security.Cryptography;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-1): 書いたフレームの数・バイト数と、書いたバイト列全体の SHA-256</summary>
internal sealed record ExtxyzWriteResult(long FrameCount, long Bytes, byte[] Sha256);

/// <summary>261217Cl 追加 (A2a-1、設計書 §1「extxyz の交換規約」・§8.12「A2」、codex2 P2 §1・I48-D D259・D264・D265・D270・I48-P P226〜P230・P234): 保持した配置を extxyz で Stream へ逐次に書く
/// (全体を溜めない。SHA-256 は書いたバイト列から書きながら)。UTF-8 (実際は ASCII だけ)・BOM なし・改行 LF、数値は InvariantCulture の最短の往復表現 (ビットで戻る)。
/// 1 フレーム = 原子数の行・注釈の行・原子ごとの行。注釈の行のキーは次の順:
/// Lattice (H の列 a・b・c の 9 数、Å。ASE の atoms.cell の行が a・b・c)・Properties・pbc="T T T"・Time (fs = Step × rp_dt_fs)・Step・rp_version=1・rp_run・rp_export (Guid の D 形式)・
/// rp_frame (0 から)・rp_frame_count・rp_kind=md・rp_role (歩 0 は initial、ほかは trajectory = 表示の倍率や像の選び直しをしていない MD の物理配置。I48-P P229)・
/// rp_segment (initial・low_equilibration・low_statistics・high_equilibration・high_statistics)・歩 0 以外は rp_segment_base (b)・rp_stride (その窓の実効の間隔)・
/// rp_dt_fs・rp_pos_unit=A・rp_time_unit=fs・rp_wrapped=T (積分器の折り返しの規則。分率は帯 [−η, 1 + η] の中。I48-P P226)・
/// 歩 0 以外は区間の目標 rp_target_K・rp_target_eVA3 (区間の条件なので熱力学の標本が無くても)・
/// 同じ (区間, b, 歩) の熱力学の標本があるときだけ energy (全系の U = N·原子あたり)・rp_kinetic_eV (N·K)・rp_total_eV (その 2 つの和。浴の仕事を含めない)・rp_temp_K・
/// rp_pressure_eVA3 ((2K + W)/(3V)、圧縮が正。取得できたときだけ)。標本の無い歩は省く (0・NaN で埋めない)。
/// 原子の行は ID の順 (ID = 添字 + 1 = FCC の列挙の番号) に「元素 x y z id 像x 像y 像z [質量]」。位置は折り返した直交座標 (Å)、像は整数像 (連続した位置 = 位置 + H·像)。
/// 速度・力・応力は書かない (フレームに無い)。取り消しは下の I49 のとおり (途中まで書いたストリームの扱いは呼び手。2 つのファイルの公開は A2a-2)。
/// 261217Cl 追加 (I49): 非有限の値 (位置・H・熱力学) に当たれば、そこで InvalidOperationException (それまでのバイトは output に残る)。
/// 261217Cl 追加 (codex2 I49-P P237): 自分の読み手が拒むフレームも書かない (H は <see cref="Cell.Create"/> が受け、分率は積分器の折り返しの帯の中。座標を直さずに InvalidOperationException)。
/// 261217Cl 追加 (I50-P P245・I50-D D286): 負の K・T と、続く物理区間の境目で前の区間の最後のフレームが欠けた窓の並びも書かない (どちらも通常の捕捉では生じない)。
/// 261217Cl 変更 (I49-D D279・I49-P P244): 取り消しを確かめるのはフレームの境目・64 KiB のバッファを出す前・全部を書いた後 (最後の書き込みの間の取り消しも OperationCanceledException。
/// 変更前はフレームの境目と 4,096 原子ごとで、最後のフレームの残りの書き込みの間の取り消しを見逃した)</summary>
internal static class ExtxyzWriter
{
    /// <summary>261217Cl 追加: rp_version の値 (キー・列・意味を変えたら上げる)</summary>
    public const int FormatVersion = 1;

    ///// <summary>261217Cl 追加: 取り消しを確かめる原子の間隔</summary>
    //const int CancellationAtoms = 4096; // 261217Cl 変更前 (I49-D D279: バッファを出す前に確かめる)

    /// <summary>261217Cl 追加: 区間の名前 (rp_segment の値)</summary>
    public static string SegmentName(RunSegment segment) => segment switch
    {
        RunSegment.LowEquilibration => "low_equilibration",
        RunSegment.LowStatistics => "low_statistics",
        RunSegment.HighEquilibration => "high_equilibration",
        RunSegment.HighStatistics => "high_statistics",
        _ => throw new ArgumentOutOfRangeException(nameof(segment), segment, "Unknown segment."),
    };

    /// <summary>261217Cl 追加: 歩 0 の rp_segment の値</summary>
    public const string InitialSegmentName = "initial";

    /// <summary>261217Cl 追加: layout の全フレームを output へ書く (output は閉じない)。フレームが無ければ (<see cref="TrajectoryExportLayout.EmptyReason"/>) 何も書かずに InvalidOperationException。
    /// 取り消しは OperationCanceledException (それまでに書いたバイトは output に残る)。
    /// 261218Cl 追加 (V3a、I62-D D415): progress に 1 枚書くごとに書き終えたフレームの数を知らせる (null なら知らせない。バッファに残る分も書き終えたと数える)</summary>
    //public static ExtxyzWriteResult Write(Stream output, TrajectoryExportLayout layout, CancellationToken cancellation = default) // 261218Cl 変更前 (V3a)
    public static ExtxyzWriteResult Write(Stream output, TrajectoryExportLayout layout, CancellationToken cancellation = default, TrajectoryExportProgress? progress = null)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(layout);
        if (layout.EmptyReason != TrajectoryEmptyReason.None) throw new InvalidOperationException($"There is no frame to write ({layout.EmptyReason}).");
        cancellation.ThrowIfCancellationRequested();
        var source = layout.Source;
        // 261217Cl 追加 (I50-D D286): 読み手の続く物理区間の検査 (I49-D D275) を書き始める前にも。フレームのある窓だけを順にたどり、
        // 前の窓の区間の次の区間 (前が歩 0 でない) で b − 前の最後の歩 ≥ 前の間隔なら拒む (通常の捕捉では生じない。合成の入力で自分の読み手が拒むファイルを書かない)
        var (previousStep, previousRank, previousStride) = (-1L, layout.IncludesInitial ? 0 : -1, 0L);
        foreach (var v in layout.Windows)
        {
            if (v.Count == 0) continue;
            var rank = (int)v.Segment + 1;
            if (previousRank > 0 && rank == previousRank + 1 && v.BaseStep - previousStep >= previousStride)
                throw new InvalidOperationException($"Segment {SegmentName(v.Segment)} begins at step {v.BaseStep}, but the previous segment has no frame after step {previousStep} at stride {previousStride}.");
            (previousStep, previousRank, previousStride) = (v[v.Count - 1].Step, rank, v.EffectiveStride);
        }
        var plan = source.Plan;
        var properties = layout.WritesMasses ? "species:S:1:pos:R:3:id:I:1:map_shift:I:3:masses:R:1" : "species:S:1:pos:R:3:id:I:1:map_shift:I:3";
        //using var sink = new AsciiSink(output); // 261217Cl 変更前 (I49)
        using var sink = new AsciiSink(output, cancellation);
        //var common = new FrameText(source.RunId, layout.ExportId, layout.FrameCount, properties, plan.TimeStepFs, layout.Species, layout.WritesMasses, layout.MassU); // 261218Cl 変更前 (E4)
        var common = new FrameText(source.RunId, layout.ExportId, layout.FrameCount, properties, plan.TimeStepFs, layout, layout.WritesMasses); // 261218Cl 変更 (多元素化 E4): 原子ごとの記号と質量
        long index = 0;
        //if (layout.IncludesInitial) WriteFrame(sink, common, source.InitialConfiguration!, index++, null, null, cancellation); // 261218Cl 変更前 (V3a)
        if (layout.IncludesInitial)
        {
            WriteFrame(sink, common, source.InitialConfiguration!, index++, null, null, cancellation);
            progress?.ReportFrames(index);
        }
        var thermodynamic = source.Thermodynamic;
        long cursor = 0;
        foreach (var v in layout.Windows)
        {
            var targetK = plan.Thermostat(v.Segment is RunSegment.HighEquilibration or RunSegment.HighStatistics).TargetTemperatureK;
            var segment = new SegmentText(SegmentName(v.Segment), v.BaseStep, v.EffectiveStride, targetK, plan.PressureEvPerA3);
            for (var i = 0; i < v.Count; i++)
            {
                var frame = v[i];
                // 熱力学の標本は歩の順。同じ (区間, b, 歩) の標本だけを付ける (区間内の番号が間隔の倍数でなければ無い。I48-D D265)
                while (cursor < thermodynamic.Count && thermodynamic[cursor].Sample.Step < frame.Step) cursor++;
                ThermodynamicSample? sample = null;
                if (cursor < thermodynamic.Count && thermodynamic[cursor] is { } t && t.Sample.Step == frame.Step && t.Segment == v.Segment && t.SegmentBaseStep == v.BaseStep)
                    sample = t.Sample;
                WriteFrame(sink, common, frame, index++, segment, sample, cancellation);
                progress?.ReportFrames(index); // 261218Cl 追加 (V3a)
            }
        }
        var (bytes, hash) = sink.Complete();
        cancellation.ThrowIfCancellationRequested(); // 261217Cl 追加 (I49-D D279・I49-P P244): 最後の書き込みの間に取り消されたら、書き終えていても取り消し
        return new ExtxyzWriteResult(index, bytes, hash);
    }

    /// <summary>書き出し全体で共通の値</summary>
    //sealed record FrameText(Guid RunId, Guid ExportId, long FrameCount, string Properties, double TimeStepFs, string Species, bool WritesMasses, double MassU); // 261218Cl 変更前 (E4)
    sealed record FrameText(Guid RunId, Guid ExportId, long FrameCount, string Properties, double TimeStepFs, TrajectoryExportLayout Layout, bool WritesMasses);

    /// <summary>区間の窓で共通の値</summary>
    sealed record SegmentText(string Name, long BaseStep, long Stride, double TargetK, double TargetEvPerA3);

    static void WriteFrame(AsciiSink w, FrameText c, ConfigurationFrame frame, long index, SegmentText? segment, ThermodynamicSample? sample, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var n = frame.AtomCount;
        // 261217Cl 追加 (I49-P P237): 自分の読み手と同じ検査 (セルと折り返しの帯。座標は直さない)。セルはフレームを書き始める前に確かめる
        Cell cell;
        try
        {
            cell = Cell.Create(frame.H);
        }
        catch (ArgumentException e)
        {
            throw new InvalidOperationException($"The cell of step {frame.Step} is not valid: {e.Message}", e);
        }
        var (inverse, band) = (cell.InverseH, EnsembleStepper.WrapBand(cell));
        // 261217Cl 追加 (I50-P P245・I50-D D286): 読み手と同じく K・T は負でない (書く値 N·K で。−0 は通す、非有限は AsciiSink.Double が拒む)。フレームを書き始める前に
        if (sample is { } early && (n * early.KineticPerAtomEv < 0 || early.TemperatureK < 0))
            throw new InvalidOperationException($"The kinetic energy {n * early.KineticPerAtomEv} eV or the temperature {early.TemperatureK} K of step {frame.Step} is negative.");
        w.Long(n);
        w.Byte((byte)'\n');
        var h = frame.H;
        w.Ascii("Lattice=\"");
        w.Double(h.M00); w.Byte((byte)' '); w.Double(h.M10); w.Byte((byte)' '); w.Double(h.M20); w.Byte((byte)' ');
        w.Double(h.M01); w.Byte((byte)' '); w.Double(h.M11); w.Byte((byte)' '); w.Double(h.M21); w.Byte((byte)' ');
        w.Double(h.M02); w.Byte((byte)' '); w.Double(h.M12); w.Byte((byte)' '); w.Double(h.M22);
        w.Ascii("\" Properties="); w.Ascii(c.Properties);
        w.Ascii(" pbc=\"T T T\" Time="); w.Double(frame.Step * c.TimeStepFs);
        w.Ascii(" Step="); w.Long(frame.Step);
        w.Ascii(" rp_version="); w.Long(FormatVersion);
        w.Ascii(" rp_run="); w.Ascii(c.RunId.ToString("D"));
        w.Ascii(" rp_export="); w.Ascii(c.ExportId.ToString("D"));
        w.Ascii(" rp_frame="); w.Long(index);
        w.Ascii(" rp_frame_count="); w.Long(c.FrameCount);
        w.Ascii(segment is null ? " rp_kind=md rp_role=initial rp_segment=" + InitialSegmentName : " rp_kind=md rp_role=trajectory rp_segment=" + segment.Name);
        if (segment is not null)
        {
            w.Ascii(" rp_segment_base="); w.Long(segment.BaseStep);
            w.Ascii(" rp_stride="); w.Long(segment.Stride);
        }
        w.Ascii(" rp_dt_fs="); w.Double(c.TimeStepFs);
        w.Ascii(" rp_pos_unit=A rp_time_unit=fs rp_wrapped=T");
        if (segment is not null)
        {
            w.Ascii(" rp_target_K="); w.Double(segment.TargetK);
            w.Ascii(" rp_target_eVA3="); w.Double(segment.TargetEvPerA3);
        }
        if (sample is { } t)
        {
            double potential = n * t.PotentialPerAtomEv, kinetic = n * t.KineticPerAtomEv;
            w.Ascii(" energy="); w.Double(potential);
            w.Ascii(" rp_kinetic_eV="); w.Double(kinetic);
            w.Ascii(" rp_total_eV="); w.Double(kinetic + potential);
            w.Ascii(" rp_temp_K="); w.Double(t.TemperatureK);
            if (t.PressureEvPerA3 is { } p)
            {
                w.Ascii(" rp_pressure_eVA3="); w.Double(p);
            }
        }
        w.Byte((byte)'\n');
        var r = frame.PositionsA;
        var image = frame.Images;
        for (var i = 0; i < n; i++)
        {
            //if (i > 0 && i % CancellationAtoms == 0) cancellation.ThrowIfCancellationRequested(); // 261217Cl 変更前 (I49-D D279)
            var s = inverse * new Vec3d(r[3 * i], r[3 * i + 1], r[3 * i + 2]); // 261217Cl 追加 (I49-P P237): 読み手・積分器と同じ式と同じ閉区間
            if (!(s.X >= -band && s.X <= 1 + band && s.Y >= -band && s.Y <= 1 + band && s.Z >= -band && s.Z <= 1 + band))
                throw new InvalidOperationException($"Atom {i + 1} of step {frame.Step} has fractional coordinates ({s.X}, {s.Y}, {s.Z}) outside the wrapped range [-{band}, 1 + {band}].");
            //w.Ascii(c.Species); // 261218Cl 変更前 (E4)
            w.Ascii(c.Layout.SymbolOf(i)); // 261218Cl 変更 (多元素化 E4)
            w.Byte((byte)' '); w.Double(r[3 * i]); w.Byte((byte)' '); w.Double(r[3 * i + 1]); w.Byte((byte)' '); w.Double(r[3 * i + 2]);
            w.Byte((byte)' '); w.Long(i + 1L);
            w.Byte((byte)' '); w.Long(image[3 * i]); w.Byte((byte)' '); w.Long(image[3 * i + 1]); w.Byte((byte)' '); w.Long(image[3 * i + 2]);
            if (c.WritesMasses)
            {
                //w.Byte((byte)' '); w.Double(c.MassU); // 261218Cl 変更前 (E4)
                w.Byte((byte)' '); w.Double(c.Layout.MassOf(i)); // 261218Cl 変更 (多元素化 E4)
            }
            w.Byte((byte)'\n');
        }
    }

    /// <summary>ASCII のバイト列を Stream へ溜めずに書き、書いたバイト数と SHA-256 を数える (数値はカルチャに依らない)</summary>
    //sealed class AsciiSink(Stream output) : IDisposable // 261217Cl 変更前 (I49)
    sealed class AsciiSink(Stream output, CancellationToken cancellation) : IDisposable // 261217Cl 変更 (I49-D D279): バッファを出す前に取り消しを確かめる
    {
        const int Capacity = 1 << 16, Reserve = 32; // double の最短表現は最長 24 文字、long は 20 文字
        readonly byte[] buffer = new byte[Capacity];
        readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int used;
        long written;

        void Ensure(int length)
        {
            if (used + length > Capacity) Flush();
        }

        void Flush()
        {
            if (used == 0) return;
            cancellation.ThrowIfCancellationRequested(); // 261217Cl 追加 (I49-D D279)
            output.Write(buffer, 0, used);
            hash.AppendData(buffer, 0, used);
            written += used;
            used = 0;
        }

        public void Byte(byte value)
        {
            Ensure(1);
            buffer[used++] = value;
        }

        public void Ascii(string text)
        {
            foreach (var ch in text)
            {
                if (ch is < ' ' or > '~') throw new ArgumentException($"Only printable ASCII is written ({(int)ch:X4}).", nameof(text));
                Byte((byte)ch);
            }
        }

        public void Double(double value)
        {
            // 261217Cl 追加 (I49): 自分の読み手が拒む Infinity・NaN を書かない (積分器のフレーム・標本は有限だが、型は保証しない)
            if (!double.IsFinite(value)) throw new InvalidOperationException($"A non-finite value ({value}) cannot be written to extended XYZ.");
            Ensure(Reserve);
            if (!value.TryFormat(buffer.AsSpan(used), out var n, default, CultureInfo.InvariantCulture)) throw new InvalidOperationException($"Could not format {value}.");
            used += n;
        }

        public void Long(long value)
        {
            Ensure(Reserve);
            if (!value.TryFormat(buffer.AsSpan(used), out var n, default, CultureInfo.InvariantCulture)) throw new InvalidOperationException($"Could not format {value}.");
            used += n;
        }

        /// <summary>残りを書いて、書いたバイト数と SHA-256 を返す</summary>
        public (long Bytes, byte[] Hash) Complete()
        {
            Flush();
            return (written, hash.GetHashAndReset());
        }

        public void Dispose() => hash.Dispose();
    }
}
