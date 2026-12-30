using MemoryPack;
using System.Buffers;
using System.Drawing;
using System.IO;//261105Cl 追加
using System.Linq;
using System.Windows.Forms;
using System.Xml;//261105Cl 追加: TEM パラメータのファイル (XML) の読み書き
using System.Xml.Linq;//261105Cl 追加
using System.Xml.Serialization;//261105Cl 追加
using static ReciPro.FormImageSimulator;

namespace ReciPro;

public partial class FormPresets : FormBase
{
    #region フィールド、プロパティ
    public FormImageSimulator FormImageSimulator;

    public ImageSimulatorSetting CurrentSetting;

    public ListBox ListBox => this.listBox;

    public string PresetName { get => textBoxPresetName.Text; set => textBoxPresetName.Text = value; }

    public ImageSimulatorSetting[] Settings
    {
        get => listBox.Items.Cast<ImageSimulatorSetting>().ToArray();
        set
        {
            listBox.Items.Clear();
            foreach (var setting in value)
                listBox.Items.Add(setting);
        }
    }



    #endregion

    #region コンストラクタ、クローズ
    public FormPresets()
    {
        InitializeComponent();
        // 261231Cl 追加: 題・ボタンが、どの言語でも英語のままだった (語はマニュアルの「プリセット一覧」の節と同じ)
        Text = Crystallography.Localization.Loc(en: "Preset list", ja: "プリセット一覧", de: "Voreinstellungsliste", fr: "Liste des préréglages", es: "Lista de preajustes", pt: "Lista de predefinições", it: "Elenco dei preset", ru: "Список пресетов", zhHans: "预设列表", zhHant: "預設清單", ko: "프리셋 목록");
        checkBoxManageList.Text = Crystallography.Localization.Loc(en: "Manage the preset list", ja: "プリセット一覧を管理", de: "Voreinstellungsliste verwalten", fr: "Gérer la liste des préréglages", es: "Gestionar la lista de preajustes", pt: "Gerenciar a lista de predefinições", it: "Gestisci l'elenco dei preset", ru: "Управление списком пресетов", zhHans: "管理预设列表", zhHant: "管理預設清單", ko: "프리셋 목록 관리");
        label1.Text = Crystallography.Localization.Loc(en: "Name", ja: "名前", de: "Name", fr: "Nom", es: "Nombre", pt: "Nome", it: "Nome", ru: "Имя", zhHans: "名称", zhHant: "名稱", ko: "이름");
        buttonAdd.Text = Crystallography.Localization.Loc(en: "Add", ja: "追加", de: "Hinzufügen", fr: "Ajouter", es: "Añadir", pt: "Adicionar", it: "Aggiungi", ru: "Добавить", zhHans: "添加", zhHant: "新增", ko: "추가");
        buttonReplace.Text = Crystallography.Localization.Loc(en: "Replace", ja: "更新", de: "Ersetzen", fr: "Remplacer", es: "Reemplazar", pt: "Substituir", it: "Sostituisci", ru: "Заменить", zhHans: "替换", zhHant: "取代", ko: "교체");
        buttonRename.Text = Crystallography.Localization.Loc(en: "Rename", ja: "名前の変更", de: "Umbenennen", fr: "Renommer", es: "Cambiar nombre", pt: "Renomear", it: "Rinomina", ru: "Переименовать", zhHans: "重命名", zhHant: "重新命名", ko: "이름 바꾸기");
        buttonDelete.Text = Crystallography.Localization.Loc(en: "Delete", ja: "削除", de: "Löschen", fr: "Supprimer", es: "Eliminar", pt: "Excluir", it: "Elimina", ru: "Удалить", zhHans: "删除", zhHant: "刪除", ko: "삭제");
        buttonOK.Text = Crystallography.Localization.Loc(en: "OK", ja: "OK", de: "OK", fr: "OK", es: "Aceptar", pt: "OK", it: "OK", ru: "OK", zhHans: "OK", zhHant: "OK", ko: "OK");
        buttonCancel.Text = Crystallography.Localization.Loc(en: "Cancel", ja: "キャンセル", de: "Abbrechen", fr: "Annuler", es: "Cancelar", pt: "Cancelar", it: "Annulla", ru: "Отмена", zhHans: "取消", zhHant: "取消", ko: "취소");
        HelpPage = "9-hrtem-stem-simulator"; //260801Cl 追加: 未設定だと F1 がマニュアルのトップページを開いてしまう
    }

