using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Neighbors;

/// <summary>261216Cl 追加 (M2a): Verlet の近接リスト (skin つき、固定セル)。半径 r_list = r_c + skin の内側の対 i &lt; j を、(i, j) の辞書順に持つ。
/// 対の像は持たない: 力場が評価のたびに、現在の座標と H から <see cref="RoundingImage"/> で取り直す。
/// 261216Cl 変更 (M2b): 作るのは全対 O(N²) か cell list (<see cref="NeighborBuildMethod"/>)。どちらも同じ判定で、一覧は同じ (<see cref="CellListBuilder"/>)。以前は「作るのは全対 O(N²) (cell list は M2b)」。
/// 261216Cl 追加 (I11 のワークフロー): スレッド安全ではない (試行の状態と作業の配列を持つ)。1 つの積分器から Prepare → 力の評価 → Commit / Discard の順に呼ぶ。
///
/// 作り直しの条件 (codex2 I5-D・I5-P、I6-D §5・I6-P §6): 再使用するのは
///   (r_list − E_b) − 2·maxᵢ δ̄ᵢ &gt; r_c + E_t + <see cref="RebuildMargin"/>·r_list
/// のときだけ。E_b・E_t は作ったとき・いまの座標での距離の誤差の上限 (<see cref="RoundingImage.DistanceErrorBoundA"/>、R はそれぞれ r_list・r_c)。
/// δ̄ᵢ は原子 i の作ってからの移動を格子ベクトルの分だけずらした uᵢ = rᵢ(t) − rᵢ(b) − H·Jᵢ (保存した double を正確な実数として) の長さの上限。
/// Jᵢ は**どの整数ベクトルでもよい** (下の証明)。ここでは Jᵢ = round(B·(rᵢ(t) − rᵢ(b))) とし (B の誤差が変えるのはどの整数かだけで、上限の正しさには効かない)、
/// dᵢ = (rᵢ(t) − rᵢ(b)) − H·Jᵢ を直交座標で計算して、その丸めの上限 8u·(項の絶対値の和) を足して (1 + 16u) 倍する (codex2 I8-P §3.1 で検算: 成分の誤差 ≤ γ₄·Mₖ、Mₖ は丸める前の項の絶対値の和。記号は I10-P で下の注記にそろえた 261216Cl)。
/// 座標が基準とまったく同じ原子は 0。折り返しで加わる格子ベクトルの分 (格子ベクトルだけ違う座標の差) は移動に数えず、実際に動いた残りだけを数えるので、積分器の整数像は要らない。
/// E_t はいまの座標の a で作る (古い a で作ると遠い座標で足りない。I8-P §6.2)。
/// ⚠ 分率の差そのものを H で直交に戻して長さを測ってはいけない (B の誤差を H が増幅し、悪条件のセルで対を見逃す。I6-D の反例は試験にある)。整数の選択に B を使うのはよい。
///
/// 正しい理由: リストに無い対は、作ったときの真の最小像の距離 dᵢⱼ(b) が r_list − E_b 以上 (それより近い像は RoundingImage の候補に入り、計算した距離が r_list 未満になって入っているはず)。
/// いまの真の最小 dᵢⱼ(t) = minₙ |rᵢ(t) − rⱼ(t) − Hn| = minₙ |rᵢ(b) − rⱼ(b) − H(n − Jᵢ + Jⱼ) + uᵢ − uⱼ| ≥ dᵢⱼ(b) − δ̄ᵢ − δ̄ⱼ (固定セル。n − Jᵢ + Jⱼ も全整数を動く) なので、
/// r_c + E_t より遠く、力場が選ぶ像の計算した距離は r_c 以上になって数えられない (E_t は選んだ像の計算した距離と、その像の真の距離の差を覆う。反転した候補も含む。I8-P §2.2)。
/// よってリストでの評価は全対の評価と同じ対を数える (変位も同じ RoundingImage なので、U・W・F は丸めまで同じ)。作ったときと今とで像の番号が違ってもよい (I8-P §2.1)。
/// 折り返しの丸めは保存した座標そのものに入るので δ に含まれる。
///
/// M2a ではセルが変わったら (H の 9 成分のどれかが違えば) 必ず作り直す。同じ H の別の Cell は再使用する。SCR の等方の伸縮での再使用は、実際に掛けた倍率を受けて M4 で足す (codex2 I8-D §1)。
/// 再使用の Commit は基準 (座標・E_b) を進めない (進めると作ってからの移動量を数え損ねる。I8-D §3.2)。
/// 試行の手順 (codex2 X2-D §1.2): <see cref="Prepare"/> は確定したリストを変えず、要れば候補の側に作り直して近接情報を返す。
/// 一歩が完成したら <see cref="Commit"/> (候補と確定を入れ替えるだけで失敗しない)、捨てたら <see cref="Discard"/> (確定したリストと基準をそのまま保つ)。
/// 基準の位置は自分で写して持つ (積分器の使い回しの配列を参照しない。X2-P)</summary>
public sealed class VerletList
{
    /// <summary>261216Cl 追加 (M2a): 作り直しの判定を安全側に寄せる相対の幅 (条件の左右の計算の丸めを覆う)。像の幅の余裕 <see cref="RoundingImage.WidthMargin"/> とは別のもの (I5-D)</summary>
    internal const double RebuildMargin = 1e-12;

