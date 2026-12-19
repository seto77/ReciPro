using System.Collections.Generic;

namespace ReciPro.Mcp;

/// <summary>261218Cl 移動・改名: 旧 McpToolCatalog.cs。共通の型と呼び出し (McpError・McpNote・McpArgs・McpTools など) は Crystallography.Mcp (submodule) へ移した。
/// ここに残るのは ReciPro の MCP の設定 (名前・版・説明文・保存先・道具の表・開示の規則・登録) だけ。--mcp (McpHost) と --mcp-worker (JobWorker) が同じ設定を使う</summary>
internal static class ReciProMcp
{
    public const string ServerInstructions =
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> simulate_saed with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更前
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更前 (CBED の前)
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\") -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl CBED・HAADF を足した // 261211Cl 変更前 (利用者の CIF)
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\"), or import_input (the user's own CIF file) -> crystal_structure for the cell and atoms, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更 // 261211Cl 変更前 (結晶の幾何の前)
        // "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\"), or import_input (the user's own CIF file) -> crystal_structure for the cell and atoms, crystal_geometry for d-spacings, angles, zone axes and structure factors, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_haadf with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261211Cl 変更 // 261218Cl 変更前
        "ReciPro computes electron diffraction of crystals. Typical flow: resolve_crystal (a name such as \"quartz\" or \"石英\"), or import_input (the user's own CIF file) -> crystal_structure for the cell and atoms, crystal_geometry for d-spacings, angles, zone axes and structure factors, or simulate_saed (model dynamical or kinematical) or simulate_cbed or simulate_stem with the returned crystal_id -> job_status until the job ends -> job_result. " + // 261218Cl 変更 (simulate_haadf を改名)
        "For EBSD (backscattered Kikuchi) patterns in an SEM, simulate_ebsd with all orientations of interest in one job. " + // 261220Cl 追加
        "For STEM images, simulate_stem with detector bf, abf, laadf or haadf (or any angles), thickness and defocus series, and Cs, Cc and energy spread. " + // 261218Cl 追加
        // "Keep each job_id. Calculations continue after disconnection. Use job_status, job_result or job_cancel with the same id after reconnecting. " + // 261212Ch // 261212Cl 変更前
        "Calculations continue after a normal disconnection: use job_status, job_result or job_cancel with the same job_id after reconnecting, and job_list to find the jobs of earlier sessions or whatever is still running. " + // 261212Cl
        "To count or list crystals of the bundled AMCSD database by elements, name, space group or a structural group, search_crystals (limit=0 for counts only; group=\"CO3\" for carbonate groups); pass a returned record to resolve_crystal for calculations. " + // 261217Cl 追加
        "To index a measured spot pattern or identify the phase, index_spot_pattern with the candidate crystal_ids. " + // 261211Cl 追加
        "To tilt a double-tilt holder to a zone axis from the current pattern, holder_tilt. " + // 261211Cl 追加
        "To draw a stereographic projection (stereonet) of chosen planes and directions, or a standard projection, stereonet. " + // 261218Cl 追加
        "To find nearby zone axes and the Kikuchi bands to tilt along (a Kikuchi map around a zone axis), kikuchi_map. " + // 261218Cl 追加
        "For how deep electrons go in a bulk sample in an SEM (penetration depth, interaction volume, backscattered electrons), electron_trajectory. " + // 261218Cl 追加
        "For powder (polycrystal) diffraction peaks with X-rays, neutrons or electrons, powder_pattern. " + // 261211Cl 追加
        "For high-resolution TEM images (thickness-defocus maps included), simulate_hrtem. " + // 261211Cl 追加
        "To let the user look at a finished job in ReciPro's own window (and go on there), show_result. " + // 261211Cl 追加 (機能 6)
        "Crystals imported from the user's files are kept on this computer for later sessions: list_imported_crystals shows their crystal_ids, forget_imported_crystal deletes one. " + // 261211Cl 追加 (機能 6)
        "Results computed from the user's files may be returned only in part, by the user's privacy setting; then tell the user where the full results are. " + // 261211Cl 追加
        "Every result may carry notes[] (conditions the server filled in, the record or source it chose). Always pass these notes on to the user, in the user's language.";