    private void FormPresets_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        FormImageSimulator.PresetVisible = false;
    }
    #endregion

    #region Add, Replace, Rename, Deleteボタン
    public void buttonAdd_Click(object sender, EventArgs e)
    {
        listBox.Items.Add(new ImageSimulatorSetting(PresetName, FormImageSimulator));
        listBox.SelectedIndex = listBox.Items.Count - 1;
    }

    public void buttonReplace_Click(object sender, EventArgs e)
    {
        if (listBox.SelectedItem != null)
        {
            var index = listBox.SelectedIndex;
            listBox.Items.Insert(index, new ImageSimulatorSetting(PresetName, FormImageSimulator));
            listBox.Items.RemoveAt(index + 1);
            listBox.SelectedIndex = index;
        }
    }

    private void buttonRename_Click(object sender, EventArgs e)
    {
        if (listBox.SelectedItem != null)
        {
            var setting = (ImageSimulatorSetting)listBox.SelectedItem;
            setting.Name = PresetName;
            var index = listBox.SelectedIndex;
            listBox.Items.Insert(index, setting);
            listBox.Items.RemoveAt(index + 1);
            listBox.SelectedIndex = index;
        }
    }

    public void buttonDelete_Click(object sender, EventArgs e)
    {
        if (listBox.SelectedItem != null)
        {
            var index = listBox.SelectedIndex;
            listBox.Items.RemoveAt(index);
            if (listBox.Items.Count != 0)
            {
                // 261230Cl 変更前
                //if (index == 0)
                //    listBox.SelectedIndex = 0;
                //else
                //    listBox.SelectedIndex = index - 1;
                listBox.SelectedIndex = Math.Max(0, index - 1); // 261230Cl 変更
            }
        }
    }
    #endregion


    private void FormPresets_VisibleChanged(object sender, EventArgs e)
    {
        if (Visible)
        {
            CurrentSetting = new ImageSimulatorSetting("", FormImageSimulator);
            listBox.SelectedIndex = -1;
        }
    }

    #region OK, Cancel ボタン
    //260801Cl 修正: 直接 Visible = false にすると FormImageSimulator の checkBoxPreset がチェックされたまま残り、
    //次にプリセットを開くのにクリックが 2 回必要になっていた (checkBoxPreset → FormPresets.Visible の一方向同期のため)。
    //×ボタン経路 (FormPresets_FormClosing) と同じく PresetVisible 経由で閉じて、状態を 1 系統に統一する。
    //旧: private void buttonOK_Click(object sender, EventArgs e) { Visible = false; }
    private void buttonOK_Click(object sender, EventArgs e) => FormImageSimulator.PresetVisible = false;

    //旧: private void buttonCancel_Click(object sender, EventArgs e) { Visible = false; CurrentSetting.Apply(FormImageSimulator); }
    private void buttonCancel_Click(object sender, EventArgs e)
    {
        FormImageSimulator.PresetVisible = false;
        CurrentSetting.Apply(FormImageSimulator);
    }

    //260801Cl 追加: "Manage list" にチェックを入れると flowLayoutPanelOkCancel ごと OK/Cancel が非表示になり、
    //非表示ボタンは PerformClick しても CanSelect を満たさず何も起きないため、そのモードでは Esc が完全に死んでいた。
    //ProcessCmdKey は CancelButton を処理する ProcessDialogKey より前に呼ばれるので、両モードで同じ経路に揃う
    //(通常モードで CancelButton と二重に走ることもない)。
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            buttonCancel_Click(this, EventArgs.Empty);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    #endregion

    private void checkBoxManageList_CheckedChanged(object sender, EventArgs e)
    {
        panelManageList.Visible = checkBoxManageList.Checked;
        flowLayoutPanelOkCancel.Visible = !checkBoxManageList.Checked;
    }

    private void listBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 261230Cl 変更前
        //if (listBox.SelectedItem != null)
        //{
        //    PresetName = ((ImageSimulatorSetting)listBox.SelectedItem).Name;
        //
        //    if (!checkBoxManageList.Checked)
        //        ((ImageSimulatorSetting)listBox.SelectedItem).Apply(FormImageSimulator);
        //}
        if (listBox.SelectedItem is ImageSimulatorSetting setting) // 261230Cl 変更
        {
            PresetName = setting.Name;
            if (!checkBoxManageList.Checked)
                setting.Apply(FormImageSimulator);
        }
    }
}

