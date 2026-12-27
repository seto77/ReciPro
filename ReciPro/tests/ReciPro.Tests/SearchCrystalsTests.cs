using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Xunit;

namespace ReciPro.Tests;

/// <summary>261217Cl 追加: search_crystals (同梱の AMCSD を条件で絞って数える。基の判定つき) の試験。
/// 基の規則と照合の値は codex2 が同梱の AMCSD の分布から決めた (.project-guidance/reports/codex2_261217_mcp_search/a2.md、groups/cases.tsv)。
/// DB を作り直したら件数が変わる: そのときは groups/ の道具で集計し直して、この表を更新する</summary>
public class SearchCrystalsTests
{
    /// <summary>照合の値を決めたときの AMCSD.cdb4 の SHA-256</summary>
    // const string SurveyedDatabaseSha256 = "F7904FAD50CC5BA269D311FEBFD78E81FBE05671075ABA70F55FE48FA884838F";
    // 261220Ch: 12/17 の groups・linkage で再集計。基の全一致記録と連結分類は不変 (9 行で等価 O の個数だけ増加)。
    // const string SurveyedDatabaseSha256 = "CD4D07CD1559806F22299FC8673296D65D3E83FD121AB8AF6774C1312907BD01";
    // const string SurveyedDatabaseSha256 = "90D8833BAD7E81BFAD995630EFC9A1BAD60AB8ABD594A7FABB8F754D24B71976"; // 261220Ch: 六方軸の座標復元後に構造基・連結を独立に再集計。
    // const string SurveyedDatabaseSha256 = "45AD2E3D4B237BE4B53BFD6188C5F309ADD8AC1BE1174B3218DE5E5D0ECDB295"; // 261224Cl: 変位パラメータの U/B の取り違えを直して作り直した DB。座標・元素は同じで、下の件数は変わらない。
    // const string SurveyedDatabaseSha256 = "6A42FFC90B2429E694F78DE449EB96C349493D3AC22A56655C632291CEABDAF3"; // 261225Cl: 原本の行を数値の途中で切っていた 24 記録 (座標・占有率も含む)、Uiso の見出しの B (1 記録)、B(1,1) の見出しの B_ij (67 記録) を直して作り直した DB。12/17 の linkage の集計を前と新しい DB の両方で流し、前は下の旧い値を再現、変わったのは 3 記録 (0007365・0007366 Cordierite がイノ → テクト、0014932 Potassic-arfvedsonite の SiO4 が見つかる)
    const string SurveyedDatabaseSha256 = "D62FFC9F1F4830189472CA4849A27555CB4633AF625276EE984BCEB6B7BA11AB"; // 261227Cl: P 21/m の a 軸・c 軸の設定を直し (10 記録)、特殊位置へ戻した座標で化学式・密度・粉末線を計算し直した DB。原本の座標・元素は同じ

    /// <summary>名前つきの基ごとの一致レコード数と登録名の異なり数 (a2.md §1)</summary>
    static readonly (string Group, int Records, int Names)[] Counts =
    [
        // 261225Cl 変更前: SiO4 は 6111, 1602
        // 261225Cl 変更前: CO3 823, 303・BO4 336, 193・SiO4 6112, 1603・SO4 844, 500。特殊位置からわずかに外れた座標を戻し (WyckoffPosition.SnapToSpecialPosition)、同じ原子を 2 回以上数えなくなった記録の分。独立な集計 (recount/dfix) と同じ
        // 261227Cl 変更前: CO3 824・SiO4 6116・PO4 1555・AsO4 546・SO4 845 (名前の数は同じ)。空間群の設定を直した 5 記録 (0014735 Caracolite、0014857 Hydroxylellestadite、0014858 Johnbaumite、0018485 Bonshtedtite、0020482 Fluorapatite) が加わった。12/17 の linkage の集計を前と新しい DB の両方で流し、前は変更前の値を全部再現した
        ("CO3", 825, 304), ("NO3", 55, 36), ("BO3", 484, 203), ("BO4", 337, 194), ("SiO4", 6117, 1605), ("GeO4", 160, 103), ("PO4", 1558, 1107),
        ("AsO4", 547, 422), ("VO4", 206, 148), ("SO4", 847, 500), ("SeO4", 18, 18), ("CrO4", 86, 74), ("MoO4", 62, 49), ("WO4", 21, 10),
    ];

