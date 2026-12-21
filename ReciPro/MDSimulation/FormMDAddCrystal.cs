#nullable enable
using System;
using System.Globalization; // 261219Cl 追加 (U1)
using System.Windows.Forms;
using Crystallography; // 261219Cl 追加 (U1): Localization.Loc
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261219Cl 追加 (A4、設計書 §8.18、codex2 I74-D D507・D512・I81-D D577): 「T の結晶」の確認の箱。低温・高温の確定した最新版のどちらから作るか
/// (無い側は選べない)・固溶体だけ推定した静的なずれを U に足すか (既定は熱振動だけ)・足した後に選ぶか (既定 ON) を選び、要約・注意を示す。
/// 作れなければ理由を示し、Add を押せない。箱を開いた時点の記述 (<see cref="Crystal"/>) を返す (Controller が版を確かめ直す)</summary>
internal partial class FormMDAddCrystal : Form
{
    readonly StandardHeatingPlan plan;
    readonly IntervalResult? low, high;

    /// <summary>261219Cl 追加: low・high はそれぞれの確定した最新版 (無ければ null。両方 null にはしない)</summary>
    public FormMDAddCrystal(StandardHeatingPlan plan, IntervalResult? low, IntervalResult? high)
    {
        InitializeComponent();
        ApplyLocalization(); // 261219Cl 追加 (U1)
        toolTip.Active = Crystallography.Controls.FormBase.ShowToolTips; // 261219Cl 追加 (I88-D D630): FormBase を継がない窓も主画面の「Show Tooltips」に合わせて開く (開いている間の切り替えは FormBase が開いている窓を回って揃える)
        (this.plan, this.low, this.high) = (plan, low, high);
        radioButtonLow.Enabled = low is not null;
        radioButtonHigh.Enabled = high is not null;
        checkBoxStatic.Enabled = plan.Lattice == LatticeKind.SolidSolution;
        //if (low is not null) radioButtonLow.Text = $"Low temperature ({plan.LowTemperatureK:F0} K target; v{low.Version}, through step {low.ThroughStep:N0})"; // 261219Cl 変更前 (U1)
        //if (high is not null) radioButtonHigh.Text = $"High temperature ({plan.HighTemperatureK:F0} K target; v{high.Version}, through step {high.ThroughStep:N0})";
        // 261219Cl 変更 (U1): 11 言語
        if (low is not null) radioButtonLow.Text = string.Format(CultureInfo.InvariantCulture, L("Low temperature ({0:F0} K target; v{1}, through step {2:N0})",
            "低温 (目標 {0:F0} K、v{1}、歩 {2:N0} まで)", "Niedrige Temperatur (Ziel {0:F0} K; v{1}, bis Schritt {2:N0})", "Basse température (cible {0:F0} K ; v{1}, jusqu'au pas {2:N0})",
            "Baja temperatura (objetivo {0:F0} K; v{1}, hasta el paso {2:N0})", "Baixa temperatura (alvo {0:F0} K; v{1}, até o passo {2:N0})",
            "Bassa temperatura (obiettivo {0:F0} K; v{1}, fino al passo {2:N0})", "Низкая температура (цель {0:F0} K; v{1}, до шага {2:N0})",
            "低温 (目标 {0:F0} K；v{1}，至第 {2:N0} 步)", "低溫 (目標 {0:F0} K；v{1}，至第 {2:N0} 步)", "저온 (목표 {0:F0} K; v{1}, {2:N0} 스텝까지)"),
            plan.LowTemperatureK, low.Version, low.ThroughStep);
        if (high is not null) radioButtonHigh.Text = string.Format(CultureInfo.InvariantCulture, L("High temperature ({0:F0} K target; v{1}, through step {2:N0})",
            "高温 (目標 {0:F0} K、v{1}、歩 {2:N0} まで)", "Hohe Temperatur (Ziel {0:F0} K; v{1}, bis Schritt {2:N0})", "Haute température (cible {0:F0} K ; v{1}, jusqu'au pas {2:N0})",
            "Alta temperatura (objetivo {0:F0} K; v{1}, hasta el paso {2:N0})", "Alta temperatura (alvo {0:F0} K; v{1}, até o passo {2:N0})",
            "Alta temperatura (obiettivo {0:F0} K; v{1}, fino al passo {2:N0})", "Высокая температура (цель {0:F0} K; v{1}, до шага {2:N0})",
            "高温 (目标 {0:F0} K；v{1}，至第 {2:N0} 步)", "高溫 (目標 {0:F0} K；v{1}，至第 {2:N0} 步)", "고온 (목표 {0:F0} K; v{1}, {2:N0} 스텝까지)"),
            plan.HighTemperatureK, high.Version, high.ThroughStep);
        (high is not null ? radioButtonHigh : radioButtonLow).Checked = true; // 新しい方 (高温があれば高温)
        UpdateSummary();
    }