#region Setting クラス
[MemoryPackable]
public partial struct ImageSimulatorSetting
{
    #region フィールド

    //共通
    public string Name;
    /// <summary>261105Cl 注記 (監査 E8): **未使用**。一度も保存・適用されていない (計算ライブラリの切替は画面から廃止し、
    /// HRTEM の像合成は NativeWrapper.Enabled と Options の設定に従う)。既存のプリセットを読めるよう残す:
    /// 削るとフィールドの並びがずれ、MemoryPack で保存済みのプリセット (レジストリの blob) が読めなくなる (下の EdxChannels と同じ)。
    /// TEM パラメータのファイル (XML) には書かない</summary>
    [XmlIgnore]//261105Cl 追加
    public bool Native;

    public HRTEM_Modes HRTEM_Mode;
    public ImageModes ImageMode;
    public double AccVol;
    public int BlochNum;
    public double Cs;
    public double Cc;
    public double DeltaVol;
    public double Defocus;
    public double Thickness;

    public double ImageResolution;
    public Size ImageSize;

    //HRTEM固有
    public double ObjAperRadius;
    public double ObjAperX;
    public double ObjAperY;
    public double Beta;

    //シリアルイメージモード
    public double[] ThicknessArray;
    public double[] DefocusArray;

    //STEM固有
    public double DetectorInnerAngle;
    public double DetectorOuterAngle;
    public double ConvergenceAngle;
    public double SourceSize;
    public double SliceThicknessForInelastic;

    //260802Cl 追加: STEM probe sampling と STEM-EDX の要求 (設計書 §5.9.1-6)。
    //**必ず末尾に足すこと・既存フィールドの並べ替え禁止**: MemoryPack は非 unmanaged な型を
    //「メンバ数 1 byte + 各メンバ」で書くため、旧 blob (メンバ数 24) を新型 (27) で読むと
    //足りない分が既定値になる = 上位互換。順序を変えると型が食い違って壊れる (実測確認済み)。
    //なお新 blob を旧版で読むと MemoryPackSerializationException になるが、Reg.RW が catch して
    //既定値のままにするので、ダウングレード時はプリセットが復元されないだけで害はない。
    /// <summary>収束ビームの角度分解能 (rad)。EDX 固有ではなく STEM 共通の probe sampling 値として保存する</summary>
    public double AngularResolution;
    /// <summary>STEM-EDX マップを計算するか</summary>
    public bool EdxEnabled;
    /// <summary>260802Cl 変更 (作者指示): 元素×殻の選択 UI を廃し、EDX が ON なら利用可能な特性 X 線を常に全部
    /// 計算するようにしたため、この項目は**未使用**。ただし**削除しない**: 削るとメンバ数が 27→26 になり、
    /// 27 で書かれた既存 blob が MemoryPackSerializationException になる (Reg.RW が握り潰すのでプリセットが
    /// 黙って消える)。将来また選択 UI を入れるときの枠として残す。</summary>
    [XmlIgnore]//261105Cl 追加: 未使用なので TEM パラメータのファイル (XML) には書かない
    public (int Z, IonizationShell Shell)[] EdxChannels;
    /// <summary>260925Cl 追加: EDX で線の系列 (Kα・Kβ・Lα・Lβ・Mα) も計算するか。**末尾に追加** (上の MemoryPack の注意)。
    /// 旧 blob では既定値 false = 従来どおり殻のチャネルだけ。</summary>
    public bool EdxLineSeries;

