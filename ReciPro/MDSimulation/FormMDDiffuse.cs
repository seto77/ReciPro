#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Crystallography; // 261219Cl 追加 (U1): Localization.Loc
using Crystallography.MD.Model;
using ReciPro.MDSimulation.Presentation; // 261219Cl 追加 (I85-D D611)
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261219Cl 追加 (A3a、設計書 §1.5・§8.19、codex2 I84): 散漫散乱と相関シャッフルの窓。親の (hk0) 面の散漫を 3 枚 (MD・シャッフル後・独立した原子) 並べ、
/// Bragg と散漫の点の値を表にする。配置の組は窓を開いた時点で固定し (D595)、Shuffle again は同じ組で次の置換を使う。色の尺度は区間ごとに最初の計算で決め、
/// シャッフルを替えても変えない。計算は背景で、古い計算の結果は捨てる (D603)</summary>
internal partial class FormMDDiffuse : Form
{
    // 261219Cl 変更前 (I85-D D611: 区間は DiffuseSources が選んだ DiffuseSource)
    ///// <summary>261219Cl 追加: 選べる区間 (名前・計画・固定した配置の組・目標の温度)</summary>
    //internal sealed record Source(string Label, StandardHeatingPlan Plan, DiffuseSample Sample, double TargetK);

    /// <summary>261219Cl 追加 (I85-D D614): 描く強度の下限 (1 原子あたり)。独立した原子の 1 − |z̄|² の丸めの残り (約 1e-14) を色にしない</summary>
    const double Floor = 1e-9;

    //readonly IReadOnlyList<Source> sources; // 261219Cl 変更前
    readonly IReadOnlyList<DiffuseSource> sources;
    readonly string origin; // 261219Cl 追加 (I85-D D619): 元素・構造と RunId (ファイル名)
    readonly IReadOnlyList<string> reasons; // 261219Cl 追加 (I85-D D618): 使えない区間の理由
    bool cleaned; // 261219Cl 追加 (I85-D D616)
    readonly int[] shuffles;
    readonly (double I0, double Max)?[] scales;
    DiffuseMapResult? shown;
    CancellationTokenSource? running;
    int generation;

    /// <summary>261219Cl 追加: sources は 1 つ以上 (最後の区間を最初に選ぶ)。261219Cl 変更 (I85-D D616・D618・D619): 表示元の説明と使えない区間の理由を受け取る</summary>
    //public FormMDDiffuse(IReadOnlyList<Source> sources) // 261219Cl 変更前
    public FormMDDiffuse(IReadOnlyList<DiffuseSource> sources, string origin, IReadOnlyList<string> reasons)
    {
        InitializeComponent();
        (this.sources, this.origin, this.reasons) = (sources, origin, reasons);
        ApplyLocalization(); // 261219Cl 追加 (U1)
        toolTip.Active = Crystallography.Controls.FormBase.ShowToolTips; // 261219Cl 追加 (I88-D D630): FormBase を継がない窓も主画面の「Show Tooltips」に合わせて開く (開いている間の切り替えは FormBase が開いている窓を回って揃える)
        //Text = $"Diffuse scattering - {origin}"; // 261219Cl 変更前 (U1)
        Text = $"{L("Diffuse scattering", "散漫散乱", "Diffuse Streuung", "Diffusion diffuse", "Dispersión difusa", "Espalhamento difuso", "Diffusione diffusa", "Диффузное рассеяние", "漫散射", "漫散射", "확산 산란")} - {origin}";
        Disposed += (_, _) => Cleanup(); // 所有者から直接 Dispose される経路でも後片付けする
        (shuffles, scales) = (Enumerable.Repeat(1, sources.Count).ToArray(), new (double, double)?[sources.Count]);
        //foreach (var s in sources) comboBoxInterval.Items.Add(s.Label); // 261219Cl 変更前 (I88-D D631)
        foreach (var s in sources) // 261219Cl 変更 (I88-D D631): 区間の名前は窓の側で 11 言語に (表の行は英語の s.Label のまま)
            comboBoxInterval.Items.Add(string.Format(CultureInfo.InvariantCulture, s.Segment == RunSegment.LowStatistics
                ? L("Low-temperature statistics v{0} ({1:F0} K target)", "低温の統計 v{0} (目標 {1:F0} K)", "Tieftemperatur-Statistik v{0} (Ziel {1:F0} K)",
                    "Statistiques à basse température v{0} (cible {1:F0} K)", "Estadística a baja temperatura v{0} (objetivo {1:F0} K)",
                    "Estatística a baixa temperatura v{0} (alvo {1:F0} K)", "Statistica a bassa temperatura v{0} (obiettivo {1:F0} K)",
                    "Статистика при низкой температуре v{0} (цель {1:F0} K)", "低温统计 v{0} (目标 {1:F0} K)", "低溫統計 v{0} (目標 {1:F0} K)", "저온 통계 v{0} (목표 {1:F0} K)")
                : L("High-temperature statistics v{0} ({1:F0} K target)", "高温の統計 v{0} (目標 {1:F0} K)", "Hochtemperatur-Statistik v{0} (Ziel {1:F0} K)",
                    "Statistiques à haute température v{0} (cible {1:F0} K)", "Estadística a alta temperatura v{0} (objetivo {1:F0} K)",
                    "Estatística a alta temperatura v{0} (alvo {1:F0} K)", "Statistica ad alta temperatura v{0} (obiettivo {1:F0} K)",
                    "Статистика при высокой температуре v{0} (цель {1:F0} K)", "高温统计 v{0} (目标 {1:F0} K)", "高溫統計 v{0} (目標 {1:F0} K)", "고온 통계 v{0} (목표 {1:F0} K)"),
                s.Version, s.TargetK));
        comboBoxInterval.SelectedIndex = sources.Count - 1;
    }