    /// <summary>261216Cl 追加 (M2a): 力場のカットオフ r_c (Å)。近接情報はこの半径までの対を保証する</summary>
    public double CutoffA { get; }

    /// <summary>261216Cl 追加 (M2a): skin (Å)</summary>
    public double SkinA { get; }

    /// <summary>261216Cl 追加 (M2a): リストの半径 r_list = r_c + skin (Å)</summary>
    public double ListRadiusA { get; }

    NeighborState current = new(), candidate = new(); // 261216Cl 追加 (M2a): 確定と候補 (作り直しは候補の側に作り、Commit で入れ替える)
    readonly CellListBuilder cells = new(); // 261216Cl 追加 (M2b)
    bool prepared, rebuilt; // 261216Cl 追加 (M2a): 試行の状態 (Idle・PreparedReuse・PreparedRebuild)

    /// <summary>261216Cl 追加 (M2b): 対の候補の作り方</summary>
    public NeighborBuildMethod Method { get; }

    /// <summary>261216Cl 追加 (M2b): 最後に**成功した**作り直しで cell list を使ったか (試験と診断用。Discard した作り直しも含む。I11-D D06: 失敗した作り直しでは変えない)。
    /// 確定した近接リストの記録には使わない (M2c・M4 の状態の記録には持ち込まない)</summary>
    internal bool LastBuildUsedCellList { get; private set; }

    /// <summary>261216Cl 追加 (M2b): 最後に成功した作り直しのビンの数 (全対で作ったときも計算した値。Auto の判定と試験用。更新の時期は <see cref="LastBuildUsedCellList"/> と同じ)</summary>
    internal (int N0, int N1, int N2) LastBinCounts { get; private set; }

    /// <summary>261216Cl 追加 (M2a): skin は正で有限 (0 は拒む: 作るときと評価のときの半径が同じなら毎回作り直して足りるが、Preview には要らない。codex2 I8)。
    /// 261216Cl 追加 (M2b): method は対の候補の作り方 (一覧はどれでも同じ)</summary>
    //public VerletList(double cutoffA, double skinA) // 261216Cl 変更前 (M2b)
    public VerletList(double cutoffA, double skinA, NeighborBuildMethod method = NeighborBuildMethod.Auto) // 261216Cl 変更 (M2b)
    {
        //if (!Enum.IsDefined(method)) throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown build method."); // 261216Cl 変更前 (I11 のワークフロー: 引数の順に検査する)
        //Method = method;
        if (!(double.IsFinite(cutoffA) && cutoffA > 0)) throw new ArgumentOutOfRangeException(nameof(cutoffA), cutoffA, "Cutoff must be positive and finite.");
        if (!(double.IsFinite(skinA) && skinA > 0)) throw new ArgumentOutOfRangeException(nameof(skinA), skinA, "Skin must be positive and finite.");
        (CutoffA, SkinA, ListRadiusA) = (cutoffA, skinA, cutoffA + skinA);
        // 足して r_c と同じになる小さすぎる skin と、二乗が桁あふれする半径を拒む (I8-D §6)
        if (!(ListRadiusA > cutoffA && double.IsFinite(ListRadiusA * ListRadiusA))) throw new ArgumentOutOfRangeException(nameof(skinA), skinA, "Cutoff plus skin must be larger than the cutoff and its square finite.");
        if (!Enum.IsDefined(method)) throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown build method."); // 261216Cl 変更 (I11 のワークフロー): cutoff・skin の後に
        Method = method; // 261216Cl 追加 (M2b)
    }