    //261105Cl 追加: 単一/シリーズ画像の切替と、シリーズの条件 (開始値・刻み・個数)。**末尾に追加** (上の MemoryPack の注意)。
    //旧: これらを保存せず、プリセットの適用・起動時の復元でモードが戻らなかった。
    //旧 blob ではすべて既定値 (Num = 0) になるので、SerialThicknessNum > 0 を「この版以降に保存した設定」の目印にして、
    //旧 blob の適用は従来どおり (モード・開始値・刻み・個数に触れない) にする (Num の入力欄の最小値は 1)。
    /// <summary>261105Cl 追加: シリーズ画像モードか (false = 単一画像)</summary>
    public bool SerialImageMode;
    /// <summary>261105Cl 追加: シリーズで厚みを振るか</summary>
    public bool SerialImageWithThickness;
    /// <summary>261105Cl 追加: シリーズでデフォーカスを振るか</summary>
    public bool SerialImageWithDefocus;
    /// <summary>261105Cl 追加: シリーズの厚みの開始値・刻み (nm)・個数</summary>
    public double SerialThicknessStart, SerialThicknessStep;
    public int SerialThicknessNum;
    /// <summary>261105Cl 追加: シリーズのデフォーカスの開始値・刻み (nm)・個数</summary>
    public double SerialDefocusStart, SerialDefocusStep;
    public int SerialDefocusNum;

    /// <summary>261219Cl 追加: STEM の計算の方法と HOLZ の層。**末尾に追加** (上の MemoryPack の注意)。StemHolzLayers が null = この版より前に保存した設定 (方法には触れない)</summary>
    public StemMethod StemMethod;
    public int? StemHolzLayers; // 261225Cl 変更: HOLZ の層は未使用になった (null でないことを、方法を保存した設定の目印にするだけ。−1 を入れる)
    /// <summary>261219Cl 追加: 弾性散乱角の上限 (rad、0 = 自動)。261225Cl 変更: **未使用** (EdxChannels と同じ理由で枠だけ残す)</summary>
    [XmlIgnore]
    public double StemElasticLimit;
    /// <summary>261225Cl 追加: 角度分解能を手で指定しているか。false = 自動。**末尾に追加** (上の MemoryPack の注意)。前の版で保存した設定も false になり、行列共有の新しい計算では自動の刻みを使う (前の版の AngularResolution は、ほとんどが既定の 0.4 mrad のままなので)</summary>
    public bool StemAngleManual;

    /// <summary>261230Cl 追加: ポテンシャル像の Ug・U'g の選択、振幅・位相 (true) か実部・虚部 (false) か、それぞれの組で表示する成分。**末尾に追加** (上の MemoryPack の注意)。
    /// PotentialUg が null = この版より前に保存した設定 (適用しても、今の画面の選択を変えない)</summary>
    public bool? PotentialUg;
    public bool PotentialUgPrime, PotentialMagAndPhase;
    public PotentialComponent PotentialMagPhaseShow, PotentialRealImagShow;
    #endregion

    public override readonly string ToString() => Name;

    [MemoryPackConstructor]
    public ImageSimulatorSetting() { }

    public ImageSimulatorSetting(string name, FormImageSimulator f)
    {
        Name = name;
        //共通

        HRTEM_Mode = f.HRTEM_Mode;
        ImageMode = f.ImageMode;
        AccVol = f.AccVol;
        BlochNum = f.BlochNum;
        Cs = f.Cs;
        Cc = f.Cc;
        DeltaVol = f.DeltaVol;
        Defocus = f.Defocus;
        Thickness = f.Thickness;

        ImageResolution = f.ImageResolution;
        ImageSize = f.ImageSize;

        //HRTEM固有
        ObjAperRadius = f.HRTEM_ObjAperRadius;
        ObjAperX = f.HRTEM_ObjAperX;
        ObjAperY = f.HRTEM_ObjAperY;
        Beta = f.HRTEM_Beta;

        //シリアルイメージモード
        //ThicknessArray = f.ThicknessArray; // 261105Cl 変更前
        //DefocusArray = f.DefocusArray; // 261105Cl 変更前
        //261105Cl 変更: リストの中身をモードに依らず保存する (旧: 単一モードでは単一の値 1 個になり、適用するとシリーズのリストが 1 行に潰れていた)。
        //リストが読めない・空のときは単一の値で代える (旧と違い、保存のたびに「リストが不正」のメッセージを出さない)
        ThicknessArray = f.SerialImageThicknessList is { Length: > 0 } thicknesses ? thicknesses : [f.Thickness];
        DefocusArray = f.SerialImageDefocusList is { Length: > 0 } defocusses ? defocusses : [f.Defocus];
        //261105Cl 追加: 単一/シリーズの切替とシリーズの条件
        SerialImageMode = f.SerialImageMode;
        SerialImageWithThickness = f.SerialImageWithThickness;
        SerialImageWithDefocus = f.SerialImageWithDefocus;
        (SerialThicknessStart, SerialThicknessStep, SerialThicknessNum) = (f.SerialImageThicknessStart, f.SerialImageThicknessStep, f.SerialImageThicknessNum);
        (SerialDefocusStart, SerialDefocusStep, SerialDefocusNum) = (f.SerialImageDefocusStart, f.SerialImageDefocusStep, f.SerialImageDefocusNum);

        //STEM固有
        DetectorInnerAngle = f.STEM_DetectorInnerAngle;
        DetectorOuterAngle = f.STEM_DetectorOuterAngle;
        ConvergenceAngle = f.STEM_ConvergenceAngle;
        SourceSize = f.STEM_SourceSizeFWHM;
        SliceThicknessForInelastic = f.STEM_SliceThickness;

        //STEM probe sampling と STEM-EDX (260802Cl 追加)
        AngularResolution = f.STEM_AngularResolution;
        EdxEnabled = f.EdxEnabled;
        EdxChannels = null;//260802Cl: 未使用 (EDX が ON なら利用可能な特性 X 線を常に全部計算する)。枠だけ残す
        EdxLineSeries = f.EdxLineSeries;//260925Cl 追加
        // (StemMethod, StemHolzLayers, StemElasticLimit) = (f.STEM_Method, f.STEM_HolzLayers, f.STEM_ElasticLimit); // 261225Cl 変更前
        (StemMethod, StemHolzLayers, StemAngleManual) = (f.STEM_Method, -1, AngularResolution > 0); // 261225Cl 変更
        (PotentialUg, PotentialUgPrime, PotentialMagAndPhase, PotentialMagPhaseShow, PotentialRealImagShow) = f.PotentialDisplay; // 261230Cl 追加
    }