    /// <summary>261219Cl 追加 (U1): 11 言語の文字の選択 (Localization.Loc)</summary>
    static string L(string en, string ja, string de, string fr, string es, string pt, string it, string ru, string zhHans, string zhHant, string ko)
        => Localization.Loc(en: en, ja: ja, de: de, fr: fr, es: es, pt: pt, it: it, ru: ru, zhHans: zhHans, zhHant: zhHant, ko: ko);

    /// <summary>261219Cl 追加 (U1、設計書 §8.20): 表示の文字とツールチップを 11 言語へ (Designer は英語のまま。状態の欄と表は英語)</summary>
    void ApplyLocalization()
    {
        buttonShuffle.Text = L("Shuffle again", "もう一度シャッフル", "Erneut mischen", "Mélanger à nouveau", "Barajar de nuevo", "Embaralhar de novo", "Rimescola di nuovo", "Перемешать снова", "再次打乱", "再次打亂", "다시 섞기");
        labelMd.Text = L("MD (correlated atomic displacements)", "MD (原子間の変位の相関を含む)", "MD (korrelierte Atomverschiebungen)", "MD (déplacements atomiques corrélés)", "MD (desplazamientos atómicos correlacionados)", "MD (deslocamentos atômicos correlacionados)", "MD (spostamenti atomici correlati)", "МД (коррелированные смещения атомов)", "MD (含原子间位移的相关)", "MD (含原子間位移的相關)", "MD (원자 간 변위 상관 포함)"); // 261219Cl 変更 (I88-D D633): 時間相関ではなく同じ時刻の原子間の相関
        labelShuffled.Text = L("Shuffled (each atom reordered in time)", "シャッフル後 (原子ごとに時間の順を並べ替え)", "Gemischt (jedes Atom zeitlich umgeordnet)", "Mélangé (chaque atome réordonné dans le temps)", "Barajado (cada átomo reordenado en el tiempo)", "Embaralhado (cada átomo reordenado no tempo)", "Rimescolato (ogni atomo riordinato nel tempo)", "Перемешано (каждый атом переупорядочен во времени)", "打乱后 (每个原子的时间顺序重排)", "打亂後 (每個原子的時間順序重排)", "섞은 후 (원자마다 시간 순서를 재배열)");
        labelIndependent.Text = L("Independent atoms (average over shuffles)", "独立な原子 (シャッフルの平均)", "Unabhängige Atome (Mittel über Mischungen)", "Atomes indépendants (moyenne sur les mélanges)", "Átomos independientes (promedio sobre barajados)", "Átomos independentes (média sobre embaralhamentos)", "Atomi indipendenti (media sui rimescolamenti)", "Независимые атомы (среднее по перемешиваниям)", "独立原子 (打乱的平均)", "獨立原子 (打亂的平均)", "독립 원자 (섞기의 평균)");
        buttonClose.Text = L("Close", "閉じる", "Schließen", "Fermer", "Cerrar", "Fechar", "Chiudi", "Закрыть", "关闭", "關閉", "닫기");
        toolTip.SetToolTip(comboBoxInterval, L("Statistics interval whose stored configurations are used (latest completed version). Fixed when this window opens.", "保持した配置を使う統計の区間 (確定した最新の版)。この窓を開いた時点で決まる。", "Statistikintervall, dessen gespeicherte Konfigurationen verwendet werden (letzte abgeschlossene Version). Beim Öffnen dieses Fensters festgelegt.", "Intervalle statistique dont les configurations enregistrées sont utilisées (dernière version terminée). Fixé à l'ouverture de cette fenêtre.", "Intervalo estadístico cuyas configuraciones guardadas se usan (última versión completada). Se fija al abrir esta ventana.", "Intervalo estatístico cujas configurações guardadas são usadas (última versão concluída). Fixado ao abrir esta janela.", "Intervallo statistico di cui si usano le configurazioni memorizzate (ultima versione completata). Fissato all'apertura di questa finestra.", "Статистический интервал, сохранённые конфигурации которого используются (последняя завершённая версия). Задаётся при открытии окна.", "使用其保存构型的统计区间 (最新完成的版本)。在打开此窗口时确定。", "使用其保存構型的統計區間 (最新完成的版本)。在開啟此視窗時確定。", "저장된 배치를 사용할 통계 구간 (최근 완료된 버전). 이 창을 열 때 정해짐."));
        toolTip.SetToolTip(buttonShuffle, L("Use the next random reordering of the same configurations. The colour scale stays the same.", "同じ配置で次の乱数の並べ替えを使う。色の尺度は変えない。", "Die nächste zufällige Umordnung derselben Konfigurationen verwenden. Die Farbskala bleibt gleich.", "Utiliser le réordonnancement aléatoire suivant des mêmes configurations. L'échelle des couleurs reste la même.", "Usar el siguiente reordenamiento aleatorio de las mismas configuraciones. La escala de colores no cambia.", "Usar o próximo reordenamento aleatório das mesmas configurações. A escala de cores não muda.", "Usa il successivo riordino casuale delle stesse configurazioni. La scala dei colori resta la stessa.", "Использовать следующую случайную перестановку тех же конфигураций. Цветовая шкала не меняется.", "对相同构型使用下一个随机重排。色标保持不变。", "對相同構型使用下一個隨機重排。色標保持不變。", "같은 배치에 다음 무작위 재배열을 사용. 색 척도는 그대로."));
        toolTip.SetToolTip(pictureBoxMd, L("Diffuse intensity of the MD configurations in the (hk0) plane. Move the mouse over a map to read values.", "MD の配置の (hk0) 面の散漫散乱の強度。図の上でマウスを動かすと値を読める。", "Diffuse Intensität der MD-Konfigurationen in der (hk0)-Ebene. Mit der Maus über eine Karte fahren, um Werte abzulesen.", "Intensité diffuse des configurations MD dans le plan (hk0). Survoler une carte avec la souris pour lire les valeurs.", "Intensidad difusa de las configuraciones MD en el plano (hk0). Mueva el ratón sobre un mapa para leer los valores.", "Intensidade difusa das configurações MD no plano (hk0). Mova o mouse sobre um mapa para ler os valores.", "Intensità diffusa delle configurazioni MD nel piano (hk0). Muovi il mouse su una mappa per leggere i valori.", "Диффузная интенсивность конфигураций МД в плоскости (hk0). Наведите мышь на карту, чтобы прочитать значения.", "MD 构型在 (hk0) 面的漫散射强度。在图上移动鼠标可读取数值。", "MD 構型在 (hk0) 面的漫散射強度。在圖上移動滑鼠可讀取數值。", "MD 배치의 (hk0) 면 확산 산란 강도. 지도 위에서 마우스를 움직이면 값을 읽을 수 있음."));
        toolTip.SetToolTip(pictureBoxShuffled, L("Diffuse intensity after each atom's displacements are reordered in time independently. The Bragg intensities stay the same; the correlations that remain differ from one shuffle to the next.", "原子ごとに変位の時間の順を別々に並べ替えた後の散漫散乱。Bragg の強度は変わらず、残る相関はシャッフルごとに異なる。", "Diffuse Intensität, nachdem die Verschiebungen jedes Atoms unabhängig zeitlich umgeordnet wurden. Die Bragg-Intensitäten bleiben gleich; die verbleibenden Korrelationen ändern sich von Mischung zu Mischung.", "Intensité diffuse après réordonnancement indépendant dans le temps des déplacements de chaque atome. Les intensités de Bragg restent les mêmes ; les corrélations résiduelles varient d'un mélange à l'autre.", "Intensidad difusa tras reordenar en el tiempo, de forma independiente, los desplazamientos de cada átomo. Las intensidades de Bragg no cambian; las correlaciones residuales varían de un barajado a otro.", "Intensidade difusa após reordenar no tempo, de forma independente, os deslocamentos de cada átomo. As intensidades de Bragg não mudam; as correlações residuais variam de um embaralhamento para outro.", "Intensità diffusa dopo il riordino indipendente nel tempo degli spostamenti di ogni atomo. Le intensità di Bragg restano uguali; le correlazioni residue variano da un rimescolamento all'altro.", "Диффузная интенсивность после независимой перестановки во времени смещений каждого атома. Брэгговские интенсивности не меняются; остаточные корреляции различаются от перемешивания к перемешиванию.", "将每个原子的位移在时间上独立重排后的漫散射。Bragg 强度不变；残留的相关随每次打乱而不同。", "將每個原子的位移在時間上獨立重排後的漫散射。Bragg 強度不變；殘留的相關隨每次打亂而不同。", "원자마다 변위의 시간 순서를 독립적으로 재배열한 뒤의 확산 산란. Bragg 강도는 그대로이며, 남는 상관은 섞을 때마다 다름."));
        toolTip.SetToolTip(pictureBoxIndependent, L("Expected diffuse intensity when the atoms move independently, each with its own displacement distribution (the average over all shuffles).", "各原子が自分の変位の分布のまま独立に動くときの散漫散乱の期待値 (全てのシャッフルの平均)。", "Erwartete diffuse Intensität, wenn sich die Atome unabhängig bewegen, jedes mit seiner eigenen Verschiebungsverteilung (Mittel über alle Mischungen).", "Intensité diffuse attendue lorsque les atomes bougent indépendamment, chacun avec sa propre distribution de déplacements (moyenne sur tous les mélanges).", "Intensidad difusa esperada cuando los átomos se mueven de forma independiente, cada uno con su propia distribución de desplazamientos (promedio sobre todos los barajados).", "Intensidade difusa esperada quando os átomos se movem de forma independente, cada um com sua própria distribuição de deslocamentos (média sobre todos os embaralhamentos).", "Intensità diffusa attesa quando gli atomi si muovono indipendentemente, ciascuno con la propria distribuzione di spostamenti (media su tutti i rimescolamenti).", "Ожидаемая диффузная интенсивность, когда атомы движутся независимо, каждый со своим распределением смещений (среднее по всем перемешиваниям).", "原子各自保持自身位移分布、彼此独立运动时漫散射的期望值 (所有打乱的平均)。", "原子各自保持自身位移分布、彼此獨立運動時漫散射的期望值 (所有打亂的平均)。", "원자가 각자의 변위 분포를 가지고 독립적으로 움직일 때 확산 산란의 기댓값 (모든 섞기의 평균)."));
        toolTip.SetToolTip(textBoxTable, L("Bragg and diffuse intensities at selected points, with notes on how the maps are made.", "選んだ点の Bragg と散漫の強度と、図の作り方の説明。", "Bragg- und diffuse Intensitäten an ausgewählten Punkten, mit Hinweisen zur Erstellung der Karten.", "Intensités de Bragg et diffuses en des points choisis, avec des notes sur la construction des cartes.", "Intensidades de Bragg y difusas en puntos seleccionados, con notas sobre cómo se hacen los mapas.", "Intensidades de Bragg e difusas em pontos selecionados, com notas sobre como os mapas são feitos.", "Intensità di Bragg e diffuse in punti scelti, con note su come sono costruite le mappe.", "Брэгговские и диффузные интенсивности в выбранных точках с пояснениями о построении карт.", "选定点的 Bragg 与漫散射强度，以及图的制作说明。", "選定點的 Bragg 與漫散射強度，以及圖的製作說明。", "선택한 점의 Bragg 및 확산 강도와 지도 작성 방법에 대한 설명."));
    }