    /// <summary>261216Cl 追加 (M2a): 確定したリストがあるか</summary>
    public bool HasList => current.IsValid;

    /// <summary>261216Cl 追加 (M2a): 確定した作り直しの回数 (最初の確定で 1。Discard した作り直しは数えない)</summary>
    public long Generation => current.Generation;

    /// <summary>261216Cl 追加 (M2a): 確定したリストを作った歩 (<see cref="HasList"/> が true のときだけ意味がある。Invalidate の後は前の値のまま)</summary>
    public long BuiltAtStep => current.BuiltAtStep;

    /// <summary>261216Cl 追加 (M2a): 確定したリストの対の数</summary>
    public int PairCount => current.IsValid ? current.Pairs.Count : 0;

    /// <summary>261216Cl 追加 (M2a): Prepare が候補の側に作り直したか (次の Commit で確定が入れ替わる)。Prepare の前と Commit・Discard の後は false</summary>
    public bool PreparedRebuild => prepared && rebuilt;

    /// <summary>261216Cl 追加 (M2a): 確定したリストを、この配置で使い続けられないか (読むだけ。診断と試験用で、積分器は Prepare だけを呼ぶ。I8-D §4.4)。
    /// まだ作っていない・原子数やセルが違う・座標が非有限なら、ほかを調べずに true。それ以外は作り直しの条件 (型の説明) を調べ、満たさなければ true。判定は Prepare と同じ処理。
    /// 配列の長さの誤りは ArgumentException。確定したリストと同じセル・原子数で、座標が遠すぎる (または r_c にセルが小さすぎる) ときは E_t の RoundingImage の ArgumentException (I9)</summary>
    internal bool NeedsRebuild(in ForceInput input)
    {
        CheckInput(input);
        return !CanReuse(current, input);
    }

    /// <summary>261216Cl 追加 (M2a): 試行の配置で使う近接情報。作り直しが要れば候補の側に作り (確定したリストは変えない)、要らなければ確定したリストを返す。
    /// 返した近接情報はこの入力 (セルと座標) の評価に使い、次の Prepare・Commit・Discard までだけ有効 (配列の中身は後で書き換わる)。
    /// 例外で終わったときは、Prepare を呼ばなかったのと同じ状態に戻る (確定したリストは変わらない)。例外は、配列の長さ・小さすぎるセル・遠すぎる座標・作った直後の判定を通らない
    /// (skin が丸めの余裕に足りない。座標がセルから遠いと余裕が育つ) が ArgumentException、セルが null は ArgumentNullException、非有限の座標は <see cref="ForceEvaluationException"/>、
    /// 対の数が配列の上限を超えると InvalidOperationException。Commit か Discard を挟まずに 2 度呼ぶのは手順の誤り (InvalidOperationException。先の試行はそのまま。I9)</summary>
    public NeighborView Prepare(in ForceInput input, long step)
    {
        if (prepared) throw new InvalidOperationException("Prepare was called again before Commit or Discard.");
        CheckInput(input);
        if (CanReuse(current, input))
        {
            (prepared, rebuilt) = (true, false);
            return View(current);
        }
        Build(candidate, input, step, current.Generation + 1);
        (prepared, rebuilt) = (true, true);
        return View(candidate);
    }

    /// <summary>261216Cl 追加 (M2a): 一歩が完成した。作り直していれば候補と確定を入れ替える (配列の確保も通知もしない)。
    /// Prepare の前に呼ぶのは呼び出し側の誤り (InvalidOperationException)。正しい順で呼ぶ限り失敗しない</summary>
    public void Commit()
    {
        if (!prepared) throw new InvalidOperationException("Commit without Prepare.");
        if (rebuilt) (current, candidate) = (candidate, current);
        (prepared, rebuilt) = (false, false);
    }

    /// <summary>261216Cl 追加 (M2a): 一歩を捨てた。確定したリストとその基準・世代はそのまま (候補の配列は次の作り直しに使い回す)。何度呼んでもよい</summary>
    public void Discard() => (prepared, rebuilt) = (false, false);

