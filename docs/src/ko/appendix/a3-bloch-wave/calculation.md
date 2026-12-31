# 동역학적 계산 (공통 코어)

이 페이지에서는 ReciPro의 회절 및 결상 시뮬레이터가 공유하는 **블로흐파(Bethe) 동역학적 산란 코어**를 설명한다. 각 방법별 프로토콜은 다음 페이지에서 설명한다:

- [평행빔 SAED](#parallel-beam-saed)
- [HRTEM 결상](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

기저 이론에 대해서는 [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)을 참조하라.

---

## 상수

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : 상대론적 보정 인자; $E$ : 가속 전압; $m_0$, $m$ : 전자의 정지 질량과 상대론적 질량.
- $\Omega$ : 단위 격자 부피.
- $k_{vac}$ : 진공 중 전자의 파수.

---

## 탄성 산란에 대한 결정 퍼텐셜

부록 A2의 위상 규약을 따른다. 아래 식에서 행 $\mathbf g$와 열 $\mathbf h$에 대해 $\mathbf g-\mathbf h$를 쓴다. 위치 $\mathbf r_k$에 있는 원자 $k$의 점유율을 $o_k$라 하면 탄성 산란에 대한 결정 퍼텐셜의 푸리에 계수는 다음과 같다.

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

중성 원자의 **원자 산란 인자**에는 기본적으로 Kirkland 모델을 사용한다. $q_K=|\mathbf g|=2s$로 놓고 원소별 계수 $a_i,b_i,c_i,d_i$를 쓰면 다음과 같다.

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Kirkland 계수에 $q_K$를 Å⁻¹ 단위로 넣으면 $f_k$는 Å 단위로 나온다. 가우스 함수 5개를 쓰는 Peng 근사식(이온에서는 유한한 부분)은 다음과 같다.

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
    회절 시뮬레이터의 **반사점 세부정보** 테이블에 표시되는 $U_{\mathbf g}$ 와 $V_{\mathbf g}$ 값은 상대론적 인자 $\gamma$가 적용되기 *이전*의 원시 값이다.

---

## 흡수 퍼텐셜 (열 확산 산란)

열 확산 산란 (TDS)을 설명하는 허수 (흡수) 퍼텐셜은

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

이고, **흡수 산란 인자**는 탄성 산란 인자 $f_e$를 Ewald 구면 위에서 합성곱하는 적분

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

이다. 여기서 $\mathbf K$는 *산란된* 파수 벡터로서 구면 $|\mathbf K| = k_{vac}$ 위를 달리며 $\mathrm d\Omega$는 그 입체각 요소이다. 산란 벡터 $\mathbf K-\mathbf k_{vac}$로 나타내면 두 인수는 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 와 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$ 이다. ReciPro는 이 적분을 Gauss–Legendre 구적법으로 수치적으로 계산한다. STEM 환형 검출기에 들어오는 TDS나 EBSD의 후방 산란 TDS를 나타낼 때는 **같은 피적분 함수**를 검출기의 각도 범위(환형 영역 또는 후방 반구)로 제한하여 적분한다.

!!! note "비등방성 원자 변위 파라미터를 가진 원자"
    고윳값 문제의 흡수에는 위 적분의 $\mathbf g$와 $\mathbf h$를 $\pm\mathbf G/2$ ($\mathbf G=\mathbf g-\mathbf h$)로 바꾼 국소 형식을 사용하므로, 값은 $\mathbf G$에만 의존한다. 비등방성 변위 텐서 $\mathbf U_k$를 가진 원자에 대해, 평행 빔 (SAED), HRTEM, 세차 (PED), CBED, STEM 계산은 모든 산란 벡터에 스칼라 $M_k$ 대신 텐서를 그대로 사용한다. 원자 $k$의 기여는 Debye–Waller 인자를 포함하여

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    이다. 값은 $\mathbf G$뿐 아니라 입사 방향에도 의존한다.

    - **PED** : 입사 방향마다 계산한다. 평균한 반사에 표시되는 $U'_g$는 세차 축에서의 값이다.
    - **CBED**와 STEM의 **입사 방향별** 방법 : 8 mrad 간격의 입사 방향에 대해 계산하고 그 사이를 보간한다. 시험에서 방향마다 계산한 값과의 차이는 CBED의 반사 세기(상대 RMS)에서 0.001 % 미만, STEM 이미지에서 0.0001 % 미만이었다. CBED의 **반사점 세부정보**의 $U'_g$는 원판 중심의 값이다.
    - STEM의 **입사 방향별** 방법의 검출기 커널 : 환형 TDS 신호의 커널에도 텐서를 사용한다. EDX 이온화 커널에서는 원자 변위가 $\mathbf G$의 Debye–Waller 인자로만 들어가므로, $\mathbf G$ 방향의 스칼라로 정확히 계산된다.
    - STEM의 **행렬 공유** 방법 : 이 흡수 퍼텐셜을 사용하지 않으며, 항상 변위 텐서를 사용한다([STEM 계산](stem.md#shared-matrix) 참조).

    **옵션 ▸ 흡수에 원자 변위 텐서를 그대로 사용**을 끄면 $\mathbf G$ 방향의 스칼라 $M_k$를 적분 전체(와 STEM의 **입사 방향별** 방법의 검출기 커널)에 사용한다. 그 형태는 열적으로 변위한 퍼텐셜의 분산이 아니므로, 비등방성이 강한 원자에서는 흡수 행렬에 물리적이지 않은 음의 고윳값이 나타날 수 있다. 이 옵션은 EBSD, ALCHEMI와 기쿠치 선, STEM의 **행렬 공유** 방법, EDX 이온화 커널, 운동학적 **반사점 세부정보**의 $U'_g$를 바꾸지 않는다. **입사 방향별**의 EDX 맵은 프로브의 전파를 통해 바뀐다.

피적분 함수의 탄성 산란 인자 $f_{e,k}$는 다음과 같다.

- **$Z = 1\text{–}86$의 중성 원자** : $0 \le s \le 6$ Å⁻¹에서는 **Temari** dataset-factors v2.0.0([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415). [산란 인자 페이지](../a2-beam-interaction/scattering-factor.md) 참조)의 제일원리 $f_e$를, $s = 6$ Å⁻¹ 너머에서는 **Mott–Bethe 관계식**을 Waasmaier–Kirfel X선 인자 $f_0(s)$로 직접 계산한 값을 쓴다. 경계에서의 불연속은 Si·Fe·Au에서 0.005–0.041 %이다.
- **$Z = 87\text{–}98$** : 낮은 $s$ 쪽에 **Peng 5-가우스 근사**를 쓰고, $1.5$ 와 $2.5$ Å⁻¹ 사이에서 Mott–Bethe 관계식으로 매끄럽게 이어 준다.
- **이온을 할당한 원자** : 메인 창의 **옵션 ▸ 이온 산란 인자 사용**을 켜도 중성 원자의 산란 인자를 쓴다. 이 옵션으로 바뀌는 것은 탄성 계수 $U_g$뿐이다. 적분을 지배하는 큰 각도의 산란에서는 이온의 전하가 아니라 원자핵의 전하가 작용한다.

높은 $s$에서 Mott–Bethe 관계식을 쓰는 것은 가우스 합이 $s \gtrsim 2$ Å⁻¹를 넘으면 실제 $f_e$($1/s^2$로 감소)보다 훨씬 빨리 감소하기 때문이다. 후방 산란에서는 $s$가 $k_{vac}$ 수준(200 kV에서 약 40 Å⁻¹)에 이르므로, 가우스 합만으로는 산란 인자를 여러 자릿수나 과소평가하게 된다.

!!! note "Mott–Bethe 꼬리의 기여"
    $s = 6$ Å⁻¹ 너머의 부분은 $f'(0)$의 1.3–4.7 %를 차지한다(Si·Fe·Au, 20 kV와 80–300 kV). 이 부분의 산란 인자 모형을 바꿔도 $f'$의 변화는 $f'(0)$의 0.04–0.43 %에 그친다. Temari 표는 계산값이며 인증된 오차 상한 없이 공개되어 있다.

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

일반적인 SAED (선택 영역 전자 회절)는 단일 입사 방향을 갖는 **평행빔 회절**로 취급되며, 다음과 같이 계산한다.

1. 결정 방위, 가속 전압, 파장, 카메라 길이, 검출기 기하를 사용하여 진공 입사 파동벡터 $\mathbf k_{vac}$와 검출기 평면을 정의한다.
2. 평균 내부 퍼텐셜 $U_0$로부터 굴절 보정을 적용하여 결정 기준 파동벡터 $\mathbf k_0$를 얻는다.
3. 후보 역격자 벡터 $\mathbf g$를 열거하고, $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$나 여기 오차 $S_g$와 같은 양을 통해 에발트 구로부터의 거리를 평가한다.
4. 선택한 강도 모드를 사용하여 각 반사의 강도를 계산한다([7.1. SAED 시뮬레이션](../../7-diffraction-simulator/1-saed-simulation.md#강도-계산) 참조). **동역학 이론**은 이 페이지의 블로흐파 코어로 구한 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$를 사용한다.
5. $\mathbf k_0+\mathbf g$의 방향을 검출기 평면에 투영하여 회절 스폿으로 그린다.

PED에서는 이 계산을 세차의 모든 입사 방향에 대해 반복하고 강도를 적분한다.

---

## 평균 내부 퍼텐셜과 굴절

전자가 진공에서 결정으로 들어갈 때, 평균 내부 퍼텐셜 $U_0$가 파수를 약간 변화시킨다. 표면에 평행한 성분은 경계 조건에 의해 고정되므로, 진공 파동벡터 $\mathbf k_{vac}$와 결정 기준 파동벡터 $\mathbf k_0$는 다음과 같이 쓸 수 있다:

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

여기서 $x$는 표면 법선을 따른 보정이다. 이는 다음으로부터 얻어진다:

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

이 $\mathbf k_0$는 [개요 페이지](index.md)에서 $P_g$, $Q_g$, 여기 오차, 구조 행렬 $\mathbf A$를 평가할 때 사용된다. 흡수 퍼텐셜은 또한 $\mathbf g=\mathbf 0$ 성분 $U'_0$를 가지며, 이는 결정을 통과하여 전파되는 파동에 대한 공통 평균 감쇠로 작용한다.

---

## 빔 선택

블로흐파 계산에 쓰는 유한한 빔 집합 $\{\mathbf g\}$는 다음 값이 작은 순서로 선택한다.

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

이 값은 역격자 벡터가 짧으면서 동시에 에발트 구에 가까운 빔일수록 작다. STEM 시뮬레이션에서는 빔을 다른 방법으로 선택한다 ([9.2. STEM 시뮬레이션](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

후보는 에발트 구에 가까운지의 조건을 통과한 반사를 원점에서 바깥쪽으로 모은 것으로, 많아도 약 $8N$개이다. $N$은 입사빔을 포함한 지정 빔 개수이다. 기본적으로 선택 경계에서 점수 차이가 허용 오차 이내인 빔은 모두 포함하므로 $N$을 넘을 수 있다. $N$을 늘려도 가까움의 조건은 완화되지 않으므로, 서로 다른 $N$을 비교해도 이 조건의 영향은 드러나지 않는다. 같은 결정이라도 다른 격자로 기술하면(예: F 격자를 P1로) 빔 집합이 바뀔 수 있다. STEM은 다른 규칙을 사용한다. [9.2. STEM 시뮬레이션](../../9-hrtem-stem-simulator/2-stem-simulation.md)을 참조하라.

강한 정대축 조건과 HOLZ 선의 세부가 있는 CBED 패턴은 수백 개의 빔을 필요로 할 수 있는 반면, 정대축에서 벗어난 조건은 더 적은 빔으로 수렴할 수 있다.

---

## 솔버 선택

투과 계수는 동일한 Bethe 방정식을 푸는 두 방법 중 하나로 구한다.

| 방법 | 특징 | 사용하는 계산 |
|--------|---------|-------------|
| 고유값 방법 | 구조 행렬 $\mathbf A$를 대각화하여 고유값 $\lambda^{(j)}$와 고유벡터 $C_{\mathbf g}^{(j)}$를 얻는다. 두께 의존성은 그 후 $e^{2\pi i\lambda^{(j)}t}$를 통해 평가된다. | SAED, PED, HRTEM, ALCHEMI, EBSD, **입사 방향별**로 계산하는 STEM, **솔버**를 **Eigenproblem**으로 설정한 CBED |
| 행렬 지수 방법 | 산란 행렬 $\exp(2\pi i\mathbf A t)$를 직접 평가한다. | **솔버**를 **Auto**(기본값) 또는 **Matrix exponential**로 설정한 CBED |

CBED의 **Auto**는 일부 조건에서 고유값 방법으로 전환한다([7.3. CBED 시뮬레이션](../../7-diffraction-simulator/3-cbed-simulation.md) 참조). STEM의 기본값인 **행렬 공유**는 두 방법을 모두 쓰지 않고, 파동을 원자층에 차례로 통과시켜 계산한다([계산 방법](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) 참조).

---

## 수렴 점검

빔 집합이 충분히 큰지 확인하려면, 빔 개수를 $N-\Delta N$에서 $N$으로 증가시켰을 때의 상대적 변화를 살펴본다:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

STEM의 경우 검출기 각도 범위별 이미지 강도를, CBED의 경우 디스크 내부와 HOLZ 선을, EBSD의 경우 마스터 패턴의 기쿠치 밴드 폭과 배경을 비교하라.

---

## 같이 보기

- [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)
- [7.1. SAED 시뮬레이션](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 시뮬레이션](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 회절 시뮬레이터](../../7-diffraction-simulator/index.md)