    void comboBoxInterval_SelectedIndexChanged(object? sender, EventArgs e) => Recompute();

    void buttonShuffle_Click(object? sender, EventArgs e)
    {
        if (comboBoxInterval.SelectedIndex < 0) return;
        shuffles[comboBoxInterval.SelectedIndex]++;
        Recompute();
    }

    void buttonClose_Click(object? sender, EventArgs e) => Close();

    //void FormMDDiffuse_FormClosed(object? sender, FormClosedEventArgs e) // 261219Cl 変更前 (I85-D D616)
    //{
    //    running?.Cancel();
    //    foreach (var box in (PictureBox[])[pictureBoxMd, pictureBoxShuffled, pictureBoxIndependent]) box.Image?.Dispose();
    //}
    void FormMDDiffuse_FormClosed(object? sender, FormClosedEventArgs e) => Cleanup();

    /// <summary>261219Cl 追加 (I85-D D616): 後片付け (一度だけ)。世代を進めて走行中の計算の結果を捨て、取り消し、絵を解放する</summary>
    void Cleanup()
    {
        if (cleaned) return;
        cleaned = true;
        generation++;
        running?.Cancel();
        ClearMaps();
    }

    /// <summary>261219Cl 追加 (I85-D D612): 絵・表・読み取りの元を消す</summary>
    void ClearMaps()
    {
        shown = null;
        foreach (var box in (PictureBox[])[pictureBoxMd, pictureBoxShuffled, pictureBoxIndependent])
        {
            var old = box.Image;
            box.Image = null;
            old?.Dispose();
        }
        textBoxTable.Text = "";
    }

