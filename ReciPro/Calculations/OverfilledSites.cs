using System.Collections.Generic;
using System.Linq;
using Crystallography;

namespace ReciPro;

/// <summary>261225Cl 追加 (作者の決定 12-25): 原子が重なって占有率の和が 1 を超える結晶 (<see cref="Crystal.GetOverfilledSites"/>) を、計算の前に知らせる。
/// AMCSD の 21,588 記録のうち 263 記録にある (原本の誤り)。同じ内容は、起動している間に 1 回だけ尋ねる</summary>
internal static class OverfilledSites
{
    private static readonly HashSet<string> accepted = [];

    /// <summary>状態の欄に添える短い注意 (重なりが無ければ "")。回転のたびに計算し直す回折シミュレーターの動力学の斑点では、尋ねずにこれを出す</summary>
    internal static string StatusText(Crystal crystal) => crystal.GetOverfilledSites() is { Length: > 0 } s ? $"WARNING: overlapping atoms, {(s[0].Length > 60 ? s[0][..60] + "…" : s.Length > 1 ? s[0] + ", …" : s[0])}  " : "";

    /// <summary>計算を続けてよいか。重なりが無いとき・同じ内容で続行を選んだ後は、尋ねずに true</summary>
    /// <param name="ask">本文と見出しを出し、続行なら true を返す</param>
    internal static bool Confirm(Crystal crystal, Func<string, string, bool> ask)
    {
        var sites = crystal?.GetOverfilledSites() ?? [];
        var key = $"{crystal?.Name}|{string.Join("|", sites)}";
        if (sites.Length == 0 || accepted.Contains(key)) return true;
        const int shown = 8;
        var list = string.Join("\r\n", sites.Take(shown).Select(s => "    " + s)) + (sites.Length > shown ? $"\r\n    … (+{sites.Length - shown})" : "");
        var text = Localization.Loc(
            en: "In {0}, atoms lie within 0.5 Å of each other although their occupancies add up to more than 1. Real crystals cannot have such sites.\r\n\r\n{1}\r\n\r\nThe scattering from these positions will be too strong. Check the coordinates and occupancies of the atoms in the main window.\r\nContinue anyway?",
            ja: "{0} では、0.5 Å 以内に重なる原子の占有率の和が 1 を超えています。実際の結晶にはありえない配置です。\r\n\r\n{1}\r\n\r\nこのまま計算すると、この位置の散乱が強くなりすぎます。メインウィンドウで原子の座標と占有率を確認してください。\r\nこのまま続行しますか?",
            de: "In {0} liegen Atome weniger als 0,5 Å voneinander entfernt, obwohl die Summe ihrer Besetzungen größer als 1 ist. In einem realen Kristall ist das nicht möglich.\r\n\r\n{1}\r\n\r\nDie Streuung an diesen Positionen wird zu stark berechnet. Prüfen Sie Koordinaten und Besetzungen der Atome im Hauptfenster.\r\nTrotzdem fortfahren?",
            fr: "Dans {0}, des atomes sont à moins de 0,5 Å les uns des autres alors que la somme de leurs occupations dépasse 1. C'est impossible dans un cristal réel.\r\n\r\n{1}\r\n\r\nLa diffusion de ces positions sera trop forte. Vérifiez les coordonnées et les occupations des atomes dans la fenêtre principale.\r\nContinuer malgré tout ?",
            es: "En {0} hay átomos a menos de 0,5 Å entre sí cuyas ocupaciones suman más de 1. Eso no es posible en un cristal real.\r\n\r\n{1}\r\n\r\nLa dispersión de esas posiciones será demasiado intensa. Compruebe las coordenadas y las ocupaciones de los átomos en la ventana principal.\r\n¿Continuar de todos modos?",
            pt: "Em {0}, há átomos a menos de 0,5 Å entre si cujas ocupações somam mais de 1. Isso não é possível em um cristal real.\r\n\r\n{1}\r\n\r\nO espalhamento dessas posições ficará forte demais. Verifique as coordenadas e as ocupações dos átomos na janela principal.\r\nContinuar mesmo assim?",
            it: "In {0} alcuni atomi distano meno di 0,5 Å tra loro, ma la somma delle occupazioni supera 1. In un cristallo reale non è possibile.\r\n\r\n{1}\r\n\r\nLa diffusione da queste posizioni risulterà troppo intensa. Controllare le coordinate e le occupazioni degli atomi nella finestra principale.\r\nContinuare comunque?",
            ru: "В {0} атомы расположены ближе 0,5 Å друг к другу, хотя сумма их заселённостей больше 1. В реальном кристалле это невозможно.\r\n\r\n{1}\r\n\r\nРассеяние от этих позиций будет завышено. Проверьте координаты и заселённости атомов в главном окне.\r\nПродолжить?",
            zhHans: "{0} 中有原子彼此相距不到 0.5 Å，而占有率之和大于 1。真实晶体中不可能出现这种情况。\r\n\r\n{1}\r\n\r\n这些位置的散射会被算得过强。请在主窗口中检查原子的坐标和占有率。\r\n仍要继续吗？",
            zhHant: "{0} 中有原子彼此相距不到 0.5 Å，而佔有率總和大於 1。真實晶體中不可能出現這種情況。\r\n\r\n{1}\r\n\r\n這些位置的散射會被算得過強。請在主視窗中檢查原子的座標和佔有率。\r\n仍要繼續嗎？",
            ko: "{0}에서 0.5 Å 이내에 겹친 원자들의 점유율 합이 1을 넘습니다. 실제 결정에서는 있을 수 없는 배치입니다.\r\n\r\n{1}\r\n\r\n이 위치의 산란이 지나치게 강하게 계산됩니다. 메인 창에서 원자의 좌표와 점유율을 확인하십시오.\r\n계속하시겠습니까?")
            .Replace("{0}", crystal.Name?.Trim()).Replace("{1}", list);
        if (!ask(text, Localization.Loc(en: "Overlapping atoms", ja: "原子の重なり", de: "Überlappende Atome", fr: "Atomes superposés", es: "Átomos superpuestos", pt: "Átomos sobrepostos",
            it: "Atomi sovrapposti", ru: "Перекрывающиеся атомы", zhHans: "原子重叠", zhHant: "原子重疊", ko: "원자 겹침"))) return false;
        accepted.Add(key);
        return true;
    }
}
