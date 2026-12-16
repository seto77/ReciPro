namespace ReciPro.Atomistics.Numerics;

/// <summary>261216Cl 追加 (M3): 小さい引数で桁落ちしない初等関数。
/// .NET の double.ExpM1 は Math.Exp(x) − 1 そのもので、小さい x では桁落ちする (.NET 11 で expm1(−1e-18) = 0、expm1(−1e-12) の相対誤差 2×10⁻⁵。codex2 X2-D §2) ので使わない</summary>
internal static class StableMath
{
    /// <summary>261216Cl 追加 (M3): eˣ − 1 (Kahan の方法: u = eˣ が 1 なら x、u − 1 が −1 なら −1、u が ∞ なら ∞、ほかは (u − 1)·(x / ln u) (積を先に作ると大きい x であふれる)。
    /// u − 1 の丸めの誤差を ln u が同じ割合で持つので打ち消し合い、Math.Exp・Math.Log が 1 ulp ほどなら全域で数 ulp)。NaN は NaN</summary>
    public static double ExpM1(double x)
    {
        var u = Math.Exp(x);
        if (u == 1) return x;
        var um1 = u - 1;
        if (um1 == -1) return -1;
        if (double.IsPositiveInfinity(u)) return u;
        //return um1 * x / Math.Log(u); // 261216Cl 変更前 (I16-D D44: x = 705 で積が先にあふれて ∞)
        return um1 * (x / Math.Log(u));
    }

    /// <summary>261216Cl 追加 (M4、codex2 I20-P P69 §1.3): ln(1 + x) (Kahan の方法: u = 1 + x が 1 なら x、ほかは ln u·(x / (u − 1)))。
    /// u − 1 の丸めの誤差を ln u が同じ割合で持つので打ち消し合い、Math.Log が 1 ulp ほどなら数 ulp。.NET の double.LogP1 は Math.Log(x + 1) そのもので、小さい x では桁落ちする。
    /// x = −1 は −∞、x &lt; −1 と NaN は NaN、+∞ は +∞</summary>
    public static double LogP1(double x)
    {
        var u = 1 + x;
        if (u == 1) return x;
        if (double.IsPositiveInfinity(u)) return u;
        return Math.Log(u) * (x / (u - 1));
    }
}