    public readonly void Apply(FormImageSimulator f)
    {
        //共通

        f.HRTEM_Mode = HRTEM_Mode;
        f.ImageMode = ImageMode;
        f.AccVol = AccVol;
        f.BlochNum = BlochNum;
        f.Cs = Cs;
        f.Cc = Cc;
        f.DeltaVol = DeltaVol;
        f.Defocus = Defocus;
        f.Thickness = Thickness;

        f.ImageResolution = ImageResolution;
        f.ImageSize = ImageSize;

        //HRTEM固有
        f.HRTEM_ObjAperRadius = ObjAperRadius;
        f.HRTEM_ObjAperX = ObjAperX;
        f.HRTEM_ObjAperY = ObjAperY;
        f.HRTEM_Beta = Beta;

        //シリアルイメージモード
        //261105Cl 追加: 開始値・刻み・個数を先に戻す (戻すとリストが作り直されるので、手で編集したリストは下で上書きして戻す)。
        //SerialThicknessNum > 0 = この版以降に保存した設定 (旧 blob は従来どおり触れない)
        var hasSerialSettings = SerialThicknessNum > 0;
        if (hasSerialSettings)
        {
            (f.SerialImageThicknessStart, f.SerialImageThicknessStep, f.SerialImageThicknessNum) = (SerialThicknessStart, SerialThicknessStep, SerialThicknessNum);
            (f.SerialImageDefocusStart, f.SerialImageDefocusStep, f.SerialImageDefocusNum) = (SerialDefocusStart, SerialDefocusStep, SerialDefocusNum);
        }
        f.ThicknessArray = ThicknessArray;
        f.DefocusArray = DefocusArray;
        //261105Cl 追加: 単一/シリーズの切替 (リストを戻した後に。切替のハンドラが入力欄の有効・無効を決める)
        if (hasSerialSettings)
        {
            f.SerialImageWithThickness = SerialImageWithThickness;
            f.SerialImageWithDefocus = SerialImageWithDefocus;
            if (SerialImageMode) f.SerialImageMode = true; else f.SingleImageMode = true;
        }

        //STEM固有
        f.STEM_DetectorInnerAngle = DetectorInnerAngle;
        f.STEM_DetectorOuterAngle = DetectorOuterAngle;
        f.STEM_ConvergenceAngle = ConvergenceAngle;
        f.STEM_SourceSizeFWHM = SourceSize;
        f.STEM_SliceThickness = SliceThicknessForInelastic;

        //STEM probe sampling と STEM-EDX (260802Cl 追加)。順序に意味がある:
        //角度分解能 → EdxEnabled (候補一覧を作る)。チャネル復元 (積集合のみ) は、EdxChannels が未使用になったので今は行わない (261230Cl 訂正)
        // if (AngularResolution > 0) f.STEM_AngularResolution = AngularResolution; // 261225Cl 変更前
        f.STEM_AngularResolution = StemAngleManual ? AngularResolution : 0; // 261225Cl 変更: 0 = 自動
        if (StemHolzLayers != null) f.STEM_Method = StemMethod; // 261219Cl 追加 // 261225Cl 変更: HOLZ の層と弾性散乱角の上限をやめた
        f.EdxLineSeries = EdxLineSeries;//260925Cl 追加: 候補一覧を作る EdxEnabled より前に (同じ条件で 1 回だけ列挙する)
        f.EdxEnabled = EdxEnabled;
        //260802Cl: EdxChannels は未使用 (常に全チャネル計算) なので適用しない
        if (PotentialUg is { } ug) f.PotentialDisplay = (ug, PotentialUgPrime, PotentialMagAndPhase, PotentialMagPhaseShow, PotentialRealImagShow); // 261230Cl 追加: 前の版の設定では今の選択のまま
    }