    /// <summary>道具の表 (261218Cl 変更: 静的な配列から関数に。stdout を守った後に作る)</summary>
    static McpToolEntry[] Entries() =>
    [
        CrystalCatalog.ResolveCrystalTool,
        CrystalSearchTool.Tool, // 261217Cl 追加 (同梱の AMCSD を条件で絞って数える。基の判定つき)
        InputImport.ImportInputTool, // 261211Cl 追加
        UserCrystals.ListTool, // 261211Cl 追加 (機能 6: 読み込んだ結晶を接続をまたいで覚える)
        UserCrystals.ForgetTool, // 261211Cl 追加 (機能 6)
        CrystalStructure.CrystalStructureTool, // 261211Cl 追加
        CrystalGeometryTool.Tool, // 261211Cl 追加 (結晶の幾何)
        IndexSpotPatternTool.Tool, // 261211Cl 追加 (斑点の図形の指数づけ・相の同定)
        ElectronTrajectoryTool.Tool, // 261218Cl 追加 (電子の軌跡のモンテカルロ)
        StereonetTool.Tool, // 261218Cl 追加 (ステレオ投影)
        KikuchiMapTool.Tool, // 261218Cl 追加 (菊池図)
        HolderTiltTool.Tool, // 261211Cl 追加 (二軸傾斜ホルダーの傾斜の案内)
        PowderPatternTool.Tool, // 261211Cl 追加 (粉末回折のピーク)
        SaedCalculation.SimulateSaedTool,
        CbedCalculation.SimulateCbedTool, // 261211Cl 追加
        // HaadfCalculation.SimulateHaadfTool, // 261211Cl 追加 // 261218Cl 変更前
        StemCalculation.SimulateStemTool, // 261218Cl 変更 (simulate_haadf を改名。BF・ABF・LAADF・HAADF)
        HrtemCalculation.SimulateHrtemTool, // 261211Cl 追加 (HRTEM)
        EbsdCalculation.SimulateEbsdTool, // 261220Cl 追加 (EBSD)
        McpJobs.JobStatusTool,
        McpJobs.JobListTool, // 261212Cl 追加 (job_id を控えていない仕事を探す)
        McpJobs.JobCancelTool,
        McpJobs.JobResultTool,
        ShowResult.Tool, // 261211Cl 追加 (機能 6: 終わった仕事を ReciPro の画面で開く)
    ];

    /// <summary>261218Cl 移動: by_origin でも文面をそのまま返してよい ReciPro 固有の注記 (旧 InputImport.plainNoteCodes の一部。共通の符号は Disclosure)</summary>
    // static readonly string[] plainNoteCodes = ["NO_SCHERZER_DEFOCUS"]; // 261218Cl 変更前
    // static readonly string[] plainNoteCodes = ["NO_SCHERZER_DEFOCUS", "ZONE_CONVERTED", "ARGUMENT_IGNORED"]; // 261218Cl 変更 (codex2 査読 a5): SAED だけが出す 2 つも共通側から移した // 261218Cl 変更前
    static readonly string[] plainNoteCodes = ["NO_SCHERZER_DEFOCUS", "ZONE_CONVERTED", "ARGUMENT_IGNORED",
        "DETECTOR_GEOMETRY", "STATIC_LATTICE", "CHROMATIC_INCOMPLETE", "LOW_ANGLE_TDS", "DETECTOR_UNDERSAMPLED",
        "BEAMS_NOT_USED", "SHARED_MATRIX_OPTIONS_NOT_USED", "PROJECTED_POTENTIAL", // 261219Cl 追加: 計算の方法の注記 (決まった文だけ。PER_DIRECTION_METHOD_USED の理由・FOLZ_NOT_INCLUDED の角・ELASTIC_ANGLE_LIMIT の自動の角は結晶の中身によるので入れない)
        "EBSD_ADP_ASSUMED", "SPECIMEN_SHADOW", // 261220Cl 追加: simulate_ebsd (ADP_MISSING と同じ事実と、渡された幾何だけから決まる割合)
        "ANGULAR_SAMPLING_FOR_THICKNESS", "LOW_ANGLE_BEAM_CONVERGENCE"]; // 261219Cl LOW_ANGLE_BEAM_CONVERGENCE (入力の条件だけの一般の注意、codex2 a7 §6-2) も。 // 261218Cl 変更: simulate_stem の注記 (渡された条件と、ADP_MISSING と同じ事実だけを書く)。ANGULAR_SAMPLING_FOR_THICKNESS は電圧・厚さ・収束角・刻みだけから (codex2 a6 §2-2 A)

