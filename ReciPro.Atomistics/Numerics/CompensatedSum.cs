namespace ReciPro.Atomistics.Numerics;

/// <summary>261216Cl 追加: Neumaier の補償和。多数の項 (全系の U・W、有効エネルギーの累積) を足すときの丸めの溜まりを抑える。
/// 可変の値型なので、フィールドやローカル変数の実体に対して Add を呼ぶ (readonly の文脈や値のコピーに対して呼ばない)</summary>
internal struct CompensatedSum
{
    double sum, compensation; // 261216Cl 追加

    /// <summary>261216Cl 追加: 1 項を足す</summary>
    public void Add(double x)
    {
        var t = sum + x;
        compensation += Math.Abs(sum) >= Math.Abs(x) ? (sum - t) + x : (x - t) + sum;
        sum = t;
    }

    /// <summary>261216Cl 追加: 補償した和</summary>
    public readonly double Value => sum + compensation;
}