    /// <summary>261216Cl 追加 (M2a): 確定したリストを捨て、次の Prepare で必ず作り直させる (原子の並べ替え・置き換えなど、変位で表せない変更の後)。
    /// 試行の途中 (Prepare の後、Commit・Discard の前) は InvalidOperationException</summary>
    public void Invalidate()
    {
        if (prepared) throw new InvalidOperationException("Invalidate during a prepared step.");
        current.IsValid = false;
    }

    // 261216Cl 追加 (M2a): 保証する半径は r_list でなく r_c (作り直しの条件が保証するのは r_c の内側の対だけ。r_c の小さいリストを大きい r_c の力場に渡させない)
    NeighborView View(NeighborState state) => NeighborView.Pairs(state.Pairs.First, state.Pairs.Second, CutoffA, state.AtomCount);

    static void CheckInput(in ForceInput input) // 261216Cl 追加 (M2a)
    {
        if (input.Cell is null) throw new ArgumentNullException(nameof(input), "Cell is null.");
        var n = input.X.Length;
        if (input.Y.Length != n || input.Z.Length != n) throw new ArgumentException("Position arrays must have the same length.", nameof(input));
    }

    /// <summary>261216Cl 追加 (M2a): 確定したリストをこの配置で使えるか (型の説明の条件)。座標が非有限なら false (作り直しの側で NonFiniteInput にする)</summary>
    bool CanReuse(NeighborState state, in ForceInput input)
    {
        var cell = input.Cell;
        var n = input.X.Length;
        if (!state.IsValid || state.AtomCount != n || cell.H != state.H) return false;
        ReadOnlySpan<double> x = input.X, y = input.Y, z = input.Z;
        var (h, inverse) = (cell.H, cell.InverseH);
        double fractionalMax = 0, deltaMax = 0;
        for (var i = 0; i < n; i++)
        {
            double xi = x[i], yi = y[i], zi = z[i];
            if (!(double.IsFinite(xi) && double.IsFinite(yi) && double.IsFinite(zi))) return false;
            // 原子の分率座標の最大 a (LJ の評価と同じ式・同じ順。E_t を力場と同じ値にする)
            var s = inverse * new Vec3d(xi, yi, zi);
            fractionalMax = Math.Max(fractionalMax, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z))));

            double bx = state.X[i], by = state.Y[i], bz = state.Z[i];
            // 座標が基準とまったく同じ原子は真の移動が厳密に 0 (丸めの項も要らない)。作った直後の判定を移動 0 の判定とそろえる (codex2 I8-P §4.2・I8-D §4.2)
            if (xi == bx && yi == by && zi == bz) continue;
            // 移動を格子ベクトル H·J の分だけずらす: J = round(B·(rᵢ(t) − rᵢ(b))) (どの整数でも上限は正しい。型の説明)。dᵢ = (rᵢ(t) − rᵢ(b)) − H·J
            double ex = xi - bx, ey = yi - by, ez = zi - bz;
            var g = inverse * new Vec3d(ex, ey, ez);
            double jx = Math.Round(g.X), jy = Math.Round(g.Y), jz = Math.Round(g.Z);
            double hx0 = h.M00 * jx, hx1 = h.M01 * jy, hx2 = h.M02 * jz;
            double hy0 = h.M10 * jx, hy1 = h.M11 * jy, hy2 = h.M12 * jz;
            double hz0 = h.M20 * jx, hz1 = h.M21 * jy, hz2 = h.M22 * jz;
            double dx = ex - (hx0 + hx1 + hx2), dy = ey - (hy0 + hy1 + hy2), dz = ez - (hz0 + hz1 + hz2);
            // 丸めの上限: 各成分 k は差・3 つの積・和の経路で丸めが 4 回以下なので、誤差 ≤ γ₄·Mₖ (Mₖ は丸める前の項の絶対値の和)。m は計算した積の絶対値を
            // 計算して足したもので M ≤ m/((1 − u)(1 − γ₁₄))。よって ‖誤差‖₂ ≤ ‖誤差‖₁ ≤ γ₄·M < 4.01u·m ≤ 8u·m (codex2 I8-P §3.1・I9-P §3.1。
            // I9 の Claude のワークフローが正確な二進有理数で 1.1 億例を照合して違反 0)。長さ・m・最後の和の丸めは (1 + 16u) が覆う
            var m = Math.Abs(xi) + Math.Abs(bx) + Math.Abs(hx0) + Math.Abs(hx1) + Math.Abs(hx2)
                + Math.Abs(yi) + Math.Abs(by) + Math.Abs(hy0) + Math.Abs(hy1) + Math.Abs(hy2)
                + Math.Abs(zi) + Math.Abs(bz) + Math.Abs(hz0) + Math.Abs(hz1) + Math.Abs(hz2);
            // 二乗の和が下方へあふれる極小の変位は、長さの代わりに 1 ノルム (≥ 2 ノルム) を使う (I8-D §4.3)
            var d2 = dx * dx + dy * dy + dz * dz;
            var length = d2 >= 1e-280 ? Math.Sqrt(d2) : Math.Abs(dx) + Math.Abs(dy) + Math.Abs(dz);
            var bound = (length + 8 * Cell.RoundingUnit * m) * (1 + 16 * Cell.RoundingUnit);
            //if (!(bound <= deltaMax)) deltaMax = bound; // 非有限 (桁あふれ) も拾い、下の比較で作り直しの側へ // 261216Cl 変更前 (I9-D D02: NaN が後の原子の有限値で消えうる)
            if (!double.IsFinite(bound)) return false; // 261216Cl 変更 (I9-D D02): 非有限 (桁あふれ) はその場で作り直しの側へ
            deltaMax = Math.Max(deltaMax, bound);
        }
        var timeError = new RoundingImage(cell, CutoffA, fractionalMax, nameof(input)).DistanceErrorBoundA;
        return ListRadiusA - state.ErrorBoundA - 2 * deltaMax > CutoffA + timeError + RebuildMargin * ListRadiusA;
    }

    /// <summary>261216Cl 追加 (M2a): r &lt; r_list の対を集め、基準 (セル・直交座標・E_b) を写す。261216Cl 変更 (M2b): 候補は全対か cell list で、一覧は同じ (以前は「全対で計算した r &lt; r_list の対を集め」)</summary>
    void Build(NeighborState state, in ForceInput input, long step, long generation)
    {
        var cell = input.Cell;
        ReadOnlySpan<double> x = input.X, y = input.Y, z = input.Z;
        var n = x.Length;
        var inverse = cell.InverseH;
        double fractionalMax = 0;
        for (var i = 0; i < n; i++)
        {
            if (!(double.IsFinite(x[i]) && double.IsFinite(y[i]) && double.IsFinite(z[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteInput, i, -1, !double.IsFinite(x[i]) ? x[i] : !double.IsFinite(y[i]) ? y[i] : z[i], $"Atom {i} has a non-finite position.");
            var s = inverse * new Vec3d(x[i], y[i], z[i]);
            fractionalMax = Math.Max(fractionalMax, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z))));
        }
        var image = new RoundingImage(cell, ListRadiusA, fractionalMax, nameof(input)); // 幅と像の精度 (保証できなければ ArgumentException)

        state.IsValid = false;
        state.Pairs.Clear();
        var list2 = ListRadiusA * ListRadiusA;
        // 261216Cl 追加 (M2b): ビンの数 (数える対の真の距離は r_list + E_b 未満) と、cell list を使うか
        var bins = CellListBuilder.BinCounts(cell, ListRadiusA + image.DistanceErrorBoundA, fractionalMax, n);
        //LastBinCounts = bins; // 261216Cl 変更前 (I11-D D06: 失敗した作り直しでも診断の値が変わっていた)
        //LastBuildUsedCellList = Method == NeighborBuildMethod.CellList || (Method == NeighborBuildMethod.Auto && CellListBuilder.Worthwhile(bins));
        //if (LastBuildUsedCellList) cells.Build(cell, x, y, z, image, list2, bins, state.Pairs);
        var useCells = Method == NeighborBuildMethod.CellList || (Method == NeighborBuildMethod.Auto && CellListBuilder.Worthwhile(bins)); // 261216Cl 変更 (I11-D D06)
        if (useCells) cells.Build(cell, x, y, z, image, list2, bins, state.Pairs);
        else
            for (var i = 0; i < n; i++)
            {
                double xi = x[i], yi = y[i], zi = z[i];
                for (var j = i + 1; j < n; j++)
                {
                    double dx = xi - x[j], dy = yi - y[j], dz = zi - z[j];
                    image.Reduce(ref dx, ref dy, ref dz);
                    if (dx * dx + dy * dy + dz * dz < list2) state.Pairs.Add(i, j);
                }
            }

        //state.EnsureCapacity(n); // 261216Cl 変更前 (I9: 1 回だけ呼ぶ 2 行の関数をインライン)
        if (state.X.Length < n) (state.X, state.Y, state.Z) = (new double[n], new double[n], new double[n]); // 261216Cl 変更 (I9)
        x.CopyTo(state.X); y.CopyTo(state.Y); z.CopyTo(state.Z);
        (state.H, state.ErrorBoundA, state.AtomCount, state.BuiltAtStep, state.Generation, state.IsValid) = (cell.H, image.DistanceErrorBoundA, n, step, generation, true);

        // 作った直後の配置で、通常の再使用の条件が成り立つか (同じ判定の処理を使う。I8-D §4.2)。座標は基準と同じなので δ̄ = 0 で、条件は E_b + E_t + 余裕 < skin になる。
        // 成り立たなければ、通常の再使用の条件による保証が得られない (skin が丸めの余裕より小さい。I9-D D04)
        if (!CanReuse(state, input))
        {
            state.IsValid = false;
            //throw new ArgumentException($"Skin {SkinA} A is too small for the rounding margins of this cell and these positions.", nameof(input)); // 261216Cl 変更前 (I9)
            // 261216Cl 変更 (I9): 余裕は座標がセルから遠いほど育つので、折り返しも勧める
            throw new ArgumentException($"Skin {SkinA} A is too small for the rounding margins of this cell and these positions (the margins grow with the distance of the positions from the cell; wrap the positions into the cell if they are far).", nameof(input));
        }
        (LastBinCounts, LastBuildUsedCellList) = (bins, useCells); // 261216Cl 追加 (I11-D D06): 作り直しが成功してから
    }
}