    /// <summary>261218Cl 移動: by_origin で定型の文に替える ReciPro 固有の注記 (旧 InputImport.genericNotes の一部。共通の符号は Disclosure)</summary>
    static readonly Dictionary<string, (string En, string Ja)> genericNotes = new()
    {
        ["DISKS_OVERLAP"] = ("Some disks overlap (closer than twice the convergence semi-angle); where they overlap, pattern.png shows the sum of their intensities.",
            "円盤が重なっています (中心の間隔が収束半角の 2 倍より近い)。重なる所の pattern.png は各円盤の強度の和です。"),
        ["IMAGE_UNDERSAMPLED"] = ("Beams passing the aperture can make fringes finer than twice the pixel size; such fringes may appear with a wrong period (aliasing). Use a smaller pixel_nm.", // 261211Cl 追加 (HRTEM)
            "絞りを通るビームが画素の 2 倍より細かい格子縞を作りうるため、違う周期で写ることがあります (折り返し)。pixel_nm を小さくしてください。"),
        ["NEGATIVE_PIXELS_CLAMPED"] = ("Large negative intensities appeared in the elastic or TDS part and were set to 0; treat the quantitative values of that part with caution.", // 261218Cl 追加 (simulate_stem。値は像から出るので定型の文に。codex2 a3 §G-6 の文)
            "弾性か TDS の部分に大きな負の強度が現れ、0 にしました。その部分の定量値には注意が必要です。"),
        ["ELASTIC_ANGLE_LIMIT"] = ("Part or all of the detector lies beyond the elastic scattering limit of the calculation; elastic scattering there is omitted, so tds_fraction is not evidence of how much of the real signal is diffuse. Raise elastic_limit_mrad to include it.", // 261219Cl 追加
            "検出器の一部か全部が、弾性散乱の計算上限の外にあります。そこに入る弾性散乱は省かれているので、tds_fraction は実際の信号に占める散漫散乱の割合の証拠にはなりません。含めるには elastic_limit_mrad を大きくしてください。"),
        ["FOLZ_NOT_INCLUDED"] = ("The estimated thermal damping of the first-order Laue zone ring is weak, but the ring is not included, so bright-field intensities of thick specimens can be several percent too high.", // 261219Cl 追加
            "第 1 ラウエ帯の環は、見積もりでは熱振動による減衰が弱いのに、計算に入っていません。厚い試料の明視野の強度が数 % 高めに出ることがあります。"),
        ["PER_DIRECTION_METHOD_USED"] = ("The per-direction method was used because the shared-matrix method was not available. The result depends on the number of beams and on the angular step; check the convergence for quantitative work.", // 261219Cl 追加
            "行列共有の方法が使えないため、入射方向別の方法で計算しました。結果はビームの数と角度の刻みに左右されるので、定量的に使うときは収束を確かめてください。"),
        ["HOLZ_RING_UNDERCOVERED"] = ("Few beams of the HOLZ ring reaching the detector are in the basis; the elastic and TDS parts can both be off. Raise beams until the result stops changing.",
            "検出器に届く HOLZ の環のビームが基底にあまり入っていません。弾性と TDS の両方がずれることがあります。結果が変わらなくなるまでビームの数を増やして確かめてください。"),
    };

    /// <summary>261218Cl 追加: MCP サーバー・ワーカーの設定。道具の表を作るので、--mcp では stdout を守った後に呼ぶ (McpHost.Run に関数として渡す)</summary>
    public static McpApplication Create() => new("recipro", "ReciPro", Version.VersionAndDate, typeof(ReciProMcp).Assembly, ServerInstructions, Entries())
    {
        HomeEnvironmentVariable = ResultStoreHomeEnv,
        DefaultHome = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ReciPro", "Mcp"),
        PlainNoteCodes = plainNoteCodes,
        GenericNotes = genericNotes,
    };

    /// <summary>261218Cl 追加: 保存先の環境変数 (試験が空の一時領域を使う。旧 ResultStore.HomeEnv)</summary>
    internal const string ResultStoreHomeEnv = "RECIPRO_MCP_HOME";

    /// <summary>261218Cl 追加: --mcp-worker の入口で呼ぶ (ワーカーは McpHost を通らない)</summary>
    public static void Initialize() => McpApplication.Initialize(Create());

    /// <summary>261218Cl 追加: 登録の窓 (FormMcpSetup) の設定。MCP の道具の表は作らない</summary>
    public static McpRegistration Registration() => new("recipro", "ReciPro", "ReciPro.exe", ["AMCSD.cdb4"],
        FormMain.IsPortable, FormMain.HelpBaseUrl() + "20-macro/4-ai-mcp/");
}
