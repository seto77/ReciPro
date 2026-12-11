using System.Collections.Generic;
using System.Linq;

namespace ReciPro;

/// <summary>261211Cl 追加: 二軸傾斜ホルダーの傾斜の案内。いまの方位から目標の晶帯軸へ行くための Tilt X・Tilt Y を返す。
/// MCP の道具 holder_tilt とマクロの Dir の関数が共に使い、画面の TEM holder 窓 (<see cref="FormDiffractionSimulatorHolder"/>) も同じ回転の式を使う (計算は 1 か所)。
/// ホルダーの回転 H = Rz(φ)·Ry(Tilt X)·Rx(s·Tilt Y)·Rz(φ)⁻¹ (φ = Tilt X の向き、s = 極性 + なら −1・− なら +1)。結晶の方位 = H⁻¹·N (N は傾けていないときの方位)。
/// 画面の座標は +X が右・+Y が上・+Z が観察者へ (電子は −Z へ進む)。目標の晶帯軸は H⁻¹·N·r が +Z に向く傾き (H·ẑ = N·r/|r|) で、|Tilt Y| ≤ 90° の解は 1 つ</summary>
internal static class HolderTilt
{
    /// <summary>画面の TEM holder 窓の既定と同じ: Tilt X の向き −29°・極性 +。限界はよくある二軸傾斜ホルダーの目安</summary>
    public const double DefaultTiltXDirectionDeg = -29, DefaultLimitDeg = 30;

    /// <summary>ホルダーの設定。TiltXDirectionDeg は画面での Tilt X の向き (度、+X から反時計回り)、TiltYPlus は Tilt Y の極性、Limit は ±の限界 (度)</summary>
    public readonly record struct Settings(double TiltXDirectionDeg, bool TiltYPlus, double LimitXDeg, double LimitYDeg);

    /// <summary>目標の 1 つ。Zone は観察者へ向く晶帯軸、Tilt は目標での傾き、Change は今からの差、AngleFromCurrentDeg は今のビームの向きとのなす角 (結晶の中で)、
    /// Reachable は限界の中か、Rotation は目標での結晶の方位</summary>
    public readonly record struct Solution((int U, int V, int W) Zone, double TiltXDeg, double TiltYDeg, double ChangeXDeg, double ChangeYDeg, double AngleFromCurrentDeg, bool Reachable, Matrix3D Rotation);

    /// <summary>ホルダーの回転 H (ラジアン)。画面の TEM holder 窓の HolderRotation と同じ</summary>
    public static Matrix3D Rotation(double tiltXDirectionRad, double tiltXRad, double tiltYRad, bool tiltYPlus) =>
        Matrix3D.RotZ(tiltXDirectionRad) * Matrix3D.RotY(tiltXRad) * Matrix3D.RotX((tiltYPlus ? -1 : 1) * tiltYRad) * Matrix3D.RotZ(tiltXDirectionRad).Inverse();

    static Matrix3D RotationDeg(Settings s, double txDeg, double tyDeg) => Rotation(s.TiltXDirectionDeg * Deg, txDeg * Deg, tyDeg * Deg, s.TiltYPlus);

    const double Deg = Math.PI / 180;

    /// <summary>H·ẑ = d/|d| となる傾き (度)。|Tilt Y| ≤ 90° の解 (Tilt X は −180〜180°)。d は傾けていないときの座標</summary>
    public static (double TiltXDeg, double TiltYDeg) TiltsFor(Vector3DBase d, double tiltXDirectionDeg, bool tiltYPlus)
    {
        d /= d.Length;
        var (sin, cos) = Math.SinCos(-tiltXDirectionDeg * Deg);
        double x = cos * d.X - sin * d.Y, y = sin * d.X + cos * d.Y, z = d.Z;
        // φ = 0 で H·ẑ = (sin Tx cos a, −sin a, cos Tx cos a)、a = s·Ty
        var a = Math.Asin(Math.Clamp(-y, -1, 1));
        return (Math.Atan2(x, z) / Deg + 0.0, (tiltYPlus ? -1 : 1) * a / Deg + 0.0); // + 0.0 で −0 を 0 に
    }

    /// <summary>晶帯軸ごとに、今の方位 current (傾き tx0, ty0 のとき) からその軸を +Z に向ける傾き。並びは入力の順</summary>
    public static List<Solution> Solve(Crystal c, Matrix3D current, double tx0Deg, double ty0Deg, Settings s, IEnumerable<(int U, int V, int W)> zones)
    {
        var h0 = RotationDeg(s, tx0Deg, ty0Deg);
        var neutral = h0 * current;
        var beam0 = h0 * new Vector3DBase(0, 0, 1); // 今のビームの向き (傾けていないときの座標)
        var list = new List<Solution>();
        foreach (var z in zones)
        {
            var d = neutral * CrystalGeometry.R(c, z);
            var (tx, ty) = TiltsFor(d, s.TiltXDirectionDeg, s.TiltYPlus);
            var reachable = Math.Abs(tx) <= s.LimitXDeg + 1e-9 && Math.Abs(ty) <= s.LimitYDeg + 1e-9;
            list.Add(new Solution(z, tx, ty, tx - tx0Deg, ty - ty0Deg, CrystalGeometry.AngleDeg(d, beam0), reachable, RotationDeg(s, tx, ty).Inverse() * neutral));
        }
        return list;
    }

    /// <summary>指数の絶対値が maxIndex 以下で、約した (最大公約数 1 の) 方向をすべて</summary>
    public static IEnumerable<(int U, int V, int W)> LowIndexAxes(int maxIndex)
    {
        for (int u = -maxIndex; u <= maxIndex; u++)
            for (int v = -maxIndex; v <= maxIndex; v++)
                for (int w = -maxIndex; w <= maxIndex; w++)
                    if ((u, v, w) != (0, 0, 0) && CrystalOrientation.Reduce(u, v, w) == (u, v, w))
                        yield return (u, v, w);
    }