    /// <summary>境界例 (基・住所・登録名・一致すべき独立席のラベル。空なら一致しない)。groups/cases.md の 64 組</summary>
    static readonly (string Group, string Record, string Name, string[] Sites)[] Cases =
    [
        ("CO3", "amcsd:0014447", "Pyroaurite", ["C"]),
        ("CO3", "amcsd:0000391", "Scawtite", []),
        ("CO3", "amcsd:0020355", "Rhodocrosite", []),
        ("CO3", "amcsd:0019153", "Propane-hydrate", []),
        ("CO3", "amcsd:0018364", "Sepiolite", []),
        ("NO3", "amcsd:0009444", "Nitratine", ["N"]),
        ("NO3", "amcsd:0009445", "Nitratine", []),
        ("NO3", "amcsd:0010727", "Sr(NO3)2*4H2O", ["N"]),
        ("NO3", "amcsd:0018302", "Buttgenbachite", ["N1"]),
        ("BO3", "amcsd:0009809", "Sassolite", ["B1", "B2"]),
        ("BO3", "amcsd:0009954", "Jadarite", ["B3"]),
        ("BO3", "amcsd:0019540", "Boracite", []),
        ("BO3", "amcsd:0000498", "Searlesite", []),
        ("BO3", "amcsd:0009268", "Diomignite", ["BI"]),
        ("BO4", "amcsd:0009954", "Jadarite", ["B1", "B2"]),
        ("BO4", "amcsd:0000382", "Boracite", ["B1", "B2"]),
        ("BO4", "amcsd:0019540", "Boracite", ["B1", "B2"]),
        ("BO4", "amcsd:0000498", "Searlesite", []),
        ("BO4", "amcsd:0009809", "Sassolite", []),
        ("SiO4", "amcsd:0006362", "Quartz", ["Si"]),
        ("SiO4", "amcsd:0014840", "Jerrygibbsite", ["Si1", "Si2", "Si3", "Si4"]),
        ("SiO4", "amcsd:0009403", "Stishovite", []),
        ("SiO4", "amcsd:0002871", "Seifertite", []),
        // ("SiO4", "amcsd:0002005", "Offretite", ["Si2"]), // 261225Cl 変更前: Si1 は、特殊位置から外れた O が二重に数えられて一致しなかった
        ("SiO4", "amcsd:0002005", "Offretite", ["Si1", "Si2"]),
        ("GeO4", "amcsd:0000976", "MgGeO3", ["Ge1", "Ge2"]),
        ("GeO4", "amcsd:0003733", "MgGeO3", []),
        ("GeO4", "amcsd:0009164", "Argutite", []),
        ("GeO4", "amcsd:0013328", "Ge3 O9 Sn Tl2", ["Ge2"]),
        ("GeO4", "amcsd:0019066", "LiAlGe2O6", ["Ge1", "Ge2"]),
        ("PO4", "amcsd:0001698", "Monazite-(Ce)", ["P"]),
        ("PO4", "amcsd:0000872", "Graftonite", ["P1"]),
        ("PO4", "amcsd:0014503", "Caryinite", ["P2"]),
        ("PO4", "amcsd:0017528", "Fluorapatite", []),
        ("AsO4", "amcsd:0000853", "Dixenite", ["As1", "As2", "As3"]),
        ("AsO4", "amcsd:0012423", "Arsenolite", []),
        ("AsO4", "amcsd:0015834", "As2O5", ["As2"]),
        ("AsO4", "amcsd:0015985", "Sr(H2AsO4)2", ["As1", "As2"]),
        ("VO4", "amcsd:0000057", "Pucherite", ["V"]),
        ("VO4", "amcsd:0005076", "Vanadinite", ["V"]),
        ("VO4", "amcsd:0005081", "Rossite", []),
        ("VO4", "amcsd:0018488", "Barnesite", []),
        ("VO4", "amcsd:0015800", "Ba3 F8 O4 V2", []),
        ("SO4", "amcsd:0020855", "Anhydrite", ["S"]),
        ("SO4", "amcsd:0020397", "Popovite", ["S"]),
        ("SO4", "amcsd:0021275", "Bolotinaite", []),
        ("SO4", "amcsd:0017496", "Be H8 O8 S", []),
        ("SeO4", "amcsd:0001678", "Carlosruizite", ["Se"]),
        ("SeO4", "amcsd:0014612", "Schmiederite", ["Se2"]),
        ("SeO4", "amcsd:0009638", "UO2SeO3", []),
        ("SeO4", "amcsd:0005881", "Orlandiite", []),
        ("CrO4", "amcsd:0009297", "Crocoite", ["Cr"]),
        ("CrO4", "amcsd:0013762", "As Cr3 Cs2 H O13", ["Cr1", "Cr2", "Cr3"]),
        ("CrO4", "amcsd:0016009", "Cr O4 U", []),
        ("CrO4", "amcsd:0020143", "Bridgmanite", []),
        ("MoO4", "amcsd:0013207", "Powellite", ["Mo"]),
        ("MoO4", "amcsd:0012779", "Deloryite", ["Mo"]),
        ("MoO4", "amcsd:0005765", "Cs4[(UO2)3O(MoO4)2(MoO5)]", ["Mo(1)", "Mo(3)"]),
        ("MoO4", "amcsd:0009999", "Koechlinite", []),
        ("MoO4", "amcsd:0007187", "Schlegelite", ["Mo1"]),
        ("WO4", "amcsd:0013204", "Scheelite", ["W"]),
        ("WO4", "amcsd:0010303", "ZrW2O8", ["W1", "W2"]),
        ("WO4", "amcsd:0009511", "SbTaO4", []),
        ("WO4", "amcsd:0012778", "Pb7W8O(32-x)", []),
        ("WO4", "amcsd:0013790", "N Na3 O3 W", ["W1"]),
    ];