/// <summary>261216Cl 追加 (M2a): 近接リストの 1 組 (対・作ったときの H・直交座標・距離の誤差の上限 E_b・歩・世代)。確定と候補の 2 つを入れ替えて使う</summary>
internal sealed class NeighborState
{
    public PairListBuffer Pairs { get; } = new(); // 261216Cl 追加
    public Matrix3d H; // 261216Cl 追加: 作ったときの H
    public double[] X = [], Y = [], Z = []; // 261216Cl 追加: 作ったときの直交座標の写し (長さ ≥ AtomCount)
    public double ErrorBoundA; // 261216Cl 追加: E_b
    public int AtomCount; // 261216Cl 追加
    public long BuiltAtStep, Generation; // 261216Cl 追加
    public bool IsValid; // 261216Cl 追加

    //public void EnsureCapacity(int n) // 261216Cl 変更前 (I9: Build へインライン)
    //{
    //    if (X.Length >= n) return;
    //    (X, Y, Z) = (new double[n], new double[n], new double[n]);
    //}
}

/// <summary>261216Cl 追加 (M2a): 対の配列 (First[k] &lt; Second[k]、辞書順に足す)。足りなければ倍に増やし、作り直しでは使い回す</summary>
internal sealed class PairListBuffer
{
    int[] first = [], second = []; // 261216Cl 追加 (2 本は常に同じ長さ)

    public int Count { get; private set; } // 261216Cl 追加
    public ReadOnlySpan<int> First => first.AsSpan(0, Count); // 261216Cl 追加
    public ReadOnlySpan<int> Second => second.AsSpan(0, Count); // 261216Cl 追加

    public void Clear() => Count = 0; // 261216Cl 追加

    public void Add(int i, int j) // 261216Cl 追加
    {
        if (Count == first.Length)
        {
            if (first.Length == Array.MaxLength) throw new InvalidOperationException("Too many neighbor pairs.");
            var capacity = (int)Math.Min(Array.MaxLength, Math.Max(64L, 2L * first.Length));
            //Array.Resize(ref first, capacity); // 261216Cl 変更前 (I9-D D01: 2 本目の確保が失敗すると長さが食い違い、次の作り直しで添字の範囲外)
            //Array.Resize(ref second, capacity);
            int[] f = first, s = second; // 261216Cl 変更 (I9-D D01): 両方の確保が済んでから入れ替える (途中の OutOfMemoryException で 2 本の長さが食い違わない)
            Array.Resize(ref f, capacity);
            Array.Resize(ref s, capacity);
            (first, second) = (f, s);
        }
        (first[Count], second[Count]) = (i, j);
        Count++;
    }
}