    /// <summary>今の図形の 2 つの斑点 (指数と画面での向き、度、+X から反時計回り) から結晶の方位を作る。晶帯軸の符号は g1 から g2 へ回る向きで決まる
    /// (反時計回りなら g1 × g2 が観察者へ)。面内の回転は 2 つの斑点の向きの平均。misfit は測った g1→g2 の角度から計算の角度を引いたもの (度)。
    /// 平行な面・同じ向き (0° か 180°) は <see cref="ArgumentException"/></summary>
    public static (Matrix3D Rotation, (int U, int V, int W) Zone, double MisfitDeg) FromTwoSpots(Crystal c, (int H, int K, int L) g1, double angle1Deg, (int H, int K, int L) g2, double angle2Deg)
    {
        (int U, int V, int W) zone = CrystalGeometry.Cross(g1, g2);
        if (zone == (0, 0, 0)) throw new ArgumentException("The two reference spots are parallel planes; they do not fix a zone axis.");
        var delta = Wrap(angle2Deg - angle1Deg);
        if (Math.Abs(delta) < 1e-6 || Math.Abs(Math.Abs(delta) - 180) < 1e-6)
            throw new ArgumentException("The two reference spots point the same or opposite ways on the screen; they do not fix the orientation.");
        if (delta < 0) zone = (-zone.U, -zone.V, -zone.W);

        Vector3DBase G1 = CrystalGeometry.G(c, g1), G2 = CrystalGeometry.G(c, g2), Z = CrystalGeometry.R(c, zone);
        var ex = G1 / G1.Length;
        var ez = Z / Z.Length;
        var ey = ez.Cross(ex);
        var r0 = new Matrix3D { E11 = ex.X, E12 = ex.Y, E13 = ex.Z, E21 = ey.X, E22 = ey.Y, E23 = ey.Z, E31 = ez.X, E32 = ez.Y, E33 = ez.Z }; // 行が x, y, z: g1 を +X・晶帯軸を +Z へ
        var alpha2 = Math.Atan2(ey * G2, ex * G2) / Deg; // r0 での g2 の向き (delta と同じ符号)
        var psi = Math.Atan2(Math.Sin(angle1Deg * Deg) + Math.Sin((angle2Deg - alpha2) * Deg), Math.Cos(angle1Deg * Deg) + Math.Cos((angle2Deg - alpha2) * Deg));
        return (Matrix3D.RotZ(psi) * r0, zone, Wrap(delta - alpha2));
    }

    /// <summary>晶帯の中で最も短い許された反射 (指数 ±6 まで) と、方位 rotation での画面の向き (度、0〜360)。同じ長さなら向きの小さい方。無ければ null。目標に着いたかを確かめる目印</summary>
    public static ((int H, int K, int L) Hkl, double DNm, double ScreenAngleDeg)? CheckSpot(Crystal c, Matrix3D rotation, (int U, int V, int W) zone)
    {
        ((int, int, int) Hkl, double Len, double Ang)? best = null;
        const int n = 6;
        for (int h = -n; h <= n; h++)
            for (int k = -n; k <= n; k++)
                for (int l = -n; l <= n; l++)
                {
                    if ((h, k, l) == (0, 0, 0) || h * zone.U + k * zone.V + l * zone.W != 0 || CrystalGeometry.ExtinctionRule(c, (h, k, l)) != null) continue;
                    var v = rotation * CrystalGeometry.G(c, (h, k, l));
                    var len = v.Length;
                    var ang = Math.Atan2(v.Y, v.X) / Deg;
                    if (ang < 0) ang += 360;
                    if (best is not { } b || len < b.Len * (1 - 1e-9) || (len <= b.Len * (1 + 1e-9) && ang < b.Ang)) best = ((h, k, l), len, ang);
                }
        return best is { } r ? (r.Hkl, 1 / r.Len, r.Ang) : null;
    }

    /// <summary>行優先の 9 個の数 (結晶から画面への回転) を、直交で行列式 +1 か (許容 0.01) 確かめ、直交化して返す。違えば <see cref="ArgumentException"/>
    /// (マクロの Direction.SetRotationMatrix と同じ判定)</summary>
    public static Matrix3D ProperRotation(double[] e)
    {
        Vector3DBase r1 = new(e[0], e[1], e[2]), r2 = new(e[3], e[4], e[5]), r3 = new(e[6], e[7], e[8]);
        const double tol = 0.01;
        if (Math.Abs(r1.Length - 1) > tol || Math.Abs(r2.Length - 1) > tol || Math.Abs(r3.Length - 1) > tol ||
            Math.Abs(r1 * r2) > tol || Math.Abs(r2 * r3) > tol || Math.Abs(r3 * r1) > tol || Math.Abs(r1.Cross(r2) * r3 - 1) > tol)
            throw new ArgumentException("The nine numbers do not form a rotation matrix (orthonormal rows, determinant +1).");
        r1 /= r1.Length;
        r2 -= (r2 * r1) * r1;
        r2 /= r2.Length;
        r3 = r1.Cross(r2);
        return new Matrix3D { E11 = r1.X, E12 = r1.Y, E13 = r1.Z, E21 = r2.X, E22 = r2.Y, E23 = r2.Z, E31 = r3.X, E32 = r3.Y, E33 = r3.Z };
    }

    /// <summary>角度を (−180, 180] に</summary>
    public static double Wrap(double deg)
    {
        deg %= 360;
        return deg > 180 ? deg - 360 : deg <= -180 ? deg + 360 : deg;
    }
}