    /// <summary>261217Cl 追加: 橋の数 (Qⁿ) とケイ酸塩の分類の回帰例 (codex2 a4 の linkage/expected.tsv の 102 組。代表例・境界例・ほかの基)。
    /// 列: 基・住所・登録名・Si+Al の網の橋の数の集合・警告・Si+Al の主分類・全成分・Si だけの網の主分類・全成分・橋の数・SiO4 に不一致の Si の席の数。
    /// 期待値は規則による幾何の計算の結果で、鉱物学の正解を個別に認定したものではない (例えば 0018086 Tremolite は Si2 が SiO4 に不一致でソロになる)</summary>
    static readonly (string Group, string Record, string Name, string Q, string Warnings, string Main, string Units, string SiMain, string SiUnits, string SiQ, int UnmatchedSi)[] Linkage =
    [
        ("SiO4", "amcsd:0000171", "Forsterite", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000142", "Pyrope", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000242", "Grossular", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000237", "Zircon", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000733", "Kyanite", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000728", "Andalusite", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0000500", "Titanite", "0", "", "neso", "neso", "neso", "neso", "0", 0), // neso
        ("SiO4", "amcsd:0006696", "Hemimorphite", "1", "", "soro", "soro", "soro", "soro", "1", 0), // soro
        ("SiO4", "amcsd:0000639", "Lawsonite", "1", "", "soro", "soro", "soro", "soro", "1", 0), // soro
        ("SiO4", "amcsd:0004933", "Akermanite", "1", "", "soro", "soro", "soro", "soro", "1", 0), // soro
        ("SiO4", "amcsd:0001316", "Melilite", "1", "minority_network_site", "soro", "soro", "soro", "soro", "1", 0), // soro
        ("SiO4", "amcsd:0000226", "Epidote", "0,1", "", "soro", "neso+soro", "soro", "neso+soro", "0,1", 0), // soro
        ("SiO4", "amcsd:0000184", "Zoisite", "0,1", "", "soro", "neso+soro", "soro", "neso+soro", "0,1", 0), // soro
        ("SiO4", "amcsd:0000185", "Clinozoisite", "0,1", "", "soro", "neso+soro", "soro", "neso+soro", "0,1", 0), // soro
        ("SiO4", "amcsd:0001160", "Thortveitite", "1", "", "soro", "soro", "soro", "soro", "1", 0), // soro
        ("SiO4", "amcsd:0001011", "Beryl", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0001229", "Schorl", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0003949", "Elbaite", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0000045", "Dravite", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0010497", "Benitoite", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0000587", "Dioptase", "2", "", "cyclo", "cyclo", "cyclo", "cyclo", "2", 0), // cyclo
        ("SiO4", "amcsd:0000340", "Diopside", "2", "", "ino", "ino", "ino", "ino", "2", 0), // ino
        ("SiO4", "amcsd:0001201", "Enstatite", "2", "", "ino", "ino", "ino", "ino", "2", 0), // ino
        ("SiO4", "amcsd:0000368", "Tremolite", "2,3", "", "ino", "ino", "ino", "ino", "2,3", 0), // ino
        ("SiO4", "amcsd:0000621", "Wollastonite", "2", "", "ino", "ino", "ino", "ino", "2", 0), // ino
        ("SiO4", "amcsd:0000147", "Jadeite", "2", "", "ino", "ino", "ino", "ino", "2", 0), // ino
        ("SiO4", "amcsd:0002990", "Augite", "2", "", "ino", "ino", "ino", "ino", "2", 0), // ino
        ("SiO4", "amcsd:0010994", "Anthophyllite", "2,3", "", "ino", "ino", "ino", "ino", "2,3", 0), // ino
        ("SiO4", "amcsd:0000854", "Muscovite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0000024", "Phlogopite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0012232", "Kaolinite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0010541", "Talc", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0003192", "Antigorite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0000867", "Lizardite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0000285", "Pyrophyllite", "3", "", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // phyllo
        ("SiO4", "amcsd:0006362", "Quartz", "4", "", "tecto", "tecto", "tecto", "tecto", "4", 0), // tecto
        ("SiO4", "amcsd:0001629", "Cristobalite", "4", "", "tecto", "tecto", "tecto", "tecto", "4", 0), // tecto
        ("SiO4", "amcsd:0000595", "Albite", "4", "", "tecto", "tecto", "ino", "ino", "2,3", 0), // tecto
        ("SiO4", "amcsd:0000166", "Orthoclase", "4", "", "tecto", "tecto", "tecto", "tecto", "4", 0), // tecto
        ("SiO4", "amcsd:0000370", "Anorthite", "4", "", "tecto", "tecto", "neso", "neso", "0", 0), // tecto
        ("SiO4", "amcsd:0010978", "Analcime", "4", "", "tecto", "tecto", "cyclo", "cyclo", "2", 0), // tecto
        ("SiO4", "amcsd:0003407", "Sodalite", "4", "", "tecto", "tecto", "neso", "neso", "0", 0), // tecto
        ("SiO4", "amcsd:0005216", "Microcline", "4", "", "tecto", "tecto", "ino", "ino", "2,3", 0), // tecto
        ("SiO4", "amcsd:0000723", "Sillimanite", "3", "", "ino", "ino", "neso", "neso", "0", 0), // other
        ("SiO4", "amcsd:0000149", "Cordierite", "4", "", "tecto", "tecto", "phyllo", "phyllo", "2,4", 0), // other
        ("SiO4", "amcsd:0000395", "Danburite", "1", "", "soro", "soro", "soro", "soro", "1", 0), // other
        ("SiO4", "amcsd:0006851", "Melilite", "3", "minority_network_site", "phyllo", "phyllo", "soro", "soro", "1", 0), // other
        ("SiO4", "amcsd:0005090", "Gehlenite", "3", "", "phyllo", "phyllo", "soro", "soro", "1", 0), // other
        ("SiO4", "amcsd:0001012", "Beryl", "4", "minority_network_site", "tecto", "tecto", "cyclo", "cyclo", "2", 0), // other
        ("SiO4", "amcsd:0001172", "Beryl", "4", "minority_network_site", "tecto", "tecto", "tecto", "tecto", "4", 0), // other
        ("SiO4", "amcsd:0001162", "Thortveitite", "4", "minority_network_site,shared_polyhedron_edge,oxygen_shared_by_three_or_more_centers,complex_ring", "cyclo", "cyclo", "soro", "soro", "1", 0), // other
        ("SiO4", "amcsd:0000206", "Leucophoenicite", "0,2", "shared_polyhedron_edge,two_center_ring", "cyclo", "neso+cyclo", "cyclo", "neso+cyclo", "0,2", 0), // other
        ("SiO4", "amcsd:0001545", "Ribbeite", "0,2", "shared_polyhedron_edge,two_center_ring", "cyclo", "neso+cyclo", "cyclo", "neso+cyclo", "0,2", 0), // other
        ("SiO4", "amcsd:0003424", "Lu2Si2O7", "0,1,2", "shared_polyhedron_edge,two_center_ring", "cyclo", "neso+soro+cyclo", "cyclo", "neso+soro+cyclo", "0,1,2", 1), // other
        ("SiO4", "amcsd:0012224", "Sitinakite", "4", "shared_polyhedron_edge,two_center_ring", "cyclo", "cyclo", "cyclo", "cyclo", "4", 0), // other
        ("SiO4", "amcsd:0005305", "Staurolite", "4", "minority_network_site,shared_polyhedron_edge,two_center_ring", "cyclo", "cyclo", "neso", "neso", "0", 0), // other
        ("SiO4", "amcsd:0019256", "Muscovite", "3", "partial_bridge_oxygen", "phyllo", "phyllo", "phyllo", "phyllo", "3", 0), // other
        ("SiO4", "amcsd:0013086", "Y0.5Al2.7Si9.3N15.1O0.9", "4", "partial_bridge_oxygen,oxygen_shared_by_three_or_more_centers", "tecto", "tecto", "tecto", "tecto", "4", 0), // other
        ("SiO4", "amcsd:0014528", "Paulingite-Ca", "4", "", "tecto", "tecto", "tecto", "tecto", "4", 0), // other
        ("SiO4", "amcsd:0000148", "Meionite", "4", "", "tecto", "tecto", "tecto", "tecto", "4", 0), // other
        ("SiO4", "amcsd:0018086", "Tremolite", "1", "", "soro", "soro", "soro", "soro", "1", 1), // other
        ("SiO4", "amcsd:0001151", "Osumilite", "3", "complex_ring", "cyclo", "cyclo", "cyclo", "cyclo", "3", 0), // other
        ("SiO4", "amcsd:0004177", "Cancrinite", "0", "", "neso", "neso", "neso", "neso", "0", 0), // other
        ("SiO4", "amcsd:0000706", "Cordierite", "4", "", "tecto", "tecto", "soro", "neso+soro", "0,1", 0), // other
        ("SiO4", "amcsd:0000371", "Anorthite", "3,4", "", "tecto", "tecto", "neso", "neso", "0", 0), // other
        ("PO4", "amcsd:0001698", "Monazite-(Ce)", "0", "", null, null, null, null, null, 0),
        ("PO4", "amcsd:0001137", "Canaphite", "1", "", null, null, null, null, null, 0),
        ("PO4", "amcsd:0009968", "Zn(PO3)2", "2", "", null, null, null, null, null, 0),
        ("PO4", "amcsd:0009549", "Sr3(P3O9)2(H2O)", "2", "", null, null, null, null, null, 0),
        ("CrO4", "amcsd:0009297", "Crocoite", "0", "", null, null, null, null, null, 0),
        ("CrO4", "amcsd:0007160", "Rb2Cu(Cr2O7)2*2H2O", "1", "", null, null, null, null, null, 0),
        ("CrO4", "amcsd:0009646", "Ag2 Cr2 O7", "1", "", null, null, null, null, null, 0),
        ("SO4", "amcsd:0020855", "Anhydrite", "0", "", null, null, null, null, null, 0),
        ("SO4", "amcsd:0009666", "Sb2(S2O7)3", "1", "", null, null, null, null, null, 0),
        ("SO4", "amcsd:0009304", "S3O9", "2", "", null, null, null, null, null, 0),
        ("BO3", "amcsd:0009809", "Sassolite", "0", "", null, null, null, null, null, 0),
        ("BO3", "amcsd:0000321", "Tincalconite", "2", "complex_ring", null, null, null, null, null, 0),
        ("BO3", "amcsd:0000299", "Kernite", "2", "", null, null, null, null, null, 0),
        ("BO4", "amcsd:0000097", "Cahnite", "0", "", null, null, null, null, null, 0),
        ("BO4", "amcsd:0000395", "Danburite", "1", "", null, null, null, null, null, 0),
        ("BO4", "amcsd:0000321", "Tincalconite", "3", "complex_ring", null, null, null, null, null, 0),
        ("BO4", "amcsd:0000299", "Kernite", "4", "", null, null, null, null, null, 0),
        ("VO4", "amcsd:0000057", "Pucherite", "0", "", null, null, null, null, null, 0),
        ("VO4", "amcsd:0006001", "Cu2V2O7", "1", "", null, null, null, null, null, 0),
        ("VO4", "amcsd:0002672", "Ronneburgite", "2", "", null, null, null, null, null, 0),
        ("VO4", "amcsd:0010089", "CuV2O6(H2O)2", "2", "", null, null, null, null, null, 0),
        ("AsO4", "amcsd:0000097", "Cahnite", "0", "", null, null, null, null, null, 0),
        ("AsO4", "amcsd:0010354", "Cd2As2O7", "1", "", null, null, null, null, null, 0),
        ("AsO4", "amcsd:0010148", "Na3H2As3O10", "1,2", "", null, null, null, null, null, 0),
        ("GeO4", "amcsd:0002468", "Ca3Mn2Ge3O12", "0", "", null, null, null, null, null, 0),
        ("GeO4", "amcsd:0000976", "MgGeO3", "2", "", null, null, null, null, null, 0),
        ("GeO4", "amcsd:0009284", "Pertoldite", "4", "", null, null, null, null, null, 0),
        ("MoO4", "amcsd:0013207", "Powellite", "0", "", null, null, null, null, null, 0),
        ("MoO4", "amcsd:0012599", "FeVMoO7", "1", "minority_network_site", null, null, null, null, null, 0),
        ("MoO4", "amcsd:0012591", "Cs8.35 H2 Mo13 O63 P10", "3", "shared_polyhedron_edge,two_center_ring", null, null, null, null, null, 0),
        ("WO4", "amcsd:0010303", "ZrW2O8", "0", "", null, null, null, null, null, 0),
        ("WO4", "amcsd:0013204", "Scheelite", "0", "", null, null, null, null, null, 0),
        ("SeO4", "amcsd:0014612", "Schmiederite", "0", "", null, null, null, null, null, 0),
        ("NO3", "amcsd:0009444", "Nitratine", "0", "", null, null, null, null, null, 0),
        ("CO3", "amcsd:0014447", "Pyroaurite", "0", "minority_network_site", null, null, null, null, null, 0),
        ("CO3", "amcsd:0012351", "Quintinite", "3", "shared_polyhedron_edge,two_center_ring", null, null, null, null, null, 0),
        ("CO3", "amcsd:0021448", "Alicewilsonite-(YLa)", "0,1", "", null, null, null, null, null, 0),
    ];

    /// <summary>261217Cl 追加: ケイ酸塩の主分類ごとのレコード数 / 登録名数 (a4 §2、tables.md)</summary>
    static readonly (string Network, string Class, int Records, int Names)[] ClassCounts =
    [
        // 261225Cl 変更前: Si+Al の ino 1473, 359・tecto 1157, 240
        // 261225Cl 変更前: Si+Al の soro 739, 282・cyclo 519, 206・tecto 1159, 240、Si の soro 836, 305・cyclo 601, 222・tecto 782, 174 (理由は Counts と同じ)
        // 261227Cl 変更前: neso は Si+Al 1457・Si 1677 (0014857 Hydroxylellestadite が加わった)
        ("Si+Al", "neso", 1458, 325), ("Si+Al", "soro", 738, 281), ("Si+Al", "cyclo", 520, 206), ("Si+Al", "ino", 1472, 359), ("Si+Al", "phyllo", 766, 240), ("Si+Al", "tecto", 1163, 243),
        // 261225Cl 変更前: Si の neso 1679, 391・soro 834, 305・ino 1464, 358
        ("Si", "neso", 1678, 390), ("Si", "soro", 835, 304), ("Si", "cyclo", 602, 222), ("Si", "ino", 1465, 359), ("Si", "phyllo", 751, 230), ("Si", "tecto", 786, 177),
    ];

    /// <summary>261217Cl 追加: linkage の isolated / linked のレコード数と登録名数 (a4 §5、tables.md。両方に一致する記録がある)</summary>
    static readonly (string Group, string Network, int IsolatedRecords, int IsolatedNames, int LinkedRecords, int LinkedNames)[] LinkageCounts =
    [
        // 261225Cl 変更前: SiO4 の linked は Si+Al 4654, 1297、Si 4432, 1249
        // 261225Cl 変更前: SiO4 は Si+Al 1705, 409, 4655, 1298、Si 1977, 483, 4435, 1250、SO4 835, 493, …、CO3 819, 300, …、BO4 …, 230, 140 (理由は Counts と同じ)
        // 261227Cl 変更前: isolated の記録の数は SiO4 1704・1976、SO4 836、PO4 1289、CO3 820、AsO4 533 (理由は Counts と同じ)
        ("SiO4", "Si+Al", 1705, 408, 4659, 1300), ("SiO4", "Si", 1977, 482, 4439, 1252), ("SO4", null, 838, 493, 11, 10), ("PO4", null, 1292, 858, 299, 274),
        ("CO3", null, 821, 301, 7, 7), ("BO3", null, 371, 116, 122, 90), ("AsO4", null, 534, 413, 14, 11), ("BO4", null, 107, 57, 231, 141),
        ("GeO4", null, 70, 54, 94, 55), ("CrO4", null, 68, 58, 19, 17), ("VO4", null, 168, 123, 39, 27), ("NO3", null, 55, 36, 0, 0),
        ("MoO4", null, 60, 47, 2, 2), ("WO4", null, 21, 10, 0, 0), ("SeO4", null, 18, 18, 0, 0),
    ];

    static void AssertSurveyedDatabase()
    {
        var db = Path.Combine(Path.GetDirectoryName(McpServerProcess.ExePath)!, "AMCSD.cdb4");
        var sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(db)));
        Assert.True(sha == SurveyedDatabaseSha256, $"AMCSD.cdb4 changed (SHA-256 {sha}); recount the groups with .project-guidance/reports/codex2_261217_mcp_search/groups and linkage, and update this test.");
    }

