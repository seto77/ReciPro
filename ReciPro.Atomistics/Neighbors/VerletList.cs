using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Neighbors;

/// <summary>261216Cl 追加 (M2a): Verlet の近接リスト (skin つき。M4c からはセルが変わっても再使用を試みる)。半径 r_list = r_c + skin の内側の対 i &lt; j を、(i, j) の辞書順に持つ。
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
/// M2a〜M4b ではセルが変わったら (H の 9 成分のどれかが違えば) 必ず作り直していた (同じ H の別の Cell は再使用)。M4c では倍率を受け取らず、下の「セルの変化」でセルの対から判定する。
/// (261216Cl 変更 (I23-D D93)。変更前: 「M2a ではセルが変わったら … 必ず作り直す。… SCR の等方の伸縮での再使用は、実際に掛けた倍率を受けて M4 で足す (codex2 I8-D §1)」)
/// 261216Cl 追加 (M4c、codex2 I20-D D62・I22-D D81・I22-P P87): **セルの変化**。作ったときのセル H_b (直前の歩のセルではない) といまの H_t が違えば、任意の正の λ と D = H_t − λH_b、
/// A = H_t·H_b⁻¹ = λI + D·H_b⁻¹、β ≥ ‖D·H_b⁻¹‖₂ について σ_min(A) ≥ λ − β、uᵢ = rᵢ(t) − A·rᵢ(b) − H_t·Jᵢ = ũᵢ − (A − λI)·rᵢ(b) (ũᵢ = rᵢ(t) − λ·rᵢ(b) − H_t·Jᵢ)。
/// いまの像 n で rᵢ(t) − rⱼ(t) − H_t·n = A[rᵢ(b) − rⱼ(b) − H_b(n − Jᵢ + Jⱼ)] + uᵢ − uⱼ なので dᵢⱼ(t) ≥ (λ − β)·dᵢⱼ(b) − δ̄ᵢ − δ̄ⱼ (δ̄ᵢ ≥ ‖ũᵢ‖ + β‖rᵢ(b)‖₁)。
/// 再使用するのは (λ − β)(r_list − E_b) &gt; 2·maxᵢ δ̄ᵢ + r_c + E_t + 余裕 のときだけ (左辺を下へ・右辺を上へ丸める)。λ は最小二乗 ⟨H_t, H_b⟩/⟨H_b, H_b⟩ (どの λ でも正しい)、
/// β = Σ|Dₖₗ|/h_safe,b (h_safe,b は作ったときのセルの <see cref="Cell.SafeMinHeightA"/>)。倍率の履歴も積分器の整数像も要らず、再使用の Commit で確定する情報は無い (基準は作り直しでだけ進む)。
/// 等方でない変化でも、β が skin に収まれば再使用する。セルが変わったら「座標が同じなら移動 0」の近道は使わない (縮めば非アフィンの移動がある。I20-D D62 §3)。
/// 作り直しが要るのに作れない (幅・skin の余裕) ときは、<see cref="Prepare"/> は ArgumentException、積分器が使う <see cref="TryPrepare"/> は理由を返す。再使用できれば作り直せなくてよい (I22-D D84・I22-P P90)。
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
    /// まだ作っていない・原子数が違う・座標が非有限なら、ほかを調べずに true。それ以外は作り直しの条件 (型の説明、セルが変わっていれば「セルの変化」) を調べ、満たさなければ true。判定は Prepare と同じ処理。
    /// 配列の長さの誤りは ArgumentException。座標が遠すぎる・r_c にセルが小さすぎる (E_t の像が作れない) ときも true (261216Cl 変更 I23-D D87。以前は E_t の RoundingImage の ArgumentException、I9)</summary>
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
        //if (prepared) throw new InvalidOperationException("Prepare was called again before Commit or Discard."); // 261216Cl 変更前 (M4c: TryPrepare へ)
        //CheckInput(input);
        //if (CanReuse(current, input))
        //{
        //    (prepared, rebuilt) = (true, false);
        //    return View(current);
        //}
        //Build(candidate, input, step, current.Generation + 1);
        //(prepared, rebuilt) = (true, true);
        //return View(candidate);
        // 261216Cl 変更 (M4c): 作り直せない 2 つの数値の理由は、公開の契約どおり ArgumentException に
        var view = TryPrepare(input, step, out var problem);
        return problem switch
        {
            ListBuildProblem.CellTooSmall => throw new ArgumentException($"Cell is too small for the neighbor list radius {ListRadiusA} A at these positions (the margins grow with the distance of the positions from the cell; wrap the positions into the cell if they are far).", nameof(input)),
            ListBuildProblem.SkinTooSmall => throw new ArgumentException($"Skin {SkinA} A is too small for the rounding margins of this cell and these positions (the margins grow with the distance of the positions from the cell; wrap the positions into the cell if they are far).", nameof(input)),
            _ => view,
        };
    }

    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D84): <see cref="Prepare"/> と同じだが、作り直しが要るのに作れない数値の理由 (いまのセルが r_list に小さすぎる・作った直後の skin の余裕が足りない) を
    /// 例外でなく problem で返す (返り値は default、試行は始まらない)。確定したリストを再使用できるなら、作り直せるかどうかは問わない (再使用の判定は作ったときの E_b を使う)。
    /// 積分器が段 7 の数値の失敗にする</summary>
    internal NeighborView TryPrepare(in ForceInput input, long step, out ListBuildProblem problem)
    {
        if (prepared) throw new InvalidOperationException("Prepare was called again before Commit or Discard.");
        CheckInput(input);
        problem = ListBuildProblem.None;
        if (CanReuse(current, input))
        {
            (prepared, rebuilt) = (true, false);
            return View(current);
        }
        problem = Build(candidate, input, step, current.Generation + 1);
        if (problem != ListBuildProblem.None) return default;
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
        //if (!state.IsValid || state.AtomCount != n || cell.H != state.H) return false; // 261216Cl 変更前 (M4c: セルが変われば必ず作り直していた)
        if (!state.IsValid || state.AtomCount != n) return false;
        // 261216Cl 追加 (M4c): セルが変わったら、H_t ≈ λ·H_b の λ (どの正の数でもよい) と β ≥ ‖(H_t − λH_b)·H_b⁻¹‖₂ を求める (型の説明の「セルの変化」)。
        // H が同じなら λ = 1・β = 0 で、以下は M2a と同じ数値になる
        var scaled = cell.H != state.H;
        double lambda = 1, beta = 0;
        if (scaled)
        {
            if (!ScaleAgainst(cell.H, state.H, state.SafeMinHeightA, out lambda, out beta) || !AllowCellChange) return false;
        }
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
            //if (xi == bx && yi == by && zi == bz) continue; // 261216Cl 変更前 (M4c)
            if (!scaled && xi == bx && yi == by && zi == bz) continue; // 261216Cl 変更 (M4c): セルが変わったら座標が同じでも非アフィンの移動がある (I20-D D62 §3 の反例)
            // 移動を格子ベクトル H·J の分だけずらす: J = round(B·(rᵢ(t) − rᵢ(b))) (どの整数でも上限は正しい。型の説明)。dᵢ = (rᵢ(t) − rᵢ(b)) − H·J
            //double ex = xi - bx, ey = yi - by, ez = zi - bz; // 261216Cl 変更前 (M4c)
            // 261216Cl 変更 (M4c): eᵢ = rᵢ(t) − λ·rᵢ(b) を成分ごとに丸め 1 回 (FMA)。λ = 1 なら差そのもの (M2a と同じ数値)
            double ex = Math.FusedMultiplyAdd(-lambda, bx, xi), ey = Math.FusedMultiplyAdd(-lambda, by, yi), ez = Math.FusedMultiplyAdd(-lambda, bz, zi);
            var g = inverse * new Vec3d(ex, ey, ez);
            double jx = Math.Round(g.X), jy = Math.Round(g.Y), jz = Math.Round(g.Z);
            double hx0 = h.M00 * jx, hx1 = h.M01 * jy, hx2 = h.M02 * jz;
            double hy0 = h.M10 * jx, hy1 = h.M11 * jy, hy2 = h.M12 * jz;
            double hz0 = h.M20 * jx, hz1 = h.M21 * jy, hz2 = h.M22 * jz;
            double dx = ex - (hx0 + hx1 + hx2), dy = ey - (hy0 + hy1 + hy2), dz = ez - (hz0 + hz1 + hz2);
            // 丸めの上限: 各成分 k は差・3 つの積・和の経路で丸めが 4 回以下なので、誤差 ≤ γ₄·Mₖ (Mₖ は丸める前の項の絶対値の和)。m は計算した積の絶対値を
            // 計算して足したもので M ≤ m/((1 − u)(1 − γ₁₄))。よって ‖誤差‖₂ ≤ ‖誤差‖₁ ≤ γ₄·M < 4.01u·m ≤ 8u·m (codex2 I8-P §3.1・I9-P §3.1。
            // I9 の Claude のワークフローが正確な二進有理数で 1.1 億例を照合して違反 0)。長さ・m・最後の和の丸めは (1 + 16u) が覆う
            //var m = Math.Abs(xi) + Math.Abs(bx) + Math.Abs(hx0) + Math.Abs(hx1) + Math.Abs(hx2) // 261216Cl 変更前 (M4c)
            //    + Math.Abs(yi) + Math.Abs(by) + Math.Abs(hy0) + Math.Abs(hy1) + Math.Abs(hy2)
            //    + Math.Abs(zi) + Math.Abs(bz) + Math.Abs(hz0) + Math.Abs(hz1) + Math.Abs(hz2);
            // 261216Cl 変更 (M4c): 基準の座標の項は |λ·rᵢ(b)| (FMA の前の積の大きさ。λ = 1 なら |rᵢ(b)| そのもの)
            var m = Math.Abs(xi) + Math.Abs(lambda * bx) + Math.Abs(hx0) + Math.Abs(hx1) + Math.Abs(hx2)
                + Math.Abs(yi) + Math.Abs(lambda * by) + Math.Abs(hy0) + Math.Abs(hy1) + Math.Abs(hy2)
                + Math.Abs(zi) + Math.Abs(lambda * bz) + Math.Abs(hz0) + Math.Abs(hz1) + Math.Abs(hz2);
            // 二乗の和が下方へあふれる極小の変位は、長さの代わりに 1 ノルム (≥ 2 ノルム) を使う (I8-D §4.3)
            var d2 = dx * dx + dy * dy + dz * dz;
            var length = d2 >= 1e-280 ? Math.Sqrt(d2) : Math.Abs(dx) + Math.Abs(dy) + Math.Abs(dz);
            //var bound = (length + 8 * Cell.RoundingUnit * m) * (1 + 16 * Cell.RoundingUnit); // 261216Cl 変更前 (M4c)
            // 261216Cl 変更 (M4c): λ·rᵢ(b) で A·rᵢ(b) (A = H_t·H_b⁻¹) を近似した分 ‖(A − λI)·rᵢ(b)‖ ≤ β‖rᵢ(b)‖₁ を足す (β = 0 なら 0 を足すだけで M2a と同じ)
            var bound = (length + 8 * Cell.RoundingUnit * m + beta * (Math.Abs(bx) + Math.Abs(by) + Math.Abs(bz))) * (1 + 16 * Cell.RoundingUnit);
            if (scaled) bound = Math.BitIncrement(bound + 64 * double.Epsilon); // 非正規数の絶対の丸め (codex2 I22-P P89)。H が同じなら M2a のまま
            //if (!(bound <= deltaMax)) deltaMax = bound; // 非有限 (桁あふれ) も拾い、下の比較で作り直しの側へ // 261216Cl 変更前 (I9-D D02: NaN が後の原子の有限値で消えうる)
            if (!double.IsFinite(bound)) return false; // 261216Cl 変更 (I9-D D02): 非有限 (桁あふれ) はその場で作り直しの側へ
            deltaMax = Math.Max(deltaMax, bound);
        }
        // 261216Cl 追加 (I23-D D87): 保証の半径 r_c (力場の半径以上でよい) の像が作れなければ再使用できない (作り直しの側へ。作り直せなければ Build が CellTooSmall を返す)。
        // 以前はここで RoundingImage の ArgumentException が出て、積分器の段 7 の数値の失敗にならなかった (縮んだセルで r_c > 力場の半径のとき)
        if (!RoundingImage.Fits(cell, CutoffA, fractionalMax)) return false;
        var timeError = new RoundingImage(cell, CutoffA, fractionalMax, nameof(input)).DistanceErrorBoundA;
        if (!scaled) return ListRadiusA - state.ErrorBoundA - 2 * deltaMax > CutoffA + timeError + RebuildMargin * ListRadiusA;
        // 261216Cl 追加 (M4c): セルが変わったら縮めの下限 σ_min(A) ≥ λ − β を掛け、大きな 2δ を右辺へ。左辺は 1 演算ごとに下へ、右辺は上へ 1 ulp 寄せ (codex2 I22-P P89)、
        // 比較の余裕は左辺の尺度 λ·r_list にも合わせる (I22-D D82)
        var shrink = Math.BitDecrement(lambda - beta);
        var listed = Math.BitDecrement(ListRadiusA - state.ErrorBoundA);
        var left = Math.BitDecrement(shrink * listed);
        var right = Math.BitIncrement(Math.BitIncrement(Math.BitIncrement(CutoffA + timeError) + 2 * deltaMax) + RebuildMargin * Math.Max(ListRadiusA, lambda * ListRadiusA));
        return shrink > 0 && listed > 0 && double.IsFinite(left) && double.IsFinite(right) && left > right;
    }

    /// <summary>261216Cl 追加 (M4c): セルの変化 H_b → H_t を λ·I + D·H_b⁻¹ (D = H_t − λH_b) と見る。λ は最小二乗 ⟨H_t, H_b⟩/⟨H_b, H_b⟩ (正しさには効かない。どの正の λ でも β が覆う)、
    /// β ≥ ‖D·H_b⁻¹‖₂ は Σₖ‖Dₖ‖₁/h_safe,b (Dₖ は D の列、真の H_b⁻¹ の行の長さ ≤ 1/h_safe,b。<see cref="Cell.SafeMinHeightA"/>) を丸めの分だけ上へ。
    /// λ − β が正で両方有限でなければ false (作り直す)。等方の伸縮なら D は数 ulp·|H| で β は相対 10⁻¹⁵ ほど。等方でない変化では β が変化の大きさに比例し、skin に収まらなければ作り直しになる (I23-P P99)</summary>
    internal static bool ScaleAgainst(in Matrix3d ht, in Matrix3d hb, double safeHeightB, out double lambda, out double beta)
    {
        ReadOnlySpan<double> t = [ht.M00, ht.M01, ht.M02, ht.M10, ht.M11, ht.M12, ht.M20, ht.M21, ht.M22];
        ReadOnlySpan<double> b = [hb.M00, hb.M01, hb.M02, hb.M10, hb.M11, hb.M12, hb.M20, hb.M21, hb.M22];
        double cross = 0, norm = 0;
        for (var k = 0; k < 9; k++) (cross, norm) = (cross + t[k] * b[k], norm + b[k] * b[k]);
        lambda = cross / norm;
        // Σ|Dₖₗ| (列の 1 ノルムの和 = 全成分の絶対値の和)。FMA が非正規数で落とす絶対の丸め (≤ ½·2⁻¹⁰⁷⁴ ずつ) を 16·2⁻¹⁰⁷⁴ で覆う (codex2 I22-P P88 の反例)
        var sum = 16 * double.Epsilon;
        for (var k = 0; k < 9; k++) sum += Math.Abs(Math.FusedMultiplyAdd(-lambda, b[k], t[k]));
        // FMA の丸め 1 回 (真の |D| ≤ 計算値/(1 − u))、正の初期値への 9 項の和 9 回 (I23-D D88)、係数の積 1 回、割り算 1 回: (1 + 32u) で覆い、最後に 1 ulp 上へ (codex2 I22-D D82・I22-P P88)
        beta = Math.BitIncrement(sum * (1 + 32 * Cell.RoundingUnit) / safeHeightB);
        return double.IsFinite(lambda) && double.IsFinite(beta) && lambda - beta > 0;
    }

    /// <summary>261216Cl 追加 (M4c): セルが変わっても再使用を試みるか (既定 true)。false なら M4b と同じく、セルが変われば必ず作り直す (試験で 2 つの経路を比べるため)</summary>
    internal bool AllowCellChange { get; set; } = true;

    /// <summary>261216Cl 追加 (M2a): r &lt; r_list の対を集め、基準 (セル・直交座標・E_b) を写す。261216Cl 変更 (M2b): 候補は全対か cell list で、一覧は同じ (以前は「全対で計算した r &lt; r_list の対を集め」)</summary>
    //void Build(NeighborState state, in ForceInput input, long step, long generation) // 261216Cl 変更前 (M4c)
    ListBuildProblem Build(NeighborState state, in ForceInput input, long step, long generation) // 261216Cl 変更 (M4c): 作れない数値の理由を返す (state は変えない)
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
        //var image = new RoundingImage(cell, ListRadiusA, fractionalMax, nameof(input)); // 幅と像の精度 (保証できなければ ArgumentException) // 261216Cl 変更前 (M4c)
        // 261216Cl 変更 (M4c、I22-D D84): 幅と像の精度、作った直後の再使用の条件 (δ̄ = 0、CanReuse の同じセルの式と同じ括弧・順) を、候補を作る前に確かめる
        if (!RoundingImage.Fits(cell, ListRadiusA, fractionalMax)) return ListBuildProblem.CellTooSmall;
        var image = new RoundingImage(cell, ListRadiusA, fractionalMax, nameof(input));
        if (!(ListRadiusA - image.DistanceErrorBoundA - 2 * 0.0 > CutoffA + new RoundingImage(cell, CutoffA, fractionalMax, nameof(input)).DistanceErrorBoundA + RebuildMargin * ListRadiusA))
            return ListBuildProblem.SkinTooSmall;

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
        state.SafeMinHeightA = cell.SafeMinHeightA; // 261216Cl 追加 (M4c): セルが変わったときの β に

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
        return ListBuildProblem.None; // 261216Cl 追加 (M4c)
    }
}

/// <summary>261216Cl 追加 (M4c): 近接リストを作り直せない数値の理由</summary>
internal enum ListBuildProblem
{
    None,
    /// <summary>いまのセル (と座標の分率の最大) が r_list の像の幅・精度に足りない</summary>
    CellTooSmall,
    /// <summary>作った直後の再使用の条件 E_b + E_t + 余裕 &lt; skin が成り立たない (skin が丸めの余裕より小さい)</summary>
    SkinTooSmall,
}

/// <summary>261216Cl 追加 (M2a): 近接リストの 1 組 (対・作ったときの H・直交座標・距離の誤差の上限 E_b・歩・世代)。確定と候補の 2 つを入れ替えて使う</summary>
internal sealed class NeighborState
{
    public PairListBuffer Pairs { get; } = new(); // 261216Cl 追加
    public Matrix3d H; // 261216Cl 追加: 作ったときの H
    public double[] X = [], Y = [], Z = []; // 261216Cl 追加: 作ったときの直交座標の写し (長さ ≥ AtomCount)
    public double ErrorBoundA; // 261216Cl 追加: E_b
    public double SafeMinHeightA; // 261216Cl 追加 (M4c): 作ったときのセルの真の幅の下限 h_safe,b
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
