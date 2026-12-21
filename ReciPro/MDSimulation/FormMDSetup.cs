#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Crystallography; // 261219Cl 追加 (U1): Localization.Loc
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261218Cl 追加 (多元素化 E5、設計書 §8.17、codex2 I75・I76-D D551): MD Sandbox の設定の窓。構造 (FCC の単元素・FCC の固溶体・L1₂・B2)・元素 A と B・
/// 固溶体の B の割合・単位胞の数・B2 の σ_AB を 0.94 倍にするか・LJ の表 (σ・ε/k・質量を編集できる) を選ぶ。OK で模型と計画を作り、静的な格子定数を探し (打鍵ごとでなく確定のときだけ)、
/// 走らせられるか (箱の幅・力の評価) を実際の核で確かめる。失敗すれば理由を出して窓を閉じない。原子数は 3D の窓の上限 (500) まで</summary>
internal partial class FormMDSetup : Form
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    //static readonly (LatticeKind Kind, string Name)[] Structures =
    //[
    //    (LatticeKind.Fcc, "FCC, one element"),
    //    (LatticeKind.SolidSolution, "FCC solid solution (A, B at random)"),
    //    (LatticeKind.L12, "L1_2 ordered (A3B, B at the cube corners)"),
    //    (LatticeKind.B2, "B2 ordered (AB, CsCl type)"),
    //]; // 261219Cl 変更前 (U1)
    static readonly (LatticeKind Kind, string Name)[] Structures = // 261219Cl 変更 (U1): 名前は 11 言語
    [
        (LatticeKind.Fcc, Localization.Loc(en: "FCC, one element", ja: "FCC (単元素)", de: "kfz, ein Element", fr: "CFC, un élément", es: "FCC, un elemento",
            pt: "CFC, um elemento", it: "CFC, un elemento", ru: "ГЦК, один элемент", zhHans: "FCC (单元素)", zhHant: "FCC (單元素)", ko: "FCC (단일 원소)")),
        (LatticeKind.SolidSolution, Localization.Loc(en: "FCC solid solution (A, B at random)", ja: "FCC 固溶体 (A・B をランダムに配置)", de: "kfz-Mischkristall (A, B zufällig)",
            fr: "Solution solide CFC (A, B au hasard)", es: "Solución sólida FCC (A, B al azar)", pt: "Solução sólida CFC (A, B ao acaso)", it: "Soluzione solida CFC (A, B a caso)",
            ru: "ГЦК твёрдый раствор (A, B случайно)", zhHans: "FCC 固溶体 (A、B 随机分布)", zhHant: "FCC 固溶體 (A、B 隨機分布)", ko: "FCC 고용체 (A, B 무작위)")),
        (LatticeKind.L12, Localization.Loc(en: "L1_2 ordered (A3B, B at the cube corners)", ja: "L1_2 規則相 (A3B、B が立方体の頂点)", de: "L1_2 geordnet (A3B, B an den Würfelecken)",
            fr: "L1_2 ordonné (A3B, B aux sommets du cube)", es: "L1_2 ordenado (A3B, B en los vértices del cubo)", pt: "L1_2 ordenado (A3B, B nos vértices do cubo)",
            it: "L1_2 ordinato (A3B, B ai vertici del cubo)", ru: "Упорядоченная L1_2 (A3B, B в вершинах куба)", zhHans: "L1_2 有序 (A3B，B 位于立方体顶点)",
            zhHant: "L1_2 有序 (A3B，B 位於立方體頂點)", ko: "L1_2 규칙상 (A3B, B가 입방체 꼭짓점)")),
        (LatticeKind.B2, Localization.Loc(en: "B2 ordered (AB, CsCl type)", ja: "B2 規則相 (AB、CsCl 型)", de: "B2 geordnet (AB, CsCl-Typ)", fr: "B2 ordonné (AB, type CsCl)",
            es: "B2 ordenado (AB, tipo CsCl)", pt: "B2 ordenado (AB, tipo CsCl)", it: "B2 ordinato (AB, tipo CsCl)", ru: "Упорядоченная B2 (AB, тип CsCl)",
            zhHans: "B2 有序 (AB，CsCl 型)", zhHant: "B2 有序 (AB，CsCl 型)", ko: "B2 규칙상 (AB, CsCl형)")),
    ];
    bool skipEvents;
    /// <summary>261218Cl 追加 (I79-D D568): 結果の欄の既定の文 (温度は元素 A の ε で決まることも示す)</summary>
    const string Note = "The lattice constant is the static minimum, found when you press OK. Temperatures are set in units of ε/k of element A (low 0.30, high 0.50), so they change with element A.";

    /// <summary>261218Cl 追加: table は表の値 (前回の編集を含む)、current はいまの実験の計画 (初期の選択)</summary>
    public FormMDSetup(IReadOnlyList<LjElementTable.Entry> table, StandardHeatingPlan current)
    {
        InitializeComponent();
        ApplyLocalization(); // 261219Cl 追加 (U1)
        toolTip.Active = Crystallography.Controls.FormBase.ShowToolTips; // 261219Cl 追加 (I88-D D630): FormBase を継がない窓も主画面の「Show Tooltips」に合わせて開く (開いている間の切り替えは FormBase が開いている窓を回って揃える)
        if (!Crystallography.Controls.FormBase.ShowToolTips) dataGridViewTable.ShowCellToolTips = false; // 261219Cl 追加 (I88-D D630): 表のセルのツールチップも (この窓はモーダルなので開いている間には切り替わらない)
        skipEvents = true;
        comboBoxStructure.Items.AddRange([.. Structures.Select(s => (object)s.Name)]);
        comboBoxStructure.DropDownWidth = Math.Max(comboBoxStructure.Width, Structures.Max(s => TextRenderer.MeasureText(s.Name, comboBoxStructure.Font).Width) + SystemInformation.VerticalScrollBarWidth); // 261219Cl 追加 (I88-D D639): 長い訳の項目もドロップダウンで切れない
        FillTable(table);
        var symbols = table.Select(e => e.Symbol).ToArray();
        comboBoxElementA.Items.AddRange([.. symbols]);
        comboBoxElementB.Items.AddRange([.. symbols]);
        comboBoxStructure.SelectedIndex = Array.FindIndex(Structures, s => s.Kind == current.Lattice);
        comboBoxElementA.SelectedItem = symbols.Contains(current.Model.SpeciesAt(0).Symbol) ? current.Model.SpeciesAt(0).Symbol : "Ar";
        comboBoxElementB.SelectedItem = current.Model.Count > 1 && symbols.Contains(current.Model.SpeciesAt(1).Symbol) ? current.Model.SpeciesAt(1).Symbol : "Kr";
        if (current.Lattice == LatticeKind.SolidSolution) numericUpDownFraction.Value = (decimal)current.FractionB;
        checkBoxShortenAB.Checked = current.Model.SigmaABOverrideA is not null;
        UpdateControls();
        labelResult.Text = Note; // 261218Cl 追加 (I79-D D568)
        numericUpDownCells.Value = Math.Min(numericUpDownCells.Maximum, current.CellsPerEdge);
        skipEvents = false;
    }

    /// <summary>261219Cl 追加 (U1、設計書 §8.20): 表示の文字とツールチップを 11 言語へ (Designer は英語のまま。実行時の理由の文は英語)</summary>
    void ApplyLocalization()
    {
        static string L(string en, string ja, string de, string fr, string es, string pt, string it, string ru, string zhHans, string zhHant, string ko)
            => Localization.Loc(en: en, ja: ja, de: de, fr: fr, es: es, pt: pt, it: it, ru: ru, zhHans: zhHans, zhHant: zhHant, ko: ko);
        Text = L("MD Sandbox setup", "MD サンドボックスの設定", "MD-Sandbox: Einstellungen", "Configuration du bac à sable MD", "Configuración del entorno MD",
            "Configuração do ambiente MD", "Impostazioni MD Sandbox", "Настройка MD-песочницы", "MD 沙盒设置", "MD 沙盒設定", "MD 샌드박스 설정");
        labelStructure.Text = L("Structure", "構造", "Struktur", "Structure", "Estructura", "Estrutura", "Struttura", "Структура", "结构", "結構", "구조");
        labelElementA.Text = L("Element A", "元素 A", "Element A", "Élément A", "Elemento A", "Elemento A", "Elemento A", "Элемент A", "元素 A", "元素 A", "원소 A");
        labelElementB.Text = L("Element B", "元素 B", "Element B", "Élément B", "Elemento B", "Elemento B", "Elemento B", "Элемент B", "元素 B", "元素 B", "원소 B");
        labelFraction.Text = L("Fraction of B", "B の割合", "Anteil B", "Fraction de B", "Fracción de B", "Fração de B", "Frazione di B", "Доля B", "B 的比例", "B 的比例", "B의 비율");
        labelCells.Text = L("Unit cells per edge", "一辺の単位胞の数", "Einheitszellen je Kante", "Mailles par arête", "Celdas unidad por arista", "Células unitárias por aresta",
            "Celle elementari per lato", "Ячеек по ребру", "每边晶胞数", "每邊晶胞數", "한 변의 단위포 수");
        checkBoxShortenAB.Text = L("Shorten σ_AB to 0.94 × the mixing rule (illustrative B2 setting)", "σ_AB を混合則の 0.94 倍に縮める (B2 の教材用の設定)",
            "σ_AB auf 0,94 × Mischungsregel verkürzen (anschauliche B2-Einstellung)", "Réduire σ_AB à 0,94 × la règle de mélange (réglage B2 illustratif)",
            "Acortar σ_AB a 0,94 × la regla de mezcla (ajuste B2 ilustrativo)", "Encurtar σ_AB para 0,94 × a regra de mistura (ajuste B2 ilustrativo)",
            "Ridurre σ_AB a 0,94 × la regola di miscela (impostazione B2 illustrativa)", "Уменьшить σ_AB до 0,94 × правила смешения (учебная настройка B2)",
            "将 σ_AB 缩短为混合规则的 0.94 倍 (B2 示例设置)", "將 σ_AB 縮短為混合規則的 0.94 倍 (B2 示例設定)", "σ_AB를 혼합 규칙의 0.94배로 줄임 (B2 예시 설정)");
        labelTable.Text = L("Lennard-Jones parameters (editable; unlike pairs follow the Lorentz–Berthelot rule)", "Lennard-Jones のパラメータ (編集できる。異種の対は Lorentz–Berthelot の規則)",
            "Lennard-Jones-Parameter (bearbeitbar; ungleiche Paare nach Lorentz–Berthelot)", "Paramètres de Lennard-Jones (modifiables ; paires mixtes selon Lorentz–Berthelot)",
            "Parámetros de Lennard-Jones (editables; pares distintos según Lorentz–Berthelot)", "Parâmetros de Lennard-Jones (editáveis; pares distintos por Lorentz–Berthelot)",
            "Parametri di Lennard-Jones (modificabili; coppie miste secondo Lorentz–Berthelot)", "Параметры Леннард-Джонса (можно править; разные пары по правилу Лоренца–Бертло)",
            "Lennard-Jones 参数 (可编辑；异种原子对按 Lorentz–Berthelot 规则)", "Lennard-Jones 參數 (可編輯；異種原子對依 Lorentz–Berthelot 規則)",
            "Lennard-Jones 매개변수 (편집 가능, 이종 쌍은 Lorentz–Berthelot 규칙)");
        columnSymbol.HeaderText = L("Element", "元素", "Element", "Élément", "Elemento", "Elemento", "Elemento", "Элемент", "元素", "元素", "원소");
        columnMass.HeaderText = L("Mass (u)", "質量 (u)", "Masse (u)", "Masse (u)", "Masa (u)", "Massa (u)", "Massa (u)", "Масса (u)", "质量 (u)", "質量 (u)", "질량 (u)");
        columnSource.HeaderText = L("Source", "出典", "Quelle", "Source", "Fuente", "Fonte", "Fonte", "Источник", "来源", "來源", "출처");
        buttonResetTable.Text = L("Restore the built-in values", "内蔵の値に戻す", "Eingebaute Werte wiederherstellen", "Rétablir les valeurs intégrées", "Restaurar los valores integrados",
            "Restaurar os valores internos", "Ripristina i valori predefiniti", "Восстановить встроенные значения", "恢复内置值", "恢復內建值", "내장 값으로 복원");
        buttonCancel.Text = L("Cancel", "キャンセル", "Abbrechen", "Annuler", "Cancelar", "Cancelar", "Annulla", "Отмена", "取消", "取消", "취소");

        toolTip.SetToolTip(comboBoxStructure, L(
            "Crystal structure of the model. All four are cubic with one lattice constant; the run uses isotropic NPT.",
            "模型の結晶構造。4 つとも立方晶で格子定数は 1 つ。計算は等方的な NPT。",
            "Kristallstruktur des Modells. Alle vier sind kubisch mit einer Gitterkonstante; gerechnet wird isotrop im NPT-Ensemble.",
            "Structure cristalline du modèle. Les quatre sont cubiques avec un seul paramètre de maille ; le calcul est en NPT isotrope.",
            "Estructura cristalina del modelo. Las cuatro son cúbicas con una sola constante de red; el cálculo usa NPT isótropo.",
            "Estrutura cristalina do modelo. As quatro são cúbicas com uma única constante de rede; o cálculo usa NPT isotrópico.",
            "Struttura cristallina del modello. Tutte e quattro sono cubiche con un solo parametro reticolare; il calcolo usa NPT isotropo.",
            "Кристаллическая структура модели. Все четыре кубические с одним параметром решётки; расчёт в изотропном NPT.",
            "模型的晶体结构。四种都是立方晶系，只有一个晶格常数；计算采用各向同性 NPT。",
            "模型的晶體結構。四種都是立方晶系，只有一個晶格常數；計算採用等向 NPT。",
            "모형의 결정 구조. 네 가지 모두 입방정이며 격자 상수는 하나이고, 계산은 등방 NPT입니다."));
        toolTip.SetToolTip(comboBoxElementA, L(
            "Element A. Temperatures are set in units of ε/k of element A (low 0.30, high 0.50).",
            "元素 A。温度は元素 A の ε/k を単位に決まる (低温 0.30・高温 0.50)。",
            "Element A. Temperaturen in Einheiten von ε/k des Elements A (tief 0,30, hoch 0,50).",
            "Élément A. Les températures sont en unités de ε/k de l'élément A (basse 0,30, haute 0,50).",
            "Elemento A. Las temperaturas se fijan en unidades de ε/k del elemento A (baja 0,30, alta 0,50).",
            "Elemento A. As temperaturas são definidas em unidades de ε/k do elemento A (baixa 0,30, alta 0,50).",
            "Elemento A. Le temperature sono in unità di ε/k dell'elemento A (bassa 0,30, alta 0,50).",
            "Элемент A. Температуры задаются в единицах ε/k элемента A (низкая 0,30, высокая 0,50).",
            "元素 A。温度以元素 A 的 ε/k 为单位 (低温 0.30，高温 0.50)。",
            "元素 A。溫度以元素 A 的 ε/k 為單位 (低溫 0.30，高溫 0.50)。",
            "원소 A. 온도는 원소 A의 ε/k를 단위로 정합니다 (저온 0.30, 고온 0.50)."));
        toolTip.SetToolTip(comboBoxElementB, L("Element B (solid solution and ordered alloys).", "元素 B (固溶体と規則合金)。", "Element B (Mischkristall und geordnete Legierungen).",
            "Élément B (solution solide et alliages ordonnés).", "Elemento B (solución sólida y aleaciones ordenadas).", "Elemento B (solução sólida e ligas ordenadas).",
            "Elemento B (soluzione solida e leghe ordinate).", "Элемент B (твёрдый раствор и упорядоченные сплавы).", "元素 B (固溶体与有序合金)。", "元素 B (固溶體與有序合金)。",
            "원소 B (고용체와 규칙 합금)."));
        toolTip.SetToolTip(numericUpDownFraction, L("Fraction of B in the solid solution. The number of B atoms is rounded; the realized fraction is used for the crystal.",
            "固溶体の B の割合。B の原子数は丸める。結晶には実際の割合を使う。", "Anteil von B im Mischkristall. Die Zahl der B-Atome wird gerundet; für den Kristall gilt der tatsächliche Anteil.",
            "Fraction de B dans la solution solide. Le nombre d'atomes B est arrondi ; le cristal utilise la fraction réelle.",
            "Fracción de B en la solución sólida. El número de átomos B se redondea; el cristal usa la fracción real.",
            "Fração de B na solução sólida. O número de átomos B é arredondado; o cristal usa a fração real.",
            "Frazione di B nella soluzione solida. Il numero di atomi B viene arrotondato; il cristallo usa la frazione reale.",
            "Доля B в твёрдом растворе. Число атомов B округляется; для кристалла берётся фактическая доля.",
            "固溶体中 B 的比例。B 原子数取整；晶体使用实际比例。", "固溶體中 B 的比例。B 原子數取整；晶體使用實際比例。", "고용체의 B 비율. B 원자 수는 반올림하며, 결정에는 실제 비율을 씁니다."));
        toolTip.SetToolTip(numericUpDownCells, L("Unit cells along each edge of the cubic box. The 3D window shows up to 500 atoms (FCC types up to 5, B2 up to 6).",
            "立方体の箱の一辺に並ぶ単位胞の数。3D の窓は 500 原子まで (FCC 系は 5、B2 は 6 まで)。",
            "Einheitszellen je Kante der kubischen Box. Das 3D-Fenster zeigt bis zu 500 Atome (kfz-Typen bis 5, B2 bis 6).",
            "Mailles le long de chaque arête de la boîte cubique. La fenêtre 3D affiche jusqu'à 500 atomes (types CFC jusqu'à 5, B2 jusqu'à 6).",
            "Celdas unidad a lo largo de cada arista de la caja cúbica. La ventana 3D muestra hasta 500 átomos (tipos FCC hasta 5, B2 hasta 6).",
            "Células unitárias ao longo de cada aresta da caixa cúbica. A janela 3D mostra até 500 átomos (tipos CFC até 5, B2 até 6).",
            "Celle elementari lungo ogni lato della scatola cubica. La finestra 3D mostra fino a 500 atomi (tipi CFC fino a 5, B2 fino a 6).",
            "Число элементарных ячеек вдоль ребра кубического ящика. 3D-окно показывает до 500 атомов (ГЦК-типы до 5, B2 до 6).",
            "立方盒子每条边上的晶胞数。3D 窗口最多显示 500 个原子 (FCC 类最多 5，B2 最多 6)。",
            "立方盒子每條邊上的晶胞數。3D 視窗最多顯示 500 個原子 (FCC 類最多 5，B2 最多 6)。",
            "입방 상자 한 변의 단위포 수. 3D 창은 원자 500개까지 표시합니다 (FCC 계열 5, B2 6까지)."));
        toolTip.SetToolTip(checkBoxShortenAB, L("With the plain mixing rule, B2 alloys such as NiAl are mechanically unstable in this model. A shorter σ_AB helps the built-in NiAl example keep its B2 order (teaching setting; not guaranteed for other elements or edited values).",
            "混合則のままでは、この模型の NiAl などの B2 は力学的に不安定。σ_AB を縮めると、内蔵の NiAl の例で B2 の配列を保ちやすくなる (教材用の設定。ほかの元素や編集した値での安定は保証しない)。",
            "Mit der reinen Mischungsregel sind B2-Legierungen wie NiAl in diesem Modell mechanisch instabil. Ein kürzeres σ_AB hilft dem eingebauten NiAl-Beispiel, die B2-Ordnung zu halten (Lehreinstellung; für andere Elemente oder bearbeitete Werte nicht garantiert).",
            "Avec la règle de mélange simple, les alliages B2 comme NiAl sont mécaniquement instables dans ce modèle. Réduire σ_AB aide l'exemple NiAl intégré à conserver l'ordre B2 (réglage pédagogique ; non garanti pour d'autres éléments ou des valeurs modifiées).",
            "Con la regla de mezcla simple, aleaciones B2 como NiAl son mecánicamente inestables en este modelo. Acortar σ_AB ayuda a que el ejemplo NiAl incorporado mantenga el orden B2 (ajuste didáctico; no garantizado para otros elementos o valores editados).",
            "Com a regra de mistura simples, ligas B2 como NiAl são mecanicamente instáveis neste modelo. Encurtar σ_AB ajuda o exemplo NiAl incorporado a manter a ordem B2 (ajuste didático; não garantido para outros elementos ou valores editados).",
            "Con la semplice regola di miscela, leghe B2 come NiAl sono meccanicamente instabili in questo modello. Ridurre σ_AB aiuta l'esempio NiAl incorporato a mantenere l'ordine B2 (impostazione didattica; non garantito per altri elementi o valori modificati).",
            "По простому правилу смешения сплавы B2, например NiAl, в этой модели механически неустойчивы. Уменьшение σ_AB помогает встроенному примеру NiAl сохранить порядок B2 (учебная настройка; для других элементов или изменённых значений не гарантируется).",
            "按单纯的混合规则，此模型中 NiAl 等 B2 合金力学不稳定。缩短 σ_AB 有助于内置的 NiAl 示例保持 B2 有序 (教学设置；对其他元素或修改后的值不作保证)。",
            "依單純的混合規則，此模型中 NiAl 等 B2 合金力學不穩定。縮短 σ_AB 有助於內建的 NiAl 範例保持 B2 有序 (教學設定；對其他元素或修改後的值不作保證)。",
            "단순 혼합 규칙으로는 이 모형에서 NiAl 같은 B2 합금이 역학적으로 불안정합니다. σ_AB를 줄이면 내장된 NiAl 예가 B2 질서를 유지하기 쉬워집니다 (교육용 설정. 다른 원소나 편집한 값에서는 보장되지 않음)."));
        toolTip.SetToolTip(dataGridViewTable, L("σ, ε/k and mass of each element. Edited rows are marked user-edited; the values are kept until ReciPro is closed. Use . as the decimal point.",
            "元素ごとの σ・ε/k・質量。編集した行は user-edited と記す。値は ReciPro を閉じるまで保つ。小数点は . で入力する。",
            "σ, ε/k und Masse je Element. Bearbeitete Zeilen werden als user-edited markiert; die Werte bleiben bis zum Schließen von ReciPro. Dezimaltrennzeichen ist der Punkt (.).",
            "σ, ε/k et masse de chaque élément. Les lignes modifiées sont marquées user-edited ; les valeurs sont conservées jusqu'à la fermeture de ReciPro. Utilisez le point (.) comme séparateur décimal.",
            "σ, ε/k y masa de cada elemento. Las filas editadas se marcan como user-edited; los valores se conservan hasta cerrar ReciPro. Use el punto (.) como separador decimal.",
            "σ, ε/k e massa de cada elemento. As linhas editadas são marcadas como user-edited; os valores são mantidos até fechar o ReciPro. Use o ponto (.) como separador decimal.",
            "σ, ε/k e massa di ogni elemento. Le righe modificate sono segnate user-edited; i valori restano fino alla chiusura di ReciPro. Usa il punto (.) come separatore decimale.",
            "σ, ε/k и масса каждого элемента. Изменённые строки помечаются user-edited; значения сохраняются до закрытия ReciPro. Десятичный разделитель — точка (.).",
            "各元素的 σ、ε/k 与质量。编辑过的行标记为 user-edited；数值保留到关闭 ReciPro。小数点请用 .。",
            "各元素的 σ、ε/k 與質量。編輯過的列標記為 user-edited；數值保留到關閉 ReciPro。小數點請用 .。",
            "원소별 σ, ε/k, 질량. 편집한 행은 user-edited로 표시되며, 값은 ReciPro를 닫을 때까지 유지됩니다. 소수점은 . 을 사용합니다."));
        toolTip.SetToolTip(buttonResetTable, L("Restore the built-in table (noble gases: Wuppertal MolModell; metals: Halicioglu and Pound 1975).",
            "内蔵の表に戻す (希ガス: Wuppertal MolModell、金属: Halicioglu と Pound 1975)。",
            "Eingebaute Tabelle wiederherstellen (Edelgase: Wuppertal MolModell; Metalle: Halicioglu und Pound 1975).",
            "Rétablir la table intégrée (gaz rares : Wuppertal MolModell ; métaux : Halicioglu et Pound 1975).",
            "Restaurar la tabla integrada (gases nobles: Wuppertal MolModell; metales: Halicioglu y Pound 1975).",
            "Restaurar a tabela interna (gases nobres: Wuppertal MolModell; metais: Halicioglu e Pound 1975).",
            "Ripristina la tabella predefinita (gas nobili: Wuppertal MolModell; metalli: Halicioglu e Pound 1975).",
            "Восстановить встроенную таблицу (благородные газы: Wuppertal MolModell; металлы: Halicioglu и Pound 1975).",
            "恢复内置表 (稀有气体：Wuppertal MolModell；金属：Halicioglu 与 Pound 1975)。",
            "恢復內建表 (稀有氣體：Wuppertal MolModell；金屬：Halicioglu 與 Pound 1975)。",
            "내장 표로 복원 (비활성 기체: Wuppertal MolModell, 금속: Halicioglu와 Pound 1975)."));
        toolTip.SetToolTip(buttonOK, L("Find the static lattice constant, check that the setup can run, and replace the current run.",
            "静的な格子定数を探し、走らせられるかを確かめて、いまの実験を置き換える。",
            "Statische Gitterkonstante suchen, Lauffähigkeit prüfen und den aktuellen Lauf ersetzen.",
            "Chercher le paramètre de maille statique, vérifier que la configuration peut tourner et remplacer le calcul en cours.",
            "Buscar la constante de red estática, comprobar que la configuración puede ejecutarse y reemplazar la ejecución actual.",
            "Procurar a constante de rede estática, verificar se a configuração pode rodar e substituir a execução atual.",
            "Cerca il parametro reticolare statico, verifica che la configurazione possa girare e sostituisce il calcolo corrente.",
            "Найти статический параметр решётки, проверить, что расчёт возможен, и заменить текущий расчёт.",
            "求静态晶格常数，确认设置可以运行，并替换当前计算。", "求靜態晶格常數，確認設定可以執行，並替換目前計算。",
            "정적 격자 상수를 찾고 실행 가능한지 확인한 뒤 현재 계산을 바꿉니다."));
    }

    /// <summary>261218Cl 追加: OK で決めた計画 (Cancel なら null)</summary>
    public StandardHeatingPlan? Plan { get; private set; }

    /// <summary>261218Cl 追加: 編集した表 (OK のとき。次に開くときの初期値)</summary>
    public IReadOnlyList<LjElementTable.Entry> Table { get; private set; } = LjElementTable.Entries;

    LatticeKind Kind => Structures[Math.Max(0, comboBoxStructure.SelectedIndex)].Kind;

    void FillTable(IReadOnlyList<LjElementTable.Entry> table)
    {
        dataGridViewTable.Rows.Clear();
        foreach (var e in table)
            dataGridViewTable.Rows.Add(e.Symbol, e.SigmaA.ToString("R", Culture), e.EpsilonOverBoltzmannK.ToString("R", Culture), e.MassU.ToString("R", Culture), e.Source);
    }

    /// <summary>構造に合わせて B・割合・σ_AB の欄を出し入れし、単位胞の数の上限を 500 原子に</summary>
    void UpdateControls()
    {
        var kind = Kind;
        (comboBoxElementB.Enabled, labelElementB.Enabled) = (kind != LatticeKind.Fcc, kind != LatticeKind.Fcc);
        (numericUpDownFraction.Enabled, labelFraction.Enabled) = (kind == LatticeKind.SolidSolution, kind == LatticeKind.SolidSolution);
        checkBoxShortenAB.Enabled = kind == LatticeKind.B2;
        numericUpDownCells.Maximum = kind == LatticeKind.B2 ? 6 : 5; // 4·5³ = 500、2·6³ = 432 (3D の窓は 500 原子まで)
    }

    void comboBoxStructure_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateControls();
        if (skipEvents) return;
        skipEvents = true;
        //// 2 種の構造で A と B が同じなら、その構造の例の組にする (作者 12-18: B2 の既定は σ_AB 0.94 倍の NiAl)
        //if (Kind != LatticeKind.Fcc && Equals(comboBoxElementA.SelectedItem, comboBoxElementB.SelectedItem)) // 261218Cl 変更前 (I79)
        // 261218Cl 変更 (I79-D D565): 2 種の構造に替えたら、いつもその構造の既定の組にする (作者 12-18: L1₂ は Cu₃Au、B2 は σ_AB 0.94 倍の NiAl、固溶体は Ar–Kr)
        if (Kind != LatticeKind.Fcc)
            (comboBoxElementA.SelectedItem, comboBoxElementB.SelectedItem) = Kind switch { LatticeKind.L12 => ("Cu", "Au"), LatticeKind.B2 => ("Ni", "Al"), _ => ("Ar", "Kr") };
        checkBoxShortenAB.Checked = Kind == LatticeKind.B2;
        numericUpDownCells.Value = Kind == LatticeKind.B2 ? 6 : 5;
        skipEvents = false;
        inputs_Changed(sender, e);
    }

    void inputs_Changed(object? sender, EventArgs e)
    {
        if (skipEvents) return;
        //labelResult.Text = "The lattice constant is the static minimum, found when you press OK."; // 261218Cl 変更前 (I79)
        labelResult.Text = Note; // 261218Cl 変更 (I79-D D568)
    }

    void buttonResetTable_Click(object? sender, EventArgs e)
    {
        FillTable(LjElementTable.Entries);
        inputs_Changed(sender, e);
    }

    /// <summary>表の値を読む (正で有限の数でなければ、その行と列を示して null)</summary>
    List<LjElementTable.Entry>? ReadTable(out string error)
    {
        var entries = new List<LjElementTable.Entry>();
        foreach (DataGridViewRow row in dataGridViewTable.Rows)
        {
            var symbol = Convert.ToString(row.Cells[0].Value, Culture) ?? ""; // 261218Cl 変更 (I79): null 許容の警告
            var values = new double[3];
            for (var c = 0; c < 3; c++)
                if (!double.TryParse(Convert.ToString(row.Cells[c + 1].Value, Culture), NumberStyles.Float, Culture, out values[c]) || !(double.IsFinite(values[c]) && values[c] > 0))
                {
                    error = $"{symbol}: {dataGridViewTable.Columns[c + 1].HeaderText} must be a positive number.";
                    return null;
                }
            //entries.Add(new LjElementTable.Entry(symbol, values[0], values[1], values[2], (string)row.Cells[4].Value)); // 261218Cl 変更前 (I79)
            // 261218Cl 変更 (I79-D D566): 組み込みの値と違う行は出典に (user-edited) を足す (値は "R" で書いた文字列から読むので、編集しなければ厳密に一致する)
            var builtIn = LjElementTable.Entries.FirstOrDefault(t => t.Symbol == symbol);
            var source = builtIn is null ? Convert.ToString(row.Cells[4].Value, Culture) ?? ""
                : builtIn.SigmaA == values[0] && builtIn.EpsilonOverBoltzmannK == values[1] && builtIn.MassU == values[2] ? builtIn.Source : builtIn.Source + " (user-edited)";
            entries.Add(new LjElementTable.Entry(symbol, values[0], values[1], values[2], source));
        }
        error = "";
        return entries;
    }

    void buttonOK_Click(object? sender, EventArgs e)
    {
        var table = ReadTable(out var error);
        if (table is null)
        {
            labelResult.Text = error;
            return;
        }
        var kind = Kind;
        var nc = (int)numericUpDownCells.Value;
        var x = kind == LatticeKind.SolidSolution ? (double)numericUpDownFraction.Value : 0;
        Cursor = Cursors.WaitCursor;
        try
        {
            var a = table.First(t => t.Symbol == (string?)comboBoxElementA.SelectedItem); // 261218Cl 変更 (I79): null 許容の警告
            LjModel model;
            if (kind == LatticeKind.Fcc) model = new LjModel(a.Species);
            else
            {
                var b = table.First(t => t.Symbol == (string?)comboBoxElementB.SelectedItem);
                double? sigmaAB = kind == LatticeKind.B2 && checkBoxShortenAB.Checked ? LjElementTable.IllustrativeB2SigmaFactor * 0.5 * (a.SigmaA + b.SigmaA) : null;
                model = new LjModel(a.Species, b.Species, sigmaAB);
            }
            var latticeConstant = kind == LatticeKind.Fcc ? StandardHeatingPlan.StaticLatticeConstantInSigma
                : StandardHeatingPlan.MinimizeStaticLatticeConstant(model, kind, nc, x);
            var plan = new StandardHeatingPlan(model: model, lattice: kind, cellsPerEdge: nc, latticeConstantInSigma: latticeConstant, fractionB: x);
            _ = new MdRunCore(plan); // 走らせられるか (箱の幅・力の評価) を実際の核で確かめる
            (Plan, Table) = (plan, table.AsReadOnly());
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Crystallography.MD.Forces.ForceEvaluationException)
        {
            labelResult.Text = $"This setup cannot run: {ex.Message}";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>261218Cl 追加: 計画の説明 (確認の文・状態の欄に使う)</summary>
    public static string Describe(StandardHeatingPlan plan) =>
        string.Format(Culture, "{0} ({1}), {2} atoms, a = {3:F4} Å, Δt = {4:F3} fs, T = {5:F0} K → {6:F0} K ({7:0.##} and {8:0.##} ε_A/k)",
            //SandboxSaveText.Elements(plan), SandboxSaveText.LatticeName(plan), plan.AtomCount, // 261219Cl 変更前 (指摘 3)
            SandboxSaveText.Formula(plan), SandboxSaveText.LatticeName(plan), plan.AtomCount, // 261219Cl 変更 (作者の目視 12-19 の指摘 3): 組成式 (Cu3Ar)
            plan.LatticeConstantA, plan.TimeStepFs, plan.LowTemperatureK, plan.HighTemperatureK,
            plan.LowTemperature, plan.HighTemperature);
}