    /// <summary>261219Cl 追加: 選んだ区間・シャッフルの回数で背景に計算する (前の計算は取り消し、結果が来ても捨てる)</summary>
    async void Recompute()
    {
        var index = comboBoxInterval.SelectedIndex;
        //if (index < 0) return; // 261219Cl 変更前
        if (index < 0 || cleaned) return;
        running?.Cancel();
        ClearMaps(); // 261219Cl 追加 (I85-D D612): 前の区間・シャッフルの絵と表を残さない (成功したときだけ新しい一式を出す)
        var cancellation = new CancellationTokenSource();
        running = cancellation;
        var g = ++generation;
        var (source, number) = (sources[index], shuffles[index]);
        buttonShuffle.Enabled = false;
        labelStatus.Text = "Computing...";
        var progress = new Progress<double>(f => { if (g == generation && !IsDisposed) labelStatus.Text = $"Computing... {f:P0}"; });
        try
        {
            var result = await Task.Run(() => DiffuseMap.Compute(source.Plan, source.Sample, number, cancellation: cancellation.Token, progress: progress));
            if (g != generation || IsDisposed) return;
            scales[index] ??= Scale(result);
            Show(result, scales[index]!.Value, source);
            shown = result; // 261219Cl 変更 (I85-D D612): 描けた後で読み取りの元にする
            labelStatus.Text = $"Shuffle #{number}. Move the mouse over a map to read values.";
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            //if (g == generation && !IsDisposed) labelStatus.Text = $"Failed: {ex.Message}"; // 261219Cl 変更前 (I86-D D627)
            if (g == generation && !IsDisposed)
            {
                ClearMaps(); // 描きかけの絵を残さない
                labelStatus.Text = $"Failed: {ex.Message}";
            }
        }
        finally
        {
            if (g == generation && !IsDisposed) buttonShuffle.Enabled = true;
            cancellation.Dispose();
            if (ReferenceEquals(running, cancellation)) running = null;
        }
    }

