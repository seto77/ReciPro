# 구조 인자

**구조 인자**는 단위 격자 안의 모든 원자가 산란한 파를 위상을 고려하여 더한 것이다. **반사** 탭은 그 실수부와 허수부, 모듈러스, 모듈러스의 제곱을 나열한다(`F_real`, `F_inv`, $\lvert F\rvert$, $F^2$).

=== "X-ray"
    ![반사 — X-ray](../../../assets/cap-ko-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![반사 — electron](../../../assets/cap-ko-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![반사 — neutron](../../../assets/cap-ko-auto/FormBeamInteraction-neutron-reflections.png)

---

## 단위 격자에 걸친 간섭

반사 $\mathbf g = (hkl)$ 의 구조 인자는 원자 인자들의 결맞은 합이며, 각 원자의 분율 위치 $\mathbf r_j = (x_j,y_j,z_j)$ 에서 오는 위상으로 가중된다:

$$F_{\mathbf g} = \sum_{j} o_j\, f_j(s,E)\, T_j(\mathbf g)\, \exp\!\left(-2\pi i\,(h x_j + k y_j + l z_j)\right).$$

- $o_j$ : 자리 **점유율**(occupancy, 분율값, 부분 또는 혼합 점유의 경우).
- $f_j(s,E)$ : 현재 빔에 대한 원자 $j$ 의 원자 산란 인자 — ReciPro의 [위상 규약](index.md#phase-convention)에서 X선의 경우 $f_0+f'-if''$, 전자의 경우 $f_e$, 중성자의 경우 $b$.
- $T_j(\mathbf g)$ : 디바이-월러 인자(아래 참조).

운동학적 강도는 모듈러스의 제곱에 비례한다:

$$I_{\mathbf g} \;\propto\; \lvert F_{\mathbf g}\rvert^2 = F_\text{real}^2 + F_\text{inv}^2 .$$

원자 인자가 순수 실수일지라도, 비중심대칭 구조(또는 이동된 원점)에서는 $F_{\mathbf g}$ 가 일반적으로 복소수이다. X선 이상 분산(복소 $f$)과 복소 중성자 산란 길이는 추가적인 허수 기여를 더한다. `F_inv` 가 *모든* 반사에 대해 0이 되는 것은 구조가 중심대칭이고 원점이 대칭 중심에 있으며 모든 인자가 실수일 때뿐이다.

---

## 디바이-월러 인자

원자는 평형 자리 주위로 진동하여 산란 밀도를 번지게 하고 고각 인자를 감소시킨다. 등방성 운동의 경우,

$$T_j = \exp\!\left(-B_j\, s^2\right), \qquad B_j = 8\pi^2\langle u_j^2\rangle,$$

여기서 $\langle u_j^2\rangle$ 는 산란 방향을 따른 평균 제곱 변위이고 $B_j$ 는 등방성 변위 파라미터(Å²)이다. 비등방성 운동은 이를 다음으로 일반화한다

$$T_j = \exp\!\left(-2\pi^2\,\mathbf g^{\mathsf T}\!\mathbf U_j\,\mathbf g\right),$$

여기서 $\mathbf U_j$ 는 변위 텐서이고 $\mathbf g$ 는 역격자 벡터($|\mathbf g|=1/d$, $Q=2\pi\lvert\mathbf g\rvert$ 가 아님)이다. 디바이 고체의 경우 평균 제곱 변위 자체가 온도 $T$, 원자 질량 $M$, 디바이 온도 $\Theta_D$ 의 함수이다,

$$\langle u^2\rangle = \frac{3\hbar^2}{M k_B \Theta_D}\left[\frac14 + \left(\frac{T}{\Theta_D}\right)^2\!\int_0^{\Theta_D/T}\frac{x}{e^x-1}\,dx\right],$$

그래서 $B$ 는 온도에 따라 증가하고 무거운 원자에서는 감소한다. ReciPro는 $B_j$ 를 이 식으로 계산하지 않고, 표로 주어진 또는 입력된 값을 사용한다. 음의 $B_j$ 또는 $U_\mathrm{iso}$ 는 0으로 취급한다. 이방성 텐서에서는 산란 벡터 방향의 값이 음수일 때만, 등가 자리마다 따로 그 값을 0으로 취급한다. 따라서 $T_j$ 는 1을 넘지 않는다. 열진동은 브래그 강도의 일부를 열 확산 산란으로 옮기며, 동역학 이론은 이 손실을 흡수 퍼텐셜로 나타낸다([부록 A3](../a3-bloch-wave/index.md)).

---

## 소광: 체계적 vs 우연적

반사는 서로 다른 두 가지 이유로 **부재**할 수 있다:

- **체계적(공간군) 부재.** 격자 중심화와 병진 성분을 갖는 대칭 요소(나선축, 미끄럼면)는 원자의 종류와 위치에 무관하게 반사의 전체 부류를 *정확히* 사라지게 한다. 이것이 **금지면 숨기기** 뒤에 있는 규칙이다.
- **우연적 준소광.** 특정 구조에서 원자 기여가 우연히 상쇄되는 경우이다. 강도는 작지만 대칭적으로 금지된 것은 아니므로 조성이나 위치가 바뀌면 다시 나타날 수 있으며, 소광 규칙으로 *제거되지 않는다*.

체계적 부재는 대칭으로 관련된 원자들이 산란한 파가 서로 상쇄되는 것이다. 중심화 병진 $\mathbf t_\alpha$ 에 대해 구조 인자는 공통 인자를 갖는다

$$F_{\mathbf g} \propto \sum_\alpha e^{-2\pi i\,\mathbf g\cdot\mathbf t_\alpha},$$

이것은 특정 $hkl$ 에 대해 0이다. 체심 중심화($\mathbf t = \tfrac12,\tfrac12,\tfrac12$)의 경우,

$$1 + e^{-\pi i (h+k+l)} = 0 \quad\Longleftrightarrow\quad h+k+l \ \text{odd}.$$

가장 흔한 체계적 부재는 다음과 같다:

| 대칭 요소 | 부재 조건 | 영향받는 반사 |
|---|---|---|
| $I$ (체심) | $h+k+l$ 홀수 | 모든 $hkl$ |
| $F$ (면심) | $h,k,l$ 혼합 패리티 | 모든 $hkl$ |
| $C$ (저심) | $h+k$ 홀수 | 모든 $hkl$ |
| $2_1$ 나선축 $\parallel b$ | $k$ 홀수 | $0k0$ |
| $a$-미끄럼면 $\perp b$ | $h$ 홀수 | $h0l$ |
| $c$-미끄럼면 $\perp b$ | $l$ 홀수 | $h0l$ |

중심화 조건은 모든 반사에 적용되지만, 나선 및 미끄럼 조건은 해당 축 행 또는 영역(zone)에만 적용되므로 공간군의 진단 지표가 된다.

---

## 프리델 법칙과 그 붕괴

실수(비공명) 산란 인자를 갖는 구조의 경우, 합을 켤레화하고 $\mathbf g$ 의 부호를 뒤집으면 (명료함을 위해 실수 가중치 $o_j T_j$ 를 생략하면) 다음이 직접 성립함을 보일 수 있다

$$F_{-\mathbf g} = \sum_j f_j\, e^{+2\pi i\,\mathbf g\cdot\mathbf r_j} = \left(\sum_j f_j\, e^{-2\pi i\,\mathbf g\cdot\mathbf r_j}\right)^{*} = F_{\mathbf g}^{*}, \qquad\text{hence}\qquad \lvert F_{hkl}\rvert = \lvert F_{\bar h\bar k\bar l}\rvert \quad\text{(Friedel's law).}$$

이때 결정에 반전 중심이 없어도 회절 패턴은 중심대칭을 보인다. **이상 분산은 이 대칭을 깨뜨릴 수 있다.** $f_0+f'$과 $f''$의 기여를 각각 $A_{\mathbf g}$와 $B_{\mathbf g}$로 쓰면 ReciPro의 $f = f_0 + f' - i f''$ 규약에서 $F_{\mathbf g} = A_{\mathbf g} - i B_{\mathbf g}$이고 $F_{-\mathbf g} = A_{\mathbf g}^{*} - i B_{\mathbf g}^{*}$이다. **바이푸트 차이(Bijvoet difference)**는 다음과 같다.

$$\lvert F_{\mathbf g}\rvert^2 - \lvert F_{-\mathbf g}\rvert^2 = -4\,\operatorname{Im}\!\left(A_{\mathbf g}\, B_{\mathbf g}^{*}\right),$$

이 차이가 0이 아닐 필요충분조건은 $A_{\mathbf g}$와 $B_{\mathbf g}$가 모두 0이 아니고 두 값의 위상차가 $\pi$의 정수배가 아닌 것이다. 중심대칭 구조이거나 모든 원자 산란 인자가 하나의 공통 복소수의 실수배이면 이 차이는 사라진다. 바이푸트 차이를 이용하면 비중심대칭 결정의 절대 구조를 결정할 수 있다. `F_inv`가 0이 아니라는 사실만으로는 바이푸트 차이가 있다고 할 수 없다.

---

## 구조 인자에서 분말 강도로

**분말 회절 강도 (브래그-브렌타노 광학계)** 는 무작위로 배향된 다결정을 가정하여 $\lvert F\rvert^2$ 를 상대 분말 강도로 변환한다:

$$I_{hkl} \;\propto\; m_{hkl}\, \lvert F_{hkl}\rvert^2\, L p(\theta),$$

- $m_{hkl}$ : **다중도** — 동일한 $2\theta$ 에서 겹치는 대칭 등가 면의 수(표의 *Multi.* 열).
- $Lp(\theta)$ : 브래그-브렌타노 광학계에 대한 **로런츠-편광** 인자, $Lp = \dfrac{1+\cos^2 2\theta}{\sin^2\theta\,\cos\theta}$ (X선. 전자와 중성자에서는 분자가 1인 로런츠 인자만), 저각 피크를 강하게 증폭한다.

---

## 같이 보기

- [원자 산란 인자](scattering-factor.md) — 합에 들어가는 $f_j$.
- [감쇠 & 수송](attenuation-transport.md) — 산란 사건 사이에 빔에 무슨 일이 일어나는가.
- [3. 빔 상호작용 → 반사 탭](../../3-beam-interaction.md#reflections-tab)
- [부록 A3. 동역학적 회절](../a3-bloch-wave/index.md) — $\lvert F\rvert^2$ (운동학적)으로 더 이상 충분하지 않을 때.
