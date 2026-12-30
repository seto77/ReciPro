# 동역학적 계산 (공통 코어)

ReciPro의 회절 및 결상 시뮬레이터는 공통 **블로흐파(Bethe) 동역학적 산란 코어**를 공유하며, 이 페이지에서 이를 설명한다 (결정 퍼텐셜, 디바이-월러 항과 흡수 항, 고유값 문제, 투과 계수, 강도). 각 방법별 프로토콜은 이 코어를 기반으로 한다:

- [평행빔 SAED](#parallel-beam-saed)
- [HRTEM 결상](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

기저 이론 (슈뢰딩거 방정식, 블로흐 정리, Bethe의 동역학 방정식, 고유값 문제, 에발트 구 정의)에 대해서는 [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)을 참조하라.

---

## 상수

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : 상대론적 보정 인자; $E$ : 가속 전압; $m_0$, $m$ : 전자의 정지 질량과 상대론적 질량.
- $\Omega$ : 단위 격자 부피.
- $k_{vac}$ : 진공 중 전자의 파수.

---

## 탄성 산란에 대한 결정 퍼텐셜

부록 A2의 위상 규약을 따른다. 아래 식에서 행 $\mathbf g$와 열 $\mathbf h$에 대해 $\mathbf g-\mathbf h$를 쓴다. 실제 구현에서는 순서를 바꾼 차이 $\mathbf h-\mathbf g$를 넘기고 지수에 양의 부호를 쓴다. 위치 $\mathbf r_k$에 있는 원자 $k$의 점유율을 $o_k$라 하면 탄성 산란에 대한 결정 퍼텐셜의 푸리에 계수는 다음과 같다.

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

중성 원자의 **원자 산란 인자**에는 기본적으로 Kirkland 모델을 사용한다. $q_K=|\mathbf g|=2s$로 놓고 원소별 계수 $a_i,b_i,c_i,d_i$를 쓰면 다음과 같다.

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Kirkland 계수에 $q_K$를 Å⁻¹ 단위로 넣으면 $f_k$는 Å 단위로 나온다. ReciPro는 길이를 nm로 환산해 계산한다. 가우스 함수 5개를 쓰는 Peng 근사식(이온에서는 유한한 부분)은 다음과 같다.

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

$T_k$는 **디바이-월러 (온도) 인자**이다. 등방성 온도 인자 $M_k$의 경우,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

이고, 비등방성 원자 변위 텐서 $\mathbf U$의 경우,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

이며, 이차 형식은 다음과 같다:

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

$\mathbf g$의 직교 성분은 역격자 기저 벡터와 밀러 지수로부터 얻어진다:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    회절 시뮬레이터의 **반사점 세부정보** 테이블에 표시되는 $U_{\mathbf g}$ 값은 상대론적 인자 $\gamma$가 적용되기 *이전*의 원시 값이다.

---

## 흡수 퍼텐셜 (열 확산 산란)

열 확산 산란 (TDS)을 설명하는 허수 (흡수) 퍼텐셜은

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

이고, **흡수 산란 인자**는 탄성 산란 인자 $f_e$를 Ewald 구면 위에서 합성곱하는 적분

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

이다. 여기서 $\mathbf K$는 *산란된* 파수 벡터로서 구면 $|\mathbf K| = k_{vac}$ 위를 달리며 $\mathrm d\Omega$는 그 입체각 요소이다. 따라서 $\mathbf K-\mathbf k_{vac}$는 그 방향의 산란 벡터이다. 같은 내용을 달리 쓰면 두 인수는 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 와 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$ 이며, ReciPro가 실제로 계산하는 것은 이 형태이다. ReciPro는 이 적분을 Gauss–Legendre 구적법으로 수치적으로 계산한다(피적분 함수가 전방으로 날카롭게 피크를 이루므로, 극각을 산란 벡터 크기의 등비 구간으로 분할하여 해상한다). STEM 환형 검출기에 들어오는 TDS나 EBSD의 후방 산란 TDS를 나타낼 때는 **같은 피적분 함수**를 검출기의 각도 범위(환형 영역 또는 후방 반구)로 제한하여 적분한다.

!!! note "비등방성 원자 변위 파라미터를 가진 원자"
    고윳값 문제의 흡수에는 위 적분의 $\mathbf g$와 $\mathbf h$를 $\pm\mathbf G/2$ ($\mathbf G=\mathbf g-\mathbf h$)로 바꾼 국소 형식을 사용하므로, 값은 $\mathbf G$에만 의존한다. 여기서 $M_k$는 스칼라이다. 비등방성 변위 텐서 $\mathbf U_k$를 가진 원자에 대해, 평행 빔 (SAED), HRTEM, 세차 (PED), CBED, STEM 계산은 대신 모든 산란 벡터에 텐서를 그대로 사용한다. 원자 $k$의 기여는 Debye–Waller 인자를 포함하여

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    이다. 값은 $\mathbf G$뿐 아니라 입사 방향에도 의존한다. PED에서는 입사 방향마다 계산하며, 평균한 반사에 표시되는 $U'_g$는 세차 축에서의 값이다. CBED에서는 원판 안에서 입사 방향이 바뀌므로, 원판 중심의 내부 입사 방향 주위에 8 mrad 간격의 노드를 두어 값을 구하고 각 방향으로 쌍선형 보간한다 (20 keV와 200 keV, 반각 30 mrad까지의 시험에서 반사 세기의 상대 RMS 차이는 방향마다 계산한 값에 대해 0.001 % 미만). 원판 중심에서 60°를 넘는 방향과, 노드 표가 1 GiB를 넘을 때의 모든 방향은 그 방향에서 직접 계산한다. CBED의 **반사점 세부정보**의 $U'_g$는 원판 중심의 값이다. CBED의 dressed tail 빔 선택은 이전의 흡수를 그대로 쓴다. STEM의 방법이 **입사 방향별**이면 프로브 중심의 내부 입사 방향 주위의 같은 노드로부터 수렴 빔의 각 방향의 전파에 쓰는 흡수를 구한다 (석영 [123], 20 keV, 반각 15 mrad의 시험에서 이미지는 방향마다 계산한 값과 0.0001 % 미만의 차이). STEM의 방법이 **행렬 공유**이면 이 흡수 퍼텐셜을 사용하지 않는다 ([STEM 계산](stem.md#shared-matrix) 참조). 환형 TDS 신호의 검출기 커널에도 모든 산란 벡터에 텐서를 그대로 사용한다 (v.4.957 이전에는 $\mathbf G$ 방향의 스칼라 $M_k$를 사용). EDX 이온화 커널에서는 원자 변위가 $\mathbf G$의 Debye–Waller 인자로만 들어가므로, $\mathbf G$ 방향의 스칼라로 정확히 계산된다. **옵션 ▸ 흡수에 원자 변위 텐서를 그대로 사용**을 끄면 v.4.954 이전 (CBED와 STEM은 v.4.955 이전)의 흡수와 같이 $\mathbf G$ 방향의 스칼라 $M_k$를 적분 전체에 사용한다. STEM의 방법이 **입사 방향별**이면 검출기 커널도 v.4.957 이전의 형태가 된다. 그 형태는 열적으로 변위한 퍼텐셜의 분산이 아니므로, 비등방성이 강한 원자에서는 흡수 행렬에 물리적이지 않은 음의 고윳값이 나타날 수 있다. 이 설정은 다른 계산(EBSD, ALCHEMI, 기쿠치 선, STEM의 EDX 이온화 커널, 그리고 항상 변위 텐서를 사용하는 STEM **행렬 공유** 방법)과 운동학적 **반사점 세부정보**의 $U'_g$에는 작용하지 않는다. Spot ID의 동역학적 정밀화는 CBED 계산을 사용하므로 이 설정을 따른다. 모든 사이트의 변위 파라미터가 등방성인 결정에서는 두 경우의 값이 같다.

피적분 함수의 $f_{e,k}$는 두 출처로 구성한다. **$Z = 1\text{–}86$의 중성 원자**에서는 $0 \le s \le 6$ Å⁻¹ 구간에 **Temari** dataset-factors v2.0.0([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415). [산란 인자 페이지](../a2-beam-interaction/scattering-factor.md) 참조)의 제일원리 $f_e$를, $s = 6$ Å⁻¹ 너머에서는 **Mott–Bethe 관계식**을 Waasmaier–Kirfel X선 인자 $f_0(s)$로 직접 계산한 값을 쓴다. **6 Å⁻¹ 너머는 Temari의 계산값이 아니다.** 두 부분은 $s = 6$ Å⁻¹에서 값을 맞추지 않고 잇는다(그곳의 불연속은 Si·Fe·Au에서 0.005–0.041 %). dataset-factors v2.0.0이 수록하지 않은 $Z = 87\text{–}98$에서는 낮은 $s$ 쪽에 **Peng 5-가우스 근사**를 쓰고, $1.5$ 와 $2.5$ Å⁻¹ 사이에서 같은 Mott–Bethe 꼬리로 매끄럽게 보간한다. 이온을 할당한 원자도 여기서는 중성 원자의 산란 인자를 쓴다. 메인 창의 **옵션 ▸ 이온 산란 인자 사용**을 켜도 마찬가지이며, 이 옵션으로 바뀌는 것은 탄성 계수 $U_g$뿐이다. 애초에 꼬리가 필요한 것은 가우스 합이 $s \gtrsim 2$ Å⁻¹를 넘으면 실제 산란 인자보다 훨씬 빨리 감소하며(가우스 꼬리는 지수적으로 소멸하지만 실제 $f_e$는 $1/s^2$ 꼬리를 가짐), $s$가 $k_{vac}$ 수준(200 kV에서 약 40 Å⁻¹)에 이르는 후방 산란에서는 여러 자릿수의 과소평가가 되기 때문이다. $f_0(s)$는 $[0, Z]$로 제한한다. 일부 적합 형식이 적합 범위 밖에서 발산하기 때문이다.

!!! note "Mott–Bethe 꼬리의 기여"
    $s = 6$ Å⁻¹ 너머의 부분은 $f'(0)$의 1.5–4.7 %를 차지한다(80–300 kV, $B = 0.3\text{–}1.0$ Å², Si·Fe·Au, $|\mathbf g|/2 \le 25$ nm⁻¹. 20 kV에서는 1.3–3.7 %). 꼬리 모형을 바꿔도 $f'$의 변화는 $f'(0)$의 0.04–0.43 %에 그친다. 6 Å⁻¹ 이하를, 1.5–2.5 Å⁻¹에서 Mott–Bethe 꼬리로 매끄럽게 보간한 Peng 근사에서 Temari로 바꾼 효과는 $f'$에서는 $f'(0)$의 0.06–0.27 %, 시뮬레이션 관측량(CBED·STEM·HRTEM)에서는 최대 0.45 %이다(상대 L2 노름. Si·Au·석영·흑연·Fe₃O₄, 80–300 kV, $B = 0.3\text{–}1.0$ Å², STEM과 HRTEM은 두께 10 nm와 20 nm, CBED는 20–100 nm). Temari 표는 계산값이며 인증된 오차 상한을 주장하지 않는다(`certification_status = not_certified`).

!!! note
    $f_e$가 가우스 함수의 합으로만 주어지면 이 적분은 가우스 함수의 이중 합으로 나타내는 해석해를 갖는다. 이전 버전의 ReciPro는 이 해를 흡수 산란 인자로 사용했다. 높은 $s$ 영역의 꼬리를 포함하는 현재의 $f_e$에는 기존 가우스 식을 적용할 수 없어 수치 적분을 사용한다. 순수한 가우스 합의 경우 해석해와 비교해 수치 적분을 검증했다.

계수 $U^{C}$와 $U'$는 [부록 A3](index.md)의 구조 행렬 $\mathbf A$의 원소이다.

---

## 고유해에서 회절 강도까지

구조 행렬을 대각화하면 ([부록 A3](index.md) 참조) 고유값 $\lambda^{(j)}$와 블로흐파 진폭 $C_{\mathbf g}^{(j)}$를 얻는다. 시료 두께 $t$에서 출사면의 파동 진폭 — **투과 계수** $T_{\mathbf g}$ — 은 다음과 같다:

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

또는, 성분별로,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : 각 블로흐파의 가중 (여기) 계수로, 입사면의 경계 조건에 의해 결정된다.
- $t$ : 시료 두께.

따라서 빔 $\mathbf g$의 회절 강도는 다음과 같다.

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## 평행빔 SAED 계산 { #parallel-beam-saed }

일반적인 SAED (선택 영역 전자 회절)는 단일 입사 방향을 갖는 **평행빔 회절**로 취급된다. CBED와 달리, 수렴 조리개 내부의 많은 $\mathbf K$ 점을 주사하지 않는다. 현재의 결정 방위와 가속 전압이 하나의 입사 파동벡터 $\mathbf k_0$를 정의하며, ReciPro는 이 조건에서 각 반사 $\mathbf g$의 위치와 강도를 평가한다.

계산은 다음과 같이 구성할 수 있다.

1. 결정 방위, 가속 전압, 파장, 카메라 길이, 검출기 기하를 사용하여 진공 입사 파동벡터 $\mathbf k_{vac}$와 검출기 평면을 정의한다.
2. 평균 내부 퍼텐셜 $U_0$로부터 굴절 보정을 적용하여 결정 기준 파동벡터 $\mathbf k_0$를 얻는다.
3. 후보 역격자 벡터 $\mathbf g$를 열거하고, $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$나 여기 오차 $S_g$와 같은 양을 통해 에발트 구로부터의 거리를 평가한다.
4. 선택한 강도 모드를 사용하여 각 반사의 강도를 계산한다.
5. $\mathbf k_0+\mathbf g$의 방향을 검출기 평면에 투영하여 회절 스폿으로 그린다.

ReciPro의 SAED 모드는 주로 다음의 강도 모델을 제공한다.

| 모드 | 계산 | 일반적 용도 |
|------|-------------|-------------|
| 여기 오차만 | 반사가 에발트 구에 얼마나 가까운지만으로 강도를 추정한다. 구조 인자는 사용하지 않는다. | 스폿 위치와 정대축 기하의 빠른 점검. |
| 운동학적 + 여기 오차 | $\lvert F_{\mathbf g}\rvert^2$를 여기 오차 감쇠와 함께 사용한다. 다중 산란은 포함하지 않는다. | 얇은 시료, 약한 회절, 소광 규칙 점검. |
| 동역학적 이론 | 이 페이지의 블로흐파 코어를 사용하여 $T_{\mathbf g}(t)$를 얻고 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$로 설정한다. | 두께 의존성, 다중 산란, 강한 전자 회절 반사. |

충실 구 단면이나 가우스 스폿과 같은 역격자점 표시 모드는 주로 그리기 프로파일을 제어한다. 동역학적 이론 모드에서는 물리적 반사 강도가 블로흐파 값 $|T_{\mathbf g}|^2$에 의해 결정되며, 그 강도가 이어서 선택한 표시 프로파일에 할당된다.

PED는 이 평행빔 SAED 계산을 세차 방향에 대해 적분한 것으로 볼 수 있으며, CBED는 회절 디스크 내부에 많은 입사 방향을 배열한 것으로 볼 수 있다.

---

## 평균 내부 퍼텐셜과 굴절

전자가 진공에서 결정으로 들어갈 때, 평균 내부 퍼텐셜 $U_0$가 결정 내부의 기준 파동벡터를 약간 변화시킨다. 표면에 평행한 성분은 경계 조건에 의해 고정되므로, 진공 파동벡터 $\mathbf k_{vac}$와 결정 기준 파동벡터 $\mathbf k_0$는 다음과 같이 쓸 수 있다:

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

여기서 $x$는 표면 법선을 따른 보정이다. 이는 다음으로부터 얻어진다:

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

이 굴절된 $\mathbf k_0$는 [개요 페이지](index.md)에서 $P_g$, $Q_g$, 여기 오차, 구조 행렬 $\mathbf A$를 평가할 때 사용된다. 흡수 퍼텐셜은 또한 $\mathbf g=\mathbf 0$ 성분 $U'_0$를 가지며, 이는 결정을 통과하여 전파되는 파동에 대한 공통 평균 감쇠로 작용한다.

---

## 빔 선택

블로흐파 계산은 무한히 많은 역격자 벡터를 포함할 수 없으므로, ReciPro는 유한한 빔 집합 $\{\mathbf g\}$를 선택한다. 순위 지정 양은

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

이며, $R_{\mathbf g}$가 더 작은 빔이 먼저 포함된다. 이는 짧은 역격자 벡터를 가지면서 동시에 에발트 구에 가까운 빔을 선호한다.

순위는 제한된 후보에만 적용된다. 후보는 에발트 구에 가까운지의 조건을 통과한 반사를 원점에서 바깥쪽으로 모은 것으로, 많아도 약 $8N$개이다. $N$개의 빔에는 입사빔이 포함되며, 기본적으로 선택 경계에서 점수 차이가 허용 오차 이내인 빔은 모두 포함하므로 $N$을 넘을 수 있다. $N$을 늘리면 후보 수의 상한은 커지지만 가까움의 조건은 완화되지 않으므로, 서로 다른 $N$을 비교해도 이 조건의 영향은 드러나지 않는다. 같은 결정이라도 다른 격자로 기술하면(예: F 격자를 P1로) 이 조건과 탐색이 모두 달라져 기저가 바뀔 수 있다. STEM은 다른 규칙을 사용한다. [9.2. STEM 시뮬레이션](../../9-hrtem-stem-simulator/2-stem-simulation.md)을 참조하라.

실제 계산에서는, 블로흐파의 지정 개수를 증가시킬 때 강도나 이미지가 얼마나 변하는지 점검하는 것이 중요하다. 강한 정대축 조건과 HOLZ 선의 세부가 있는 CBED 패턴은 수백 개의 빔을 필요로 할 수 있는 반면, 정대축에서 벗어난 조건은 더 적은 빔으로 수렴할 수 있다.

---

## 솔버 선택

유한한 빔 집합이 선택된 후, ReciPro는 주로 투과 계수를 얻기 위한 두 가지 동등한 방법을 사용한다.

| 방법 | 특징 | 사용하는 계산 |
|--------|---------|-------------|
| 고유값 방법 | 구조 행렬 $\mathbf A$를 대각화하여 고유값 $\lambda^{(j)}$와 고유벡터 $C_{\mathbf g}^{(j)}$를 얻는다. 두께 의존성은 그 후 $e^{2\pi i\lambda^{(j)}t}$를 통해 평가된다. | SAED, PED, HRTEM, ALCHEMI, EBSD, **입사 방향별**로 계산하는 STEM, **솔버**를 **Eigenproblem**으로 설정한 CBED |
| 행렬 지수 방법 | 고유분해를 명시적으로 사용하지 않고 산란 행렬 $\exp(2\pi i\mathbf A t)$를 직접 평가한다. | **솔버**를 **Auto**(기본값) 또는 **Matrix exponential**로 설정한 CBED |

두 방법 모두 동일한 Bethe 방정식을 푼다. 어느 방법을 쓰는지는 계산의 종류에 따라 정해지며, CBED에서만 **솔버**로 선택할 수 있다. 네이티브 라이브러리를 사용할 수 있으면 그것을 쓰고, 그렇지 않으면 관리되는 .NET 루틴을 쓴다. 후자의 경우 CBED의 **Auto**는 고유값 방법을 사용한다. STEM의 기본값인 **행렬 공유**는 두 방법을 모두 쓰지 않고, 파동을 원자층에 차례로 통과시켜 계산한다([계산 방법](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) 참조).

---

## 수렴 점검

동역학적 계산에서는, 기저가 충분히 큰지 점검하는 것이 공식 자체만큼이나 중요하다. 유용한 진단량은 빔 개수를 $N-\Delta N$에서 $N$으로 증가시켰을 때의 상대적 변화이다:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

STEM의 경우, 이를 검출기 각도 설정과 함께 점검하라. CBED의 경우, 디스크 내부와 HOLZ 선을 살펴보라. EBSD의 경우, master pattern에서 기쿠치 밴드 폭과 배경을 추가로 비교하라. 이는 수치적 수렴을 시뮬레이션 결과에서 보이는 물리적 특징과 연결한다.

---

## 같이 보기

- [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)
- [7.1. SAED 시뮬레이션](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 시뮬레이션](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 회절 시뮬레이터](../../7-diffraction-simulator/index.md)