    /// <summary>261219Cl 追加 (U1): 11 言語の文字の選択 (Localization.Loc)</summary>
    static string L(string en, string ja, string de, string fr, string es, string pt, string it, string ru, string zhHans, string zhHant, string ko)
        => Localization.Loc(en: en, ja: ja, de: de, fr: fr, es: es, pt: pt, it: it, ru: ru, zhHans: zhHans, zhHant: zhHant, ko: ko);

    /// <summary>261219Cl 追加 (U1、設計書 §8.20): 表示の文字とツールチップを 11 言語へ (Designer は英語のまま。要約・理由の文は英語)</summary>
    void ApplyLocalization()
    {
        Text = L("Add crystal from MD", "MD から結晶を追加", "Kristall aus MD hinzufügen", "Ajouter un cristal issu de la MD", "Añadir cristal desde MD",
            "Adicionar cristal a partir da MD", "Aggiungi cristallo dalla MD", "Добавить кристалл из МД", "从 MD 添加晶体", "從 MD 新增晶體", "MD에서 결정 추가");
        radioButtonLow.Text = L("Low temperature (latest completed interval)", "低温 (確定した最新の区間)", "Niedrige Temperatur (letztes abgeschlossenes Intervall)",
            "Basse température (dernier intervalle terminé)", "Baja temperatura (último intervalo completado)", "Baixa temperatura (último intervalo concluído)",
            "Bassa temperatura (ultimo intervallo completato)", "Низкая температура (последний завершённый интервал)", "低温 (最新完成的区间)", "低溫 (最新完成的區間)",
            "저온 (최근 완료된 구간)");
        radioButtonHigh.Text = L("High temperature (latest completed interval)", "高温 (確定した最新の区間)", "Hohe Temperatur (letztes abgeschlossenes Intervall)",
            "Haute température (dernier intervalle terminé)", "Alta temperatura (último intervalo completado)", "Alta temperatura (último intervalo concluído)",
            "Alta temperatura (ultimo intervallo completato)", "Высокая температура (последний завершённый интервал)", "高温 (最新完成的区间)", "高溫 (最新完成的區間)",
            "고온 (최근 완료된 구간)");
        checkBoxStatic.Text = L("Include the estimated static contribution to U (solid solutions only)", "静的なずれによる U の推定の成分を加える (固溶体のみ)", // 261219Cl 変更 (I88-D D636): 長さと長さの二乗を混ぜない
            "Geschätzten statischen Beitrag zu U einbeziehen (nur Mischkristalle)", "Inclure la contribution statique estimée à U (solutions solides uniquement)",
            "Incluir la contribución estática estimada a U (solo soluciones sólidas)", "Incluir a contribuição estática estimada para U (apenas soluções sólidas)",
            "Includi il contributo statico stimato a U (solo soluzioni solide)", "Учесть оценённый статический вклад в U (только твёрдые растворы)",
            "加入估计的 U 的静态成分 (仅固溶体)", "加入估計的 U 的靜態成分 (僅固溶體)", "U의 추정 정적 성분 포함 (고용체만)");
        checkBoxSelect.Text = L("Select the new crystal in the main window (unapplied edits there may be lost)", "主画面で新しい結晶を選ぶ (主画面の未適用の編集は失われることがある)",
            "Neuen Kristall im Hauptfenster auswählen (nicht übernommene Änderungen dort können verloren gehen)",
            "Sélectionner le nouveau cristal dans la fenêtre principale (les modifications non appliquées peuvent être perdues)",
            "Seleccionar el nuevo cristal en la ventana principal (pueden perderse los cambios no aplicados)",
            "Selecionar o novo cristal na janela principal (alterações não aplicadas podem ser perdidas)",
            "Seleziona il nuovo cristallo nella finestra principale (le modifiche non applicate possono andare perse)",
            "Выбрать новый кристалл в главном окне (неприменённые правки там могут быть потеряны)", "在主窗口中选中新晶体 (主窗口中未应用的编辑可能丢失)",
            "在主視窗中選取新晶體 (主視窗中未套用的編輯可能遺失)", "주 창에서 새 결정을 선택 (주 창의 적용되지 않은 편집은 사라질 수 있음)");
        buttonOK.Text = L("Add", "追加", "Hinzufügen", "Ajouter", "Añadir", "Adicionar", "Aggiungi", "Добавить", "添加", "新增", "추가");
        buttonCancel.Text = L("Cancel", "キャンセル", "Abbrechen", "Annuler", "Cancelar", "Cancelar", "Annulla", "Отмена", "取消", "取消", "취소");

        var interval = L(
            "Make the crystal from the latest completed statistics interval at this temperature: mean lattice constant and overall U_iso with their standard errors.",
            "この温度の確定した最新の統計の区間から結晶を作る。平均の格子定数と全体の U_iso を標準誤差つきで。",
            "Den Kristall aus dem letzten abgeschlossenen Statistikintervall bei dieser Temperatur erzeugen: mittlere Gitterkonstante und gesamtes U_iso mit Standardfehlern.",
            "Construire le cristal à partir du dernier intervalle statistique terminé à cette température : paramètre de maille moyen et U_iso global avec leurs erreurs types.",
            "Crear el cristal a partir del último intervalo estadístico completado a esta temperatura: constante de red media y U_iso global con sus errores estándar.",
            "Criar o cristal a partir do último intervalo estatístico concluído nesta temperatura: constante de rede média e U_iso global com seus erros padrão.",
            "Crea il cristallo dall'ultimo intervallo statistico completato a questa temperatura: parametro reticolare medio e U_iso complessivo con i loro errori standard.",
            "Построить кристалл по последнему завершённому статистическому интервалу при этой температуре: средний параметр решётки и общий U_iso со стандартными ошибками.",
            "由该温度下最新完成的统计区间生成晶体：平均晶格常数和整体 U_iso 及其标准误差。",
            "由該溫度下最新完成的統計區間產生晶體：平均晶格常數和整體 U_iso 及其標準誤差。",
            "이 온도에서 최근 완료된 통계 구간으로 결정을 만듭니다. 평균 격자 상수와 전체 U_iso를 표준 오차와 함께.");
        toolTip.SetToolTip(radioButtonLow, interval);
        toolTip.SetToolTip(radioButtonHigh, interval);
        toolTip.SetToolTip(checkBoxStatic, L(
            "Solid solution only: the scatter of the mean atomic positions about the lattice sites is added to U as a static part. Off: U is the thermal vibration only.",
            "固溶体のみ: 原子の平均位置の格子点のまわりのばらつきを、静的な部分として U に足す。オフなら U は熱振動だけ。",
            "Nur Mischkristall: Die Streuung der mittleren Atomlagen um die Gitterplätze wird als statischer Anteil zu U addiert. Aus: U ist nur die thermische Schwingung.",
            "Solution solide uniquement : la dispersion des positions moyennes autour des sites est ajoutée à U comme partie statique. Désactivé : U ne contient que la vibration thermique.",
            "Solo solución sólida: la dispersión de las posiciones medias alrededor de los sitios se suma a U como parte estática. Desactivado: U es solo la vibración térmica.",
            "Apenas solução sólida: a dispersão das posições médias em torno dos sítios é somada a U como parte estática. Desligado: U é apenas a vibração térmica.",
            "Solo soluzione solida: la dispersione delle posizioni medie attorno ai siti viene aggiunta a U come parte statica. Disattivato: U è solo la vibrazione termica.",
            "Только твёрдый раствор: разброс средних положений атомов около узлов добавляется к U как статическая часть. Выкл.: U — только тепловые колебания.",
            "仅固溶体：原子平均位置在格位周围的离散作为静态部分加到 U。关闭时 U 只含热振动。",
            "僅固溶體：原子平均位置在格位周圍的離散作為靜態部分加到 U。關閉時 U 只含熱振動。",
            "고용체만: 격자점 주위의 평균 원자 위치의 흩어짐을 정적 성분으로 U에 더합니다. 끄면 U는 열진동만입니다."));
        toolTip.SetToolTip(checkBoxSelect, L(
            "After adding, select the new row in the main window's crystal list. Unapplied edits of the crystal selected there may be lost.",
            "追加の後、主画面の結晶の一覧で新しい行を選ぶ。主画面で選んでいる結晶の未適用の編集は失われることがある。",
            "Nach dem Hinzufügen die neue Zeile in der Kristallliste des Hauptfensters auswählen. Nicht übernommene Änderungen am dort gewählten Kristall können verloren gehen.",
            "Après l'ajout, sélectionner la nouvelle ligne dans la liste des cristaux de la fenêtre principale. Les modifications non appliquées du cristal sélectionné peuvent être perdues.",
            "Tras añadir, seleccionar la nueva fila en la lista de cristales de la ventana principal. Pueden perderse los cambios no aplicados del cristal seleccionado.",
            "Após adicionar, selecionar a nova linha na lista de cristais da janela principal. Alterações não aplicadas do cristal selecionado podem ser perdidas.",
            "Dopo l'aggiunta, seleziona la nuova riga nell'elenco dei cristalli della finestra principale. Le modifiche non applicate al cristallo selezionato possono andare perse.",
            "После добавления выбрать новую строку в списке кристаллов главного окна. Неприменённые правки выбранного там кристалла могут быть потеряны.",
            "添加后在主窗口的晶体列表中选中新行。主窗口中所选晶体未应用的编辑可能丢失。",
            "新增後在主視窗的晶體清單中選取新列。主視窗中所選晶體未套用的編輯可能遺失。",
            "추가 후 주 창의 결정 목록에서 새 행을 선택합니다. 그곳에서 선택한 결정의 적용되지 않은 편집은 사라질 수 있습니다."));
        toolTip.SetToolTip(textBoxSummary, L(
            "What will be added: lattice constant, sites, U and cautions. Standard errors are given for the lattice constant and the overall U_iso, not for the U of each site or element.", // 261219Cl 変更 (I88-D D635)
            "追加される内容: 格子定数・原子の席・U と注意。標準誤差は格子定数と全体の U_iso に付け、席・元素ごとの U には付けない。",
            "Was hinzugefügt wird: Gitterkonstante, Lagen, U und Hinweise. Standardfehler gibt es für die Gitterkonstante und das gesamte U_iso, nicht für das U einzelner Lagen oder Elemente.",
            "Ce qui sera ajouté : paramètre de maille, sites, U et mises en garde. Les erreurs types portent sur le paramètre de maille et l'U_iso global, pas sur l'U de chaque site ou élément.",
            "Lo que se añadirá: constante de red, sitios, U y advertencias. Se dan errores estándar para la constante de red y el U_iso global, no para el U de cada sitio o elemento.",
            "O que será adicionado: constante de rede, sítios, U e advertências. Há erros padrão para a constante de rede e o U_iso global, não para o U de cada sítio ou elemento.",
            "Cosa verrà aggiunto: parametro reticolare, siti, U e avvertenze. Gli errori standard riguardano il parametro reticolare e l'U_iso complessivo, non l'U di ciascun sito o elemento.",
            "Что будет добавлено: параметр решётки, позиции, U и предупреждения. Стандартные ошибки даются для параметра решётки и общего U_iso, но не для U отдельных позиций или элементов.",
            "将添加的内容：晶格常数、原子位置、U 以及注意事项。标准误差只给出晶格常数和整体 U_iso 的，不给各位置或各元素的 U。",
            "將新增的內容：晶格常數、原子位置、U 以及注意事項。標準誤差只給出晶格常數和整體 U_iso 的，不給各位置或各元素的 U。",
            "추가될 내용: 격자 상수, 원자 자리, U와 주의 사항. 표준 오차는 격자 상수와 전체 U_iso에만 붙이고, 자리·원소별 U에는 붙이지 않음."));
        toolTip.SetToolTip(buttonOK, L(
            "Add the crystal at the end of the main window's crystal list. It is not updated when the run is extended or reset.",
            "主画面の結晶の一覧の末尾に結晶を追加する。延長・リセットしても更新されない。",
            "Den Kristall am Ende der Kristallliste des Hauptfensters hinzufügen. Er wird bei Verlängerung oder Zurücksetzen nicht aktualisiert.",
            "Ajouter le cristal à la fin de la liste des cristaux de la fenêtre principale. Il n'est pas mis à jour si le calcul est prolongé ou réinitialisé.",
            "Añadir el cristal al final de la lista de cristales de la ventana principal. No se actualiza al extender o reiniciar el cálculo.",
            "Adicionar o cristal ao final da lista de cristais da janela principal. Ele não é atualizado ao estender ou reiniciar o cálculo.",
            "Aggiungi il cristallo in fondo all'elenco dei cristalli della finestra principale. Non viene aggiornato se il calcolo viene esteso o azzerato.",
            "Добавить кристалл в конец списка кристаллов главного окна. При продлении или сбросе расчёта он не обновляется.",
            "将晶体添加到主窗口晶体列表的末尾。延长或重置计算时不会更新。",
            "將晶體新增到主視窗晶體清單的末尾。延長或重設計算時不會更新。",
            "주 창의 결정 목록 끝에 결정을 추가합니다. 계산을 연장하거나 초기화해도 갱신되지 않습니다."));
    }