    #region TEM パラメータのファイル (XML) の読み書き 261105Cl 追加 (監査 E7: メニューの Load/Save TEM parameters)
    //人が読めて、別の PC・共同研究者と共有できるよう XML にする (プリセット・起動時の復元は従来どおりレジストリの MemoryPack blob)。
    //書くのはこの構造体の公開フィールドのうち [XmlIgnore] (未使用の Native・EdxChannels・StemElasticLimit) 以外のすべて。 (261230Cl 訂正)
    //フィールドを足せば自動的にファイルにも入る。読むときは、ファイルに無い項目 (古い版のファイル) を defaults の値にし、
    //知らない項目 (新しい版のファイル) は無視する。

    /// <summary>261105Cl 追加: TEM パラメータのファイルの拡張子 (中身は XML。ReciPro Image Simulator の略。.rpmp = ReciPro Master Pattern にならう)</summary>
    public const string FileExtension = ".rpis";

    /// <summary>261105Cl 追加: この設定を XML ファイルに書く</summary>
    public readonly void SaveXml(string path)
    {
        using var writer = XmlWriter.Create(path, new XmlWriterSettings { Indent = true });
        new XmlSerializer(typeof(ImageSimulatorSetting)).Serialize(writer, this);
    }

    /// <summary>261105Cl 追加: <see cref="SaveXml"/> で書いたファイルを読む。ファイルに無い項目は <paramref name="defaults"/> の値にする。
    /// XML でない・別の種類の XML・値が読めないときは例外 (呼び出し側で知らせる)</summary>
    public static ImageSimulatorSetting LoadXml(string path, ImageSimulatorSetting defaults)
    {
        var file = XElement.Load(path);
        if (file.Name.LocalName != nameof(ImageSimulatorSetting))
            throw new InvalidDataException($"The root element is <{file.Name.LocalName}>, not <{nameof(ImageSimulatorSetting)}>.");

        //既定値を XML にして、ファイルにある項目だけ差し替えてから読む (XmlSerializer は既存の値の上に読み込めないため)
        var serializer = new XmlSerializer(typeof(ImageSimulatorSetting));
        var merged = new XDocument();
        using (var writer = merged.CreateWriter())
            serializer.Serialize(writer, defaults);
        foreach (var element in file.Elements())
        {
            merged.Root.Element(element.Name)?.Remove();
            merged.Root.Add(new XElement(element));
        }
        using var reader = merged.Root.CreateReader();
        // return (ImageSimulatorSetting)serializer.Deserialize(reader);
        var setting = (ImageSimulatorSetting)serializer.Deserialize(reader);
        // 261220Ch: 旧版で保存していない方法は Apply で現在の選択を残す。起動値で補わない。
        if (file.Element(nameof(StemHolzLayers)) == null) setting.StemHolzLayers = null;
        if (file.Element(nameof(StemAngleManual)) == null) setting.StemAngleManual = false; // 261225Cl 追加: 前の版のファイルは自動の刻みにする
        if (file.Element(nameof(PotentialUg)) == null) setting.PotentialUg = null; // 261230Cl 追加: 前の版のファイルでは、ポテンシャル像の表示の選択を変えない
        return setting;
    }
    #endregion
}
#endregion

