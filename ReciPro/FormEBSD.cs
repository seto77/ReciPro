#region using
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using Crystallography.OpenGL;
using V3 = OpenTK.Mathematics.Vector3d;
using V4 = OpenTK.Mathematics.Vector4d;
using M3 = OpenTK.Mathematics.Matrix3d;
using M4 = OpenTK.Mathematics.Matrix4d;
using C4 = OpenTK.Mathematics.Color4;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging; // 260724Cl 追加: 実測 EBSD 画像の透明度合成 (ImageAttributes/ColorMatrix) 用
using System.Globalization; // 260812Cl 追加: パターン値 csv を InvariantCulture で書くため (小数点が `,` のロケール対策)
using System.Text;
using System.Threading.Tasks;
// using ZLinq; // 261111Cl 削除: ZLinq を外したため
#endregion

namespace ReciPro;

public partial class FormEBSD : FormBase
{
    private enum MonteCarloDistributionDepthMode
    {
        LastInelasticEventDepth,
        LastTransportEventDepth,
        LastDecoherenceEventDepth, // 260919Cl 追加: 非弾性 + DW 確率で熱散漫と判定された弾性散乱の最後の深さ (MonteCarlo.LastDecoherenceDepth)
    }

    #region お蔵入り // (260401Ch) generated / external MC 比較ベンチは standalone 配布版では使わない
    /*
    private readonly record struct MonteCarloBenchmarkElectron(double Depth, double Energy, double TotalEnergyLoss, bool HasLastInelasticEvent, double LastInelasticDepth, V3 Direction); // (260401Ch) MC source benchmark 用の最小電子情報

    private sealed class ElasticSamplerBenchmarkRunResult // (260401Ch) source ごとの benchmark 結果
    {
        public string SourceName { get; init; } = "";
        public MonteCarlo.ElasticSamplerDataSources Source { get; init; }
        public int LoopCount { get; init; }
        public double ElapsedMilliseconds { get; init; }
        public double CrossSectionNm2 { get; init; }
        public double MeanFreePathNm { get; init; }
        public double StoppingPowerKevPerNm { get; init; }
        public MonteCarloBenchmarkElectron[] Electrons { get; init; } = [];
    }
    */
    #endregion

    #region フィールド、プロパティ


    //260727Cl (/simplify): 唯一の利用者だった BuildEbsdLookupTable が EbsdPatternComposer へ移設されて未参照になったので削除
    //旧: const double Inv_PI = 1 / Math.PI; / const double Half_PI = 0.5 * Math.PI;

    public FormMain FormMain;
    public GLControlAlpha glControlGeo;
    public GLControlAlpha glControlMasterPattern3D; // (260321Ch) Rosca-Lambert 球面 preview 用の OpenGL コントロール
    private GLControlAlpha glControlMasterPattern3DAxes; // (260322Ch) MasterPattern3D と同期する結晶軸 inset
    private readonly Stopwatch sw1 = new(), sw2 = new();
    // private const int BackscatterMonteCarloLoopCount = 2_500_000; // 260329Cl 変更: 500万→250万に削減（パラメトリックフィッティングには十分な統計量） // 260921Cl 変更前
    //260921Cl 変更 (作者指示): 250万 → 1000万。ビニングを検出器 8×8 から射出半球 16×16 (= 256 ビン) へ広げたぶん、
    //  1 ビンあたりの電子数を確保する。半球 16×16 で 1000 万発なら 1 ビンあたり ≈ 1.8 万個で、旧 (検出器 8×8・250 万発) の ≈ 8100 個より多い。
    //  260921Cl: 射出半球の格子は Lambert 等積ディスク 18×18 へ変えたが、ビン 1 個の立体角は旧 16×16 とほぼ同じ (0.0247 sr) なので 1 ビンあたりの電子数も同じ。
    // private const int BackscatterMonteCarloLoopCount = 10_000_000; // 261223Cl 変更前
    //261223Cl 変更 (作者の決定): 1000万 → 500万。電子の数による方位の揺らぎは 100 万電子でも 0.0002° 以下 (検出器の位置を固定、3 方位の RMS)、
    //  背景を引いた像の揺らぎは 500 万で 0.3〜0.6 % (どちらも 20 kV、Si・Au・MnAl)。
    //  浮いた時間は、像の細かさを決めるマスターパターンの分割数 (既定 256 → 384) に回す。測定 = .project-guidance/reports/codex2_261221_speedup_methods/stage4_261223
    private const int BackscatterMonteCarloLoopCount = 5_000_000;
    private readonly Timer timer = new();
    private bool coherenceLossDecayManuallyEdited = false; // (260928Ch) 分布切替による既定値追従は E_c を手で編集するまで
    private bool applyingDistributionCoherenceLossDefault = false; // (260928Ch) 自動切替の ValueChanged を手入力と誤認しない
    private const double GaussianCoherenceLossDecayDefaultKeV = 0.8; // (260928Ch) 近似ガウスの既定較正値
    private const double HistogramCoherenceLossDecayDefaultKeV = 0.9; // (260928Ch) Si004 の固定18本中央値に対する暫定値
    #region お蔵入り // (260401Ch) generated / external MC 比較ベンチは standalone 配布版では使わない
    /*
    // private const int ElasticSamplerBenchmarkLoopCount = 250_000; // (260401Ch) generated / external の MC 比較は 25 万本で軽めに検証する
    private const int ElasticSamplerBenchmarkLoopCount = 1_000_000; // (260401Ch) MC source benchmark の統計ばらつきをさらに下げるため 100 万本に増やす
    private Button buttonBenchmarkNistElasticSampler = null; // (260401Ch) generated / external の MC ベンチ用ボタン
    */
    #endregion

    private readonly EBSD masterPatternEbsd = new(); // (260321Ch) MasterPattern build の実行ロジックは Crystallography.EBSD 側へ移す
    private MasterPattern MasterPattern => masterPatternEbsd.MasterPattern; // (260321Ch)
    private PseudoBitmap masterPattern2DBitmap = null; // (260322Ch) ScalablePictureBoxAdvanced 2D に渡す MasterPattern2D 画像
    private double[] masterPattern2DValues = []; // (260322Ch) 旧名: masterPattern2DPreviewValues。MasterPattern2D に現在表示している強度配列を保持する
    private double[] masterPattern3DValuesPositive = []; // (260322Ch) 旧名: masterPattern3DPreviewValuesPositive。MasterPattern3D 用の +Z 半球強度を保持する
    private double[] masterPattern3DValuesNegative = []; // (260322Ch) 旧名: masterPattern3DPreviewValuesNegative。MasterPattern3D 用の -Z 半球強度を保持する
    private int masterPattern3DCacheGridSize = 0; // (260322Ch) 旧名: masterPattern3DPreviewGridSize。0 は有効な MasterPattern3D キャッシュが未作成であることを示す
    private MasterPattern.Types masterPattern3DCacheGridType = MasterPattern.Types.Square; // 260331Cl
    private long masterPatternMonteCarloElapsedMilliseconds = 0; // (260327Ch) MasterPattern build 前段の MC + fitting の経過時間
    private System.Threading.CancellationTokenSource monteCarloCts; // 260406Cl 追加: MonteCarlo 計算のキャンセル用
    private void DisposeMonteCarloCts() { monteCarloCts?.Dispose(); monteCarloCts = null; } // 260406Cl 追加

    private EbsdMonteCarloDistribution mcDistribution = null; // 260325Cl 追加: MC フィッティング結果
    internal EbsdMonteCarloDistribution McDistribution => mcDistribution; // 260919Cl 追加 (試行): 外部ハーネス (InternalsVisibleTo) がビン分率を読むため
    // internal double McEnergyWeightDeadKeV = double.NaN; // 260919Cl 変更前 (試行: GUI 未配線のフィールド)
    /// <summary>260919Cl 追加: MC 電子を蛍光体の発光量 φ(E)=max(0,E−E_dead) で重み付けするか (既定 ON。直接電子検出器なら OFF)</summary>
    public bool PhosphorEnergyWeight { get => checkBoxPhosphorWeight.Checked; set => checkBoxPhosphorWeight.Checked = value; }
    /// <summary>260919Cl 追加: 蛍光体の不感層 (しきい) エネルギー E_dead [keV] (既定 2)</summary>
    public double PhosphorDeadEnergyKeV { get => numericBoxPhosphorDeadEnergy.Value; set => numericBoxPhosphorDeadEnergy.Value = value; }
    /// <summary>260920Cl 追加 (作者指示): 損失依存のコントラスト係数 A(E) = exp(−(E0 − E)/E_c) を合成に使うか (既定 ON)。
    /// 詳しい理由と実測値は <see cref="Crystallography.EbsdPatternComposer.CoherenceLossDecayKeV"/> の doc を参照</summary>
    public bool CoherenceLossWeight { get => checkBoxCoherenceLoss.Checked; set => checkBoxCoherenceLoss.Checked = value; }
    /// <summary>260920Cl 追加: A(E) の特性損失 E_c [keV] (近似ガウスの既定 0.8、ヒストグラム + 電子ごとの A の暫定既定 0.9)。小さいほど低損失電子だけが菊池コントラストを担う。
    /// 分布切替への追従は値を手で編集するまで。E_c は実用上の有効補正であり物理導出は未確立</summary>
    public double CoherenceLossDecayKeV { get => numericBoxCoherenceLossDecay.Value; set => numericBoxCoherenceLossDecay.Value = value; }
    /// <summary>260920Cl 追加: 合成器へ渡す E_c。OFF なら NaN (= 全エネルギースライスが満額のコントラストを持つ従来動作)</summary>
    internal double ComposerCoherenceLossDecayKeV => CoherenceLossWeight ? CoherenceLossDecayKeV : double.NaN;
    /// <summary>260920Cl 追加: 表示パターンの背景平坦化 (原画像 − 半値幅 FWHM の Gaussian ぼかし)。表示と PNG/TIFF 出力にだけ効き、CSV は生値のまま</summary>
    public bool FlattenBackground { get => checkBoxFlattenBackground.Checked; set => checkBoxFlattenBackground.Checked = value; }
    /// <summary>260920Cl 追加: 平坦化に使う Gaussian の半値幅 [検出器 px] (ズームに依らない)</summary>
    public double FlattenBackgroundFwhmPx { get => numericBoxFlattenFwhm.Value; set => numericBoxFlattenFwhm.Value = value; }
    /// <summary>260920Cl 追加: 実測画像側の背景平坦化 (原画像 − 半値幅 FWHM の Gaussian ぼかし)。表示のみに効く</summary>
    public bool ExpFlattenBackground { get => checkBoxExpFlattenBackground.Checked; set => checkBoxExpFlattenBackground.Checked = value; }
    /// <summary>260920Cl 追加: 実測画像側の平坦化の半値幅 [画像 px]</summary>
    public double ExpFlattenBackgroundFwhmPx { get => numericBoxExpFlattenFwhm.Value; set => numericBoxExpFlattenFwhm.Value = value; }
    /// <summary>260919Cl 追加: EbsdMonteCarloDistribution へ渡す E_dead。重み OFF なら NaN (= 1 本 1 票)</summary>
    internal double McEnergyWeightDeadKeV => PhosphorEnergyWeight ? PhosphorDeadEnergyKeV : double.NaN;
    /// <summary>260922Cl 追加 (作者指示): エネルギーフィルター [keV]。射出エネルギーがこの値以下の電子は像に寄与させない (0 = 無し、既定)。
    /// 蛍光体の応答重みと同じく、保存済みの MC 電子を再ビニングするだけで効く (MC の再実行・MasterPattern の再構築は不要)</summary>
    public double EnergyFilterMinKeV { get => numericBoxEnergyFilter.Value; set => numericBoxEnergyFilter.Value = value; }
    /// <summary>260922Cl 追加: EbsdMonteCarloDistribution へ渡すフィルターのしきい値。0 以下なら NaN (= 無し)</summary>
    internal double McEnergyFilterMinKeV => EnergyFilterMinKeV > 0 ? EnergyFilterMinKeV : double.NaN;
    /// <summary>260925Cl 追加 (作者指示、EBSD 案 d の本体への持ち込み (i)): ビンごとの射出エネルギー分布を MC 電子の生のヒストグラムで作るか
    /// (false = 従来の非対称ガウス、既定)。エネルギーフィルターと同じく保存済みの MC 電子の再ビニングだけで効く。
    /// ⚠ 損失依存のコントラストの既定 E_c (0.8 keV) は非対称ガウスで実測に合わせた値 (EbsdMonteCarloDistribution の ctor の doc)
    /// <para>260927Cl 追記 (作者判断 2026-09-27): ON では A(E) も電子ごとに射出エネルギーで掛けてから配分する (G_A、EbsdMonteCarloDistribution.ComputeElectronWiseCoherence)。
    /// Si004 20 kV の固定 18 本の帯の幅の中央値で E_c ≈ 0.9 keV (暫定。節点の A のときは約 1.2 keV)。検査 = tools/EbsdProfileFit --golden-compose と --compose-matrix --energy-hist</para></summary>
    public bool EnergyHistogram { get => checkBoxEnergyHistogram.Checked; set => checkBoxEnergyHistogram.Checked = value; }
    private MonteCarloDistributionDepthMode monteCarloDistributionDepthMode = MonteCarloDistributionDepthMode.LastInelasticEventDepth; // (260331Ch) MasterPattern 重み付けに使う z は既定で last inelastic depth

    /// <summary>飛程計算の際の打ち切りエネルギー (kev)</summary>
    private double EnergyThreshold = 2;
    public double WaveLength { get => waveLengthControl.WaveLength; set => waveLengthControl.WaveLength = value; }

    public double DetTilt => numericBoxDetTilt.RadianValue;
    // public double DetR => numericBoxDetRadius.Value; // 260723Cl 廃止: 円形検出器 (半径 mm) → 矩形検出器 (Width/Height px × Resolution mm/px) へ移行
    /// <summary>検出器の横ピクセル数。260723Cl 追加</summary>
    public int DetPixelWidth => Math.Max(1, numericBoxDetWidth.ValueInteger);
    /// <summary>検出器の縦ピクセル数。260723Cl 追加</summary>
    public int DetPixelHeight => Math.Max(1, numericBoxDetHeight.ValueInteger);
    /// <summary>検出器のピクセルサイズ (mm/px)。260723Cl 追加</summary>
    public double DetPixelSize => Math.Max(1E-6, numericBoxDetResolution.Value);
    /// <summary>検出器の物理半幅 (mm)。260723Cl 追加</summary>
    public double DetHalfWidth => DetPixelWidth * DetPixelSize * 0.5;
    /// <summary>検出器の物理半高 (mm)。260723Cl 追加</summary>
    public double DetHalfHeight => DetPixelHeight * DetPixelSize * 0.5;
    /// <summary>検出器中心の X 座標 (mm)。260723Cl 追加</summary>
    public double DetX => numericBoxXofDet.Value;
    public double DetY => numericBoxYofDet.Value;
    public double DetZ => numericBoxZofDet.Value;

    #region レジストリ保存用プロパティ (FormMain.Registry の rw() から get/set される) 260724Cl 追加
    public double DetectorTiltDegree { get => numericBoxDetTilt.Value; set => numericBoxDetTilt.Value = value; }
    public double DetectorX { get => numericBoxXofDet.Value; set => numericBoxXofDet.Value = value; }
    public double DetectorY { get => numericBoxYofDet.Value; set => numericBoxYofDet.Value = value; }
    public double DetectorZ { get => numericBoxZofDet.Value; set => numericBoxZofDet.Value = value; }
    public int DetectorPixelWidth { get => numericBoxDetWidth.ValueInteger; set => numericBoxDetWidth.Value = value; }
    public int DetectorPixelHeight { get => numericBoxDetHeight.ValueInteger; set => numericBoxDetHeight.Value = value; }
    public double DetectorPixelSize { get => numericBoxDetResolution.Value; set => numericBoxDetResolution.Value = value; }
    public double SampleTiltDegree { get => numericBoxSampleTilt.Value; set => numericBoxSampleTilt.Value = value; }
    public bool FlipDetectorLeftRight { get => checkBoxFlipDetectorLeftRight.Checked; set => checkBoxFlipDetectorLeftRight.Checked = value; }
    public double AmorphousLayerThicknessNm { get => numericBoxAmorphousLayer.Value; set => numericBoxAmorphousLayer.Value = value; } // 260919Cl 追加: 表面非晶質層の厚さ [nm]
    public int MonteCarloSourceDepthMode { get => comboBoxMonteCarloDepthMode.SelectedIndex; set { if ((uint)value < (uint)comboBoxMonteCarloDepthMode.Items.Count) comboBoxMonteCarloDepthMode.SelectedIndex = value; } } // 260919Cl 追加: 源の深さモード (層厚と同様に永続化)
    /// <summary>261105Cl 追加 (監査 F5・作者決定): Energy・Depth の範囲を MC の結果から自動で決めるか (既定 ON = 従来の動き)。
    /// ON の間は Simulate・構築・読み込み後の MC が欄を書き換え、欄は読み取り専用。OFF なら MC は欄を書き換えず、構築は手入力の範囲で行う
    /// (<see cref="buttonCreateMasterPattern_Click"/> が範囲を検査する)。範囲の値そのものは保存しない
    /// (261106Cl 変更 (作者決定 C11): 範囲の値も保存し、OFF で起動したときに戻す。下の EnergyRange*・DepthRange*)</summary>
    public bool RangesFromMonteCarlo { get => checkBoxRangesFromMonteCarlo.Checked; set => checkBoxRangesFromMonteCarlo.Checked = value; }
    // 261106Cl 追加 (作者決定 C11): 手で入れた Energy・Depth の範囲欄の値も保存して次の起動で戻す (FormMain.Registry は「MC から自動」が OFF のときだけ読む)。
    //   欄の値をそのまま出し入れする (Energy は keV、Depth は nm)。別の加速電圧で起動して合わない範囲が戻ったときは、構築の前の検査 (buttonCreateMasterPattern_Click) が知らせる
    public double EnergyRangeStartKeV { get => numericBoxEnergyStart.Value; set => numericBoxEnergyStart.Value = value; } // 261106Cl 追加
    public double EnergyRangeEndKeV { get => numericBoxEnergyEnd.Value; set => numericBoxEnergyEnd.Value = value; } // 261106Cl 追加
    public double EnergyRangeStepKeV { get => numericBoxEnergyStep.Value; set => numericBoxEnergyStep.Value = value; } // 261106Cl 追加
    public double DepthRangeStartNm { get => numericBoxThicknessStart.Value; set => numericBoxThicknessStart.Value = value; } // 261106Cl 追加
    public double DepthRangeEndNm { get => numericBoxThicknessEnd.Value; set => numericBoxThicknessEnd.Value = value; } // 261106Cl 追加
    public double DepthRangeStepNm { get => numericBoxThicknessStep.Value; set => numericBoxThicknessStep.Value = value; } // 261106Cl 追加
    /// <summary>261106Cl 追加 (作者決定 D4): 加速電圧 (kV) も主窓の設定として保存し、次の起動で戻す (旧は毎回 20 kV から始まった)。
    /// 電圧を変えると <see cref="waveLengthControl_WavelengthChanged"/> が古い MasterPattern・MC の結果を捨てる (起動時は何も無いので菊池線の更新だけ)</summary>
    public double AcceleratingVoltageKV { get => waveLengthControl.Energy; set => waveLengthControl.Energy = value; }
    #endregion

    public double SmpTilt => numericBoxSampleTilt.RadianValue;

    //260726Cl 型変更: 10 要素タプル → EbsdBackscatteredElectron (Crystallography 側の record struct。メンバー名は同一なので参照側は不変)。
    //旧: (double Depth, V3 Vec, PointD Position, double Energy, double TotalEnergyLoss, bool HasLastInelasticEvent, double LastInelasticDepth, double LastInelasticEnergyBeforeLoss, double LastInelasticEnergyAfterLoss, V3 LastInelasticDirection)[] BSEs = [];
    // EbsdBackscatteredElectron[] BSEs = []; // (260331Ch) 最後の非弾性散乱情報も保持する // 261221Ch 変更前
    private EbsdElectronSample lastSample; // 261221Ch 追加: 完了した直近 1 件。電子列を複製しない。
    private EbsdBackscatteredElectron[] BSEs => lastSample?.Electrons ?? []; // 261221Ch 追加
    /// <summary>260921Cl 追加 (/simplify): <see cref="BSEs"/> を作ったときの試料傾斜 [rad]。BSE の射出方向 (lab 系) はこの傾斜で作られているので、
    /// 射出半球へビニングし直すときは UI の現在値ではなくこちらで試料系へ戻す (傾斜だけ変えて MC を回し直していないとき、両者は食い違う)。</summary>
    // double bsesSampleTilt = double.NaN; // 261221Ch 変更前
    private double bsesSampleTilt => lastSample?.Key.TiltRad ?? double.NaN; // 261221Ch 追加
    /// <summary>261105Cl 追加 (監査 F 追加 c): <see cref="BSEs"/> (と mcDistribution・極点図・ΔE/深さのグラフ) を作った結晶の指紋
    /// (<see cref="MasterPatternFile.CrystalFingerprint"/>) と加速電圧 (kV)。窓を閉じている間の結晶の変更や電圧の変更のあとで、
    /// 旧い MC の結果を表示し続けないように照合する (MasterPattern の <see cref="masterPatternBasis"/> と同じ考え方)</summary>
    (string CrystalFingerprint, double VoltageKeV) bsesBasis = ("", double.NaN);
    // 261124Cl (旧来歴) MC の入射数と打ち切りエネルギーは、実際に作った条件で保存する。
    // 261221Ch 変更: 現在は下記の別フィールドを廃止し、電子列と一緒に保持する。
    // (int IncidentCount, double EnergyThresholdKeV) bsesMcConditions = (0, double.NaN); // 261124Cl 変更前 (同日)
    // 261124Cl 変更 (codex2 査読 3 往復目 中 1): 電子を作った結晶の指紋と電圧も控える (保存の判定用)。画面の変更を見る bsesBasis (今の Voltage) とは分ける:
    //   ファイルの電圧が 20.0000005 keV で画面が 20 のように互換の許容の中で違うとき、bsesBasis では保存の見出しと一致せず、電子が落ちていた
    // (int IncidentCount, double EnergyThresholdKeV, string CrystalFingerprint, double VoltageKeV) bsesMcConditions = (0, double.NaN, "", double.NaN); // 261221Ch 変更前
    // 261221Ch 変更: 保存用の来歴は lastSample.Key と Completed から取得する。
    private bool reusedMonteCarlo;
    private EbsdInputs runningInputs;

    // 261221Ch 追加: こちらは実行中の変更の検出用。輸送の再利用には Transport と試行数だけを照合する。
    private sealed record EbsdInputs(EbsdTransportKey Transport, string CrystalBasis,
        (double, double, double, double, double, int, int, double) Detector,
        (MonteCarloDistributionDepthMode, double, double, double, bool) Distribution,
        (bool, double, double, double, double, double, double) Ranges,
        // (int, int, bool, bool, bool, bool) Master); // 261231Cl 変更前
        (int, int, bool, bool, int) Master);

    // 261221Ch 追加: UI スレッドで写しを取る。記録済みの全履歴を別の源深さで使えるよう、常に補完後の B を含める。
    private EbsdInputs CaptureEbsdInputs(Crystal prepared = null)
    {
        if (prepared == null)
        {
            prepared = new Crystal(Crystal);
            prepared.FillMissingB();
        }
        return new(EbsdTransportKey.Capture(prepared, Voltage, SmpTilt, EnergyThreshold), MasterPatternFile.CrystalFingerprint(Crystal, fullPrecision: true),
            (DetTilt, DetX, DetY, DetZ, DetPixelSize, DetPixelWidth, DetPixelHeight, DetectorXMirror),
            (monteCarloDistributionDepthMode, AmorphousLayerThicknessNm, McEnergyWeightDeadKeV, McEnergyFilterMinKeV, EnergyHistogram),
            (RangesFromMonteCarlo, EnergyRangeStartKeV, EnergyRangeEndKeV, EnergyRangeStepKeV, DepthRangeStartNm, DepthRangeEndNm, DepthRangeStepNm),
            (MaxNumOfBloch, GetSelectedMasterPatternGridSize(), checkBoxNonLocalAbsorption.Checked, checkBoxTDSBackground.Checked,
                // checkBoxDressedTail.Checked, checkBoxDressedTailLight.Checked)); // 261231Cl 変更前
                weakBeamMode)); // 261231Cl 変更
    }

    // 261221Ch 追加: 状態欄の先頭にも残し、経過時間の表示で流れないようにする。
    private static string ReusedMcText => Localization.Loc(
        en: "Reused the previous Monte Carlo results.",
        ja: "前回のモンテカルロの結果を使いました。",
        de: "Die vorherigen Monte-Carlo-Ergebnisse wurden wiederverwendet.",
        fr: "Les résultats Monte-Carlo précédents ont été réutilisés.",
        es: "Se reutilizaron los resultados anteriores de Monte Carlo.",
        pt: "Foram reutilizados os resultados anteriores de Monte Carlo.",
        it: "Sono stati riutilizzati i risultati Monte Carlo precedenti.",
        ru: "Использованы результаты предыдущего расчёта по методу Монте-Карло.",
        zhHans: "已使用上一次蒙特卡罗模拟的结果。",
        zhHant: "已使用上一次蒙地卡羅模擬的結果。",
        ko: "이전 몬테카를로 계산 결과를 사용했습니다.");

    /// <summary>261223Cl 追加: メモリ不足の判定。並列の計算の中のものは AggregateException に包まれて来る</summary>
    private static bool IsOutOfMemory(Exception ex) => ex is OutOfMemoryException || ex is AggregateException ae && ae.Flatten().InnerExceptions.Any(e => e is OutOfMemoryException);

    /// <summary>261223Cl 追加: マスターパターンの構築がメモリ不足で止まったときの案内 ({0} = 分割数)</summary>
    private static string MasterPatternMemoryText => Localization.Loc(
        en: "Not enough memory for grid {0}. Choose a smaller Grid and build again.",
        ja: "グリッド {0} の計算に必要なメモリが足りません。グリッドを小さくして、もう一度作成してください。",
        de: "Nicht genug Speicher für Raster {0}. Wählen Sie ein kleineres Raster und starten Sie die Berechnung erneut.",
        fr: "Mémoire insuffisante pour la grille {0}. Choisissez une grille plus petite et relancez le calcul.",
        es: "No hay memoria suficiente para la rejilla {0}. Elija una rejilla menor y repita el cálculo.",
        pt: "Memória insuficiente para a grade {0}. Escolha uma grade menor e repita o cálculo.",
        it: "Memoria insufficiente per la griglia {0}. Scegliere una griglia più piccola e ripetere il calcolo.",
        ru: "Недостаточно памяти для сетки {0}. Выберите сетку меньшего размера и повторите расчёт.",
        zhHans: "内存不足，无法计算网格 {0}。请选择较小的网格后重新计算。",
        zhHant: "記憶體不足，無法計算網格 {0}。請選擇較小的網格後重新計算。",
        ko: "격자 {0} 계산에 필요한 메모리가 부족합니다. 더 작은 격자를 선택한 후 다시 계산하십시오.");

    // 261231Cl 追加: 構築の取り消し・失敗・条件の変更の後も、前のマスターパターンが残っているときに添える
    private static string PreviousMasterPatternKeptText => Localization.Loc(
        en: " The previous master pattern is kept.",
        ja: " 前のマスターパターンを引き続き使います。",
        de: " Das bisherige Master-Pattern bleibt erhalten.",
        fr: " Le master pattern précédent est conservé.",
        es: " Se conserva el patrón maestro anterior.",
        pt: " O master pattern anterior foi mantido.",
        it: " Il master pattern precedente viene mantenuto.",
        ru: " Предыдущая мастер-картина сохранена.",
        zhHans: " 保留之前的主花样。",
        zhHant: " 保留先前的主圖樣。",
        ko: " 이전 마스터 패턴을 계속 사용합니다.");

    // 261221Ch 追加
    private static string InputsChangedText => Localization.Loc(
        en: "The inputs changed. The results were discarded.",
        ja: "計算条件が変わったため、結果を破棄しました。",
        de: "Die Eingaben wurden geändert. Die Ergebnisse wurden verworfen.",
        fr: "Les paramètres ont changé. Les résultats ont été écartés.",
        es: "Los parámetros cambiaron. Se descartaron los resultados.",
        pt: "Os parâmetros mudaram. Os resultados foram descartados.",
        it: "I parametri sono cambiati. I risultati sono stati scartati.",
        ru: "Параметры изменились. Результаты отброшены.",
        zhHans: "计算条件已更改，结果已丢弃。",
        zhHant: "計算條件已變更，已捨棄結果。",
        ko: "계산 조건이 변경되어 결과를 버렸습니다.");
    /// <summary>261105Cl 追加 (監査 F5): 直近の MC が自動で決めた範囲のうち、エネルギーの下限 (keV、損失の 95 % 点) と深さ (出射方向の経路長) の上限 (nm、99.9 % 点)。
    /// 「範囲を MC から自動」が OFF のとき、手入力の範囲が MC の分布の外 (重なりが無い) かを構築の前に判定するのに使う (欄は書き換えないのでここに控える)</summary>
    (double EnergyLowerKeV, double DepthUpperNm) lastMcAutoRanges = (double.NaN, double.NaN);

    public Crystal Crystal => FormMain.Crystal;

    /// <summary>検出器法線を Z 軸へ合わせた座標での検出器面の符号付き Z 位置。260725Cl 追加 (/simplify):
    /// 晶帯軸ラベルの表示方向判定が同じ三角関数式を手書きで持っていたため、CameraLength2 と式を 1 箇所に統合した。
    /// 標準配置 (DetTilt=90°, DetY&lt;0) では **−CameraLength2** になる — EbsdDetectorGeometry.FromPatternCenter の
    /// 「標準配置 signed L = −DD」と同一規約 (260725Cl 訂正: 当初 +CameraLength2 と書いていたが既定値 DetY=−35/DetZ=30/δ=90° で −35 = −CameraLength2)。
    /// 利用側は相対符号のみを見る (晶帯軸の表示向き判定) ので、この符号自体が挙動を左右することはない。</summary>
    private double SignedCameraLength => DetY * Math.Sin(DetTilt) - DetZ * Math.Cos(DetTilt); // 260725Cl: public → private (外部参照なし)

    /// <summary>試料から検出器までの距離</summary>
    // public double CameraLength2 => Math.Abs(DetY * Math.Sin(DetTilt) - DetZ * Math.Cos(DetTilt)); // 260725Cl 変更前
    public double CameraLength2 => Math.Abs(SignedCameraLength); // 260725Cl 変更

    /// <summary>画像の中心。検出器(Detector)座標系(Foot原点)で表現</summary>
    public PointD Foot
    {
        get
        {
            // 260723Cl 変更: 検出器中心の X オフセット (DetX) 対応のため、YZ 平面の 2D 同次変換 + ±len 分岐を 3D ベクトル式へ書き換え。
            // 検出器中心 C=(DetX,-DetY,-DetZ)、法線 n=(0,sinΘd,-cosΘd)、面内基底 ex=(1,0,0), ey=n×ex として
            // 垂線の足 F=(n・C)n から Foot=((F-C)・ex, (F-C)・ey)=(-DetX, -(DetY cosΘd + DetZ sinΘd))。通常配置で旧実装と等価。
            // 注: ここでの ey=n×ex=(0,-cosΘd,-sinΘd) は「表示の下向き Y」基底。DrawGeometry/CalcStatistics の f1 基底
            // eyGeometry=RotX(-Θd)・(0,1,0)=(0,cosΘd,sinΘd) はその逆向き (同一面内)。セル式の Y 符号はこの差を吸収済み (Codex 検証済)。
            var (sinDetTilt, cosDetTilt) = Math.SinCos(DetTilt);
            return new PointD(-DetX, -(DetY * cosDetTilt + DetZ * sinDetTilt));
            #region 旧実装 (260723Cl 変更前)
            ////垂線の足の実空間座標座標
            //var (sinDetTilt, cosDetTilt) = Math.SinCos(DetTilt);
            //var f = new V3(-CameraLength2 * sinDetTilt, CameraLength2 * cosDetTilt, 1);
            ////検出器の中心座標
            //var c = new V3(DetY, DetZ, 1);

            //var len = (f - c).Length;
            //var (sin, cos) = Math.SinCos(-DetTilt);// double cos = Math.Cos(-DetTilt), sin = Math.Sin(-DetTilt);

            //var rot = new M3(cos, -sin, DetY - DetY * cos + DetZ * sin,
            //                 sin, cos, DetZ - DetY * sin - DetZ * cos,
            //                 0, 0, 1);

            //return (rot * f).X > c.X ? new PointD(0, len) : new PointD(0, -len);
            #endregion
        }
    }

    /// <summary>画面解像度 mm/pix</summary>
    // public double Resolution => 2.0 * numericBoxDetRadius.Value / graphicsBox.ClientRectangle.Width; // 260723Cl 変更前: 画面幅=検出器直径の固定表示
    // public double Resolution => Math.Max(1E-6, numericBoxResolution.Value); // 260723Cl 変更: 表示解像度 (ズーム) は numericBoxResolution が保持 // 260725Cl 変更前
    public double Resolution => renderResolutionOverride ?? Math.Max(1E-6, numericBoxResolution.Value); // 260725Cl 変更: Copy 用オフスクリーン描画中は上書き値を優先
    public float ResolutionF => (float)Resolution;

    #region 表示ビュー状態 (ズーム・パン) 260723Cl 追加
    // 表示パターン座標系: 垂線の足 (PC) を原点とし、X は左右反転トグル (DetectorXMirror) 適用後の mm 座標。
    // 菊池線・晶帯軸ラベルなどのオーバーレイと検出器矩形はこの座標系で描画され、SetProjection が画面へ変換する。

    /// <summary>中ドラッグによる平行移動量 (表示パターン座標 mm)。260723Cl 追加</summary>
    private PointD viewPan = new(0, 0);

    /// <summary>マウス操作から numericBoxResolution / sizeControl を書き戻すときの再入抑止。260723Cl 追加</summary>
    private bool skipViewEvent = false;

    /// <summary>検出器中心の表示パターン座標 (mm)。X は表示反転 (xm) を適用。260723Cl 追加</summary>
    private PointD DetectorCenterView => new(DetectorXMirror * DetX, -Foot.Y);

    /// <summary>画面中心に表示する表示パターン座標 (mm)。既定 (viewPan=0) は検出器中心。260723Cl 追加</summary>
    private PointD ViewCenter => new(DetectorCenterView.X + viewPan.X, DetectorCenterView.Y + viewPan.Y);

    /// <summary>Copy 用オフスクリーン描画時のキャンバスサイズ・表示解像度の一時上書き (RenderViewTo が設定)。260725Cl 追加
    /// (260725Cl 訂正: 旧 doc は改名前の RenderViewToBitmap を参照していた)</summary>
    private Size? renderCanvasOverride = null;
    private double? renderResolutionOverride = null;
    //260725Cl (/simplify): 検出器外枠の抑止は描画コンテキストではなく単発の表示オプションなので、
    //可変フィールド (set→finally で復元) をやめ DrawOverlays の引数にした。旧: private bool renderSuppressDetectorOutline = false;

    /// <summary>描画キャンバスのピクセルサイズ。通常は graphicsBox、Copy 時はオフスクリーンビットマップ。260725Cl 追加</summary>
    private Size CanvasSize => renderCanvasOverride ?? graphicsBox.ClientSize;
    #endregion

    public int MaxNumOfBloch => numericBoxMaxNumOfG.ValueInteger;
    private double Voltage => waveLengthControl.Energy;

    /// <summary>MasterPattern の深さ格子 [nm]。
    /// <para>260921Cl 変更 (深さ写像 A2): MC が決めた格子 (<see cref="mcDepthGrid"/>) があればその配列をそのまま返す。
    /// MC の格子は不等間隔 (<see cref="EbsdMonteCarloDistribution.BuildGeometricDepthGrid"/>) なので、UI の開始・終了・刻みからは作り直せない。
    /// ユーザーが開始・終了・刻みの欄を手で変えたときだけ、従来どおり等間隔の格子に戻る。</para></summary>
    public double[] ThicknessArray
    {
        get
        {
            if (mcDepthGrid is { Length: > 0 }) return [.. mcDepthGrid]; //260921Cl 追加
            var thicknessArray = new List<double>();
            //for (double thickness = numericBoxThicknessStart.Value; thickness <= numericBoxThicknessEnd.Value; thickness += numericBoxThicknessStep.Value) // 261231Cl 変更前
            for (double thickness = numericBoxThicknessStart.Value; thickness <= numericBoxThicknessEnd.Value + 0.0000001; thickness += numericBoxThicknessStep.Value) // 261231Cl 変更: 足し込みの丸め誤差で、終わりの深さが落ちないように (EnergyArray と同じ余裕)
                thicknessArray.Add(thickness);
            return [.. thicknessArray];
        }
    }

    /// <summary>260921Cl 追加 (深さ写像 A2): MC (<see cref="RunMonteCarloAndSetRangesAsync"/>) が決めた深さ格子。null なら UI の開始・終了・刻みから等間隔で作る。</summary>
    private double[] mcDepthGrid = null;
    /// <summary>260921Cl 追加: 開始・終了・刻みの欄をコードから設定している最中か (その ValueChanged ではユーザー操作とみなさない)。</summary>
    private bool settingDepthGridBoxes = false;

    private PseudoBitmap Pbmp = null;

    /// <summary>EBSD パターン画像 (現在の視野全体をカバーするラスター)。DrawEBSDCore が更新し DrawOverlays が画面へ配置する。260723Cl 追加
    /// 実体は Pbmp.GetImage が返す PseudoBitmap 内部キャッシュ (destBmp) への参照。所有権は Pbmp 側にあり、ここで Dispose してはいけない (260724Cl)。</summary>
    private Bitmap patternBitmap = null;

    /// <summary>patternBitmap が表す表示パターン座標 (mm) の矩形 (生成時の視野)。260724Cl 追加</summary>
    private RectangleD patternBitmapRect;

    #region 実測 EBSD 画像のフィールド (D&D で読み込み、検出器矩形へ重ねて表示) 260724Cl 追加。FormDiffractionSimulatorGeometry の OverlappedImage と同じ流儀

    /// <summary>実測 EBSD 画像の生強度。所有権はこのフォーム (差し替え時に Dispose)。260724Cl 追加</summary>
    private PseudoBitmap expPbmp = null;

    /// <summary>expPbmp.GetImage() が返す表示用 Bitmap への借用参照 (内部キャッシュ destBmp。Dispose 禁止)。260724Cl 追加</summary>
    private Bitmap expImage = null;

    // <summary>輝度 (Max intensity) トラックバー値→実強度の対数変換係数。260724Cl 追加 (FormDiffractionSimulatorGeometry と同形) (261230Cl 訂正)</summary>
    // private double expTrackbarConstantA = 0, expTrackbarConstantB = 1; // 260920Cl 変更前: 実測画像の輝度トラックバーは対数スケールだった
    /// <summary>260920Cl 変更: 実測画像の実レンジ (平坦化後の値で測る)。輝度トラックバーはこのレンジに対するリニアな % で動く</summary>
    private double expImageMin = 0, expImageMax = 1;
    /// <summary>260920Cl 追加: 実測画像の生値と幅。平坦化の ON/OFF・半値幅を変えても読み直さずに作り直せるよう保持する</summary>
    private double[] expImageRaw = []; private int expImageRawWidth = 0;
    private double[] expImageMeasured = []; // 270102Cl 追加: 読み込んだままの値 (NaN・Inf を残す)。方位の探索と検出器の位置の較正に渡し、欠損の画素を使わせない
    /// <summary>260920Cl 追加 (/simplify): 平坦化後の実測値の置き場。ON/OFF や半値幅を動かすたびに新しい配列を作ると
    /// フル解像度で 1 クリック 11 MB を捨てることになるので、シミュレーション側 (ebsdValuesFlattened) と同じく使い回す</summary>
    private double[] expImageFlattened = [];

    #region 手動で拾ったバンド交点 (晶帯軸) 260921Cl 追加

    /// <summary>作者がパターン上で拾ったバンド交点 (晶帯軸)。実測画像のピクセル座標で持つ。
    /// 実測画像を読み込み直すと全部消える (作者指示)</summary>
    private readonly List<EbsdZoneAxisPick> zoneAxisPicks = [];

    /// <summary>左クリックで選択中の点 (indexControlZoneAxis の編集対象)。-1 で未選択 (261230Cl 訂正)</summary>
    private int selectedZoneAxisPick = -1;

    /// <summary>直近の晶帯軸探索の解。候補行を選んだときに幾何も適用するために保持する</summary>
    private List<EbsdZoneAxisSolution> zoneAxisSolutions = null;

    /// <summary>indexControlZoneAxis へプログラムから書き戻す間、ValueChanged を無視する</summary>
    private bool skipZoneAxisIndexEvent = false;

    /// <summary>実測画像のピクセル座標 → 表示パターン座標 (mm)。検出器中心基準の (u,v) を表示原点へ移す。
    /// 260921Cl 変更: 画素サイズと ±0.5 の画素中心規約は <see cref="EbsdDetectorGeometry.PixelToMm"/> に任せる。
    /// 旧は <c>DetHalfWidth * 2 / expPbmp.Width</c> を 2 箇所へ直書きしており、<see cref="BuildDetectorGeometry"/> と
    /// 合わせて同じ規約が 3 箇所にあった (非正方画素や原点規約を変えると、拾った点だけ黙って半画素ずれる)</summary>
    private PointD ZoneAxisPixelToView(double col, double row)
    {
        var (u, v) = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height).PixelToMm(col, row);
        return new PointD(DetectorCenterView.X + u, DetectorCenterView.Y + v);
    }

    /// <summary>表示パターン座標 (mm) → 実測画像のピクセル座標 (ZoneAxisPixelToView の逆)</summary>
    private (double Col, double Row) ZoneAxisViewToPixel(in PointD view)
    {
        var geom = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height);
        return ((view.X - DetectorCenterView.X) / geom.PixelSize + geom.WidthPx / 2.0 - 0.5,
                (view.Y - DetectorCenterView.Y) / geom.PixelSize + geom.HeightPx / 2.0 - 0.5);
    }

    /// <summary>晶帯軸ピッキングが使える状態か (モード ON かつ実測画像あり)</summary>
    private bool ZoneAxisPickingActive => checkBoxPickZoneAxis.Checked && expPbmp != null;

    #endregion

    /// <summary>expPbmp 差し替え時の不変条件 (旧インスタンス破棄と旧由来 expImage の無効化) を集約。260724Cl 追加</summary>
    private void SetExpPseudoBitmap(PseudoBitmap value)
    {
        expPbmp?.Dispose();
        expPbmp = value;
        expImage = null;
        InvalidateIndexingResults(); //260724Cl: 旧画像の方位候補を失効させる (下の指数付け region)。バンド検出廃止で引数レス化 //260727Cl: FormEBSD.Indexing.cs は本ファイルへ統合済みなので参照先を訂正
    }

    #endregion

    private double[] EnergyArray
    {
        get
        {
            var energyArray = new List<double>();
            for (double energy = numericBoxEnergyStart.Value; energy >= numericBoxEnergyEnd.Value - 0.0000001; energy -= numericBoxEnergyStep.Value)
                energyArray.Add(energy);
            return [.. energyArray];
        }
    }

    public int DetectorDivision = 5;


    #endregion

    #region コンストラクタ、ロード、クローズ
    public FormEBSD()
    {
        InitializeComponent();
        // 261221Ch 追加: 既存のボタン名を案内に使う。読込は傾斜と打ち切りだけで再利用できた旧条件を置き換える。
        toolTip.SetToolTip(buttonCreateMasterPattern, toolTip.GetToolTip(buttonCreateMasterPattern) + "\n" + string.Format(Localization.Loc(
            en: "With the same transport settings, the last electron sample is reused.\nTo draw a new sample, click “{0}”.",
            ja: "輸送条件が同じなら前回の電子を使います。\n新しく抽選するには「{0}」を押してください。",
            de: "Bei gleichen Transportbedingungen wird die letzte Elektronenstichprobe\nwiederverwendet. Für eine neue Stichprobe klicken Sie auf „{0}“.",
            fr: "À conditions de transport identiques, les électrons précédents sont\nréutilisés. Pour un nouveau tirage, cliquez sur « {0} ».",
            es: "Si las condiciones de transporte coinciden, se reutilizan los electrones\nanteriores. Para otra muestra, pulse «{0}».",
            pt: "Com as mesmas condições de transporte, os eletrões anteriores são\nreutilizados. Para uma nova amostra, clique em «{0}».",
            it: "A parità di condizioni di trasporto si riutilizzano gli elettroni precedenti.\nPer un nuovo campione, fare clic su «{0}».",
            ru: "При тех же условиях переноса используется предыдущая выборка\nэлектронов. Для новой выборки нажмите «{0}».",
            zhHans: "输运条件相同时，使用上一次的电子样本。\n如需重新抽样，请点击“{0}”。",
            zhHant: "輸運條件相同時，使用上一次的電子樣本。\n如需重新抽樣，請按「{0}」。",
            ko: "수송 조건이 같으면 이전 전자 표본을 사용합니다.\n새로 추출하려면 ‘{0}’을 누르세요."), buttonSimulateBSE.Text));
        toolTip.SetToolTip(buttonLoadMasterPattern, Localization.Loc(
            en: "Load the master pattern (.rpmp). Saved electrons are reused only\nif their transport settings and incident count match. Otherwise,\nMonte Carlo runs again.",
            ja: "マスターパターン（.rpmp）を読み込みます。\n保存した電子の輸送条件と入射数が一致すると確認できる場合だけ、\nその電子を使います。それ以外はモンテカルロ計算をやり直します。",
            de: "Lädt das Master-Pattern (.rpmp). Gespeicherte Elektronen werden nur\nbei nachweislich gleichen Transportbedingungen und gleicher Zahl\neinfallender Elektronen verwendet. Sonst wird Monte Carlo neu berechnet.",
            fr: "Charge le master pattern (.rpmp). Les électrons enregistrés ne sont\nréutilisés que si les conditions de transport et le nombre d’électrons\nincidents concordent. Sinon, le calcul Monte-Carlo est relancé.",
            es: "Carga el patrón maestro (.rpmp). Los electrones guardados se reutilizan\nsolo si se confirma que coinciden las condiciones de transporte y el número\nde electrones incidentes. En otro caso se repite la simulación de Monte Carlo.",
            pt: "Carrega o master pattern (.rpmp). Os eletrões guardados só são reutilizados\nse as condições de transporte e o número de eletrões incidentes coincidirem.\nCaso contrário, a simulação de Monte Carlo é repetida.",
            it: "Carica il master pattern (.rpmp). Gli elettroni salvati si riutilizzano solo\nse le condizioni di trasporto e il numero di elettroni incidenti coincidono.\nAltrimenti si ripete il calcolo Monte Carlo.",
            ru: "Загрузка мастер-картины (.rpmp). Сохранённые электроны используются\nтолько при подтверждённом совпадении условий переноса и числа\nпадающих электронов. Иначе расчёт Монте-Карло повторяется.",
            zhHans: "读取主花样（.rpmp）。仅在确认输运条件和入射电子数均相同时，\n才使用保存的电子。否则重新进行蒙特卡罗模拟。",
            zhHant: "載入主圖樣（.rpmp）。只有確認輸運條件和入射電子數都相同時，\n才會使用儲存的電子。否則會重新進行蒙地卡羅模擬。",
            ko: "마스터 패턴(.rpmp)을 불러옵니다. 수송 조건과 입사 전자 수가 일치한다고\n확인된 경우에만 저장된 전자를 사용합니다. 그 외에는 몬테카를로 계산을\n다시 실행합니다."));
        // 261104Cl 追加 (issue #68): ステータスバー詳細欄 (AutoSize=False + Spring) の幅を小さく戻す。この幅が「本来ほしい幅」になり、
        //   入らないと欄が丸ごと隠れる。VS デザイナで保存し直すと resx の Size にレイアウト後の幅 (約 1260 px) が書かれるので、ここで毎回戻す。
        toolStripStatusLabelDetail.Size = new Size(1, toolStripStatusLabelDetail.Height);
        numericBoxCoherenceLossDecay.TextChanged += CoherenceLossDecay_TextChanged; // (260928Ch) 同値の再入力や貼り付けも分布別既定値の追従に反映
        HelpPage = "12-ebsd-simulation"; //260529Cl 追加
        // 260731Cl 追加: ダークモード時、ステレオネット (PoleFigureControl) に重ねて配置したチェックボックスとラベルの
        // 背景をキャンバス背景 (CanvasBackColor: ダーク時 #202020) に合わせる (Designer は White 固定)
        if (Application.IsDarkModeEnabled)
            checkBoxDrawAxesInStereonet.BackColor = labelBseStereonetNote.BackColor = CanvasBackColor;

        buttonStop.Click += buttonStop_Click; // (260327Ch) 既存の Stop ボタンは MasterPattern build 停止に使う
        UpdateEbsdTiltCoeffs(); // 260325Cl: tilt 係数を初期値で計算
        checkBoxDrawAxesInStereonet.CheckedChanged += (_, _) => DrawGeometry(); // 260725Ch: 結晶軸表示の切替をステレオネットへ即時反映

        dataGridViewEbsdCandidates.Font = new Font(dataGridViewEbsdCandidates.Font.FontFamily, Math.Max(7f, dataGridViewEbsdCandidates.Font.Size - 1f), dataGridViewEbsdCandidates.Font.Style, dataGridViewEbsdCandidates.Font.Unit); // 260725Ch: 候補一覧を小さい文字にして表示行数を増やす
        dataGridViewEbsdCandidates.RowTemplate.Height = dataGridViewEbsdCandidates.Font.Height + 3; // 260725Ch: フォントに合わせて行高も詰める
        dataGridViewEbsdCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 260725Ch: 候補は行全体を選択
        SyncZoneAxisIndexControl(); // 260921Cl: 点を選ぶまで [u v w] 欄は無効

        // 260724Cl 追加: 表示チェックが ON になったら対応する設定タブを前面に出す
        checkBoxShowDyanmicalEBSD.CheckedChanged += (_, _) => { if (checkBoxShowDyanmicalEBSD.Checked) tabControlPatternSettings.SelectedTab = tabPageOutputParameter; };
        // checkBoxShowExperimentalImage.CheckedChanged += (_, _) => { if (checkBoxShowExperimentalImage.Checked) tabControlPatternSettings.SelectedTab = tabPageExperimentalImage; }; // 260922Cl 廃止 (作者指示): 実測画像の表示 ON でタブを切り替えない
        checkBoxShowOverlays.CheckedChanged += (_, _) => { if (checkBoxShowOverlays.Checked) tabControlSettings.SelectedTab = tabPageOverlays; };
        checkBoxRangesFromMonteCarlo_CheckedChanged(checkBoxRangesFromMonteCarlo, EventArgs.Empty); // 261105Cl 追加 (監査 F5): 既定 ON の範囲欄を読み取り専用にする (Designer の Checked = true ではイベントが来ない)
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        graphicsBox.Refresh();
    }

    private async void buttonFitNistElasticSampler_Click(object sender, EventArgs e)
    {
        var repositoryRoot = NistElasticSamplerPchipGenerator.TryFindRepositoryRoot(AppContext.BaseDirectory)
            ?? NistElasticSamplerPchipGenerator.TryFindRepositoryRoot(Environment.CurrentDirectory);
        if (repositoryRoot == null)
        {
            // 260617Cl 変更: 日本語固定リテラルは英語(neutral)UIで未翻訳に見えるため英語化 (Phase 0)。開発者向け診断のため英語固定で十分。
            // 旧: "ReciPro.sln が見つからず、generated source の出力先を特定できませんでした。"
            MessageBox.Show(this, "ReciPro.sln was not found; could not determine the output location for the generated source.", "NIST elastic sampler compression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var initialDirectory = NistElasticSamplerPchipGenerator.GetOriginalDirectory(repositoryRoot); // (260401Ch) 圧縮元の既定フォルダ解決も Crystallography 側へ寄せる
        using var openFileDialog = new OpenFileDialog()
        {
            Multiselect = true,
            Filter = "NIST elastic sampler (E_*.TXT)|E_*.TXT|Text files (*.txt)|*.txt",
            Title = "Select NIST elastic sampler files",
            InitialDirectory = Directory.Exists(initialDirectory) ? initialDirectory : repositoryRoot,
            RestoreDirectory = true,
            CheckFileExists = true,
        };
        if (openFileDialog.ShowDialog(this) != DialogResult.OK || openFileDialog.FileNames.Length == 0)
            return;

        buttonFitNistElasticSampler.Enabled = false;
        toolStripProgressBar.Value = 0;
        toolStripStatusLabelSummary.Text = "NIST elastic compression";
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true);// 260520Cl SetProgress化 (canonical進捗行)
        toolStripStatusLabelDetail.Text = "";

        var stopwatch = Stopwatch.StartNew();
        var progress = new Progress<NistElasticCompressionProgress>(state =>
        {
            var progressValue = Math.Clamp((int)Math.Round(100.0 * state.OverallProgress), 0, 100);
            toolStripProgressBar.Value = progressValue;
            toolStripStatusLabelSummary.Text = $"NIST elastic compression: Z={state.AtomicNumber}, block {state.BlockIndex}/{state.BlockCount}, {state.Phase}";
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, progressValue / 100.0, "", stopwatch.Elapsed, showRemaining: true);// 260520Cl SetProgress化
            toolStripStatusLabelDetail.Text = $"File {state.FileIndex}/{state.FileCount}: {Path.GetFileName(state.SourcePath)}";
        });

        try
        {
            var compressionResult = await Task.Run(() => NistElasticSamplerPchipGenerator.GenerateCompressedSourcesToRepository(openFileDialog.FileNames, repositoryRoot, progress)); // (260401Ch) 実処理は Crystallography.Atom.NistElastic 側の API を呼ぶ
            stopwatch.Stop();
            toolStripProgressBar.Value = 100;
            toolStripStatusLabelSummary.Text = "NIST elastic compression completed";
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", stopwatch.Elapsed);// 260520Cl SetProgress化 (完了)
            toolStripStatusLabelDetail.Text = $"{compressionResult.SourceFileCount} file(s) processed, {compressionResult.OutputPaths.Count} output file(s).";
            MessageBox.Show(this,
                $"Finished compressing {compressionResult.SourceFileCount} file(s).\r\n" +
                // $"Generated source: {Path.Combine(repositoryRoot, "Crystallography", "Atom", "Generated")}\r\n" +
                $"Generated source: {compressionResult.GeneratedDirectory}\r\n" +
                // $"Generated CSV: {Path.Combine(repositoryRoot, "Crystallography", "Atom", "GeneratedDiagnostics")}",
                $"Generated CSV: {compressionResult.DiagnosticsDirectory}",
                "NIST elastic sampler compression",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            toolStripStatusLabelSummary.Text = "NIST elastic compression failed";
            toolStripStatusLabelProgress.Text = $"Failed after {StatusBarHelper.FormatElapsed(stopwatch.Elapsed)}";
            toolStripStatusLabelDetail.Text = ex.Message;
            MessageBox.Show(this, ex.ToString(), "NIST elastic sampler compression", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            buttonFitNistElasticSampler.Enabled = true;
        }
    }

    #region お蔵入り // (260401Ch) generated / external MC 比較ベンチは standalone 配布版では使わない
    /*
    private async void buttonBenchmarkNistElasticSampler_Click(object sender, EventArgs e)
    {
        var repositoryRoot = NistElasticSamplerPchipGenerator.TryFindRepositoryRoot(AppContext.BaseDirectory)
            ?? NistElasticSamplerPchipGenerator.TryFindRepositoryRoot(Environment.CurrentDirectory);
        if (repositoryRoot == null)
        {
            MessageBox.Show(this, "ReciPro.sln が見つからず、benchmark の出力先を特定できませんでした。", "NIST elastic MC benchmark", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // var originalTextDirectory = Path.Combine(repositoryRoot, "ReciPro", "NistElasticSampler_Original"); // (260401Ch) 旧配置
        var originalTextDirectory = Path.Combine(repositoryRoot, "Crystallography", "Atom", "NistElastic", "Original");
        if (!Directory.Exists(originalTextDirectory))
        {
            MessageBox.Show(this, $"Original TXT folder was not found:\r\n{originalTextDirectory}", "NIST elastic MC benchmark", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var outputDirectory = Path.Combine(repositoryRoot, "ReciPro", "MonteCarloBenchmark");
        Directory.CreateDirectory(outputDirectory);

        var cry = FormMain.Crystal;
        cry.GetFormulaAndDensity();
        // 260612Cl z(平均原子番号)/a(平均原子量)/valenceElectronCount は MonteCarlo.GetMeanAtomicParameters (Multiplicity×Occ 加重) に集約。
        // 旧: 下記 sum1/sum2/sum3 + EstimateAverageValenceElectronCount を直書きし、Multiplicity のみで Occ 抜け (部分占有・固溶体で実組成とずれた)。
        //var sum1 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity * a.AtomicNumber);
        //var sum2 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity);
        //var sum3 = cry.Atoms.Sum(a => a.Multiplicity);
        //var valenceElectronCount = MonteCarlo.EstimateAverageValenceElectronCount(
        //    atoms.Select(atom => (atom.AtomicNumber, AtomStatic.AtomicWeight(atom.AtomicNumber) * atom.Multiplicity))); // (260401Ch)
        var (z, a, valenceElectronCount, meanJEv) = MonteCarlo.GetMeanAtomicParameters(cry.Atoms);//260612Cl
        //260921Cl 変更: 重み付けの不整合を修正し J (Bragg 則) を受け取るようにした。旧シグネチャは 3 要素で J 無し
        // var (z, a, valenceElectronCount) = MonteCarlo.GetMeanAtomicParameters(cry.Atoms);
        var rho = cry.Density;
        var energy = Voltage;
        var sampleTilt = SmpTilt;
        var energyThreshold = EnergyThreshold;
        var sampleRotation = M3.CreateRotationX(sampleTilt);
        var loop = Math.Min(ElasticSamplerBenchmarkLoopCount, BackscatterMonteCarloLoopCount);
        var atoms = cry.Atoms.ToArray();
        var fileStem = $"NistElasticSamplerBenchmark_{DateTime.Now:yyyyMMdd_HHmmss}_E{energy.ToString("0.0", CultureInfo.InvariantCulture)}keV"; // (260401Ch)

        buttonFitNistElasticSampler.Enabled = false;
        buttonBenchmarkNistElasticSampler.Enabled = false;
        toolStripProgressBar.Value = 0;
        toolStripStatusLabelSummary.Text = "NIST elastic MC benchmark";
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true);// 260520Cl SetProgress化 (canonical進捗行)
        toolStripStatusLabelDetail.Text = "";

        var originalSamplerTextDirectory = MonteCarlo.NistElasticSamplerTextDirectory;
        MonteCarlo.NistElasticSamplerTextDirectory = originalTextDirectory; // (260401Ch) benchmark 中は source tree の original TXT を使う
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var progress = new Progress<(int Progress, string Message, string Detail)>(state =>
            {
                toolStripProgressBar.Value = Math.Clamp(state.Progress, 0, 100);
                toolStripStatusLabelSummary.Text = $"NIST elastic MC benchmark: {state.Message}";
                StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, state.Progress / 100.0, "", stopwatch.Elapsed, showRemaining: true);// 260520Cl SetProgress化 (コントロール値の読み戻しをやめ source=state.Progress から ratio を計算)
                toolStripStatusLabelDetail.Text = state.Detail;
            });

            var runs = await Task.Run(() => RunElasticSamplerSourceBenchmark(
                z, a, rho, energy, sampleTilt, energyThreshold, valenceElectronCount, atoms, loop, sampleRotation, progress));

            var summaryPath = WriteElasticSamplerBenchmarkSummaryCsv(outputDirectory, fileStem, runs);
            var depthPath = WriteElasticSamplerBenchmarkHistogramCsv(outputDirectory, fileStem, "depth", "DepthNm", runs, static electron => electron.Depth, 80);
            var energyPath = WriteElasticSamplerBenchmarkHistogramCsv(outputDirectory, fileStem, "energy", "ExitEnergyKev", runs, static electron => electron.Energy, 80);

            stopwatch.Stop();
            toolStripProgressBar.Value = 100;
            toolStripStatusLabelSummary.Text = "NIST elastic MC benchmark completed";
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", stopwatch.Elapsed);// 260520Cl SetProgress化 (完了)
            toolStripStatusLabelDetail.Text = Path.GetFileName(summaryPath);
            MessageBox.Show(this,
                $"Benchmark finished.\r\n" +
                $"Summary: {summaryPath}\r\n" +
                $"Depth histogram: {depthPath}\r\n" +
                $"Energy histogram: {energyPath}",
                "NIST elastic MC benchmark",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            toolStripStatusLabelSummary.Text = "NIST elastic MC benchmark failed";
            toolStripStatusLabelProgress.Text = $"Failed after {StatusBarHelper.FormatElapsed(stopwatch.Elapsed)}";
            toolStripStatusLabelDetail.Text = ex.Message;
            MessageBox.Show(this, ex.ToString(), "NIST elastic MC benchmark", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            MonteCarlo.NistElasticSamplerTextDirectory = originalSamplerTextDirectory;
            buttonFitNistElasticSampler.Enabled = true;
            buttonBenchmarkNistElasticSampler.Enabled = true;
        }
    }

    private ElasticSamplerBenchmarkRunResult[] RunElasticSamplerSourceBenchmark(
        double z, double a, double rho, double energy, double sampleTilt, double energyThreshold, double valenceElectronCount,
        Atoms[] atoms, int loop, M3 sampleRotation, IProgress<(int Progress, string Message, string Detail)> progress = null)
    {
        var sourceConfigs = new (string Name, MonteCarlo.ElasticSamplerDataSources Source)[]
        {
            ("GeneratedOnly", MonteCarlo.ElasticSamplerDataSources.GeneratedOnly),
            ("ExternalTextOnly", MonteCarlo.ElasticSamplerDataSources.ExternalTextOnly),
        };

        var results = new ElasticSamplerBenchmarkRunResult[sourceConfigs.Length];
        for (int sourceIndex = 0; sourceIndex < sourceConfigs.Length; sourceIndex++)
        {
            var sourceConfig = sourceConfigs[sourceIndex];
            progress?.Report((sourceIndex * 50, sourceConfig.Name, "Preparing MonteCarlo"));
            var monte = new MonteCarlo(z, a, rho, energy, sampleTilt, energyThreshold,
                elasticScatteringModel: MonteCarlo.ElasticScatteringModels.MottNistSampler2023,
                inelasticScatteringModel: MonteCarlo.InelasticScatteringModels.DiscreteBulkDiimfpApproximation,
                valenceElectronCount: valenceElectronCount,
                elasticSamplerDataSource: sourceConfig.Source,
                atoms: atoms,
                meanIonizationPotentialEv: meanJEv); // (260401Ch) // 260921Cl J を明示

            var (_, crossSectionNm2, meanFreePathNm, stoppingPowerKevPerNm) = monte.GetParameters(energy);
            var stopwatch = Stopwatch.StartNew();
            var electrons = RunBackscatterMonteCarlo(monte, loop, energyThreshold, sampleRotation, (completed, total) =>
            {
                var localProgress = total > 0 ? completed / (double)total : 0.0;
                var progressValue = sourceIndex * 50 + (int)Math.Round(50.0 * localProgress);
                progress?.Report((progressValue, sourceConfig.Name, $"{completed:#,0} / {total:#,0} electrons"));
            })
            .Select(e => new MonteCarloBenchmarkElectron(e.Depth, e.Energy, e.TotalEnergyLoss, e.HasLastInelasticEvent, e.LastInelasticDepth, e.Vec))
            .ToArray(); // (260401Ch) benchmark は depth / energy / angle の比較に必要な列だけ保持する
            stopwatch.Stop();

            results[sourceIndex] = new ElasticSamplerBenchmarkRunResult()
            {
                SourceName = sourceConfig.Name,
                Source = sourceConfig.Source,
                LoopCount = loop,
                ElapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds,
                CrossSectionNm2 = crossSectionNm2,
                MeanFreePathNm = meanFreePathNm,
                StoppingPowerKevPerNm = stoppingPowerKevPerNm,
                Electrons = electrons,
            };
        }

        progress?.Report((100, "Completed", $"{results.Sum(result => result.Electrons.Length):#,0} accepted electrons"));
        return results;
    }

    private static string WriteElasticSamplerBenchmarkSummaryCsv(string outputDirectory, string fileStem, ElasticSamplerBenchmarkRunResult[] runs)
    {
        var path = Path.Combine(outputDirectory, $"{fileStem}.summary.csv");
        var builder = new StringBuilder();
        builder.AppendLine("Source,LoopCount,AcceptedCount,BseYieldPercent,ElapsedMilliseconds,CrossSectionNm2,MeanFreePathNm,StoppingPowerEvPerNm,MeanExitEnergyKev,MeanTotalEnergyLossKev,MeanDepthNm,DepthP50Nm,DepthP90Nm,DepthP99Nm,MeanLastInelasticDepthNm,MeanExitPolarAngleDeg");
        foreach (var run in runs)
        {
            var acceptedCount = run.Electrons.Length;
            var bseYieldPercent = run.LoopCount > 0 ? 100.0 * acceptedCount / run.LoopCount : 0.0;
            var depths = run.Electrons.Select(e => e.Depth).OrderBy(static value => value).ToArray();
            var lastInelasticDepths = run.Electrons.Where(static e => e.HasLastInelasticEvent).Select(static e => e.LastInelasticDepth).ToArray();
            var meanPolarAngleDeg = acceptedCount > 0
                ? run.Electrons.Average(static electron => Math.Acos(Math.Clamp(electron.Direction.Z, -1.0, 1.0)) * 180.0 / Math.PI)
                : 0.0;

            builder.AppendLine(string.Join(",",
                run.SourceName,
                run.LoopCount.ToString(CultureInfo.InvariantCulture),
                acceptedCount.ToString(CultureInfo.InvariantCulture),
                bseYieldPercent.ToString("G17", CultureInfo.InvariantCulture),
                run.ElapsedMilliseconds.ToString("F3", CultureInfo.InvariantCulture),
                run.CrossSectionNm2.ToString("G17", CultureInfo.InvariantCulture),
                run.MeanFreePathNm.ToString("G17", CultureInfo.InvariantCulture),
                (run.StoppingPowerKevPerNm * 1000.0).ToString("G17", CultureInfo.InvariantCulture),
                (acceptedCount > 0 ? run.Electrons.Average(static e => e.Energy) : 0.0).ToString("G17", CultureInfo.InvariantCulture),
                (acceptedCount > 0 ? run.Electrons.Average(static e => e.TotalEnergyLoss) : 0.0).ToString("G17", CultureInfo.InvariantCulture),
                (acceptedCount > 0 ? depths.Average() : 0.0).ToString("G17", CultureInfo.InvariantCulture),
                ComputeQuantile(depths, 0.50).ToString("G17", CultureInfo.InvariantCulture),
                ComputeQuantile(depths, 0.90).ToString("G17", CultureInfo.InvariantCulture),
                ComputeQuantile(depths, 0.99).ToString("G17", CultureInfo.InvariantCulture),
                (lastInelasticDepths.Length > 0 ? lastInelasticDepths.Average() : 0.0).ToString("G17", CultureInfo.InvariantCulture),
                meanPolarAngleDeg.ToString("G17", CultureInfo.InvariantCulture)));
        }

        File.WriteAllText(path, builder.ToString(), new UTF8Encoding(false));
        return path;
    }

    private static string WriteElasticSamplerBenchmarkHistogramCsv(
        string outputDirectory, string fileStem, string suffix, string quantityName, ElasticSamplerBenchmarkRunResult[] runs,
        Func<MonteCarloBenchmarkElectron, double> selector, int binCount)
    {
        var path = Path.Combine(outputDirectory, $"{fileStem}.{suffix}.csv");
        var allValues = runs.SelectMany(run => run.Electrons.Select(selector)).Where(static value => double.IsFinite(value)).ToArray();
        var min = allValues.Length > 0 ? allValues.Min() : 0.0;
        var max = allValues.Length > 0 ? allValues.Max() : min + 1.0;
        if (!(max > min))
            max = min + 1.0;

        var binWidth = (max - min) / binCount;
        var builder = new StringBuilder();
        builder.AppendLine($"Source,BinIndex,Lower{quantityName},Upper{quantityName},Center{quantityName},Count,Fraction");
        foreach (var run in runs)
        {
            var counts = new int[binCount];
            foreach (var value in run.Electrons.Select(selector))
            {
                if (!double.IsFinite(value))
                    continue;
                int index = (int)Math.Floor((value - min) / binWidth);
                index = Math.Clamp(index, 0, binCount - 1);
                counts[index]++;
            }

            for (int i = 0; i < binCount; i++)
            {
                var lower = min + i * binWidth;
                var upper = lower + binWidth;
                var center = (lower + upper) * 0.5;
                var fraction = run.Electrons.Length > 0 ? counts[i] / (double)run.Electrons.Length : 0.0;
                builder.AppendLine(string.Join(",",
                    run.SourceName,
                    i.ToString(CultureInfo.InvariantCulture),
                    lower.ToString("G17", CultureInfo.InvariantCulture),
                    upper.ToString("G17", CultureInfo.InvariantCulture),
                    center.ToString("G17", CultureInfo.InvariantCulture),
                    counts[i].ToString(CultureInfo.InvariantCulture),
                    fraction.ToString("G17", CultureInfo.InvariantCulture)));
            }
        }

        File.WriteAllText(path, builder.ToString(), new UTF8Encoding(false));
        return path;
    }

    private static double ComputeQuantile(double[] sortedValues, double probability)
    {
        if (sortedValues == null || sortedValues.Length == 0)
            return 0.0;

        if (probability <= 0)
            return sortedValues[0];
        if (probability >= 1)
            return sortedValues[^1];

        var index = probability * (sortedValues.Length - 1);
        var lower = (int)Math.Floor(index);
        var upper = (int)Math.Ceiling(index);
        if (lower == upper)
            return sortedValues[lower];

        var fraction = index - lower;
        return sortedValues[lower] + (sortedValues[upper] - sortedValues[lower]) * fraction;
    }
    */
    #endregion

    private void FormEBSD_Load(object sender, EventArgs e)
    {
        glControlGeo = new GLControlAlpha()
        {
            AllowMouseRotation = true,
            AllowMouseScaling = true,
            AllowMouseTranslating = false,
            Name = "glControlAxes",
            ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
            ProjWidth = 120.0,
            RotationMode = GLControlAlpha.RotationModes.Object,
            Dock = DockStyle.Fill,
            LightPosition = new V3(100, 100, 100),
            BorderStyle = BorderStyle.Fixed3D,

            WorldMatrix = M4.CreateRotationZ(-Math.PI / 2 * 0.2) * M4.CreateRotationY(-Math.PI / 2 * 0.8) * M4.CreateRotationZ(-Math.PI / 2),
        };
        panelGeometry.Controls.Add(glControlGeo);
        if (comboBoxMasterPatternGrid != null && comboBoxMasterPatternGrid.SelectedIndex < 0)
        {
            // int defaultIndex = comboBoxMasterPatternGrid.FindStringExact("256"); // 261223Cl 変更前
            // comboBoxMasterPatternGrid.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0; // (260322Ch) MasterPattern 分解能の既定値は 256 にする
            int defaultIndex = comboBoxMasterPatternGrid.FindStringExact("384"); // 261223Cl 変更 (作者の決定): 256 では点の間隔 (約 0.6°) が粗く、細い線と帯の縁がぼける
            comboBoxMasterPatternGrid.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0;
        }
        //if (comboBoxMonteCarloDepthMode != null && comboBoxMonteCarloDepthMode.SelectedIndex < 0 && comboBoxMonteCarloDepthMode.Items.Count > 0) // 261230Cl 変更前
        if (comboBoxWeakBeamCorrection.SelectedIndex < 0) comboBoxWeakBeamCorrection.SelectedIndex = 0; // 261231Cl 追加
        if (comboBoxMonteCarloDepthMode is { SelectedIndex: < 0, Items.Count: > 0 }) // 261230Cl 変更
            comboBoxMonteCarloDepthMode.SelectedIndex = (int)monteCarloDistributionDepthMode; // 260919Cl 追加: 既定 = 最後の非弾性散乱 (従来動作)
        //if (comboBoxMasterPattern2DHemisphere != null && comboBoxMasterPattern2DHemisphere.SelectedIndex < 0 && comboBoxMasterPattern2DHemisphere.Items.Count > 0) // 261230Cl 変更前
        if (comboBoxMasterPattern2DHemisphere is { SelectedIndex: < 0, Items.Count: > 0 }) // 261230Cl 変更
            comboBoxMasterPattern2DHemisphere.SelectedIndex = 0; // (260322Ch) MasterPattern2D の初期表示半球を +Z にそろえる
        #region MasterPattern3D control // (260322Ch)
        if (glControlMasterPattern3D == null && panelMasterPattern3D != null)
        {
            glControlMasterPattern3D = new GLControlAlpha()
            {
                AllowMouseRotation = true,
                AllowMouseScaling = true,
                AllowMouseTranslating = false,
                Name = "glControlMasterPattern3D",
                ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
                ProjWidth = 2.6,
                RotationMode = GLControlAlpha.RotationModes.Object,
                Dock = DockStyle.Fill,
                LightPosition = new V3(20, 20, 60),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.Black,
                WorldMatrix = M4.CreateRotationX(-Math.PI / 5.0) * M4.CreateRotationY(Math.PI / 5.0),
            };
            panelMasterPattern3D.Controls.Add(glControlMasterPattern3D);
        }
        if (glControlMasterPattern3DAxes == null && panelMasterPattern3DAxes != null)
        {
            glControlMasterPattern3DAxes = new GLControlAlpha()
            {
                AllowMouseRotation = false,
                AllowMouseScaling = false,
                AllowMouseTranslating = false,
                Name = "glControlMasterPattern3DAxes",
                ProjectionMode = GLControlAlpha.ProjectionModes.Orhographic,
                ProjWidth = 2.7,
                RotationMode = GLControlAlpha.RotationModes.Object,
                Dock = DockStyle.Fill,
                LightPosition = new V3(20, 20, 60),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.Black,
                WorldMatrix = glControlMasterPattern3D?.WorldMatrix ?? (M4.CreateRotationX(-Math.PI / 5.0) * M4.CreateRotationY(Math.PI / 5.0)),
            };
            panelMasterPattern3DAxes.Controls.Add(glControlMasterPattern3DAxes);
        }
        if (glControlMasterPattern3D != null)
        {
            glControlMasterPattern3D.WorldMatrixChanged -= glControlMasterPattern3D_WorldMatrixChanged;
            glControlMasterPattern3D.WorldMatrixChanged += glControlMasterPattern3D_WorldMatrixChanged; // (260322Ch) MasterPattern 本体の回転を axes inset へそのまま反映する
        }
        panelMasterPattern3DAxes?.BringToFront(); // (260322Ch) axes inset を MasterPattern3D の右上へ重ねて表示する
        panelMasterPattern3DAxes.Visible = checkBoxMasterPattern3DAxisArrows.Checked; // (260322Ch) 既存チェックボックスで axes inset の表示可否だけ切り替える
        #endregion

        timer.Interval = 1000;
        timer.Tick += Timer_Tick;
        timer.Start();

        SetVector();
        ResetMasterPattern3DAxes(); // (260322Ch) MasterPattern3D axes inset の結晶軸オブジェクトを生成する
        DrawGeometry();
        comboBoxGradient.SelectedIndex = comboBoxScale.SelectedIndex = 0;
        NumericBoxEnergyStart_ValueChanged(sender, e);
        NumericBoxThicknessStart_ValueChanged(sender, e);
        DrawMasterPattern2D(); // (260322Ch) 空の MasterPattern2D でも初期状態を描画しておく
    }

    private void FormEBSD_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        FormMain.toolStripButtonEBSD.Checked = false;
        Visible = false;
    }

    /// <summary>261124Cl 追加 (作者指示 11-24): File → 閉じる。× と同じく隠す (<see cref="FormEBSD_FormClosing"/>)</summary>
    private void closeToolStripMenuItem_Click(object sender, EventArgs e) => Close();

    #endregion

    #region DrawGeometry() OpenGLで入射電子、試料、検出器の幾何学を描画し、ステレオネット上に検出器の輪郭を描画
    /// <summary>試料と電子線が交差する位置は常に(0,0,0)</summary>
    //public void DrawGeometry(int i = -1, int j = -1) // 261231Cl シグネチャ変更前: 選んだセルは selectedCell で持つ
    public void DrawGeometry()
    {
        // 260724Cl 追加: FormMain 未代入 (初期化中) や glControlGeo 生成前 (FormEBSD_Load 前) は描画しない
        if (FormMain == null || glControlGeo == null) return;
        #region OpenGLによる3D描画
        var glObjects = new List<GLObject>();

        //試料の傾き
        var samRot = Matrix3D.RotX(SmpTilt);
        //試料を示す直方体
        var sample = new Parallelepiped(samRot * new V3(-15, -15, -1), samRot * new V3(30, 0, 0), samRot * new V3(0, 30, 0), samRot * new V3(0, 0, 1), new Material(C4.AliceBlue), DrawingMode.SurfacesAndEdges);
        glObjects.Add(sample);

        //検出器の傾き
        // var (sinDetTilt, cosDetTilt) = Math.SinCos(DetTilt); // 261230Cl 未使用 (すぐ下の旧コードだけが使う)
        // var detector = new Cylinder(new V3(0, -DetY, -DetZ), new V3(0, sinDetTilt, -cosDetTilt), DetR, new Material(C4.GreenYellow, 0.7), DrawingMode.Surfaces, true, 2, 180); // 260723Cl 変更前: 円盤 (半径 DetR)
        // 260723Cl 変更: 矩形検出器 (halfW×halfH) を薄い直方体で描画。面内基底は縁描画と同じ RotX(-DetTilt) を使う
        double halfW = DetHalfWidth, halfH = DetHalfHeight;
        var detRotGeo = M3.CreateRotationX(-DetTilt);
        var detCenter = new V3(DetX, -DetY, -DetZ);
        V3 detEx = detRotGeo * new V3(1, 0, 0), detEy = detRotGeo * new V3(0, 1, 0), detEz = detRotGeo * new V3(0, 0, 1);
        var detector = new Parallelepiped(detCenter - halfW * detEx - halfH * detEy - 0.25 * detEz,
            2 * halfW * detEx, 2 * halfH * detEy, 0.5 * detEz, new Material(C4.GreenYellow, 0.7), DrawingMode.SurfacesAndEdges);
        glObjects.Add(detector);

        //XYZ軸
        var len = 50;
        //X軸
        glObjects.Add(new Lines([new V3(0, 0, 0), new V3(len, 0, 0)], 3f, new Material(C4.OrangeRed)));
        glObjects.Add(new TextObject("+X", 10f, new V3(len, 0, 0), 100, true, new Material(C4.OrangeRed), glControlGeo));

        //Y軸
        glObjects.Add(new Lines([new V3(0, 0, 0), new V3(0, -len, 0)], 3f, new Material(C4.YellowGreen)));
        glObjects.Add(new TextObject("+Y", 10f, new V3(0, -len, 0), 100, true, new Material(C4.YellowGreen), glControlGeo));

        //Z軸 = beam
        glObjects.Add(new Lines([new V3(0, 0, 0), new V3(0, 0, -len)], 3f, new Material(C4.MediumPurple)));
        glObjects.Add(new TextObject("+Z (=beam)", 10f, new V3(0, 0, -len), 100, true, new Material(C4.MediumPurple), glControlGeo));

        //照射点から検出器の縁への黄色線
        // 260723Cl 変更: 円周 30 点 → 矩形周 32 点 (RectPerimeter)
        glObjects.AddRange(Enumerable.Range(0, 32).Select(e =>
        {
            var (x, y) = RectPerimeter(e / 32.0 * 4);
            var p = detRotGeo * new V3(halfW * x, halfH * y, 0);
            return new Lines([new V3(0, 0, 0), new(p.X + DetX, p.Y - DetY, p.Z - DetZ)], 1f, new Material(C4.Yellow, 0.7));
        }));

        //電子線方向を示す矢印
        glObjects.Add(new Cone(new V3(0, 0, 0), new V3(0, 0, 100), 5, new Material(C4.Yellow, 0.7), DrawingMode.Surfaces) { IgnoreNormalSides = true });

        //結晶のa, b, c軸を表す矢印
        var max = new[] { Crystal.A, Crystal.B, Crystal.C }.Max();
        var vec = new[] { Crystal.A_Axis, Crystal.B_Axis, Crystal.C_Axis };
        C4[] color = [C4.Red, C4.Green, C4.Blue];
        string[] label = ["a", "b", "c"];
        for (int n = 0; n < 3; n++)
        {
            var v = samRot * Crystal.RotationMatrix * vec[n] / max * 10;
            glObjects.Add(new Cylinder(-v, v * 2 - 2 * v.Normarize(), 0.4, new Material(color[n]), DrawingMode.Surfaces));
            glObjects.Add(new Cone(v, -2 * v.Normarize(), 0.8, new Material(color[n]), DrawingMode.Surfaces));
            glObjects.Add(new TextObject(label[n], 13f, v + 0.1 * v.Normarize(), 0.5, true, new Material(color[n]), glControlGeo));
        }
        glObjects.Add(new Sphere(new V3(0, 0, 0), 1.2, new Material(C4.Gray), DrawingMode.Surfaces));

        glControlGeo.DeleteAllObjects();
        glControlGeo.AddObjects(glObjects);
        glControlGeo.Refresh();
        #endregion OpenGL描画ここまで

        #region ステレオネット上に検出器の輪郭を描画

        var lines = new List<(PointD[], double, Color)>();
        M3 samRot2 = M3.CreateRotationX(SmpTilt), detRot = M3.CreateRotationX(-DetTilt);
        // 260723Cl 変更: DetR*(x,y,0) → (halfW·x, halfH·y, 0) + 中心 X オフセット (DetX)。x,y は ±1 の検出器正規化座標
        var f1 = new Func<double, double, PointD>((x, y)
            => Stereonet.ConvertVectorToSchmidt(samRot2 * (detRot * new V3(halfW * x, halfH * y, 0) + new V3(DetX, -DetY, -DetZ))));

        if (checkBoxDrawAxesInStereonet.Checked)
        {
            var axisA = samRot * (Crystal.RotationMatrix * Crystal.A_Axis);
            var axisB = samRot * (Crystal.RotationMatrix * Crystal.B_Axis);
            var axisC = samRot * (Crystal.RotationMatrix * Crystal.C_Axis);
            poleFigureControl.Circles = [
                (Stereonet.ConvertVectorToSchmidt(axisA), 0.02, Color.Red, true, "a"),
                (Stereonet.ConvertVectorToSchmidt(-axisA), 0.02, Color.Red, true, "-a"),
                (Stereonet.ConvertVectorToSchmidt(axisB), 0.02, Color.Green, true, "b"),
                (Stereonet.ConvertVectorToSchmidt(-axisB), 0.02, Color.Green, true, "-b"),
                (Stereonet.ConvertVectorToSchmidt(axisC), 0.02, Color.Blue, true, "c"),
                (Stereonet.ConvertVectorToSchmidt(-axisC), 0.02, Color.Blue, true, "-c")
                ]; // 260725Ch: 3D幾何表示と同じ結晶a/b/c軸を上半球側の符号で重ねる
        }
        else
            poleFigureControl.Circles = []; // 260725Ch

        var step = 60;
        var range = Enumerable.Range(0, step + 1).Select(e => (double)e);
        // 260723Cl 変更: 検出器輪郭を円周 → 矩形周へ
        lines.Add((
            range.Select(n => 4.0 * n / step).Select(t => { var (x, y) = RectPerimeter(t); return f1(x, y); }).ToArray(),
            2, Color.Yellow));

        int div = DetectorDivision;
        for (int n = 0; n < div + 1; n++)
        {
            lines.Add((range.Select(n => 1 - 2 * n / step).Select(x => f1(2.0 * n / div - 1, x)).ToArray(), 1, Color.Orange));
            lines.Add((range.Select(n => 1 - 2 * n / step).Select(x => f1(x, 2.0 * n / div - 1)).ToArray(), 1, Color.Orange));
        }

        //if ((uint)i < (uint)DetectorDivision && (uint)j < (uint)DetectorDivision) // 261231Cl 変更前
        if (selectedCell is (int i, int j)) // 261231Cl 変更
        {
            var r1 = range.Select(n => n / step);
            lines.Add((
                [
                ..r1.Select(x => f1(2.0 * i / div - 1, 2.0 * (- j - 1 + x)/ div + 1)),
                ..r1.Select(x => f1(2.0 * (i + x) / div - 1, 2.0 * (- j) / div + 1 )),
                ..r1.Select(x => f1(2.0 * (i + 1) / div - 1, 2.0 * (- j - x) / div + 1)),
                ..r1.Select(x => f1(2.0 * (i + 1 - x) / div - 1, 2.0 * (- j - 1) / div + 1 )),
                ], 3, Color.Orange));
        }

        poleFigureControl.Lines = [.. lines];

        poleFigureControl.Draw();
        #endregion ステレオネット上に検出器の輪郭を描画 ここまで

    }

    /// <summary>矩形周 (±1 正規化) 上の点を周回パラメータ t∈[0,4) から返す。260723Cl 追加 (OpenGL 縁線・ステレオネット輪郭・CalcStatistics で共用)</summary>
    private static (double x, double y) RectPerimeter(double t)
    {
        t = (t % 4 + 4) % 4;
        return t < 1 ? (2 * t - 1, -1) : t < 2 ? (1, 2 * (t - 1) - 1) : t < 3 ? (1 - 2 * (t - 2), 1) : (-1, 1 - 2 * (t - 3));
    }
    #endregion

    #region 3Dレンダリングの視点変更
    private void buttonViewFromZ_Click(object sender, EventArgs e) => glControlGeo.WorldMatrix = M4.Identity;

    private void buttonViewFromX_Click(object sender, EventArgs e) => glControlGeo.WorldMatrix = M4.CreateRotationY(-Math.PI / 2) * M4.CreateRotationZ(-Math.PI / 2);

    private void buttonFromSurfaceNormal_Click(object sender, EventArgs e) => glControlGeo.WorldMatrix = M4.CreateRotationX(-numericBoxSampleTilt.RadianValue);

    private void buttonViewQuarter_Click(object sender, EventArgs e)
        => glControlGeo.WorldMatrix = M4.CreateRotationZ(-Math.PI / 2 * 0.2) * M4.CreateRotationY(-Math.PI / 2 * 0.8) * M4.CreateRotationZ(-Math.PI / 2);

    private void buttonMasterPattern3DViewAlong_Click(object sender, EventArgs e)
    {
        if (glControlMasterPattern3D == null || Crystal?.A_Axis == null || Crystal.B_Axis == null || Crystal.C_Axis == null)
            return;

        var (u, v, w) = indexControl.Values;
        var zoneAxis = u * Crystal.A_Axis + v * Crystal.B_Axis + w * Crystal.C_Axis; // (260322Ch) 結晶学的 [u v w] を実空間ベクトルへ変換する
        if (zoneAxis.Length2 < 1e-12)
        {
            toolStripStatusLabelSummary.Text = "Zone axis [u v w] cannot be [0 0 0]."; // 260517Cl 旧挙動を復元: zone axis (0,0,0) を明示的に通知
            return;
        }

        glControlMasterPattern3D.WorldMatrix = GLGeometry.CreateRotationFromZ(zoneAxis.ToOpenTK()).ToMatrix4d(); // (260322Ch) zone axis が viewer の +Z 方向を向くように回転する
        toolStripStatusLabelSummary.Text = $"MasterPattern3D view: [{u} {v} {w}]"; // (260322Ch) // 260406Cl Label1→Label2: 進捗専用に整理
    }

    #endregion

    #region MasterPattern3D axes inset

    private void glControlMasterPattern3D_WorldMatrixChanged(object sender, EventArgs e)
        => SyncMasterPattern3DAxesWorldMatrix();

    private void ResetMasterPattern3DAxes()
    {
        if (glControlMasterPattern3DAxes == null || Crystal?.A_Axis == null || Crystal.B_Axis == null || Crystal.C_Axis == null)
            return;

        var max = new[] { Crystal.A, Crystal.B, Crystal.C }.Max();
        if (max <= 0)
            return;

        var vec = new[] { Crystal.A_Axis / max, Crystal.B_Axis / max, Crystal.C_Axis / max };
        C4[] color = [C4.Red, C4.Green, C4.Blue];
        var obj = new List<GLObject>(7);
        for (int i = 0; i < 3; i++)
        {
            obj.Add(new Cylinder(-vec[i], vec[i] * 2 - 0.3 * vec[i].Normarize(), 0.075, new Material(color[i]), DrawingMode.Surfaces));
            obj.Add(new Cone(vec[i], -0.3 * vec[i].Normarize(), 0.15, new Material(color[i]), DrawingMode.Surfaces));
            // obj.Add(new TextObject(label[i], 13, vec[i] + 0.1 * vec[i].Normarize(), 0, true, new Material(color[i]), glControlMasterPattern3DAxes)); // (260322Ch) MasterPattern3D axes inset は文字ラベルを表示しない
        }
        obj.Add(new Sphere(new V3(0, 0, 0), 0.2, new Material(C4.Gray), DrawingMode.Surfaces));

        glControlMasterPattern3DAxes.DeleteAllObjects();
        glControlMasterPattern3DAxes.AddObjects(obj);
        SyncMasterPattern3DAxesWorldMatrix();
        glControlMasterPattern3DAxes.Refresh();
    }

    private void SyncMasterPattern3DAxesWorldMatrix()
    {
        if (glControlMasterPattern3DAxes == null || glControlMasterPattern3D == null)
            return;

        glControlMasterPattern3DAxes.WorldMatrix = glControlMasterPattern3D.WorldMatrix; // (260322Ch) axes inset は MasterPattern3D と同じ回転状態を使う
    }

    #endregion

    #region その他のイベント

    /// <summary>FormMainから、結晶が変更されたときに呼び出される</summary>
    public void SetCrystal()
    {
        InvalidateIndexingResults(); //260725Ch: 旧結晶または実行中探索の方位候補を新結晶へ適用させない
        composedPatternCache = default; //260725Ch: 旧結晶の MasterPattern をキャッシュ経由で保持し続けない
        patternComposer.ReleaseMasterPattern(); // 261223Cl 追加: 合成器のキャッシュも同じ
        // 260724Cl 追加: 結晶が変わると旧結晶の MasterPattern は無効なので、build 中なら停止したうえで破棄し、依存 UI も無効化する
        if (masterPatternEbsd.IsBuilding)
            masterPatternEbsd.CancelMasterPatternBuild();
        // 261105Cl 追加 (監査 N5): 構築の前段の MC (と Calc BSE の MC) も止める。IsBuilding は Bethe 段からしか true にならないので、
        //   MC の最中に結晶を替えると構築は止まらず、旧結晶の MC (エネルギー・深さ格子、BSE 分布) で新結晶の MasterPattern を作っていた
        monteCarloCts?.Cancel();
        masterPatternEbsd.ClearMasterPattern();
        // 261105Cl 追加 (監査 F 追加 c): MC の結果 (Calc BSE・構築の前段) も旧結晶・旧電圧の組成・密度・E0 で計算したものなので捨てる。
        //   以前は MasterPattern だけを破棄し、「BSE 分布」タブの極点図・ΔE・深さのグラフ (と保存用の電子) が旧結晶のまま残っていた
        // if (BSEs is { Length: > 0 }) // 261221Ch 変更前
        // { // 261221Ch 変更前
            // BSEs = []; // 261221Ch 変更前
            // bsesSampleTilt = double.NaN; // 261221Ch 変更前
            // bsesBasis = ("", double.NaN); // 261221Ch 変更前
            // mcDistribution = null; // 261221Ch 変更前
        // 261221Ch 変更: 結晶の差し替えでも同じ輸送なら電子を残す。分布とマスターは作り直す。
        mcDistribution = null;
        if (lastSample != null && FormMain?.Crystal != null && lastSample.Key == CaptureEbsdInputs().Transport)
            bsesBasis = (MasterPatternFile.CrystalFingerprint(Crystal), Voltage);
        else if (lastSample != null)
        {
            lastSample = null;
            bsesBasis = ("", double.NaN);
            poleFigureControl.Vectors = [];
            graphControlEnergyProfile.ClearProfile();
            graphControlDepthProfile.ClearProfile();
        }
        masterPatternBWarning = ""; // 260919Cl 追加
        toolStripStatusLabelDetail.Text = ""; // 261212Cl 追加 (Q3、codex2 査読): 前の結晶の結果の説明 (B の注記など) を残さない。理由を出す呼び手は、この後で書く
        // tabPageOutputParameter.Enabled = false; // 261105Cl 変更前
        // 261105Cl 変更 (監査 F16・作者決定): タブ全体ではなく、パターンの表示の欄 (Polarity・Color・平坦化、明るさ・コントラスト、BSE 分布の有無とスライス) だけを
        //   構築まで無効にする。同じタブの MC の設定欄 (源の深さ・損失によるコントラスト・蛍光体重み・非晶質層・フィルター・ヒストグラム) は
        //   最初の Simulate や構築の MC に効くので、構築の前から使えるようにする (配置は変えない)
        flowLayoutPanelColorScale.Enabled = flowLayoutPanelBrightness.Enabled = flowLayoutPanelWithBseDistribution.Enabled = false;
        checkBoxShowDyanmicalEBSD.Enabled = false;
        UpdateMasterPatternSelectors();
        DrawMasterPattern2D(); // 3D キャッシュのクリア (ResetMasterPattern3DCache) と placeholder 描画もここで行われる

        SetVector();
        ResetMasterPattern3DAxes(); // (260322Ch) 結晶変更時は MasterPattern3D axes inset も描き直す
        Draw();
    }

    /// <summary>実測画像読み込みで DetWidth/DetHeight を連続設定する際の再入抑止。260724Cl 追加</summary>
    private bool skipDetectorGeometryEvent = false;

    /// <summary>検出器の幾何学条件が変更されたとき (試料傾斜は numericBoxSampleTilt_ValueChanged) (261230Cl 訂正)</summary>
    // private void numericBoxDetRadius_ValueChanged(object sender, EventArgs e) // 260723Cl 旧名: numericBoxDetRadius 廃止に伴い改名
    private void numericBoxDetectorGeometry_ValueChanged(object sender, EventArgs e)
    {
        if (skipDetectorGeometryEvent) return; // 260724Cl 追加
        UpdateEbsdTiltCoeffs(); // 260325Cl: tilt 係数を再計算
        // RebinMcDistribution(); // 260723Cl 追加: 検出器ジオメトリ変更を BSE 重み分布 (8×8 ビン) にも反映 //260921Cl 変更前
        //260921Cl (/simplify): MC 分布は射出半球をビニングするようになり検出器に依存しないので、ここで再ビニングしない。
        //  (1000 万発に増やしたあとでは、numericBox を 1 目盛り動かすたびに全 BSE を捨てて作り直すことになっていた)
        InvalidateIndexingResults(); // 260724Cl 追加: 幾何が変わったら方位候補を失効させる (バンド検出廃止で引数レス化)
        // DrawGeometry(); // 260723Cl 削除: 直後の Draw() 内でも DrawGeometry() が呼ばれ二重描画だった
        Draw();
        CalcStatisticsLater(); // 261231Cl 追加
    }

    private System.Windows.Forms.Timer statisticsTimer; // 261231Cl 追加

    /// <summary>261231Cl 追加: 検出器の配置を変えたあと、エネルギー・深さのグラフを今の範囲で計算し直す。以前は前の範囲のまま残った。
    /// 電子が多いと 1 回に時間がかかるので、値が 0.2 秒変わらなくなってから計算する</summary>
    private void CalcStatisticsLater()
    {
        if (statisticsTimer == null)
        {
            statisticsTimer = new System.Windows.Forms.Timer(components) { Interval = 200 };
            statisticsTimer.Tick += (_, _) => { statisticsTimer.Stop(); CalcStatistics(); };
        }
        statisticsTimer.Stop();
        statisticsTimer.Start();
    }

    /// <summary>試料傾斜が変更されたとき。260723Cl 追加
    /// BSEs は MC 生成時の試料傾斜を織り込み済みのため再ビニングでは反映できない (厳密には MC 再実行が必要。既存挙動どおり stale のまま描画のみ更新)。
    /// <para>261105Cl 変更 (監査 F17・作者決定): 古い傾斜の MC の結果を残さず捨てる (下のコメント)。上の「stale のまま」は変更前の動き</para></summary>
    private void numericBoxSampleTilt_ValueChanged(object sender, EventArgs e)
    {
        UpdateEbsdTiltCoeffs();
        InvalidateIndexingResults(); //260725Ch: SampleTilt は指数付けの lab↔sample 変換を変えるため、候補と実行中結果を失効させる
        // 261105Cl 追加 (監査 F17・作者決定): MC の結果 (BSE の射出方向・エネルギー・深さ、それを射出半球へ分けた重みの分布、「BSE 分布」タブの極点図・ΔE・深さのグラフ) は
        //   MC を回したときの傾斜で決まり、再ビニングでは新しい傾斜にできない。以前は古い傾斜のまま表示と重み付けに使い続けていたので、
        //   結晶・電圧の変更 (4bc81f06) と同じく捨てる。走っている MC (Simulate・構築の前段・読み込み後) も結果が古い傾斜になるので止める
        //   (構築の MC 段なら構築も止まる。結晶・電圧の変更と同じ)。
        //   MasterPattern は残す: Bethe の計算は結晶の座標系で解き、構築の要求 (EBSD.MasterPatternBuildRequest) に傾斜は入らない。
        //   傾斜は合成時に画素ごとの射出方向と μ (EbsdPatternComposer.UpdateTiltCoefficients) として今の値が使われる。
        //   MC 由来なのは格子の取り方 (エネルギーの下限、深さの上限 T) だけで、T を超える経路は同じエネルギーの中で配り直されるので、傾斜を変えても使える
        if (monteCarloCts != null && !monteCarloCts.IsCancellationRequested)
            monteCarloCts.Cancel();
        // if (BSEs is { Length: > 0 } && !(Math.Abs(bsesSampleTilt - SmpTilt) < 1E-9)) // 読み込み時に電子を使い回す判定 (LoadMasterPatternFromAsync) と同じ許容差。NaN なら捨てる // 261221Ch 変更前
        // { // 261221Ch 変更前
            // BSEs = []; // ここから 7 行は SetCrystal の破棄と同じ // 261221Ch 変更前
            // bsesSampleTilt = double.NaN; // 261221Ch 変更前
        if (lastSample != null && bsesSampleTilt != SmpTilt) // 261221Ch 変更: 輸送の照合と同じ厳密な比較
        {
            lastSample = null;
            bsesBasis = ("", double.NaN);
            mcDistribution = null;
            poleFigureControl.Vectors = [];
            graphControlEnergyProfile.ClearProfile();
            graphControlDepthProfile.ClearProfile();
            composedPatternCache = default; // 古い分布で作った ZNCC 照合用の合成も捨てる
            Draw(); // 270102Cl 追加: 先に描く (描画が状態の欄を書き換えるので、後に描くと下の知らせがすぐ消えていた)
            toolStripStatusLabelSummary.Text = "Monte Carlo results discarded";
            toolStripStatusLabelDetail.Text = $"The sample tilt was changed to {SampleTiltDegree:g6}°. Run Simulate again"
                + (MasterPattern != null ? " to weight the master pattern by the BSE distribution (the master pattern does not depend on the tilt and is kept)." : ".");
            return; // 270102Cl 追加
        }
        Draw();
    }

    /// <summary>MC 分布の (energy × depth) 重み付けと深さプロファイルに使う「干渉性後方散乱源の深さ」を現在の深さモードで返す。260919Cl 追加</summary>
    private double GetMonteCarloSourceDepth(in EbsdBackscatteredElectron e, MonteCarloDistributionDepthMode? mode = null) => (mode ?? monteCarloDistributionDepthMode) switch // (/simplify2) ワーカーからは mode を明示して UI フィールドを読まない
    {
        MonteCarloDistributionDepthMode.LastInelasticEventDepth when e.HasLastInelasticEvent => e.LastInelasticDepth,
        MonteCarloDistributionDepthMode.LastDecoherenceEventDepth when e.HasLastDecoherenceEvent => e.LastDecoherenceDepth,
        _ => e.Depth, // transport モード、または該当イベントが無い電子は最後の輸送イベントの深さ
    };

    /// <summary>源の深さモード切替。BSE は 3 種の深さを全部持っているので MC を再実行せずに再ビニングし、統計とパターンを更新する。260919Cl 追加</summary>
    private void ComboBoxMonteCarloDepthMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        monteCarloDistributionDepthMode = (MonteCarloDistributionDepthMode)Math.Clamp(comboBoxMonteCarloDepthMode.SelectedIndex, 0, Enum.GetValues<MonteCarloDistributionDepthMode>().Length - 1); // (/simplify) enum の要素数に追随
        // 261105Cl 追加: 深さ分布 (labelBseDepth) は GetMonteCarloSourceDepth = このモードの深さで描くので、ツールチップもモードに追随させる。
        //  resx の文は「最後の非弾性散乱」固定で、該当イベントが無い電子を「最大侵入深さ」としていた (実際は最後の散乱イベントの深さ = e.Depth)。
        //  起動時も SelectedIndex が -1 から設定されるのでここを必ず通る
        // toolTip.SetToolTip(labelBseDepth, monteCarloDistributionDepthMode switch // 261105Cl 変更前
        // 261105Cl 変更 (監査 F23・作者決定): 末尾に「グラフをダブルクリックで値をコピー」を足す (ΔE のグラフの見出しは resx に同じ文)。
        //   コピーのボタンは無く、GraphControl のダブルクリック (x と y をタブ区切りのテキスト) が唯一のコピーの手段
        toolTip.SetToolTip(labelBseDepth, (monteCarloDistributionDepthMode switch
        {
            MonteCarloDistributionDepthMode.LastTransportEventDepth => Localization.Loc(
                en: "Distribution of the depth (nm) of the last\nscattering event (elastic or inelastic) of the\ndetected backscattered electrons before they\nleft the sample. Follows \"Source depth (MC)\";\nthe same depth weights the master pattern.",
                ja: "検出された後方散乱電子が試料を出る前の最後の散乱\n(弾性・非弾性を問わず) の深さ (nm) の分布です。\n「散乱源の深さ (MC)」の選択に従い、マスターパターンの\n重み付けにも同じ深さを使います。",
                de: "Verteilung der Tiefe (nm) des letzten Streuereignisses\n(elastisch oder inelastisch) der detektierten\nrückgestreuten Elektronen vor dem Austritt aus der\nProbe. Folgt „Quelltiefe (MC)“; mit derselben Tiefe\nwird das Master-Pattern gewichtet.",
                fr: "Distribution de la profondeur (nm) de la dernière\ndiffusion (élastique ou inélastique) des électrons\nrétrodiffusés détectés avant leur sortie de\nl'échantillon. Suit « Profondeur de la source (MC) » ;\nla même profondeur pondère le master pattern.",
                es: "Distribución de la profundidad (nm) de la última\ndispersión (elástica o inelástica) de los electrones\nretrodispersados detectados antes de salir de la\nmuestra. Sigue «Profundidad de la fuente (MC)»; la\nmisma profundidad pondera el patrón maestro.",
                pt: "Distribuição da profundidade (nm) do último\nespalhamento (elástico ou inelástico) dos elétrons\nretroespalhados detectados antes de saírem da\namostra. Segue \"Profundidade da fonte (MC)\"; a\nmesma profundidade pondera o master pattern.",
                it: "Distribuzione della profondità (nm) dell'ultima\ndiffusione (elastica o anelastica) degli elettroni\nretrodiffusi rilevati prima di uscire dal campione.\nSegue \"Profondità della sorgente (MC)\"; la stessa\nprofondità pesa il master pattern.",
                ru: "Распределение глубины (нм) последнего рассеяния\n(упругого или неупругого) зарегистрированных обратно\nрассеянных электронов перед выходом из образца.\nСледует выбору «Глубина источника (MC)»; та же\nглубина используется для взвешивания мастер-картины.",
                zhHans: "被检出的背散射电子离开试样前最后一次散射\n（弹性或非弹性）的深度 (nm) 分布。随“源深度 (MC)”\n的选择而变，主花样加权也使用同一深度。",
                zhHant: "被偵測到的背向散射電子離開試樣前最後一次散射\n（彈性或非彈性）的深度 (nm) 分佈。隨「源深度 (MC)」\n的選擇而變，主圖樣加權也使用同一深度。",
                ko: "검출된 후방산란 전자가 시료를 빠져나가기 전\n마지막 산란(탄성·비탄성 불문)의 깊이(nm)\n분포입니다. '소스 깊이 (MC)' 선택을 따르며,\n마스터 패턴의 가중에도 같은 깊이를 사용합니다."),
            MonteCarloDistributionDepthMode.LastDecoherenceEventDepth => Localization.Loc(
                en: "Distribution of the depth (nm) of the last\ndecoherence event (DW-weighted) of the detected\nbackscattered electrons (electrons without one:\nthe depth of their last scattering event).\nFollows \"Source depth (MC)\"; the same depth\nweights the master pattern.",
                ja: "検出された後方散乱電子の最後のコヒーレンス破壊 (DW 重み)\nの深さ (nm) の分布です (コヒーレンス破壊が無い電子は\n最後の散乱の深さ)。「散乱源の深さ (MC)」の選択に従い、\nマスターパターンの重み付けにも同じ深さを使います。",
                de: "Verteilung der Tiefe (nm) des letzten Kohärenzverlusts\n(DW-gewichtet) der detektierten rückgestreuten\nElektronen (ohne einen solchen: Tiefe des letzten\nStreuereignisses). Folgt „Quelltiefe (MC)“; mit\nderselben Tiefe wird das Master-Pattern gewichtet.",
                fr: "Distribution de la profondeur (nm) de la dernière\ndécohérence (pondérée DW) des électrons rétrodiffusés\ndétectés (sinon : profondeur de leur dernière\ndiffusion). Suit « Profondeur de la source (MC) » ;\nla même profondeur pondère le master pattern.",
                es: "Distribución de la profundidad (nm) de la última\ndecoherencia (ponderada por DW) de los electrones\nretrodispersados detectados (si no hubo ninguna:\nprofundidad de su última dispersión). Sigue\n«Profundidad de la fuente (MC)»; la misma\nprofundidad pondera el patrón maestro.",
                pt: "Distribuição da profundidade (nm) da última\ndecoerência (ponderada por DW) dos elétrons\nretroespalhados detectados (se não houve nenhuma:\nprofundidade do último espalhamento). Segue\n\"Profundidade da fonte (MC)\"; a mesma profundidade\npondera o master pattern.",
                it: "Distribuzione della profondità (nm) dell'ultima\ndecoerenza (pesata DW) degli elettroni retrodiffusi\nrilevati (in sua assenza: profondità dell'ultima\ndiffusione). Segue \"Profondità della sorgente (MC)\";\nla stessa profondità pesa il master pattern.",
                ru: "Распределение глубины (нм) последней потери\nкогерентности (с весом DW) зарегистрированных обратно\nрассеянных электронов (при её отсутствии - глубина\nпоследнего рассеяния). Следует выбору «Глубина\nисточника (MC)»; та же глубина используется для\nвзвешивания мастер-картины.",
                zhHans: "被检出的背散射电子最后一次退相干 (DW 加权) 的\n深度 (nm) 分布（若无退相干则取最后一次散射的\n深度）。随“源深度 (MC)”的选择而变，主花样加权\n也使用同一深度。",
                zhHant: "被偵測到的背向散射電子最後一次退相干 (DW 加權)\n的深度 (nm) 分佈（若無退相干則取最後一次散射的\n深度）。隨「源深度 (MC)」的選擇而變，主圖樣加權\n也使用同一深度。",
                ko: "검출된 후방산란 전자의 마지막 결맞음 상실\n(DW 가중)의 깊이(nm) 분포입니다(결맞음 상실이\n없는 전자는 마지막 산란의 깊이). '소스 깊이 (MC)'\n선택을 따르며, 마스터 패턴의 가중에도 같은 깊이를\n사용합니다."),
            _ => Localization.Loc(
                en: "Distribution of the depth (nm) at which the\ndetected backscattered electrons had their\nlast inelastic scattering event (electrons\nwithout one: the depth of their last\nscattering event). Follows \"Source depth (MC)\";\nthe same depth weights the master pattern.",
                ja: "検出された後方散乱電子が最後に非弾性散乱を起こした深さ\n(nm) の分布です (非弾性散乱が無い電子は最後の散乱の深さ)。\n「散乱源の深さ (MC)」の選択に従い、マスターパターンの\n重み付けにも同じ深さを使います。",
                de: "Verteilung der Tiefe (nm), in der die detektierten\nrückgestreuten Elektronen ihr letztes inelastisches\nStreuereignis hatten (ohne ein solches: Tiefe des\nletzten Streuereignisses). Folgt „Quelltiefe (MC)“;\nmit derselben Tiefe wird das Master-Pattern gewichtet.",
                fr: "Distribution de la profondeur (nm) à laquelle les\nélectrons rétrodiffusés détectés ont subi leur\ndernière diffusion inélastique (sinon : profondeur\nde leur dernière diffusion). Suit « Profondeur de la\nsource (MC) » ; la même profondeur pondère le master\npattern.",
                es: "Distribución de la profundidad (nm) a la que los\nelectrones retrodispersados detectados sufrieron\nsu último evento de dispersión inelástica (si no\nhubo ninguno: profundidad de su última dispersión).\nSigue «Profundidad de la fuente (MC)»; la misma\nprofundidad pondera el patrón maestro.",
                pt: "Distribuição da profundidade (nm) na qual os\nelétrons retroespalhados detectados tiveram seu\núltimo evento de espalhamento inelástico (se não\nhouve nenhum: profundidade do último espalhamento).\nSegue \"Profundidade da fonte (MC)\"; a mesma\nprofundidade pondera o master pattern.",
                it: "Distribuzione della profondità (nm) alla quale\ngli elettroni retrodiffusi rilevati hanno subito\nl'ultimo evento di diffusione anelastica (in sua\nassenza: profondità dell'ultima diffusione). Segue\n\"Profondità della sorgente (MC)\"; la stessa\nprofondità pesa il master pattern.",
                ru: "Распределение глубины (нм), на которой у\nзарегистрированных обратно рассеянных электронов\nпроизошло последнее неупругое рассеяние (при его\nотсутствии - глубина последнего рассеяния).\nСледует выбору «Глубина источника (MC)»; та же\nглубина используется для взвешивания мастер-картины.",
                zhHans: "被检出的背散射电子最后一次发生非弹性散射的\n深度 (nm) 分布（若无非弹性散射则取最后一次散射\n的深度）。随“源深度 (MC)”的选择而变，主花样\n加权也使用同一深度。",
                zhHant: "被偵測到的背向散射電子最後一次發生非彈性散射\n的深度 (nm) 分佈（若無非彈性散射則取最後一次散射\n的深度）。隨「源深度 (MC)」的選擇而變，主圖樣\n加權也使用同一深度。",
                ko: "검출된 후방산란 전자가 마지막으로 비탄성\n산란을 일으킨 깊이(nm)의 분포입니다(비탄성\n산란이 없는 전자는 마지막 산란의 깊이). '소스\n깊이 (MC)' 선택을 따르며, 마스터 패턴의 가중에도\n같은 깊이를 사용합니다."),
        // }); // 261105Cl 変更前
        }) + "\n" + Localization.Loc( // 261105Cl 追加 (監査 F23)
                en: "Double-click the graph to copy its values to the clipboard\nas text (x and y, tab-separated).",
                ja: "グラフをダブルクリックすると、値をテキスト (x と y の\nタブ区切り) でクリップボードにコピーします。",
                de: "Doppelklick auf die Grafik kopiert ihre Werte als Text\n(x und y, tabulatorgetrennt) in die Zwischenablage.",
                fr: "Double-cliquez sur le graphique pour copier ses valeurs\ndans le presse-papiers sous forme de texte (x et y séparés\npar une tabulation).",
                es: "Haga doble clic en la gráfica para copiar sus valores al\nportapapeles como texto (x e y separados por tabulación).",
                pt: "Clique duas vezes no gráfico para copiar seus valores para\na área de transferência como texto (x e y separados por\ntabulação).",
                it: "Fare doppio clic sul grafico per copiarne i valori negli\nappunti come testo (x e y separati da tabulazione).",
                ru: "Двойной щелчок по графику копирует его значения в буфер\nобмена в виде текста (x и y через табуляцию).",
                zhHans: "双击图表可将其数值以文本（x 与 y，以制表符分隔）\n复制到剪贴板。",
                zhHant: "雙擊圖表可將其數值以文字（x 與 y，以定位字元分隔）\n複製到剪貼簿。",
                ko: "그래프를 더블클릭하면 값을 텍스트(x와 y, 탭 구분)로\n클립보드에 복사합니다."));
        if (BSEs == null || BSEs.Length == 0) return;
        RebinMcDistribution();
        if (MasterPattern != null) InvalidateIndexingResults(); // 261231Cl 追加: CoherenceLoss_Changed と同じ理由
        CalcStatistics();
        Draw();
    }

    private readonly System.Windows.Forms.Timer amorphousLayerDebounce = new() { Interval = 200 }; // 260919Cl 追加 (codex 助言): 上下ボタン連打で毎回 全 BSE を再ビニングしない

    /// <summary>表面非晶質層の厚さ変更。BSE は保持しているので MC を再実行せずに再ビニングして再描画する。260919Cl 追加</summary>
    private void NumericBoxAmorphousLayer_ValueChanged(object sender, EventArgs e)
    {
        if (BSEs == null || BSEs.Length == 0) return;
        // RebinMcDistribution(); Draw(); // 260919Cl 変更前: 即時に再ビニング + 再描画
        amorphousLayerDebounce.Stop();
        amorphousLayerDebounce.Tick -= AmorphousLayerDebounce_Tick; amorphousLayerDebounce.Tick += AmorphousLayerDebounce_Tick; // 多重購読を避ける
        if (MasterPattern != null) InvalidateIndexingResults(); // 261231Cl 追加: 前の重みで照合した候補は、再ビニングを待つ間も使わせない (CoherenceLoss_Changed と同じ理由)
        amorphousLayerDebounce.Start(); // 最後の変更から 200 ms 後に 1 回だけ再ビニング (構築開始時は AmorphousLayerThicknessNm を直接読むので保留値の取りこぼしは無い)
    }

    /// <summary>蛍光体応答重みの ON/OFF・E_dead 変更。層厚と同じく保存済み BSE をデバウンス付きで再ビニングする。260919Cl 追加</summary>
    private void PhosphorWeight_Changed(object sender, EventArgs e) => NumericBoxAmorphousLayer_ValueChanged(sender, e);

    /// <summary>260922Cl 追加 (作者指示): エネルギーフィルターの変更。蛍光体応答重みと同じく、保存済み BSE をデバウンス付きで再ビニングする</summary>
    // private void EnergyFilter_Changed(object sender, EventArgs e) => NumericBoxAmorphousLayer_ValueChanged(sender, e); // (260928Ch) 分布別の E_c 既定値追従を追加する前
    private void EnergyFilter_Changed(object sender, EventArgs e) // (260928Ch) GA 分布の切替時だけ未編集 E_c を既定値へ追従
    {
        if (sender == checkBoxEnergyHistogram && !coherenceLossDecayManuallyEdited)
        {
            var defaultKeV = EnergyHistogram ? HistogramCoherenceLossDecayDefaultKeV : GaussianCoherenceLossDecayDefaultKeV;
            if (numericBoxCoherenceLossDecay.Value != defaultKeV)
            {
                applyingDistributionCoherenceLossDefault = true;
                try { numericBoxCoherenceLossDecay.Value = defaultKeV; }
                finally { applyingDistributionCoherenceLossDefault = false; }
            }
        }
        NumericBoxAmorphousLayer_ValueChanged(sender, e);
    }

    /// <summary>260920Cl 追加 (作者指示): 損失依存のコントラスト係数の ON/OFF・E_c 変更。
    /// これは MasterPattern のスライスを合成するときの重みだけを変えるので、MC の再ビニングも MasterPattern の再構築も要らない。再描画だけで足りる</summary>
    private void CoherenceLoss_Changed(object sender, EventArgs e)
    {
        if (sender == numericBoxCoherenceLossDecay && !applyingDistributionCoherenceLossDefault)
            coherenceLossDecayManuallyEdited = true; // (260928Ch) ユーザーが E_c を編集した後は分布切替で上書きしない
        composedPatternCache = default; //ZNCC 照合用の合成も作り直す
        if (MasterPattern != null) InvalidateIndexingResults(); // 261231Cl 追加: 前の重みで照合した候補と、実行中の探索・較正の結果を残さない
        if (MasterPattern != null) Draw();
    }

    private void CoherenceLossDecay_TextChanged(object sender, EventArgs e) // (260928Ch) 値が数値として変わらない入力も手編集として扱う
    {
        if (!applyingDistributionCoherenceLossDefault)
            coherenceLossDecayManuallyEdited = true;
    }

    private void AmorphousLayerDebounce_Tick(object sender, EventArgs e) // 260919Cl 追加
    {
        amorphousLayerDebounce.Stop();
        if (BSEs == null || BSEs.Length == 0) return;
        RebinMcDistribution();
        Draw();
    }

    /// <summary>保存済み BSE を再ビニングして mcDistribution を作り直す (MC 本体は再実行しない)。260723Cl 追加。
    /// 260921Cl: 射出半球のビニングになって検出器に依存しなくなったので、呼ぶのは (energy × depth) 格子・源の深さモード・
    /// 非晶質層・蛍光体重みが変わったときだけ (旧: 検出器幾何の変更でも呼んでいた)。</summary>
    /// <param name="allowCreate">260921Cl 追加: true なら分布がまだ無くても作る (ファイルから電子を読み込んだとき)</param>
    //旧シグネチャ: private void RebinMcDistribution()
    private void RebinMcDistribution(bool allowCreate = false)
    {
        //if (mcDistribution == null || BSEs == null || BSEs.Length == 0 || MasterPattern == null || MasterPattern.Energies.Length == 0) //260725Ch 変更前: 空Depthsだけがctorへ到達
        //if (mcDistribution == null || BSEs == null || BSEs.Length == 0 || MasterPattern == null || MasterPattern.Energies.Length == 0 || MasterPattern.Depths.Length == 0) //260725Ch //260921Cl 変更前
        if ((mcDistribution == null && !allowCreate) || BSEs == null || BSEs.Length == 0 || MasterPattern == null || MasterPattern.Energies.Length == 0 || MasterPattern.Depths.Length == 0)
            return;
        var bseRaw = BSEs.Select(e => (
            // monteCarloDistributionDepthMode == MonteCarloDistributionDepthMode.LastInelasticEventDepth && e.HasLastInelasticEvent // 260919Cl 変更前
            //     ? e.LastInelasticDepth
            //     : e.Depth,
            GetMonteCarloSourceDepth(e), // 260919Cl 変更: 3 モード (inelastic / transport / decoherence) を 1 か所で解決
                e.Vec, e.Energy)).ToArray();
        // mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, DetTilt, DetX, DetY, DetZ, DetHalfWidth, DetHalfHeight, MasterPattern.Energies, MasterPattern.Depths); // 260919Cl 変更前
        // mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, DetTilt, DetX, DetY, DetZ, DetHalfWidth, DetHalfHeight, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm); // 260919Cl 変更前
        // mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, DetTilt, DetX, DetY, DetZ, DetHalfWidth, DetHalfHeight, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm, energyWeightDeadKeV: McEnergyWeightDeadKeV); // 260919Cl 表面非晶質層 + エネルギー重み (試行) // 260921Cl 変更前 (検出器ビニング)
        //260921Cl 変更 (作者指示): 検出器ではなく射出半球をビニングするので、検出器幾何ではなく試料傾斜を渡す
        //260921Cl (/simplify): 傾斜は UI の現在値 (SmpTilt) ではなく、BSE を作ったときの値 (bsesSampleTilt)
        //mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, double.IsFinite(bsesSampleTilt) ? bsesSampleTilt : SmpTilt, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm, energyWeightDeadKeV: McEnergyWeightDeadKeV); // 260919Cl 表面非晶質層 + エネルギー重み (試行) //260922Cl 変更前
        //mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, double.IsFinite(bsesSampleTilt) ? bsesSampleTilt : SmpTilt, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm, energyWeightDeadKeV: McEnergyWeightDeadKeV,
        //    energyFilterMinKeV: McEnergyFilterMinKeV); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加 //260923Cl 変更前
        //mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, double.IsFinite(bsesSampleTilt) ? bsesSampleTilt : SmpTilt, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm, energyWeightDeadKeV: McEnergyWeightDeadKeV,
        //    energyFilterMinKeV: McEnergyFilterMinKeV, absorptionLengthNm: McAbsorptionLengthNm(MasterPattern.Energies, monteCarloDistributionDepthMode)); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加。260923Cl dec モードの二重計上の除去 //260925Cl 変更前
        mcDistribution = new EbsdMonteCarloDistribution(bseRaw, Voltage, double.IsFinite(bsesSampleTilt) ? bsesSampleTilt : SmpTilt, MasterPattern.Energies, MasterPattern.Depths, amorphousLayerNm: AmorphousLayerThicknessNm, energyWeightDeadKeV: McEnergyWeightDeadKeV,
            energyFilterMinKeV: McEnergyFilterMinKeV, absorptionLengthNm: McAbsorptionLengthNm(MasterPattern.Energies, monteCarloDistributionDepthMode),
            energyHistogram: EnergyHistogram); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加。260923Cl dec モードの二重計上の除去。260925Cl エネルギー分布のヒストグラム
        composedPatternCache = default; // 260725Cl 追加 (/simplify): 旧 MC 分布と MasterPattern を掴んだままにしない (grid 512 で数百 MB を次のクリックまで保持していた)
    }

    /// <summary>260923Cl 追加 (案 d §2.2): 源の深さを「最後のコヒーレンス破壊事象」で取るモードでは、MC の深さ分布に入っている熱散漫の
    /// 生存確率とマスターパターンの平均吸収が同じものを 2 回掛けるので、Bloch 波の平均吸収長 λ_abs(E) を分布へ渡して取り除く。
    /// 他のモード (既定 = 最後の非弾性) では null (従来どおり)。</summary>
    // private double[] McAbsorptionLengthNm(double[] energies, MonteCarloDistributionDepthMode mode) // 261212Cl 旧シグネチャ
    //     => mode == MonteCarloDistributionDepthMode.LastDecoherenceEventDepth && Crystal != null && energies != null && energies.Length > 0
    //         ? new BetheMethod(Crystal).MeanAbsorptionLengthNm(energies) : null;
    // 261212Cl 変更 (Q3、codex2 査読): B 未設定の席を、MC・マスターパターンと同じ 0.5 Å² で補った写しで求める (元の結晶のままだと全席 B = 0 で吸収長が ∞ になり、補正が効かない)。
    // 261220Ch: 表示の更新だけがここを呼ぶ。MC のワーカー用には開始時に吸収長計算の条件を固定する。
    // private double[] McAbsorptionLengthNm(double[] energies, MonteCarloDistributionDepthMode mode, Crystal crystal = null) // 261220Ch 変更前
    private double[] McAbsorptionLengthNm(double[] energies, MonteCarloDistributionDepthMode mode)
    {
        if (mode != MonteCarloDistributionDepthMode.LastDecoherenceEventDepth || energies == null || energies.Length == 0 || Crystal == null) return null;
        // return new BetheMethod(copy).MeanAbsorptionLengthNm(energies);
        return BetheMethod.ForMonteCarloAbsorption(Crystal).MeanAbsorptionLengthNm(energies); // 261220Ch
    }

    /// <summary>BSE 重みを使う前に、mcDistribution の (energy × depth) 格子を現在の MasterPattern へ揃える。260727Cl 追加。
    /// MC は MasterPattern 構築とは別のタイミングでも走る (Calc BSE / 再ビニング / build 中止) ので、
    /// (260921Cl: 射出半球のビニングになり、検出器幾何の変更では再ビニングしなくなった)
    /// 両者の格子はずれ得る。ずれたまま weighted 合成へ渡すと添字 wIdx = ei*dLen + di が別スライスの重みを指し、
    /// 例外も警告も出さずに物理的に誤ったパターンを描く (dLen が増える方向なら IndexOutOfRange)。
    /// 保存済み BSE から再ビニングして揃え、揃えられなければ false を返す (呼び出し側は BSE 重みを使わない)。</summary>
    private bool EnsureMcDistributionMatchesMasterPattern()
    {
        if (mcDistribution == null || MasterPattern == null) return false;
        if (mcDistribution.MatchesGridOf(MasterPattern)) return true;
        RebinMcDistribution();
        return mcDistribution != null && mcDistribution.MatchesGridOf(MasterPattern);
    }

    private void FormEBSD_VisibleChanged(object sender, EventArgs e)
    {
        // 261105Cl 追加 (監査 F22): 隠すとき (Visible = false) にも下の SetVector・3D の軸・DrawGeometry (GL)・DrawMasterPattern2D を回していた。
        //   以下の処理はすべて再表示のためのもの (先頭の sizeControl と #15 の照合の 2 ブロックはもともと Visible のときだけ) なので、隠すときは何もしない
        if (!Visible) return;
        // 260723Cl 追加: sizeControl を graphicsBox の現在サイズで初期化 (FormDiffractionSimulator と同方式)
        if (Visible && graphicsBox.ClientSize.Width > 0 && graphicsBox.ClientSize.Height > 0)
        {
            skipViewEvent = true;
            try { sizeControl.Value = graphicsBox.ClientSize; }
            finally { skipViewEvent = false; }
        }
        // 261105Cl 追加 (監査 #15): 窓を閉じている間は FormMain が SetCrystal を呼ばないので、閉じている間に結晶を替えて開き直すと
        //   旧結晶の MasterPattern (構築中ならその構築) のまま表示・指数付けしていた。作成時の結晶・電圧と比べ、違えば SetCrystal と同じく止めて破棄する。
        //   名前・色・方位だけの違い (指紋が同じ) なら物理的に同じ MasterPattern なので残す
        // 261105Cl 変更 (監査 F 追加 c): MasterPattern が無く Calc BSE の結果だけがあるときも、旧結晶・旧電圧のものなら捨てる (1 時間以内に書かれた行なので旧行は残さない)
        if (Visible && FormMain?.Crystal != null
            && (((MasterPattern != null || masterPatternEbsd.IsBuilding) && !MasterPatternBasisIsCurrent)
                || (BSEs is { Length: > 0 } && bsesBasis != (MasterPatternFile.CrystalFingerprint(Crystal), Voltage))))
        {
            bool hadMasterPattern = MasterPattern != null || masterPatternEbsd.IsBuilding; // 261105Cl 追加
            SetCrystal(); // 下の SetVector・3D の軸・DrawGeometry・DrawMasterPattern2D もここで済む
            toolStripStatusLabelSummary.Text = hadMasterPattern ? "MasterPattern discarded" : "Monte Carlo results discarded"; // 261105Cl 変更
            toolStripStatusLabelDetail.Text = "The crystal or the accelerating voltage was changed while this window was closed. "
                + (hadMasterPattern ? "Build the master pattern again." : "Run Simulate again."); // 261105Cl 変更
            return;
        }
        SetVector();
        ResetMasterPattern3DAxes(); // (260322Ch) 再表示時に MasterPattern3D axes inset も現在の結晶へ合わせる
        DrawGeometry();
        DrawMasterPattern2D(); // (260322Ch) 再表示時に MasterPattern2D も同期する
    }

    private void radioButtonKikuchiThresholdOfStructureFactor_CheckedChanged(object sender, EventArgs e)
    {
        if (sender is RadioButton b && b.Checked)
        {
            SetVector();
            Draw();
        }
    }

    private void numericBoxKikuchiThresholdOfStructureFactor_ValueChanged(object sender, EventArgs e) => SetVector();

    private void colorControlExcessLine_ColorChanged(object sender, EventArgs e) => Draw();

    //private void waveLengthControl_WavelengthChanged(object sender, EventArgs e) => SetVector(); //260725Ch 変更前
    private void waveLengthControl_WavelengthChanged(object sender, EventArgs e)
    {
        // 261105Cl 追加 (監査 #16): MasterPattern は作成時の電圧で決めたエネルギー格子 (MC の損失分布) で解いてあるので、電圧を変えたら使えない。
        //   以前は古い MasterPattern を残したまま菊池線だけ新しい波長で描き、損失依存のコントラスト A(E) も新しい E0 で損失 E0 − E を計算していた
        //   (E0 を作成時のエネルギー格子より下げると損失が負になり、減衰が黙って効かなくなる)。ZNCC の合成キャッシュの鍵にも電圧は入っていない。
        //   結晶の変更と同じく、構築中なら止めて破棄する (SetCrystal は SetVector・候補の失効・合成キャッシュの破棄・再描画も行う)
        // 261105Cl 変更 (監査 F 追加 c): Calc BSE の結果 (極点図・ΔE・深さ) だけのときも、旧電圧のものなら捨てる (1 時間以内に書かれた行なので旧行は残さない)
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null || (MasterPattern != null && !MasterPatternBasisIsCurrent)
            || (BSEs is { Length: > 0 } && bsesBasis.VoltageKeV != Voltage))
        {
            bool hadMasterPattern = MasterPattern != null || masterPatternEbsd.IsBuilding; // 261105Cl 追加
            SetCrystal();
            toolStripStatusLabelSummary.Text = hadMasterPattern ? "MasterPattern discarded" : "Monte Carlo results discarded"; // 261105Cl 変更
            toolStripStatusLabelDetail.Text = $"The accelerating voltage was changed to {Voltage:g6} kV. "
                + (hadMasterPattern ? "Build the master pattern again." : "Run Simulate again."); // 261105Cl 変更
            return;
        }
        SetVector();
        InvalidateIndexingResults(); //260725Ch: 波長は反射カタログとpair-angle幅尤度を変えるため旧候補を失効
    }

    #endregion

    #region メイン描画関数
    /// <summary>描画関数</summary>
    /// <param name="rotating">261117Cl 追加 (issue #73): 結晶の回転から呼ぶとき true (FormMain.SetRotation)。
    /// マウスのボタンを押したまま回している間は、縮小したラスターで軽く描く (<see cref="dragPreviewScale"/>)</param>
    //public void Draw(Graphics g = null) // 261117Cl シグネチャ変更前
    public void Draw(Graphics g = null, bool rotating = false)
    {
        //261117Cl 追加 (issue #73): ドラッグで回している間の軽い表示。縮小率はドラッグの最初の 1 回で決め、ボタンを離すまで変えない
        //  (途中で変えるとラスターの大きさが毎回変わり、バッファを作り直し続けるため)
        if (rotating && dragPreviewScale == 1 && Control.MouseButtons != MouseButtons.None && lastFullRenderMs > DragPreviewTargetMs)
        {
            dragPreviewScale = Math.Min(MaxDragPreviewScale, (int)Math.Ceiling(Math.Sqrt(lastFullRenderMs / DragPreviewTargetMs)));
            if (dragPreviewTimer == null)
            {
                dragPreviewTimer = new System.Windows.Forms.Timer { Interval = 30 };
                dragPreviewTimer.Tick += (_, _) =>
                {
                    if (Control.MouseButtons != MouseButtons.None) return;
                    dragPreviewTimer.Stop();
                    dragPreviewScale = 1;
                    if (lastRenderWasPreview) { DrawEBSD(); DrawOverlays(); } //離した後に別の描画 (graphicsBox_MouseUp の Draw など) が済んでいれば描き直さない
                };
            }
            dragPreviewTimer.Start();
        }
        DrawEBSD();
        DrawOverlays(g);
        DrawGeometry();
    }
    #endregion

    #region MasterPattern から EBSD パターンを生成、描画

    bool skipEBSD_Rendering = false;

    /// <summary>直近に表示した EBSD 描画ステータス (経過時間を除いた部分)。260726Cl 追加:
    /// 同じ内容の再描画でステータスバーを書き換えないための鍵。パン・ズーム・回転が完了メッセージを潰さないようにする</summary>
    string lastEbsdRenderStatusKey = null;
    /// <summary>260919Cl 追加: 直近に構築した MasterPattern の B の注記 (261212Cl: 補ったときは "B = 0.5 Å² assumed at ... | "、補った記録の無い B 未設定のファイルでは "WARNING: ... | "、または空)。完了時のステータスは直後の preview 描画
    /// (DrawMasterPattern2D の "MasterPattern preview" 行) に上書きされるので、preview 側の行にも同じ警告を付ける。
    /// 261104Cl 変更: 末尾 → 文頭へ。詳細欄は狭いと右端で切れるので (Designer 冒頭の 261104Cl 注記)、警告を先に置いて残す</summary>
    string masterPatternBWarning = "";
    /// <summary>261212Cl 追加 (Q3): 補った B の記録 (Crystal.FillMissingB) から、状態の欄の文頭に置く短い注記を作る (席の名前は省く)</summary>
    static string BNotice(string assumedB) => assumedB == "" ? "" : $"{assumedB.Split(':')[0]} (B not set) | ";
    /// <summary>261104Cl 追加: 自動実行 (PrepareCaptureForGuiAudit) からの構築ではダイアログを出さない (モーダルで止まるため。261212Cl: B の確認は廃止したので、残りは範囲の不正の知らせ)</summary>
    bool skipDisplacementParameterPrompt;
    // <summary>261118Cl 追加: 撮影ハーネス (GuiCapture) 用。true のとき、自動実行の構築でも B=0 のサイトに確認の OK と同じ 0.5 Å² を入れてから組む (ダイアログは出さない)。
    // 既定 false = 従来どおり B=0 のまま組む (tools のハーネスの挙動は変えない。EbsdIndexTune は PrepareCaptureForGuiAudit を引数なしの反射で呼ぶので、引数でなく欄にした)。
    // 2026-11-18 の /pages で DB の結晶 (B=0) のまま組み、マスターパターンと EBSD パターンが真っ黒に撮れた</summary>
    // internal bool CaptureFillZeroB; // 261212Cl 廃止 (Q3): 構築がいつも写しの中で補う
    /// <summary>261118Cl 追加: 撮影ハーネス (GuiCapture) 用。「背景を平坦化」を入れる。作者決定 (2026-11-18): 既定 (コントラスト 0・平坦化なし) のままでは
    /// BSE の背景が明るく、バンドが背景の 3 % ほどでマニュアルの図で見えない。撮影のときだけで、既定は変えない</summary>
    internal void CaptureFlattenBackground() => checkBoxFlattenBackground.Checked = true;
    private double[] ebsdValues = []; // 260325Cl: EBSD パターン描画用バッファ (サイズ変更時のみ再割り当て)
    private double[] ebsdValuesFlattened = []; // 260920Cl 追加: 背景平坦化 (ImageProcess.SubtractGaussianBackground) の出力バッファ (ebsdValues は生値のまま)
    private double[] ebsdValuesPadded = [], ebsdValuesPaddedFlattened = []; // 260921Cl 追加: 平坦化の縁対策で視野の外側まで広げて合成・平坦化するバッファ (DrawEBSDCore の pad 参照)
    private double[] ebsdModelBackground = [], ebsdValuesMinusBackground = []; // 260921Cl 追加: 合成器の背景 B と P − B (平坦化の入力)
    private (int Width, int Height) ebsdCachedSize = (0, 0); // 260325Cl: PseudoBitmap 再生成判定用
    private int masterPatternCombinationModel = 2; // (260325Ch) 0=current, 1=globally normalized master, 2=absolute MC x differential master

    /// <summary>回転のドラッグ中に使うラスターの縮小率 (縦横それぞれ 1/n。1 = 縮小しない)。261117Cl 追加 (issue #73):
    /// BSE 分布つきの加重合成 (エネルギー 16 段 × 深さ 40 点) や背景の平坦化は 1 回に数百 ms かかり、ドラッグで回すとカクつく
    /// (v.4.942 はエネルギー 8 段・平坦化なしで軽かった)。ドラッグの最初の 1 回で、直近の通常の描画時間 <see cref="lastFullRenderMs"/> から
    /// <see cref="DragPreviewTargetMs"/> に収まる n を決め (時間は画素数に比例 = 1/n² とみる)、ボタンを離したら元の解像度で描き直す。
    /// 合成モデル・平坦化はそのまま使うので、ドラッグ中の見た目は粗くなるだけで中身は変わらない</summary>
    private int dragPreviewScale = 1;
    private const double DragPreviewTargetMs = 30; // 261117Cl 追加
    private const int MaxDragPreviewScale = 8; // 261117Cl 追加
    /// <summary>縮小しない DrawEBSD の直近の所要時間 (ms)。261117Cl 追加</summary>
    private double lastFullRenderMs;
    /// <summary>直近の DrawEBSD が縮小ラスターだったか (ボタンを離したときに描き直すかの判定)。261117Cl 追加</summary>
    private bool lastRenderWasPreview;
    /// <summary>ボタンが離されたかを見るタイマー (ドラッグ中だけ動かす)。261117Cl 追加:
    /// 回転のドラッグはメイン画面・ステレオネット・回折シミュレーターなど他のフォームからも来るので、マウスのイベントでなくボタンの状態を見る</summary>
    private System.Windows.Forms.Timer dragPreviewTimer;

    /// <summary>MasterPattern → 表示ラスターの合成器 (ピクセルごとの参照テーブル + 3 つの合成モデル)。260726Cl 追加:
    /// ルックアップテーブル構築と 6 つの合成カーネルは Crystallography/EBSD/EbsdPatternComposer.cs へ移設した
    /// (GUI 非依存の純計算。ここに残るのは UI 値の読み取りと表示だけ)</summary>
    private readonly EbsdPatternComposer patternComposer = new();

    /// <summary>DetTilt/SmpTilt から回転係数を再計算する。260325Cl 追加 (260726Cl: 本体は EbsdPatternComposer へ移設)</summary>
    private void UpdateEbsdTiltCoeffs() => patternComposer.UpdateTiltCoefficients(DetTilt, SmpTilt, DetY, DetZ);

    private const int MaxPatternRasterSize = 2048;

    /// <summary>EBSD パターン計算に使うラスターサイズ。260723Cl 追加
    /// 260724Cl 変更: 検出器ピクセル数 → graphicsBox の画面ピクセル数 (パターンを検出器矩形でなく視野全体に描くため)。
    /// メモリ・速度保護のため、画面では最大辺 MaxPatternRasterSize にアスペクト比を保ってクランプする (270102Cl 変更: 保存・コピーでは MaxExportPixel)。</summary>
    private (int Width, int Height) PatternRasterSize
    {
        get
        {
            // double w = DetPixelWidth, h = DetPixelHeight; // 260724Cl 変更前: 検出器固有ピクセル
            // double w = graphicsBox.ClientSize.Width, h = graphicsBox.ClientSize.Height; // 260725Cl 変更前
            double w = CanvasSize.Width, h = CanvasSize.Height; // 260725Cl 変更: Copy 用オフスクリーン描画に対応 (通常は graphicsBox と同値)
            if (w <= 0 || h <= 0) return (0, 0);
            var max = Math.Max(w, h);
            //if (max > MaxPatternRasterSize) { w *= MaxPatternRasterSize / max; h *= MaxPatternRasterSize / max; } // 270102Cl 変更前: 2048 画素を超える検出器の CSV が、縮めた格子の値なのに、検出器の画素の間隔で並んだものと書かれていた
            double limit = renderCanvasOverride == null ? MaxPatternRasterSize : MaxExportPixel; // 270102Cl 変更
            if (max > limit) { w *= limit / max; h *= limit / max; }
            return (Math.Max(1, (int)Math.Round(w)), Math.Max(1, (int)Math.Round(h)));
        }
    }

    /// <summary>ラスター (width×height) のピクセル中心を表示パターン座標 (mm、検出器中心基準) へ写す係数。260724Cl 追加
    /// px_view = (2w+1-width)·ScaleW + OffX (= viewPan.X)。ラスターは現在の視野 (ClientSize×Resolution、中心 ViewCenter) 全体をカバーする。
    /// EbsdPatternComposer の BuildLookupTable と Weighted 3 モデルの detNorm 計算で共用 (EbsdRasterView として渡す)。260726Cl: 旧名 BuildEbsdLookupTable</summary>
    private (double ScaleW, double ScaleH, double OffX, double OffY) GetRasterToViewParams(int width, int height)
        //=> (graphicsBox.ClientSize.Width * Resolution / (2.0 * width), // 260725Cl 変更前
        //    graphicsBox.ClientSize.Height * Resolution / (2.0 * height),
        => (CanvasSize.Width * Resolution / (2.0 * width), // 260725Cl 変更: Copy 用オフスクリーン描画に対応
            CanvasSize.Height * Resolution / (2.0 * height),
            viewPan.X, viewPan.Y);

    public void DrawEBSD()
    {
        // 260724Cl 追加: 検出器面が試料原点を通る退化配置 (CameraLength2≈0) では視線方向が定義できない (ゼロ長ベクトル→NaN)。
        // その場合は古いパターン画像も隠す (patternBitmap は Pbmp 借用参照なので Dispose しない)
        //if (MasterPattern == null || CameraLength2 <= 1E-6) { patternBitmap = null; return; } // 270102Cl 変更前
        if (MasterPattern == null || CameraLength2 <= 1E-6) { patternBitmap = null; ebsdValues = []; return; } // 270102Cl 変更: 前の配置の値を残すと、今の配置の値として保存されていた
        if (skipEBSD_Rendering) return;

        // int width = graphicsBox.ClientRectangle.Width, height = graphicsBox.ClientRectangle.Height; // 260723Cl 変更前: 画面ピクセル=計算ピクセル (固定表示)
        var (width, height) = PatternRasterSize; // 260723Cl 変更: クランプ付きラスターで計算し、画面への配置は DrawOverlays が担う // 260724Cl: ラスター=現在の視野全体
        if (width <= 0 || height <= 0) return;
        //261117Cl 追加 (issue #73): 回転のドラッグ中は縮小したラスターで合成する (dragPreviewScale の doc)。
        //  ラスターは視野全体を覆う規約なので (GetRasterToViewParams)、画素が粗くなるだけで画面上の位置は変わらない。Copy・書き出しの上書き描画は縮小しない
        int previewScale = dragPreviewScale > 1 && renderCanvasOverride == null && Control.MouseButtons != MouseButtons.None ? dragPreviewScale : 1;
        if (previewScale > 1) (width, height) = (Math.Max(1, width / previewScale), Math.Max(1, height / previewScale));

        //260717Cl 変更: 例外時に skipEBSD_Rendering が true のまま残り以後の描画が止まるため、本体を try/finally で保護
        skipEBSD_Rendering = true;
        var startTime = Stopwatch.GetTimestamp(); // 261117Cl 追加
        try { DrawEBSDCore(width, height); }
        finally { skipEBSD_Rendering = false; }
        if (previewScale == 1) lastFullRenderMs = Stopwatch.GetElapsedTime(startTime).TotalMilliseconds; // 261117Cl 追加: 次のドラッグの縮小率を決める
        lastRenderWasPreview = previewScale > 1; // 261117Cl 追加
    }

    private void DrawEBSDCore(int width, int height)
    {
        sw1.Restart();

        // Step 1: ルックアップテーブル構築 (方向計算 + Rosca-Lambert + 補間係数)
        //260726Cl 変更: 本体を EbsdPatternComposer へ移設。UI から読む値 (視野・検出器サイズ・左右反転) はここでまとめて渡す。
        //旧: BuildEbsdLookupTable(width, height);
        var (rasterScaleW, rasterScaleH, rasterOffX, rasterOffY) = GetRasterToViewParams(width, height);
        var rasterView = new EbsdRasterView(rasterScaleW, rasterScaleH, rasterOffX, rasterOffY, DetHalfWidth, DetHalfHeight, DetectorXMirror, DetX);

        //260921Cl 追加: 背景平坦化のぼかしは画像端で「内側の画素だけ」で正規化するので、背景が端へ向かって暗くなる
        //  (cos³α など) と端のぼかし値が内側に引っ張られて大きくなり、差し引いた端が暗くなっていた (拡大・縮小によらず FWHM 幅の帯)。
        //  ぼかしカーネルの届く範囲 (GaussianBlurFast の半幅 = 3·HWHM) だけ外側まで同じ縮尺で合成し、平坦化してから中央を切り出す。
        //  ラスター座標 (2w+1-width)·Scale + Off は幅を 2·pad 広げても内側の画素位置が変わらない。
        //  極端に拡大したときのメモリ保護に pad は短辺の半分までに抑える (超えた分は従来どおり端で正規化)
        double fwhmRasterPx = FlattenBackgroundFwhmPx * DetPixelSize / (2 * rasterScaleW); // 検出器 px → ラスター px (2·rasterScaleW = ラスター 1 px の mm)
        int pad = checkBoxFlattenBackground.Checked && fwhmRasterPx >= 1 ? Math.Min((int)(fwhmRasterPx / 2 * 3), Math.Min(width, height) / 2) : 0;
        int padWidth = width + 2 * pad, padHeight = height + 2 * pad;
        //patternComposer.BuildLookupTable(MasterPattern, Crystal.RotationMatrix, width, height, rasterView); //260921Cl 変更前
        patternComposer.BuildLookupTable(MasterPattern, Crystal.RotationMatrix, padWidth, padHeight, rasterView);

        var totalPixels = width * height;
        if (ebsdValues.Length != totalPixels)
            ebsdValues = new double[totalPixels];
        //260921Cl 追加: 合成先。pad = 0 なら従来どおり ebsdValues へ直接書く
        var padTotalPixels = padWidth * padHeight;
        if (pad > 0 && ebsdValuesPadded.Length != padTotalPixels) ebsdValuesPadded = new double[padTotalPixels];
        var composeValues = pad > 0 ? ebsdValuesPadded : ebsdValues;
        double[] modelBackground = null; //260921Cl 追加: 合成器が出す背景 B (model 2 の加重合成 + 平坦化のときだけ。長さは composeValues と同じ)

        string statusText;

        // var useBseDistribution = checkBoxWithBSEDistribution.Checked && mcDistribution != null; // (260327Ch) // 260727Cl 変更前: 格子一致を見ておらず、MasterPattern を作り直すと別スライスの重みで合成し得た
        var useBseDistribution = checkBoxWithBSEDistribution.Checked && EnsureMcDistributionMatchesMasterPattern(); // 260727Cl

        //260920Cl 追加 (作者指示): 損失依存のコントラスト係数。MC の射出エネルギー分布そのもので重み付けすると、
        //  どのエネルギースライスも満額の菊池コントラストを持つため合成パターンのバンドが λ(E) の加重平均ぶん広がる。
        //  Si 20 kV / 深さ 10 nm / 反射 8 本の実測で、20 keV 単色に対して 5 % 広かったものが E_c = 1 keV で 1.7 % まで戻る
        patternComposer.BeamEnergyKeV = Voltage;
        patternComposer.CoherenceLossDecayKeV = ComposerCoherenceLossDecayKeV;

        // 260325Cl: BSE 分布を使う場合は加重平均、そうでなければ単一スライス
        if (useBseDistribution)
        {
            // Step 2a: 全エネルギー・深さの加重平均パターン
            switch (masterPatternCombinationModel)
            {
                case 1:
                    //260726Cl: 規格化係数の準備 (旧 EnsureMasterPatternGlobalNormalizationFactorsModel1) は合成器の内部で行う
                    patternComposer.ApplyWeightedModel1(composeValues, padWidth, padHeight, MasterPattern, mcDistribution, rasterView); //260921Cl 変更: 旧 (ebsdValues, width, height, ...)
                    statusText = $"EBSD weighted pattern (model=1, globally normalized master, {MasterPattern.Energies.Length} energies × {MasterPattern.Depths.Length} depths), {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
                case 2:
                    //patternComposer.ApplyWeightedModel2(composeValues, padWidth, padHeight, MasterPattern, mcDistribution, rasterView); //260921Cl 変更: 旧 (ebsdValues, width, height, ...)
                    //260921Cl 変更: 平坦化するときは菊池の変調を含まない背景 B も受け取り、Step 3 で P − B を平坦化する (理由は ApplyWeightedModel2 の background の doc)
                    if (checkBoxFlattenBackground.Checked)
                    {
                        if (ebsdModelBackground.Length != padTotalPixels) ebsdModelBackground = new double[padTotalPixels];
                        modelBackground = ebsdModelBackground;
                    }
                    patternComposer.ApplyWeightedModel2(composeValues, padWidth, padHeight, MasterPattern, mcDistribution, rasterView, modelBackground);
                    statusText = $"EBSD weighted pattern (model=2, absolute MC x differential master, {MasterPattern.Energies.Length} energies × {MasterPattern.Depths.Length} depths), {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
                default://0
                    patternComposer.ApplyWeightedModel0(composeValues, padWidth, padHeight, MasterPattern, mcDistribution, rasterView); //260921Cl 変更: 旧 (ebsdValues, width, height, ...)
                    statusText = $"EBSD weighted pattern (model=0, current), {MasterPattern.Energies.Length} energies × {MasterPattern.Depths.Length} depths, {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
            }
        }
        else
        {
            // Step 2b: 単一スライス (従来動作)
            var energyIndex = trackBarOutputEnergy.Value;
            var depthIndex = trackBarOutputThickness.Value;
            if ((uint)energyIndex >= (uint)MasterPattern.Energies.Length || (uint)depthIndex >= (uint)MasterPattern.Depths.Length)
                return;//260717Cl: skipEBSD_Rendering の復元は DrawEBSD 側の finally に集約

            var mp = MasterPattern;
            var posPlane = mp.GetPlane(MasterPattern.Hemisphere.PositiveZ, energyIndex, depthIndex);
            var negPlane = mp.GetPlane(MasterPattern.Hemisphere.NegativeZ, energyIndex, depthIndex);
            var energy = MasterPattern.Energies[energyIndex];
            var depth = MasterPattern.Depths[depthIndex];
            switch (masterPatternCombinationModel)
            {
                case 1:
                    var planeIndex = energyIndex * mp.Depths.Length + depthIndex; // (260325Ch) model 1 の規格化係数参照用
                    //260726Cl: 係数配列の保持と範囲外ガードは合成器側へ (旧 masterPatternGlobalNormalizationFactors の直参照)
                    var planeScaleFactor = patternComposer.GetGlobalNormalizationFactorModel1(mp, planeIndex);
                    patternComposer.ApplySingleSliceModel1(composeValues, padTotalPixels, posPlane, negPlane, planeScaleFactor); //260921Cl 変更: 旧 (ebsdValues, totalPixels, ...)
                    statusText = $"EBSD from MasterPattern (model=1): E={energy:g} keV, depth={depth:g} nm, {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
                case 2:
                    var posPlanePrevious = depthIndex > 0 ? mp.GetPlane(MasterPattern.Hemisphere.PositiveZ, energyIndex, depthIndex - 1) : null; // (260325Ch)
                    var negPlanePrevious = depthIndex > 0 ? mp.GetPlane(MasterPattern.Hemisphere.NegativeZ, energyIndex, depthIndex - 1) : null; // (260325Ch)
                    patternComposer.ApplySingleSliceModel2(composeValues, padTotalPixels, posPlane, negPlane, posPlanePrevious, negPlanePrevious); //260921Cl 変更: 旧 (ebsdValues, totalPixels, ...)
                    statusText = $"EBSD from MasterPattern (model=2): E={energy:g} keV, depth slice={depth:g} nm, {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
                default:
                    // ApplyEbsdLookupSingleSlice(ebsdValues, totalPixels, posPlane, negPlane); // (260325Ch) 旧実装
                    patternComposer.ApplySingleSliceModel0(composeValues, padTotalPixels, posPlane, negPlane); //260921Cl 変更: 旧 (ebsdValues, totalPixels, ...)
                    statusText = $"EBSD from MasterPattern (model=0): E={energy:g} keV, depth={depth:g} nm, {StatusBarHelper.FormatElapsed(sw1.Elapsed)}"; // (260325Ch)
                    break;
            }
        }

        // Step 3: 表示
        // 260920Cl 追加 (作者指示): 表示用に全体的な明るさ分布を補正 = 原画像 − Gaussian ぼかし (半値幅は検出器 px 指定 → 現在のラスター px へ換算)。ebsdValues (生値, CSV 用) は触らない
        var displayValues = ebsdValues;
        if (checkBoxFlattenBackground.Checked)
        {
            //double fwhmRasterPx = FlattenBackgroundFwhmPx * DetPixelSize / (2 * rasterScaleW); //260921Cl: pad の決定に要るので Step 1 の前へ移動
            if (ebsdValuesFlattened.Length != totalPixels) ebsdValuesFlattened = new double[totalPixels];
            //displayValues = ImageProcess.SubtractGaussianBackground(ebsdValues, width, fwhmRasterPx, ebsdValuesFlattened); //260921Cl 変更前
            //260921Cl 追加: 合成器の背景 B があれば、先に P − B で差し引いてから Gaussian で平坦化する。
            //  Gaussian だけだと滑らかな背景に −(σ²/2)∇²B が残り、A(E) でバンドが弱いとそれが主になって周辺が暗く見える
            //  (実機ハーネス tools/EbsdModeShots aeshots で確認。詳細は ApplyWeightedModel2 の background の doc)
            var flattenSource = composeValues;
            if (modelBackground != null)
            {
                if (ebsdValuesMinusBackground.Length != padTotalPixels) ebsdValuesMinusBackground = new double[padTotalPixels];
                var diff = ebsdValuesMinusBackground;
                Parallel.For(0, padHeight, h => { for (int i = h * padWidth, e = i + padWidth; i < e; i++) diff[i] = composeValues[i] - modelBackground[i]; });
                flattenSource = diff;
            }
            //260921Cl 変更: 広げたラスターで平坦化してから、生値・平坦化後の両方の中央 width×height を切り出す
            if (pad > 0)
            {
                if (ebsdValuesPaddedFlattened.Length != padTotalPixels) ebsdValuesPaddedFlattened = new double[padTotalPixels];
                //ImageProcess.SubtractGaussianBackground(ebsdValuesPadded, padWidth, fwhmRasterPx, ebsdValuesPaddedFlattened); //260921Cl 変更前
                ImageProcess.SubtractGaussianBackground(flattenSource, padWidth, fwhmRasterPx, ebsdValuesPaddedFlattened);
                Parallel.For(0, height, h =>
                {
                    int src = (h + pad) * padWidth + pad, dst = h * width;
                    Array.Copy(ebsdValuesPadded, src, ebsdValues, dst, width);
                    Array.Copy(ebsdValuesPaddedFlattened, src, ebsdValuesFlattened, dst, width);
                });
                displayValues = ebsdValuesFlattened;
            }
            else
                //displayValues = ImageProcess.SubtractGaussianBackground(ebsdValues, width, fwhmRasterPx, ebsdValuesFlattened); //260921Cl 変更前
                displayValues = ImageProcess.SubtractGaussianBackground(flattenSource, width, fwhmRasterPx, ebsdValuesFlattened); // 汎用画像処理 (Crystallography.ImageProcess) へ委譲。pad = 0 なら flattenSource は ebsdValues か P − B
        }
        if (Pbmp == null || ebsdCachedSize.Width != width || ebsdCachedSize.Height != height)
        {
            Pbmp?.Dispose();
            //260717Cl 変更: Enumerable.Repeat の逐次列挙を Array.Fill + 一括コピーに
            var alpha = new byte[totalPixels];
            Array.Fill(alpha, (byte)255);
            // Pbmp = new PseudoBitmap(ebsdValues, width) { AlphaEnabled = true, FilterAlfha = [.. alpha] }; // 260920Cl 変更前
            Pbmp = new PseudoBitmap(displayValues, width) { AlphaEnabled = true, FilterAlfha = [.. alpha] }; // 260920Cl 変更: 平坦化後の値を表示
            ebsdCachedSize = (width, height);
            // tabPageOutputParameter.Enabled = true; // 260724Cl 削除: 有効化は MasterPattern 構築完了時 (MasterPatternCompleted ハンドラ) に一本化
        }
        else
            // Pbmp.SrcValuesGray = Pbmp.SrcValuesGrayOriginal = ebsdValues; // 260920Cl 変更前
            Pbmp.SrcValuesGray = Pbmp.SrcValuesGrayOriginal = displayValues; // 260920Cl 変更

        #region 画像のコントラストやスケールを設定
        var colorScale = comboBoxScale.SelectedIndex;
        if (colorScale == 0)
            Pbmp.SetScaleGray();
        else if (colorScale == 1)
            Pbmp.SetScaleColdWarm();
        else if (colorScale == 2)
            Pbmp.SetScaleSpectrum();
        else
            Pbmp.SetScaleFire();

        Pbmp.IsNegative = comboBoxGradient.SelectedIndex == 1;

        // var maxRatio = (double)trackBarIntensityBrightnessMax.Value / trackBarIntensityBrightnessMax.Maximum; // 260920Cl 変更前
        // var minRatio = (double)trackBarIntensityBrightnessMin.Value / trackBarIntensityBrightnessMin.Maximum;
        var maxRatio = trackBarAdvancedBrightnessMax.Value / 100; // 260920Cl 変更: TrackBarAdvanced (表示レンジに対する %、リニア)
        var minRatio = trackBarAdvancedBrightnessMin.Value / 100;

        // var (min, max) = Pbmp.SrcValuesGray.MinMax();//260717Cl 変更: Max()+Min() の 2 走査を 1 走査に // 261111Cl 変更前
        var (min, max) = Pbmp.SrcValuesGray.MinMaxIgnoreNaN();//260717Cl 変更: Max()+Min() の 2 走査を 1 走査に // 261111Cl 変更: NaN を除いた最小・最大 (作者判断。SimdLinq を外したため)
        // var dev = max - min; // 260920Cl 変更前: 表示レンジは画像の下限〜上限に固定で、これ以上コントラストを弱められなかった
        // Pbmp.MaxValue = dev * maxRatio + min;
        // Pbmp.MinValue = dev * minRatio + min;
        // 260920Cl 追加 (作者指示): Contrast (−1〜+1)。0 = 従来どおり表示レンジ = 画像の下限〜上限。
        //   −1 で表示レンジが 10 倍に広がり (コントラスト 1/10)、+1 で 1/10 に狭まる (コントラスト 10 倍)。レンジの中心は画像の中央値に固定
        var dev = (max - min) * Math.Pow(10, -trackBarAdvancedContrast.Value);
        var lower = (min + max - dev) / 2;

        Pbmp.MaxValue = dev * maxRatio + lower;
        Pbmp.MinValue = dev * minRatio + lower;

        #endregion

        // 260723Cl 変更: ここでは画面へ直接描かず、1:1 の検出器ビットマップを更新するだけにする。
        // 画面への配置 (ズーム・パン・検出器矩形位置) は DrawOverlays 側の DrawImage が担う。
        //if (checkBoxShowDyanmicalEBSD.Checked && Pbmp != null)
        //{
        //    var graphics = graphicsBox.Graphics;
        //    graphics.SmoothingMode = SmoothingMode.None;
        //    graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        //    graphics.PixelOffsetMode = PixelOffsetMode.Half;

        //    var bmp = Pbmp.GetImage(new RectangleD(0, 0, Pbmp.Width, Pbmp.Height), graphicsBox.ClientSize);
        //    graphics.DrawImage(bmp, new RectangleD(-DetR, -DetR - Foot.Y, DetR * 2, DetR * 2));
        //}
        if (Pbmp != null)
        {
            // patternBitmap?.Dispose(); // 260724Cl 削除: GetImage は Pbmp 内部キャッシュ (destBmp) と同一インスタンスを返すため、
            //   ここで破棄すると次回 GetImage の destBmp.Width 参照が ArgumentException (Parameter is not valid) になる。
            //   所有権は PseudoBitmap 側 (Pbmp.Dispose() が解放) にあり、呼び出し側は参照を保持するだけにする。
            patternBitmap = Pbmp.GetImage(new RectangleD(0, 0, Pbmp.Width, Pbmp.Height), new Size(width, height));
            // 260724Cl 追加: このビットマップが表す表示パターン座標 (mm) の矩形 = 生成時の視野を記録。
            // パン中は再計算せず旧視野の矩形へ貼ることで、画像がマウスに追従する (露出部は背景色、確定時に再計算)。
            //260726Cl: メソッド先頭で作った rasterView と同じ値なので再計算しない (旧: GetRasterToViewParams をここでもう一度呼んでいた)
            patternBitmapRect = new RectangleD(
                DetectorCenterView.X + rasterOffX - rasterScaleW * width, DetectorCenterView.Y + rasterOffY - rasterScaleH * height,
                2 * rasterScaleW * width, 2 * rasterScaleH * height);
        }

        // toolStripStatusLabelProgress.Text = statusText; // 260406Cl Label1は進捗専用に整理。描画結果の説明はLabel2+Label3へ分割
        //260726Cl 変更 (作者報告: 較正・指数付けの結果が読めない): 旧コードは描画のたびに Summary/Detail を書いていたため、
        //パン・ズーム・リサイズ・回転で走る再描画が、完了メッセージを即座に潰していた。パターンの中身 (モデル・エネルギー・深さ) が
        //変わったときだけ書く = 表示は常に最新の「出来事」になる。
        //旧: toolStripStatusLabelSummary.Text = "EBSD rendering"; toolStripStatusLabelDetail.Text = statusText;
        int elapsedSeparator = statusText.LastIndexOf(','); //末尾の経過時間は毎回変わるので鍵から外す
        string statusKey = elapsedSeparator > 0 ? statusText[..elapsedSeparator] : statusText;
        if (statusKey != lastEbsdRenderStatusKey)
        {
            lastEbsdRenderStatusKey = statusKey;
            toolStripStatusLabelSummary.Text = "EBSD rendering";
            toolStripStatusLabelDetail.Text = statusText;
        }
    }

    #endregion

    #region プロジェクション行列の設定
    public bool SetProjection(Graphics g = null)
    {
        // if (g != null && graphicsBox.ClientSize.Width != 0 && graphicsBox.ClientSize.Height != 0) // 260725Cl 変更前
        if (g != null && CanvasSize.Width != 0 && CanvasSize.Height != 0) // 260725Cl 変更: Copy 用オフスクリーン描画に対応
            try
            {
                //g.Transform = new Matrix(...); // (260611Ch) 旧: Matrix が未解放
                // 260723Cl 変更: 平行移動項を Foot 固定 (+Foot/Res) から ViewCenter (ズーム・パン対応。既定は検出器中心=旧挙動) へ
                using var transform = new Matrix( // (260611Ch)
                (float)(1 / Resolution), 0, 0, (float)(1 / Resolution),
                //(float)(graphicsBox.ClientSize.Width / 2.0 - ViewCenter.X / Resolution), // 260725Cl 変更前
                //(float)(graphicsBox.ClientSize.Height / 2.0 - ViewCenter.Y / Resolution));
                (float)(CanvasSize.Width / 2.0 - ViewCenter.X / Resolution), // 260725Cl 変更
                (float)(CanvasSize.Height / 2.0 - ViewCenter.Y / Resolution));
                g.Transform = transform; // (260611Ch)
            }
            catch { return false; }
        return true;
    }
    #endregion

    #region DrawOverlay() 補助図形をGraphicBoxに描画

    //260725Cl シグネチャ変更 (suppressDetectorOutline 追加: Detector 範囲コピー時は黄色い検出器外枠がコピー縁と一致するため描かない。作者指示)。
    //旧: private void DrawOverlays(Graphics graphics = null, int i = -1, int j = -1)
    //private void DrawOverlays(Graphics graphics = null, int i = -1, int j = -1, bool suppressDetectorOutline = false) // 261231Cl シグネチャ変更前
    // 261231Cl シグネチャ変更 (作者の決定): 選んだセル (selectedCell) の印は、画面 (graphics = null) に描くときはいつも出す。以前はダブルクリックの直後だけで、次の描き直しで消えた。
    //   保存・コピーする画像 (graphics を渡すとき) には入れない
    private void DrawOverlays(Graphics graphics = null, bool suppressDetectorOutline = false)
    {
        // 260724Cl 追加: InitializeComponent 中 (graphicsBox.Resize 発火時) は FormMain 未代入のため描画しない (Crystal => FormMain.Crystal が NRE)
        if (FormMain == null) return;
        if (InvokeRequired)//別スレッドから呼び出されたとき Invokeして呼びなおす
        {
            //Invoke(new Action(() => DrawOverlays(graphics, i, j, suppressDetectorOutline)), null); // 260725Cl: 引数を引き継ぐ // 261231Cl 変更前
            Invoke(new Action(() => DrawOverlays(graphics, suppressDetectorOutline)), null); // 261231Cl 変更
            return;
        }
        //グラフィックスボックスに描画する場合
        bool onScreen = graphics == null; // 261231Cl 追加
        graphics ??= graphicsBox.Graphics;
        if (!SetProjection(graphics))
            return;

        double xm = DetectorXMirror; // 260718Cl: 左右反転。オーバーレイ (ゾーン軸ラベル・菊池線) の X 投影へパターンと一貫して掛ける
        double halfW = DetHalfWidth, halfH = DetHalfHeight; // 260723Cl 追加
        double detCx = DetectorCenterView.X, detCy = DetectorCenterView.Y; // 260723Cl 追加: 検出器矩形の表示中心

        // if (!checkBoxShowDyanmicalEBSD.Checked || Pbmp == null)
        //     graphics.Clear(colorControlBackGround.Color); // 260723Cl 変更前: EBSD 画像が全画面を覆う前提でクリアを省略していた
        // 260723Cl 変更: パン中などで画像が画面全体を覆うとは限らないため常に背景をクリアしてから配置する
        graphics.Clear(colorControlBackGround.Color);
        if (checkBoxShowDyanmicalEBSD.Checked && patternBitmap != null)
        {
            graphics.SmoothingMode = SmoothingMode.None;
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            // graphics.DrawImage(patternBitmap, new RectangleD(detCx - halfW, detCy - halfH, halfW * 2, halfH * 2)); // 260724Cl 変更前: 検出器矩形にのみ描画
            graphics.DrawImage(patternBitmap, patternBitmapRect); // 260724Cl 変更: パターンは視野全体に描画 (矩形は生成時の視野)
        }

        // 260724Cl 追加: 実測 EBSD 画像を検出器矩形へ重ねる (シミュレーションの上、菊池線等オーバーレイの下)。
        // 左右反転 (xm) は実測画像のピクセル順には適用しない (実測が基準で、シミュレーション側を xm で合わせる思想)。
        // Show overlays チェックとは独立した画像レイヤーとして扱う。
        if (checkBoxShowExperimentalImage.Checked && expImage != null)
        {
            graphics.SmoothingMode = SmoothingMode.None;
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            using var ia = new ImageAttributes();
            ia.SetColorMatrix(new ColorMatrix { Matrix33 = (float)(trackBarAdvancedExpOpacity.Value / 100) }); // 260920Cl 変更: TrackBarAdvanced 化 (0〜100 %)
            double imageHalfH = halfW * expImage.Height / expImage.Width; // 270102Cl 変更 (旧 halfH): 方位の探索と同じく画素は正方形。読み込んだ後に検出器の縦か横だけを変えると、像だけが伸び縮みして、見えている位置と探索の位置が違っていた
            var dest = new PointF[] { // 左上、右上、左下の順 (mm 座標。Graphics.Transform が画面へ写す)
                new((float)(detCx - halfW), (float)(detCy - imageHalfH)),
                new((float)(detCx + halfW), (float)(detCy - imageHalfH)),
                new((float)(detCx - halfW), (float)(detCy + imageHalfH)) };
            graphics.DrawImage(expImage, dest, new RectangleF(0, 0, expImage.Width, expImage.Height), GraphicsUnit.Pixel, ia);
        }

        //DrawDetectedBands(graphics); //260724Cl 廃止: バンド検出と中心線オーバーレイの撤廃 (作者指示。方位探索は Radon テンプレート照合へ一本化)

        if (checkBoxShowOverlays.Checked)
        {
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            //var penExcess = new Pen(new SolidBrush(colorControlExcessLine.Color), (float)(trackBarLineWidth.Value * Resolution / 2000f)); // (260611Ch) 旧: Pen/内部 SolidBrush が未解放
            using var penExcess = new Pen(colorControlExcessLine.Color, (float)(trackBarLineWidth.Value * Resolution / 2000f)); // (260611Ch)
            // var diag = Resolution * Math.Sqrt(graphicsBox.ClientSize.Width * graphicsBox.ClientSize.Width + graphicsBox.ClientSize.Height * graphicsBox.ClientSize.Height) / 2; // 260725Cl 変更前
            //var diag = Resolution * Math.Sqrt(CanvasSize.Width * CanvasSize.Width + CanvasSize.Height * CanvasSize.Height) / 2; // 260725Cl 変更: Copy 用オフスクリーン描画に対応 // 270102Cl 変更前
            int canvasWidth = CanvasSize.Width, canvasHeight = CanvasSize.Height; // 270102Cl 追加
            PointD[] corners = [convertScreenToDetector(new PointD(0, 0)), convertScreenToDetector(new PointD(canvasWidth, 0)), convertScreenToDetector(new PointD(0, canvasHeight)), convertScreenToDetector(new PointD(canvasWidth, canvasHeight))]; // 270102Cl 追加
            //var font = new Font(WineCompat.Resolve("Tahoma"), (float)(trackBarStrSize.Value / 8.0 * Resolution)); //260610Cl Wine時フォント切替 // (260611Ch) 旧: 未解放
            using var font = new Font(WineCompat.Resolve("Tahoma"), (float)(trackBarStrSize.Value / 8.0 * Resolution)); //260610Cl Wine時フォント切替 // (260611Ch)
            using var brush = new SolidBrush(colorControlString.Color); // (260611Ch)

            var Tau = numericBoxDetTilt.RadianValue - numericBoxSampleTilt.RadianValue;

            #region 菊池線の表示と菊池線指数の表示
            if (checkBoxShowKikuchiLines.Checked || checkBoxShowGIndices.Checked)
                foreach (var g in Crystal.VectorOfG_KikuchiLine)
                {
                    double sinTheta = WaveLength * g.Length / 2, sin2Theta = sinTheta * sinTheta;

                    Vector3DBase vec1 = Crystal.RotationMatrix * g;

                    //vec2は、検出器法線がZ軸と一致するようにX軸を回転軸に回転させたベクトル
                    var vec2 = Matrix3D.Rot(new Vector3DBase(1, 0, 0), -Tau) * vec1;

                    //vec3は、検出器法線(Z軸)を軸としてpsiだけ回転させて、(0,y,z)の形になるようにしたベクトル
                    var psi = Math.Atan2(vec2.X, vec2.Y);
                    var (sinPsi, cosPsi) = Math.SinCos(psi);
                    var vec3 = Matrix3D.Rot(new Vector3DBase(0, 0, 1), psi) * vec2;

                    //vec3normは、vec3を規格化したベクトル
                    var vec3norm = vec3.Normarize();
                    double sinPhi = vec3norm.Y, sin2Phi = sinPhi * sinPhi;
                    double cosPhi = vec3norm.Z;

                    double P = (sin2Phi - sin2Theta) / (CameraLength2 * CameraLength2 * (1 - sin2Theta)), Psqrt = Math.Sqrt(P);
                    double Q = P * (sin2Phi - sin2Theta) / sin2Theta, Qsqrt = Math.Sqrt(Q);
                    double Y = CameraLength2 * sinPhi * cosPhi / (sin2Phi - sin2Theta);

                    if (!double.IsNaN(Psqrt) && !double.IsNaN(Qsqrt))
                    {
                        // y= sinh(x) の逆関数は x = log{y+ sqrt(y*y+1)}
                        //double omegaMax = Math.Log(diag * Psqrt + Math.Sqrt(diag * Psqrt * diag * Psqrt + 1)) * 2; // 270102Cl 変更前: 足 (原点) が画面の中にある前提で、中心が離れると線が途切れたり消えたりした
                        // 270102Cl 変更: x は線に沿った座標。画面の四隅をその向きに射影した範囲を 1000 等分する (回折の画面と同じ)
                        double omega0 = Math.Asinh(corners.Min(c => cosPsi * xm * c.X + sinPsi * c.Y) * Psqrt), omega1 = Math.Asinh(corners.Max(c => cosPsi * xm * c.X + sinPsi * c.Y) * Psqrt);
                        var pts = new List<PointD>();
                        //for (double omega = -omegaMax; omega < omegaMax; omega += omegaMax / 500) // 270102Cl 変更前
                        for (int i = 0; i <= 1000; i++) // 270102Cl 変更
                        {
                            double omega = omega0 + (omega1 - omega0) * i / 1000;
                            double x = Math.Sinh(omega) / Psqrt, y = -Math.Cosh(omega) / Qsqrt;
                            var pt = new PointD(xm * (cosPsi * x - sinPsi * (y - Y)), sinPsi * x + cosPsi * (y - Y)); // 260718Cl: 左右反転 xm を X に

                            if (IsScreenArea(pt))
                                pts.Add(pt);
                        }

                        if (pts.Count > 1)
                        {
                            //菊池線描画
                            if (checkBoxShowKikuchiLines.Checked)
                            {
                                if (checkBoxKikuchiLine_Kinematical.Checked)
                                    penExcess.Color = Blend(colorControlExcessLine.Color, colorControlBackGround.Color, g.RelativeIntensity);
                                graphics.DrawLines(penExcess, pts.ToArray());
                            }


                            //ラベル描画
                            if (checkBoxShowGIndices.Checked) // 260331Cl checkBoxShowGIndices で制御
                            {
                                //まず傾きをみて線のどちら側にラベルを付けるかを決める。θは -π ~ +πの範囲で調節
                                using var original = graphics.Transform;//260717Cl 追加: Transform getter が返す Matrix コピーを復元後に解放
                                var θ = Math.Atan2(pts[^1].Y - pts[0].Y, pts[^1].X - pts[0].X);
                                if (-Math.PI / 2 < θ && θ < Math.PI / 2)
                                {
                                    graphics.TranslateTransform(pts[0].X, pts[0].Y);
                                    graphics.RotateTransform(θ);
                                }
                                else
                                {
                                    graphics.TranslateTransform(pts[^1].X, pts[^1].Y);
                                    graphics.RotateTransform(θ + Math.PI);
                                }
                                graphics.DrawString(g.Text, font, brush, new PointF(0, 0));
                                graphics.Transform = original;
                            }
                        }
                    }
                }
            #endregion

            #region 晶帯軸ラベルをバンド交点に表示
            // if (checkBoxShowZoneAxisIndices.Checked && checkBoxShowOverlays.Checked && Crystal.VectorOfG_KikuchiLine.Count >= 2) // 260725Ch 変更前
            if (checkBoxShowZoneAxisIndices.Checked && checkBoxShowOverlays.Checked && Crystal.VectorOfG_KikuchiLine.Count >= 2 && CameraLength2 > 1E-6) // 260725Ch: 退化配置で全ラベルが原点へ重なるのを防ぐ
            {
                var rot = Crystal.RotationMatrix;
                var rotTau = Matrix3D.Rot(new Vector3DBase(1, 0, 0), -Tau);
                // double detectorPlaneZ = DetY * Math.Sin(DetTilt) - DetZ * Math.Cos(DetTilt); // 260725Ch // 260725Cl 変更前: CameraLength2 と同一式の手書き
                double detectorPlaneZ = SignedCameraLength; // 260725Ch: 検出器法線をZ軸へ合わせた座標での検出器面の符号付きZ位置 // 260725Cl: プロパティ化

                var drawnZoneAxes = new HashSet<(int, int, int)>();
                var gList = Crystal.VectorOfG_KikuchiLine;
                for (int ii = 0; ii < gList.Count - 1; ii++)
                    for (int jj = ii + 1; jj < gList.Count; jj++)
                    {
                        var g1 = gList[ii]; var g2 = gList[jj];
                        #region 260725Ch 変更前: 実数外積を最大指数12までの整数へ近似していたため、高指数の晶帯軸を誤る場合があった
                        //// g ベクトルの外積 → 晶帯軸方向（直交座標系、回転前）
                        //var cross = Vector3DBase.VectorProduct(g1, g2);
                        //if (cross.Length2 < 1e-20) continue;

                        //// 指数 [uvw] を求める: cross (直交座標) = u*A_Axis + v*B_Axis + w*C_Axis
                        //// → (u,v,w) = MatrixReal⁻¹ * cross = MatrixInverse * cross
                        //var uvwVec = Crystal.MatrixInverse * cross;
                        //double maxComp = Math.Max(Math.Max(Math.Abs(uvwVec.X), Math.Abs(uvwVec.Y)), Math.Abs(uvwVec.Z));
                        //if (maxComp < 1e-10) continue;
                        //double scale = 1.0 / maxComp;
                        //int bestU = 0, bestV = 0, bestW = 0;
                        //double bestError = double.MaxValue;
                        //for (int m = 1; m <= 12; m++)
                        //{
                        //    double su = uvwVec.X * scale * m, sv = uvwVec.Y * scale * m, sw = uvwVec.Z * scale * m;
                        //    int ru2 = (int)Math.Round(su), rv2 = (int)Math.Round(sv), rw2 = (int)Math.Round(sw);
                        //    double err = Math.Abs(su - ru2) + Math.Abs(sv - rv2) + Math.Abs(sw - rw2);
                        //    if (err < bestError) { bestError = err; bestU = ru2; bestV = rv2; bestW = rw2; }
                        //    if (err < 0.05) break;
                        //}
                        #endregion

                        var (h1, k1, l1) = g1.Index; var (h2, k2, l2) = g2.Index;
                        int bestU = k1 * l2 - l1 * k2, bestV = l1 * h2 - h1 * l2, bestW = h1 * k2 - k1 * h2; // 260725Ch: Stereonet と同じ整数外積で晶帯軸を厳密に算出
                        if (bestU == 0 && bestV == 0 && bestW == 0) continue;
                        // static int Gcd(int a, int b) { ... } / int gcd = Gcd(Gcd(|u|,|v|), |w|); // 260725Cl 変更前: 自前 gcd
                        int gcd = Algebra.Irreducible(bestU, bestV, bestW); // 260725Cl 変更 (/simplify): 約分は既存の正典ヘルパへ (FormStereonet の整数外積と同じ組み合わせ)
                        if (gcd > 1) { bestU /= gcd; bestV /= gcd; bestW /= gcd; }
                        if (bestU < 0 || (bestU == 0 && bestV < 0) || (bestU == 0 && bestV == 0 && bestW < 0))
                        { bestU = -bestU; bestV = -bestV; bestW = -bestW; }
                        if (!drawnZoneAxes.Add((bestU, bestV, bestW))) continue;//260717Cl: Contains+Add を Add 戻り値判定に一本化

                        // 晶帯軸方向を検出器座標に投影（実空間ベクトルを使用）
                        var zoneAxisReal = bestU * Crystal.A_Axis + bestV * Crystal.B_Axis + bestW * Crystal.C_Axis;
                        var dir = rotTau * (rot * zoneAxisReal);
                        if (Math.Abs(dir.Z) < 1e-15) continue;

                        // 260725Ch: 重複排除用の正規化指数 (bestU/V/W) とは別に、正の交点パラメータで検出器面へ到達する物理方向をラベルに出す
                        // 260725Cl 変更 (/simplify): displayU/V/W の 3 変数+if ブロックを符号 1 個に集約し、
                        // 続く「if (dir.Z < 0) dir = -dir;」を削除 — 下の投影式は dir.X/dir.Z と dir.Y/dir.Z のみで dir→−dir に不変 (完全な no-op だった)
                        int sgn = detectorPlaneZ * dir.Z < 0 ? -1 : 1;

                        // 中心投影: EBSD は試料側から見た図形なので X 方向を反転 (EbsdPatternComposer.BuildLookupTable の ax = -Ri.E11 と整合)
                        double detX = -xm * CameraLength2 * dir.X / dir.Z; // 260718Cl: 左右反転 xm
                        double detY2 = CameraLength2 * dir.Y / dir.Z;

                        var ptZA = new PointD(detX, detY2);
                        if (!IsScreenArea(ptZA, -20)) continue;

                        // string label = $"[{bestU} {bestV} {bestW}]"; // 260725Ch 変更前
                        string label = $"[{sgn * bestU} {sgn * bestV} {sgn * bestW}]"; // 260725Ch // 260725Cl: displayU/V/W → sgn
                        var size = graphics.MeasureString(label, font);
                        graphics.DrawString(label, font, brush, new PointF((float)ptZA.X - size.Width / 2, (float)ptZA.Y - size.Height / 2));
                    }
            }
            #endregion

            #region 検出器のアウトラインを表示
            if (checkBoxDrawDetectorOutline.Checked)
            {
                //検出器を示す外枠を描画 // 260723Cl 変更: 円 (DrawArc) → 矩形 (halfW×halfH)
                // if (checkBoxShowCircle.Checked) // 260725Cl 変更前
                if (checkBoxShowCircle.Checked && !suppressDetectorOutline) //260725Cl 変更: Detector 範囲コピーでは外枠がコピー縁と一致するため含めない
                {
                    using var outlinePen = new Pen(Color.Yellow, ResolutionF * 2); // (260611Ch)
                    // graphics.DrawArc(outlinePen, -DetR, -DetR - Foot.Y, DetR * 2, DetR * 2, 0, 360); // 260723Cl 変更前
                    graphics.DrawRectangle(outlinePen, (float)(detCx - halfW), (float)(detCy - halfH), (float)(halfW * 2), (float)(halfH * 2));
                }
                //検出器の分割線
                if (checkBoxShowMesh.Checked)
                {
                    using var meshPen = new Pen(Color.Orange, ResolutionF); // (260611Ch)
                    for (int n = 0; n < DetectorDivision; n++)
                    {
                        var x = 2.0 * n / DetectorDivision - 1;
                        // graphics.DrawLine(meshPen, -DetR, x * DetR - Foot.Y, DetR, x * DetR - Foot.Y); // 260723Cl 変更前: DetR 正方形基準
                        graphics.DrawLine(meshPen, detCx - halfW, detCy + x * halfH, detCx + halfW, detCy + x * halfH); // 260723Cl
                        graphics.DrawLine(meshPen, detCx + x * halfW, detCy - halfH, detCx + x * halfW, detCy + halfH); // 260723Cl
                    }
                }
            }
            //if ((uint)i < (uint)DetectorDivision && (uint)j < (uint)DetectorDivision) // 261231Cl 変更前: 分割線・外枠を出しているときだけだった
            if (onScreen && selectedCell is (int cellI, int j)) // 261231Cl 変更
            {
                int i = xm > 0 ? cellI : DetectorDivision - 1 - cellI; // 261231Cl 追加: 左右反転 (xm = -1) では、画面の上の番号が逆順になる
                double x = 2.0 * i / DetectorDivision - 1, y = 2.0 * j / DetectorDivision - 1;

                using var selectedCellBrush = new SolidBrush(Color.FromArgb(32, Color.Orange)); // (260611Ch)
                // graphics.FillRectangle(selectedCellBrush, DetR * x, DetR * y - Foot.Y, 2 * DetR / DetectorDivision, 2 * DetR / DetectorDivision); // 260723Cl 変更前
                graphics.FillRectangle(selectedCellBrush, detCx + halfW * x, detCy + halfH * y, 2 * halfW / DetectorDivision, 2 * halfH / DetectorDivision); // 260723Cl
            }
            #endregion
        }

        //260921Cl 追加: 手動で拾ったバンド交点 (晶帯軸) を最後に重ねる。モードを切っていても、
        //拾った点が残っている間は見えていたほうが安全 (消し忘れに気づける)
        if (zoneAxisPicks.Count > 0) DrawZoneAxisPicks(graphics);

        graphicsBox.Refresh();
    }

    /// <summary>Blends the specified colors together.</summary>
    /// <param name="color">Color to blend onto the background color.</param>
    /// <param name="backColor">Color to blend the other color onto.</param>
    /// <param name="amount">How much of <paramref name="color"/> to keep,
    /// “on top of” <paramref name="backColor"/>.</param>
    /// <returns>The blended colors.</returns>
    public static Color Blend(Color color, Color backColor, double amount)
    {
        byte r = (byte)((color.R * amount) + backColor.R * (1 - amount));
        byte g = (byte)((color.G * amount) + backColor.G * (1 - amount));
        byte b = (byte)((color.B * amount) + backColor.B * (1 - amount));
        return Color.FromArgb(r, g, b);
    }

    #endregion

    #region 座標変換

    /// <summary>検出器座標で与えられた座標ptが、画面内に含まれるかどうかを返す</summary>
    private bool IsScreenArea(in PointD pt, int margin = 0)
    {
        //var clientPt = convertDetectorToScreen(pt); // 261230Cl 変更前
        var clientPt = convertDetectorToScreen(pt.X, pt.Y); // 261230Cl 変更
        return clientPt.X > margin && clientPt.Y > margin
            //&& clientPt.X < graphicsBox.ClientRectangle.Width - margin // 260725Cl 変更前
            //&& clientPt.Y < graphicsBox.ClientRectangle.Height - margin;
            && clientPt.X < CanvasSize.Width - margin // 260725Cl 変更: Copy 用オフスクリーン描画に対応
            && clientPt.Y < CanvasSize.Height - margin;
    }

    /// <summary>フィルム(Src)上の位置 (mm)を座標系変換 画面(Client)上の点(pixel)に変換</summary>
    private PointD convertDetectorToScreen(in double x, in double y)
    {
        // 260723Cl 変更: +Foot 固定 → ViewCenter (ズーム・パン対応。SetProjection の Transform と同一の変換)
        // double px = (x + Foot.X) / Resolution + graphicsBox.ClientSize.Width / 2.0; // 260723Cl 変更前
        // double py = (y + Foot.Y) / Resolution + graphicsBox.ClientSize.Height / 2.0; // 260723Cl 変更前
        // double px = (x - ViewCenter.X) / Resolution + graphicsBox.ClientSize.Width / 2.0; // 260725Cl 変更前
        // double py = (y - ViewCenter.Y) / Resolution + graphicsBox.ClientSize.Height / 2.0;
        double px = (x - ViewCenter.X) / Resolution + CanvasSize.Width / 2.0; // 260725Cl 変更: Copy 用オフスクリーン描画に対応
        double py = (y - ViewCenter.Y) / Resolution + CanvasSize.Height / 2.0;
        return new(px, py);
    }

    // 261230Cl 変更前 (唯一の呼び出し元 IsScreenArea へ展開)
    // <summary>検出器(Detector)上の位置 (mm)を画面(Screen)上の点(pixel)に変換</summary>
    //private PointD convertDetectorToScreen(in PointD pt) => convertDetectorToScreen(pt.X, pt.Y);

    /// <summary>画面(Screen)上の点(pixel)を表示パターン座標 (mm) に変換 (convertDetectorToScreen の逆変換)。260723Cl 追加</summary>
    // 260725Cl 変更: 基準を graphicsBox.ClientSize → CanvasSize へ (順変換 convertDetectorToScreen 側だけがオフスクリーン対応になり規約が割れていた。
    // 呼び出しはマウスハンドラのみでオフスクリーン描画中は発火しないため挙動は不変だが、対を成す 2 メソッドの基準を揃える)
    private PointD convertScreenToDetector(in PointD pt)
        => new((pt.X - CanvasSize.Width / 2.0) * Resolution + ViewCenter.X,
               (pt.Y - CanvasSize.Height / 2.0) * Resolution + ViewCenter.Y);
    #endregion

    #region 菊池線 graphicsBoxのイベント (graphicsBox上のマウスイベントも含む)

    // 260723Cl 追加: 右ドラッグ=拡大 (ラバーバンド)・右クリック=縮小・中ドラッグ=平行移動 (ScalablePictureBox と同じ操作系) のための状態
    private bool mouseRangeMode = false;
    private Point mouseRangeStart, mouseRangeEnd;
    private Point panLastPoint;

    /// <summary>261231Cl 追加 (作者の決定): パターンのダブルクリックで選んだ検出器のセル (検出器の座標での番号。画面の上の番号は、左右反転のとき I が逆順)。
    /// null は検出器の全体。印 (画面のパターンとステレオネット) と、エネルギー・深さのグラフの範囲を決める</summary>
    private (int I, int J)? selectedCell;

    private void graphicsBox_MouseDown(object sender, MouseEventArgs e)
    {
        // 261124Cl 追加 (codex2 査読): ホイールの再描画が保留中なら先に済ませる。視野だけ先に変わっていて、見えている点とクリックの判定がずれるため
        if (wheelDrawTimer?.Enabled == true)
        {
            wheelDrawTimer.Stop();
            DrawEBSD(); DrawOverlays();
        }
        // 261124Cl 追加 (作者の決定: 点の編集を Spot ID v2 と揃える): 晶帯軸を拾うモードでは Ctrl + 右クリック = 画面上 5 px 以内の点を削除。
        //  ズームには回さない (外れても縮小しない。Spot ID v2 の Ctrl + 右クリックと同じ)。修飾キーは Ctrl だけ (Spot ID v2 と同じ)。
        //  2 打目 (Ctrl + 右ダブルクリック) は 2 点目を消さないよう何もしない。押すたびに決め直す (前の MouseUp を取りこぼしても次の右クリックが壊れない)。
        //  離したときの再描画 (Draw) も省く (zoneAxisRightConsumed)
        if (e.Button == MouseButtons.Right)
            zoneAxisRightConsumed = ZoneAxisPickingActive && ModifierKeys == Keys.Control;
        if (zoneAxisRightConsumed)
        {
            if (e.Clicks == 1)
                HandleZoneAxisPick(e.Location, ZoneAxisPickAction.Remove);
            return;
        }
        // 261124Cl 追加 (作者の決定): 晶帯軸を拾うモードでは左クリック = 画面上 5 px 以内の点を選ぶ (Spot ID v2 の「左クリック = 選ぶ」と同じ)。
        //  押した位置を覚え、ドラッグ (結晶の回転) にならずに離したときだけ選ぶ (MouseUp)。左ドラッグで結晶を回せるよう、ここでは return しない
        zoneAxisClickStart = e.Button == MouseButtons.Left && e.Clicks == 1 && ZoneAxisPickingActive && ModifierKeys == Keys.None ? e.Location : null;

        // 260723Cl 追加: 右ボタン=ズーム操作開始、中ボタン=平行移動開始
        //if (e.Button == MouseButtons.Right && e.Clicks == 1) // 261124Cl 変更前: 右ダブルクリックの 2 打目を拾わず、1 回分しか縮まなかった
        if (e.Button == MouseButtons.Right) // 261124Cl 変更 (作者の決定): 2 打目も縮小に数え、回折シミュレーター・ステレオネット・画像ビューと同じく 2 回分縮める
        {
            mouseRangeMode = true;
            mouseRangeStart = mouseRangeEnd = e.Location;
            return;
        }
        if (e.Button == MouseButtons.Middle)
        {
            panLastPoint = e.Location;
            return;
        }

        //260921Cl 追加 (作者指示): 晶帯軸ピッキング。素の左ダブルクリックは従来どおり検出器セル選択なので、
        //チェックボックスが ON のときだけこちらが横取りする
        if (e.Button == MouseButtons.Left && e.Clicks == 2 && ZoneAxisPickingActive)
        {
            //HandleZoneAxisDoubleClick(e.Location); // 261124Cl 変更前
            if (ModifierKeys == Keys.None) HandleZoneAxisPick(e.Location, ZoneAxisPickAction.Add); // 261124Cl 変更: 追加は修飾キー無しのダブルクリックだけ (旧 Ctrl = 削除・Shift = 選択は廃止)
            return;
        }

        if (e.Button == MouseButtons.Left && e.Clicks == 2) // 260723Cl 変更: 左ボタンに限定 (旧: ボタン不問)
        {
            // 260723Cl 変更: ズーム・パン対応のため、画面ピクセル比ではなく画面→表示パターン座標→検出器矩形内セルの逆変換で求める
            //var size = graphicsBox.ClientSize;
            //var i = e.Location.X * DetectorDivision / size.Width;
            //var j = e.Location.Y * DetectorDivision / size.Height;
            var det = convertScreenToDetector(new PointD(e.X, e.Y));
            double halfW = DetHalfWidth, halfH = DetHalfHeight;
            var i = (int)Math.Floor((det.X - DetectorCenterView.X + halfW) / (2 * halfW) * DetectorDivision);
            var j = (int)Math.Floor((det.Y - DetectorCenterView.Y + halfH) / (2 * halfH) * DetectorDivision);
            // 261231Cl 変更前 (8 行)
            //if ((uint)i < (uint)DetectorDivision && (uint)j < (uint)DetectorDivision)
            //{
            //    // 260723Cl 追加: i は表示セル。左右反転 (xm=-1) 時、物理検出器 (DrawGeometry/CalcStatistics の f1 座標) では X が逆順になる
            //    var iPhysical = DetectorXMirror > 0 ? i : DetectorDivision - 1 - i;
            //    DrawOverlays(null, i, j);
            //    DrawGeometry(iPhysical, j);
            //    CalcStatistics(iPhysical, j);
            //}
            // 261231Cl 変更 (作者の決定): 選んだセルを覚え、選んでいる間は印を出し続ける。検出器の枠の外なら選択を解き、グラフを検出器の全体に戻す
            (int I, int J)? cell = null;
            if ((uint)i < (uint)DetectorDivision && (uint)j < (uint)DetectorDivision)
                cell = (DetectorXMirror > 0 ? i : DetectorDivision - 1 - i, j);
            if (cell != null || selectedCell != null)
            {
                selectedCell = cell;
                DrawOverlays();
                DrawGeometry();
                CalcStatistics();
            }
        }
    }

    private void graphicsBox_MouseUp(object sender, MouseEventArgs e)
    {
        // 261124Cl 追加: 晶帯軸の Ctrl + 右クリック (削除) は、離したときに何も描き直さない (重い Draw を避ける)
        if (zoneAxisRightConsumed && e.Button == MouseButtons.Right)
        {
            zoneAxisRightConsumed = false;
            return;
        }
        // 261124Cl 追加: 晶帯軸を拾うモードの左クリック = 点を選ぶ。ドラッグの閾値の中で離したときだけ。まったく動かしていなければ結晶も回っていないので Draw を省く
        //  ドラッグの閾値を越えた時点で MouseMove が zoneAxisClickStart を捨てるので、残っていればクリック。閾値の中では結晶を回していないので Draw も省く
        if (e.Button == MouseButtons.Left && zoneAxisClickStart is Point clickStart)
        {
            zoneAxisClickStart = null;
            HandleZoneAxisPick(clickStart, ZoneAxisPickAction.Select);
            return;
        }
        // 260723Cl 追加: 右ボタン確定 — 微小移動なら縮小、十分な矩形なら拡大 (閾値は ScalablePictureBox と同じ)
        if (mouseRangeMode && e.Button == MouseButtons.Right)
        {
            mouseRangeMode = false;
            mouseRangeEnd = e.Location;
            int dx = Math.Abs(mouseRangeStart.X - mouseRangeEnd.X), dy = Math.Abs(mouseRangeStart.Y - mouseRangeEnd.Y);
            if (dx < 3 && dy < 3)
                //縮小: クリック点を新しい画面中心にして表示解像度 (mm/px) を 1.2 倍 (GraphicsBox.ClickZoomOutFactor) (261230Cl 訂正)
                //SetView(convertScreenToDetector(new PointD(e.X, e.Y)), Resolution * 2); // 261124Cl 変更前
                SetView(convertScreenToDetector(new PointD(e.X, e.Y)), Resolution * GraphicsBox.ClickZoomOutFactor); // 261124Cl 変更 (作者指示): 縮小率を回折シミュレーターと同じ 1/1.2 にする
            else if (dx > 10 && dy > 10)
            {
                //拡大: 選択矩形全体が画面に収まる解像度へ (縦横比は保持)
                var center = convertScreenToDetector(new PointD((mouseRangeStart.X + mouseRangeEnd.X) / 2.0, (mouseRangeStart.Y + mouseRangeEnd.Y) / 2.0));
                SetView(center, Resolution * Math.Max((double)dx / graphicsBox.ClientSize.Width, (double)dy / graphicsBox.ClientSize.Height));
            }
            else
                graphicsBox.Invalidate(); //ラバーバンド消去のみ
            return;
        }
        // if (e.Button == MouseButtons.Middle) return; // 260723Cl 追加: パンは MouseMove で描画済み // 260724Cl 変更前
        if (e.Button == MouseButtons.Middle) { DrawEBSD(); DrawOverlays(); return; } // 260724Cl 変更: パン確定時に新しい視野でパターンを再計算 (ドラッグ中は旧視野の画像が追従)

        Draw();
    }

    /// <summary>261124Cl 追加 (作者の決定): 菊池パターンもホイールでズームする (回折シミュレーターと同じ向き・倍率。奥 = ×2、手前 = ×1/2、カーソル位置が新しい中心)。
    /// Resolution は「画面 1 画素あたりの長さ」で倍率と逆向きなので割る。範囲の上下限は SetView が numericBoxResolution の範囲で切る</summary>
    //  261124Cl 追加 (codex2 査読): 視野 (中心・解像度) は 1 段ごとに更新するが、重いパターンの再計算は連続した回転の最後にまとめて 1 回だけ行う
    private void graphicsBox_MouseWheel(object sender, MouseEventArgs e)
    {
        if (e.Delta == 0) return;
        SetView(convertScreenToDetector(new PointD(e.X, e.Y)), Resolution / GraphicsBox.GetWheelZoomFactor(e.Delta), draw: false);
        if (wheelDrawTimer == null)
        {
            wheelDrawTimer = new System.Windows.Forms.Timer(components) { Interval = 80 };
            wheelDrawTimer.Tick += (_, _) => { wheelDrawTimer.Stop(); if (Visible) { DrawEBSD(); DrawOverlays(); } }; // 閉じた (非表示の) 後は描かない
        }
        wheelDrawTimer.Stop();
        wheelDrawTimer.Start();
    }

    /// <summary>261124Cl 追加: ホイールのズームの再描画をまとめるタイマー (最後の 1 段から 80 ms 後に 1 回描く)</summary>
    private System.Windows.Forms.Timer wheelDrawTimer;

    /// <summary>261124Cl 追加: 晶帯軸を拾うモードで左を押した位置 (離したときにドラッグでなければ点を選ぶ)。null = 選ぶ対象の押下ではない</summary>
    private Point? zoneAxisClickStart;

    /// <summary>261124Cl 追加: 晶帯軸の Ctrl + 右クリックで押下を消費した (離したときの縮小・再描画を省く)</summary>
    private bool zoneAxisRightConsumed;

    /// <summary>表示中心 (表示パターン座標 mm) と表示解像度 (mm/px) を設定し、numericBoxResolution へ書き戻して再描画する。260723Cl 追加</summary>
    //private void SetView(PointD centerView, double resolution) // 261124Cl 変更前
    private void SetView(PointD centerView, double resolution, bool draw = true) // 261124Cl 変更: draw = false で視野だけ更新する (ホイールの連続回転用)
    {
        resolution = Math.Clamp(resolution, numericBoxResolution.Minimum > 0 ? numericBoxResolution.Minimum : 1E-4, numericBoxResolution.Maximum);
        viewPan = new PointD(centerView.X - DetectorCenterView.X, centerView.Y - DetectorCenterView.Y);
        skipViewEvent = true;
        try { numericBoxResolution.Value = resolution; }
        finally { skipViewEvent = false; }
        // DrawOverlays(); // 260724Cl 変更前
        //DrawEBSD(); DrawOverlays(); // 260724Cl 変更: パターンは視野依存になったため、ズーム確定時に再計算する // 261124Cl 変更前
        if (draw) { wheelDrawTimer?.Stop(); DrawEBSD(); DrawOverlays(); } // 261124Cl 変更 (すぐ描くなら保留中のホイールの描画は不要)
    }

    /// <summary>ラバーバンド矩形 (右ドラッグのズーム範囲) を描画バッファより手前に描画する。260723Cl 追加</summary>
    private void graphicsBox_PaintOverlay(object sender, PaintEventArgs e)
    {
        if (!mouseRangeMode) return;
        using var pen = new Pen(Color.Pink) { DashStyle = DashStyle.Dash };
        e.Graphics.DrawRectangle(pen, Math.Min(mouseRangeStart.X, mouseRangeEnd.X), Math.Min(mouseRangeStart.Y, mouseRangeEnd.Y),
            Math.Abs(mouseRangeStart.X - mouseRangeEnd.X), Math.Abs(mouseRangeStart.Y - mouseRangeEnd.Y));
    }

    private PointD lastMousePos = new();

    private void graphicsBox_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
    {
        var mousePos = new PointD(e.X, e.Y);

        // 260723Cl 追加: 右ドラッグ中はラバーバンド更新のみ
        if (mouseRangeMode)
        {
            mouseRangeEnd = e.Location;
            graphicsBox.Invalidate();
            lastMousePos = mousePos;
            return;
        }
        // 260723Cl 追加: 中ドラッグで平行移動 (画像内容がマウスに追従)。パターン再計算は不要なので DrawOverlays のみ
        if (e.Button == MouseButtons.Middle)
        {
            viewPan = new PointD(viewPan.X - (e.X - panLastPoint.X) * Resolution, viewPan.Y - (e.Y - panLastPoint.Y) * Resolution);
            panLastPoint = e.Location;
            DrawOverlays();
            lastMousePos = mousePos;
            return;
        }

        // 261124Cl 追加 (codex2 査読): 晶帯軸を拾うモードの左押下は、ドラッグの閾値を越えるまでクリック (点の選択) とみなし、結晶を回さない。
        //  越えたらクリックの候補を捨てて回転に移る (lastMousePos は押した位置のままなので、それまでの移動も回転に入る)
        if (e.Button == MouseButtons.Left && zoneAxisClickStart is Point pressAt)
        {
            var drag = SystemInformation.DragSize;
            if (Math.Abs(e.X - pressAt.X) <= drag.Width / 2 && Math.Abs(e.Y - pressAt.Y) <= drag.Height / 2)
                return;
            zoneAxisClickStart = null;
        }

        //左ボタンが押されながらマウスが動いたとき
        if (e.Button == MouseButtons.Left)
        {
            double xm = DetectorXMirror; // 260724Cl 追加: 左右反転表示 (Flip L-R) 時はドラッグ X 成分と回転向きも反転しないと操作が逆になる
            var center = new PointD(graphicsBox.ClientSize.Width / 2.0, graphicsBox.ClientSize.Height / 2.0);
            // 261230Cl 変更前
            //if ((e.X - graphicsBox.ClientSize.Width / 2) * (e.X - graphicsBox.ClientSize.Width / 2) + (e.Y - graphicsBox.ClientSize.Height / 2) * (e.Y - graphicsBox.ClientSize.Height / 2)
            //    < Math.Min(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height) * Math.Min(graphicsBox.ClientSize.Width, graphicsBox.ClientSize.Height) * 0.18)
            int w = graphicsBox.ClientSize.Width, h = graphicsBox.ClientSize.Height; // 261230Cl 変更
            int dx = e.X - w / 2, dy = e.Y - h / 2, side = Math.Min(w, h);
            if (dx * dx + dy * dy < side * side * 0.18)
            {
                if (mousePos != lastMousePos)
                {
                    var devPos = mousePos - lastMousePos;
                    var devAngle = Math.Atan((mousePos - lastMousePos).Length * Resolution / CameraLength2);
                    // FormMain.Rotate((-1 * devPos.Y, -Math.Cos(SmpTilt - DetTilt) * devPos.X, Math.Sin(SmpTilt - DetTilt) * devPos.X), devAngle); // 260724Cl 変更前: xm 未適用
                    FormMain.Rotate((-1 * devPos.Y, -Math.Cos(SmpTilt - DetTilt) * xm * devPos.X, Math.Sin(SmpTilt - DetTilt) * xm * devPos.X), devAngle); // 260724Cl
                }
            }
            else
                // FormMain.Rotate((0, Math.Sin(SmpTilt - DetTilt), Math.Cos(SmpTilt - DetTilt)), -Math.Atan2(lastMousePos.X - center.X, lastMousePos.Y - center.Y) + Math.Atan2(mousePos.X - center.X, mousePos.Y - center.Y)); // 260724Cl 変更前: xm 未適用
                FormMain.Rotate((0, Math.Sin(SmpTilt - DetTilt), Math.Cos(SmpTilt - DetTilt)), xm * (-Math.Atan2(lastMousePos.X - center.X, lastMousePos.Y - center.Y) + Math.Atan2(mousePos.X - center.X, mousePos.Y - center.Y))); // 260724Cl
            //Draw関数は、FormMain.Rotateを呼び出した後、FormMainから呼ばれる
        }
        lastMousePos = mousePos;
    }

    // private void graphicsBox_Resize(object sender, EventArgs e) => Draw(); // 260723Cl 変更前 (Designer 未接続のデッドコードだった)
    // 260723Cl 変更: sizeControl へ書き戻し、表示のみ更新 (パターンラスターは画面サイズ非依存になったため再計算不要)
    private void graphicsBox_Resize(object sender, EventArgs e)
    {
        if (graphicsBox.ClientSize.Width <= 0 || graphicsBox.ClientSize.Height <= 0) return; //最小化時など
        skipViewEvent = true;
        try { sizeControl.Value = graphicsBox.ClientSize; }
        finally { skipViewEvent = false; }
        // DrawOverlays(); // 260724Cl 変更前
        DrawEBSD(); DrawOverlays(); // 260724Cl 変更: ラスター=視野全体のためリサイズで再計算する
    }

    /// <summary>表示解像度 (ズーム) の numericBox が変更されたとき。260723Cl 追加
    /// 260724Cl 変更: パターンは視野依存になったため再計算も行う。</summary>
    private void numericBoxResolution_ValueChanged(object sender, EventArgs e)
    {
        if (skipViewEvent) return;
        DrawEBSD(); DrawOverlays();
    }

    /// <summary>sizeControl → graphicsBox サイズ同期。Dock=Fill を維持したままフォームサイズを差分調整する (FormDiffractionSimulator と同方式)。260723Cl 追加</summary>
    private void sizeControl_ValueChanged(object sender, EventArgs e)
    {
        if (skipViewEvent) return;
        var dW = sizeControl.ImageWidth - graphicsBox.ClientSize.Width;
        var dH = sizeControl.ImageHeight - graphicsBox.ClientSize.Height;
        Size = new Size(Size.Width + dW, Size.Height + dH);
    }

    #endregion graphicsBoxのイベント

    #region 実測 EBSD 画像の読み込み (D&D) と表示調整 260724Cl 追加

    /// <summary>D&amp;D で受け付ける実測画像の拡張子 (要件: tiff/png/bmp/jpg)。260724Cl 追加</summary>
    private static bool IsExperimentalImageFile(string path)
        //=> Path.GetExtension(path).ToLower() is ".tif" or ".tiff" or ".png" or ".bmp" or ".jpg" or ".jpeg"; // 261231Cl 変更前
        => Path.GetExtension(path).ToLowerInvariant() is ".tif" or ".tiff" or ".png" or ".bmp" or ".jpg" or ".jpeg";

    private void FormEBSD_DragEnter(object sender, DragEventArgs e)
        => e.Effect = e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Any(IsExperimentalImageFile)
            ? DragDropEffects.Copy : DragDropEffects.None;

    private void FormEBSD_DragDrop(object sender, DragEventArgs e)
    {
        // 複数ファイル時はドロップ順で最初の対応画像だけを読む
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.FirstOrDefault(IsExperimentalImageFile) is string file)
            ReadExperimentalImage(file);
    }

    /// <summary>261124Cl 追加 (作者指示 11-24): File → 実測画像を開く。これまで実測画像はドラッグ＆ドロップでしか読めなかった (読み込みは同じ <see cref="ReadExperimentalImage"/>)</summary>
    private void openExperimentalImageToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "Image files (*.tif;*.tiff;*.png;*.bmp;*.jpg;*.jpeg)|*.tif;*.tiff;*.png;*.bmp;*.jpg;*.jpeg|All files (*.*)|*.*" };
        if (dlg.ShowDialog(this) == DialogResult.OK) ReadExperimentalImage(dlg.FileName);
    }

    /// <summary>実測 EBSD 画像を読み込み、検出器のピクセル数 (DetWidth/DetHeight) を画像サイズに合わせ、検出器全体が収まる表示にして再描画する。260724Cl 追加
    /// 読み込みは FormSpotIDV2/FormDiffractionSimulatorGeometry と同じ ImageIO.ReadImage (16bit tiff 対応)。DetResolution (mm/px) は変更しない。</summary>
    public void ReadExperimentalImage(string fileName)
    {
        //読み込み〜新 PseudoBitmap の完全な準備までを try 内で行い、成功が確定してから旧画像と交換する (途中失敗では旧画像を保持)
        PseudoBitmap loaded = null;
        double min, max;
        int width, height;
        double[] measuredValues; // 270102Cl 追加
        try
        {
            // ImageIO は Ring (グローバル) へ展開するため、成功直後に UI スレッド上でローカルへスナップショットする。
            // 第 2 引数 false: tiff の正規化確認ダイアログを抑止し生強度のまま読む
            if (!ImageIO.ReadImage(fileName, false) || Ring.Intensity == null || Ring.SrcImgSize.IsEmpty)
            {
                MessageBox.Show(this, $"Failed to read the image:\r\n{fileName}", "Experimental image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            width = Ring.SrcImgSize.Width; height = Ring.SrcImgSize.Height;
            if (width <= 0 || height <= 0 || Ring.Intensity.LongLength != (long)width * height)
            {
                MessageBox.Show(this, $"Inconsistent image data:\r\n{fileName}", "Experimental image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (width > numericBoxDetWidth.Maximum || height > numericBoxDetHeight.Maximum)
            {
                MessageBox.Show(this, $"The image ({width} x {height}) exceeds the maximum detector size ({numericBoxDetWidth.Maximum:g0} px).", "Experimental image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var values = (double[])Ring.Intensity.Clone();

            //有限画素だけからレンジを求め、非有限画素 (NaN/Inf) は min へ置換する
            min = double.MaxValue; max = double.MinValue;
            foreach (var v in values)
                if (double.IsFinite(v)) { if (v < min) min = v; if (v > max) max = v; }
            if (min > max) //全画素が非有限
            {
                MessageBox.Show(this, $"The image contains no finite pixel values:\r\n{fileName}", "Experimental image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (max <= min) max = min + 1; //単色画像で PseudoBitmap の表示レンジ分母が 0 になるのを防ぐ
            measuredValues = Array.TrueForAll(values, double.IsFinite) ? values : [.. values]; // 270102Cl 追加
            for (int i = 0; i < values.Length; i++)
                if (!double.IsFinite(values[i])) values[i] = min;

            loaded = new PseudoBitmap(values, width);
            loaded.SetScaleGray();
            loaded.MinValue = min;
            loaded.MaxValue = max;
            if (loaded.GetImage() == null)
                throw new InvalidOperationException("Failed to generate the display bitmap.");
        }
        catch (Exception ex)
        {
            loaded?.Dispose();
            MessageBox.Show(this, $"Failed to read the image:\r\n{fileName}\r\n\r\n{ex.Message}", "Experimental image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetExpPseudoBitmap(loaded);

        //260920Cl 変更 (作者指示): 対数スケール → リニア。トラックバーは実レンジ (Contrast で伸縮) に対する % を表す
        // expTrackbarConstantA = min - 1;
        // expTrackbarConstantB = trackBarExpImageMaxInt.Maximum / Math.Log(max - expTrackbarConstantA);
        ClearZoneAxisPicks(); //260921Cl 追加 (作者指示): 画像を読み込み直したら拾った交点は全部消す
        expImageRaw = expPbmp.SrcValuesGray; expImageRawWidth = width; //260920Cl: 平坦化のやり直し用に生値を保持 (UpdateExpImageValues は別配列を入れるので複製不要)
        expImageMeasured = measuredValues; // 270102Cl 追加
        UpdateExpImageValues(); //260920Cl: 平坦化の ON/OFF を反映して expImageMin/Max を決める
        skipViewEvent = true;
        try
        {
            trackBarAdvancedExpMax.Value = 100; //標準表示 (=データ最大値) へリセット //260920Cl: % 表記へ
            trackBarAdvancedExpMin.Value = 0; //260724Cl: Min はデータ最小値 //260920Cl
            trackBarAdvancedExpContrast.Value = 0; //260920Cl 追加: Contrast も既定へ戻す
        }
        finally { skipViewEvent = false; }
        expPbmp.MinValue = expImageMin; expPbmp.MaxValue = expImageMax; //260920Cl: リセット後のスライダー (0 / 100 % / 0) に対応する表示窓
        expImage = expPbmp.GetImage();

        checkBoxShowExperimentalImage.Enabled = trackBarAdvancedExpOpacity.Enabled = trackBarAdvancedExpMax.Enabled = trackBarAdvancedExpMin.Enabled = trackBarAdvancedExpContrast.Enabled = true; // 260920Cl
        flowLayoutPanelExpFlatten.Enabled = true; // 260920Cl 追加: 平坦化と「見た目を合わせる」ボタンも解禁
        tabPageExperimentalImage.Enabled = true; // 260724Cl 追加: 実測画像が読み込まれたら Experimental image タブを解禁
        tabControlPatternSettings.SelectedTab = tabPageExperimentalImage; // 260725Ch: D&Dした画像の設定をすぐ操作できるよう前面へ

        //検出器ピクセル数を画像サイズへ反映 (DetResolution は不変)。ValueChanged の二重再計算は skip フラグで束ねる
        skipDetectorGeometryEvent = true;
        try
        {
            numericBoxDetWidth.Value = width;
            numericBoxDetHeight.Value = height;
        }
        finally { skipDetectorGeometryEvent = false; }
        // RebinMcDistribution(); //260921Cl 変更前: MC 分布は検出器に依存しなくなったので不要 (/simplify)
        CalcStatisticsLater(); // 261231Cl 追加
        DrawGeometry();

        //検出器全体 (=画像全体) が graphicsBox に収まるように表示をフィットし、パターンも再計算する
        var fitResolution = Math.Max(DetHalfWidth * 2 / Math.Max(1, graphicsBox.ClientSize.Width), DetHalfHeight * 2 / Math.Max(1, graphicsBox.ClientSize.Height)) * 1.05;
        SetView(DetectorCenterView, fitResolution);
    }

    /// <summary>実測画像の表示 ON/OFF。260724Cl 追加</summary>
    private void checkBoxShowExperimentalImage_CheckedChanged(object sender, EventArgs e) => DrawOverlays();

    /// <summary>実測画像の透明度。表示合成 (ColorMatrix) のみ変わるため再配置だけ行う。260724Cl 追加。260920Cl: TrackBarAdvanced 化でシグネチャ変更 (旧 trackBarExpImageOpacity_ValueChanged(object, EventArgs))</summary>
    private bool TrackBarAdvancedExpOpacity_ValueChanged(object sender, double value) { DrawOverlays(); return true; }

    /// <summary>260920Cl 追加: 実測画像の表示値を作り直す (背景平坦化の ON/OFF・半値幅の変更、読み込み直後)。
    /// 平坦化はシミュレーション側と同じ汎用処理 (原画像 − Gaussian ぼかし)。生値 expImageRaw は残す</summary>
    private void UpdateExpImageValues()
    {
        if (expPbmp == null || expImageRaw.Length == 0) return;
        double[] values;
        if (checkBoxExpFlattenBackground.Checked)
        {
            if (expImageFlattened.Length != expImageRaw.Length) expImageFlattened = new double[expImageRaw.Length];
            values = ImageProcess.SubtractGaussianBackground(expImageRaw, expImageRawWidth, ExpFlattenBackgroundFwhmPx, expImageFlattened);
        }
        else values = expImageRaw;
        expPbmp.SrcValuesGray = expPbmp.SrcValuesGrayOriginal = values;
        // (expImageMin, expImageMax) = values.MinMax(); // 261111Cl 変更前
        (expImageMin, expImageMax) = values.MinMaxIgnoreNaN(); // 261111Cl 変更: NaN を除いた最小・最大 (作者判断。SimdLinq を外したため)
        if (expImageMax <= expImageMin) expImageMax = expImageMin + 1; //単色画像で表示レンジの分母が 0 になるのを防ぐ
    }

    /// <summary>260920Cl 追加: 実測画像の背景平坦化の ON/OFF・半値幅変更。表示値を作り直して窓を貼り直す</summary>
    private void ExpFlattenBackground_Changed(object sender, EventArgs e)
    {
        if (skipViewEvent || expPbmp == null) return;
        UpdateExpImageValues();
        //InvalidateIndexingResults(); //260920Cl 追加 (/simplify2): 平坦化で参照画像が変わるので、前の画像で求めた方位候補・較正結果を失効させる // 270102Cl 変更前: 平坦化は探索・較正の入力に影響しなくなった (SnapshotMatchingContext)
        TrackBarAdvancedExpIntensity_ValueChanged(sender, 0);
    }

    /// <summary>260920Cl 追加 (作者指示): 表示中の実測画像に見た目が合うよう、シミュレーションパターンの Min / Max / Contrast を決める。
    /// 方式はパーセンタイル合わせ — 両画像の下側 2 % と上側 98 % が同じ濃淡になる表示窓を解き、3 つのつまみへ落とす。
    /// 方位や位置合わせに依存せず、実測の台座や晶帯軸の外れ値にも強い。平坦化 (Flatten background)・Polarity・Color は動かさず、
    /// いま表示されている値どうしを比べるだけなので、両側の平坦化設定が食い違っていれば一致は粗くなる</summary>
    private void buttonMatchSimulation_Click(object sender, EventArgs e) => MatchSimulationToExperimentalImage();

    /// <summary>260920Cl 追加: 上記の本体 (ボタン以外 — 外部ハーネス・将来のマクロからも呼べるよう internal メソッドに分離)</summary>
    internal void MatchSimulationToExperimentalImage()
    {
        if (Pbmp?.SrcValuesGray == null || Pbmp.SrcValuesGray.Length == 0 || expPbmp?.SrcValuesGray == null || expPbmp.SrcValuesGray.Length == 0) return;
        const double pLo = 2, pHi = 98; //外れ値 (晶帯軸のピーク・ホットピクセル) を避ける両端
        var (eLo, eHi) = Percentiles(expPbmp.SrcValuesGray, pLo, pHi);
        var (sLo, sHi) = Percentiles(Pbmp.SrcValuesGray, pLo, pHi);
        var eSpan = expPbmp.MaxValue - expPbmp.MinValue;
        //実測がいま画面でとっている濃淡 (0 = 黒, 1 = 白)。シミュレーション側の同じパーセンタイルをここへ合わせる
        var gLo = (eLo - expPbmp.MinValue) / eSpan;
        var gHi = (eHi - expPbmp.MinValue) / eSpan;
        if (!(eSpan > 0) || !(sHi > sLo) || !(gHi - gLo > 1e-6))
        {
            toolStripStatusLabelSummary.Text = "Could not match the brightness";
            toolStripStatusLabelDetail.Text = "The two patterns have no usable intensity range at the 2-98 % levels.";
            return;
        }
        var span = (sHi - sLo) / (gHi - gLo); //求める表示窓の幅
        var wLo = sLo - gLo * span; //窓の下端
        //3 つのつまみへ落とす: Contrast = 表示レンジ幅 / データ範囲 の常用対数 (符号反転)、Min/Max % = そのレンジ内での位置。
        //  Contrast の表示レンジはデータの中央に対して対称なので、求めた窓 [wLo, wLo+span] が偏っていると Min/Max % だけでは届かない
        //  (晶帯軸の飛び値でデータ範囲の中央が窓からずれるため実際に起きる)。窓を包含できる幅まで広げてから % を決める
        // var (dMin, dMax) = Pbmp.SrcValuesGray.MinMax(); // 261111Cl 変更前
        var (dMin, dMax) = Pbmp.SrcValuesGray.MinMaxIgnoreNaN(); // 261111Cl 変更: NaN を除いた最小・最大 (作者判断。SimdLinq を外したため)
        var center = (dMin + dMax) / 2;
        var needed = Math.Max(span, 2 * Math.Max(center - wLo, wLo + span - center)); //窓を [lower, lower+dev] に収めるのに要る幅
        var contrast = Math.Clamp(-Math.Log10(needed / (dMax - dMin)), trackBarAdvancedContrast.Minimum, trackBarAdvancedContrast.Maximum);
        var dev = (dMax - dMin) * Math.Pow(10, -contrast);
        var lower = center - dev / 2;
        var minPct = Math.Clamp((wLo - lower) / dev * 100, 0, 100);
        var maxPct = Math.Clamp((wLo + span - lower) / dev * 100, 0, 100);
        skipViewEvent = true; //3 本を 1 回の Draw() にまとめる
        try
        {
            trackBarAdvancedContrast.Value = contrast;
            trackBarAdvancedBrightnessMin.Value = minPct;
            trackBarAdvancedBrightnessMax.Value = maxPct;
        }
        finally { skipViewEvent = false; }
        Draw();
        toolStripStatusLabelSummary.Text = "Brightness matched to the experimental image";
        toolStripStatusLabelDetail.Text = $"Min {minPct:f0} %, Max {maxPct:f0} %, contrast {contrast:f2} (2-98 % levels of both images as displayed)";
    }

    /// <summary>260920Cl 追加: 下側 / 上側パーセンタイル。1 回のソートで両端を返す (ボタン操作なので素直に複製して並べ替える)。
    /// ⚠260920Cl (/simplify) 注記: 同ファイルに補間する ComputeQuantile があるが、お蔵入りのブロック (コメントアウト) の中なので呼べない。
    ///   2 % / 98 % を 140 万点から採るだけなので、最近傍で採るこちらとの差は無視できる。共通化するなら ComputeQuantile を先に外へ出すこと (261230Cl 訂正)</summary>
    private static (double Lo, double Hi) Percentiles(double[] values, double lowerPercent, double upperPercent)
    {
        var sorted = (double[])values.Clone();
        Array.Sort(sorted);
        int n = sorted.Length;
        return (sorted[Math.Clamp((int)(lowerPercent / 100 * (n - 1)), 0, n - 1)], sorted[Math.Clamp((int)(upperPercent / 100 * (n - 1)), 0, n - 1)]);
    }

    /// <summary>実測画像の輝度 (表示下限/上限強度) と Contrast。リニアスケールで Min/MaxValue を変え、表示用 Bitmap を作り直す。260724Cl 追加
    /// (旧名 trackBarExpImageMaxInt_ValueChanged → trackBarExpImageIntensity_ValueChanged。260920Cl: 対数 → リニア、Contrast 追加、TrackBarAdvanced 化でシグネチャ変更)</summary>
    private bool TrackBarAdvancedExpIntensity_ValueChanged(object sender, double value)
    {
        if (skipViewEvent || expPbmp == null) return false;
        // 260920Cl: シミュレーション側 (DrawEBSDCore) と同じ規約。Contrast −1 で表示レンジ 10 倍、+1 で 1/10、中心は実レンジの中央に固定
        var dev = (expImageMax - expImageMin) * Math.Pow(10, -trackBarAdvancedExpContrast.Value);
        var lower = (expImageMin + expImageMax - dev) / 2;
        // expPbmp.MaxValue = expTrackbarConstantA + Math.Exp(trackBarExpImageMaxInt.Value / expTrackbarConstantB); // 260920Cl 変更前 (対数)
        // expPbmp.MinValue = expTrackbarConstantA + Math.Exp(trackBarExpImageMinInt.Value / expTrackbarConstantB);
        expPbmp.MaxValue = dev * trackBarAdvancedExpMax.Value / 100 + lower;
        expPbmp.MinValue = dev * trackBarAdvancedExpMin.Value / 100 + lower;
        expImage = expPbmp.GetImage();
        DrawOverlays();
        return true;
    }

    #endregion 実測 EBSD 画像

    #region 菊池線を初期化。最後にDraw()も呼び出す。
    /// <summary>菊池線を初期化。最後にDraw()も呼び出す。</summary>
    public void SetVector(bool renewCrystal = false)
    {
        if (FormMain == null) return;
        //var sw = new Stopwatch(); // 261230Cl 未使用
        //sw.Start();

        //var crystal = FormMain.Crystal; // 270102Cl 変更前: この画面の条件で作った反射が、回折シミュレータの表・マクロの SpotInfo・逆空間の表示に入っていた
        var crystal = (Crystal)FormMain.Crystal.Clone(); // 270102Cl 変更: 反射の表 (VectorOfG) は写しで作り、元の結晶には菊池線だけを入れる
        buttonFillMissingB.Visible = crystal.Atoms.Any(a => DiffuseScatteringFactor.IsMissing(a.Dsf)); // 261212Cl 追加 (Q3): B 未設定の席があるときだけ出す。ここは結晶の変更と、窓を開いたときの両方で通る
        crystal.SetVectorOfG(0, 2 / WaveLength, waveLengthControl.WaveSource);

        //260717Cl 変更: 3 本の Where 走査 (ExtinctionRule の null / lattice 一致 / 不一致で結局 null 以外は全て false) を単一 foreach に。未使用の width/height も削除
        foreach (var gtemp in crystal.VectorOfG)
            gtemp.Flag1 = gtemp.ExtinctionRule is null;

        if (radioButtonKikuchiThresholdOfLength.Checked)
        {
            Crystal.VectorOfG_KikuchiLine =
            [.. crystal.VectorOfG.Where(g => g.Length < numericBoxKikuchiThresholdOfLength.Value).OrderByDescending(g => g.Length)];
        }
        else
        {
            var list = crystal.VectorOfG.OrderByDescending(g => g.RelativeIntensity).ToList(); // 270102Cl 変更 (この 3 か所と上): 旧 Crystal.VectorOfG
            var max = Math.Min(numericBoxKikuchiThresholdOfStructureFactor.ValueInteger, crystal.VectorOfG.Length);
            // 261230Cl 変更前
            //while (max + 1 < FormMain.Crystal.VectorOfG.Length)
            //{
            //    if (SymmetryStatic.CheckEquivalentPlanes(list[max - 1].Index, list[max].Index, Crystal.Symmetry))
            //        max++;
            //    else
            //        break;
            //}
            //while (max + 1 < FormMain.Crystal.VectorOfG.Length && SymmetryStatic.CheckEquivalentPlanes(list[max - 1].Index, list[max].Index, Crystal.Symmetry)) // 261230Cl 変更: 等価な面の途中で切らない // 270102Cl 変更前
            while (max > 0 && max < crystal.VectorOfG.Length && SymmetryStatic.CheckEquivalentPlanes(list[max - 1].Index, list[max].Index, Crystal.Symmetry)) // 270102Cl 変更: 並びの最後の 1 本も落とさない (回折シミュレータと同じ)
                max++;
            Crystal.VectorOfG_KikuchiLine = list[0..max];
            Crystal.VectorOfG_KikuchiLine.Reverse();
        }
        Draw();
    }
    #endregion

    #region モンテカルロ法による飛程シミュレーション
    //260726Cl 移設: RunBackscatterMonteCarlo (大量電子の並列 MC 実行と脱出電子の収集) は GUI 非依存の計算なので
    //Crystallography/EBSD/EbsdBackscatterSimulator.cs へ移した。呼び出しは EbsdBackscatterSimulator.Run。
    /// <summary>モンテカルロによる飛程シミュレーション</summary>
    private async void buttonBSE_Click(object sender, EventArgs e)
    {
        if (masterPatternFileBusy) return; // 261124Cl 追加 (codex2 査読 2 往復目 高 1): マスターパターンの保存・読み込みの最中は MC を始めない (読み込みの結晶の切り替えと取り合う)
        if (masterPatternEbsd.IsBuilding)
        {
            // toolStripStatusLabelProgress.Text = "MasterPattern is running. Wait for it to finish or press Stop."; // 260406Cl Label1→Label2: 進捗専用に整理
            toolStripStatusLabelSummary.Text = "MasterPattern is running. Wait for it to finish or press Stop.";
            return;
        }
        // 261105Cl 追加 (監査 F6): 構築の前段の MC (と MasterPattern 読み込み後の MC) の間は IsBuilding が false なので上を通り抜け、
        //   MC が 2 本同時に走っていた (monteCarloCts も上書きされ、Stop で構築側の MC を止められなくなる)。MC は 1 本だけにする
        if (monteCarloCts != null)
        {
            toolStripStatusLabelSummary.Text = "Monte Carlo is running. Wait for it to finish or press Stop.";
            return;
        }

        buttonSimulateBSE.Enabled = false; // (260401Ch) Calc BSE の多重起動を防ぐ
        buttonCreateMasterPattern.Enabled = false; // (260401Ch) Calc BSE 実行中に MasterPattern 前段 MC を重ねて走らせない
        // buttonStop.Visible = false; // (260401Ch) Calc BSE でも MC 中はまだ停止できない // 260406Cl 旧: MC 中も Stop を表示するよう変更
        monteCarloCts = new System.Threading.CancellationTokenSource(); // 260406Cl 追加
        buttonStop.Visible = true; // 260406Cl MC 中も Stop ボタンを表示
        toolStripProgressBar.Value = 0;
        toolStripStatusLabelSummary.Text = "Calc BSE: MonteCarlo";
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true);// 260520Cl SetProgress化 (canonical進捗行)
        toolStripStatusLabelDetail.Text = "";
        // labelMasterPatternInfo.Text = "Calculating BSE by Monte Carlo..."; // 260406Cl 廃止: Label2 "Calc BSE: MonteCarlo" で代替

        try
        {
            await RunMonteCarloAndSetRangesAsync(
                statusPrefix: "Calc BSE",
                progressInfoText: "Calculating BSE by Monte Carlo...",
                completedInfoText: "Monte Carlo finished for Calc BSE.",
                noResultInfoText: "Calc BSE was aborted because Monte Carlo returned no usable BSEs.",
                cancellationToken: monteCarloCts.Token); // (260401Ch) MasterPattern 前段と同じ MC 前処理へ統一 // 260406Cl cancellationToken 追加
        }
        finally
        {
            DisposeMonteCarloCts(); // 260406Cl
            buttonStop.Visible = false; // 260406Cl MC 完了後は Stop を隠す
            buttonSimulateBSE.Enabled = true;
            buttonCreateMasterPattern.Enabled = true;
        }
    }
    #endregion

    #region 統計情報を計算しグラフ化
    //public void CalcStatistics(int i = -1, int j = -1) // 261231Cl シグネチャ変更前: 選んだセルは selectedCell で持つ
    public void CalcStatistics()
    {
        if (BSEs != null && BSEs.Length > 1 && poleFigureControl.Lines != null && poleFigureControl.Lines.Length > 0)
        {
            double energy = waveLengthControl.Energy;

            M3 smpRot = M3.CreateRotationX(SmpTilt), detRot = M3.CreateRotationX(-DetTilt);
            //double cosTilt = Math.Cos(SmpTilt), sinTilt = Math.Sin(SmpTilt); // 261230Cl 未使用

            #region 検出器の範囲内におさまるbseを抽出し、変数bseに格納
            PointD[] area = [];
            var areaStep = 120;
            // 260723Cl 変更: DetR*(x,y,0) → (halfW·x, halfH·y, 0) + 中心 X オフセット (DetX)。DrawGeometry の f1 と同じ矩形検出器写像
            var f = new Func<double, double, PointD>((x, y)
                => Stereonet.ConvertVectorToSchmidt(smpRot * (detRot * new V3(DetHalfWidth * x, DetHalfHeight * y, 0) + new V3(DetX, -DetY, -DetZ))));
            //if ((uint)i < (uint)DetectorDivision && (uint)j < (uint)DetectorDivision) // 261231Cl 変更前
            if (selectedCell is (int i, int j)) // 261231Cl 変更
            {
                var div = DetectorDivision;
                // var r1 = ValueEnumerable.Range(0, areaStep).Select(n => (double)n / areaStep); // 261111Cl 変更前
                var r1 = Enumerable.Range(0, areaStep).Select(n => (double)n / areaStep); // 261111Cl 変更: ZLinq を外したので標準 LINQ
                area =
                [
                    ..r1.Select(x => f(2.0 * i / div - 1, 2.0 * (- j - 1 + x)/ div + 1)),
                    ..r1.Select(x => f(2.0 * (i + x) / div - 1, 2.0 * (- j) / div + 1 )),
                    ..r1.Select(x => f(2.0 * (i + 1) / div - 1, 2.0 * (- j - x) / div + 1)),
                    ..r1.Select(x => f(2.0 * (i + 1 - x) / div - 1, 2.0 * (- j - 1) / div + 1 ))
                ];
            }
            else
                // area = [.. ValueEnumerable.Range(0, areaStep).Select(n => 2.0 * Math.PI * n / areaStep).Select(Θ => f(Math.Sin(Θ), Math.Cos(Θ)))]; // 260723Cl 変更前: 円周
                // area = [.. ValueEnumerable.Range(0, areaStep).Select(n => 4.0 * n / areaStep).Select(t => { var (x, y) = RectPerimeter(t); return f(x, y); })]; // 260723Cl 変更: 矩形周 // 261111Cl 変更前
                area = [.. Enumerable.Range(0, areaStep).Select(n => 4.0 * n / areaStep).Select(t => { var (x, y) = RectPerimeter(t); return f(x, y); })]; // 260723Cl 変更: 矩形周 // 261111Cl 変更: ZLinq を外したので標準 LINQ

            var bse2 = BSEs.AsParallel().Where(e =>
            Geometry.InsidePolygonalArea(area, e.Position)).ToArray();
            #endregion

            var count = bse2.Length;
            // 260723Cl 追加: 矩形化・DetX 移動で検出器 (セル) 内の BSE が 0 件になり得る (旧: 0 除算と depths.Max() で例外)
            if (count == 0)
            {
                graphControlEnergyProfile.ClearProfile();
                graphControlDepthProfile.ClearProfile();
                return;
            }
            //エネルギー分布を描画 ここから
            //if(false)
            {
                double step = 0.25, lower = 0, upper = energy - EnergyThreshold;//kev単位
                int nBuckets = (int)((upper - lower) / step);
                var histogram = new MathNet.Numerics.Statistics.Histogram(bse2.Select(e => energy - e.Energy), nBuckets, lower, lower + nBuckets * step);
                var pts = new List<PointD>();
                for (int n = 0; n < histogram.BucketCount; n++)
                    pts.Add(new PointD((histogram[n].UpperBound + histogram[n].LowerBound) / 2, (double)histogram[n].Count / count));
                //pts.Add(new PointD(energy*1000 + step / 2, 0));
                graphControlEnergyProfile.ClearProfile();
                graphControlEnergyProfile.Profile = new Profile(pts);
                graphControlEnergyProfile.MaximalX = upper;
                graphControlEnergyProfile.UpperX = upper * 0.5;
                graphControlEnergyProfile.Draw();
            }
            //エネルギー分布を描画 ここまで

            //最大深さ分布　ここから
            {
                // var depths = bse2.Select(e => e.HasLastInelasticEvent ? e.LastInelasticDepth : e.Depth); // (260401Ch) MasterPattern 重み付けと同じく、可能なら最後の非弾性散乱深さを深さ分布に使う // 260919Cl 変更前
                var depths = bse2.Select(e => GetMonteCarloSourceDepth(e)).ToArray(); // 260919Cl 変更: MasterPattern 重み付けと同じ深さモードを深さ分布にも使う (/simplify2: Max と Histogram で 2 回列挙しない)
                double step = 1, lower = 0, upper = depths.Max();//nm単位
                int nBuckets = (int)((upper - lower) / step + 1);
                var histogram = new MathNet.Numerics.Statistics.Histogram(depths, nBuckets, lower, lower + nBuckets * step);
                var pts = new List<PointD>();
                for (int n = 0; n < histogram.BucketCount; n++)
                    pts.Add(new PointD((histogram[n].UpperBound + histogram[n].LowerBound) / 2, (double)histogram[n].Count / count));
                graphControlDepthProfile.ClearProfile();
                graphControlDepthProfile.Profile = new Profile(pts);
                graphControlDepthProfile.UpperX = upper * 0.5;
                graphControlDepthProfile.Draw();
            }
        }

    }
    #endregion

    #region 入力パラメータ関連
    private void NumericBoxThicknessStart_ValueChanged(object sender, EventArgs e)
    {
        if (!settingDepthGridBoxes) mcDepthGrid = null; //260921Cl 追加 (深さ写像 A2): ユーザーが開始・終了・刻みを手で変えたら MC の不等間隔格子をやめて等間隔に戻す
        // trackBarOutputThickness.Maximum = ThicknessArray.Length - 1; // 261105Cl 変更前
        // 261105Cl 変更 (監査 #25・F11): 開始 > 終了 の途中状態では格子が空になり Maximum = −1 → 直後の Value = 0 が例外だった。
        //   出力スライスの選択は今の MasterPattern の格子 (無ければ欄の格子) に合わせる (欄は次の構築の条件で、表示中の MasterPattern とは別物)
        trackBarOutputThickness.Maximum = Math.Max(0, (MasterPattern?.Depths ?? ThicknessArray).Length - 1);
        trackBarOutputThickness.Value = 0;
    }

    private void NumericBoxEnergyStart_ValueChanged(object sender, EventArgs e)
    {
        // trackBarOutputEnergy.Maximum = EnergyArray.Length - 1; // 261105Cl 変更前
        // 261105Cl 変更 (監査 #25): 低 kV の初回の構築では、MC が開始 (例 10 keV) を先に書き、終了が既定の 15 keV のままの瞬間に格子が空 → Maximum = −1 →
        //   Value = 0 で ArgumentOutOfRangeException (構築が必ず落ちた)。どの順で書いても途中で空になりうるので 0 未満にしない。格子は Thickness と同じく MasterPattern を優先
        trackBarOutputEnergy.Maximum = Math.Max(0, (MasterPattern?.Energies ?? EnergyArray).Length - 1);
        trackBarOutputEnergy.Value = 0;
    }

    /// <summary>261105Cl 追加 (監査 F5・作者決定): 「範囲を MC から自動」の切り替え。ON の間は MC が Energy・Depth の範囲欄を書き換えるので、
    /// 手で入れても上書きされないように欄を読み取り専用にする (値は読める)。OFF にすると欄を編集でき、構築はその範囲で行う</summary>
    private void checkBoxRangesFromMonteCarlo_CheckedChanged(object sender, EventArgs e)
    {
        foreach (var box in new[] { numericBoxEnergyStart, numericBoxEnergyEnd, numericBoxEnergyStep, numericBoxThicknessStart, numericBoxThicknessEnd, numericBoxThicknessStep })
            box.ReadOnly = RangesFromMonteCarlo;
    }

    #endregion

    private bool skipProgressChangedEvent = false;


    #region 画像出力パラメータのイベント

    private void TrackBarOutputThickness_Scroll(object sender, EventArgs e)
    {
        //numericBoxDepth.Value = ThicknessArray[trackBarOutputThickness.Value]; //260921Cl 変更前
        //260921Cl 変更 (深さ写像 A2): 表示している深さはマスターパターンが実際に持っている格子の値にする (格子は不等間隔になりうる)
        var shownDepths = MasterPattern?.Depths is { Length: > 0 } mpDepths && trackBarOutputThickness.Value < mpDepths.Length ? mpDepths : ThicknessArray;
        if ((uint)trackBarOutputThickness.Value < (uint)shownDepths.Length) numericBoxDepth.Value = shownDepths[trackBarOutputThickness.Value];
        if (mcDistribution == null && MasterPattern != null) InvalidateIndexingResults(); //260725Ch: 単一スライス fallback が存在するときだけ失効
        Draw();
    }
    private void trackBarOutputEnergy_ValueChanged(object sender, EventArgs e)
    {
        // numericBoxEnergy.Value = EnergyArray[trackBarOutputEnergy.Value]; // 261105Cl 変更前
        // 261105Cl 変更 (監査 F11・#25): 描いているのは MasterPattern.Energies[添字] (DrawEBSDCore) なので、表示もその値にする (深さの TrackBarOutputThickness_Scroll と同じ)。
        //   以前は欄の格子 (EnergyArray) の値で、構築後に Calc BSE や欄の手入力で格子が変わると描いているスライスと違う値を出し、格子が空なら IndexOutOfRange だった
        var shownEnergies = MasterPattern?.Energies is { Length: > 0 } mpEnergies ? mpEnergies : EnergyArray;
        if ((uint)trackBarOutputEnergy.Value < (uint)shownEnergies.Length) numericBoxEnergy.Value = shownEnergies[trackBarOutputEnergy.Value];
        if (mcDistribution == null && MasterPattern != null) InvalidateIndexingResults(); //260725Ch: Radon-only時に無関係な候補を消さない
        Draw();
    }
    // private void trackBarIntensityBrightnessMax_ValueChanged(object sender, EventArgs e) => Draw(); // 260920Cl 変更前: トラックバー廃止で名前が実態と合わなくなったため改名
    /// <summary>260920Cl 改名・統合: 表示設定 (Polarity / Color / 背景平坦化) の変更で描き直す。旧 trackBarIntensityBrightnessMax_ValueChanged と FlattenBackground_Changed</summary>
    private void DisplaySetting_Changed(object sender, EventArgs e) => Draw();

    /// <summary>260920Cl 追加: シミュレーションパターンの明るさ (Min/Max、%) と Contrast の変更</summary>
    private bool TrackBarAdvancedBrightness_ValueChanged(object sender, double value) { if (skipViewEvent) return false; Draw(); return true; } // 260920Cl: 一致ボタンが 3 本まとめて動かすときは 1 回だけ描く


    #endregion

    // 260520Cl 改名: buttonSaveImage → buttonCopyImage (実体はクリップボードへコピー。Text="Copy"・兄弟の buttonCopyEnergyProfile と命名統一)
    // ⚠ 260811Cl 注記: その buttonSaveImage という名前を、今度は**本物のファイル保存ボタン**として再導入した (別コントロール)。
    //    上の履歴だけ読むと「Save は Copy に改名されて存在しない」と誤読するので併記しておく
    // 260725Cl 変更: コピー範囲 (Current view / Detector) と Match detector resolution オプションに対応
    private void buttonCopyImage_Click(object sender, EventArgs e)
    {
        //if (Pbmp != null)
        //    Clipboard.SetDataObject(Pbmp.GetImage()); // 260725Cl 変更前: パターン計算ラスターをそのままコピー (範囲・解像度の指定不可)
        //260812Cl 変更: 範囲・解像度の決定と描画を EmitPattern へ集約 (Save と逐語的に重複していた。/simplify 指摘)
        EmitPattern(filename: "", emf: radioButtonCopyEmf.Checked, format: null);
    }

    /// <summary><see cref="EmitPattern"/> の前半 (出力範囲と解像度の決定) を切り出したもの。260812Cl 追加
    /// <para>Copy と Save に逐語的な複製があり「片方だけ直すと図と数値がずれる」状態だったのを集約した。</para></summary>
    /// <returns>幅・高さが正なら true。ゼロ以下 (未初期化・極端な縮小) なら false で、呼び出し側は何もしない</returns>
    private bool TryGetExportGeometry(out PointD center, out int w, out int h, out double resolution)
    {
        // 出力解像度 (mm/px): Match detector resolution 時は検出器ピクセルと 1:1
        resolution = checkBoxMatchDetectorResolution.Checked ? DetPixelSize : Resolution;
        if (radioButtonDetector.Checked)
        {
            //検出器エリアのみ (Match 時は DetPixelWidth × DetPixelHeight に一致)
            center = DetectorCenterView;
            w = (int)Math.Round(DetHalfWidth * 2 / resolution);
            h = (int)Math.Round(DetHalfHeight * 2 / resolution);
        }
        else //radioButtonCopyCurrent: graphicsBox が表示している範囲
        {
            center = ViewCenter;
            w = (int)Math.Round(graphicsBox.ClientSize.Width * Resolution / resolution);
            h = (int)Math.Round(graphicsBox.ClientSize.Height * Resolution / resolution);
        }
        if (w <= 0 || h <= 0) return false;

        //極端なズームアウト + Match 時の巨大ビットマップ保護: 最大辺 MaxExportPixel にクランプ (mm 範囲は維持し解像度を粗くする)
        if (Math.Max(w, h) > MaxExportPixel)
        {
            var scale = (double)MaxExportPixel / Math.Max(w, h);
            resolution /= scale;
            w = Math.Max(1, (int)(w * scale));
            h = Math.Max(1, (int)(h * scale));
        }
        return true;
    }

    /// <summary>出力画像の最大辺 [px]。260812Cl: Copy 側 maxCopyPixel と Save 側 maxSavePixel に割れていたのを 1 本化</summary>
    private const int MaxExportPixel = 4096;

    /// <summary>パターン + オーバーレイを 1 枚出力する。260812Cl 追加 (Copy と Save の共通実体)。
    /// <para><paramref name="filename"/> が空ならクリップボードへ、そうでなければファイルへ。
    /// この「空ならクリップボード」は <see cref="ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile"/> の規約に合わせてある。</para></summary>
    /// <param name="filename">出力先。空文字ならクリップボード</param>
    /// <param name="emf">true なら拡張メタファイル (オーバーレイをベクトルのまま保持)。filename が .svg・.pdf なら、その記録を SVG・PDF に変換して書く (261219Cl 追記)</param>
    /// <param name="format">ビットマップ形式で**ファイルへ**書くときの形式。クリップボード出力時 (filename が空) と emf 時は使わない</param>
    /// <returns>出力できたら true。⚠ 呼び出し側はこれを見てから「保存しました」と表示すること
    /// (視野が潰れている・メタファイル生成に失敗した場合、1 バイトも書かずに false で戻る)。260812Cl 追加</returns>
    private bool EmitPattern(string filename, bool emf, ImageFormat format)
    {
        if (!TryGetExportGeometry(out var center, out int w, out int h, out var resolution)) return false;

        if (emf)
            //拡張メタファイル: 菊池線・指数ラベル等のオーバーレイをベクトルのまま保持 (パターン画像のみラスター埋め込み)
            return ClipboardMetafileHelper.SaveOrCopyDrawingAsEnhMetafile(Handle, g =>
            {
                g.SetClip(new Rectangle(0, 0, w, h)); //メタファイルは画面やビットマップと違い自然な境界クリップが無いため明示 (Transform 設定前=デバイス座標)
                // RenderViewTo(g, new Size(w, h), center, resolution); // 260725Cl 変更前
                RenderViewTo(g, new Size(w, h), center, resolution, suppressDetectorOutline: radioButtonDetector.Checked); //260725Cl 変更: Detector 範囲は外枠を含めない
            }, filename);

        //ビットマップ形式
        using var bmp = new Bitmap(w, h);
        using (var g = Graphics.FromImage(bmp))
            // RenderViewTo(g, new Size(w, h), center, resolution); // 260725Cl 変更前
            RenderViewTo(g, new Size(w, h), center, resolution, suppressDetectorOutline: radioButtonDetector.Checked); //260725Cl 変更: Detector 範囲は外枠を含めない
        if (filename.Length == 0)
            Clipboard.SetDataObject(bmp, true); //copy=true: bmp は直後に Dispose するため実体コピーで渡す
        else
            bmp.Save(filename, format);
        return true;
    }

    // 260811Cl 追加: Copy と同じ範囲・解像度・形式の指定でファイルへ保存する。
    // Copy はクリップボード経由なので、貼り先のアプリに劣化・書式変換を任せることになり、
    // 「同じ条件で撮った 2 枚を数値で比べる」用途 (改修前後の回帰) に使えなかった。
    // 画像 3 形式に加えて **パターンの生の値 (csv)** を出せるようにしてある。図は「変わったか」しか言わないが、
    // csv は「どこがどれだけ変わったか」を言う。csv だけは画面サイズに依らないよう検出器ピクセル格子で吐く。
    private void buttonSaveImage_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            //Filter = "PNG image (*.png)|*.png|TIFF image (*.tif)|*.tif|Enhanced metafile (*.emf)|*.emf|Pattern values (*.csv)|*.csv", // 261219Cl 変更前
            //Filter = "PNG image (*.png)|*.png|TIFF image (*.tif)|*.tif|Enhanced metafile (*.emf)|*.emf|SVG image (*.svg)|*.svg|Pattern values (*.csv)|*.csv", // 261219Cl 変更: SVG を足す (ExportKind の並びと同じ順) // 261219Cl 変更前 (PDF を足す前)
            Filter = "PNG image (*.png)|*.png|TIFF image (*.tif)|*.tif|Enhanced metafile (*.emf)|*.emf|SVG image (*.svg)|*.svg|PDF document (*.pdf)|*.pdf|Pattern values (*.csv)|*.csv", // 261219Cl 変更: SVG・PDF を足す (ExportKind の並びと同じ順)
            FilterIndex = radioButtonCopyEmf.Checked ? 3 : 1,
            AddExtension = true,
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        //拡張子を自分で打った場合はそちらを優先する (FilterIndex はコンボの選択のままなので、
        //"foo.csv" と打って PNG フィルタのままだと画像を csv という名前で書いてしまう)
        //260812Cl 変更: 1 始まりの生 index を持ち回すのをやめ、ここで一度だけ ExportKind へ写す (/simplify 指摘)
        var kind = Path.GetExtension(dlg.FileName).ToLowerInvariant() switch
        {
            ".png" => ExportKind.Png,
            ".tif" or ".tiff" => ExportKind.Tiff,
            ".emf" => ExportKind.Emf,
            ".svg" => ExportKind.Svg, // 261219Cl 追加
            ".pdf" => ExportKind.Pdf, // 261219Cl 追加
            ".csv" => ExportKind.Csv,
            _ => (ExportKind)(dlg.FilterIndex - 1),//SaveFileDialog の FilterIndex は 1 始まり。Filter の並びと ExportKind の順を揃えてある
        };
        SavePatternTo(dlg.FileName, kind);
    }

    /// <summary>Save の出力種別。<c>buttonSaveImage_Click</c> の Filter の並びと同じ順にしておくこと。260812Cl 追加</summary>
    // private enum ExportKind { Png, Tiff, Emf, Csv } // 260919Cl 変更前
    //internal enum ExportKind { Png, Tiff, Emf, Csv } // 260919Cl 変更: 外部ハーネス (InternalsVisibleTo) から使えるよう internal // 261219Cl 変更前
    //internal enum ExportKind { Png, Tiff, Emf, Svg, Csv } // 261219Cl 変更: Svg を足す (Filter の並びに合わせて Emf の次。外部ハーネスは名前で使っている) // 261219Cl 変更前 (PDF を足す前)
    internal enum ExportKind { Png, Tiff, Emf, Svg, Pdf, Csv } // 261219Cl 変更: Svg・Pdf を足す (Filter の並びに合わせて Emf の次。外部ハーネスは名前で使っている)

    /// <summary>パターンを filename へ書き出す。260811Cl 追加</summary>
    // private void SavePatternTo(string filename, ExportKind kind) // 260919Cl 変更前 (private)
    internal void SavePatternTo(string filename, ExportKind kind) // 260919Cl 変更: 外部ハーネス (源深さモード比較、InternalsVisibleTo) から呼べるよう internal
    {
        try
        {
            if (kind == ExportKind.Csv) { SavePatternValuesAsCsv(filename); return; }
            // 261219Cl 追加: SVG・PDF は EMF と同じ記録を変換して書く。変換するかどうかはファイル名 (.svg・.pdf) で決まるので、
            //  ほかの拡張子のまま SVG・PDF を選んだときは .svg・.pdf を足す (足さないと EMF の中身が書かれる)
            //if (kind == ExportKind.Svg && !filename.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) // 261219Cl 変更前 (2 行、PDF を足す前)
            //    filename += ".svg";
            var vectorExt = kind switch { ExportKind.Svg => ".svg", ExportKind.Pdf => ".pdf", _ => null }; // 261219Cl 変更: PDF も同じ
            if (vectorExt != null && !filename.EndsWith(vectorExt, StringComparison.OrdinalIgnoreCase))
                filename += vectorExt;

            //260907Cl 追加 (作者指示): 「検出器」範囲 + 「動力学EBSD」表示 + 「実測画像」非表示 のときの tif は、
            //「補助図形」の状態に関わらずパターンだけを 16bit グレースケールで書き出す。
            //従来はこの条件でも EmitPattern (GDI+ の 32bppArgb Bitmap → 8bit 相当の階調) を通していたため、
            //階調が 256 段に丸められ、微小な強度差 (占有率・温度因子の効果は 0.1% 級) が保存段階で失われていた。
            if (kind == ExportKind.Tiff && IsDynamicalPatternOnlyDetectorView)
            {
                var gray16 = SaveDynamicalPatternAsGray16Tiff(filename);
                if (gray16.Saved)
                {
                    toolStripStatusLabelSummary.Text = "Pattern saved (16-bit grayscale TIFF)";
                    toolStripStatusLabelDetail.Text = $"{filename} — {gray16.Width} x {gray16.Height}, 0-65535 linearly mapped from [{gray16.Min:g6}, {gray16.Max:g6}]";
                }
                else
                {
                    toolStripStatusLabelSummary.Text = "Save failed";
                    toolStripStatusLabelDetail.Text = "Nothing was written (no pattern has been calculated, or the view is empty)";
                }
                return;
            }

            //範囲・解像度・描画は Copy と同一実体 (EmitPattern)。片方だけ直して図と数値がずれることが起きない
            //260812Cl: 戻り値を見るようにした。以前は 1 バイトも書けていなくても "Pattern saved" と出していた
            //if (EmitPattern(filename, kind == ExportKind.Emf, // 261219Cl 変更前
            //if (EmitPattern(filename, kind is ExportKind.Emf or ExportKind.Svg, // 261219Cl 変更: SVG もメタファイルの経路 (菊池線・指数などはベクトルのまま) // 261219Cl 変更前 (PDF を足す前)
            if (EmitPattern(filename, kind is ExportKind.Emf or ExportKind.Svg or ExportKind.Pdf, // 261219Cl 変更: SVG・PDF もメタファイルの経路 (菊池線・指数などはベクトルのまま)
                kind == ExportKind.Tiff ? ImageFormat.Tiff : ImageFormat.Png))
            {
                toolStripStatusLabelSummary.Text = "Pattern saved";
                toolStripStatusLabelDetail.Text = filename;
            }
            else
            {
                toolStripStatusLabelSummary.Text = "Save failed";
                toolStripStatusLabelDetail.Text = "Nothing was written (the view is empty, or the metafile could not be created)";
            }
        }
        catch (Exception ex) //保存先が書けない (読み取り専用・パス長・排他) 場合にアプリを落とさない
        {
            toolStripStatusLabelSummary.Text = "Save failed";
            toolStripStatusLabelDetail.Text = ex.Message;
        }
    }

    /// <summary>
    /// 260907Cl 追加 (作者指示): 16bit グレースケール TIFF で書き出す条件かどうか。
    /// 「検出器」範囲 + 「動力学EBSD」表示 + 「実測画像」非表示 のとき true。「補助図形」の状態は問わない
    /// (この経路ではオーバーレイを一切描かず、パターンの値だけを出す)。
    /// </summary>
    private bool IsDynamicalPatternOnlyDetectorView
        // => radioButtonDetector.Checked && checkBoxShowDyanmicalEBSD.Checked && !checkBoxShowExperimentalImage.Checked; // 261105Cl 変更前
        // 261105Cl 変更 (監査 F7): 「実測画像」のチェックは既定 ON なので、画像を読み込んでいない (= 何も重ねて描いていない) ときも 8bit 相当の経路へ回っていた。
        //   実測画像を描く条件 (DrawOverlays: Checked && expImage != null) と同じく、画像があって表示しているときだけ 16bit の経路から外す
        => radioButtonDetector.Checked && checkBoxShowDyanmicalEBSD.Checked && !(checkBoxShowExperimentalImage.Checked && expPbmp != null);

    /// <summary>
    /// 260907Cl 追加 (作者指示): 動力学 EBSD パターンを 16bit グレースケール TIFF で書き出す。
    /// <para>出力範囲・解像度は他の形式 (png/emf) と同じ <see cref="TryGetExportGeometry"/> に従うが、
    /// 画像は GDI+ の Bitmap を経由せず <see cref="Crystallography.Tiff.Writer"/> へ直接渡すため 8bit へ丸められない。
    /// 補助図形 (菊池線・指数・検出器枠) は描かない。</para>
    /// <para>⚠ 画素値は「パターンの最小値→0, 最大値→65535」の線形写像。生の強度そのものではないので、
    /// 絶対値が要るときは Save の csv (<see cref="SavePatternValuesAsCsv"/>) を使うこと。
    /// 使った min/max はステータス欄に出す。</para>
    /// <para>⚠ パターン本体のラスターは <see cref="MaxExportPixel"/> でクランプされる (270102Cl 変更: 旧 MaxPatternRasterSize)。
    /// 出力範囲がそれを超える場合、拡大した絵ではなく**実際に計算した解像度**で書き出す (補間で嵩増ししない)。</para>
    /// </summary>
    /// <returns>書き出せたか、および実際の画素数と写像に使った min/max</returns>
    private (bool Saved, int Width, int Height, double Min, double Max) SaveDynamicalPatternAsGray16Tiff(string filename)
    {
        if (MasterPattern == null) return (false, 0, 0, 0, 0);
        if (!TryGetExportGeometry(out var center, out int w, out int h, out var resolution)) return (false, 0, 0, 0, 0);

        //csv 出力と同じく、Copy 用の上書き機構で目的の視野・解像度で計算し直してから値を取る
        var originalPan = viewPan;
        renderCanvasOverride = new Size(w, h);
        renderResolutionOverride = resolution;
        viewPan = new PointD(center.X - DetectorCenterView.X, center.Y - DetectorCenterView.Y);
        int rasterW, rasterH;
        double[] values;
        try
        {
            DrawEBSD();
            (rasterW, rasterH) = PatternRasterSize;
            //260920Cl 変更 (/simplify2): 平坦化 ON のとき生値を書いていたが、ツールチップと docs 11 言語は
            //  「表示と PNG/TIFF 出力に効く。CSV だけ生値」と書いている。表示と同じ値 (Pbmp.SrcValuesGray) を書き出す。
            //  Pbmp は直前の DrawEBSD で同じ視野・解像度に更新済み。平坦化 OFF なら ebsdValues と同一
            //旧: values = (double[])ebsdValues.Clone();
            values = (double[])((checkBoxFlattenBackground.Checked && Pbmp?.SrcValuesGray is { } shown && shown.Length == ebsdValues.Length)
                ? shown : ebsdValues).Clone(); //復元時の再計算で上書きされるため控えを取る
        }
        finally
        {
            renderCanvasOverride = null;
            renderResolutionOverride = null;
            viewPan = originalPan;
            DrawEBSD(); //画面用のパターンを復元
            DrawOverlays();
        }
        int total = rasterW * rasterH;
        if (rasterW <= 0 || rasterH <= 0 || values.Length < total) return (false, 0, 0, 0, 0);

        double min = double.MaxValue, max = double.MinValue;
        for (int i = 0; i < total; i++)
            if (double.IsFinite(values[i]))
            {
                if (values[i] < min) min = values[i];
                if (values[i] > max) max = values[i];
            }
        if (min > max) return (false, 0, 0, 0, 0); //全画素が NaN / Inf

        //⚠ Tiff.Writer は sampleFormat=1 のとき「配列の最大値」で 8/16/32bit を決める (256 未満なら 8bit) ので、
        //  最大値を必ず 65535 にして 16bit を保証する。平坦な像 (max==min) は全面 65535 とする
        const double Max16 = 65535;
        var gray = new double[total];
        double scale = max > min ? Max16 / (max - min) : 0;
        for (int i = 0; i < total; i++)
            gray[i] = !double.IsFinite(values[i]) ? 0
                : max > min ? Math.Round((values[i] - min) * scale) : Max16;

        Tiff.Writer(filename, gray, 1, rasterW); //sampleFormat=1: 整数 (最大値 65535 なので 2 byte/pixel = 16bit グレー)
        return (true, rasterW, rasterH, min, max);
    }

    /// <summary>パターンの生の値 (DrawEBSDCore が作る ebsdValues) を csv で書き出す。260811Cl 追加
    /// <para>⚠ 画面のラスターは graphicsBox のサイズに従う (PatternRasterSize) ため、そのまま吐くと
    /// **ウィンドウの大きさで中身が変わる**。改修前後を突き合わせる用途では致命的なので、
    /// ここでは Copy 用の上書き機構 (renderCanvasOverride / renderResolutionOverride) を使って
    /// **検出器のピクセル格子** で計算し直してから吐き、終わったら画面用の状態へ戻す。</para></summary>
    private void SavePatternValuesAsCsv(string filename)
    {
        if (MasterPattern == null) { toolStripStatusLabelSummary.Text = "No pattern to save"; return; }

        //260812Cl 追加: この経路は DrawEBSD を 2 回 (検出器格子で計算 → 画面用に復元) 回したうえで
        //画素数ぶんの数値を文字列化するため、大きな検出器では数秒 UI が止まる。押した直後に何も出ないと
        //「効かなかった」と読めてしまうので、先に状態を出して描き切っておく
        toolStripStatusLabelSummary.Text = "Saving pattern values...";
        toolStripStatusLabelDetail.Text = filename;
        statusStripMain.Refresh();

        var originalPan = viewPan;
        renderCanvasOverride = new Size(DetPixelWidth, DetPixelHeight);
        renderResolutionOverride = DetPixelSize;
        viewPan = new PointD(0, 0); //検出器中心 = 視野中心
        int width, height;
        double[] values;
        try
        {
            DrawEBSD();
            (width, height) = PatternRasterSize;
            values = (double[])ebsdValues.Clone(); //復元時の再計算で上書きされるため控えを取る
        }
        finally
        {
            renderCanvasOverride = null;
            renderResolutionOverride = null;
            viewPan = originalPan;
            DrawEBSD();
            DrawOverlays();
        }
        //if (width <= 0 || height <= 0 || values.Length < width * height) return; // 270102Cl 変更前: "Saving..." の表示が残った
        if (width <= 0 || height <= 0 || values.Length < width * height) { toolStripStatusLabelSummary.Text = "No pattern to save"; return; } // 270102Cl 変更

        //⚠ 260812Cl: 数値はすべて InvariantCulture で書く。既定の CurrentCulture だと、小数点が `,` のロケール
        //  (独・仏・露・西・伊・葡 = 本アプリが対応している言語) で "0,0123" と書かれ、**区切りの `,` と衝突して
        //  csv が壊れる**。同ファイルの BSE ベンチ出力 (WriteElasticSamplerBenchmarkSummaryCsv。今はお蔵入り) も同じ理由で Invariant を明示している。(261230Cl 訂正)
        var inv = CultureInfo.InvariantCulture;
        // using var sw = new StreamWriter(filename);
        if (!XYFile.SaveReplacing(filename, fs => // 261220Ch
        {
            using var sw = new StreamWriter(fs);
            //after を同じ条件で撮れなければ比較にならないので、条件そのものを先頭に書き込む
            sw.WriteLine(FormattableString.Invariant($"# ReciPro EBSD pattern values, {DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
            sw.WriteLine($"# crystal = {FormMain?.Crystal?.Name}");
            sw.WriteLine(FormattableString.Invariant($"# raster = {width} x {height} (detector pixel grid), detector pixel size = {DetPixelSize} mm"));
            // sw.WriteLine(FormattableString.Invariant($"# voltage = {Voltage} kV, detector tilt = {DetTilt} deg, sample tilt = {SmpTilt} deg")); // 261105Cl 変更前
            sw.WriteLine(FormattableString.Invariant($"# voltage = {Voltage} kV, detector tilt = {DetectorTiltDegree} deg, sample tilt = {SampleTiltDegree} deg")); // 261105Cl 変更 (監査 F10): DetTilt・SmpTilt はラジアン (RadianValue) なのに "deg" と書いていた。欄の値 (度) を書く
            sw.WriteLine(FormattableString.Invariant($"# detector X/Y/Z = {DetX} / {DetY} / {DetZ} mm"));
            sw.WriteLine(FormattableString.Invariant($"# model = {masterPatternCombinationModel}, with BSE distribution = {checkBoxWithBSEDistribution.Checked && EnsureMcDistributionMatchesMasterPattern()}")); // 270102Cl 変更: 描画と同じ判定 (旧はチェックだけを見て、分布が無く 1 枚の断面で描いた値にも True と書いていた)
            sw.WriteLine(FormattableString.Invariant($"# energy index = {trackBarOutputEnergy.Value}, depth index = {trackBarOutputThickness.Value}"));
            // var (min, max) = values.MinMax(); // 261111Cl 変更前
            var (min, max) = values.MinMaxIgnoreNaN(); // 261111Cl 変更: NaN を除いた最小・最大 (作者判断。SimdLinq を外したため)
            sw.WriteLine(FormattableString.Invariant($"# min = {min:r}, max = {max:r}"));
            var row = new string[width]; //260812Cl: 行ごとに確保していたのをループ外へ (検出器が大きいと画素数ぶんの割り当てになる)
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    row[x] = values[y * width + x].ToString("r", inv); //"r": 往復可能 = 前後差分が丸めで潰れない
                sw.WriteLine(string.Join(",", row));
            }
        })) throw new IOException($"Could not save {filename}.");
        toolStripStatusLabelSummary.Text = "Pattern values saved";
        toolStripStatusLabelDetail.Text = $"{filename} ({width} x {height})";
    }

    // 260725Cl 追加: MasterPattern 2D / 3D プレビューのクリップボードコピー。
    // Designer にボタン (buttonMasterPattern2DCopy / 3DCopy) とツールチップ文案は元からあったが Click ハンドラが未配線で、
    // 画面に見えているのに押しても無反応だった (Copy ボタンをコピーして作った際の配線漏れ)。
    private void buttonMasterPattern2DCopy_Click(object sender, EventArgs e)
    {
        if (masterPattern2DBitmap == null) return;
        //GetImage() は PseudoBitmap 内部キャッシュの借用参照なので Dispose せず、copy=true で実体をクリップボードへ渡す
        //Clipboard.SetDataObject(masterPattern2DBitmap.GetImage(), true); //260923Cl 変更前
        //260923Cl 変更: 表示中の masterPattern2DBitmap で等倍の GetImage() を呼ぶと、内部キャッシュ destBmp が表示サイズから等倍へ作り直されて旧キャッシュが Dispose される。
        //  2D 表示の pictureBox.Image はその旧キャッシュを指したままなので、コピー直後の再描画 (マウス移動など) で
        //  PictureBox.OnPaint が ArgumentException ("Parameter is not valid.") を投げてアプリが落ちていた (作者実機で再現)。
        //  表示中のものとは別の PseudoBitmap (同じ強度配列・表示設定) で等倍画像を作り、表示側のキャッシュには触れない
        var src = masterPattern2DBitmap;
        using var copy = new PseudoBitmap(src.SrcValuesGray, src.Width)
        {
            MinValue = src.MinValue,
            MaxValue = src.MaxValue,
            GrayScale = src.GrayScale,
            IsNegative = src.IsNegative,
            ColorScale = src.ColorScale,
        };
        Clipboard.SetDataObject(copy.GetImage(), true); //copy=true で実体をクリップボードへ渡すので、直後に copy を Dispose してよい
        toolStripStatusLabelSummary.Text = "MasterPattern 2D copied to the clipboard";
    }

    private void buttonMasterPattern3DCopy_Click(object sender, EventArgs e)
    {
        try
        {
            //GL の back buffer へ描き直してから ReadPixels する (OpenGL 無効時・サイズ 0 では null が返る)
            using var bmp = glControlMasterPattern3D?.GenerateBitmap(renderBeforeRead: true);
            if (bmp == null) { toolStripStatusLabelSummary.Text = "MasterPattern 3D copy failed (OpenGL unavailable)"; return; }
            Clipboard.SetDataObject(bmp, true); //copy=true: bmp は直後に Dispose するため実体コピーで渡す
            toolStripStatusLabelSummary.Text = "MasterPattern 3D copied to the clipboard";
        }
        catch (Exception ex) //GL バックエンド (ARM の GLOn12 等) での ReadPixels 失敗でアプリを落とさない
        {
            toolStripStatusLabelSummary.Text = "MasterPattern 3D copy failed";
            toolStripStatusLabelDetail.Text = ex.Message;
        }
    }

    /// <summary>指定した中心 (表示パターン座標 mm)・解像度 (mm/px)・キャンバス (px) でパターン+オーバーレイを g へオフスクリーン描画する。260725Cl 追加
    /// 画面用と同じ描画パイプライン (DrawEBSD/DrawOverlays) を CanvasSize/Resolution/viewPan の一時上書きで流用し、終了後に画面用の状態を復元する。
    /// Bitmap だけでなく Metafile の Graphics へも描けるよう、描画先生成は呼び出し側が担う (旧 RenderViewToBitmap を一般化)。
    /// 260725Cl 追記: 要求ビューが画面と完全一致するとき (既定の Current view + Match 解像度なし) は高速パスへ分岐し、
    /// 上書き・パターン再計算・復元をいずれも行わず、画面の patternBitmap を再利用して DrawOverlays だけで描く。</summary>
    //260725Cl シグネチャ変更 (suppressDetectorOutline 追加)。旧: private void RenderViewTo(Graphics g, Size canvas, PointD centerView, double resolution)
    private void RenderViewTo(Graphics g, Size canvas, PointD centerView, double resolution, bool suppressDetectorOutline = false)
    {
        //260725Cl 追加 (/simplify): 要求ビューが画面と完全一致するとき (既定の Current view + Match 解像度なし) は
        //上書きも再計算も不要 — 画面の patternBitmap をそのまま使って g へ描くだけで同じ絵になる。
        //これで最頻ケースの重いパターン再計算 2 回 (往路+復路) がゼロになる
        //(canvas/resolution/center は Current view かつ Match 未チェックのとき画面の値がそのまま渡るので、比較は厳密一致で足りる)
        if (canvas == graphicsBox.ClientSize && resolution == Resolution
            && centerView.X == ViewCenter.X && centerView.Y == ViewCenter.Y
            //&& (patternBitmap != null || !checkBoxShowDyanmicalEBSD.Checked)) //パターンを描かない設定なら未計算でもよい // 270102Cl 変更前
            && (patternBitmap != null && Math.Max(canvas.Width, canvas.Height) <= MaxPatternRasterSize || !checkBoxShowDyanmicalEBSD.Checked)) // 270102Cl 変更: 画面用は長辺 2048 に縮めてあるので、それより大きい画面では計算し直す
        {
            //DrawOverlays(g, -1, -1, suppressDetectorOutline); // 261231Cl 変更前
            DrawOverlays(g, suppressDetectorOutline); // 261231Cl 変更
            return;
        }

        var originalPan = viewPan;
        renderCanvasOverride = canvas;
        renderResolutionOverride = resolution;
        viewPan = new PointD(centerView.X - DetectorCenterView.X, centerView.Y - DetectorCenterView.Y);
        try
        {
            DrawEBSD(); //対象視野・解像度でパターンを再計算 (Pbmp/patternBitmap を一時的に上書き)
            //DrawOverlays(g, -1, -1, suppressDetectorOutline); //260725Cl: 外枠抑止はフィールドでなく引数で渡す // 261231Cl 変更前
            DrawOverlays(g, suppressDetectorOutline); // 261231Cl 変更
        }
        finally
        {
            renderCanvasOverride = null;
            renderResolutionOverride = null;
            viewPan = originalPan;
            DrawEBSD(); //画面用のパターン (Pbmp/patternBitmap/patternBitmapRect) を復元
            DrawOverlays();
        }
    }


    #region グラフをコピー
    // 261105Cl 廃止 (監査 F23・作者決定): 下の 2 つはどのボタンにもつながっていない孤立ハンドラだった (コピーのボタンが無い)。
    //   ΔE・深さのグラフ (GraphControl) はダブルクリックで同じ内容 (x と y をタブ区切りのテキスト) をクリップボードへコピーするので、
    //   ボタンは足さず、ダブルクリックでコピーできることをグラフの見出し (labelBseDeltaE・labelBseDepth) のツールチップに書いた
    //private void buttonCopyEnergyProfile_Click(object sender, EventArgs e)
    //{
    //    if (graphControlEnergyProfile.Profile == null) return;
    //
    //    var pt = graphControlEnergyProfile.Profile.Pt;
    //    var sb = new StringBuilder();
    //    for (int i = 0; i < pt.Count; i++)
    //        sb.AppendLine(pt[i].X + "\t" + pt[i].Y);
    //
    //    Clipboard.SetDataObject(sb.ToString());
    //}
    //
    //private void buttonDepthProfile_Click(object sender, EventArgs e)
    //{
    //    if (graphControlDepthProfile.Profile == null) return;
    //
    //    var pt = graphControlDepthProfile.Profile.Pt;
    //    var sb = new StringBuilder();
    //    for (int i = 0; i < pt.Count; i++)
    //        sb.AppendLine(pt[i].X + "\t" + pt[i].Y);
    //
    //    Clipboard.SetDataObject(sb.ToString());
    //}
    #endregion

    #region MasterPattern
    private void DetachMasterPatternBuildEvents()
    {
        masterPatternEbsd.MasterPatternProgressChanged -= MasterPattern_EBSD_ProgressChanged;
        masterPatternEbsd.MasterPatternCompleted -= MasterPattern_EBSD_Completed;
    }

    /// <summary>
    /// 261221Ch 変更: Calc BSE は再抽選、構築は輸送条件が合えば直近の電子を再利用する。
    /// 今回の検出器で範囲を再評価し、自動指定時だけ欄を更新する。分布は今回使う格子で当てはめる。
    /// (260921Cl: ビンは検出器 8×8 から射出半球の Lambert 等積ディスク 18×18 へ)
    /// </summary>
    // private async Task<bool> RunMonteCarloAndSetRangesAsync(...) // 260406Cl 旧シグネチャ: CancellationToken なし
    // private async Task<bool> RunMonteCarloAndSetRangesAsync( // 261221Ch 変更前
        // string statusPrefix = "MasterPattern", // 261221Ch 変更前
        // string progressInfoText = "Preparing MasterPattern by Monte Carlo...", // 261221Ch 変更前
        // string completedInfoText = "Monte Carlo finished. Starting MasterPattern build...", // 261221Ch 変更前
        // string noResultInfoText = "MasterPattern build was aborted because Monte Carlo returned no usable BSEs.", // 261221Ch 変更前
        // System.Threading.CancellationToken cancellationToken = default) // 260406Cl CancellationToken 追加 // 261221Ch 変更前
    // 261221Ch 変更: マスター構築だけ直近の標本を照合。MC 単独は必ず再抽選、読込時はファイルの証明がなければ再計算。
    private async Task<bool> RunMonteCarloAndSetRangesAsync(
        string statusPrefix = "MasterPattern",
        string progressInfoText = "Preparing MasterPattern by Monte Carlo...",
        string completedInfoText = "Monte Carlo finished. Starting MasterPattern build...",
        string noResultInfoText = "MasterPattern build was aborted because Monte Carlo returned no usable BSEs.",
        System.Threading.CancellationToken cancellationToken = default, bool reusePrevious = false)
    {
        var cry = FormMain.Crystal;
        // cry.GetFormulaAndDensity(); // 261212Cl 変更前: 元の結晶の組成・密度を計算し直していた (写しを作るときに計算される)
        // var fingerprint = MasterPatternFile.CrystalFingerprint(cry); // 261212Cl 追加 (codex2 査読): 開始時の結晶の中身 (完了時に、同じ結晶が書き換えられていないかを見る) // 261221Ch 変更前
        var mcCrystal = new Crystal(cry); // 261212Cl 追加 (作者の決定 12-09 Q3): MC に渡す原子は写し。B 未設定の席はマスターパターンの構築と同じ 0.5 Å² にする (MC はコヒーレンスを失う深さに B を使う)
        var assumedB = mcCrystal.FillMissingB();
        // 260612Cl z(平均原子番号)/a(平均原子量)/valenceElectronCount は MonteCarlo.GetMeanAtomicParameters (Multiplicity×Occ 加重) に集約。
        // 旧: sum1/sum2/sum3 + EstimateAverageValenceElectronCount を直書きし、Multiplicity のみで Occ 抜け (部分占有・固溶体で実組成とずれた)。
        //var sum1 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity * a.AtomicNumber);
        //var sum2 = cry.Atoms.Sum(a => AtomStatic.AtomicWeight(a.AtomicNumber) * a.Multiplicity);
        //var sum3 = cry.Atoms.Sum(a => a.Multiplicity);
        //double z = sum1 / sum2, a = sum2 / sum3;
        //var valenceElectronCount = MonteCarlo.EstimateAverageValenceElectronCount(
        //    cry.Atoms.Select(atom => (atom.AtomicNumber, AtomStatic.AtomicWeight(atom.AtomicNumber) * atom.Multiplicity))); // (260331Ch)
        // var (z, a, valenceElectronCount, meanJEv) = MonteCarlo.GetMeanAtomicParameters(mcCrystal.Atoms);//260612Cl // 261212Cl: cry → mcCrystal (次の rho も) // 261221Ch 変更前
        var inputs = CaptureEbsdInputs(mcCrystal); // 261221Ch 追加
        var previous = reusePrevious ? lastSample : null;
        reusedMonteCarlo = false;
        //260921Cl 変更: 重み付けの不整合を修正し J (Bragg 則) を受け取るようにした。旧シグネチャは 3 要素で J 無し
        // var (z, a, valenceElectronCount) = MonteCarlo.GetMeanAtomicParameters(cry.Atoms);
        // double rho = mcCrystal.Density; // 261221Ch 変更前
        // double energy = Voltage, ..., detectorR = DetR, ...; // 260723Cl 変更前: 円形検出器 (半径)
        // double energy = Voltage, sampleTilt = SmpTilt, detectorTilt = DetTilt, detectorX = DetX, detectorY = DetY, detectorZ = DetZ, detectorHalfW = DetHalfWidth, detectorHalfH = DetHalfHeight, energyThreshold = EnergyThreshold; // 260723Cl 変更: 矩形検出器 (半幅・半高) + 中心 X //260921Cl 変更前
        double energy = Voltage, sampleTilt = SmpTilt, energyThreshold = EnergyThreshold; //260921Cl (/simplify): MC 分布が検出器に依存しなくなり、検出器ローカルは未使用になった
        bool setRanges = RangesFromMonteCarlo; // 261105Cl 追加 (監査 F5): 範囲欄を MC の結果で書き換えるか (開始時の設定で決める。OFF なら手入力の範囲を残す)
        var loop = BackscatterMonteCarloLoopCount;
        // var sampleRotation = M3.CreateRotationX(sampleTilt); // 261221Ch 変更前
        // 261221Ch 追加: 手動の構築と既存マスターへの再抽選では、分布を使う軸で直接当てはめる。
        var fitEnergies = reusePrevious ? (setRanges ? null : EnergyArray) : MasterPattern?.Energies;
        var fitDepths = reusePrevious ? (setRanges ? null : ThicknessArray) : MasterPattern?.Depths;
        var monteCarloStopwatch = Stopwatch.StartNew();
        IProgress<(int Progress, string Message)> progress = new Progress<(int Progress, string Message)>(state =>
        {
            var progressValue = Math.Clamp(state.Progress, 0, 100);
            toolStripProgressBar.Value = progressValue;
            toolStripStatusLabelSummary.Text = $"{statusPrefix}: {state.Message}"; // (260401Ch) Calc BSE も同じ MC helper を共有する
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, progressValue / 100.0, "", monteCarloStopwatch.Elapsed, showRemaining: true);// 260520Cl SetProgress化
            // labelMasterPatternInfo.Text = $"{progressInfoText} {progressValue}%"; // (260401Ch) // 260406Cl 廃止: Label1の進捗%とLabel2のタスク名で代替
        });

        // 260406Cl: OperationCanceledException を捕捉して MC キャンセル時も安全に return false する
        try
        {
            progress.Report((0, "MonteCarlo"));
            double amorphousLayerNm = AmorphousLayerThicknessNm; // 260919Cl 追加: UI スレッドで読んでワーカーへ渡す
            double energyWeightDeadKeV = McEnergyWeightDeadKeV; // 260919Cl 追加: 同上 (蛍光体応答重み。OFF なら NaN)
            double energyFilterMinKeV = McEnergyFilterMinKeV; // 260922Cl 追加: 同上 (エネルギーフィルター。無しなら NaN)
            bool energyHistogram = EnergyHistogram; // 260925Cl 追加: 同上 (ビンごとのエネルギー分布を MC のヒストグラムで)
            var depthMode = monteCarloDistributionDepthMode; // (/simplify2) 同上: MC 実行中にコンボを触っても同一バッチ内でモードが混ざらない
            // 261220Ch: ワーカーがエネルギー格子を決める前に、ここで散乱模型も固定する。
            var absorption = depthMode == MonteCarloDistributionDepthMode.LastDecoherenceEventDepth
                ? BetheMethod.ForMonteCarloAbsorption(mcCrystal) : null;
            var physicalDetector = BuildDetectorGeometry(DetPixelWidth, DetPixelHeight); // 260921Cl 追加 (深さ写像 A2): 深さ格子の上限 T を「検出器に当たる電子の経路長」で決めるため (UI スレッドで読む)
            var result = await Task.Run(() =>
            {
                // var monte = new MonteCarlo(z, a, rho, energy, sampleTilt, energyThreshold, // 261221Ch 変更前
                    // elasticScatteringModel: MonteCarlo.ElasticScatteringModels.MottNistSampler2023, // 261221Ch 変更前
                    // inelasticScatteringModel: MonteCarlo.InelasticScatteringModels.DiscreteBulkDiimfpApproximation, // 261221Ch 変更前
                    // valenceElectronCount: valenceElectronCount, // 261221Ch 変更前
                    // atoms: cry.Atoms, // 261212Cl 変更前
                    // atoms: mcCrystal.Atoms, // 261212Cl 変更 // 261221Ch 変更前
                    // meanIonizationPotentialEv: meanJEv); // (260331Ch) // 260921Cl J を明示 // 261221Ch 変更前
                // var bses = EbsdBackscatterSimulator.Run(monte, loop, energyThreshold, sampleRotation, (completed, total) => //260726Cl: 本体は Crystallography/EBSD へ移設 // 261221Ch 変更前
                    // progress.Report(((int)Math.Round(90.0 * completed / total), "MonteCarlo")), cancellationToken); // (260327Ch) fitting 分を残して 90% まで使う // 260406Cl cancellationToken 追加 // 261221Ch 変更前
                // 261221Ch 変更: ヒット時も以下の範囲・分布は今回の検出器と軸で再計算する。
                var sample = EbsdElectronSample.Obtain(mcCrystal, energy, sampleTilt, energyThreshold, loop, previous,
                    (completed, total) => progress.Report(((int)Math.Round(90.0 * completed / total), "MonteCarlo")), cancellationToken);
                var bses = sample.Electrons;
                if (bses.Length == 0)
                    // return (Bses: bses, Distribution: (EbsdMonteCarloDistribution)null, Energies: [], Depths: [], // 261221Ch 変更前
                    return (Sample: sample, Distribution: (EbsdMonteCarloDistribution)null, Energies: [], Depths: [], // 261221Ch 変更
                        energyStart: 0.0, energyEnd: 0.0, energyStep: 0.0, depthStart: 0.0, depthEnd: 0.0, depthStep: 0.0);

                progress.Report((92, "Analyzing Monte Carlo ranges"));
                var bseRaw = bses.Select(e => (
                    // monteCarloDistributionDepthMode == MonteCarloDistributionDepthMode.LastInelasticEventDepth && e.HasLastInelasticEvent // 260919Cl 変更前
                    //     ? e.LastInelasticDepth
                    //     : e.Depth,
                    GetMonteCarloSourceDepth(e, depthMode), // 260919Cl 変更: 3 モード (inelastic / transport / decoherence) を 1 か所で解決
                        e.Vec, e.Energy)).ToArray(); // (260331Ch) P(z_last_inelastic, Ω_exit, E_exit) と P(z_last_event, Ω_exit, E_exit) を切替
                // var (energyLoss80, depth99) = EbsdMonteCarloDistribution.ComputeRangesFromMC(bseRaw, energy); // (260327Ch) 260919Cl 変更前
                var (energyLoss95, depth99) = EbsdMonteCarloDistribution.ComputeRangesFromMC(bseRaw, energy); // 260919Cl 変更: 損失 95 パーセンタイル・16 段
                //var grid = EbsdMonteCarloDistribution.ComputeGridFromRanges(energy, energyLoss95, depth99); // (260327Ch) 260919Cl energyLoss80 → energyLoss95 //260921Cl 変更前
                //260921Cl 変更 (深さ写像 A2): マスターパターンの深さ格子は出射方向の経路長なので、上限は垂直深さの 99 % 点 (depth99) ではなく、
                //  検出器に当たる電子の経路長 (d − a)/μ の 99.9 % 点にし、不等間隔 (浅い側が細かい) 40 点で切る
                double pathUpper = EbsdMonteCarloDistribution.ComputePathLengthUpperBound(bseRaw, sampleTilt, physicalDetector, amorphousLayerNm);
                var grid = EbsdMonteCarloDistribution.ComputeGridFromRanges(energy, energyLoss95, pathUpper);

                progress.Report((95, "Fitting Monte Carlo distribution"));
                var distribution = new EbsdMonteCarloDistribution(
                    bseRaw, energy,
                    // detectorTilt, detectorX, detectorY, detectorZ, detectorHalfW, detectorHalfH, // 260921Cl 変更前 (検出器ビニング)
                    sampleTilt, //260921Cl 変更 (作者指示): 射出半球をビニングするので試料傾斜を渡す (lab → 試料系の回転。格子は Lambert 等積ディスク)
                    // grid.energies, grid.depths); // 260919Cl 変更前
                    // grid.energies, grid.depths, amorphousLayerNm: amorphousLayerNm); // 260919Cl 変更前
                    //grid.energies, grid.depths, amorphousLayerNm: amorphousLayerNm, energyWeightDeadKeV: energyWeightDeadKeV); // 260919Cl 表面非晶質層 + エネルギー重み (試行) //260922Cl 変更前
                    //grid.energies, grid.depths, amorphousLayerNm: amorphousLayerNm, energyWeightDeadKeV: energyWeightDeadKeV,
                    //energyFilterMinKeV: energyFilterMinKeV); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加 //260923Cl 変更前
                    //grid.energies, grid.depths, amorphousLayerNm: amorphousLayerNm, energyWeightDeadKeV: energyWeightDeadKeV,
                    //energyFilterMinKeV: energyFilterMinKeV, absorptionLengthNm: McAbsorptionLengthNm(grid.energies, depthMode)); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加。260923Cl dec モードの二重計上の除去 //260925Cl 変更前
                    // grid.energies, grid.depths, amorphousLayerNm: amorphousLayerNm, energyWeightDeadKeV: energyWeightDeadKeV, // 261221Ch 変更前
                    // energyFilterMinKeV: energyFilterMinKeV, absorptionLengthNm: McAbsorptionLengthNm(grid.energies, depthMode, mcCrystal),
                    // energyFilterMinKeV: energyFilterMinKeV, absorptionLengthNm: absorption?.MeanAbsorptionLengthNm(grid.energies), // 261220Ch // 261221Ch 変更前
                    fitEnergies ?? grid.energies, fitDepths ?? grid.depths, amorphousLayerNm: amorphousLayerNm, energyWeightDeadKeV: energyWeightDeadKeV, // 261221Ch 変更
                    energyFilterMinKeV: energyFilterMinKeV, absorptionLengthNm: absorption?.MeanAbsorptionLengthNm(fitEnergies ?? grid.energies),
                    energyHistogram: energyHistogram); // 260919Cl 表面非晶質層 + エネルギー重み (試行)。260922Cl エネルギーフィルター追加。260923Cl dec モードの二重計上の除去。260925Cl エネルギー分布のヒストグラム
                // return (Bses: bses, Distribution: distribution, Energies: grid.energies, Depths: grid.depths, grid.energyStart, grid.energyEnd, grid.energyStep, grid.depthStart, grid.depthEnd, grid.depthStep); // 261221Ch 変更前
                return (Sample: sample, Distribution: distribution, Energies: grid.energies, Depths: grid.depths, grid.energyStart, grid.energyEnd, grid.energyStep, grid.depthStart, grid.depthEnd, grid.depthStep); // 261221Ch 変更
            }, cancellationToken); // 260406Cl cancellationToken を Task.Run にも渡す

            // 261105Cl 追加 (監査 N5): MC の間に結晶・加速電圧が替わっていたら結果を使わない (旧結晶の MC と新結晶の MasterPattern を混ぜない)。
            //   窓を開いていれば SetCrystal・電圧の変更で MC は止まるが、窓を閉じている間は SetCrystal が呼ばれないので最後まで走ってここへ来る
            // if (!ReferenceEquals(cry, FormMain.Crystal) || energy != Voltage) // 261105Cl 変更前
            // 261105Cl 変更 (監査 F17): 試料傾斜が替わっていても使わない (傾斜の変更は MC を止めるが、止める前に終わっていた結果がここへ来うる)
            // if (!ReferenceEquals(cry, FormMain.Crystal) || energy != Voltage || sampleTilt != SmpTilt) // 261212Cl 変更前
            // 261212Cl 変更 (codex2 査読): 電子の追跡が終わった後 (分布の当てはめの間) に止めても、ここまで来て結果を登録していた。同じ結晶を書き換えたとき (B の編集など) も使わない
            cancellationToken.ThrowIfCancellationRequested();
            // if (!ReferenceEquals(cry, FormMain.Crystal) || fingerprint != MasterPatternFile.CrystalFingerprint(cry) || energy != Voltage || sampleTilt != SmpTilt) // 261221Ch 変更前
            if (!ReferenceEquals(cry, FormMain.Crystal) || inputs != CaptureEbsdInputs()) // 261221Ch 変更: 検出器や格子も含め、変更後の画面に登録しない
            {
                masterPatternMonteCarloElapsedMilliseconds = monteCarloStopwatch.ElapsedMilliseconds;
                toolStripProgressBar.Value = 0;
                toolStripStatusLabelSummary.Text = $"{statusPrefix}: MonteCarlo discarded";
                toolStripStatusLabelProgress.Text = $"Stopped after {StatusBarHelper.FormatElapsed(monteCarloStopwatch.Elapsed)}";
                // toolStripStatusLabelDetail.Text = "The crystal or the accelerating voltage was changed during the Monte Carlo. Run it again."; // 261105Cl 変更前
                // toolStripStatusLabelDetail.Text = "The crystal, the accelerating voltage or the sample tilt was changed during the Monte Carlo. Run it again."; // 261105Cl 変更 (監査 F17) // 261221Ch 変更前
                toolStripStatusLabelDetail.Text = InputsChangedText; // 261221Ch 変更
                return false;
            }

            // if (result.Bses == null || result.Bses.Length == 0) // 261221Ch 変更前
            if (result.Sample.Electrons.Length == 0) // 261221Ch 変更
            {
                masterPatternMonteCarloElapsedMilliseconds = monteCarloStopwatch.ElapsedMilliseconds; // (260327Ch)
                // BSEs = []; // 261221Ch 変更前
                // bsesSampleTilt = double.NaN; //260921Cl 追加 // 261221Ch 変更前
                lastSample = null; // 261221Ch 変更
                mcDistribution = null;
                composedPatternCache = default; // 260725Cl 追加 (/simplify): MC 合成キャッシュも失効させる
                InvalidateIndexingResults(); //260725Ch: 旧 MC 合成で採点した候補を残さない
                toolStripProgressBar.Value = 0;
                toolStripStatusLabelSummary.Text = $"{statusPrefix}: MonteCarlo"; // (260401Ch)
                StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.FromMilliseconds(masterPatternMonteCarloElapsedMilliseconds), showRemaining: true);// 260520Cl SetProgress化
                // toolStripStatusLabelDetail.Text = ""; // 260406Cl 旧: 空文字→noResultInfoText に変更
                toolStripStatusLabelDetail.Text = noResultInfoText; // 260406Cl labelMasterPatternInfo廃止: 結果なし理由をLabel3へ移動
                return false;
            }

            // BSEs = result.Bses; // 261221Ch 変更前
            // bsesSampleTilt = sampleTilt; //260921Cl 追加 (/simplify): このワーカーが MC に使った傾斜 // 261221Ch 変更前
            // bsesBasis = (MasterPatternFile.CrystalFingerprint(cry), energy); // 261105Cl 追加 (監査 F 追加 c): この MC の結晶・電圧 // 261221Ch 変更前
            // bsesMcConditions = (loop, energyThreshold, bsesBasis.CrystalFingerprint, energy); // 261124Cl 追加 (codex2 査読 中 4、3 往復目 中 1): この MC の入射数・打ち切りエネルギー・結晶・電圧 // 261221Ch 変更前
            // 261221Ch 変更: 取消・照合・空の検査を通ってから、実際に使った標本だけを登録する。
            reusedMonteCarlo = ReferenceEquals(result.Sample, previous);
            lastSample = result.Sample;
            bsesBasis = (MasterPatternFile.CrystalFingerprint(cry), energy);
            lastMcAutoRanges = (result.energyEnd, result.depthEnd); // 261105Cl 追加 (監査 F5): 手入力の範囲が MC の分布の外かの判定用 (欄を書き換えないときも控える)
            // 261105Cl 変更 (監査 F5・作者決定): 「範囲を MC から自動」が OFF なら欄 (と深さの不等間隔格子) を書き換えない。
            //   以前は常に書き換え、手で入れた範囲は次の Simulate・構築で必ず上書きされていた。
            // 261221Ch 変更: 手動の構築では指定された軸で分布を作り、構築後にも EnsureMcDistributionMatchesMasterPattern で照合する。
            if (setRanges)
            {
                numericBoxEnergyStart.Value = result.energyStart;
                numericBoxEnergyEnd.Value = result.energyEnd;
                numericBoxEnergyStep.Value = result.energyStep;
                //260921Cl 変更 (深さ写像 A2): 格子は不等間隔なので配列そのものを保持し、欄は目安 (開始 = 最浅の点、終了 = T、刻み = 最初の区間幅) として表示する。
                //  欄への代入で発火する ValueChanged をユーザー操作とみなさないよう、代入の間だけフラグを立てる
                mcDepthGrid = result.Depths;
                settingDepthGridBoxes = true;
                try
                {
                    numericBoxThicknessStart.Value = result.depthStart;
                    numericBoxThicknessEnd.Value = result.depthEnd;
                    numericBoxThicknessStep.Value = result.depthStep;
                }
                finally { settingDepthGridBoxes = false; }
            }
            // trackBarOutputThickness.Maximum = Math.Max(0, ThicknessArray.Length - 1); //260921Cl: 欄の値が前回と同じで ValueChanged が来ない場合にも格子の点数へ揃える // 261105Cl 変更前
            trackBarOutputThickness.Maximum = Math.Max(0, (MasterPattern?.Depths ?? ThicknessArray).Length - 1); // 261105Cl 変更 (監査 F11): 構築後の Calc BSE では表示中の MasterPattern の格子を保つ (無ければ従来どおり MC の格子)
            mcDistribution = result.Distribution;
            composedPatternCache = default; // 260725Cl 追加 (/simplify): 旧 MC 分布・旧 MasterPattern を掴んだままにしない
            InvalidateIndexingResults(); //260725Ch: ZNCC 辞書の重みが変わるため候補と実行中結果を失効させる

            poleFigureControl.DrawingMode = PoleFigureControl2.DrawingModeEnum.Histogram;
            var poleFigureRotation = M3.CreateRotationX(sampleTilt);
            // poleFigureControl.Vectors = [.. BSEs.Select(e => new V4(poleFigureRotation * e.Vec, e.Energy))]; // 261221Ch 変更前
            if (!reusedMonteCarlo) // 261221Ch 変更: 同じ電子列の極点図用ベクトルを再確保しない
                poleFigureControl.Vectors = [.. BSEs.Select(e => new V4(poleFigureRotation * e.Vec, e.Energy))];
            CalcStatistics();
            if (!reusePrevious && MasterPattern != null) Draw(); // 270102Cl 追加: BSE だけを計算し直したとき、パターンが前の分布のままだった (構築の前段では、古いマスターパターンなので描かない)

            masterPatternMonteCarloElapsedMilliseconds = monteCarloStopwatch.ElapsedMilliseconds; // (260327Ch) MC 本体と fitting、統計更新まで含めた時間
            toolStripProgressBar.Value = 100;
            toolStripStatusLabelSummary.Text = $"{statusPrefix}: MonteCarlo finished"; // (260401Ch)
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", TimeSpan.FromMilliseconds(masterPatternMonteCarloElapsedMilliseconds));// 260520Cl SetProgress化 (完了)
            // labelMasterPatternInfo.Text = completedInfoText; // (260401Ch) // 260406Cl 廃止
            // toolStripStatusLabelDetail.Text = completedInfoText; // 260406Cl labelMasterPatternInfo廃止: 完了メッセージをLabel3へ移動 // 261212Cl 変更前
            // toolStripStatusLabelDetail.Text = BNotice(assumedB) + completedInfoText; // 261212Cl 変更 (Q3): MC だけを走らせたときも、補った B を知らせる // 261221Ch 変更前
            toolStripStatusLabelDetail.Text = BNotice(assumedB) + (reusedMonteCarlo ? ReusedMcText : completedInfoText); // 261221Ch 変更
            return true;
        }
        catch (OperationCanceledException) // 260406Cl 追加: Stop ボタンで MC がキャンセルされた場合
        {
            masterPatternMonteCarloElapsedMilliseconds = monteCarloStopwatch.ElapsedMilliseconds;
            toolStripProgressBar.Value = 0;
            toolStripStatusLabelSummary.Text = $"{statusPrefix}: MonteCarlo cancelled";
            toolStripStatusLabelProgress.Text = $"Stopped after {StatusBarHelper.FormatElapsed(monteCarloStopwatch.Elapsed)}";
            // toolStripStatusLabelDetail.Text = ""; // 261105Cl 変更前
            // 261105Cl 変更 (監査 N5): 結晶・電圧の変更で止めた (SetCrystal・電圧の変更) ときは理由を出す
            // toolStripStatusLabelDetail.Text = !ReferenceEquals(cry, FormMain.Crystal) || energy != Voltage
            //     ? "Stopped because the crystal or the accelerating voltage was changed. Run it again." : ""; // 261105Cl 変更前
            // 261105Cl 変更 (監査 F17): 試料傾斜の変更でも止めるので、その理由も出す
            toolStripStatusLabelDetail.Text = !ReferenceEquals(cry, FormMain.Crystal) || energy != Voltage || sampleTilt != SmpTilt
                ? "Stopped because the crystal, the accelerating voltage or the sample tilt was changed. Run it again." : "";
            return false;
        }
    }

    /// <summary>
    /// 260524Cl 追加: --capture 用。Show しただけでは MasterPattern が無いため、Build MasterPattern を起動するだけ。
    /// build は非同期かつ重い (MonteCarlo + Bethe) が、完了判定は凝ったことをせず、GuiCapture 側が
    /// 「画面が変化しなくなったら完了」と見なす (5秒ごとの画面比較)。通常操作には影響させず、呼び出し元は GuiCapture に限定する。
    /// 261212Cl 変更: ここからの構築ではダイアログを出さない (範囲の不正など)。B 未設定の席は、手で押したときと同じく写しの中で 0.5 Å² になる。tools のハーネスもここを通る。
    /// </summary>
    internal void PrepareCaptureForGuiAudit() // 260919Cl: 外部ハーネスは InternalsVisibleTo で internal のまま使う
    {
        if (FormMain?.Crystal == null || masterPatternEbsd.IsBuilding)
            return;
        // buttonCreateMasterPattern_Click(buttonCreateMasterPattern, EventArgs.Empty); // Build MasterPattern ボタン相当を起動 (async)。完了判定は GuiCapture の画面安定待ちに委ねる。 // 261104Cl 変更前
        // 261104Cl 変更: B=0 の確認ダイアログで自動実行が止まらないようにする。確認はハンドラ冒頭 (最初の await より前) で読むので、呼び出しが返った時点で戻してよい
        skipDisplacementParameterPrompt = true;
        try { buttonCreateMasterPattern_Click(buttonCreateMasterPattern, EventArgs.Empty); } // Build MasterPattern ボタン相当を起動 (async)。完了判定は GuiCapture の画面安定待ちに委ねる。
        finally { skipDisplacementParameterPrompt = false; }
    }

    /// <summary>261117Cl 追加: 撮影ハーネス (GuiCapture) 用。構築の前段の MC か Bethe の構築が走っている間 true (判定は SetCrystal と同じ 2 条件)。
    /// 画面安定待ちだけでは MC の途中を「完了」と見ることがあり、撮影後に窓を Dispose した後で MC の続きが進捗バー等に触れてプロセスごと落ちた (2026-11-17 の /pages)</summary>
    internal bool IsBuildingForCapture => masterPatternEbsd.IsBuilding || monteCarloCts != null;

    /// <summary>
    /// UI 上の設定値を読み取り、MasterPattern の作成を開始する。
    /// 実際の計算本体は Crystallography.EBSD に委譲し、このメソッドでは UI の状態遷移だけを扱う。
    /// 261212Cl 変更: 結晶は変更しない (旧 261104Cl: B=0 のサイトを確認し、OK なら結晶へ B=0.5 Å² を書き込んでいた)。
    /// 260527Cl: 直上に PrepareCaptureForGuiAudit を挿入した際に当メソッドの doc が剥がれていたので戻した。
    /// </summary>
    private async void buttonCreateMasterPattern_Click(object sender, EventArgs e)
    {
        if (masterPatternFileBusy) return; // 261124Cl 追加 (codex2 査読 2 往復目 高 1): マスターパターンの保存・読み込みの最中は構築しない
        #region お蔵入り // (260327Ch) 旧 bwEBSD 実行中チェックは ebsdNew 本命化に伴い退避
        //if (Crystal?.Bethe?.bwEBSD?.IsBusy == true)
        //{
        //    toolStripStatusLabelProgress.Text = "The regular EBSD solver is running. Wait for it to finish first.";
        //    return;
        //}
        #endregion
        // 261225Cl 追加: 原子が重なって占有率の和が 1 を超える結晶は、続けるかを尋ねる (自動実行では出さない)
        if (!skipDisplacementParameterPrompt && !OverfilledSites.Confirm(Crystal, (text, caption) => MessageBox.Show(this, text, caption, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)) return;
        // if (masterPatternEbsd.IsBuilding) // 261105Cl 変更前
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null) // 261105Cl 変更 (監査 F6): MC (Calc BSE・読み込み後の MC) の最中も始めない (ボタンは無効だが PrepareCaptureForGuiAudit はコードから呼ぶ)
            return;

        // 261105Cl 追加 (監査 F5・作者決定): 「範囲を MC から自動」が OFF なら、手入力の Energy・Depth の範囲で構築する (MC は欄を書き換えない)。
        //   範囲の扱い (作者決定「不正なときの扱いを決めて知らせる」への答え): 構築せず、理由と値をダイアログとステータスバーで知らせる。
        //   ・MC の前に調べる: Energy は 下限 (End) < 上限 (Start) ≤ 加速電圧 E0 (E0 を超える後方散乱電子は無い)、Depth は 下限 < 上限
        //     (深さの欄を編集していなければ、前回の自動の不等間隔格子をそのまま使う = 欄はその目安。編集すると等間隔。従来どおり)
        //   ・MC の後で調べる: MC の分布との重なりが無い (Energy の上限が MC の下限 (損失の 95 % 点) より下、Depth の下限が MC の上限 T (経路長の 99.9 % 点) 以上)。
        //     MC の結果 (「BSE 分布」タブ) は残る。一部だけ重なる範囲は使う (外の分は重みが小さいだけ)
        //   範囲の値は構築の開始時に控える (MC の間に欄を書き換えられても、検査した範囲で構築する)
        bool interactive = !skipDisplacementParameterPrompt; // PrepareCaptureForGuiAudit (自動撮影) からはダイアログを出さない (B=0 の確認と同じ)。最初の await の前に読む
        double[] manualEnergies = null, manualDepths = null;
        double eLow = numericBoxEnergyEnd.Value, eHigh = numericBoxEnergyStart.Value;
        var (dLow, dHigh) = mcDepthGrid is { Length: > 0 } ? (mcDepthGrid[0], mcDepthGrid[^1]) : (numericBoxThicknessStart.Value, numericBoxThicknessEnd.Value);
        if (!RangesFromMonteCarlo)
        {
            if (!(eLow < eHigh) || eHigh > Voltage + 1E-9 || !(dLow < dHigh))
            {
                var cb = checkBoxRangesFromMonteCarlo.Text;
                var message = Localization.Loc(
                    en: "The hand-entered Energy and Depth ranges cannot be used, so the master pattern was not built.\n"
                        + $"Energy: {eLow:g6} – {eHigh:g6} keV (needs lower < upper ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Depth: {dLow:g6} – {dHigh:g6} nm (needs lower < upper)\n"
                        + $"Correct the ranges, or check \"{cb}\".",
                    ja: "手入力のエネルギー・深さの範囲が使えないため、マスターパターンを構築しませんでした。\n"
                        + $"エネルギー: {eLow:g6} ～ {eHigh:g6} keV (下限 < 上限 ≤ E0 = {Voltage:g6} keV が必要)\n"
                        + $"深さ: {dLow:g6} ～ {dHigh:g6} nm (下限 < 上限 が必要)\n"
                        + $"範囲を直すか、「{cb}」をオンにしてください。",
                    de: "Die von Hand eingegebenen Energie- und Tiefenbereiche sind ungültig; das Master-Pattern wurde nicht erstellt.\n"
                        + $"Energie: {eLow:g6} – {eHigh:g6} keV (erforderlich: untere < obere ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Tiefe: {dLow:g6} – {dHigh:g6} nm (erforderlich: untere < obere)\n"
                        + $"Korrigieren Sie die Bereiche oder aktivieren Sie „{cb}“.",
                    fr: "Les plages d'énergie et de profondeur saisies à la main ne sont pas valides ; le master pattern n'a pas été créé.\n"
                        + $"Énergie : {eLow:g6} – {eHigh:g6} keV (il faut borne inférieure < borne supérieure ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Profondeur : {dLow:g6} – {dHigh:g6} nm (il faut borne inférieure < borne supérieure)\n"
                        + $"Corrigez les plages ou cochez « {cb} ».",
                    es: "Los rangos de energía y profundidad introducidos a mano no son válidos; no se creó el patrón maestro.\n"
                        + $"Energía: {eLow:g6} – {eHigh:g6} keV (se requiere inferior < superior ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Profundidad: {dLow:g6} – {dHigh:g6} nm (se requiere inferior < superior)\n"
                        + $"Corrija los rangos o marque «{cb}».",
                    pt: "As faixas de energia e profundidade digitadas à mão não são válidas; o master pattern não foi criado.\n"
                        + $"Energia: {eLow:g6} – {eHigh:g6} keV (é preciso inferior < superior ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Profundidade: {dLow:g6} – {dHigh:g6} nm (é preciso inferior < superior)\n"
                        + $"Corrija as faixas ou marque \"{cb}\".",
                    it: "Gli intervalli di energia e profondità inseriti a mano non sono validi; il master pattern non è stato creato.\n"
                        + $"Energia: {eLow:g6} – {eHigh:g6} keV (serve inferiore < superiore ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Profondità: {dLow:g6} – {dHigh:g6} nm (serve inferiore < superiore)\n"
                        + $"Correggere gli intervalli o selezionare \"{cb}\".",
                    ru: "Введённые вручную диапазоны энергии и глубины недопустимы; мастер-картина не создана.\n"
                        + $"Энергия: {eLow:g6} – {eHigh:g6} keV (нужно: нижняя < верхняя ≤ E0 = {Voltage:g6} keV)\n"
                        + $"Глубина: {dLow:g6} – {dHigh:g6} nm (нужно: нижняя < верхняя)\n"
                        + $"Исправьте диапазоны или включите «{cb}».",
                    zhHans: "手动输入的能量与深度范围无效，未构建主花样。\n"
                        + $"能量：{eLow:g6} – {eHigh:g6} keV（须满足 下限 < 上限 ≤ E0 = {Voltage:g6} keV）\n"
                        + $"深度：{dLow:g6} – {dHigh:g6} nm（须满足 下限 < 上限）\n"
                        + $"请修正范围，或勾选“{cb}”。",
                    zhHant: "手動輸入的能量與深度範圍無效，未建立主圖樣。\n"
                        + $"能量：{eLow:g6} – {eHigh:g6} keV（須滿足 下限 < 上限 ≤ E0 = {Voltage:g6} keV）\n"
                        + $"深度：{dLow:g6} – {dHigh:g6} nm（須滿足 下限 < 上限）\n"
                        + $"請修正範圍，或勾選「{cb}」。",
                    ko: "직접 입력한 에너지·깊이 범위를 사용할 수 없어 마스터 패턴을 생성하지 않았습니다.\n"
                        + $"에너지: {eLow:g6} – {eHigh:g6} keV (하한 < 상한 ≤ E0 = {Voltage:g6} keV 이어야 함)\n"
                        + $"깊이: {dLow:g6} – {dHigh:g6} nm (하한 < 상한 이어야 함)\n"
                        + $"범위를 고치거나 '{cb}'을(를) 켜 주세요.");
                toolStripStatusLabelSummary.Text = "MasterPattern not built";
                toolStripStatusLabelDetail.Text = message.Replace("\n", " ");
                if (interactive) MessageBox.Show(this, message, groupBoxSimulationParameters.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            manualEnergies = EnergyArray;
            manualDepths = ThicknessArray;
        }

        // 261212Cl 変更 (作者の決定 12-09 Q3。261104Cl の決定「確認して元の結晶に書き込む」を改めた): B 未設定の席があっても確認を出さず、MC も構築も
        //   計算用の写しの中だけ 0.5 Å² にして計算し、補った席を状態の欄と .rpmp に記録する (Crystal.FillMissingB)。元の結晶に書き込むのは buttonFillMissingB_Click だけ。
        //   経緯: B=0 の席は吸収も非局所の源も 0 で、全部の席が B=0 だとマスターパターンが真っ黒になる (GitHub issue #68)
        var crystal = Crystal;
        #region 261212Cl 変更前: 確認して元の結晶に書き込む
        //var zeroBSites = crystal.Atoms.Where(a => (a.Dsf?.BisoEffective ?? 0) <= 0 && a.Dsf is not { UseIso: false, IsZero: false }).ToArray();
        //// if (zeroBSites.Length > 0 && !skipDisplacementParameterPrompt) // 261118Cl 変更前
        //if (zeroBSites.Length > 0 && (!skipDisplacementParameterPrompt || CaptureFillZeroB)) // 261118Cl 変更: 撮影では確認なしで OK と同じ処理をする
        //{
        //    const double defaultBAng2 = 0.5;
        //    var message = $"{zeroBSites.Length} of {crystal.Atoms.Length} atom site(s) in \"{crystal.Name}\" have B = 0 (the atomic displacement parameter is not set).\r\n\r\n"
        //        + "With B = 0 these sites cause no thermal diffuse scattering, so they add no absorption and no non-local backscatter source. If every site has B = 0, the master pattern with the non-local source is blank.\r\n\r\n"
        //        //+ $"OK: set B = {defaultBAng2.ToString(CultureInfo.InvariantCulture)} Å² (isotropic) for these site(s) and build. You can change the value later in the atom list of the main window.\r\n" // 261105Cl 変更前 (2 行)
        //        //+ "Cancel: do not build (set B yourself in the main window).";
        //        // 261105Cl 変更 (作者決定 K1-A7): 案内先を画面のタブ名で書く (主画面の原子の欄 › 原子変位 (B) タブ。en の名前は "Atomic displacement (B)")
        //        + $"OK: set B = {defaultBAng2.ToString(CultureInfo.InvariantCulture)} Å² (isotropic) for these site(s) and build. You can change the value later in the main window: atom list › Atomic displacement (B) tab.\r\n"
        //        + "Cancel: do not build (set B yourself in the main window: atom list › Atomic displacement (B) tab).";
        //    // if (MessageBox.Show(this, message, "Atomic displacement parameter B", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK || !ReferenceEquals(crystal, Crystal)) // 261118Cl 変更前
        //    if (!skipDisplacementParameterPrompt && (MessageBox.Show(this, message, "Atomic displacement parameter B", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK || !ReferenceEquals(crystal, Crystal))) // 261118Cl 変更: 撮影 (CaptureFillZeroB) では聞かずに OK 扱い
        //        return;
        //    foreach (var a in zeroBSites)
        //        if (a.Dsf == null)
        //            a.Dsf = new DiffuseScatteringFactor(DiffuseScatteringFactor.Type.B, true, defaultBAng2 / 100.0, 0, new double[6], new double[6], crystal.CellValue); // Å² → nm²
        //        else
        //        {   // 既存の型 (U/B)・Bij・誤差は残し、等方に切り替えて Iso だけ入れる。異方性指定で Bij が全部 0 でも Iso に正の値があればそれを使う
        //            a.Dsf.UseIso = true;
        //            if (!(a.Dsf.Iso > 0))
        //                a.Dsf.Iso = a.Dsf.OriginalType == DiffuseScatteringFactor.Type.B ? defaultBAng2 / 100.0 : defaultBAng2 / 100.0 / (8 * Math.PI * Math.PI); // Å² → nm² (U 型は B/8π²)
        //        }
        //    // 同じ結晶オブジェクトを書き換えたので、回折・像シミュレータが使う crystal.Bethe の U キャッシュ (電圧が変わるまで残る) と固有解 (回転・電圧が同じなら再利用) を捨てる
        //    // crystal.Bethe?.ClearUCache(); // 261129Cl 変更前 (遅延生成の Bethe だけ。同じ結晶で new BetheMethod(crystal) した解は古いまま)
        //    crystal.NotifyStructureChanged(); // 261129Cl 変更 (コード 8、codex2 第 13 回の B): この結晶を使う全部の BetheMethod の U と固有解の再利用を捨て、構造の版を進める
        //    if (crystal.Bethe != null)
        //        crystal.Bethe.EigenValues = null;
        //    FormMain.Crystal = crystal; // 原子表の表示を更新し、各フォームへ変更を伝える (SetCrystal で B=0 の旧 MasterPattern も破棄される)
        //}
        #endregion

        if (!MasterPatternBasisIsCurrent) masterPatternEbsd.ClearMasterPattern(); // 261231Cl 追加: 構築の間も残すのは、今の結晶・電圧のものだけ
        masterPatternBasis = (MasterPatternFile.CrystalFingerprint(crystal), Voltage); // 261105Cl 追加 (監査 #15): この構築の結晶・電圧を控える (開き直し・完了時に照合)
        buttonCreateMasterPattern.Enabled = false; // (260327Ch) MC 前処理中の多重起動を防ぐ
        comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = false; // 260919Cl 追加 (/simplify2): 構築中の再ビニングと結果の取り合いを防ぐ
        // buttonStop.Visible = false; // (260327Ch) MC 前処理はまだ停止できないため、Bethe 開始まで出さない // 260406Cl 旧: MC 中も Stop を表示するよう変更
        monteCarloCts = new System.Threading.CancellationTokenSource(); // 260406Cl 追加
        buttonStop.Visible = true; // 260406Cl MC 中も Stop ボタンを表示
        toolStripProgressBar.Value = 0;
        toolStripStatusLabelSummary.Text = "MasterPattern: MonteCarlo";
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true);// 260520Cl SetProgress化 (canonical進捗行)
        toolStripStatusLabelDetail.Text = ""; // (260327Ch) 前回の完了時間表示をクリア
        // masterPatternBWarning = ""; // 260919Cl 追加 // 261212Cl 廃止 (codex2 査読): MC の途中で止めると前のマスターパターンが残るので、注記も残す (構築の完了と SetCrystal で替わる)
        // labelMasterPatternInfo.Text = "Preparing MasterPattern by Monte Carlo..."; // 260406Cl 廃止: Label2 "MasterPattern: MonteCarlo" で代替
        sw2.Restart(); // (260327Ch) MasterPattern 全体の経過時間
        masterPatternMonteCarloElapsedMilliseconds = 0;
        EBSD.MasterPatternBuildRequest request = null;

        bool betheStage = false; // 261223Cl 追加: 前段の MC が済んだか (失敗の案内を分ける)
        try
        {
            // 261220Ch: MC の待ち時間に回折波数・方式・格子・モデルなどが変わっても混ぜない。
            request = new EBSD.MasterPatternBuildRequest(
                // Crystal, // 261105Cl 変更前
                new Crystal(crystal), // 261220Ch: 構築開始時に複製。261105Cl 変更 (監査 N5): MC と同じ、構築の開始時の結晶 (MC の後で結晶が替わっていれば上の MC が false を返してここへ来ない)
                MaxNumOfBloch,
                // EnergyArray, // 261105Cl 変更前 (2 行)
                // ThicknessArray,
                manualEnergies ?? [],
                manualDepths ?? [],
                GetSelectedMasterPatternGridSize(),
                BetheMethod.Solver.Eigen_Eigen,
                0, // 261231Cl 変更: 32 → 0 (全 CPU)
                checkBoxNonLocalAbsorption.Checked,
                checkBoxTDSBackground.Checked, // (260321Ch) UI 値をその場で request に束ねる
                //260920Cl 変更 (作者指示): 吸収フラックス再注入を GUI から廃止したので常に false。
                //  計算コード (BetheMethod.ComputeAbsorbedFluxBackground) は調査用に残してあるので、ここを true にすれば効く。
                //  既定 ON が物理として正しくない理由はフィールド宣言側 (FormEBSD.Designer.cs の checkBoxAbsorbedFluxBackground 跡) に書いた。
                //旧: checkBoxAbsorbedFluxBackground.Checked);
                // false); // 260919Cl 追加 / 260920Cl GUI 廃止に伴い固定 // 261110Cl 変更前
                false, // 260919Cl 追加 / 260920Cl GUI 廃止に伴い固定
                // checkBoxDressedTail.Checked ? BetheMethod.EbsdBeamSelectionMethod.DressedTail : BetheMethod.EbsdBeamSelectionMethod.Legacy, // 261110Cl 追加: ビーム選択の方式 // 261231Cl 変更前 (2 行)
                // checkBoxDressedTail.Checked && checkBoxDressedTailLight.Checked ? BetheMethod.DressedTailLight : null); // 261110Cl 追加 (作者の判断「3 択」)
                weakBeamMode != 0 ? BetheMethod.EbsdBeamSelectionMethod.DressedTail : BetheMethod.EbsdBeamSelectionMethod.Legacy, // 261231Cl 変更
                weakBeamMode == 1 ? BetheMethod.DressedTailLight : null, // 軽量なら軽量の設定、詳細なら null (本数の欄の N)
                weakBeamMode != 0 ? legacyMaxNumOfG : 0); // 261231Cl 追加: 従来へ戻ったときの本数
            // 261221Ch 変更: 射出電子を取得し、範囲とフィッティングを決定
            // if (!await RunMonteCarloAndSetRangesAsync(cancellationToken: monteCarloCts.Token)) // 260406Cl cancellationToken 追加 // 261221Ch 変更前
            if (!await RunMonteCarloAndSetRangesAsync(cancellationToken: monteCarloCts.Token, reusePrevious: true)) // 261221Ch 変更
            {
                DisposeMonteCarloCts(); // 260406Cl
                buttonStop.Visible = false; // 260406Cl MC 失敗/キャンセル時は Stop を隠す
                buttonCreateMasterPattern.Enabled = true; // (260327Ch)
                comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = true; // 260919Cl 追加
                return;
            }
            DisposeMonteCarloCts(); // 260406Cl MC 完了後は CTS を破棄 (Bethe は masterPatternEbsd が管理)

            // 261105Cl 追加 (監査 F5): 手入力の範囲が MC の分布と重ならなければ構築しない (上の「範囲の扱い」)。MC の結果はそのまま表示に残る
            if (manualEnergies != null && (eHigh < lastMcAutoRanges.EnergyLowerKeV - 1E-9 || dLow >= lastMcAutoRanges.DepthUpperNm))
            {
                var (autoLow, T) = lastMcAutoRanges;
                var cb = checkBoxRangesFromMonteCarlo.Text;
                var message = Localization.Loc(
                    en: "The hand-entered Energy and Depth ranges do not overlap the ranges selected from the Monte Carlo result, so the master pattern was not built.\n"
                        + $"Monte Carlo: energy {autoLow:g4} – {Voltage:g6} keV (95th percentile of the energy loss), depth up to {T:g4} nm (99.9th percentile of the exit path length)\n"
                        + $"Entered: energy {eLow:g6} – {eHigh:g6} keV, depth {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Set ranges that overlap the Monte Carlo ones, or check \"{cb}\".",
                    ja: "手入力のエネルギー・深さの範囲が、MC の結果から決めた範囲と重ならないため、マスターパターンを構築しませんでした。\n"
                        + $"MC: エネルギー {autoLow:g4} ～ {Voltage:g6} keV (エネルギー損失の 95 パーセンタイルまで)、深さ {T:g4} nm まで (出射方向の経路長の 99.9 パーセンタイル)\n"
                        + $"入力: エネルギー {eLow:g6} ～ {eHigh:g6} keV、深さ {dLow:g6} ～ {dHigh:g6} nm\n"
                        + $"MC の範囲と重なるように直すか、「{cb}」をオンにしてください。",
                    de: "Die von Hand eingegebenen Energie- und Tiefenbereiche liegen außerhalb der Monte-Carlo-Verteilung; das Master-Pattern wurde nicht erstellt.\n"
                        + $"Monte Carlo: Energie {autoLow:g4} – {Voltage:g6} keV (95. Perzentil des Energieverlusts), Tiefe bis {T:g4} nm (99,9. Perzentil der Austrittsweglänge)\n"
                        + $"Eingegeben: Energie {eLow:g6} – {eHigh:g6} keV, Tiefe {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Wählen Sie Bereiche, die sich mit denen der Monte-Carlo-Rechnung überschneiden, oder aktivieren Sie „{cb}“.",
                    fr: "Les plages d'énergie et de profondeur saisies à la main sont hors de la distribution Monte-Carlo ; le master pattern n'a pas été créé.\n"
                        + $"Monte-Carlo : énergie {autoLow:g4} – {Voltage:g6} keV (95e centile de la perte d'énergie), profondeur jusqu'à {T:g4} nm (centile 99,9 de la longueur du trajet de sortie)\n"
                        + $"Saisi : énergie {eLow:g6} – {eHigh:g6} keV, profondeur {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Choisissez des plages qui recouvrent celles du Monte-Carlo, ou cochez « {cb} ».",
                    es: "Los rangos de energía y profundidad introducidos a mano quedan fuera de la distribución de Monte Carlo; no se creó el patrón maestro.\n"
                        + $"Monte Carlo: energía {autoLow:g4} – {Voltage:g6} keV (percentil 95 de la pérdida de energía), profundidad hasta {T:g4} nm (percentil 99,9 de la longitud de la trayectoria de salida)\n"
                        + $"Introducido: energía {eLow:g6} – {eHigh:g6} keV, profundidad {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Elija rangos que se solapen con los de Monte Carlo o marque «{cb}».",
                    pt: "As faixas de energia e profundidade digitadas à mão estão fora da distribuição de Monte Carlo; o master pattern não foi criado.\n"
                        + $"Monte Carlo: energia {autoLow:g4} – {Voltage:g6} keV (percentil 95 da perda de energia), profundidade até {T:g4} nm (percentil 99,9 do comprimento do percurso de saída)\n"
                        + $"Digitado: energia {eLow:g6} – {eHigh:g6} keV, profundidade {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Escolha faixas que se sobreponham às de Monte Carlo ou marque \"{cb}\".",
                    it: "Gli intervalli di energia e profondità inseriti a mano sono fuori dalla distribuzione Monte Carlo; il master pattern non è stato creato.\n"
                        + $"Monte Carlo: energia {autoLow:g4} – {Voltage:g6} keV (95º percentile della perdita di energia), profondità fino a {T:g4} nm (percentile 99,9 della lunghezza del percorso di uscita)\n"
                        + $"Inserito: energia {eLow:g6} – {eHigh:g6} keV, profondità {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Scegliere intervalli che si sovrappongano a quelli Monte Carlo o selezionare \"{cb}\".",
                    ru: "Введённые вручную диапазоны энергии и глубины лежат вне распределения Монте-Карло; мастер-картина не создана.\n"
                        + $"Монте-Карло: энергия {autoLow:g4} – {Voltage:g6} keV (95-й процентиль потерь энергии), глубина до {T:g4} nm (99,9-й процентиль длины пути выхода)\n"
                        + $"Введено: энергия {eLow:g6} – {eHigh:g6} keV, глубина {dLow:g6} – {dHigh:g6} nm\n"
                        + $"Задайте диапазоны, пересекающиеся с диапазонами Монте-Карло, или включите «{cb}».",
                    zhHans: "手动输入的能量与深度范围位于 MC 分布之外，未构建主花样。\n"
                        + $"MC：能量 {autoLow:g4} – {Voltage:g6} keV（能量损失的第 95 百分位数），深度至 {T:g4} nm（出射路径长度的第 99.9 百分位数）\n"
                        + $"输入：能量 {eLow:g6} – {eHigh:g6} keV，深度 {dLow:g6} – {dHigh:g6} nm\n"
                        + $"请设置与 MC 范围重叠的范围，或勾选“{cb}”。",
                    zhHant: "手動輸入的能量與深度範圍位於 MC 分佈之外，未建立主圖樣。\n"
                        + $"MC：能量 {autoLow:g4} – {Voltage:g6} keV（能量損失的第 95 百分位數），深度至 {T:g4} nm（出射路徑長度的第 99.9 百分位數）\n"
                        + $"輸入：能量 {eLow:g6} – {eHigh:g6} keV，深度 {dLow:g6} – {dHigh:g6} nm\n"
                        + $"請設定與 MC 範圍重疊的範圍，或勾選「{cb}」。",
                    ko: "직접 입력한 에너지·깊이 범위가 MC 분포 밖에 있어 마스터 패턴을 생성하지 않았습니다.\n"
                        + $"MC: 에너지 {autoLow:g4} – {Voltage:g6} keV (에너지 손실의 95번째 백분위수), 깊이 {T:g4} nm까지 (출사 경로 길이의 99.9번째 백분위수)\n"
                        + $"입력: 에너지 {eLow:g6} – {eHigh:g6} keV, 깊이 {dLow:g6} – {dHigh:g6} nm\n"
                        + $"MC 범위와 겹치도록 고치거나 '{cb}'을(를) 켜 주세요.");
                buttonStop.Visible = false;
                buttonCreateMasterPattern.Enabled = true;
                comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = true;
                toolStripStatusLabelSummary.Text = "MasterPattern not built";
                toolStripStatusLabelDetail.Text = message.Replace("\n", " ");
                if (interactive) MessageBox.Show(this, message, groupBoxSimulationParameters.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // var request = CreateMasterPatternBuildRequest(); // (260321Ch) 旧実装: request 生成を別 helper に切り出していた
            // 261220Ch: 自動モードの格子だけ、MC 完了直後に反映する。
            if (manualEnergies == null) request = request.Clone(EnergyArray, ThicknessArray);
            runningInputs = CaptureEbsdInputs(); // 261221Ch 追加: MC が更新した範囲を含む、Bethe 開始時の条件
            masterPatternEbsd.MasterPatternProgressChanged -= MasterPattern_EBSD_ProgressChanged; // (260327Ch) 1 回しか使わない helper はインライン化
            masterPatternEbsd.MasterPatternCompleted -= MasterPattern_EBSD_Completed; // (260327Ch)
            masterPatternEbsd.MasterPatternProgressChanged += MasterPattern_EBSD_ProgressChanged; // (260327Ch)
            masterPatternEbsd.MasterPatternCompleted += MasterPattern_EBSD_Completed; // (260327Ch)
            composedPatternCache = default; // 261223Cl 追加: 同上 (下の行と同じ理由。照合用の合成も前の平面を参照する)
            patternComposer.ReleaseMasterPattern(); // 261223Cl 追加: 前のマスターパターンの平面 (分割数 384 で約 0.7 GiB) を、構築の間も持ち続けない
            betheStage = true; // 261223Cl 追加
            if (!masterPatternEbsd.RunMasterPatternBuild(request))
            {
                DetachMasterPatternBuildEvents();
                buttonCreateMasterPattern.Enabled = true; // (260327Ch)
                comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = true; // 260919Cl 追加
                return;
            }
            masterPatternBeforeBuild = MasterPattern; // 261231Cl 追加 (メモリが足りず、開始時に手放していれば null)
        }
        // catch // 261223Cl 変更前
        catch (Exception ex) // 261223Cl 変更
        {
            DisposeMonteCarloCts(); // 260406Cl
            DetachMasterPatternBuildEvents();
            buttonCreateMasterPattern.Enabled = true; // (260327Ch)
            comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = true; // 260919Cl 追加
            buttonStop.Visible = false; // (260327Ch)
            // 261223Cl 追加: 計算を始める前 (方向の配列の確保など) のメモリ不足も、計算中のものと同じ案内にする
            //   (前段の MC のメモリ不足は分割数に依らないので、この案内は出さず、従来どおり投げ直す)
            if (betheStage && IsOutOfMemory(ex)) { ShowMasterPatternFailure(ex, GetSelectedMasterPatternGridSize()); return; }
            throw;
        }

        // trackBarMasterPatternEnergy.Enabled = trackBarMasterPatternDepth.Enabled = false; // 261231Cl 変更前
        if (MasterPattern == null) trackBarMasterPatternEnergy.Enabled = trackBarMasterPatternDepth.Enabled = false; // 261231Cl 変更: 前のものが残っていれば、構築の間も断面を選べる
        // buttonStop.Visible = true; // 260406Cl 旧: MC 開始時から表示済みなのでここでは不要 (Bethe 開始時点で既に表示中)
        toolStripProgressBar.Value = 0;
        // toolStripStatusLabelSummary.Text = "MasterPattern: Starting Bethe calculation"; // 261221Ch 変更前
        toolStripStatusLabelSummary.Text = reusedMonteCarlo ? ReusedMcText : "MasterPattern: Starting Bethe calculation"; // 261221Ch 変更
        // labelMasterPatternInfo.Text = $"Building {GetHemisphereText(request.Hemisphere)} master grid ({request.GridSize} x {request.GridSize})..."; // (260321Ch) 旧案: 単一半球計算を前提にしていた
        // labelMasterPatternInfo.Text = $"Building full sphere master grid ({request.GridSize} x {request.GridSize})..."; // 260406Cl 廃止: Label3へ移動
        toolStripStatusLabelDetail.Text = $"Full sphere, grid {request.GridSize} x {request.GridSize}"; // 260406Cl labelMasterPatternInfo廃止: グリッド情報をLabel3へ
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true);// 260520Cl SetProgress化 (canonical進捗行) // (260327Ch)
        sw1.Restart();
    }

    /// <summary>261212Cl 追加 (作者の決定 12-09 Q3): B 未設定の席に 0.5 Å² を入れて、**元の結晶**に書き込む (利用者が明示に選んだときだけ)。
    /// マスターパターンの構築には要らない (写しの中で補う)。ほかの計算 (STEM・CBED など) にも同じ B を使わせたいときのため</summary>
    private void buttonFillMissingB_Click(object sender, EventArgs e)
    {
        if (masterPatternFileBusy) return; // マスターパターンの保存・読み込みの最中は結晶を変えない (Save・Load と同じ)
        var crystal = Crystal;
        int missing = crystal.Atoms.Count(a => DiffuseScatteringFactor.IsMissing(a.Dsf)), all = crystal.Atoms.Length;
        if (missing == 0) { buttonFillMissingB.Visible = false; return; }
        var message = Localization.Loc(
            // en: $"{missing} of {all} atom sites in \"{crystal.Name}\" have no atomic displacement parameter (B).\n\nOK writes B = 0.5 Å² (isotropic) to these sites of the crystal itself, so every calculation uses it. The master pattern and the Monte Carlo result are cleared; build the master pattern again.\n\nThe master pattern does not need this: the build already uses B = 0.5 Å² for these sites without changing the crystal.", // 261221Ch 変更前
            // ja: $"「{crystal.Name}」の {all} サイトのうち {missing} サイトに、原子変位パラメータ (B) がありません。\n\nOK を押すと、この結晶そのものの該当するサイトに B = 0.5 Å² (等方) を書き込み、すべての計算で使います。マスターパターンと Monte Carlo の結果は消えるので、構築し直してください。\n\nマスターパターンのためだけなら不要です。構築では、結晶を変えずに、これらのサイトに B = 0.5 Å² を使っています。", // 261221Ch 変更前
            // de: $"{missing} von {all} Atomplätzen in „{crystal.Name}“ haben keinen Auslenkungsparameter (B).\n\nOK schreibt B = 0,5 Å² (isotrop) für diese Plätze in den Kristall selbst, sodass jede Berechnung diesen Wert verwendet. Das Master-Pattern und das Monte-Carlo-Ergebnis werden gelöscht; erstellen Sie das Master-Pattern neu.\n\nFür das Master-Pattern ist dies nicht nötig: Die Berechnung verwendet für diese Plätze bereits B = 0,5 Å², ohne den Kristall zu ändern.", // 261221Ch 変更前
            // fr: $"{missing} des {all} sites atomiques de « {crystal.Name} » n'ont pas de paramètre de déplacement atomique (B).\n\nOK écrit B = 0,5 Å² (isotrope) pour ces sites dans le cristal lui-même, de sorte que tous les calculs l'utilisent. Le master pattern et le résultat Monte-Carlo sont effacés ; recréez le master pattern.\n\nLe master pattern n'en a pas besoin : sa création utilise déjà B = 0,5 Å² pour ces sites sans modifier le cristal.", // 261221Ch 変更前
            // es: $"{missing} de {all} sitios atómicos de «{crystal.Name}» no tienen parámetro de desplazamiento atómico (B).\n\nAceptar escribe B = 0,5 Å² (isótropo) en esos sitios del propio cristal, de modo que todos los cálculos lo usen. Se borran el patrón maestro y el resultado de Monte Carlo; vuelva a crear el patrón maestro.\n\nEl patrón maestro no lo necesita: su cálculo ya usa B = 0,5 Å² en esos sitios sin modificar el cristal.", // 261221Ch 変更前
            // pt: $"{missing} de {all} sítios atômicos de \"{crystal.Name}\" não têm parâmetro de deslocamento atômico (B).\n\nOK grava B = 0,5 Å² (isotrópico) nesses sítios do próprio cristal, para que todos os cálculos o usem. O master pattern e o resultado de Monte Carlo são apagados; crie o master pattern novamente.\n\nO master pattern não precisa disso: o cálculo já usa B = 0,5 Å² nesses sítios sem alterar o cristal.", // 261221Ch 変更前
            // it: $"{missing} dei {all} siti atomici di \"{crystal.Name}\" non hanno un parametro di spostamento atomico (B).\n\nOK scrive B = 0,5 Å² (isotropo) per questi siti nel cristallo stesso, così che ogni calcolo lo usi. Il master pattern e il risultato Monte Carlo vengono cancellati; creare di nuovo il master pattern.\n\nPer il master pattern non è necessario: il calcolo usa già B = 0,5 Å² per questi siti senza modificare il cristallo.", // 261221Ch 変更前
            // ru: $"У {missing} из {all} атомных позиций кристалла «{crystal.Name}» не задан параметр атомных смещений (B).\n\nКнопка OK записывает B = 0,5 Å² (изотропный) для этих позиций в сам кристалл, и его будут использовать все расчёты. Мастер-картина и результат Монте-Карло удаляются; создайте мастер-картину заново.\n\nДля мастер-картины это не нужно: расчёт уже использует B = 0,5 Å² для этих позиций, не изменяя кристалл.", // 261221Ch 変更前
            // zhHans: $"“{crystal.Name}”的 {all} 个原子位点中有 {missing} 个没有原子位移参数 (B)。\n\n点击“确定”会将 B = 0.5 Å²（各向同性）写入晶体本身的这些位点，所有计算都将使用该值。主花样和 Monte Carlo 结果将被清除，请重新构建主花样。\n\n仅为主花样则不需要：构建时已对这些位点使用 B = 0.5 Å²，而不改变晶体。", // 261221Ch 変更前
            // zhHant: $"「{crystal.Name}」的 {all} 個原子位點中有 {missing} 個沒有原子位移參數 (B)。\n\n按「確定」會將 B = 0.5 Å²（等向性）寫入晶體本身的這些位點，所有計算都會使用該值。主圖樣與 Monte Carlo 結果將被清除，請重新建立主圖樣。\n\n僅為主圖樣則不需要：建立時已對這些位點使用 B = 0.5 Å²，而不改變晶體。", // 261221Ch 変更前
            // ko: $"\"{crystal.Name}\"의 원자 위치 {all}개 중 {missing}개에 원자 변위 매개변수(B)가 없습니다.\n\n확인을 누르면 결정 자체의 해당 위치에 B = 0.5 Å²(등방성)를 기록하여 모든 계산에서 사용합니다. 마스터 패턴과 Monte Carlo 결과는 지워지므로 마스터 패턴을 다시 생성하십시오.\n\n마스터 패턴만을 위해서라면 필요하지 않습니다. 생성할 때 결정을 바꾸지 않고 이 위치들에 이미 B = 0.5 Å²를 사용합니다."); // 261221Ch 変更前
            en: $"{missing} of {all} atom sites in \"{crystal.Name}\" have no atomic displacement parameter (B).\n\nOK writes B = 0.5 Å² (isotropic) to these sites of the crystal itself, so every calculation uses it. The master pattern will be cleared. Build it again.\n\nThe master pattern does not need this: the build already uses B = 0.5 Å² for these sites without changing the crystal.",
            ja: $"「{crystal.Name}」の {all} サイトのうち {missing} サイトに、原子変位パラメータ (B) がありません。\n\nOK を押すと、この結晶そのものの該当するサイトに B = 0.5 Å² (等方) を書き込み、すべての計算で使います。マスターパターンが消えるので、構築し直してください。\n\nマスターパターンのためだけなら不要です。構築では、結晶を変えずに、これらのサイトに B = 0.5 Å² を使っています。",
            de: $"{missing} von {all} Atomplätzen in „{crystal.Name}“ haben keinen Auslenkungsparameter (B).\n\nOK schreibt B = 0,5 Å² (isotrop) für diese Plätze in den Kristall selbst, sodass jede Berechnung diesen Wert verwendet. Das Master-Pattern wird gelöscht. Erstellen Sie es neu.\n\nFür das Master-Pattern ist dies nicht nötig: Die Berechnung verwendet für diese Plätze bereits B = 0,5 Å², ohne den Kristall zu ändern.",
            fr: $"{missing} des {all} sites atomiques de « {crystal.Name} » n'ont pas de paramètre de déplacement atomique (B).\n\nOK écrit B = 0,5 Å² (isotrope) pour ces sites dans le cristal lui-même, de sorte que tous les calculs l'utilisent. Le master pattern sera effacé. Recréez-le.\n\nLe master pattern n'en a pas besoin : sa création utilise déjà B = 0,5 Å² pour ces sites sans modifier le cristal.",
            es: $"{missing} de {all} sitios atómicos de «{crystal.Name}» no tienen parámetro de desplazamiento atómico (B).\n\nAceptar escribe B = 0,5 Å² (isótropo) en esos sitios del propio cristal, de modo que todos los cálculos lo usen. Se borrará el patrón maestro. Vuelva a crearlo.\n\nEl patrón maestro no lo necesita: su cálculo ya usa B = 0,5 Å² en esos sitios sin modificar el cristal.",
            pt: $"{missing} de {all} sítios atômicos de \"{crystal.Name}\" não têm parâmetro de deslocamento atômico (B).\n\nOK grava B = 0,5 Å² (isotrópico) nesses sítios do próprio cristal, para que todos os cálculos o usem. O master pattern será apagado. Crie-o novamente.\n\nO master pattern não precisa disso: o cálculo já usa B = 0,5 Å² nesses sítios sem alterar o cristal.",
            it: $"{missing} dei {all} siti atomici di \"{crystal.Name}\" non hanno un parametro di spostamento atomico (B).\n\nOK scrive B = 0,5 Å² (isotropo) per questi siti nel cristallo stesso, così che ogni calcolo lo usi. Il master pattern sarà cancellato. Crearlo nuovamente.\n\nPer il master pattern non è necessario: il calcolo usa già B = 0,5 Å² per questi siti senza modificare il cristallo.",
            ru: $"У {missing} из {all} атомных позиций кристалла «{crystal.Name}» не задан параметр атомных смещений (B).\n\nКнопка OK записывает B = 0,5 Å² (изотропный) для этих позиций в сам кристалл, и его будут использовать все расчёты. Мастер-картина будет удалена. Создайте её заново.\n\nДля мастер-картины это не нужно: расчёт уже использует B = 0,5 Å² для этих позиций, не изменяя кристалл.",
            zhHans: $"“{crystal.Name}”的 {all} 个原子位点中有 {missing} 个没有原子位移参数 (B)。\n\n点击“确定”会将 B = 0.5 Å²（各向同性）写入晶体本身的这些位点，所有计算都将使用该值。主花样将被清除，请重新构建。\n\n仅为主花样则不需要：构建时已对这些位点使用 B = 0.5 Å²，而不改变晶体。",
            zhHant: $"「{crystal.Name}」的 {all} 個原子位點中有 {missing} 個沒有原子位移參數 (B)。\n\n按「確定」會將 B = 0.5 Å²（等向性）寫入晶體本身的這些位點，所有計算都會使用該值。主圖樣將被清除，請重新建立。\n\n僅為主圖樣則不需要：建立時已對這些位點使用 B = 0.5 Å²，而不改變晶體。",
            ko: $"\"{crystal.Name}\"의 원자 위치 {all}개 중 {missing}개에 원자 변위 매개변수(B)가 없습니다.\n\n확인을 누르면 결정 자체의 해당 위치에 B = 0.5 Å²(등방성)를 기록하여 모든 계산에서 사용합니다. 마스터 패턴이 삭제됩니다. 다시 생성하세요.\n\n마스터 패턴만을 위해서라면 필요하지 않습니다. 생성할 때 결정을 바꾸지 않고 이 위치들에 이미 B = 0.5 Å²를 사용합니다."); // 261221Ch 変更: 補完後の輸送が同じなら電子は残る
        // 確認の間も主画面は操作できるので、結晶が替わっていたら書き込まない
        if (MessageBox.Show(this, message, buttonFillMissingB.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK || !ReferenceEquals(crystal, Crystal) || masterPatternFileBusy) return;
        crystal.FillMissingB();
        if (crystal.Bethe != null) crystal.Bethe.EigenValues = null; // 回折・像シミュレータの固有解の再利用を捨てる (旧 261104Cl の書き込みと同じ)
        FormMain.Crystal = crystal; // 原子の表の表示を更新し、各フォームへ変更を伝える (SetCrystal で旧いマスターパターンと MC を破棄し、このボタンも隠れる)
    }

    /// <summary>Crystallography.EBSD から届いた進捗を UI 表示へ反映する。</summary>
    private void MasterPattern_EBSD_ProgressChanged(object sender, EBSD.MasterPatternProgressChangedEventArgs e)
    {
        if (skipProgressChangedEvent)
            return; // (260327Ch) ProgressChanged 内の再入を止めて stack overflow を防ぐ

        skipProgressChangedEvent = true; // (260327Ch)
        try
        {
            var sec = sw1.ElapsedMilliseconds / 1000.0;
            var progress = Math.Clamp(e.ProgressPercentage, 0, 100);
            toolStripProgressBar.Value = progress;
            toolStripStatusLabelSummary.Text = $"MasterPattern: {e.UserState}";
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, progress / 100.0, "", TimeSpan.FromSeconds(sec), showRemaining: true);// 260520Cl SetProgress化
            // labelMasterPatternInfo.Text = $"Building {GetHemisphereText(e.Request.Hemisphere)} master grid... {progress}%"; // (260321Ch) 旧案: 単一半球計算を前提にしていた
            // labelMasterPatternInfo.Text = $"Building full sphere master grid... {progress}%"; // 260406Cl 廃止: Label1の進捗%とLabel2のタスク名で代替
            // Application.DoEvents(); // (260327Ch) ProgressChanged 再入の原因になるため停止
        }
        finally
        {
            skipProgressChangedEvent = false; // (260327Ch)
        }
    }

    /// <summary>261223Cl 追加 (MasterPattern_EBSD_Completed から移した): マスターパターンの構築の失敗を画面に出す</summary>
    private void ShowMasterPatternFailure(Exception error, int gridSize)
    {
        // 261223Cl 変更: 描き直しを先にする。DrawMasterPattern2D は空のとき "MasterPattern preview is empty." と書くので、後に呼ぶと失敗の見出しが消えていた
        // UpdateMasterPatternSelectors(); // 261231Cl 変更前 (2 行)
        // DrawMasterPattern2D();
        RedrawAfterUnfinishedBuild(); // 261231Cl 変更
        toolStripStatusLabelSummary.Text = "MasterPattern failed";
        toolStripProgressBar.Value = 0; // 261223Cl 追加: 開始時の失敗では、前段の MC の 100 % が残っていた
        toolStripStatusLabelProgress.Text = $"Failed after {StatusBarHelper.FormatElapsed(sw2.Elapsed)}";
        // toolStripStatusLabelDetail.Text = ""; // 261118Cl 変更前
        // 261118Cl 変更 (codex2 第 7 回・作者の判断「数値の失敗は明示」): 動力学計算の数値の失敗なら、どの電圧・方向・段で止まったかを出す
        // toolStripStatusLabelDetail.Text = e.Error is NumericFailureException numericFailure ? numericFailure.Message : ""; // 261223Cl 変更前
        // 261223Cl 変更: ほかの失敗でも理由を出す。メモリ不足なら、次にすることも書く
        // toolStripStatusLabelDetail.Text = IsOutOfMemory(error) ? string.Format(MasterPatternMemoryText, gridSize) : error.Message; // 261231Cl 変更前
        toolStripStatusLabelDetail.Text = (IsOutOfMemory(error) ? string.Format(MasterPatternMemoryText, gridSize) : error.Message)
            + (MasterPattern != null ? PreviousMasterPatternKeptText : ""); // 261231Cl 変更
        // labelMasterPatternInfo.Text = "MasterPattern build failed."; // 260406Cl 廃止: Label2 "MasterPattern failed" で代替
    }

    /// <summary>261231Cl 追加: 構築の開始時にあったマスターパターン。構築の間に条件が変わって新しいものを捨てるときに戻す</summary>
    private MasterPattern masterPatternBeforeBuild = null;

    /// <summary>261231Cl 追加: 構築が取り消し・失敗・条件の変更で終わったときの描き直し。前のマスターパターンが残っていれば選んだ断面はそのままにし、
    /// パターンだけを描き直す (前段の MC で BSE の分布が新しくなっている)</summary>
    private void RedrawAfterUnfinishedBuild()
    {
        if (MasterPattern == null)
        {
            UpdateMasterPatternSelectors();
            DrawMasterPattern2D();
        }
        Draw(); // マスターパターンが無ければ、主画面に残っている前のパターンの画像を消す (メモリが足りず、開始時に手放したとき)
    }

    /// <summary>Crystallography.EBSD 側の build 完了通知を受け、selector と preview を更新する。</summary>
    private void MasterPattern_EBSD_Completed(object sender, EBSD.MasterPatternCompletedEventArgs e)
    {
        DetachMasterPatternBuildEvents();
        buttonCreateMasterPattern.Enabled = true;
        comboBoxMonteCarloDepthMode.Enabled = numericBoxAmorphousLayer.Enabled = flowLayoutPanelPhosphorWeight.Enabled = true; // 260919Cl 追加
        buttonStop.Visible = false;
        var sec = sw1.ElapsedMilliseconds / 1000.0;
        var previous = masterPatternBeforeBuild; // 261231Cl 追加 (次の行も)
        masterPatternBeforeBuild = null;

        if (e.Error != null)
        {
            ShowMasterPatternFailure(e.Error, e.Request?.GridSize ?? GetSelectedMasterPatternGridSize()); // 261223Cl 変更: 構築の開始時の失敗と共用するため、メソッドへ移した
            return;
        }

        if (e.Cancelled || e.MasterPattern == null)
        {
            // UpdateMasterPatternSelectors(); // 261223Cl 変更: 失敗のときと同じ理由で、描き直しを先にする // 261231Cl 変更前 (2 行)
            // DrawMasterPattern2D();
            RedrawAfterUnfinishedBuild(); // 261231Cl 変更
            toolStripStatusLabelSummary.Text = "MasterPattern cancelled";
            toolStripProgressBar.Value = 0; // 261223Cl 追加
            toolStripStatusLabelProgress.Text = $"Stopped after {StatusBarHelper.FormatElapsed(sw2.Elapsed)}";
            // toolStripStatusLabelDetail.Text = ""; // 261105Cl 変更前
            // 261105Cl 変更 (監査 N5): 結晶・電圧の変更で止めた (SetCrystal・電圧の変更) ときは理由を出す
            // toolStripStatusLabelDetail.Text = MasterPatternBasisIsCurrent ? "" : "Stopped because the crystal or the accelerating voltage was changed. Build the master pattern again."; // 261231Cl 変更前
            toolStripStatusLabelDetail.Text = MasterPattern != null ? PreviousMasterPatternKeptText.TrimStart() // 261231Cl 変更
                : MasterPatternBasisIsCurrent ? "" : "Stopped because the crystal or the accelerating voltage was changed. Build the master pattern again.";
            // labelMasterPatternInfo.Text = "MasterPattern build was cancelled."; // 260406Cl 廃止: Label2 "MasterPattern cancelled" で代替
            return;
        }

        // 261105Cl 追加 (監査 #15): 構築中に結晶 (または電圧) が替わっていたら使わずに破棄する。窓を閉じている間は SetCrystal が呼ばれず構築が最後まで走る。
        //   開いていても、停止の要求が plane 変換の終わり際に間に合わないと旧結晶の MasterPattern がここへ届く
        // if (!MasterPatternBasisIsCurrent) // 261221Ch 変更前
        if (!MasterPatternBasisIsCurrent || runningInputs != CaptureEbsdInputs() || lastSample == null) // 261221Ch 変更
        {
            masterPatternEbsd.ClearMasterPattern();
            if (previous != null && MasterPatternBasisIsCurrent) masterPatternEbsd.SetMasterPattern(previous); // 261231Cl 追加: 結晶と電圧が同じなら、前のものへ戻す
            // UpdateMasterPatternSelectors(); // 261231Cl 変更前 (2 行)
            // DrawMasterPattern2D();
            RedrawAfterUnfinishedBuild(); // 261231Cl 変更
            toolStripStatusLabelSummary.Text = "MasterPattern discarded";
            toolStripStatusLabelProgress.Text = $"Stopped after {StatusBarHelper.FormatElapsed(sw2.Elapsed)}";
            // toolStripStatusLabelDetail.Text = "The crystal or the accelerating voltage was changed during the build. Build the master pattern again."; // 261221Ch 変更前
            // toolStripStatusLabelDetail.Text = InputsChangedText; // 261221Ch 変更 // 261231Cl 変更前
            toolStripStatusLabelDetail.Text = InputsChangedText + (MasterPattern != null ? PreviousMasterPatternKeptText : ""); // 261231Cl 変更
            return;
        }

        // masterPatternInfo = MasterPatternFileInfo.FromBuildRequest(e.Request, Voltage, $"ReciPro {Application.ProductVersion}"); //260921Cl 追加: 保存用に作成条件を控える // 261110Cl 変更前
        // 261221Ch 追加: 手動の軸でも表示モードにかかわらず、マスターと分布を同じ格子にそろえる。
        EnsureMcDistributionMatchesMasterPattern();
        masterPatternInfo = MasterPatternFileInfo.FromBuildRequest(e.Request, Voltage, $"ReciPro {Application.ProductVersion}", e.MasterPattern);
        // 261110Cl 追加: ビーム選択の方式 (新方式を要求して従来へ戻ったら理由も) を状態の行に出す
        string beamSelectionNote = e.MasterPattern.BeamSelectionUsed == nameof(BetheMethod.EbsdBeamSelectionMethod.DressedTail)
            ? $", weak-beam correction: {(e.MasterPattern.BeamSelectionSettingsVersion.EndsWith("-light", StringComparison.Ordinal) ? "light" : "detailed")} ({e.MasterPattern.BeamSelectionSettingsVersion})" // 270101Cl 変更: 画面の名前にそろえる (旧 "beam selection: dressed tail")
            : e.MasterPattern.BeamSelectionRequested == nameof(BetheMethod.EbsdBeamSelectionMethod.DressedTail)
                ? $", weak-beam correction: not used ({e.MasterPattern.BeamSelectionFallbackReason})" : ""; // 270101Cl 変更
        var totalSec = sw2.ElapsedMilliseconds / 1000.0;
        var monteCarloSec = masterPatternMonteCarloElapsedMilliseconds / 1000.0;
        //260921Cl 変更: 「画面を使える状態にする」部分を ActivateMasterPattern へ切り出し、ファイルからの読み込みと共有する (処理と順序は同一)
        // ActivateMasterPattern("MasterPattern completed", // 261221Ch 変更前
        ActivateMasterPattern(reusedMonteCarlo ? ReusedMcText : "MasterPattern completed", // 261221Ch 変更
            // $"Total {totalSec:f2} s (MC {monteCarloSec:f2} s, Bethe {sec:f2} s), {e.Request.GridSize} x {e.Request.GridSize}, full sphere, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths", // 261110Cl 変更前
            // $"Total {totalSec:f2} s (MC {monteCarloSec:f2} s, Bethe {sec:f2} s), {e.Request.GridSize} x {e.Request.GridSize}, full sphere, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths{beamSelectionNote}", // 261110Cl: ビーム選択の方式 // 261221Ch 変更前
            $"Total {totalSec:f2} s ({(reusedMonteCarlo ? "" : $"MC {monteCarloSec:f2} s, ")}Bethe {sec:f2} s), {e.Request.GridSize} x {e.Request.GridSize}, full sphere, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths{beamSelectionNote}", // 261221Ch 変更: 再集計の時間を輸送と表示しない
            TimeSpan.FromSeconds(totalSec));
    }

    // 261110Cl 追加 (作者の判断 2026-11-10「欄を使えるようにする」): 「回折波の数」の欄は、従来の方式では最大の Bloch 波の数、新方式では E1 の基準の本数 N (既定 300)。
    //   方式を切り替えたら、それぞれの値を覚えて入れ替える (従来の既定 32 のまま新方式で解かない)。どちらの値もレジストリには保存しない (従来どおり)
    // 261231Cl 変更 (作者の決定 2026-12-31): 11-15 から隠していた 2 つのチェックボックスを、1 つの選択欄 (なし / 軽量 / 詳細) にして研究用に出す。既定は「なし」(従来の方式)
    //   非局所吸収と、非局所の後方散乱源を使わない計算には対応しないので、その間は欄を使えなくして「なし」として扱う
    int legacyMaxNumOfG = -1, dressedTailMaxNumOfG = BetheMethod.DressedTailDefaults.N;
    /// <summary>261231Cl 追加: いま効いている弱い回折波の補正 (0 = なし、1 = 軽量、2 = 詳細)</summary>
    private int weakBeamMode;

    /// <summary>261231Cl 追加: 弱い回折波の補正を切り替え、本数の欄を入れ替える (軽量では 32 に固定)</summary>
    private void comboBoxWeakBeamCorrection_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool available = !checkBoxNonLocalAbsorption.Checked && checkBoxTDSBackground.Checked;
        comboBoxWeakBeamCorrection.Enabled = available;
        int mode = available ? Math.Max(0, comboBoxWeakBeamCorrection.SelectedIndex) : 0;
        if (mode == weakBeamMode) return;
        if (weakBeamMode == 0) legacyMaxNumOfG = numericBoxMaxNumOfG.ValueInteger;
        else if (weakBeamMode == 2) dressedTailMaxNumOfG = numericBoxMaxNumOfG.ValueInteger;
        weakBeamMode = mode;
        numericBoxMaxNumOfG.Value = mode switch { 0 => legacyMaxNumOfG, 1 => BetheMethod.DressedTailLight.N, _ => dressedTailMaxNumOfG };
        numericBoxMaxNumOfG.Enabled = mode != 1;
        // 261110Cl 追加 (codex2 第 32 回): 表示中のマスターパターンが別の方式で作られていれば、作り直すまで切り替えが効かないことを知らせる
        string want = mode != 0 ? nameof(BetheMethod.EbsdBeamSelectionMethod.DressedTail) : nameof(BetheMethod.EbsdBeamSelectionMethod.Legacy);
        if (MasterPattern != null && MasterPattern.BeamSelectionUsed != want)
            toolStripStatusLabelDetail.Text = Localization.Loc( // 261231Cl 変更: 11 言語に
                en: "The displayed master pattern was built with a different weak-beam correction. Build it again to apply the change.",
                ja: "表示中のマスターパターンは、弱い回折波の補正が違います。変更を反映するには、もう一度構築してください。",
                de: "Das angezeigte Master-Pattern wurde mit einer anderen Korrektur schwacher Strahlen erstellt. Zum Übernehmen neu erstellen.",
                fr: "Le master pattern affiché a été construit avec une autre correction des faisceaux faibles. Reconstruisez-le pour appliquer la modification.",
                es: "El patrón maestro mostrado se construyó con otra corrección de haces débiles. Constrúyalo de nuevo para aplicar el cambio.",
                pt: "O padrão mestre exibido foi construído com outra correção de feixes fracos. Construa-o novamente para aplicar a alteração.",
                it: "Il master pattern visualizzato è stato costruito con un'altra correzione dei fasci deboli. Ricostruirlo per applicare la modifica.",
                ru: "Показанный мастер-паттерн построен с другим учётом слабых пучков. Постройте его заново, чтобы применить изменение.",
                zhHans: "当前显示的主花样是用不同的弱衍射束修正构建的。请重新构建以应用更改。",
                zhHant: "目前顯示的主圖樣是以不同的弱繞射束修正建立的。請重新建立以套用變更。",
                ko: "표시 중인 마스터 패턴은 다른 약한 회절파 보정으로 만든 것입니다. 변경을 적용하려면 다시 만드십시오.");
    }

    /// <summary>260921Cl 追加 (MasterPattern_EBSD_Completed から切り出し): 新しい MasterPattern を画面で使える状態にする (構築完了・ファイル読み込みの共通部)。</summary>
    private void ActivateMasterPattern(string summary, string detail, TimeSpan elapsed)
    {
        composedPatternCache = default; //260725Ch: 完成前の MasterPattern を保持するキャッシュを明示的に破棄
        // 260919Cl 追加 (codex 助言): 原子変位パラメータ未設定 (B=0) の原子があると吸収ポテンシャル U' がゼロ (吸収なし・非局所源ゼロ・再注入ゼロ) なので明示する。DB の初期結晶は Dsf が空のものが多い。
        //   後続の DrawMasterPattern2D が preview 行でステータスを上書きするので、文字列はフィールドに持ち両方の行に付ける (ハーネス実測: 完了行は数百 ms で消えていた)
        // int sitesWithoutB = Crystal.Atoms.Count(a => (a.Dsf?.BisoEffective ?? 0) <= 0); // 261104Cl 変更前
        // int sitesWithoutB = Crystal.Atoms.Count(a => (a.Dsf?.BisoEffective ?? 0) <= 0 && a.Dsf is not { UseIso: false, IsZero: false }); // 261104Cl 変更: 構築前の確認と同じ判定 (Bij 入力済みの異方性サイトは「B 未設定」と言わない)
        // masterPatternBWarning = sitesWithoutB > 0 ? $" | WARNING: {sitesWithoutB} atom site(s) have B = 0 (no absorption). Set the atomic displacement parameter B." : ""; // 261104Cl 変更前
        // masterPatternBWarning = sitesWithoutB > 0 ? $"WARNING: B = 0 at {sitesWithoutB} atom site(s) (no absorption). Set B in the atom list of the main window. | " : ""; // 261104Cl 変更: 文頭に置く形へ (切れても先頭が残るよう要点を前に)
        // 261212Cl 変更 (Q3): 構築は B 未設定の席を 0.5 Å² で補うので、補ったことを知らせる (席の名前は .rpmp に残る)。補った記録の無いファイルを B 未設定の結晶に読み込んだときだけ警告
        int sitesWithoutB = Crystal.Atoms.Count(a => DiffuseScatteringFactor.IsMissing(a.Dsf));
        masterPatternBWarning = MasterPattern.AssumedB != "" ? BNotice(MasterPattern.AssumedB)
            : sitesWithoutB > 0 ? $"WARNING: B is not set at {sitesWithoutB} atom site(s), and this master pattern has no record of the value used. Build it again. | " : "";
        InvalidateIndexingResults(); //260725Ch: 新しい MasterPattern に対して旧候補・実行中探索を適用させない
        UpdateMasterPatternSelectors();
        trackBarMasterPatternDepth.Value = MasterPattern.Depths.Length / 2; // 260725Ch: build直後は低コントラストな最小depthではなく中央付近を初期表示
        DrawMasterPattern2D();
        Draw(); // (260327Ch) 描画更新で他ラベルが書き換わる前に済ませ、最後に MasterPattern 用の status を上書きする
        toolStripProgressBar.Value = 100;
        //toolStripStatusLabelSummary.Text = "MasterPattern completed"; //260921Cl 変更前 (引数化)
        toolStripStatusLabelSummary.Text = summary;
        //var totalSec = sw2.ElapsedMilliseconds / 1000.0; //260921Cl: 呼び出し側へ
        //var monteCarloSec = masterPatternMonteCarloElapsedMilliseconds / 1000.0;
        //StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", TimeSpan.FromSeconds(totalSec));// 260520Cl SetProgress化 (完了) //260921Cl 変更前
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", elapsed);
        // toolStripStatusLabelDetail.Text = $"Total {totalSec:f2} s (Monte Carlo {monteCarloSec:f2} s, MasterPattern {sec:f2} s, {e.Request.GridSize} x {e.Request.GridSize}, full sphere)"; // 260406Cl 旧: energies/depths 情報を統合
        //toolStripStatusLabelDetail.Text = $"Total {totalSec:f2} s (MC {monteCarloSec:f2} s, Bethe {sec:f2} s), {e.Request.GridSize} x {e.Request.GridSize}, full sphere, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths"; // 260406Cl labelMasterPatternInfo廃止: energies/depths をLabel3へ統合 //260921Cl 変更前 (引数化)
        // toolStripStatusLabelDetail.Text = detail; // 261104Cl 変更前
        // int sitesWithoutB = Crystal.Atoms.Count(a => (a.Dsf?.BisoEffective ?? 0) <= 0); // 260919Cl 変更前: ここで計算・追記していたが直後の preview 行に潰されていた
        // if (sitesWithoutB > 0) toolStripStatusLabelDetail.Text += $" | WARNING: {sitesWithoutB} atom site(s) have B = 0 (no absorption). Set the atomic displacement parameter B.";
        // toolStripStatusLabelDetail.Text += masterPatternBWarning; // 260919Cl 変更: フィールド化 (上で算出) // 261104Cl 変更前
        toolStripStatusLabelDetail.Text = masterPatternBWarning + detail; // 261104Cl 変更: B=0 警告を文頭へ
        // labelMasterPatternInfo.Text = $"Ready: {GetHemisphereText(e.Request.Hemisphere)}, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths."; // (260321Ch) 旧案
        // labelMasterPatternInfo.Text = $"Ready: full sphere, {MasterPattern?.Energies.Length ?? 0} energies, {MasterPattern?.Depths.Length ?? 0} depths."; // 260406Cl 廃止: Label3へ統合

        // 260325Cl 追加: MasterPattern 完了時に groupBoxOutput を有効化し、trackbar を同期する
        // tabPageOutputParameter.Enabled = true; // 261105Cl 変更前
        flowLayoutPanelColorScale.Enabled = flowLayoutPanelBrightness.Enabled = flowLayoutPanelWithBseDistribution.Enabled = true; // 261105Cl 変更 (監査 F16): 構築まで無効にしているのは表示の欄だけ (SetCrystal)
        tabControlPatternSettings.SelectedTab = tabPageOutputParameter; // 260725Ch: build直後は出力設定を前面へ
        checkBoxShowDyanmicalEBSD.Enabled = true; // 260724Cl 追加: dynamical EBSD の表示切替も MasterPattern 構築後に解禁
        trackBarOutputEnergy.Maximum = Math.Max(0, MasterPattern.Energies.Length - 1);
        trackBarOutputThickness.Maximum = Math.Max(0, MasterPattern.Depths.Length - 1);
        trackBarOutputEnergy.Value = trackBarOutputThickness.Value = 0;
        numericBoxEnergy.Value = MasterPattern.Energies.Length > 0 ? MasterPattern.Energies[0] : 0;
        numericBoxDepth.Value = MasterPattern.Depths.Length > 0 ? MasterPattern.Depths[0] : 0;

    }

    /// <summary>260921Cl 追加: 今の MasterPattern の作成条件 (構築完了時または読み込み時に設定)。保存するファイルのヘッダになる</summary>
    private MasterPatternFileInfo masterPatternInfo = null;

    /// <summary>261105Cl 追加 (監査 #15): 今の MasterPattern (構築中ならその構築) を作った結晶の指紋 (<see cref="MasterPatternFile.CrystalFingerprint"/>:
    /// 格子定数・空間群・原子の Z/座標/占有率/B) と加速電圧 (kV)。構築の開始時とファイルの読み込み時に控え、窓を開き直したとき・構築の完了時に今の結晶・電圧と比べる。
    /// <see cref="masterPatternInfo"/> は完了時にしか作らないので、構築中の照合にはこちらを使う</summary>
    private (string CrystalFingerprint, double VoltageKeV) masterPatternBasis = ("", double.NaN);

    /// <summary>261105Cl 追加 (監査 #15): <see cref="masterPatternBasis"/> が今の結晶・加速電圧と同じか (名前・色・方位だけの違いは同じとみなす)</summary>
    private bool MasterPatternBasisIsCurrent => Crystal != null && masterPatternBasis == (MasterPatternFile.CrystalFingerprint(Crystal), Voltage);

    /// <summary>260921Cl 追加: 今の MasterPattern をファイルへ保存する (<see cref="MasterPatternFile"/>)。</summary>
    internal bool SaveMasterPatternTo(string path)
    {
        // if (MasterPattern == null) { toolStripStatusLabelSummary.Text = "No MasterPattern to save"; return false; } // 261221Ch 変更前
        // 261221Ch 追加: 読込・構築の途中や無効化されたマスターを新しい条件で保存しない。
        if (monteCarloCts != null || masterPatternEbsd.IsBuilding || !MasterPatternBasisIsCurrent || MasterPattern == null)
        { toolStripStatusLabelSummary.Text = "No MasterPattern to save"; return false; }
        // var info = masterPatternInfo ?? new MasterPatternFileInfo // 261124Cl 変更前: 画面の記録 (masterPatternInfo) そのものを保存が書き換えていた (失敗しても)
        var info = masterPatternInfo?.Clone() ?? new MasterPatternFileInfo // 261124Cl 変更 (codex2 査読 中 4): 写しに書いて保存する
        {
            CrystalName = Crystal.Name ?? "", CrystalFingerprint = MasterPatternFile.CrystalFingerprint(Crystal), BeamEnergyKeV = Voltage,
            Creator = $"ReciPro {Application.ProductVersion}", Note = "Build conditions were not recorded.",
        };
        // 261124Cl 追加 (形式 v2): 結晶を同梱する。構築したパターンは構築時に入っている。v1 から読んだパターンは入っていないので、指紋が今の結晶と同じときだけ今の結晶を入れる
        // if (string.IsNullOrEmpty(info.CrystalData) && Crystal != null && info.CrystalFingerprint == MasterPatternFile.CrystalFingerprint(Crystal)) // 261231Cl 変更前
        // 261231Cl 変更: 指紋の形が今と違う旧いファイルも、読み込みと同じ照合で比べる (旧: 開いて保存し直しても、結晶と電子が入らなかった。下の withElectrons も)
        bool matches = Crystal != null && MasterPatternFile.CheckCompatibility(info, Crystal, Voltage) == null;
        if (string.IsNullOrEmpty(info.CrystalData) && matches)
            info.CrystalData = Convert.ToBase64String(Crystal2.Serialize(Crystal.ToCrystal2()));
        var sw = Stopwatch.StartNew();
        try
        {
            toolStripStatusLabelSummary.Text = "Saving MasterPattern..."; statusStripMain.Refresh();
            //MasterPatternFile.Save(MasterPattern, path, info); //260921Cl 変更前: MC の電子も一緒に保存する (読み込み時に MC をやり直さない・乱数の揺らぎを入れない)
            // bool withElectrons = BSEs is { Length: > 0 } && double.IsFinite(bsesSampleTilt); // 261124Cl 変更前
            // if (withElectrons) { info.McSampleTiltRad = bsesSampleTilt; info.McEnergyThresholdKeV = EnergyThreshold; info.McIncidentCount = BackscatterMonteCarloLoopCount; }
            // 261124Cl 変更 (codex2 査読 中 4): 電子はこのパターンと同じ結晶・電圧で作ったものだけを入れ、来歴は電子を作ったときの条件 (bsesMcConditions) を書く
            // bool withElectrons = BSEs is { Length: > 0 } && double.IsFinite(bsesSampleTilt) && bsesBasis == masterPatternBasis; // 261124Cl 変更前 (同日)
            // bool withElectrons = BSEs is { Length: > 0 } && double.IsFinite(bsesSampleTilt) && bsesBasis == (info.CrystalFingerprint, info.BeamEnergyKeV); // 261124Cl 変更前 (同日、2 往復目)
            // bool withElectrons = BSEs is { Length: > 0 } && double.IsFinite(bsesSampleTilt) // 261221Ch 変更前
                // && (bsesMcConditions.CrystalFingerprint, bsesMcConditions.VoltageKeV) == (info.CrystalFingerprint, info.BeamEnergyKeV); // 261124Cl 変更 (3 往復目 中 1): 見出しの結晶・電圧で作った電子だけ (電子の来歴で照らす) // 261221Ch 変更前
            // if (withElectrons) { info.McSampleTiltRad = bsesSampleTilt; info.McEnergyThresholdKeV = bsesMcConditions.EnergyThresholdKeV; info.McIncidentCount = bsesMcConditions.IncidentCount; } // 261221Ch 変更前
            // 261221Ch 変更: 保存時の画面の値を電子の来歴に転記しない。電子と条件を必ず同じ組で保存。
            bool withElectrons = lastSample != null && lastSample.Key == CaptureEbsdInputs().Transport
                // && bsesBasis == (info.CrystalFingerprint, info.BeamEnergyKeV); // 261231Cl 変更前
                && matches && bsesBasis == masterPatternBasis; // 261231Cl 変更
            info.McTransport = withElectrons ? lastSample.Key : null;
            if (withElectrons) { info.McSampleTiltRad = bsesSampleTilt; info.McEnergyThresholdKeV = lastSample.Key.CutoffKeV; info.McIncidentCount = lastSample.Completed; }
            else { info.McSampleTiltRad = double.NaN; info.McEnergyThresholdKeV = double.NaN; info.McIncidentCount = 0; } // 電子を入れないときは来歴も空に (読み込んだファイルの来歴を残さない)
            MasterPatternFile.Save(MasterPattern, path, info, withElectrons ? BSEs : null);
            toolStripStatusLabelSummary.Text = "MasterPattern saved";
            toolStripStatusLabelDetail.Text = $"{path} ({new System.IO.FileInfo(path).Length / 1048576.0:f0} MB, {StatusBarHelper.FormatElapsed(sw.Elapsed)}{(withElectrons ? "" : ", without the Monte Carlo electrons")})"; // 261231Cl 電子を入れなかったことを追加
            return true;
        }
        catch (Exception ex) //書けない場所・容量不足でアプリを落とさない
        {
            toolStripStatusLabelSummary.Text = "Save failed";
            toolStripStatusLabelDetail.Text = ex.Message;
            return false;
        }
    }

    /// <summary>260921Cl 追加: ファイルから MasterPattern を読み込み、画面を構築完了時と同じ状態にする。
    /// 261221Ch 変更: 電子列の輸送条件と完了数が確認できる場合だけ、読み込んだ格子に再ビニングする。
    /// それ以外は MC からやり直す。</summary>
    /// <param name="allowMismatch">false (既定) なら、今の結晶・電圧と作成条件が違うファイルは読み込まない</param>
    /// <param name="preloaded">261124Cl 追加 (codex2 査読 高 4): 呼び手が既に読み終えた中身 (null ならここで読む)。結晶・電圧を切り替える前に本体を読み切って確かめるため</param>
    // internal async Task<bool> LoadMasterPatternFromAsync(string path, bool allowMismatch = false) // 261124Cl 旧シグネチャ
    internal async Task<bool> LoadMasterPatternFromAsync(string path, bool allowMismatch = false, MasterPatternFileContent preloaded = null)
    {
        // if (masterPatternEbsd.IsBuilding || FormMain?.Crystal == null) return false; // 261221Ch 変更前
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null || FormMain?.Crystal == null) return false; // 261221Ch 変更
        var loadInputs = CaptureEbsdInputs(); // 261221Ch 追加
        var sw = Stopwatch.StartNew();
        toolStripStatusLabelSummary.Text = "Loading MasterPattern...";
        // toolStripStatusLabelDetail.Text = path; // 261124Cl 変更前
        // 261124Cl 変更 (作者決定 11-24): 本体 (約 1 GB) を読む間、見出しの条件 (結晶・電圧・格子) を見せる (見本の画像は入れない)
        try
        {
            var head = MasterPatternFile.ReadInfo(path);
            toolStripStatusLabelDetail.Text = $"{System.IO.Path.GetFileName(path)}: {head.CrystalName}, {head.BeamEnergyKeV:g6} keV"
                + (head.GridSize > 0 ? $", grid {head.GridSize}, {head.Energies.Length} energies, {head.Depths.Length} depths" : "")
                + $", {head.BackscatteredElectronCount:N0} MC electrons";
        }
        catch (Exception) { toolStripStatusLabelDetail.Text = path; } // 読めない見出しは、下の本体の読み込みが理由を出す
        MasterPattern mp; MasterPatternFileInfo info; EbsdBackscatteredElectron[] electrons;
        // try { (mp, info, electrons) = await Task.Run(() => MasterPatternFile.Load(path)); } // 261124Cl 変更前
        try { (mp, info, electrons) = preloaded ?? await Task.Run(() => MasterPatternFile.Load(path)); } // 261124Cl 変更: 読み終えた中身があればそれを使う
        catch (Exception ex)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern load failed";
            toolStripStatusLabelDetail.Text = ex.Message;
            return false;
        }
        if (mp.GridSize < 2) // 261124Cl 追加 (codex2 査読 4 往復目 中 1): ファイルとしては読めても、EBSD の描画は GridSize < 2 で例外になる。差し替えの前に断る
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = $"The grid of the file ({mp.GridSize}) is too small to display.";
            return false;
        }
        // 261105Cl 追加 (監査 F 追加 b): ファイルを読んでいる間に構築・Calc BSE が始まっていたら差し込まない (構築中は SetMasterPattern も拒む。MC の最中だと MC の結果と取り合う)
        if (Crystal == null || loadInputs != CaptureEbsdInputs()) // 261221Ch 追加
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = InputsChangedText;
            return false;
        }
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = "A calculation was started while the file was being read. Load it again when it has finished.";
            return false;
        }
        var problem = MasterPatternFile.CheckCompatibility(info, Crystal, Voltage);
        if (problem != null && !allowMismatch)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = problem;
            return false;
        }
        if (!masterPatternEbsd.SetMasterPattern(mp)) return false;
        composedPatternCache = default; patternComposer.ReleaseMasterPattern(); // 261223Cl 追加: 差し替える前の平面を手放す
        masterPatternInfo = info;
        masterPatternBasis = (MasterPatternFile.CrystalFingerprint(Crystal), Voltage); // 261105Cl 追加 (監査 #15): 読み込んだ時点の結晶・電圧に対するもの (allowMismatch で読み込んだときも、以後の結晶・電圧の変更で破棄できるように)

        // bool reuseElectrons = electrons is { Length: > 0 } && Math.Abs(info.McSampleTiltRad - SmpTilt) < 1E-9 && Math.Abs(info.McEnergyThresholdKeV - EnergyThreshold) < 1E-9; // 261221Ch 変更前
        // 261221Ch 変更: 傾斜と打ち切りだけでは不十分。記録のない旧ファイルは MC からやり直す。
        var restored = EbsdElectronSample.FromFile(info, electrons, loadInputs.Transport, BackscatterMonteCarloLoopCount);
        bool reuseElectrons = restored != null;
        bool mcCompleted = false; // 261124Cl 追加 (codex2 査読 中 3): 読み込みの後の MC が最後まで済んだか (止めた・失敗したら BSE の重みなし)
        string mcFailure = null; // 261124Cl 追加 (codex2 査読 2 往復目 中 3): MC が例外で止まった理由
        // 261124Cl 追加 (codex2 査読 4 往復目 中 3): メモリ不足は後始末して続けず投げ直す (判定は IsOutOfMemory。261223Cl: 構築の失敗の表示と共用するため、クラスのメソッドへ移した)
        // 261124Cl 追加 (codex2 査読 3 往復目 中 4): MC・電子の後処理が失敗したときの後始末 (2 つの道で共用)。電子・分布・極点図・両グラフを捨て、BSE の重みなしの表示へ進む
        void DropMc(string why)
        {
            mcFailure = why;
            // BSEs = []; bsesSampleTilt = double.NaN; bsesBasis = ("", double.NaN); mcDistribution = null; // 261221Ch 変更前
            lastSample = null; bsesBasis = ("", double.NaN); mcDistribution = null; // 261221Ch 変更
            poleFigureControl.Vectors = [];
            graphControlEnergyProfile.ClearProfile();
            graphControlDepthProfile.ClearProfile();
        }
        if (reuseElectrons)
        {
            // BSEs = electrons; // 261221Ch 変更前
            // bsesSampleTilt = info.McSampleTiltRad; // 261221Ch 変更前
            // bsesBasis = masterPatternBasis; // 261105Cl 追加 (監査 F 追加 c): 読み込んだパターンと同じ結晶・電圧 (互換を確かめて読み込んだもの) // 261221Ch 変更前
            // bsesMcConditions = (info.McIncidentCount, info.McEnergyThresholdKeV, info.CrystalFingerprint, info.BeamEnergyKeV); // 261124Cl 追加 (codex2 査読 中 4、3 往復目 中 1): 使い回した電子の来歴はファイルのもの // 261221Ch 変更前
            lastSample = restored; // 261221Ch 変更
            bsesBasis = masterPatternBasis;
            try // 261124Cl 追加 (3 往復目 中 4): 後処理の失敗でも読み込みの完了へ進む
            {
            RebinMcDistribution(allowCreate: true); //読み込んだパターンの格子・今の源深さモード・非晶質層・蛍光体重みで分布を作る
            var poleFigureRotation = M3.CreateRotationX(bsesSampleTilt); //MC 完了時 (RunMonteCarloAndSetRangesAsync) と同じ後処理
            poleFigureControl.Vectors = [.. BSEs.Select(e => new V4(poleFigureRotation * e.Vec, e.Energy))];
            CalcStatistics();
            }
            catch (Exception ex) when (!IsOutOfMemory(ex)) { reuseElectrons = false; DropMc(ex.Message); }
        }
        else
        {
            buttonCreateMasterPattern.Enabled = false; //MC 中の多重起動を防ぐ (構築ボタンと同じ扱い)
            // try { await RunMonteCarloAndSetRangesAsync(statusPrefix: "MasterPattern (loaded)"); } //失敗しても BSE 重み無しの表示はできるので続ける // 261105Cl 変更前
            // finally { buttonCreateMasterPattern.Enabled = true; }
            // 261105Cl 変更 (監査 F 追加 b): 構築の MC と同じく取り消し可能にする。SetCrystal・電圧の変更・Stop が止められ、Calc BSE とも重ならない (monteCarloCts を見る)
            // 261124Cl 追加 (codex2 査読 中 3): 手元の電子は使わないので先に捨てる。MC を止めたとき・失敗したときに、前の電子で新しいパターンを重み付けし、その電子を保存してしまわないため
            // BSEs = []; // 261221Ch 変更前
            // bsesSampleTilt = double.NaN; // 261221Ch 変更前
            lastSample = null; // 261221Ch 変更
            electrons = []; preloaded = null; // 261221Ch 追加: 不採用の電子列は保持しない
            bsesBasis = ("", double.NaN);
            mcDistribution = null;
            poleFigureControl.Vectors = []; // SetCrystal の破棄と同じく BSE 分布の表示も消す (MC が済めば作り直される)
            graphControlEnergyProfile.ClearProfile();
            graphControlDepthProfile.ClearProfile();
            monteCarloCts = new System.Threading.CancellationTokenSource();
            buttonStop.Visible = true;
            // try { await RunMonteCarloAndSetRangesAsync(statusPrefix: "MasterPattern (loaded)", cancellationToken: monteCarloCts.Token); } //失敗しても BSE 重み無しの表示はできるので続ける // 261124Cl 変更前: 結果を捨てていた
            try { mcCompleted = await RunMonteCarloAndSetRangesAsync(statusPrefix: "MasterPattern (loaded)", cancellationToken: monteCarloCts.Token); } //失敗しても BSE 重み無しの表示はできるので続ける (261124Cl: 結果を表示に使う)
            catch (Exception ex) when (!IsOutOfMemory(ex)) // 261124Cl 追加 (codex2 査読 2 往復目 中 3): MC の例外でも、差し替えたパターンの表示へ進む (途中の電子・分布は捨てる)
            {
                mcCompleted = false;
                DropMc(ex.Message); // 261124Cl (3 往復目 中 4): 極点図・グラフも捨てる (旧: 電子・分布だけ)
            }
            finally { DisposeMonteCarloCts(); buttonStop.Visible = false; buttonCreateMasterPattern.Enabled = true; }
            // 261105Cl 追加 (監査 F 追加 b): MC の間に結晶・電圧が替わると、SetCrystal が読み込んだ MasterPattern を破棄している (MasterPattern = null)。
            //   以前はそのまま ActivateMasterPattern へ進んで MasterPattern.Depths で NullReferenceException だった。窓を閉じていて SetCrystal が呼ばれなかったときは
            //   MasterPattern は残るが今の結晶・電圧のものではないので、どちらも SetCrystal と同じ状態にして読み込みをやめる
            // if (!ReferenceEquals(MasterPattern, mp) || !MasterPatternBasisIsCurrent) // 261221Ch 変更前
            if (!ReferenceEquals(MasterPattern, mp) || !MasterPatternBasisIsCurrent || (!mcCompleted && loadInputs != CaptureEbsdInputs())) // 261221Ch 変更
            {
                SetCrystal();
                toolStripStatusLabelSummary.Text = "MasterPattern discarded";
                // toolStripStatusLabelDetail.Text = "The crystal or the accelerating voltage was changed while the master pattern was being loaded. Load it again."; // 261221Ch 変更前
                toolStripStatusLabelDetail.Text = InputsChangedText; // 261221Ch 変更
                return false;
            }
        }
        // EnsureMcDistributionMatchesMasterPattern(); // 261124Cl 変更前
        try // 261124Cl 変更 (codex2 査読 4 往復目 中 2): MC とファイルの格子が違うときの作り直しの失敗も同じ後始末へ
        {
            // 261124Cl (5 往復目 中): 例外を出さずに false を返す (分布を作れない) ときも、重みを使えたとは表示しない
            if (!EnsureMcDistributionMatchesMasterPattern() && (mcCompleted || reuseElectrons))
            { mcCompleted = false; reuseElectrons = false; DropMc("the BSE distribution could not be matched to the master pattern grid"); }
        }
        catch (Exception ex) when (!IsOutOfMemory(ex)) { mcCompleted = false; reuseElectrons = false; DropMc(ex.Message); }
        // ActivateMasterPattern("MasterPattern loaded", // 261221Ch 変更前
        ActivateMasterPattern(reuseElectrons ? ReusedMcText : "MasterPattern loaded", // 261221Ch 変更
            $"{System.IO.Path.GetFileName(path)}: {mp.GridSize} x {mp.GridSize}, {mp.Energies.Length} energies, {mp.Depths.Length} depths, {info.CrystalName}, {info.BeamEnergyKeV:g6} keV, "
            // + (reuseElectrons ? $"{electrons.Length:N0} saved MC electrons" : "new Monte Carlo") // 261124Cl 変更前
            + (reuseElectrons ? $"{electrons.Length:N0} saved MC electrons" : mcCompleted ? "new Monte Carlo"
                : mcFailure != null ? $"BSE weighting failed: {mcFailure}" : "Monte Carlo not completed (no BSE weighting)") // 261124Cl 変更 (codex2 査読 中 3、2・3 往復目 中): MC と使い回した電子の後処理のどちらの失敗も
            + (problem != null ? $" | WARNING: {problem}" : "")
            // 261124Cl 追加 (作者決定 11-24): 物理の版が今と違うファイルは、警告して読む
            //+ (info.PhysicsVersion != MasterPatternFile.PhysicsVersion
            //    ? $" | WARNING: made with physics version {(string.IsNullOrEmpty(info.PhysicsVersion) ? "(not recorded)" : info.PhysicsVersion)}, now {MasterPatternFile.PhysicsVersion}. Build again for the current physics."
            //    : ""), // 261125Cl 変更前
            // 261125Cl 変更 (codex2 の 11-25 の議論 第 2 回 §1 = 案 a): 版の違いは一律に知らせ、261118 → 261124 の組だけは影響する結晶を具体的に書く
            //  (六方軸の [210]/[120] 二回軸の面指数変換の直し e4301e9 が効くのは、その操作を持ち異方性の原子変位を使う結晶だけ。等方なら作り直しは要らない)
            //+ (info.PhysicsVersion == MasterPatternFile.PhysicsVersion ? "" // 261127Cl 変更前 (6 行)
            //    : info.PhysicsVersion == "261118" && MasterPatternFile.PhysicsVersion == "261124"
            //        ? " | NOTE: made with physics version 261118 (now 261124). If the crystal uses hexagonal axes with a [210] or [120] two-fold axis (or a mirror or glide plane normal to it)"
            //          + " and anisotropic displacement parameters, build again before quantitative comparison; with isotropic displacements only, no rebuild is needed for this change."
            //          + (MasterPatternFile.FingerprintIncludesIonModel(info) ? "" : " Files of this version do not record the elastic ion model (Neutral or ion); build again if it may differ from the current one.") // 261125Cl 追加: 旧い指紋はイオン模型を含まない (今の模型が中性でも出す。codex2 の査読 L2 §1)
            //        : $" | WARNING: made with physics version {(string.IsNullOrEmpty(info.PhysicsVersion) ? "(not recorded)" : info.PhysicsVersion)}, now {MasterPatternFile.PhysicsVersion}. Build again for the current physics."),
            // 261127Cl 変更 (作者の決定 11-27、ビーム候補の列挙の既定を C に = 版 261127。文言は codex2 の査読 e6: 測った条件の外へ一般化しない):
            //   261118 (v.4.954) と 261124 (未公開の中間版) は列挙の既定の替わりを知らせ、261118 には従来の六方晶の注意も続ける
            // 261128Cl 変更 (作者の決定 11-28、弾性の散乱因子の表の既定を Kirkland に = 版 261128): 261127 も NOTE に入れ、替わった中身を版ごとに並べる
            //   旧: info.PhysicsVersion is "261118" or "261124" && MasterPatternFile.PhysicsVersion == "261127"、文 = "(now 261127). The default beam-candidate enumeration changed in 261127. …"
            + (info.PhysicsVersion == MasterPatternFile.PhysicsVersion ? ""
                // 261201Cl 変更 (作者の決定 12-01、負の B を 0 とみなす = 版 261201): 261128 も NOTE に入れ、その変更が効く結晶を書く (旧の 2 行の条件は is "261118" or "261124" or "261127" && == "261128"、文は (now 261128))
                // 261220Ch: 物理版 261220 の等価位置の変更と旧版固有の注意を併記する。
                : info.PhysicsVersion == "261201"
                    ? " | NOTE: equivalent positions and site symmetry changed in 261220. Rebuild for comparisons near special positions."
                : info.PhysicsVersion is "261118" or "261124" or "261127" or "261128"
                    ? $" | NOTE: made with physics version {info.PhysicsVersion} (now {MasterPatternFile.PhysicsVersion}). Equivalent positions and site symmetry changed in 261220."
                      + " Since 261201, a negative B (an anisotropic displacement tensor that is negative along a reflection) is treated as 0 in the dynamical calculation; for this change, build again only if the crystal has one."
                      + (info.PhysicsVersion is "261127" or "261128" ? "" : " The default beam-candidate enumeration changed in 261127. At a fixed beam count, the selected reflections and intensities can change.")
                      + (info.PhysicsVersion == "261128" ? "" : " The elastic scattering factors of neutral atoms changed from Peng (1996) to Kirkland (2010) in 261128 (closer to relativistic Dirac-Hartree-Fock, especially at high angles)."
                      + " Rebuild with matching settings for quantitative comparison.") // 261201Cl 変更: 261128 のファイルには出さない
                      + (info.PhysicsVersion == "261118" ? " Also, if the crystal uses hexagonal axes with a [210] or [120] two-fold axis (or a mirror or glide plane normal to it)"
                        + " and anisotropic displacement parameters, build again before quantitative comparison." : "")
                      + (MasterPatternFile.FingerprintIncludesIonModel(info) ? "" : " Files of this version do not record the elastic ion model (Neutral or ion); build again if it may differ from the current one.") // 261125Cl 追加: 旧い指紋はイオン模型を含まない (今の模型が中性でも出す。codex2 の査読 L2 §1)
                    : $" | WARNING: made with physics version {(string.IsNullOrEmpty(info.PhysicsVersion) ? "(not recorded)" : info.PhysicsVersion)}, now {MasterPatternFile.PhysicsVersion}. Build again for the current physics.")
            + (info.UseNonLocalAbsorption && string.IsNullOrEmpty(info.NonLocalAbsorptionAxis) // 261231Cl 追加
                ? " | WARNING: the non-local absorption of this file was calculated with a wrong beam direction. Build again." : "")
            // 261127Cl 追加 (codex2 の査読 e6 中): 版が同じでも、記録した列挙 ("Quadratic/…" = C、裸の Legacy・Shell = B) が今のプロセスと違えば知らせる
            //   (RECIPRO_BEAM_ENUMERATION=B で作ったファイルを既定の C で読んだときなど。"" (着衣の裾・記録なし) と診断・研究用は判定しない)
            + (info.PhysicsVersion == MasterPatternFile.PhysicsVersion
                //&& (info.BeamCandidateCut is "Legacy" or "Shell" ? false : info.BeamCandidateCut?.StartsWith("Quadratic/") == true ? true : (bool?)null) is bool fileC // 261230Cl 変更前
                && (info.BeamCandidateCut switch { "Legacy" or "Shell" => false, { } cut when cut.StartsWith("Quadratic/") => true, _ => (bool?)null }) is bool fileC // 261230Cl 変更
                && fileC != BetheMethod.QuadraticBeamEnumeration
                    ? $" | NOTE: made with the {(fileC ? "quadratic (C)" : "breadth-first (B)")} beam-candidate enumeration; this session uses the {(BetheMethod.QuadraticBeamEnumeration ? "quadratic (C)" : "breadth-first (B)")} one. Rebuild with matching settings for quantitative comparison."
                    : ""),
            sw.Elapsed);
        return true;
    }

    /// <summary>261124Cl 追加: マスターパターンのファイルの絞り込み (保存・読み込みのダイアログで共用)</summary>
    private static readonly string masterPatternFileFilter = $"ReciPro master pattern (*{MasterPatternFile.Extension})|*{MasterPatternFile.Extension}";

    /// <summary>261124Cl 追加 (codex2 査読 高 5): マスターパターンのファイルを保存・読み込みしている間 true。ボタンと File メニューの両方から入るので、
    /// ボタンを無効にするだけでは重なりを防げない (メニューは同じ処理を直接呼ぶ)</summary>
    private bool masterPatternFileBusy = false;

    /// <summary>261124Cl 追加 (codex2 査読 高 5): 保存・読み込みの間、ボタンと File メニューの項目を止める・戻す。
    /// 戻すとき、構築ボタンは計算 (構築・MC) が走っていなければだけ有効にする (読み込みの間に始まった Calc BSE の無効を勝手に解かない)</summary>
    private void SetMasterPatternFileBusy(bool busy)
    {
        masterPatternFileBusy = busy;
        buttonSaveMasterPattern.Enabled = buttonLoadMasterPattern.Enabled = !busy;
        saveMasterPatternToolStripMenuItem.Enabled = loadMasterPatternToolStripMenuItem.Enabled = !busy;
        buttonCreateMasterPattern.Enabled = !busy && monteCarloCts == null && !masterPatternEbsd.IsBuilding;
    }

    /// <summary>261124Cl 追加 (作者指示 11-24): 「保存」ボタン。今の MasterPattern (と、あれば MC の電子) を .rpmp に保存する (<see cref="SaveMasterPatternTo"/>)。
    /// 保存は UI スレッドで行う (grid 512 で約 1.3 GB、数秒〜十数秒)。その間は待ちのカーソルにし、状態欄に「Saving…」を出す</summary>
    private void buttonSaveMasterPattern_Click(object sender, EventArgs e)
    {
        if (masterPatternFileBusy) return; // 261124Cl 追加 (codex2 査読 高 5): 読み込み・保存の最中 (メニューからも入れる)
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not saved";
            toolStripStatusLabelDetail.Text = "Wait until the running calculation has finished.";
            return;
        }
        if (MasterPattern == null)
        {
            toolStripStatusLabelSummary.Text = "No MasterPattern to save";
            toolStripStatusLabelDetail.Text = "Build or load a master pattern first.";
            return;
        }
        var crystalName = new[] { masterPatternInfo?.CrystalName, Crystal?.Name, "MasterPattern" }.First(s => !string.IsNullOrWhiteSpace(s));
        var name = $"{crystalName}_{(masterPatternInfo?.BeamEnergyKeV ?? Voltage):g6}kV"; // 既定の名前 = 結晶名_電圧
        foreach (var c in System.IO.Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
        using var dlg = new SaveFileDialog { Filter = masterPatternFileFilter, DefaultExt = MasterPatternFile.Extension, FileName = name + MasterPatternFile.Extension };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        UseWaitCursor = true;
        SetMasterPatternFileBusy(true); // 261124Cl 追加 (codex2 査読 高 5)
        try { SaveMasterPatternTo(dlg.FileName); }
        // finally { UseWaitCursor = false; } // 261124Cl 変更前
        finally { UseWaitCursor = false; SetMasterPatternFileBusy(false); }
    }

    /// <summary>261124Cl 追加 (作者指示 11-24): 「読み込み」ボタン。.rpmp を読み込み、構築の完了と同じ状態にする (<see cref="LoadMasterPatternFromAsync"/>)。
    /// 本体 (約 1 GB) を読む前に見出しだけで今の結晶・加速電圧と照合し、合わなければ、ファイルの結晶・電圧へ切り替えるかを尋ね、切り替えられないときは理由を示して読まない (別の結晶・電圧のパターンは使わない) (261230Cl 訂正)</summary>
    private async void buttonLoadMasterPattern_Click(object sender, EventArgs e)
    {
        if (masterPatternFileBusy) return; // 261124Cl 追加 (codex2 査読 高 5): 読み込み・保存の最中 (メニューからも入れる)
        if (masterPatternEbsd.IsBuilding || monteCarloCts != null)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = "Wait until the running calculation has finished.";
            return;
        }
        if (Crystal == null) return;
        using var dlg = new OpenFileDialog { Filter = masterPatternFileFilter };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        string problem;
        MasterPatternFileInfo head;
        // try { problem = MasterPatternFile.CheckCompatibility(MasterPatternFile.ReadInfo(dlg.FileName), Crystal, Voltage); } // 261124Cl 変更前 (見出しを下でも使う)
        try { head = MasterPatternFile.ReadInfo(dlg.FileName); problem = MasterPatternFile.CheckCompatibility(head, Crystal, Voltage); }
        catch (Exception ex) // 別の種類のファイル・壊れた見出し・新しい版の形式
        {
            toolStripStatusLabelSummary.Text = "MasterPattern load failed";
            toolStripStatusLabelDetail.Text = ex.Message;
            MessageBox.Show(this, ex.Message, "Load master pattern", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        SetMasterPatternFileBusy(true); // 261124Cl 追加 (codex2 査読 高 5): ここから終わりまで、ボタンとメニューの保存・読み込み・構築を止める
        try
        {
        MasterPatternFileContent preloaded = null;
        // 261124Cl 追加 (作者決定 11-24): 合わないとき、ファイルに同梱の結晶 (形式 v2) があれば、それを一覧に足し、電圧も合わせて読み込めるようにする
        if (problem != null)
        {
            //bool crystalDiffers = head.CrystalFingerprint != MasterPatternFile.CrystalFingerprint(Crystal); // 261125Cl 変更前
            // var withIon = MasterPatternFile.FingerprintIncludesIonModel(head); // 261125Cl 追加: 旧いファイル (版 261118 以前) は旧い形の指紋で照合する 変更前
            // bool crystalDiffers = head.CrystalFingerprint != MasterPatternFile.CrystalFingerprint(Crystal, withIon); // 261125Cl 変更
            bool crystalDiffers = !MasterPatternFile.MatchesCrystal(head, Crystal); // 261220Ch
            bool voltageDiffers = Math.Abs(head.BeamEnergyKeV - Voltage) > 1E-6;
            var fileCrystal = crystalDiffers ? head.GetCrystal() : null;
            // 同梱の結晶が見出しの指紋と同じに戻るときだけ使う (戻らなければ足しても読めない)
            // bool canFix = (!crystalDiffers || fileCrystal != null && MasterPatternFile.CrystalFingerprint(fileCrystal) == head.CrystalFingerprint)
            //     && (crystalDiffers || voltageDiffers) && head.BeamEnergyKeV > 0; // 261124Cl 変更前 (同日)
            //bool canFix = (!crystalDiffers || fileCrystal != null && MasterPatternFile.CrystalFingerprint(fileCrystal) == head.CrystalFingerprint)
            //    && (crystalDiffers || voltageDiffers) && double.IsFinite(head.BeamEnergyKeV) && head.BeamEnergyKeV > 0; // 261124Cl 変更 // 261125Cl 変更前
            // bool canFix = (!crystalDiffers || fileCrystal != null && MasterPatternFile.CrystalFingerprint(fileCrystal, withIon) == head.CrystalFingerprint)
            bool canFix = (!crystalDiffers || fileCrystal != null && MasterPatternFile.MatchesCrystal(head, fileCrystal)) // 261220Ch
                && (crystalDiffers || voltageDiffers) && double.IsFinite(head.BeamEnergyKeV) && head.BeamEnergyKeV > 0; // 261125Cl 変更 (withIon) (codex2 査読 2 往復目 中 2): 不正な電圧には切り替えを持ちかけない
            // 261124Cl 追加 (codex2 査読 2 往復目 低): 同梱の結晶があるのに戻した指紋が合わないとき (座標の丸めなど) は、そのことを案内に足す
            //if (crystalDiffers && fileCrystal != null && !canFix && MasterPatternFile.CrystalFingerprint(fileCrystal) != head.CrystalFingerprint) // 261125Cl 変更前
            // if (crystalDiffers && fileCrystal != null && !canFix && MasterPatternFile.CrystalFingerprint(fileCrystal, withIon) != head.CrystalFingerprint) // 261125Cl 変更
            if (crystalDiffers && fileCrystal != null && !canFix && !MasterPatternFile.MatchesCrystal(head, fileCrystal)) // 261220Ch
                // problem += " The crystal stored in the file could not be restored exactly (its fingerprint differs), so it is not added; select the original crystal instead."; 変更前
                problem += " The stored crystal could not be restored exactly (its fingerprint differs). Select the original crystal if available. If its displacement parameters or equivalent positions changed, rebuild the master pattern."; // 261220Ch
            // var askedBasis = (MasterPatternFile.CrystalFingerprint(Crystal), Voltage); // 問うた時点の結晶・電圧 (本体を読む間に替わっていないかを後で照らす) // 261221Ch 変更前
            var askedInputs = CaptureEbsdInputs(); // 261221Ch 変更
            if (canFix)
            {
                var steps = new List<string>();
                if (crystalDiffers) steps.Add($"add the file's crystal (\"{head.CrystalName}\") to the crystal list and select it");
                if (voltageDiffers) steps.Add($"set the accelerating voltage to {head.BeamEnergyKeV:g6} kV");
                if (MessageBox.Show(this, problem + "\r\n\r\n" + char.ToUpper(steps[0][0]) + string.Join(", and ", steps)[1..] + ", then load the file?",
                    "Load master pattern", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                // 261124Cl 追加 (codex2 査読 高 4): 結晶・電圧を切り替える前に本体を読み切って確かめる。切り替えは今のパターンと電子を捨てるので、
                //   その後で本体が壊れていると分かると、今のパターンを失い、足した結晶・変えた電圧だけが残る
                toolStripStatusLabelSummary.Text = "Reading MasterPattern...";
                toolStripStatusLabelDetail.Text = dlg.FileName;
                try { preloaded = await Task.Run(() => MasterPatternFile.Load(dlg.FileName)); }
                catch (Exception ex)
                {
                    toolStripStatusLabelSummary.Text = "MasterPattern load failed";
                    toolStripStatusLabelDetail.Text = ex.Message;
                    MessageBox.Show(this, ex.Message, "Load master pattern", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 261124Cl 追加 (codex2 査読 2 往復目 高 1): 一覧や電圧に触れる前に照らし直す。読む間に結晶・電圧が替わった・計算が始まった・ファイルが置き換わったなら切り替えない
                if (preloaded.MasterPattern.GridSize < 2) // 261124Cl 追加 (4 往復目 中 1): 描けない格子なら、結晶を切り替える前に断る
                {
                    toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
                    toolStripStatusLabelDetail.Text = $"The grid of the file ({preloaded.MasterPattern.GridSize}) is too small to display.";
                    return;
                }
                // if (masterPatternEbsd.IsBuilding || monteCarloCts != null || (MasterPatternFile.CrystalFingerprint(Crystal), Voltage) != askedBasis // 261221Ch 変更前
                if (masterPatternEbsd.IsBuilding || monteCarloCts != null || Crystal == null || CaptureEbsdInputs() != askedInputs // 261221Ch 変更
                    || MasterPatternFile.CheckCompatibility(preloaded.Info, crystalDiffers ? fileCrystal : Crystal, head.BeamEnergyKeV) != null // 261231Cl 追加: 読み込みと同じ照合を、切り替える前に済ませる
                    || preloaded.Info.CrystalFingerprint != head.CrystalFingerprint || !(preloaded.Info.BeamEnergyKeV == head.BeamEnergyKeV)) // 261124Cl (3 往復目 高): 同じファイルを 2 度読んだ値なので完全一致 (NaN は不一致)
                {
                    toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
                    toolStripStatusLabelDetail.Text = "The crystal, the accelerating voltage or a calculation changed while the file was being read, or the file was replaced. Load it again.";
                    return;
                }
                if (crystalDiffers)
                {
                    FormMain.listBox.Items.Add(fileCrystal);
                    // FormMain.listBox.SelectedIndex = FormMain.listBox.Items.Count - 1; // 主画面が今の結晶を替え、この窓の SetCrystal も呼ぶ // 261231Cl 変更前
                    FormMain.SelectedCrystalIndex = FormMain.listBox.Items.Count - 1; // 主画面が今の結晶を替え、この窓の SetCrystal も呼ぶ // 261231Cl 変更: 複数選択のときも切り替わる
                }
                if (voltageDiffers) waveLengthControl.Energy = head.BeamEnergyKeV;
                problem = MasterPatternFile.CheckCompatibility(head, Crystal, Voltage);
            }
        }
        if (problem != null)
        {
            toolStripStatusLabelSummary.Text = "MasterPattern not loaded";
            toolStripStatusLabelDetail.Text = problem;
            MessageBox.Show(this, problem + "\r\n\r\nSelect the crystal and the accelerating voltage that the file was made for, or build a new master pattern.",
                "Load master pattern", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        // buttonCreateMasterPattern.Enabled = buttonSaveMasterPattern.Enabled = buttonLoadMasterPattern.Enabled = false; // 読んでいる間に構築・保存・読み込みを重ねない // 261124Cl 変更前 (3 行)
        // try { await LoadMasterPatternFromAsync(dlg.FileName); }
        // finally { buttonCreateMasterPattern.Enabled = buttonSaveMasterPattern.Enabled = buttonLoadMasterPattern.Enabled = true; }
        await LoadMasterPatternFromAsync(dlg.FileName, preloaded: preloaded); // 261124Cl 変更: 読み切った中身があれば使う
        }
        finally { SetMasterPatternFileBusy(false); } // 261124Cl 変更 (codex2 査読 高 5): 構築ボタンは計算が走っていなければだけ戻す
    }

    /// <summary>進行中の MonteCarlo / MasterPattern build を停止する。</summary>
    private void buttonStop_Click(object sender, EventArgs e)
    {
        // 260406Cl 追加: MC 実行中のキャンセル
        // MC と Bethe は排他的に実行される (buttonSimulateBSE/buttonCreateMasterPattern が互いの Enabled を制御するため同時には走らない)
        // 261105Cl 追記: 構築の MC の間は buttonSimulateBSE が押せたので排他になっていなかった (監査 F6)。今は両ハンドラが monteCarloCts を見て MC を 1 本にする
        if (monteCarloCts != null && !monteCarloCts.IsCancellationRequested)
        {
            monteCarloCts.Cancel();
            toolStripStatusLabelSummary.Text = "MonteCarlo cancel requested";
            return;
        }

        if (masterPatternEbsd.IsBuilding)
        {
            masterPatternEbsd.CancelMasterPatternBuild();
            toolStripStatusLabelSummary.Text = "MasterPattern cancel requested";
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, toolStripProgressBar.Value / 100.0, "", sw2.Elapsed, showRemaining: true);// 260520Cl SetProgress化
            return;
        }

        #region お蔵入り // (260327Ch) 旧 bwEBSD の停止 UI は ebsdNew 本命化に伴い退避
        //if (Crystal?.Bethe?.bwEBSD?.IsBusy == true)
        //{
        //    Crystal.Bethe.CancelEBSD();
        //    toolStripStatusLabelSummary.Text = "EBSD cancel requested";
        //    toolStripStatusLabelProgress.Text = "Stopping EBSD...";
        //    return;
        //}
        #endregion

        buttonStop.Visible = false;
    }

    /// <summary>作成済み MasterPattern の energy / depth selector を UI へ反映する。</summary>
    private void UpdateMasterPatternSelectors()
    {
        if (MasterPattern == null)
        {
            trackBarMasterPatternEnergy.Enabled = trackBarMasterPatternDepth.Enabled = false;
            numericBoxMasterPatternEnergy.Value = numericBoxMasterPatternDepth.Value = 0;
            return;
        }

        trackBarMasterPatternEnergy.Minimum = trackBarMasterPatternDepth.Minimum = 0;
        trackBarMasterPatternEnergy.Maximum = Math.Max(0, MasterPattern.Energies.Length - 1);
        trackBarMasterPatternDepth.Maximum = Math.Max(0, MasterPattern.Depths.Length - 1);
        trackBarMasterPatternEnergy.Enabled = MasterPattern.Energies.Length > 0;
        trackBarMasterPatternDepth.Enabled = MasterPattern.Depths.Length > 0;
        trackBarMasterPatternEnergy.Value = trackBarMasterPatternDepth.Value = 0;
        UpdateMasterPatternSliceSelectorText(); // (260321Ch) trackbar と表示テキストを同期する
    }

    private int GetSelectedMasterPatternGridSize()
    {
        if (comboBoxMasterPatternGrid?.SelectedItem is object selectedItem
            && int.TryParse(selectedItem.ToString(), out var gridSize)
            && gridSize > 0)
            return gridSize;

        if (comboBoxMasterPatternGrid != null
            && int.TryParse(comboBoxMasterPatternGrid.Text, out gridSize)
            && gridSize > 0)
            return gridSize;

        // return 256; // (260321Ch) // 261223Cl 変更前
        return 384; // 261223Cl 変更: 既定の分割数に合わせる
    }

    // 261230Cl 変更前: 呼び出しが 1 か所なので DrawMasterPattern2D へ展開
    ///// <summary>UI の hemisphere selector から、対応する enum 値を取得する。</summary>
    //private MasterPattern.Hemisphere GetSelectedMasterPattern2DHemisphere()
    //    => comboBoxMasterPattern2DHemisphere.SelectedIndex == 1 ? MasterPattern.Hemisphere.NegativeZ : MasterPattern.Hemisphere.PositiveZ;

    /// <summary>現在の energy / depth trackbar の値を、表示用テキストへ反映する。</summary>
    private void UpdateMasterPatternSliceSelectorText()
    {
        if (MasterPattern == null)
        {
            numericBoxMasterPatternEnergy.Value = numericBoxMasterPatternDepth.Value = 0;
            return;
        }

        numericBoxMasterPatternEnergy.Value = trackBarMasterPatternEnergy.Enabled && trackBarMasterPatternEnergy.Value < MasterPattern.Energies.Length
            ? MasterPattern.Energies[trackBarMasterPatternEnergy.Value] : 0;
        numericBoxMasterPatternDepth.Value = trackBarMasterPatternDepth.Enabled && trackBarMasterPatternDepth.Value < MasterPattern.Depths.Length
            ? MasterPattern.Depths[trackBarMasterPatternDepth.Value] : 0; // (260321Ch)
    }

    // 261230Cl 変更前: 呼び出しが 1 か所なので DrawMasterPattern2D へ展開
    ///// <summary>hemisphere enum を UI 表示用の文字列へ変換する。</summary>
    //private static string GetHemisphereText(MasterPattern.Hemisphere hemisphere)
    //    => hemisphere == MasterPattern.Hemisphere.PositiveZ ? "+Z hemisphere" : "-Z hemisphere";

    #endregion

    #region MasterPatternの二次元描画と3Dレンダリング
    #region MasterPattern2D

    private void MasterPatternSelectionChanged(object sender, EventArgs e) // (260322Ch) 旧名: MasterPatternPreviewSelectionChanged
    {
        UpdateMasterPatternSliceSelectorText(); // (260321Ch) energy / depth の数値表示を先に更新する
        DrawMasterPattern2D();
    }

    /// <summary>現在選択されている MasterPattern slice を preview 画像へ変換して表示する。</summary>
    private void DrawMasterPattern2D() // (260322Ch) 旧名: DrawMasterPattern2DPreview
    {
        if (scalablePictureBoxAdvancedMasterPattern2D == null)
            return;

        if (MasterPattern == null)
        {
            // int selectedGridSize = GetSelectedMasterPatternGridSize(); // (260322Ch) 未作成時も selector に合わせた正方格子サイズを使う // 261223Cl 変更前
            int selectedGridSize = Math.Min(512, GetSelectedMasterPatternGridSize()); // 261223Cl 変更: 真っ黒な絵なので上限を置く。大きな格子では、メモリ不足で失敗した直後に大きな配列をまた確保していた (4096 で 128 MiB + 画像)。512 以下は、作り直したときに表示の倍率が残るように同じ大きさにする
            // labelMasterPatternInfo.Text = "MasterPattern preview is empty."; // 260406Cl 廃止: Label2へ移動
            toolStripStatusLabelSummary.Text = "MasterPattern preview is empty.";
            ResetMasterPattern3DCache(); // (260321Ch) build 前は 3D 再描画用のキャッシュも空にしておく
            // SetMasterPattern2DBitmap(CreateMasterPatternPlaceholderValues(GetSelectedMasterPatternGridSize()), GetSelectedMasterPatternGridSize()); // (260322Ch) 旧実装: helper が新規配列を返していた
            SetMasterPattern2DBitmap(new double[selectedGridSize * selectedGridSize], selectedGridSize); // (260322Ch) helper を介さず空の placeholder 配列をその場で生成する
            ClearMesh(); // (260321Ch) MasterPattern 未作成時の 3D preview は空にする
            return;
        }

        //var selectedHemisphere = GetSelectedMasterPattern2DHemisphere(); // 261230Cl 変更前
        var selectedHemisphere = comboBoxMasterPattern2DHemisphere.SelectedIndex == 1 ? MasterPattern.Hemisphere.NegativeZ : MasterPattern.Hemisphere.PositiveZ; // 261230Cl 変更
        int selectedEnergyIndex = trackBarMasterPatternEnergy.Enabled ? trackBarMasterPatternEnergy.Value : -1,
            selectedDepthIndex = trackBarMasterPatternDepth.Enabled ? trackBarMasterPatternDepth.Value : -1;
        // 261230Cl 変更前 (選択が無いときと plane が無いときで、同じ後始末を 2 度書いていた)
        //if (selectedEnergyIndex < 0 || selectedDepthIndex < 0)
        //{
        //    int gridSize = MasterPattern.GridSize; // (260322Ch)
        //    ResetMasterPattern3DCache(); // (260321Ch) selector 未選択時は古い 3D preview を残さない
        //    SetMasterPattern2DBitmap(new double[gridSize * gridSize], gridSize); // (260322Ch)
        //    ClearMesh(); // (260321Ch)
        //    return;
        //}

        // var plane = MasterPattern.GetPlane(comboBoxMasterPatternEnergy.SelectedIndex, comboBoxMasterPatternDepth.SelectedIndex); // (260321Ch) 旧案: 単一半球前提の取得
        //var plane = MasterPattern.GetPlane(selectedHemisphere, selectedEnergyIndex, selectedDepthIndex);
        //if (plane == null || plane.Length == 0)
        var plane = selectedEnergyIndex < 0 || selectedDepthIndex < 0 ? null
            : MasterPattern.GetPlane(selectedHemisphere, selectedEnergyIndex, selectedDepthIndex); // 261230Cl 変更: selector 未選択のときも null にして、下の後始末にまとめる
        if (plane is not { Length: > 0 }) // 261230Cl 変更
        {
            int gridSize = MasterPattern.GridSize; // (260322Ch)
            ResetMasterPattern3DCache(); // (260321Ch) plane が存在しないときは cached slice を破棄する
            SetMasterPattern2DBitmap(new double[gridSize * gridSize], gridSize); // (260322Ch)
            ClearMesh(); // (260321Ch)
            return;
        }

        // 260331Cl 2D: 六方格子座標系のまま表示、3D: 正方Lambert格子に変換して球面投影
        var gridType = MasterPattern.GridType;
        var displayPlane = gridType == MasterPattern.Types.Hexagonal ? MasterPattern.RenderHexPlaneToImage(plane, MasterPattern.GridSize) : plane;
        var posPlane = MasterPattern.GetPlane(MasterPattern.Hemisphere.PositiveZ, selectedEnergyIndex, selectedDepthIndex); // (260331Ch) enum 名の取り残しを合わせてビルドを通す
        var negPlane = MasterPattern.GetPlane(MasterPattern.Hemisphere.NegativeZ, selectedEnergyIndex, selectedDepthIndex); // (260331Ch)
        var displayValues = CreateMasterPatternDisplayValues(displayPlane, MasterPattern.GridSize); // 260331Cl 2D 表示用
        var positiveDisplayValues = CreateMasterPatternDisplayValues(posPlane, MasterPattern.GridSize); // 260331Cl 3D 球面用 (生データ)
        var negativeDisplayValues = CreateMasterPatternDisplayValues(negPlane, MasterPattern.GridSize); // 260331Cl 3D 球面用 (生データ)

        var energy = MasterPattern.Energies[selectedEnergyIndex];
        var depth = MasterPattern.Depths[selectedDepthIndex];
        // labelMasterPatternInfo.Text = $"Preview: {GetHemisphereText(selectedHemisphere)}, E = {energy:g} kV, depth = {depth:g} nm"; // 260406Cl 廃止: Label2+Label3へ分割
        toolStripStatusLabelSummary.Text = "MasterPattern preview";
        // toolStripStatusLabelDetail.Text = $"{GetHemisphereText(selectedHemisphere)}, E = {energy:g} keV, depth = {depth:g} nm"; // 260520Cl: kV→keV (エネルギー単位) // 260919Cl 変更前
        // toolStripStatusLabelDetail.Text = $"{GetHemisphereText(selectedHemisphere)}, E = {energy:g} keV, depth = {depth:g} nm" + masterPatternBWarning; // 260919Cl 変更: B=0 警告を preview 行にも残す // 261104Cl 変更前
        //toolStripStatusLabelDetail.Text = masterPatternBWarning + $"{GetHemisphereText(selectedHemisphere)}, E = {energy:g} keV, depth = {depth:g} nm"; // 261104Cl 変更: B=0 警告を文頭へ // 261230Cl 変更前
        toolStripStatusLabelDetail.Text = masterPatternBWarning + $"{(selectedHemisphere == MasterPattern.Hemisphere.PositiveZ ? "+Z" : "-Z")} hemisphere, E = {energy:g} keV, depth = {depth:g} nm"; // 261104Cl 変更: B=0 警告を文頭へ // 261230Cl 変更
        masterPattern2DValues = displayValues; // 260331Cl 2D 表示キャッシュ (六方格子座標)
        masterPattern3DValuesPositive = positiveDisplayValues; // 260331Cl 3D 球面キャッシュ
        masterPattern3DValuesNegative = negativeDisplayValues; // 260331Cl 3D 球面キャッシュ
        masterPattern3DCacheGridSize = MasterPattern.GridSize; // (260322Ch)
        masterPattern3DCacheGridType = gridType; // 260331Cl
        // SetMasterPattern2DBitmap(displayValues, MasterPattern.GridSize); // (260321Ch) 旧案: 2D preview のみ更新していた
        SetMasterPattern2DBitmap(displayValues, MasterPattern.GridSize); // (260322Ch)
        // DrawMasterPattern3D(displayValues, MasterPattern.GridSize, MasterPattern.Hemisphere, masterPattern2DBitmap); // (260321Ch) 旧案: 2D で選択した半球だけを 3D に描いていた
        RedrawMasterPattern3DFromCache(); // (260321Ch) 2D 用の見た目設定と同じカラースケールで 3D を描き直す
    }

    /// <summary>現在表示中の MasterPattern preview 値を破棄する。</summary>
    private void ResetMasterPattern3DCache() // (260322Ch) 旧名: ResetMasterPattern3DPreviewCache
    {
        masterPattern2DValues = masterPattern3DValuesPositive = masterPattern3DValuesNegative = []; // (260322Ch)
        masterPattern3DCacheGridSize = 0; // (260322Ch)
    }

    /// <summary>
    /// キャッシュ済みの preview 値と現在の PseudoBitmap 設定を使って 3D を描き直す。
    /// 輝度レンジやカラースケール変更時に 2D 側の設定をそのまま反映するために使う。
    /// </summary>
    private void RedrawMasterPattern3DFromCache() // (260322Ch) 旧名: RedrawMasterPattern3DPreviewFromCache
    {
        if (masterPattern2DBitmap == null || masterPattern3DCacheGridSize <= 0
            || masterPattern2DValues == null || masterPattern2DValues.Length != masterPattern3DCacheGridSize * masterPattern3DCacheGridSize)
        {
            ClearMesh();
            return;
        }

        DrawMasterPattern3D(
            masterPattern3DValuesPositive,
            masterPattern3DValuesNegative,
            masterPattern3DCacheGridSize,
            masterPattern3DCacheGridType, // 260331Cl
            masterPattern2DBitmap); // (260322Ch) ScalablePictureBoxAdvanced 2D の見た目設定を OpenGL 側へ反映する
    }

    /// <summary>生の MasterPattern plane を、preview 用の 0-1 強度配列へ変換する。</summary>
    private static double[] CreateMasterPatternDisplayValues(float[] plane, int gridSize) // (260322Ch) 旧名: CreateMasterPatternPreviewValues
    {
        if (plane == null || plane.Length != gridSize * gridSize)
            return new double[gridSize * gridSize]; // (260322Ch) helper を廃止し、空の placeholder 配列を直接返す

        var max = plane.Max();
        return max > 0
            ? [.. plane.Select(value => Math.Sqrt(Math.Max(0f, value) / max))]
            : new double[gridSize * gridSize]; // (260322Ch) 0 除算を避けつつ 2D / 3D で同じ見え方を維持する
    }

    /// <summary>preview 用の数値配列を PseudoBitmap に変換し、ScalablePictureBoxAdvanced へ設定する。</summary>
    private void SetMasterPattern2DBitmap(double[] values, int gridSize)
    {
        if (scalablePictureBoxAdvancedMasterPattern2D == null || gridSize <= 0)
            return;

        var displayValues = values != null && values.Length == gridSize * gridSize
            ? values
            : new double[gridSize * gridSize]; // (260322Ch) helper を介さず空配列をその場で補う
        // var min = displayValues.Min(); // (260322Ch) 旧案: データ最小値をそのまま minimum intensity の下限にしていた
        var min = 0.0; // (260322Ch) MasterPattern preview の minimum intensity 下限は常に 0 にそろえる
        var max = displayValues.Max();
        if (Math.Abs(max - min) < 1e-12)
        {
            // displayValues = CreateMasterPatternPlaceholderValues(gridSize); // (260321Ch) 旧案: 単色データのとき微小勾配を入れていた
            max = min + 1.0; // (260321Ch) 真っ黒な初期表示を維持したまま、PseudoBitmap のレンジだけ確保する
        }

        var previousPreviewBitmap = masterPattern2DBitmap; // (260322Ch) polarity / scale / intensity の見た目設定を新 slice へ引き継ぐ
        var previousColorScale = previousPreviewBitmap?.ColorScale; // (260322Ch)
        var previousGrayScale = previousPreviewBitmap?.GrayScale ?? true; // (260322Ch)
        var previousIsNegative = previousPreviewBitmap?.IsNegative ?? false; // (260322Ch)
        var previousLowerIntensity = previousPreviewBitmap?.MinValue ?? min; // (260322Ch)
        var previousUpperIntensity = previousPreviewBitmap?.MaxValue ?? max; // (260322Ch)
        // 261230Cl 変更前
        //var preserveZoomAndCenter = scalablePictureBoxAdvancedMasterPattern2D.PseudoBitmap != null
        //    && scalablePictureBoxAdvancedMasterPattern2D.PseudoBitmap.Width == gridSize
        //    && scalablePictureBoxAdvancedMasterPattern2D.PseudoBitmap.Height == gridSize; // (260322Ch) energy / depth 切替時は表示領域を維持する
        var preserveZoomAndCenter = scalablePictureBoxAdvancedMasterPattern2D.PseudoBitmap is { } shown
            && shown.Width == gridSize && shown.Height == gridSize; // (260322Ch) energy / depth 切替時は表示領域を維持する // 261230Cl 変更
        var previousZoomAndCenter = preserveZoomAndCenter
            ? scalablePictureBoxAdvancedMasterPattern2D.ZoomAndCenter
            : default; // (260322Ch)

        masterPattern2DBitmap?.Dispose();
        // masterPattern2DBitmap = new PseudoBitmap(displayValues, gridSize, PseudoBitmap.ColorScaleFireLiner) // (260322Ch) 旧案: slice 切替のたびに polarity / scale が初期化され、見た目が negative 側へ崩れていた
        masterPattern2DBitmap = new PseudoBitmap(displayValues, gridSize)
        {
            MinValue = previousLowerIntensity,
            MaxValue = previousUpperIntensity,
            GrayScale = previousGrayScale,
            IsNegative = previousIsNegative,
        };
        if (previousColorScale != null && previousColorScale.Length > 1)
            masterPattern2DBitmap.ColorScale = previousColorScale; // (260322Ch) 現在のカラースケール設定も維持する

        // scalablePictureBoxAdvancedMasterPattern2D.Symbols = CreateMasterPatternPreviewSymbols(gridSize); // (260322Ch) MasterPattern2D の overlay 枠線・中心線描画は廃止
        scalablePictureBoxAdvancedMasterPattern2D.PseudoBitmap = masterPattern2DBitmap;
        scalablePictureBoxAdvancedMasterPattern2D.MinimumIntensity = 0; // (260322Ch) minimum intensity の下限は 0 固定
        if (preserveZoomAndCenter)
            scalablePictureBoxAdvancedMasterPattern2D.ZoomAndCenter = previousZoomAndCenter; // (260322Ch) energy / depth 切替時に表示領域をリセットしない
        scalablePictureBoxAdvancedMasterPattern2D.DrawPictureBox();
    }

    /// <summary>
    /// ScalablePictureBoxAdvanced 側で輝度レンジやカラースケールが変わったときに、
    /// 現在の MasterPattern3D を同じ見え方で再描画する。
    /// </summary>
    private void scalablePictureBoxAdvancedMasterPattern2D_BrightnessAndColorChanged(object sender, EventArgs e)
        => RedrawMasterPattern3DFromCache(); // (260322Ch)

    #endregion

    #region MasterPattern3D

    /// <summary>3D preview 上の既存オブジェクトを削除し、黒背景だけの状態へ戻す。 </summary>
    private void ClearMesh() // (260322Ch) 旧名: ClearMasterPattern3DPreview
    {
        if (glControlMasterPattern3D == null)
            return;

        glControlMasterPattern3D.DeleteAllObjects();
        glControlMasterPattern3D.Refresh();
    }

    /// <summary>
    /// 正規化済みの MasterPattern 値から、Rosca-Lambert 球面 preview を再描画する。
    /// 3D 側は +Z / -Z の両半球を同時に表示する。
    /// </summary>
    private void DrawMasterPattern3D(double[] positiveValues, double[] negativeValues, int gridSize, MasterPattern.Types gridType, PseudoBitmap referenceBitmap) // 260331Cl gridType 追加
    {
        if (glControlMasterPattern3D == null || gridSize <= 0)
            return;

        glControlMasterPattern3D.DeleteAllObjects();

        if ((positiveValues == null || positiveValues.Length != gridSize * gridSize)
            && (negativeValues == null || negativeValues.Length != gridSize * gridSize))
        {
            glControlMasterPattern3D.Refresh();
            return;
        }

        var glObjects = new List<GLObject>();
        // 261230Cl 変更前 (+Z と -Z で同じ処理を 2 度書いていた)
        //if (positiveValues != null && positiveValues.Length == gridSize * gridSize)
        //{
        //    var positiveObject = gridType == MasterPattern.Types.Hexagonal
        //        ? CreateMesh_Hex(positiveValues, gridSize, MasterPattern.Hemisphere.PositiveZ, referenceBitmap)
        //        : CreateMesh_Square(positiveValues, gridSize, MasterPattern.Hemisphere.PositiveZ, referenceBitmap);
        //    if (positiveObject != null)
        //        glObjects.Add(positiveObject);
        //}
        //if (negativeValues != null && negativeValues.Length == gridSize * gridSize)
        //{
        //    var negativeObject = gridType == MasterPattern.Types.Hexagonal
        //        ? CreateMesh_Hex(negativeValues, gridSize, MasterPattern.Hemisphere.NegativeZ, referenceBitmap)
        //        : CreateMesh_Square(negativeValues, gridSize, MasterPattern.Hemisphere.NegativeZ, referenceBitmap);
        //    if (negativeObject != null)
        //        glObjects.Add(negativeObject);
        //}
        // 261230Cl 変更
        foreach (var (values, hemisphere) in new[] { (positiveValues, MasterPattern.Hemisphere.PositiveZ), (negativeValues, MasterPattern.Hemisphere.NegativeZ) })
        {
            if (values == null || values.Length != gridSize * gridSize) continue;
            var mesh = gridType == MasterPattern.Types.Hexagonal
                ? CreateMesh_Hex(values, gridSize, hemisphere, referenceBitmap)
                : CreateMesh_Square(values, gridSize, hemisphere, referenceBitmap);
            if (mesh != null) glObjects.Add(mesh);
        }
        glObjects.AddRange(CreateMasterPattern3DAxisLabelObjects()); // (260322Ch) 3D preview 上に a / b / c 軸ラベルを重ねる
        if (glObjects.Count > 0)
            glControlMasterPattern3D.AddObjects(glObjects);
        glControlMasterPattern3D.Refresh();
    }

    private List<GLObject> CreateMasterPattern3DAxisLabelObjects()
    {
        if (glControlMasterPattern3D == null || !checkBoxMasterPattern3DAxisLabel.Checked || Crystal?.A_Axis == null || Crystal.B_Axis == null || Crystal.C_Axis == null)
            return [];

        var axisVectors = new[] { Crystal.A_Axis.Normarize(), Crystal.B_Axis.Normarize(), Crystal.C_Axis.Normarize() };
        C4[] color = [C4.Red, C4.Green, C4.Blue];
        string[] label = ["a", "b", "c"];
        var objects = new List<GLObject>(3);
        for (int i = 0; i < axisVectors.Length; i++)
        {
            if (axisVectors[i].Length2 < 1e-12)
                continue;

            var labelPosition = axisVectors[i].ToOpenTK(); // (260322Ch) 軸方向に対応する球面上の座標へそのまま配置する
            objects.Add(new TextObject(label[i], 13f, labelPosition, 0.05, true, new Material(color[i]), glControlMasterPattern3D)); // (260322Ch) Main window と同じサイズ感で白縁付きにする
        }
        return objects;
    }

    /// <summary>
    /// Rosca-Lambert 等積正方形の強度分布を、球面上の三角形メッシュへ変換する。
    /// 以前のようにセルごとに GLObject を分けず、半球ごとに 1 メッシュへまとめて描画負荷を下げる。
    /// </summary>
    private static ColoredSurfaceMesh CreateMesh_Square(double[] values, int gridSize, MasterPattern.Hemisphere hemisphere, PseudoBitmap referenceBitmap)
    {
        var previewGrid = gridSize; // (260322Ch) メッシュ描画で十分高速なので元の格子サイズをそのまま使う
        var previewValues = values; // (260322Ch)
        if (previewGrid <= 0 || previewValues.Length != previewGrid * previewGrid)
            return null; // (260321Ch)

        var squareLimit = MasterPattern.SquareLimit;
        var step = 2.0 * squareLimit / previewGrid;
        int vertexGrid = previewGrid + 1;
        var positions = GC.AllocateUninitializedArray<V3>(vertexGrid * vertexGrid);
        var argbs = GC.AllocateUninitializedArray<int>(vertexGrid * vertexGrid);
        for (int y = 0; y < vertexGrid; y++)
        {
            var b = squareLimit - y * step;
            int rowOffset = y * vertexGrid;
            for (int x = 0; x < vertexGrid; x++)
            {
                var a = -squareLimit + x * step;
                int index = rowOffset + x;
                positions[index] = MasterPattern.RoscaLambertToSphereSquare(a, b, hemisphere).ToOpenTK(); // (260321Ch)
                var value = GetMasterPattern3DVertexValue(previewValues, previewGrid, x, y); // (260321Ch) 頂点色は隣接セル平均で滑らかにつなぐ
                argbs[index] = GetMasterPattern3DColor(value, referenceBitmap).ToArgb();
            }
        }

        var indices = GC.AllocateUninitializedArray<uint>(previewGrid * previewGrid * 6);
        int cursor = 0;
        for (int y = 0; y < previewGrid; y++)
        {
            int row0 = y * vertexGrid;
            int row1 = (y + 1) * vertexGrid;
            for (int x = 0; x < previewGrid; x++)
            {
                uint i00 = (uint)(row0 + x);
                uint i10 = i00 + 1;
                uint i01 = (uint)(row1 + x);
                uint i11 = i01 + 1;
                indices[cursor++] = i00;
                indices[cursor++] = i10;
                indices[cursor++] = i11;
                indices[cursor++] = i00;
                indices[cursor++] = i11;
                indices[cursor++] = i01;
            }
        }

        // return new ColoredSurfaceMesh(positions, argbs, indices, CreateMasterPattern3DMaterial(C4.White), DrawingMode.Surfaces) { IgnoreNormalSides = true };// (260321Ch) 旧実装: material 生成を helper へ切り出していた
        return new ColoredSurfaceMesh(positions, argbs, indices, new Material(C4.White) { Emission = 1f, Ambient = 0f, Diffuse = 0f, Specular = 0f, SpecularPower = 1f, }, DrawingMode.Surfaces) { IgnoreNormalSides = true };// (260322Ch) 呼び出し元が 1 箇所だけなので material 生成はインライン展開する
    }

    /// <summary>
    /// 六方格子の plane データを六方 Lambert 座標系のまま球面メッシュに変換する。260331Cl 追加
    /// セル中心を頂点とし、隣接 3 セルで三角形を構成する。
    /// </summary>
    private static ColoredSurfaceMesh CreateMesh_Hex(double[] values, int gridSize, MasterPattern.Hemisphere hemisphere, PseudoBitmap referenceBitmap)
    {
        if (gridSize <= 1 || values == null || values.Length != gridSize * gridSize)
            return null;

        int N = (gridSize - 1) / 2;
        double spacing = MasterPattern.HexSpacing(N);

        // 頂点: 有効な六方格子セル中心 → 球面座標
        // vertexMap[linearIndex] → 頂点配列中の index (-1 なら無効セル)
        var vertexMap = new int[gridSize * gridSize];
        Array.Fill(vertexMap, -1);
        var positionList = new List<V3>();
        var argbList = new List<int>();

        for (int v = -N; v <= N; v++)
            for (int u = -N; u <= N; u++)
            {
                if (!MasterPattern.IsValidHexCell(u, v, N))
                    continue;
                int linIdx = MasterPattern.HexLinearIndex(u, v, N);
                var (hx, hy) = MasterPattern.HexAxialToCartesian(u, v, spacing);
                var spherePos = MasterPattern.RoscaLambertToSphereHexSquare(hx, hy, hemisphere);
                vertexMap[linIdx] = positionList.Count;
                positionList.Add(spherePos.ToOpenTK());
                var value = linIdx < values.Length ? values[linIdx] : 0;
                argbList.Add(GetMasterPattern3DColor(value, referenceBitmap).ToArgb());
            }

        if (positionList.Count == 0)
            return null;

        // 三角形: 菱形 (u,v)-(u+1,v)-(u,v+1)-(u+1,v+1) を 2 三角形に分割
        var indexList = new List<uint>();
        for (int v = -N; v <= N - 1; v++)
            for (int u = -N; u <= N - 1; u++)
            {
                int i00 = MasterPattern.IsValidHexCell(u, v, N) ? vertexMap[MasterPattern.HexLinearIndex(u, v, N)] : -1;
                int i10 = MasterPattern.IsValidHexCell(u + 1, v, N) ? vertexMap[MasterPattern.HexLinearIndex(u + 1, v, N)] : -1;
                int i01 = MasterPattern.IsValidHexCell(u, v + 1, N) ? vertexMap[MasterPattern.HexLinearIndex(u, v + 1, N)] : -1;
                int i11 = MasterPattern.IsValidHexCell(u + 1, v + 1, N) ? vertexMap[MasterPattern.HexLinearIndex(u + 1, v + 1, N)] : -1;

                // 上三角形: (u,v), (u+1,v), (u,v+1)
                if (i00 >= 0 && i10 >= 0 && i01 >= 0)
                {
                    indexList.Add((uint)i00);
                    indexList.Add((uint)i10);
                    indexList.Add((uint)i01);
                }
                // 下三角形: (u+1,v), (u+1,v+1), (u,v+1)
                if (i10 >= 0 && i11 >= 0 && i01 >= 0)
                {
                    indexList.Add((uint)i10);
                    indexList.Add((uint)i11);
                    indexList.Add((uint)i01);
                }
            }

        if (indexList.Count == 0)
            return null;

        return new ColoredSurfaceMesh(
            [.. positionList], [.. argbList], [.. indexList],
            new Material(C4.White) { Emission = 1f, Ambient = 0f, Diffuse = 0f, Specular = 0f, SpecularPower = 1f },
            DrawingMode.Surfaces)
        { IgnoreNormalSides = true };
    }

    /// <summary>セル中心値から頂点色を作るため、隣接する 1～4 セルを平均する。</summary>
    private static double GetMasterPattern3DVertexValue(double[] values, int gridSize, int vertexX, int vertexY) // (260322Ch) 旧名: GetMasterPatternPreviewVertexValue
    {
        double sum = 0;
        int count = 0;
        for (int y = Math.Max(0, vertexY - 1); y <= Math.Min(gridSize - 1, vertexY); y++)
            for (int x = Math.Max(0, vertexX - 1); x <= Math.Min(gridSize - 1, vertexX); x++)
            {
                sum += values[y * gridSize + x];
                count++;
            }

        return count == 0 ? 0 : sum / count; // (260321Ch)
    }

    /// <summary>ScalablePictureBoxAdvanced と同じ PseudoBitmap の色変換で 3D polygon の色を返す。</summary>
    private static C4 GetMasterPattern3DColor(double value, PseudoBitmap referenceBitmap) // (260322Ch) 旧名: GetMasterPatternPreviewColor
    {
        if (referenceBitmap?.ColorScale == null || referenceBitmap.ColorScale.Length == 0)
            return C4.Black;

        var minValue = referenceBitmap.MinValue;
        var maxValue = referenceBitmap.MaxValue;
        if (Math.Abs(maxValue - minValue) < 1e-12)
            maxValue = minValue + 1.0; // (260321Ch) PseudoBitmap 側と同様に単色時の分母を確保する

        var colorScale = referenceBitmap.ColorScale;
        var coeff = colorScale.Length / (maxValue - minValue);
        var index = Math.Clamp((int)((value - minValue) * coeff + 0.5), 0, colorScale.Length - 1);
        var (r0, g0, b0) = colorScale[index];
        byte r, g, b;
        if (referenceBitmap.GrayScale)
            r = g = b = b0; // (260321Ch) PseudoBitmap.GetImage() は GrayScale 時に B 成分だけを全チャネルへ使う
        else
            (r, g, b) = (r0, g0, b0);

        if (referenceBitmap.IsNegative)
            (r, g, b) = ((byte)(255 - r), (byte)(255 - g), (byte)(255 - b));
        return new C4(r / 255f, g / 255f, b / 255f, 1f);
    }

    private void checkBoxMasterPattern3DAxisLabel_CheckedChanged(object sender, EventArgs e) => RedrawMasterPattern3DFromCache(); // (260322Ch) MasterPattern3D 上の a / b / c ラベル表示を即座に切り替える

    private void checkBoxMasterPattern3DAxisArrows_CheckedChanged(object sender, EventArgs e) => panelMasterPattern3DAxes.Visible = checkBoxMasterPattern3DAxisArrows.Checked; // (260322Ch) MasterPattern3D axes inset の表示可否を切り替える

    #endregion

    #endregion

    private void checkBoxWithBSEDistribution_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelOutputRange.Enabled = !checkBoxWithBSEDistribution.Checked;
        // DrawEBSD(); // (260327Ch) BSE 分布つき合成と単一スライス表示を即座に切り替える
        DrawEBSD(); DrawOverlays(); // 260723Cl 変更: DrawEBSD は patternBitmap 更新のみになったため、画面反映に DrawOverlays が必要
    }

    /// <summary>260718Cl 追加: 検出器を背面から見た左右反転の X 符号。未チェック(既定)=-1=検出器から試料を見た向き、チェック=+1=左右反転(試料側から見た図)。
    /// パターン(EbsdPatternComposer.BuildLookupTable の ax)・輝度(同 CreateExitRay)・オーバーレイ(ゾーン軸 detX・菊池線 pt.X)の全 X 投影へ一貫して掛ける。(261230Cl 訂正)</summary>
    //260724Cl 定義反転 (作者指示): 未チェック (既定) = 検出器から試料を見る視線ベクトル (自然なカメラ画像) = 旧チェック状態 (xm=−1) と等価。
    //チェック時のみ左右反転 (試料側から見た向き、xm=+1)。⚠レジストリに旧定義のチェック状態が保存されている場合は意味が逆になるので一度チェックを外すこと。
    //旧: private double DetectorXMirror => checkBoxFlipDetectorLeftRight.Checked ? -1.0 : 1.0;
    private double DetectorXMirror => checkBoxFlipDetectorLeftRight.Checked ? 1.0 : -1.0;

    // private void checkBoxFlipDetectorLeftRight_CheckedChanged(object sender, EventArgs e) => DrawEBSD(); // 260718Cl 追加: パターン再描画→Paint 経由でオーバーレイも反転反映
    //private void checkBoxFlipDetectorLeftRight_CheckedChanged(object sender, EventArgs e) { DrawEBSD(); DrawOverlays(); } // 260723Cl 変更: 画面配置が DrawOverlays へ移ったため、ラスター再計算後に表示も更新する
    private void checkBoxFlipDetectorLeftRight_CheckedChanged(object sender, EventArgs e)
    {
        InvalidateIndexingResults(); //260725Ch: XMirror は指数付けの検出器座標系を変えるため、候補と実行中結果を失効させる
        DrawEBSD();
        DrawOverlays();
    }

    private void checkBoxDrawDetectorOutline_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelDetectorOutline.Enabled = checkBoxDrawDetectorOutline.Checked;
        Draw();
    }

    private void checkBoxShowKikuchiLines_CheckedChanged(object sender, EventArgs e)
    {
        flowLayoutPanelKikuchiLines.Enabled = checkBoxShowKikuchiLines.Checked;
        Draw();
    }

    private void colorControlExcessLine_Load(object sender, EventArgs e)
    {

    }

    #region 実測 EBSD パターンの指数付け (方位候補の探索と検出器幾何較正)
    //260726Cl 統合: 独立ファイルだった FormEBSD.Indexing.cs (partial) をここへ取り込み、探索・較正のアルゴリズム本体は
    //Crystallography/EBSD/ (EbsdOrientationSearch・EbsdGeometryCalibrator) へ分離した。このリージョンに残るのは UI orchestration のみ。
    //260725Cl: コントロールの置き場 — 中央列 EBSD pattern 配下の tabControlPatternSettings → Experimental image タブ
    //(探索エンジンのラジオ・Find/Calibrate ボタン・候補 DataGridView)。設計正本 = .project-guidance/ReciPro/ReciPro_EBSD総合設計・実装・高速化・引継ぎ.md §7。
    //260724Cl 方針転換 (作者指示): バンドの離散検出 (Detect bands) と中心線表示・Optimize orientation ボタンを廃止し、
    //「Find orientation candidates」に一本化。裏で Radon 証拠マップへの運動学的テンプレート照合 (EbsdRadonIndexer) で方位を直接探索し、
    //動力学 MasterPattern が生成済みなら上位候補へ ZNCC 精密化を自動連結する。

    //260724Cl 廃止: private List<EbsdBand> detectedBands (バンド離散検出の撤廃に伴い、中心線オーバーレイ表示ごと削除)

    /// <summary>指数付け候補 (スコア降順)</summary>
    private List<EbsdOrientationCandidate> orientationCandidates = null;

    private bool candidateGridInitialized = false;
    private bool skipCandidateSelectionEvent = false;

    /// <summary>解析系ボタンの相互排他 (実行中の二重起動・stale 結果の適用を防ぐ)。260724Cl 追加</summary>
    private bool indexingBusy = false;

    /// <summary>指数付け用反射リストの d 下限 (nm)。260724Cl (/simplify) 追加: 反射生成とステータス表示に二重ハードコードされていた値を一元化 (将来 UI 化候補)</summary>
    private const double KikuchiDLimit = 0.15;

    /// <summary>指数付け結果の世代番号。InvalidateIndexingResults で進み、await 跨ぎで失効した結果の適用を弾く。260725Cl 追加:
    /// indexingBusy は Find/Calibrate ボタンしか無効化しないため、await 中の画像 D&amp;D や検出器幾何の変更で失効させたはずの
    /// 候補が、探索完了後に無条件で復活していた (誤データ表示。クラッシュはしない)</summary>
    private int indexingGeneration = 0;

    /// <summary>画像・幾何変更で不要になった探索/較正のCPU処理を停止する。260725Ch 追加</summary>
    private System.Threading.CancellationTokenSource indexingCts;

    //260724Cl シグネチャ変更: バンド検出廃止に伴い clearBands 引数を削除。旧: private void InvalidateIndexingResults(bool clearBands)
    //260725Cl シグネチャ変更: announceCancel 追加。旧: private void InvalidateIndexingResults()
    /// <summary>画像/幾何の変更で方位候補を失効させる。260724Cl 追加 (Codex 指摘: stale 結果の誤適用防止)</summary>
    /// <param name="announceCancel">実行中なら中止要求をステータスバーへ出す。較正が自分の書き戻し後に呼ぶ場合だけ false</param>
    //private void InvalidateIndexingResults(bool announceCancel = true) // 270102Cl 旧シグネチャ
    internal void InvalidateIndexingResults(bool announceCancel = true)
    {
        indexingGeneration++; // 260725Cl 追加: 実行中の探索結果を失効させる
        //260725Cl 追加 (作者実機指摘): 探索中に幾何などを変えても画面が無反応に見えたので、中止要求を出した時点で表示する
        //(実際の停止はワーカーが次の中止チェックに到達するまで数十 ms 遅れる)
        if (announceCancel && indexingBusy) toolStripStatusLabelSummary.Text = "Canceling...";
        indexingCts?.Cancel(); //260725Ch: 結果を捨てるだけでなく、辞書/Radon探索と較正の残CPU処理も停止
        orientationCandidates = null;
        zoneAxisSolutions = null; //260921Cl: 幾何つきの解も一緒に失効させる (拾った点そのものは残す)
        if (candidateGridInitialized)
        {
            skipCandidateSelectionEvent = true;
            try { dataGridViewEbsdCandidates.Rows.Clear(); }
            finally { skipCandidateSelectionEvent = false; }
        }
    }

    /// <summary>直近に進捗行を書き換えた時刻 (探索開始からの ms)。UI 更新の間引きに使う。260725Cl 追加</summary>
    private long lastIndexingProgressMs;

    /// <summary>進捗行に添える段の名前 (較正の "start 3/40" など)。260726Cl 追加</summary>
    private string indexingStage = "";

    //260726Cl 削除 (作者指示「2 分タイマーなど必要ない。常に最新の情報が出ていればよい」):
    //一時的なピン留め (statusPinnedUntilTick / SetPinnedStatus) は廃止。代わりに DrawEBSD 側で、
    //パターンの中身が変わらない再描画ではステータスを書き換えないようにした (lastEbsdRenderStatusKey)

    /// <summary>
    /// 探索・較正の進捗と経過時間をステータスバーへ出す (MasterPattern/MC と同じ canonical 進捗行)。260725Cl 追加
    /// (作者実機指摘: 探索中にプログレスバーが動かず、経過時間も出ていなかった)。
    /// ワーカースレッドから呼ばれるが、コントロールへの反映は StatusBarHelper 側が自動 Invoke する。
    /// </summary>
    //260726Cl シグネチャ変更: stage 追加 (較正の多点開始で "start 3/40" を出す)。旧: ReportIndexingProgress(double, Stopwatch)
    private void ReportIndexingProgress(double ratio, Stopwatch sw, string stage = null)
    {
        if (!indexingBusy) return; //完了後に遅れて届いた通知で最終表示を壊さない
        if (stage != null) indexingStage = stage;
        long now = sw.ElapsedMilliseconds;
        if (stage == null && ratio < 1 && now - lastIndexingProgressMs < 200) return; //UI 更新は毎秒 5 回まで (段が変わったときは間引かない)
        lastIndexingProgressMs = now;
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, ratio, indexingStage, sw.Elapsed, showRemaining: true);
    }

    /// <summary>探索・較正の終了を進捗行へ書く。完了は 100%、中止・失敗はバーを戻して理由と経過時間だけ残す。260725Cl 追加</summary>
    private void FinishIndexingProgress(Stopwatch sw, string canceledOrFailed = null)
    {
        if (canceledOrFailed == null)
            StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 1.0, "", sw.Elapsed);
        else
        {
            toolStripProgressBar.Value = 0;
            toolStripStatusLabelProgress.Text = $"{canceledOrFailed} after {StatusBarHelper.FormatElapsed(sw.Elapsed)}";
        }
    }

    private bool TryBeginIndexing()
    {
        if (indexingBusy) return false;
        indexingBusy = true;
        lastIndexingProgressMs = 0; //260725Cl
        indexingStage = ""; //260726Cl
        StatusBarHelper.SetProgress(toolStripProgressBar, toolStripStatusLabelProgress, 0, "", TimeSpan.Zero, showRemaining: true); //260725Cl
        indexingCts?.Dispose(); //260725Ch: 前回は EndIndexing で破棄するが、例外的な経路でも古い CTS を保持しない
        indexingCts = new System.Threading.CancellationTokenSource(); //260725Ch
        buttonFindOrientation.Enabled = buttonCalibrateGeometry.Enabled = false; //260724Cl: 廃止 2 ボタンを除去
        //260920Cl 追加 (/simplify2): 実測画像の平坦化はワーカーが読んでいる配列 (SnapshotMatchingContext の DisplayReference) を
        //  その場で書き換えるので、探索・較正の実行中は触らせない。MasterPattern 構築中に源深さ・層厚を止めているのと同じ流儀
        //flowLayoutPanelExpFlatten.Enabled = false; // 270102Cl 変更前: 探索・較正は表示とは別の配列 (背景で割った像) を読むようになったので、止めなくてよい
        return true;
    }

    private void EndIndexing()
    {
        indexingCts?.Dispose(); //260725Ch
        indexingCts = null;
        indexingBusy = false;
        buttonFindOrientation.Enabled = buttonCalibrateGeometry.Enabled = true; //260724Cl: 廃止 2 ボタンを除去
        //if (expPbmp != null) flowLayoutPanelExpFlatten.Enabled = true; //260920Cl 追加 // 270102Cl 変更前
        var tcs = calibrationDoneForHarness; calibrationDoneForHarness = null; tcs?.TrySetResult(); // 260920Cl 追加: ハーネスの待ち合わせ
    }

    #region 手動晶帯軸からの方位探索 260921Cl 追加 (作者指示)

    // 261124Cl 変更前 (作者の決定で操作を Spot ID v2 と揃えたため、下の HandleZoneAxisPick へ置き換え):
    ///// <summary>左ダブルクリック = 追加、Ctrl = 5 画面 px 以内を削除、Shift = 選択して指数を手入力。</summary>
    //private void HandleZoneAxisDoubleClick(Point screen)
    //{
    //    var view = convertScreenToDetector(new PointD(screen.X, screen.Y));
    //    double radiusMm = 5 * Resolution; //「画面上で半径 5 ピクセル以内」(作者指示) を表示 mm へ換算
    //
    //    int near = -1; double best = double.MaxValue;
    //    for (int k = 0; k < zoneAxisPicks.Count; k++)
    //    {
    //        var q = ZoneAxisPixelToView(zoneAxisPicks[k].Col, zoneAxisPicks[k].Row);
    //        double d2 = (q.X - view.X) * (q.X - view.X) + (q.Y - view.Y) * (q.Y - view.Y);
    //        if (d2 < best) { best = d2; near = k; }
    //    }
    //    bool hit = near >= 0 && best <= radiusMm * radiusMm;
    //
    //    if ((ModifierKeys & Keys.Control) == Keys.Control)
    //    {
    //        if (!hit) return;
    //        zoneAxisPicks.RemoveAt(near);
    //        if (selectedZoneAxisPick == near) selectedZoneAxisPick = -1;
    //        else if (selectedZoneAxisPick > near) selectedZoneAxisPick--;
    //    }
    //    else if ((ModifierKeys & Keys.Shift) == Keys.Shift)
    //    {
    //        if (!hit) return;
    //        selectedZoneAxisPick = near;
    //    }
    //    else
    //    {
    //        var (col, row) = ZoneAxisViewToPixel(view);
    //        if (col < 0 || row < 0 || col > expPbmp.Width - 1 || row > expPbmp.Height - 1) return; //画像の外は拾わない
    //        zoneAxisPicks.Add(new EbsdZoneAxisPick(col, row));
    //        selectedZoneAxisPick = zoneAxisPicks.Count - 1;
    //    }
    //    SyncZoneAxisIndexControl();
    //    InvalidateIndexingResults(); //点が変われば前の候補は無効
    //    ReportZoneAxisStatus();
    //    DrawOverlays();
    //}

    /// <summary>261124Cl 追加: 晶帯軸の点の編集の種類</summary>
    private enum ZoneAxisPickAction { Add, Select, Remove }

    /// <summary>261124Cl 追加 (作者の決定: 操作を Spot ID v2 と揃える。旧 HandleZoneAxisDoubleClick を置き換え):
    /// 左ダブルクリック = 追加、左クリック = 画面上 5 px 以内の点を選んで指数を手入力、Ctrl + 右クリック = 画面上 5 px 以内の点を削除。
    /// 旧は 左ダブルクリック = 追加、Ctrl + 左ダブルクリック = 削除、Shift + 左ダブルクリック = 選択 だった
    /// (Ctrl + 左ダブルクリックが Spot ID v2 では「直接スポットとして追加」で、意味が逆だった)</summary>
    private void HandleZoneAxisPick(Point screen, ZoneAxisPickAction action)
    {
        var view = convertScreenToDetector(new PointD(screen.X, screen.Y));
        double radiusMm = 5 * Resolution; //「画面上で半径 5 ピクセル以内」(作者指示) を表示 mm へ換算

        int near = -1; double best = double.MaxValue;
        for (int k = 0; k < zoneAxisPicks.Count; k++)
        {
            var q = ZoneAxisPixelToView(zoneAxisPicks[k].Col, zoneAxisPicks[k].Row);
            double d2 = (q.X - view.X) * (q.X - view.X) + (q.Y - view.Y) * (q.Y - view.Y);
            if (d2 < best) { best = d2; near = k; }
        }
        bool hit = near >= 0 && best <= radiusMm * radiusMm;

        if (action == ZoneAxisPickAction.Select)
        {
            if (!hit || selectedZoneAxisPick == near) return;
            selectedZoneAxisPick = near;
        }
        else if (action == ZoneAxisPickAction.Remove)
        {
            if (!hit) return;
            zoneAxisPicks.RemoveAt(near);
            if (selectedZoneAxisPick == near) selectedZoneAxisPick = -1;
            else if (selectedZoneAxisPick > near) selectedZoneAxisPick--;
        }
        else
        {
            var (col, row) = ZoneAxisViewToPixel(view);
            if (col < 0 || row < 0 || col > expPbmp.Width - 1 || row > expPbmp.Height - 1) return; //画像の外は拾わない
            zoneAxisPicks.Add(new EbsdZoneAxisPick(col, row));
            selectedZoneAxisPick = zoneAxisPicks.Count - 1;
        }
        SyncZoneAxisIndexControl();
        if (action != ZoneAxisPickAction.Select) InvalidateIndexingResults(); //点が変われば前の候補は無効 (選ぶだけでは点の集合は変わらないので消さない)
        ReportZoneAxisStatus(); // 選んだときもステータスの「#n selected」を合わせる
        DrawOverlays();
    }

    /// <summary>選択中の点の指数を indexControlZoneAxis へ反映する (プログラム側からの書き戻し)</summary>
    private void SyncZoneAxisIndexControl()
    {
        skipZoneAxisIndexEvent = true;
        try
        {
            var fx = (uint)selectedZoneAxisPick < (uint)zoneAxisPicks.Count ? zoneAxisPicks[selectedZoneAxisPick].FixedIndex : null;
            indexControlZoneAxis.Values = fx is { } v ? (v.U, v.V, v.W) : (0, 0, 0);
            indexControlZoneAxis.Enabled = checkBoxPickZoneAxis.Checked && selectedZoneAxisPick >= 0; //260921Cl: 真の条件はここ 1 箇所だけ
        }
        finally { skipZoneAxisIndexEvent = false; }
    }

    /// <summary>作者が [u v w] を打ったら、選択中の点の拘束条件にする (0 0 0 で自動へ戻す)</summary>
    private void indexControlZoneAxis_ValueChanged(object sender, EventArgs e)
    {
        if (skipZoneAxisIndexEvent || (uint)selectedZoneAxisPick >= (uint)zoneAxisPicks.Count) return;
        var (u, v, w) = indexControlZoneAxis.Values;
        var p = zoneAxisPicks[selectedZoneAxisPick];
        zoneAxisPicks[selectedZoneAxisPick] = new EbsdZoneAxisPick(p.Col, p.Row, u == 0 && v == 0 && w == 0 ? null : (u, v, w));
        InvalidateIndexingResults();
        ReportZoneAxisStatus();
        DrawOverlays();
    }

    private void checkBoxPickZoneAxis_CheckedChanged(object sender, EventArgs e)
    {
        //260921Cl 変更: Enabled の式を 2 通り持つとイベント順で結果が変わるので SyncZoneAxisIndexControl に一本化。
        //  旧: indexControlZoneAxis.Enabled = checkBoxPickZoneAxis.Checked && selectedZoneAxisPick >= 0;
        SyncZoneAxisIndexControl();
        ReportZoneAxisStatus();
        DrawOverlays();
    }

    private void buttonClearZoneAxis_Click(object sender, EventArgs e)
    {
        ClearZoneAxisPicks();
        InvalidateIndexingResults();
        ReportZoneAxisStatus();
        DrawOverlays();
    }

    /// <summary>拾った点と選択状態を捨てる。画像の読み込み直しと Clear ボタンの両方から呼ぶ</summary>
    private void ClearZoneAxisPicks()
    {
        zoneAxisPicks.Clear();
        selectedZoneAxisPick = -1;
        zoneAxisSolutions = null;
        if (indexControlZoneAxis != null) SyncZoneAxisIndexControl();
    }

    private void ReportZoneAxisStatus()
    {
        if (!ZoneAxisPickingActive) return;
        int fixedCount = zoneAxisPicks.Count(p => p.FixedIndex != null);
        toolStripStatusLabelDetail.Text = zoneAxisPicks.Count == 0
            ? "Zone axis: double-click the band intersections (3 or more; 4 or more to refine the geometry)"
            : $"Zone axis: {zoneAxisPicks.Count} picked" + (fixedCount > 0 ? $", {fixedCount} with a typed index" : "")
                + (selectedZoneAxisPick >= 0 ? $", #{selectedZoneAxisPick + 1} selected" : "");
    }

    /// <summary>拾った晶帯軸から方位 (と検出器幾何) を探す</summary>
    private void buttonFindZoneAxis_Click(object sender, EventArgs e)
    {
        if (expPbmp == null) { MessageBox.Show(this, "Load an experimental image first.", "Zone axis", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (zoneAxisPicks.Count < 2)
        { MessageBox.Show(this, "Pick at least 2 band intersections (3 or more is recommended).", "Zone axis", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        // 261105Cl 追加 (監査 F21): 方位探索・較正の最中は走らせない (候補一覧を書き換えたあとで実行中の探索の結果に上書きされる。探索側は世代を見ているが、この探索は世代を進めない)
        if (indexingBusy)
        {
            toolStripStatusLabelSummary.Text = "Wait for the running orientation search or geometry calibration to finish.";
            return;
        }
        // 261105Cl 追加 (監査 F21): カメラ長 0 (検出器面が照射点を通る。Y・Z・Tilt の組み合わせで入力できる) では下の BuildDetectorGeometry
        //   (EbsdDetectorGeometry のコンストラクタ) が ArgumentException を投げ、このハンドラには try が無いので未捕捉の例外になっていた。DrawZoneAxisPicks と同じしきい値
        if (CameraLength2 <= 1E-6)
        { MessageBox.Show(this, "The detector plane passes through the beam-impact point (camera length 0). Check Y, Z and Tilt of the detector.", "Zone axis", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

        var sw = Stopwatch.StartNew();
        var geom = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height);
        var crystal = Crystal;
        //指数付け用の反射リストを一時生成し、表示用 VectorOfG_KikuchiLine は退避→復元する (Find と同じ流儀)
        var backup = crystal.VectorOfG_KikuchiLine;
        List<EbsdZoneAxisSolution> solutions = [];
        double usedToleranceDeg = 2.0;
        try
        {
            crystal.SetVectorOfG_KikuchiLine(KikuchiDLimit, waveLengthControl.WaveSource);
            var syms = EbsdDictionaryIndexer.GetProperRotations(crystal);
            //許容差は段階的に緩める。検出器幾何が実測とずれていると 2° では対の角度が合わないので、
            //見つからなければ 5° で拾い直す (どちらで当たったかはステータスに出す)
            foreach (var tol in new[] { 2.0, 5.0 })
            {
                //260921Cl: 引数は IReadOnlyList<EbsdZoneAxisPick> なので [.. ] のコピーは不要 (許容差リトライで 2 回コピーしていた)
                solutions = EbsdZoneAxisIndexer.Index(zoneAxisPicks, geom, crystal,
                    toleranceDeg: tol, maxCandidates: 10,
                    refineGeometry: checkBoxZoneAxisRefineGeometry.Checked,
                    properSymmetries: syms is { Length: > 0 } ? syms : null);
                usedToleranceDeg = tol;
                if (solutions.Count > 0) break;
            }
        }
        finally { crystal.VectorOfG_KikuchiLine = backup; }

        zoneAxisSolutions = solutions;
        //既存の候補一覧へ流し込む (行を選ぶと方位が適用される仕組みをそのまま使う)
        orientationCandidates = [.. solutions.Select(s =>
        {
            var c = new EbsdOrientationCandidate
            {
                Rotation = s.Rotation, Score = s.Score, IsZoneAxis = true,
                AssignedBands = s.Assigned, TotalBands = zoneAxisPicks.Count, AngularRmsDeg = s.RmsDeg,
                //260921Cl: 幾何は候補自身に持たせる (別リストで添字合わせをしない。EbsdOrientationCandidate.Geometry の ⚠ 参照)
                Geometry = s.Geometry, GeometryShiftMm = s.GeometryShiftMm,
            };
            for (int k = 0; k < s.Assignments.Length; k++)
                if (s.Assignments[k] is { } a) c.Assignments[k] = (a.U, a.V, a.W);
            return c;
        })];
        FillCandidateGrid();

        toolStripStatusLabelSummary.Text = "Zone axis search";
        toolStripStatusLabelDetail.Text = solutions.Count == 0
            ? $"No orientation explains the {zoneAxisPicks.Count} picked zone axes. Check the detector geometry, or pick more points."
            : $"{solutions.Count} candidates, best: {solutions[0].Assigned}/{zoneAxisPicks.Count} assigned, "
                + $"{solutions[0].RmsDeg:f2} deg / {solutions[0].RmsPx:f1} px rms"
                + (solutions[0].GeometryShiftMm > 0 ? $", detector centre moved {solutions[0].GeometryShiftMm:f3} mm" : "")
                + (usedToleranceDeg > 2.0 ? $", needed {usedToleranceDeg:f0} deg tolerance (check the detector geometry)" : "")
                + $", {StatusBarHelper.FormatElapsed(sw.Elapsed)}. Click a row to apply.";
        DrawOverlays();
    }

    /// <summary>拾った晶帯軸を丸と番号で描く。指数が決まっていれば [u v w] も添える。
    /// 座標系は DrawOverlays の変換 (表示パターン mm) に合わせる</summary>
    private void DrawZoneAxisPicks(Graphics g)
    {
        if (zoneAxisPicks.Count == 0 || expPbmp == null) return;
        //260921Cl 追加: 退化配置 (カメラ長 0。DetY に 0 を入力すると作れてしまう) では
        //  EbsdDetectorGeometry のコンストラクタが例外を投げる。DrawEBSD には同じガードがあるが
        //  この描画経路には無く、拾った点がある状態で DetY=0 にすると描画ハンドラから未捕捉で飛んでいた
        if (CameraLength2 <= 1E-6) return;
        float r = (float)(6 * Resolution); //画面上でおよそ 6 px の丸
        using var pen = new Pen(Color.Cyan, (float)(1.5 * Resolution));
        using var penSel = new Pen(Color.Yellow, (float)(2.5 * Resolution));
        using var brush = new SolidBrush(Color.Cyan);
        using var brushSel = new SolidBrush(Color.Yellow);
        using var font = new Font(WineCompat.Resolve("Segoe UI"), (float)(11 * Resolution), GraphicsUnit.Pixel); //260921Cl 変更: paint 系のフォント族は WineCompat.Resolve を通す規約 (旧: new Font("Segoe UI", …))
        for (int k = 0; k < zoneAxisPicks.Count; k++)
        {
            var p = ZoneAxisPixelToView(zoneAxisPicks[k].Col, zoneAxisPicks[k].Row);
            bool sel = k == selectedZoneAxisPick;
            g.DrawEllipse(sel ? penSel : pen, (float)(p.X - r), (float)(p.Y - r), 2 * r, 2 * r);
            g.DrawLine(sel ? penSel : pen, (float)(p.X - r * 1.8), (float)p.Y, (float)(p.X - r * 0.4), (float)p.Y);
            g.DrawLine(sel ? penSel : pen, (float)(p.X + r * 0.4), (float)p.Y, (float)(p.X + r * 1.8), (float)p.Y);
            //番号と、決まっていれば指数
            string label = $"{k + 1}";
            var idx = zoneAxisPicks[k].FixedIndex;
            if (idx is null && zoneAxisSolutions is { Count: > 0 } && k < zoneAxisSolutions[0].Assignments.Length)
                idx = zoneAxisSolutions[0].Assignments[k];
            if (idx is { } v) label += $" [{v.U} {v.V} {v.W}]";
            g.DrawString(label, font, sel ? brushSel : brush, (float)(p.X + r * 1.2), (float)(p.Y - r * 2.4));
        }
    }

    #endregion

    /// <summary>現在の UI 値から、実測画像のピクセルグリッドを基準にした検出器幾何スナップショットを作る</summary>
    private EbsdDetectorGeometry BuildDetectorGeometry(int imageWidth, int imageHeight)
        => new(DetTilt, DetX, DetY, DetZ, DetHalfWidth * 2 / imageWidth, imageWidth, imageHeight, DetectorXMirror, SmpTilt);

    //260724Cl 廃止: buttonDetectBands_Click / DrawDetectedBands (バンド離散検出とその中心線・縁点オーバーレイの撤廃。
    //検出パイプライン自体は EbsdBandDetector.Detect として Crystallography 側に残置 — 検証ハーネスが使用)

    #region 方位候補の探索 (Radon テンプレート照合 + ZNCC 自動精密化)

    /// <summary>260922Cl 追加: 方位探索の調整パラメータ。既定 = 従来の動作。261231Cl: 「検出器位置も最適化」をオンにすると、代わりに <see cref="EbsdSearchOptions.GeometryRobust"/> を使う (作者の決定 2026-10-18)</summary>
    internal EbsdSearchOptions SearchOptions { get; set; } = EbsdSearchOptions.Default;

    private async void buttonFindOrientation_Click(object sender, EventArgs e)
    {
        if (expPbmp == null)
        {
            MessageBox.Show(this, "Load an experimental image first (drag && drop an image file).", "Find orientation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        //260724Cl 追加: Dictionary indexing (Primary) は MasterPattern 由来の辞書パターンと総当たり比較するため生成済みが必須
        bool useDictionary = radioButtonIndexingDictionary.Checked;
        if (useDictionary && MasterPattern == null)
        {
            MessageBox.Show(this, "Dictionary search requires the dynamical master pattern. Build it first, or use Radon search.", "Find orientation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        // 261231Cl 追加: 検出器の位置も探すときは、上位の候補をシミュレーションパターンとの相関で較正して並べ直すので、マスターパターンが必須
        bool searchGeometry = checkBoxIndexingGeometry.Checked;
        if (searchGeometry && MasterPattern == null)
        {
            MessageBox.Show(this, "Searching for the detector position requires the dynamical master pattern. Build it first, or clear this option.", "Find orientation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (amorphousLayerDebounce.Enabled) AmorphousLayerDebounce_Tick(sender, e); // 261231Cl 追加: 待っている再ビニングを済ませ、今の重みで照合する
        if (!TryBeginIndexing()) return;
        int generation = indexingGeneration; // 260725Cl 追加: await 中に画像・幾何が変わったら結果を捨てる
        var cancel = indexingCts.Token; //260725Ch: 無効化時に実計算も停止する
        toolStripStatusLabelSummary.Text = "Searching orientation candidates...";
        var sw = Stopwatch.StartNew(); //260725Cl: 中止・失敗時にも経過時間を出すので try の外で開始する
        try
        {
            var geom = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height);
            var crystal = Crystal;

            //指数付け用の反射リスト (d>1.5Å) を UI スレッド上で一時生成し、表示用 VectorOfG_KikuchiLine は退避→復元する
            //(描画スレッドと共有される crystal 状態をワーカーから書き換えないため。生成は数十 ms。例外時も finally で必ず復元)
            var backup = crystal.VectorOfG_KikuchiLine;
            Vector3D[] reflections;
            try
            {
                crystal.SetVectorOfG_KikuchiLine(KikuchiDLimit, waveLengthControl.WaveSource);
                reflections = [.. crystal.VectorOfG_KikuchiLine];
            }
            finally { crystal.VectorOfG_KikuchiLine = backup; }

            //var values = expPbmp.SrcValuesGray; //260921Cl 変更前
            //260921Cl 変更: 表示用の値 (実測の Flatten background が ON なら「原画像 − ぼかし」= 平均ほぼ 0・負値あり) を渡していた。
            //  Radon の前処理は背景で**割り**、辞書・ZNCC の RobustPreprocess は log(強度/背景) を取るので、正の生強度が前提。
            //  SnapshotMatchingContext は 260920Cl に生値へ直したが、探索本体 (EbsdOrientationSearch.Run) はこちらが漏れていた
            //var values = expImageRaw.Length == expPbmp.Width * expPbmp.Height ? expImageRaw : expPbmp.SrcValuesGray; // 270102Cl 変更前
            var values = expImageMeasured.Length == expPbmp.Width * expPbmp.Height ? expImageMeasured : expPbmp.SrcValuesGray; // 270102Cl 変更: 欠損 (NaN) を最小値で埋めた値だと、暗い線と取り違えうる
            int iw = expPbmp.Width, ih = expPbmp.Height;
            double wl = WaveLength; //nm (pair-angle シードの幅尤度用)

            //動力学 MasterPattern が生成済みなら ZNCC 複合ランクを自動連結 (旧 Optimize orientation ボタン相当。260724Cl 作者指示)。
            //複合ランクの設計根拠 (生 ZNCC 再ランクが有害な理由・証拠飽和 cap・トップのみ精密化) は EbsdOrientationSearch のクラスコメント参照
            bool refineByZncc = MasterPattern != null;
            //var ctx = refineByZncc ? SnapshotMatchingContext() : null; // 270102Cl 変更前
            var snapshot = refineByZncc ? SnapshotMatchingContext() : null;
            //260725Cl: UI スレッドで結晶状態をスナップショット。FZ 除外は proper 回転 1 個 (monoclinic C2) のみ実測検証済みなので、
            //cubic/hex 等の高対称系は pruning on/off の候補一致を検証するまで安全側で無効化する (Codex 裁定 260725。実測パターンが揃ったら解除)
            var properSyms = useDictionary && EbsdDictionaryIndexer.GetProperRotations(crystal) is { Length: 1 } syms ? syms : null;

            void Report(double r) => ReportIndexingProgress(r, sw); //260725Cl: 粗探索から進捗と経過時間を受ける
            //260726Cl: 探索本体は Crystallography/EBSD/EbsdOrientationSearch.cs へ分離 (旧はこの Task.Run の中に直書きしていた)
            //var searchOptions = SearchOptions; //260922Cl 追加: UI スレッドで捕捉 // 261231Cl 変更前
            var searchOptions = searchGeometry ? EbsdSearchOptions.GeometryRobust : SearchOptions; // 261231Cl 変更
            //var candidates = await Task.Run(() => EbsdOrientationSearch.Run(values, iw, ih, geom, reflections, wl, useDictionary, ctx,
            //    //properSymmetries: properSyms, maxCandidates: 10, cancel: cancel, progress: Report), cancel); //260725Ch //260922Cl 変更前
            //    properSymmetries: properSyms, maxCandidates: 10, cancel: cancel, progress: Report, options: searchOptions), cancel); // 270102Cl 変更前
            var candidates = await Task.Run(() =>
            {
                var ctx = snapshot?.Invoke();
                var image = ctx?.DisplayReference ?? EbsdPatternResidual.Flatten(values, iw, ih); // 270102Cl 変更: 滑らかな背景で割った像で探す (理由は SnapshotMatchingContext)
                return EbsdOrientationSearch.Run(image, iw, ih, geom, reflections, wl, useDictionary, ctx,
                    properSymmetries: properSyms, maxCandidates: 10, cancel: cancel, progress: Report, options: searchOptions);
            }, cancel);
            sw.Stop();

            //260725Cl 追加: 探索中に実測画像の差し替えや検出器幾何の変更があった場合、この結果は既に失効しているので適用しない
            if (generation != indexingGeneration)
            {
                toolStripStatusLabelSummary.Text = "Orientation search discarded (the image or geometry changed)";
                FinishIndexingProgress(sw, "Canceled"); //260725Cl
                return;
            }
            // 261231Cl 追加: 位置を動かさなかった候補にも元の位置を持たせる (無いままだと、動いた候補の次に選んだとき、前の候補の位置が残る)
            if (searchGeometry) foreach (var c in candidates) c.Geometry ??= geom;
            orientationCandidates = candidates;
            zoneAxisSolutions = null; //260921Cl: 候補を差し替えたらオーバーレイのラベル元も失効させる (幾何は候補自身が持つので事故にはならない)
            FillCandidateGrid();
            FinishIndexingProgress(sw); //260725Cl: 進捗行を 100% で締める
            //260724Cl: 使用モードを明示 (Codex 裁定)。旧: (refineByZncc ? " (ZNCC refined)" : "")
            toolStripStatusLabelSummary.Text = $"Orientation search: {candidates.Count} candidates" +
                (useDictionary ? " (Dictionary + ZNCC combo)" : refineByZncc ? " (Radon + ZNCC combo)" : " (Radon only)"); //260724Cl: Dictionary モード表示追加
            //toolStripStatusLabelDetail.Text = $"{sw.Elapsed.TotalMilliseconds:f0} ms, {reflections.Length} reflections (d>{KikuchiDLimit * 10:0.#}A). Click a row to apply the orientation."; //260724Cl (/simplify): 表示値を定数から導出 // 261231Cl 変更前
            toolStripStatusLabelDetail.Text = $"{sw.Elapsed.TotalMilliseconds:f0} ms, {reflections.Length} reflections (d>{KikuchiDLimit * 10:0.#}A)"
                + (searchGeometry && candidates.Count > 0 ? $", detector centre moved {candidates[0].GeometryShiftMm:f2} mm (best candidate)" : "") + ". Click a row to apply the orientation."; // 261231Cl 変更: 検出器の位置も探したときは、最上位の候補の動いた距離も出す
        }
        catch (OperationCanceledException) //260725Ch: 入力変更による正常な中止を失敗表示にしない
        {
            toolStripStatusLabelSummary.Text = generation == indexingGeneration ? "Orientation search canceled" : "Orientation search discarded (the image or geometry changed)";
            toolStripStatusLabelDetail.Text = "";
            FinishIndexingProgress(sw, "Canceled"); //260725Cl
        }
        catch (Exception ex)
        {
            toolStripStatusLabelSummary.Text = "Orientation search failed";
            toolStripStatusLabelDetail.Text = ex.Message;
            FinishIndexingProgress(sw, "Failed"); //260725Cl
        }
        finally { EndIndexing(); }
    }

    private void EnsureCandidateGridColumns()
    {
        if (candidateGridInitialized) return;
        candidateGridInitialized = true;
        var g = dataGridViewEbsdCandidates;
        g.AllowUserToAddRows = false;
        g.ReadOnly = true;
        g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        //260724Cl: Radon 方位探索用に列を再構成 (Score=SNR z 値、Bands=強い証拠を持つ予測バンド/視野内予測バンド、RMS° 列は廃止)
        //260725Cl 変更: 幅を DPI 換算 + 最終列を Fill に。旧実装は 96 DPI 前提の生ピクセル固定だったため、
        //フォントだけ DPI で拡大して高 DPI でヘッダが文字切れし、かつ固定合計幅がグリッド実幅を超えて常時横スクロールになっていた
        //(BeamInteraction 4 表の [project_minitable_readonly_grid] と同型の問題)
        int Dpi(int px96) => (int)Math.Round(px96 * DeviceDpi / 96.0);
        //旧: Width = 24 / 46 / 44 / 48 / 284 (px 固定)
        g.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "#", Width = Dpi(28) },
            new DataGridViewTextBoxColumn { HeaderText = "Score", Width = Dpi(52) },
            new DataGridViewTextBoxColumn { HeaderText = "Bands", Width = Dpi(52) },
            new DataGridViewTextBoxColumn { HeaderText = "ZNCC", Width = Dpi(52) },
            //残り幅を最終列が吸収する (hkl 列は内容が可変長なので Fill が自然。横スクロールバーも出なくなる)
            new DataGridViewTextBoxColumn { HeaderText = "Strong bands (hkl)", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = Dpi(120) });
        g.SelectionChanged += dataGridViewEbsdCandidates_SelectionChanged;
    }

    private void FillCandidateGrid()
    {
        EnsureCandidateGridColumns();
        var g = dataGridViewEbsdCandidates;
        skipCandidateSelectionEvent = true;
        try
        {
            g.Rows.Clear();
            if (orientationCandidates != null)
                foreach (var (c, i) in orientationCandidates.Select((c, i) => (c, i)))
                    //260725Cl: Score も非有限ガード (辞書経路は ScoreOrientations の double.MinValue センチネル
                    //= 視野内予測バンドが 4 本未満のとき をそのまま入れるため、309 桁の数値がセルに出るのを防ぐ)
                    //g.Rows.Add(i, double.IsFinite(c.Score) ? $"{c.Score:f1}" : "-", $"{c.AssignedBands}/{c.TotalBands}", //260725Ch 変更前: double.MinValue は finite なので 309 桁表示になっていた
                    //    double.IsNaN(c.Zncc) ? "-" : $"{c.Zncc:f3}", c.HklText);
                    g.Rows.Add(i, c.Score != double.MinValue && double.IsFinite(c.Score) ? $"{c.Score:f1}" : "-", $"{c.AssignedBands}/{c.TotalBands}", //260725Ch
                        double.IsFinite(c.Zncc) ? $"{c.Zncc:f3}" : "-", c.HklText); //260724Cl: AssignmentText (band:hkl) → HklText
            g.ClearSelection();
        }
        finally { skipCandidateSelectionEvent = false; }
    }

    /// <summary>候補行の選択で方位を全アプリへ適用 (シミュレーションが実測に重なって描画される)</summary>
    private void dataGridViewEbsdCandidates_SelectionChanged(object sender, EventArgs e)
    {
        if (skipCandidateSelectionEvent || orientationCandidates == null || dataGridViewEbsdCandidates.SelectedRows.Count == 0) return;
        //int idx = dataGridViewEbsdCandidates.SelectedRows[0].Index; // 261231Cl 変更前
        int idx = (int)dataGridViewEbsdCandidates.SelectedRows[0].Cells[0].Value; // 261231Cl 変更: 見出しのクリックで並べ替えると行の位置と候補の番号がずれるので、先頭の列 (#) の番号を使う
        if ((uint)idx >= (uint)orientationCandidates.Count) return;
        //260921Cl 追加: 幾何も最適化した候補は、方位と一緒に検出器中心も適用する
        //(作者が「+ 幾何」を明示的に選んだときだけ Geometry が入るので、黙って幾何が変わることはない)
        //260921Cl 変更: 旧は zoneAxisSolutions[idx] という**別リストの同添字**から引いていた。
        //  buttonFindOrientation_Click は候補だけ差し替えるので、晶帯軸探索のあとに Radon 探索を走らせると
        //  古い晶帯軸解の幾何が Radon 候補へ適用される不具合になっていた。候補自身に持たせて構造的に断つ。
        //  ⚠ 幾何を持つ候補は「動いていない (shift 0)」ものも含めて必ず適用する。条件付きにすると、
        //  動かした候補の次に動かさない候補を選んだとき前の幾何が残る。
        // if (orientationCandidates[idx].Geometry is { } g) // 261105Cl 変更前
        // {
        //     skipViewEvent = true;
        //     try
        //     {
        //         numericBoxXofDet.Value = g.DetX; numericBoxYofDet.Value = g.DetY; numericBoxZofDet.Value = g.DetZ;
        //     }
        //     finally { skipViewEvent = false; }
        // }
        // FormMain.SetRotation(orientationCandidates[idx].Rotation);
        // 261105Cl 変更 (監査 #26): 抑止フラグが違っていた (skipViewEvent は表示用。幾何の欄のハンドラは skipDetectorGeometryEvent を見る)。
        //   X を書いた時点で numericBoxDetectorGeometry_ValueChanged → InvalidateIndexingResults が候補一覧を null にし、
        //   Y・Z を書いたあと orientationCandidates[idx] で NullReferenceException だった。較正 (buttonCalibrateGeometry_Click) と同じ書き戻し方にする:
        //   正しいフラグで 3 欄を書き、傾斜係数を明示的に更新する。候補一覧は残す (各候補が自分の幾何を持つので、別の行を選べばその幾何が入る)
        var candidate = orientationCandidates[idx];
        if (candidate.Geometry is { } g)
        {
            skipDetectorGeometryEvent = true;
            try
            {
                numericBoxXofDet.Value = Math.Clamp(g.DetX, numericBoxXofDet.Minimum, numericBoxXofDet.Maximum);
                numericBoxYofDet.Value = Math.Clamp(g.DetY, numericBoxYofDet.Minimum, numericBoxYofDet.Maximum);
                numericBoxZofDet.Value = Math.Clamp(g.DetZ, numericBoxZofDet.Minimum, numericBoxZofDet.Maximum);
            }
            finally { skipDetectorGeometryEvent = false; }
            UpdateEbsdTiltCoeffs();
            CalcStatisticsLater(); // 261231Cl 追加
            // 実行中の探索・較正は旧い幾何で計算しているので結果を捨てさせる (候補一覧そのものは消さない。InvalidateIndexingResults の前半だけ)
            if (indexingBusy) { indexingGeneration++; indexingCts?.Cancel(); }
        }
        FormMain.SetRotation(candidate.Rotation); //Draw は SetRotation → FormMain 経由で走る
    }

    #endregion

    #region ZNCC 用スナップショット・検出器幾何較正 (動力学 MasterPattern 必須)

    //260725Cl (/simplify): ローカル PerturbRotation は EbsdIndexer.PerturbRotation へ統合 (Crystallography 側の
    //EbsdDictionaryIndexer.Perturb・EbsdRadonIndexer.Perturb と 3 重複していた。式・演算順・規約 (試料系左摂動) は同一)

    /// <summary>MC 重み合成パターンのキャッシュ (MasterPattern と mcDistribution の組が同一なら再利用、合成は ~100ms)。260724Cl 追加</summary>
    //260920Cl 変更: キャッシュキーに E_c を足す。E_c を変えても Mp/Dist は同一なので、旧キーのままだと古い合成を返していた
    //旧: private (MasterPattern Mp, EbsdMonteCarloDistribution Dist, float[] Pos, float[] Neg) composedPatternCache;
    //260921Cl 変更 (深さ写像 A2、段階 4): 大域の重みを検出器画像の画素平均にしたので、キーに検出器幾何も足す
    //旧: private (MasterPattern Mp, EbsdMonteCarloDistribution Dist, double Ec, float[] Pos, float[] Neg) composedPatternCache;
    private (MasterPattern Mp, EbsdMonteCarloDistribution Dist, double Ec, (double, double, double, double, double, double, int, int, double) Geometry, float[] Pos, float[] Neg) composedPatternCache;

    /// <summary>ZNCC 系操作に必要な状態を UI スレッド上でスナップショットする (ワーカーからコントロールを読まないため)。260724Cl 追加</summary>
    //260726Cl 戻り値変更: 匿名タプル → EbsdMatchingContext (Crystallography 側の record。探索・較正の両方へそのまま渡せる)
    //private EbsdMatchingContext SnapshotMatchingContext() // 270102Cl 旧シグネチャ
    /// <returns>270102Cl 変更: 残りの重い計算 (実測の像を背景で割る) をして context を作る関数。ワーカーで 1 回だけ呼ぶ</returns>
    private Func<EbsdMatchingContext> SnapshotMatchingContext()
    {
        var geom = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height);
        var mp = MasterPattern;
        float[] pos, neg;
        EbsdMonteCarloDistribution distribution = null; // 270102Cl 追加: 背景の形の計算に使う電子の分布
        //260724Cl 改訂 (作者指示「エネルギー 1 点はまずい」): MC 分布があれば全ビン平均重みの微分合成パターン
        //(実稼働の表示合成 model 2 のグローバル近似) を ZNCC 比較に使う。単一スライスより実測との相関が上がることをハーネスで実証。
        //MC 未実行 (通常は MasterPattern build 前段で必ず走る) 時のみ旧来の trackBar 選択単一スライスへフォールバック
        //if (mcDistribution != null) // 260727Cl 変更前: 格子一致を見ておらず、ずれた重みで合成した参照パターンで採点し得た
        if (EnsureMcDistributionMatchesMasterPattern()) // 260727Cl
        {
            //260920Cl 変更: 表示合成と同じ A(E) を ZNCC 側にも掛ける (目的関数が別のパターンを見ないようにする)
            double ecForMatching = ComposerCoherenceLossDecayKeV;
            //260921Cl 追加 (深さ写像 A2、段階 4): 大域の重みは「この検出器画像の画素で作った A2 重みの平均」(ComputeDetectorAverageSliceWeights)。
            //  射出半球全体で平均すると、検出器が見ない表面すれすれ (経路の長い) 方向まで混ざる。
            //  ⚠ 幾何較正は較正中に幾何を動かすが、参照パターンはこのスナップショットの幾何で作ったものを固定して使う (重みの変化は小さいので近似として許す)
            var geomKey = (geom.DetTilt, geom.DetX, geom.DetY, geom.DetZ, geom.PixelSize, geom.SampleTilt, geom.WidthPx, geom.HeightPx, geom.XMirror);
            if (!ReferenceEquals(composedPatternCache.Mp, mp) || !ReferenceEquals(composedPatternCache.Dist, mcDistribution)
                || !composedPatternCache.Ec.Equals(ecForMatching) //NaN 同士も等しいとみなしたいので Equals
                || !composedPatternCache.Geometry.Equals(geomKey)) //260921Cl 追加
            {
                //var (p, n) = mcDistribution.ComposeGlobalWeightedPattern(mp, Voltage, ecForMatching); //260921Cl 変更前
                //composedPatternCache = (mp, mcDistribution, ecForMatching, p, n); //260921Cl 変更前
                var detectorWeights = EbsdPatternComposer.ComputeDetectorAverageSliceWeights(mcDistribution, geom);
                var (p, n) = mcDistribution.ComposeGlobalWeightedPattern(mp, Voltage, ecForMatching, detectorWeights);
                composedPatternCache = (mp, mcDistribution, ecForMatching, geomKey, p, n);
            }
            (pos, neg) = (composedPatternCache.Pos, composedPatternCache.Neg);
            distribution = mcDistribution; // 270102Cl 追加
        }
        else
        {
            int eIdx = Math.Clamp(trackBarOutputEnergy.Value, 0, mp.Energies.Length - 1);
            int dIdx = Math.Clamp(trackBarOutputThickness.Value, 0, mp.Depths.Length - 1);
            pos = mp.GetPlane(MasterPattern.Hemisphere.PositiveZ, eIdx, dIdx);
            neg = mp.GetPlane(MasterPattern.Hemisphere.NegativeZ, eIdx, dIdx);
        }
        // var (refData, rw, rh) = EbsdPatternScorer.PrepareReference(expPbmp.SrcValuesGray, expPbmp.Width, expPbmp.Height, 160); // 260920Cl 変更前
        //260920Cl 変更: SrcValuesGray は表示用 (Flatten background が ON なら平坦化後) なので、表示設定で指数付け・較正の入力が変わってしまう。
        //  PrepareReference 自身が広域ガウシアン背景で除算するため二重処理にもなる。生値を渡して表示から切り離す
        //var (refData, rw, rh) = EbsdPatternScorer.PrepareReference(expImageRaw.Length == expPbmp.Width * expPbmp.Height ? expImageRaw : expPbmp.SrcValuesGray, expPbmp.Width, expPbmp.Height, 160); // 270102Cl 変更前
        // 270102Cl 変更: 実測の像は、滑らかな背景で割ってから探索・較正に渡す。背景を補正していないカメラの像のままだと、中央の明るさや縁を帯と取り違えて Radon の探索がほとんど失敗し、
        //  較正も背景の明暗に引かれて検出器の位置がずれていた (実測の Si で確認)。電子の分布があれば計算した背景の形も使い (急な山形の背景は多項式だけでは表せない)、無ければ多項式だけで割る
        //var raw = expImageRaw.Length == expPbmp.Width * expPbmp.Height ? expImageRaw : expPbmp.SrcValuesGray; // 270102Cl 変更前
        var raw = expImageMeasured.Length == expPbmp.Width * expPbmp.Height ? expImageMeasured : expPbmp.SrcValuesGray; // 270102Cl 変更
        int width = expPbmp.Width, height = expPbmp.Height;
        var rotation = new Matrix3D(Crystal.RotationMatrix);
        //260920Cl 追加 (作者指示): 幾何較正は縮小せず表示中の値で比べる。平坦化するかどうかはユーザーの選択に委ねるので、
        //  実測側は表示値 (expPbmp.SrcValuesGray = 平坦化 ON なら平坦化後) をそのまま渡し、
        //  シミュレーション側には「シミュレーションの平坦化チェックが ON のとき」だけ同じ半値幅の高域通過を掛けさせる。
        //  両側の設定がそろっていないと ZNCC が背景の食い違いに引かれるので、docs/ツールチップでそろえるよう案内している
        //260920Cl (/simplify2): FlattenBackgroundFwhmPx は**検出器 px**、較正側の基準は**実測画像 px** (DisplayWidth)。
        //  実測画像を読むと検出器の画素数は画像サイズへ合わせられるので通常は一致するが、後から検出器の画素数だけ変えるとずれる。ここで換算しておく
        // 270102Cl 変更: 「背景を平坦化」の設定は表示だけに効く。両側の設定がそろっていないと較正が背景の食い違いに引かれ、両方オフで生の像だと検出器の位置が 1〜4 mm ずれた。割った像なら、シミュレーション側 (背景を含まない) とそのまま比べられる
        //return new EbsdMatchingContext(geom, mp, pos, neg, refData, rw, rh, new Matrix3D(Crystal.RotationMatrix),
        //    expPbmp.SrcValuesGray, expPbmp.Width, expPbmp.Height,
        //    FlattenBackground ? FlattenBackgroundFwhmPx * expPbmp.Width / DetPixelWidth : 0); // 270102Cl 変更前
        return () =>
        {
            var image = EbsdPatternResidual.Flatten(raw, width, height, distribution == null ? null : EbsdPatternComposer.SmoothBackground(mp, distribution, geom));
            var (refData, rw, rh) = EbsdPatternScorer.PrepareReference(image, width, height, 160);
            return new EbsdMatchingContext(geom, mp, pos, neg, refData, rw, rh, rotation, image, width, height);
        };
    }

    private bool CheckMatchingPrerequisites(string title)
    {
        if (expPbmp == null)
        {
            MessageBox.Show(this, "Load an experimental image first (drag && drop an image file).", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
        if (MasterPattern == null)
        {
            MessageBox.Show(this, "Build the dynamical master pattern first (this function compares simulated and experimental patterns pixel by pixel).", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
        return true;
    }

    //260724Cl 廃止: buttonOptimizeOrientation_Click (Find orientation candidates の ZNCC 自動連結へ統合。作者指示)

    //260920Cl (/simplify2): ハーネス 3 本は buttonCalibrateGeometry_Click の doc block の直前に挿し込まれてしまい、
    //  その doc が FindOrientationForHarness に付いてしまっていた。doc の帰属を直す
    /// <summary>260920Cl 追加: 外部ハーネスから方位探索を走らせ、完了を待って最良候補を適用する (較正の精度評価には正しい方位が要る)</summary>
    internal async System.Threading.Tasks.Task<double> FindOrientationForHarness(bool useDictionary)
    {
        radioButtonIndexingDictionary.Checked = useDictionary; radioButtonIndexingRadon.Checked = !useDictionary;
        //260920Cl 変更 (/simplify2): ①クリック処理には前提不成立の早期 return が複数あり、そこへ落ちると EndIndexing が呼ばれず await が永久に止まっていた
        //  → 呼び出し後に indexingBusy が立っていなければ即座に打ち切る。②継続が EndIndexing の finally 内でインライン実行される再入を避ける
        var tcs = new System.Threading.Tasks.TaskCompletionSource(System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);
        calibrationDoneForHarness = tcs;
        buttonFindOrientation_Click(this, EventArgs.Empty);
        if (!indexingBusy) { calibrationDoneForHarness = null; tcs.TrySetResult(); }
        await tcs.Task;
        if (orientationCandidates is not { Count: > 0 }) return double.NaN;
        FormMain.SetRotation(orientationCandidates[0].Rotation); //一覧はランク順なので先頭が最良
        return orientationCandidates[0].Score;
    }

    /// <summary>260920Cl 追加: 外部ハーネスから検出器幾何を既知量だけずらす (較正がどこまで戻せるかを測るため)</summary>
    internal void PerturbDetectorGeometryForHarness(double dx, double dy, double dz)
    { DetectorX += dx; DetectorY += dy; DetectorZ += dz; }

    /// <summary>260920Cl 追加: 外部ハーネスから較正を走らせて完了を待つ。260920Cl 変更 (/simplify2): 前提不成立の早期 return でも止まらないよう indexingBusy を見て打ち切る</summary>
    internal System.Threading.Tasks.Task CalibrateGeometryForHarness()
    {
        var tcs = new System.Threading.Tasks.TaskCompletionSource(System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);
        calibrationDoneForHarness = tcs;
        buttonCalibrateGeometry_Click(this, EventArgs.Empty);
        if (!indexingBusy) { calibrationDoneForHarness = null; tcs.TrySetResult(); }
        return tcs.Task;
    }
    private System.Threading.Tasks.TaskCompletionSource calibrationDoneForHarness; // 260920Cl 追加

    /// <summary>
    /// 検出器のパターンセンター (PC) と検出器距離 (DD) を較正する (方位も交互に微調整)。DetTilt は固定。260724Cl 追加
    /// 単一パターンでは DetTilt と方位 X 回転がゲージ自由度になるため Tilt は較正しない (設計正本 §7.2 / Codex 裁定)。
    /// 最適化の中身 (交互法 → 方位仕上げ → 6 変数同時最適化 × 多点開始) は EbsdGeometryCalibrator を参照。
    /// 結果は DetX/DetY/DetZ へ逆変換して書き戻す。 (261230Cl 訂正)
    /// </summary>
    private async void buttonCalibrateGeometry_Click(object sender, EventArgs e)
    {
        if (!CheckMatchingPrerequisites("Calibrate detector geometry")) return;
        if (amorphousLayerDebounce.Enabled) AmorphousLayerDebounce_Tick(sender, e); // 261231Cl 追加: 探索の開始と同じ
        if (!TryBeginIndexing()) return;
        int generation = indexingGeneration; // 260725Cl 追加: await 中に実測画像・幾何が変わったら較正結果を書き戻さない (旧画像に合わせた幾何の誤適用防止)
        var cancel = indexingCts.Token; //260725Ch
        toolStripStatusLabelSummary.Text = "Calibrating detector geometry (PC/DD + orientation)...";
        var sw = Stopwatch.StartNew(); //260725Cl: 中止・失敗時にも経過時間を出すので try の外で開始する
        try
        {
            //var ctx = SnapshotMatchingContext(); // 270102Cl 変更前
            var snapshot = SnapshotMatchingContext();
            var geom = BuildDetectorGeometry(expPbmp.Width, expPbmp.Height); // 270102Cl 追加: snapshot の中の幾何と同じもの
            //var (footU0, footV0) = ctx.Geometry.PatternCenterMm; //260724Cl (/simplify): PC 式の手書き重複 (-DetX, -(DetY cosδ+DetZ sinδ)) を幾何オブジェクトへ一元化 // 270102Cl 変更前
            //double dd0 = ctx.Geometry.CameraLength; // 270102Cl 変更前
            var (footU0, footV0) = geom.PatternCenterMm;
            double dd0 = geom.CameraLength;
            double physW = DetHalfWidth * 2, physH = DetHalfHeight * 2;
            //if (dd0 < 1E-3) { toolStripStatusLabelSummary.Text = "Invalid camera length"; EndIndexing(); return; } //260725Ch 変更前: finally でも二重に EndIndexing していた
            if (dd0 < 1E-3) { toolStripStatusLabelSummary.Text = "Invalid camera length"; return; } //260725Ch
            // 270102Cl 追加: 計算のパターンが全部 0 のまま、何も変えずに「較正した」と出ていた
            if (Mcp.EbsdCalculation.ShadowedPixels(geom) == geom.WidthPx * geom.HeightPx)
            {
                toolStripStatusLabelSummary.Text = "No electron reaches the detector: check its position and the tilts";
                return;
            }

            void Report(double r, string stage) => ReportIndexingProgress(r, sw, stage); //260726Cl: 多点開始の段名も受ける
            //260726Cl: 較正本体は Crystallography/EBSD/EbsdGeometryCalibrator.cs へ分離 (旧はこの Task.Run の中に直書きしていた)
            //var result = await Task.Run(() => EbsdGeometryCalibrator.Run(ctx, physW, physH, cancel, Report), cancel); //260725Ch // 270102Cl 変更前
            var result = await Task.Run(() => EbsdGeometryCalibrator.Run(snapshot(), physW, physH, cancel, Report), cancel);
            sw.Stop();

            //260725Cl 追加: 較正中に実測画像の差し替えや幾何の変更があった場合、この結果は失効しているので書き戻さない
            if (generation != indexingGeneration)
            {
                toolStripStatusLabelSummary.Text = "Geometry calibration discarded (the image or geometry changed)";
                FinishIndexingProgress(sw, "Canceled"); //260725Cl
                return;
            }

            //DetX/DetY/DetZ へ逆変換して書き戻し (DetTilt 固定)。numericBox の範囲へクランプ (260724Cl)
            //260920Cl: 傾斜も変数にしてみたが、単一パターンでは方位の X 回転と縮退して DD/PC が 1.5-2 mm 流れた (実測、作者判断で取り消し)。
            //  ZNCC は 0.361 → 0.358 と下がり、傾斜の広がりも ±3.4° だった。設計正本 §7.2 の「傾斜は較正しない」を維持する
            // var (detX, detY, detZ) = EbsdDetectorGeometry.FromPatternCenter(result.PatternCenterU, result.PatternCenterV, result.CameraLength, ctx.Geometry.DetTilt); // 261105Cl 変更前
            // 261105Cl 変更 (監査 F13): 検出器を +Y 側 (標準と反対) に置いて較正すると、結果が −Y 側へ反転して書き戻されていた。元の幾何と同じ側へ戻す
            //var (detX, detY, detZ) = EbsdDetectorGeometry.FromPatternCenter(result.PatternCenterU, result.PatternCenterV, result.CameraLength, ctx.Geometry.DetTilt, ctx.Geometry.SignedCameraLength); // 270102Cl 変更前
            var (detX, detY, detZ) = EbsdDetectorGeometry.FromPatternCenter(result.PatternCenterU, result.PatternCenterV, result.CameraLength, geom.DetTilt, geom.SignedCameraLength);
            skipDetectorGeometryEvent = true;
            try
            {
                numericBoxXofDet.Value = Math.Clamp(detX, numericBoxXofDet.Minimum, numericBoxXofDet.Maximum);
                numericBoxYofDet.Value = Math.Clamp(detY, numericBoxYofDet.Minimum, numericBoxYofDet.Maximum);
                numericBoxZofDet.Value = Math.Clamp(detZ, numericBoxZofDet.Minimum, numericBoxZofDet.Maximum);
            }
            finally { skipDetectorGeometryEvent = false; }
            UpdateEbsdTiltCoeffs();
            CalcStatisticsLater(); // 261231Cl 追加
            // RebinMcDistribution(); //260921Cl 変更前: MC 分布は検出器に依存しなくなったので不要 (/simplify)
            InvalidateIndexingResults(announceCancel: false); //260725Ch: 較正前の幾何で得た候補を残さず、実行世代も進める (260725Cl: これは自分の書き戻しなので "Canceling..." は出さない)
            FormMain.SetRotation(result.Rotation); //Draw は SetRotation → FormMain 経由で走る
            FinishIndexingProgress(sw); //260725Cl: 進捗行を 100% で締める (InvalidateIndexingResults の "Canceling..." より後に出す)

            //260726Cl 変更 (作者報告「最後に消える」の真因): StatusStrip はフォーム幅 (1424px) に収まらない項目を描画しないので、
            //長い文字列を入れると書いた瞬間に見えなくなる。旧 Detail は 220 文字あった。表示は 2 ラベル合計 160 文字程度に収める。
            //旧 Detail: "PC (...)→(...) mm, DD ...→... mm, best of N starts (#k, m within 1E-3, spread ...), r/R rounds (...), joint 6-var ..., E evals, T ms. Tilt is kept fixed (single-pattern gauge)."
            toolStripStatusLabelSummary.Text = $"Geometry calibrated: ZNCC {result.ZnccStart:f3} → {result.Zncc:f3}" +
                // $" (best #{result.BestIndex}/{result.Starts}, {result.NearBest} within 1E-3)" // 270102Cl 変更前: 番号は粗い段の首位で、結果が別の出発点から来ていても替わらなかった
                $" ({result.NearBest} of {result.Starts} starts within 1E-3)"; //260726Cl: 多点開始。within が少ないほど局所解が深い
            //260725Cl: 交互最適化のラウンド数と収束可否 (上限に張り付くなら未収束の疑い)。260726Cl: evals と傾斜の注記は冗長なので削除
            //260726Cl: flat = ZNCC が最良と 1E-3 以内で並ぶ解の集団における PC・DD の広がり (半値幅)。単一パターンで幾何がどこまで決まるかの実測値
            toolStripStatusLabelDetail.Text = $"ΔPC ({result.PatternCenterU - footU0:+0.00;-0.00},{result.PatternCenterV - footV0:+0.00;-0.00}), ΔDD {result.CameraLength - dd0:+0.00;-0.00} mm; " +
                $"flat ±{result.FlatU:f2}/±{result.FlatV:f2} PC, ±{result.FlatDd:f2} DD; " +
                $"{result.Rounds}/{EbsdGeometryCalibrator.MaxRounds} rounds{(result.Converged ? "" : " (limit)")}, joint {(result.JointGain > 0 ? "+" : "")}{result.JointGain:f4}, {sw.Elapsed.TotalSeconds:f1} s";
        }
        catch (OperationCanceledException) //260725Ch
        {
            toolStripStatusLabelSummary.Text = generation == indexingGeneration ? "Geometry calibration canceled" : "Geometry calibration discarded (the image or geometry changed)";
            toolStripStatusLabelDetail.Text = "";
            FinishIndexingProgress(sw, "Canceled"); //260725Cl
        }
        catch (Exception ex)
        {
            toolStripStatusLabelSummary.Text = "Geometry calibration failed";
            toolStripStatusLabelDetail.Text = ex.Message;
            FinishIndexingProgress(sw, "Failed"); //260725Cl
        }
        finally { EndIndexing(); }
    }

    #endregion

    #endregion

    #region マスターパターンの動画を生成し保存
    private void buttonSaveMovie_Click(object sender, EventArgs e)
    {
        //260917Cl 追加: MasterPattern3D の視点は FormMain の結晶方位とは独立 (glControl の WorldMatrix) なので、FormMovie の回転先を差し替える
        if (glControlMasterPattern3D == null || masterPattern3DCacheGridSize <= 0)
        {
            toolStripStatusLabelSummary.Text = "No master pattern to record. Build or load a master pattern first.";
            return;
        }
        //WorldMatrixEx は結晶方位行列の転置 (FormStructureViewer.Draw と同じ規約)
        FormMain.FormMovie.Execute(glControlMasterPattern3D, this,
            () => glControlMasterPattern3D.WorldMatrixEx.Transpose(),
            (axis, angle) =>
            {
                glControlMasterPattern3D.WorldMatrixEx = (Matrix3D.Rot(axis.Normarize(), angle) * glControlMasterPattern3D.WorldMatrixEx.Transpose()).Transpose();
                SyncMasterPattern3DAxesWorldMatrix(); //WorldMatrixEx の setter は WorldMatrixChanged を発火しないので axes inset を明示的に同期
            });
    }
    #endregion

}