    [Fact]
    public void NamedGroupsMatchTheSurvey()
    {
        // var db = Path.Combine(Path.GetDirectoryName(McpServerProcess.ExePath)!, "AMCSD.cdb4"); // 261217Cl 変更前 (AssertSurveyedDatabase へ)
        // var sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(db)));
        // Assert.True(sha == SurveyedDatabaseSha256, $"AMCSD.cdb4 changed (SHA-256 {sha}); recount the groups with .project-guidance/reports/codex2_261217_mcp_search/groups and update this test.");
        AssertSurveyedDatabase();

        using var s = new McpServerProcess();
        s.Initialize();
        var failures = new List<string>();
        foreach (var (group, records, names) in Counts)
        {
            var r = s.CallOk("search_crystals", new JsonObject { ["group"] = group, ["limit"] = 0 }, 600);
            if ((int)r["total_records"]! != records || (int)r["distinct_names"]! != names)
                failures.Add($"{group}: {r["total_records"]} records / {r["distinct_names"]} names, expected {records} / {names}");
            Assert.Empty(r["items"]!.AsArray());
            Assert.Null(r["unassessed_records"]);
        }
        foreach (var (group, record, name, sites) in Cases)
        {
            var r = s.CallOk("search_crystals", new JsonObject { ["group"] = group, ["name_contains"] = name, ["limit"] = 500 });
            var hit = r["items"]!.AsArray().FirstOrDefault(i => (string)i!["record"] == record);
            if (hit == null) // 一致しない例は、名前の検索で記録そのものが見つかることを確かめる (名前の誤りで素通りしないように)
                Assert.Contains(s.CallOk("search_crystals", new JsonObject { ["name_contains"] = name, ["limit"] = 500 })["items"]!.AsArray(), i => (string)i!["record"] == record);
            var got = hit == null ? [] : hit["matched_site_labels"]!.AsArray().Select(l => (string)l!).ToArray();
            if (!got.SequenceEqual(sites))
                failures.Add($"{group} {record} {name}: sites [{string.Join(",", got)}], expected [{string.Join(",", sites)}]");
            if (hit != null) Assert.Equal(sites.Length, (int)hit["matched_sites"]!);
        }
        Assert.True(failures.Count == 0, string.Join("\n", failures));
        Assert.Equal(0, s.CloseAndWait());
    }

