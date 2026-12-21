#nullable enable
using System.Linq;
using Crystallography;
using ReciPro.MDSimulation.Presentation;
using Crystallography.MD.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261219Cl 追加 (A4、設計書 §8.18、codex2 I74-D D503・D510・I74-P P403・I81-D D574・D578): 核の「T の結晶」の記述を ReciPro の Crystal に詰め替える
/// (毎回新しい Crystal・Atoms・Dsf。値と文は核が決め、ここは単位 (Å → nm、Å² → nm²) と型だけ)。
/// U 型 (OriginalType = U)。等方の席は UseIso = true・Iso = U/100、SE は単元素の FCC だけ Iso_err に。L1₂ の 3c は UseIso = false で U11 = U∥・U22 = U33 = U⊥・非対角 0
/// (代表の席 (0,½,½) の一意の軸は x。Crystal の構築で席の対称に合わせ直す)。色と半径は VESTA の既定</summary>
internal static class TemperatureCrystalConverter
{
    public static Crystal ToCrystal(TemperatureCrystal t)
    {
        var a = t.LatticeConstantNm;
        var err = t.LatticeConstantErrorNm;
        var cell = (a, a, a, Math.PI / 2, Math.PI / 2, Math.PI / 2);
        var series = SymmetryStatic.GetSeriesNumber(t.SpaceGroupNumber, 1);
        var atoms = t.Sites.SelectMany(s => s.Atoms.Select(x =>
        {
            var z = AtomStatic.AtomicNumber(x.Symbol);
            if (z <= 0) throw new ArgumentException($"Unknown element symbol {x.Symbol}.", nameof(t));
            var dsf = x.Anisotropic
                ? new DiffuseScatteringFactor(DiffuseScatteringFactor.Type.U, false, x.UIsoA2 / 100, 0,
                    [x.UParallelA2!.Value / 100, x.UPerpendicularA2!.Value / 100, x.UPerpendicularA2.Value / 100, 0, 0, 0], new double[6], cell)
                : new DiffuseScatteringFactor(DiffuseScatteringFactor.Type.U, true, x.UIsoA2 / 100, (x.UIsoStandardErrorA2 ?? 0) / 100, new double[6], new double[6], cell);
            var label = s.Atoms.Count > 1 ? $"{x.Symbol}{s.Wyckoff}" : x.Symbol;
            var atom = new Atoms(label, z, 0, 0, null, series, new Vector3DBase(s.Position.X, s.Position.Y, s.Position.Z), x.Occupancy, dsf);
            atom.ResetVesta(); // 色と半径 (構築だけでは Argb = 0。I74-D D510)
            return atom;
        })).ToArray();
        return new Crystal(cell, (err, err, err, 0, 0, 0), series, TemperatureCrystalText.Name(t), System.Drawing.Color.SteelBlue, Matrix3D.Identity, atoms,
            (TemperatureCrystalText.Note(t), "ReciPro MD Sandbox", null, "Lennard-Jones MD model crystal"), []);
    }
}
