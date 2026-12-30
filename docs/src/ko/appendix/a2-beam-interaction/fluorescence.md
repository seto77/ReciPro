# 형광

X선 **광흡수**가 내각 전자를 방출시키면([감쇠 및 수송](attenuation-transport.md) 참조), 공공이 남는다. 외각 전자가 이를 채울 때 **특성 X선 광자**(형광)나 두 번째 전자(**오제**(Auger) 과정)가 방출된다. **형광** 탭은 특성 X선의 에너지와 대략적인 상대 강도를 보여 준다(X선 전용).

![형광 (X선)](../../../assets/cap-ko-auto/FormBeamInteraction-xray-fluorescence.png)

---

## 특성선

방출되는 광자 에너지는 **두 결합 에너지의 차이**이고,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

따라서 원소에 고유하다:

- **K선** — $K$ 껍질의 공공이 $L$($K\alpha$) 또는 $M$($K\beta$)에서 채워진다.
- **L선** — $L$ 껍질의 공공이 $M$/$N$($L\alpha$, $L\beta$, …)에서 채워진다.

선택 규칙에 따라 어떤 전이가 전기 쌍극자 전이로 허용되는지가 정해진다(더 약한 금지선, 다중극선, 위성선도 실제로 존재한다). 선의 에너지는 **모즐리의 법칙**(Moseley's law)을 따르며, 차폐된 수소형 근사에서는

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

여기서 $\sigma$는 차폐 상수이다. $K\alpha$($n_2{=}2\to n_1{=}1$, $\sigma\approx1$)의 경우 이는 $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$로 단순화된다. 에너지는 $Z$에 따라 증가하고 화학 상태에는 약하게만 의존하므로, 원소 식별(EDX/WDX)의 기초가 된다.

---

## 형광 수율

복사 완화와 오제 완화 사이의 경쟁은 **형광 수율**로 표현되며

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

이는 공공이 특성 X선을 방출하면서 붕괴할 확률이다($\Gamma_r$, $\Gamma_a$는 각각 복사 및 오제 전이율).

- **가벼운 원소**에서는 오제 채널이 우세하여 $\omega_K$가 작다(C, N, O의 경우 1% 훨씬 아래). 그래서 EDX로 검출하기 어렵다.
- **무거운 원소**에서는 복사 채널이 우세하여 $\omega_K$가 1에 가까워진다.

나머지는 오제 전자를 방출할 확률인 **오제 수율** $a = 1-\omega$이다. 복사 채널 내에서 특정 선 $\ell$(예: $K\alpha_1$ 또는 $K\beta_1$)이 차지하는 비율은 그 선의 **분기비**이다.

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro는 각 원소에 대해 $\omega_K$와 가장 강한 선을 나열한다. 이 목록은 각 껍질의 이온화 단면적을 고려하지 않으므로, 그 선이 실측 스펙트럼에서도 가장 강하다고는 할 수 없다.

---

## 미리 보기가 모델링하는 것과 하지 않는 것

**EDX 방출선** 그래프는 각 특성선을 그 광자 에너지 위치에 막대로 그리며, 높이는 다음에 비례한다

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

이는 선을 식별하고 피크 위치를 비교하기 위한 **정성적** 미리 보기이며, 조성의 정량에는 쓸 수 없다. 정량에 필요한 다음 요소들은 생략한다:

- 입사 에너지가 공공을 생성하는 데 필요한 **흡수단 위**에 실제로 있는지 여부 — 현재 에너지에서 여기할 수 없더라도 선은 그려진다;
- **여기 단면적**(선택한 에너지에서 입사빔이 공공을 얼마나 효율적으로 생성하는지);
- 시료 내부에서 방출된 광자의 **자체 흡수**(매트릭스 효과);
- **검출기 효율**과 분해능.

---

## 미리 보기에서 정량화로

EDX와 XRF로 정량 분석을 하려면 여기 단면적, 검출기 응답, 그리고 시료 내의 흡수와 이차 형광에 대한 보정이 필요하다. 전자로 여기하는 EDX에서 **ZAF 보정**은 원자 번호 효과($Z$), 흡수($A$), 이차 **형광**($F$)을 고려한다. 원소 $i$가 방출하는 선 $\ell$의 측정 강도를 결정하는 주요 인자는 다음과 같다.

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

여기서 $C_i$는 농도, $\Phi_0$는 입사 플럭스, $\sigma_\text{ion}$은 이온화 단면적, $\omega$는 형광 수율, $p_{\ell\mid X}$는 분기비, $\epsilon$는 검출기 효율, $A_\text{matrix}$는 흡수/이차 형광 보정이다. ReciPro의 미리 보기는 $C_i\,p_{\ell\mid X}\,\omega$ 부분만 사용한다.

---

## 참고

- [감쇠 및 수송](attenuation-transport.md) — 광흡수, 공공을 생성하는 흡수단.
- [원자 산란 인자](scattering-factor.md) — 산란에서 보이는, 동일한 속박 전자.
- [3. 빔 상호작용 → 형광 탭](../../3-beam-interaction.md#fluorescence-tab)