    /// <summary>261219Cl 追加: 色の尺度 log(1 + I/I0)。I0 は独立した原子の図の正の値の中央値、上限は 3 枚の最大 (区間ごとに最初の計算で決める)。
    /// 261219Cl 変更 (I85-D D614): 下限 Floor 以下は 0 として扱う (全図が下限以下なら黒一色)</summary>
    static (double I0, double Max) Scale(DiffuseMapResult r)
    {
        //var positive = r.DiffuseIndependent.Where(v => v > 0).OrderBy(v => v).ToArray(); // 261219Cl 変更前
        //var i0 = positive.Length > 0 ? positive[positive.Length / 2] : 1;
        //var max = new[] { r.Diffuse, r.DiffuseShuffled, r.DiffuseIndependent }.SelectMany(m => m).Max(v => Math.Log(1 + Math.Max(v, 0) / i0));
        var positive = r.DiffuseIndependent.Where(v => v > Floor).OrderBy(v => v).ToArray();
        var i0 = positive.Length > 0 ? positive[positive.Length / 2] : 1;
        var max = new[] { r.Diffuse, r.DiffuseShuffled, r.DiffuseIndependent }.SelectMany(m => m).Max(v => Math.Log(1 + Clip(v) / i0));
        return (i0, max > 0 ? max : 1);
    }