    /// <summary>261219Cl 追加: 選んだ条件の記述 (作れなければ null)</summary>
    public TemperatureCrystal? Crystal { get; private set; }

    /// <summary>261219Cl 追加: 足した後にその行を選ぶか</summary>
    public bool SelectNew => checkBoxSelect.Checked;

    void inputs_Changed(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: false }) return; // 外れた側の通知は飛ばす
        UpdateSummary();
    }

    void UpdateSummary()
    {
        var source = radioButtonHigh.Checked ? high : low;
        if (source is null)
        {
            (Crystal, buttonOK.Enabled, textBoxSummary.Text) = (null, false, "No completed statistics interval.");
            return;
        }
        var a = TemperatureCrystal.Assess(plan, source, checkBoxStatic.Checked);
        Crystal = a.Crystal;
        buttonOK.Enabled = a.Crystal is not null;
        textBoxSummary.Text = a.Crystal is { } c
            ? TemperatureCrystalText.Summary(c).Replace("\n", "\r\n").Replace("\r\r\n", "\r\n")
              + "\r\n\r\nThe crystal is added at the end of the main window's crystal list and is kept there (it is not updated when the run is extended or reset)."
            : $"This crystal cannot be made: {a.Reason}";
        // 261219Cl 追加 (R1、I91-D D672): 状態の欄と同じ振動・席のずれの注意を、一覧へ追加する直前にも見せる (作成は止めない)
        if (StructureCaution.Text(plan.Lattice, source, $"{(source.Segment == RunSegment.LowStatistics ? "Low T" : "High T")} v{source.Version}") is { } caution)
            textBoxSummary.Text = caution + "\r\n\r\n" + textBoxSummary.Text;
    }
}