    /// <summary>261217Cl 追加: 橋の数・警告・ケイ酸塩の分類 (Si+Al と Si の網) と、分類・linkage の件数が codex2 の検証 (a4) と一致する</summary>
    [Fact]
    public void LinkageAndSilicateClassesMatchTheSurvey()
    {
        AssertSurveyedDatabase();
        using var s = new McpServerProcess();
        s.Initialize();
        var failures = new List<string>();
        static string join(JsonNode a) => a == null ? "" : string.Join(",", a.AsArray().Select(x => x!.ToString()));
        static string cls(string c) => c == null ? null : c[..c.IndexOf("silicate", StringComparison.Ordinal)];
        static string units(JsonNode a) => a == null ? null : string.Join("+", a.AsArray().Select(x => cls((string)x!)));
        foreach (var (network, c, records, names) in ClassCounts)
        {
            var r = s.CallOk("search_crystals", new JsonObject { ["silicate_class"] = c + "silicate", ["network"] = network, ["limit"] = 0 }, 600);
            if ((int)r["total_records"]! != records || (int)r["distinct_names"]! != names)
                failures.Add($"{network} {c}: {r["total_records"]} / {r["distinct_names"]}, expected {records} / {names}");
        }
        foreach (var (group, network, ir, iname, lr, lname) in LinkageCounts)
            foreach (var (linkage, records, names) in new[] { ("isolated", ir, iname), ("linked", lr, lname) })
            {
                var a = new JsonObject { ["group"] = group, ["linkage"] = linkage, ["limit"] = 0 };
                if (network != null) a["network"] = network;
                var r = s.CallOk("search_crystals", a, 600);
                if ((int)r["total_records"]! != records || (int)r["distinct_names"]! != names)
                    failures.Add($"{group} {network} {linkage}: {r["total_records"]} / {r["distinct_names"]}, expected {records} / {names}");
            }
        foreach (var (group, record, name, q, warnings, main, all, siMain, siAll, siQ, unmatched) in Linkage)
        {
            JsonNode find(string network)
            {
                var a = new JsonObject { ["group"] = group, ["name_contains"] = name, ["limit"] = 500 };
                if (network != null) a["network"] = network;
                return s.CallOk("search_crystals", a)["items"]!.AsArray().FirstOrDefault(i => (string)i!["record"] == record);
            }
            var hit = find(group == "SiO4" ? "Si+Al" : null);
            if (hit == null) { failures.Add($"{group} {record} {name}: not found"); continue; }
            var got = $"{join(hit["bridge_counts"])} [{join(hit["network_warnings"])}]";
            if (group == "SiO4") got += $" {cls((string)hit["silicate_class"])} {units(hit["silicate_units"])} {(int?)hit["unmatched_si_sites"] ?? 0}";
            var want = $"{q} [{warnings}]" + (group == "SiO4" ? $" {main} {all} {unmatched}" : "");
            if (got != want) failures.Add($"{group} Si+Al {record} {name}: {got}, expected {want}");
            if (group != "SiO4") continue;
            var si = find("Si");
            var gotSi = si == null ? "none" : $"{cls((string)si["silicate_class"])} {units(si["silicate_units"])} {join(si["bridge_counts"])}";
            if (gotSi != $"{siMain} {siAll} {siQ}") failures.Add($"{group} Si {record} {name}: {gotSi}, expected {siMain} {siAll} {siQ}");
        }
        Assert.True(failures.Count == 0, string.Join("\n", failures));

        // 出力と注記: 網の名前、Strunz との差、席ごとの条件、警告の説明
        var tecto = s.CallOk("search_crystals", new JsonObject { ["silicate_class"] = "tectosilicate", ["limit"] = 1 });
        Assert.Equal("SiO4", (string)tecto["group"]!["name"]);
        Assert.Equal("Si+Al", (string)tecto["group"]!["network"]);
        string note(JsonObject r, string code) => (string)r["notes"]!.AsArray().FirstOrDefault(n => (string)n!["code"] == code)?["message"];
        Assert.Contains("Strunz", note(tecto, "SILICATE_CLASS"));
        Assert.Contains("A record containing both types of sites matches both filters.", note(tecto, "GROUP_LINKAGE"));
        var item = tecto["items"]!.AsArray()[0]!;
        Assert.NotNull(item["bridge_counts"]);
        Assert.NotNull(item["linked_sites"]);
        // 警告の説明は、条件に合った記録に現れた警告だけ (Sitinakite 0012224 は 2 点の閉路)
        var sit = s.CallOk("search_crystals", new JsonObject { ["group"] = "SiO4", ["name_contains"] = "sitinakite", ["limit"] = 500 });
        var seen = sit["items"]!.AsArray().SelectMany(i => i!["network_warnings"]?.AsArray().Select(w => (string)w!) ?? []).ToHashSet();
        Assert.Contains("two_center_ring", seen);
        foreach (var w in new[] { "minority_network_site", "partial_bridge_oxygen", "shared_polyhedron_edge", "oxygen_shared_by_three_or_more_centers", "two_center_ring", "complex_ring" })
            Assert.Equal(seen.Contains(w), note(sit, "NETWORK_WARNINGS").Contains(w + " = "));

        // silicate_class・network は SiO4 を含意するので、linkage と一緒に group を省いてよい (codex2 a5 §1)
        Assert.Equal(233, (int)s.CallOk("search_crystals", new JsonObject { ["silicate_class"] = "sorosilicate", ["linkage"] = "isolated", ["limit"] = 0 })["total_records"]!);
        Assert.Equal(4439, (int)s.CallOk("search_crystals", new JsonObject { ["network"] = "Si", ["linkage"] = "linked", ["limit"] = 0 })["total_records"]!); // 261225Cl 変更前: 4432 → 4435 (温度因子の直し) → 4439 (特殊位置の直し)

        // 席の数と橋の数の集合 (Epidote 0000226: Si1 は孤立、Si2・Si3 は Si2O7)。bridge_counts は集合で、ラベルと並ばない
        var ep = s.CallOk("search_crystals", new JsonObject { ["group"] = "SiO4", ["name_contains"] = "epidote", ["limit"] = 500 })["items"]!.AsArray().First(i => (string)i!["record"] == "amcsd:0000226")!;
        Assert.Equal((3, "0,1", 1, 2), ((int)ep["matched_sites"]!, join(ep["bridge_counts"]), (int)ep["isolated_sites"]!, (int)ep["linked_sites"]!));

        // 連結した席だけが部分占有 (Alicewilsonite-(YLa) 0021448: 連結した C6A・C6B は占有率 0.5)
        var aw = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["linkage"] = "linked", ["limit"] = 500 })["items"]!.AsArray().First(i => (string)i!["record"] == "amcsd:0021448")!;
        Assert.Equal((2, 4), ((int)aw["partially_occupied_linked_sites"]!, (int)aw["partially_occupied_matched_sites"]!));
        Assert.Equal(0, s.CloseAndWait());
    }

    /// <summary>261217Cl 追加: 文献・年・元素の数・格子定数・密度・d 値・名前ごとに 1 件</summary>
    [Fact]
    public void CellDensityDSpacingAndNameFilters()
    {
        AssertSurveyedDatabase();
        using var s = new McpServerProcess();
        s.Initialize();
        JsonObject search(JsonObject a) => s.CallOk("search_crystals", a, 600);
        static string[] names(JsonObject r) => [.. r["items"]!.AsArray().Select(i => (string)i!["name"]!)];

        // 格子定数 (登録の設定のまま): 石英の a・c で 16 件、すべて石英。各項目に格子定数・体積・密度
        var q = search(new JsonObject { ["cell"] = new JsonObject { ["a"] = 4.913, ["c"] = 5.405 }, ["crystal_system"] = "trigonal", ["limit"] = 500 });
        Assert.Equal(16, (int)q["total_records"]!);
        Assert.All(names(q), n => Assert.Equal("Quartz", n));
        var q0 = q["items"]!.AsArray()[0]!;
        Assert.InRange((double)q0["cell"]!["volume"]!, 112, 114);
        Assert.InRange((double)q0["density_g_cm3"]!, 2.6, 2.7);
        Assert.Contains(q["notes"]!.AsArray(), n => (string)n!["code"] == "CELL_SETTING");

        // 軸の順を問わない: 苦土カンラン石 (Pbnm・Pnma の両方の設定がある) は順を問うと減る
        var fo = new JsonObject { ["a"] = 10.2, ["b"] = 5.98, ["c"] = 4.76 };
        var ordered = (int)search(new JsonObject { ["cell"] = fo.DeepClone(), ["name_contains"] = "forsterite", ["limit"] = 0 })["total_records"]!;
        var anyOrder = fo.DeepClone().AsObject();
        anyOrder["any_axis_order"] = true;
        var unordered = (int)search(new JsonObject { ["cell"] = anyOrder, ["name_contains"] = "forsterite", ["limit"] = 0 })["total_records"]!;
        Assert.True(unordered > ordered && unordered > 50, $"forsterite: {ordered} in the given order, {unordered} in any order");
        Assert.Equal(141, (int)search(new JsonObject { ["cell"] = new JsonObject { ["volume"] = 290 }, ["name_contains"] = "forsterite", ["limit"] = 0 })["total_records"]!);

        // 261218Cl 追加 (codex2 の指摘): 三斜晶で、補角は軸の反転の組 (反転した軸を挟む 2 つの角) でだけ当たる。
        // 曹長石の 1 件の格子定数から、(1) そのまま、(2) 軸を b, c, a に並べ替えて新しい a を反転 (β, 180−γ, 180−α)、(3) α だけ補角 (体積の違う別の格子) を作る
        var albite = search(new JsonObject { ["name_contains"] = "albite", ["crystal_system"] = "triclinic", ["limit"] = 500 })["items"]!.AsArray()
            .Select(i => i!.AsObject()).First(i => new[] { "alpha", "beta", "gamma" }.All(k => Math.Abs((double)i["cell"]![k]! - 90) > 3));
        var (ra, rb, rc) = ((double)albite["cell"]!["a"]!, (double)albite["cell"]!["b"]!, (double)albite["cell"]!["c"]!);
        var (ral, rbe, rga) = ((double)albite["cell"]!["alpha"]!, (double)albite["cell"]!["beta"]!, (double)albite["cell"]!["gamma"]!);
        bool hit(double a, double b, double c, double al, double be, double ga) =>
            search(new JsonObject
            {
                ["cell"] = new JsonObject { ["a"] = a, ["b"] = b, ["c"] = c, ["alpha"] = al, ["beta"] = be, ["gamma"] = ga, ["length_tolerance_percent"] = 0.2, ["angle_tolerance_deg"] = 0.2, ["any_axis_order"] = true },
                ["name_contains"] = "albite", ["limit"] = 500,
            })["items"]!.AsArray().Any(i => (string)i!["record"] == (string)albite["record"]);
        Assert.True(hit(ra, rb, rc, ral, rbe, rga), $"{albite["record"]}: as stored");
        Assert.True(hit(rb, rc, ra, rbe, 180 - rga, 180 - ral), $"{albite["record"]}: permuted and one axis reversed");
        Assert.False(hit(ra, rb, rc, 180 - ral, rbe, rga), $"{albite["record"]}: only alpha replaced by its supplement is another lattice");

        // d 値: 石英と方解石の強い 3 本で、その鉱物が 1 位 (ずれの小さい順)
        var dq = search(new JsonObject { ["d_spacings_angstrom"] = new JsonArray(4.257, 3.343, 1.818), ["limit"] = 5 });
        Assert.Equal("Quartz", names(dq)[0]);
        Assert.Equal(3, dq["items"]!.AsArray()[0]!["matched_lines_angstrom"]!.AsArray().Count);
        Assert.Equal("Calcite", names(search(new JsonObject { ["d_spacings_angstrom"] = new JsonArray(3.035, 2.095, 1.913), ["elements_all"] = new JsonArray("Ca"), ["limit"] = 5 }))[0]);
        // 保存してあるすべての線と比べると候補は増えるが、石英は 1 位のまま
        var dl = search(new JsonObject { ["d_spacings_angstrom"] = new JsonArray(4.257, 3.343, 1.818), ["d_lines"] = "listed", ["limit"] = 5 });
        Assert.True((int)dl["total_records"]! > (int)dq["total_records"]!);
        Assert.Equal("Quartz", names(dl)[0]);

        // 名前ごとに 1 件: CO3 の 304 名、数の和は 825 件 (261225Cl 変更前: 303 名・823 件、261227Cl 変更前: 824 件)
        var one = search(new JsonObject { ["group"] = "CO3", ["one_per_name"] = true, ["limit"] = 500 });
        Assert.Equal(304, (int)one["returned"]!);
        Assert.Equal(825, one["items"]!.AsArray().Sum(i => (int)i!["records_with_this_name"]!));
        Assert.Equal(304, names(one).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        // 元素の数・文献・年・密度
        var oxides = search(new JsonObject { ["elements_all"] = new JsonArray("O"), ["element_count_min"] = 2, ["element_count_max"] = 2, ["limit"] = 0 });
        Assert.Equal((1178, 250), ((int)oxides["total_records"]!, (int)oxides["distinct_names"]!));
        Assert.Equal(84, (int)search(new JsonObject { ["reference_contains"] = "hazen", ["year_min"] = 1975, ["year_max"] = 1980, ["limit"] = 0 })["total_records"]!);
        var dense = search(new JsonObject { ["name_contains"] = "quartz", ["density_min"] = 2.6, ["density_max"] = 2.7, ["limit"] = 500 });
        Assert.All(dense["items"]!.AsArray(), i => Assert.InRange((double)i!["density_g_cm3"]!, 2.6, 2.7));

        foreach (var bad in new[]
        {
            new JsonObject { ["d_lines"] = "listed" },
            new JsonObject { ["d_spacings_angstrom"] = new JsonArray(0.1) },
            new JsonObject { ["cell"] = new JsonObject() },
            new JsonObject { ["cell"] = new JsonObject { ["alpha"] = 180 } },
            new JsonObject { ["cell"] = new JsonObject { ["a"] = 5, ["d"] = 3 } },
            new JsonObject { ["year_min"] = 2000, ["year_max"] = 1990 },
            new JsonObject { ["reference_contains"] = "  " },
            new JsonObject { ["one_per_name"] = "yes" },
        })
            Assert.True(s.Call("search_crystals", bad)["isError"]!.GetValue<bool>(), bad.ToJsonString());
        Assert.Equal(0, s.CloseAndWait());
    }

    /// <summary>BO3 と BO4 は同じ B の席を取り合わない (4 本目が 1.80〜2.20 Å の席は保留)</summary>
    [Fact]
    public void BoronSitesAreNeverBothTriangleAndTetrahedron()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        (HashSet<string> Set, int Count) sites(string group)
        {
            var set = new HashSet<string>();
            var count = 0;
            for (int offset = 0; ; offset += 500)
            {
                var items = s.CallOk("search_crystals", new JsonObject { ["group"] = group, ["limit"] = 500, ["offset"] = offset }, 600)["items"]!.AsArray();
                foreach (var i in items)
                {
                    count += (int)i!["matched_sites"]!; // 同じ記録に同じラベルの席があるので、席の数は集合でなく和で数える
                    foreach (var l in i!["matched_site_labels"]!.AsArray())
                        set.Add((string)i["record"] + "/" + (string)l!);
                }
                if (items.Count < 500) return (set, count);
            }
        }
        var tri = sites("BO3");
        var tet = sites("BO4");
        // 規則そのものも: BO3 の 4 本目の下限 (next_min) が BO4 の上限 (max) 以上なら、同じ席が両方に一致しない
        var g3 = s.CallOk("search_crystals", new JsonObject { ["group"] = "BO3", ["limit"] = 0 })["group"]!;
        var g4 = s.CallOk("search_crystals", new JsonObject { ["group"] = "BO4", ["limit"] = 0 })["group"]!;
        Assert.True((double)g3["next_min_distance_angstrom"]! >= (double)g4["max_distance_angstrom"]!);
        Assert.Equal(779, tri.Count); // a2.md §3.1: 一致した独立席の数
        // Assert.Equal(612, tet.Count); // 261225Cl 変更前: Hundholmenite-(Y) 0018904 の B の席が加わった (O を二重に数えなくなった)
        Assert.Equal(613, tet.Count);
        Assert.Empty(tri.Set.Intersect(tet.Set));
    }

    [Fact]
    public void FiltersCountsAndErrors()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        Assert.Contains("search_crystals", s.Request("tools/list")["tools"]!.AsArray().Select(t => (string)t!["name"]));

        // 件数だけ (limit 0): 注記は必ず「レコードであって鉱物種の数ではない」
        var all = s.CallOk("search_crystals", new JsonObject { ["limit"] = 0 });
        var total = (int)all["database_records"]!;
        Assert.True(total > 20000);
        Assert.Equal(total, (int)all["total_records"]!);
        Assert.Contains(all["notes"]!.AsArray(), n => (string)n!["code"] == "RECORDS_NOT_SPECIES");

        // 元素の条件は化学式で。all と only に同じ集合 = その元素の組そのもの
        var cco = s.CallOk("search_crystals", new JsonObject { ["elements_all"] = new JsonArray("Ca", "C", "O"), ["elements_only"] = new JsonArray("ca", "C", "O"), ["limit"] = 500 });
        var names = cco["items"]!.AsArray().Select(i => (string)i!["name"]).Distinct().ToList();
        Assert.Contains("Calcite", names);
        Assert.Contains("Aragonite", names);
        Assert.All(cco["items"]!.AsArray(), i => Assert.DoesNotContain("Mg", (string)i!["formula"]));
        Assert.Contains(cco["notes"]!.AsArray(), n => (string)n!["code"] == "ELEMENTS_FROM_FORMULA");

        // 末尾に倍率の書かれた化学式 (Dolomite 0003611 "Ca Mg C2 O6  *9/3") も元素の条件で落ちない
        var dol = s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "dolomite", ["elements_all"] = new JsonArray("Ca", "Mg", "C"), ["elements_none"] = new JsonArray("Fe"), ["limit"] = 500 });
        Assert.Contains(dol["items"]!.AsArray(), i => (string)i!["record"] == "amcsd:0003611");

        // 名前つきの基の表は、先に名前で絞った検索で作っても全件の表になる (未調査を不一致として覚えない)
        Assert.Equal(52, (int)s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["name_contains"] = "calcite", ["limit"] = 0 })["total_records"]!);
        Assert.Equal(825, (int)s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["limit"] = 0 })["total_records"]!); // 261227Cl 変更前: 824

        // 頁送り: offset と limit で全件を重ならずにたどれる
        var p1 = s.CallOk("search_crystals", new JsonObject { ["group"] = "NO3", ["limit"] = 30 })["items"]!.AsArray().Select(i => (string)i!["record"]).ToList();
        var p2 = s.CallOk("search_crystals", new JsonObject { ["group"] = "NO3", ["limit"] = 30, ["offset"] = 30 })["items"]!.AsArray().Select(i => (string)i!["record"]).ToList();
        Assert.Equal(30, p1.Count);
        Assert.Equal(25, p2.Count);
        Assert.Empty(p1.Intersect(p2));

        // 空間群・晶系・温度の範囲 (値の無い記録は除いて注記)
        var sg = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["space_group"] = 167, ["crystal_system"] = "trigonal", ["limit"] = 500 });
        Assert.NotEmpty(sg["items"]!.AsArray());
        Assert.All(sg["items"]!.AsArray(), i => Assert.Equal(167, (int)i!["space_group"]!));
        var cold = s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "calcite", ["temperature_k_max"] = 300, ["limit"] = 500 });
        var coldRecords = cold["items"]!.AsArray().Select(i => (string)i!["record"]).ToList();
        Assert.Contains("amcsd:0000984", coldRecords); // 24 °C
        Assert.DoesNotContain("amcsd:0000985", coldRecords); // 200 °C
        Assert.All(cold["items"]!.AsArray(), i => Assert.True((double)i!["temperature_k"]! <= 300));
        Assert.Contains(cold["notes"]!.AsArray(), n => (string)n!["code"] == "TEMPERATURE_UNKNOWN");

        // 除いた数は、基に合った記録の中で数える (CO3 の 825 件のうち、温度の無いもの 653・圧力の無いもの 658・モデル 0。261225Cl 変更前: 823・651・656。加わった Asgruvanite-(Ce) 0021809 には温度・圧力の記載が無い。261227Cl 変更前: 824・652・657。加わった Bonshtedtite 0018485 にも記載が無い)
        string note(JsonObject r, string code) => (string)r["notes"]!.AsArray().FirstOrDefault(n => (string)n!["code"] == code)?["message"];
        var t = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["temperature_k_max"] = 10000, ["limit"] = 0 });
        Assert.Equal(172, (int)t["total_records"]!);
        Assert.StartsWith("653 ", note(t, "TEMPERATURE_UNKNOWN"));
        var pr = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["pressure_gpa_max"] = 10000, ["limit"] = 0 });
        Assert.Equal(167, (int)pr["total_records"]!);
        Assert.StartsWith("658 ", note(pr, "PRESSURE_UNKNOWN"));
        var mo = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["exclude_models"] = true, ["limit"] = 0 });
        Assert.Equal(825, (int)mo["total_records"]!);
        Assert.Null(note(mo, "MODELS_EXCLUDED"));
        // 温度と圧力を一緒に: 圧力の段の除外は温度の段を通った記録の中で数える (825 → 温度不明 653 → 圧力不明 148 → 24。261217Cl 追加)
        var tp = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["temperature_k_min"] = 0, ["pressure_gpa_min"] = 0, ["limit"] = 0 });
        Assert.Equal(24, (int)tp["total_records"]!);
        Assert.StartsWith("653 ", note(tp, "TEMPERATURE_UNKNOWN"));
        Assert.StartsWith("148 ", note(tp, "PRESSURE_UNKNOWN"));

        // 圧力の換算 (17 kbar = 1.7 GPa ちょうど) と、上限だけの記載 (Calaverite "P = <0.5 GPa") は値の無い記録と同じ扱い
        var per = s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "periclase", ["pressure_gpa_min"] = 1.7, ["pressure_gpa_max"] = 1.7, ["limit"] = 500 });
        Assert.Contains(per["items"]!.AsArray(), i => (string)i!["record"] == "amcsd:0000514");
        var cal = s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "calaverite", ["pressure_gpa_min"] = 0.5, ["pressure_gpa_max"] = 0.5, ["limit"] = 500 });
        Assert.DoesNotContain(cal["items"]!.AsArray(), i => (string)i!["record"] == "amcsd:0009861");
        var cal2 = s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "calaverite", ["limit"] = 500 });
        Assert.True((bool)cal2["items"]!.AsArray().First(i => (string)i!["record"] == "amcsd:0009861")!["pressure_is_upper_bound"]!);

        // 化学式で係数 0 の元素は含まない (Katoite の "Si0")
        Assert.Equal(2, (int)s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "katoite", ["elements_all"] = new JsonArray("Si"), ["limit"] = 0 })["total_records"]!);
        Assert.Equal(31, (int)s.CallOk("search_crystals", new JsonObject { ["name_contains"] = "katoite", ["elements_none"] = new JsonArray("Si"), ["limit"] = 0 })["total_records"]!);

        // 部分占有の席の数 (Harkerite 0000564: C1 は全占有、C3 は部分占有)
        var hk = s.CallOk("search_crystals", new JsonObject { ["group"] = "CO3", ["name_contains"] = "harkerite", ["limit"] = 500 })["items"]!.AsArray().First(i => (string)i!["record"] == "amcsd:0000564")!;
        Assert.Equal(2, (int)hk["matched_sites"]!);
        Assert.Equal(1, (int)hk["partially_occupied_matched_sites"]!);

        // 自由な指定: 角度と下限の無い C の 3 配位は、名前つきの CO3 より多い (プロパン水和物・セピオライトが入る)
        var free = s.CallOk("search_crystals", new JsonObject { ["group"] = new JsonObject { ["center"] = "C", ["count"] = 3, ["max_distance_angstrom"] = 1.45 }, ["limit"] = 0 });
        // Assert.Equal(831, (int)free["total_records"]!); // 261225Cl 変更前 (Asgruvanite-(Ce) が加わった)
        // Assert.Equal(832, (int)free["total_records"]!); // 261227Cl 変更前 (Bonshtedtite が加わった)
        Assert.Equal(833, (int)free["total_records"]!);
        Assert.Null(free["group"]!["name"]);

        // 誤り
        foreach (var bad in new[]
        {
            new JsonObject { ["group"] = "XO9" },
            new JsonObject { ["elements_all"] = new JsonArray("Xx") },
            new JsonObject { ["elements_all"] = new JsonArray([.. Enumerable.Range(0, 31).Select(_ => (JsonNode)"C")]) },
            new JsonObject { ["elements_only"] = new JsonArray([.. Enumerable.Range(0, 104).Select(_ => (JsonNode)"C")]) },
            new JsonObject { ["elements_any"] = new JsonArray("   Ca ") },
            new JsonObject { ["name_contains"] = "   " },
            new JsonObject { ["linkage"] = "isolated" },
            new JsonObject { ["group"] = "PO4", ["silicate_class"] = "tectosilicate" },
            new JsonObject { ["group"] = "PO4", ["network"] = "Si" }, // 261217Cl 追加: network は SiO4 だけ
            new JsonObject { ["network"] = "Al" },
            new JsonObject { ["group"] = new JsonObject { ["center"] = "C", ["count"] = 3, ["max_distance_angstrom"] = 1.45 }, ["linkage"] = "linked" }, // 261217Cl 追加: linkage は名前つきの基だけ
            new JsonObject { ["group"] = new JsonObject { ["center"] = "C", ["count"] = 3, ["max_distance_angstrom"] = 9 } },
            new JsonObject { ["group"] = new JsonObject { ["center"] = "C", ["count"] = 3, ["max_distance_angstrom"] = 1.4, ["angle"] = 90 } },
            new JsonObject { ["limit"] = 501 },
            new JsonObject { ["temperature_k_min"] = 300, ["temperature_k_max"] = 200 },
        })
        {
            var r = s.Call("search_crystals", bad);
            Assert.True(r["isError"]!.GetValue<bool>(), bad.ToJsonString());
        }
        Assert.Equal(0, s.CloseAndWait());
    }
}