    /// <summary>261219Cl 追加 (I85-D D614): 描く値 (下限以下は 0)</summary>
    static double Clip(double v) => v > Floor ? v : 0;

    //void Show(DiffuseMapResult r, (double I0, double Max) scale, Source source) // 261219Cl 変更前
    void Show(DiffuseMapResult r, (double I0, double Max) scale, DiffuseSource source)
    {
        var size = r.Size;
        var block = Math.Max(1, Math.Min(pictureBoxMd.ClientSize.Width, pictureBoxMd.ClientSize.Height) / size);
        foreach (var (box, map) in ((PictureBox, double[])[])[(pictureBoxMd, r.Diffuse), (pictureBoxShuffled, r.DiffuseShuffled), (pictureBoxIndependent, r.DiffuseIndependent)])
        {
            var bitmap = new Bitmap(size * block, size * block);
            try // 261219Cl 追加 (I86-D D627): 描画の途中の例外で作りかけの Bitmap を残さない
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    for (var k = -r.HalfWidth; k <= r.HalfWidth; k++)
                        for (var h = -r.HalfWidth; h <= r.HalfWidth; h++)
                        {
                            //var t = Math.Log(1 + Math.Max(r.At(map, h, k), 0) / scale.I0) / scale.Max; // 261219Cl 変更前
                            var t = Math.Log(1 + Clip(r.At(map, h, k)) / scale.I0) / scale.Max; // 261219Cl 変更 (I85-D D614)
                            using var brush = new SolidBrush(Colour(t));
                            graphics.FillRectangle(brush, (h + r.HalfWidth) * block, (r.HalfWidth - k) * block, block, block);
                        }
                    // Bragg の位置 (平均振幅の強い点) を灰色の枠で
                    using var pen = new Pen(Color.Gray);
                    var atoms = r.At(r.Coherent, 0, 0); // 原点の Coherent = N
                    for (var k = -r.HalfWidth; k <= r.HalfWidth; k++)
                        for (var h = -r.HalfWidth; h <= r.HalfWidth; h++)
                            if (r.At(r.Coherent, h, k) > 0.01 * atoms && block >= 3)
                                graphics.DrawRectangle(pen, (h + r.HalfWidth) * block, (r.HalfWidth - k) * block, block - 1, block - 1);
                }
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
            var old = box.Image;
            box.Image = bitmap;
            old?.Dispose();
        }
        //textBoxTable.Text = Table(r, scale, source); // 261219Cl 変更前
        textBoxTable.Text = Table(r, scale, source, origin, reasons);
    }

    /// <summary>261219Cl 追加: 0〜1 の値の色 (黒 → 紫 → 赤 → 黄 → 白)</summary>
    static Color Colour(double t)
    {
        t = Math.Clamp(double.IsFinite(t) ? t : 0, 0, 1);
        (double At, int R, int G, int B)[] stops = [(0, 0, 0, 0), (0.25, 80, 18, 123), (0.5, 196, 48, 72), (0.75, 251, 155, 6), (1, 252, 255, 230)];
        for (var j = 1; j < stops.Length; j++)
            if (t <= stops[j].At)
            {
                var (a, b) = (stops[j - 1], stops[j]);
                var f = (t - a.At) / (b.At - a.At);
                return Color.FromArgb((int)(a.R + f * (b.R - a.R)), (int)(a.G + f * (b.G - a.G)), (int)(a.B + f * (b.B - a.B)));
            }
        return Color.White;
    }

    void pictureBox_MouseMove(object? sender, MouseEventArgs e)
    {
        if (shown is not { } r || sender is not PictureBox { Image: { } image } box) return;
        var block = image.Width / r.Size;
        var (x, y) = (e.X - (box.ClientSize.Width - image.Width) / 2, e.Y - (box.ClientSize.Height - image.Height) / 2);
        if (block < 1 || x < 0 || y < 0 || x >= image.Width || y >= image.Height) return;
        var (h, k) = (x / block - r.HalfWidth, r.HalfWidth - y / block);
        labelStatus.Text = string.Format(CultureInfo.InvariantCulture, "h k 0 = {0:0.###} {1:0.###} 0: MD {2:G4}, shuffled {3:G4}, independent {4:G4}; Bragg {5:G4}",
            (double)h / r.CellsPerEdge, (double)k / r.CellsPerEdge, r.At(r.Diffuse, h, k), r.At(r.DiffuseShuffled, h, k), r.At(r.DiffuseIndependent, h, k), r.At(r.Coherent, h, k));
    }

    /// <summary>261219Cl 追加: 表 (Bragg と散漫の点) と説明</summary>
    //static string Table(DiffuseMapResult r, (double I0, double Max) scale, Source source) // 261219Cl 変更前
    static string Table(DiffuseMapResult r, (double I0, double Max) scale, DiffuseSource source, string origin, IReadOnlyList<string> reasons)
    {
        var c = CultureInfo.InvariantCulture;
        var nc = r.CellsPerEdge;
        var b = new StringBuilder();
        b.AppendLine(origin); // 261219Cl 追加 (I85-D D619)
        b.AppendLine(string.Format(c, "{0}: steps {1:N0}-{2:N0}; {3} stored configurations, {4} used{5}; shuffle #{6}.", source.Label, r.BaseStep + 1, r.ThroughStep,
            r.Available, r.FrameCount, r.FrameCount < r.Available ? " (evenly thinned)" : "", r.ShuffleNumber));
        b.AppendLine(string.Format(c, "Intensities per atom in the (hk0) plane of the cubic cell; {0}. Colour: log(1 + I/I0), I0 = {1:G3}, one scale for the three maps and all shuffles of this interval.",
            r.Weighted ? "mass-weighted model amplitudes (no X-ray or electron scattering factors)" : "equal weights (no scattering factors)", scale.I0));
        b.AppendLine("These configurations differ from the live reflections and from Add crystal (stored configurations only).");
        // 261219Cl 追加 (I85-D D619): 灰色の枠の意味
        b.AppendLine("Grey squares: points whose Bragg intensity exceeds 1% of the origin's (|mean amplitude|^2 > 0.01). Weak superlattice reflections may have no square;");
        b.AppendLine("in a solid solution, strong points of the static mean amplitude also get one.");
        foreach (var reason in reasons) b.AppendLine($"Not available: {reason}"); // 261219Cl 追加 (I85-D D618)
        b.AppendLine();
        b.AppendLine("  h      k      l   |  Bragg MD     Bragg shuffled |  Diffuse MD   Diffuse shuffled  Independent");
        var lattice = source.Plan.Lattice;
        var rows = new List<(int H, int K)> { (2 * nc, 0), (2 * nc, 2 * nc) };
        if (lattice is LatticeKind.L12 or LatticeKind.B2) rows.InsertRange(0, [(nc, 0), (nc, nc)]);
        rows.AddRange([(2 * nc + 1, 0), (2 * nc, 1), ((5 * nc + 1) / 2, 0), (3 * nc, nc)]);
        foreach (var (h, k) in rows.Where(p => Math.Abs(p.H) <= r.HalfWidth && Math.Abs(p.K) <= r.HalfWidth))
            b.AppendLine(string.Format(c, "{0,6:0.###} {1,6:0.###}  0   | {2,10:G5}   {3,10:G5}     | {4,10:G5}   {5,10:G5}      {6,10:G5}", (double)h / nc, (double)k / nc,
                r.At(r.Coherent, h, k), r.At(r.CoherentShuffled, h, k), r.At(r.Diffuse, h, k), r.At(r.DiffuseShuffled, h, k), r.At(r.DiffuseIndependent, h, k)));
        b.AppendLine();
        b.AppendLine("Shuffling reorders each atom's stored displacements in time, independently for every atom. Each atom keeps its mean position, its U and its whole");
        b.AppendLine("displacement distribution, so the mean amplitude and the Bragg intensities stay the same (to rounding); only the diffuse intensity that comes");
        b.AppendLine("from correlations between atoms changes. The shuffled configurations are not a time evolution.");
        b.AppendLine("Independent: the average over all shuffles, i.e. each atom keeps its own displacement distribution but atoms move independently");
        b.AppendLine("(not a value fixed by the ADPs alone; one shuffle scatters around it).");
        if (lattice == LatticeKind.SolidSolution)
            b.AppendLine("Solid solution: the fixed arrangement of the elements and their static shifts belong to the mean amplitude; these maps show only the time-varying part.");
        return b.ToString();
    }
}
