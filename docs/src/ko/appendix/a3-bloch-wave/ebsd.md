# EBSD 계산

EBSD(전자 후방산란 회절)는 CBED 및 STEM과 동일한 Bethe/블로흐파 코어를 사용하지만, 문제의 설정 방식이 다르다. CBED와 STEM은 **입사빔 문제**이다: 전자파가 시료 외부에서 들어와 출사파를 계산한다. EBSD는 **출사 방향 문제**이다: 시료 내부에서 비탄성 산란을 겪은 전자가 후방산란 전자로 방출되며, 계산은 각 외부 방향으로 얼마만큼의 강도가 빠져나가는지를 묻는다.

ReciPro는 상반 정리를 이용해 이 출사 방향 문제를 일반적인 입사빔 문제로 변환한다. 먼저 방향 공간의 **master pattern**을 계산한 다음, 그 master pattern을 몬테카를로 깊이 / 에너지 / 방향 가중치 및 검출기 기하학과 결합하여 검출기 패턴을 형성한다.

---

## 상반 정리에 의한 재정식화

내부 선원점 $\mathbf r_n$ 에서 외부 방향 $\widehat{\mathbf s}$ 으로의 진폭을 직접 계산한다면, 모든 선원점마다 별도의 산란 문제가 필요하게 된다. 이는 현실적이지 않다.

상반 정리는 이 문제를 다음과 같이 다시 쓴다: $\mathbf r_n$ 에서 출발한 전자가 원거리장 방향 $\widehat{\mathbf s}$ 에 나타날 진폭은, 외부 방향 $-\widehat{\mathbf s}$ 에서 입사하는 상반파의 $\mathbf r_n$ 에서의 진폭과 같다. 이 상반파는 일반적인 Bethe/블로흐파 해이다. 이를 $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$ 로 쓰면, 서로 결맞지 않는 국소 소스들이 방향 $\widehat{\mathbf s}$에 만드는 EBSD 강도는 다음과 같이 쓸 수 있다.

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

여기서 $\sigma_n(E,z)$ 는 원자 위치 $\mathbf r_n$ 근방에서 에너지 $E$, 깊이 $z$ 의 후방산란 채널로 들어가는 비탄성 산란에 대한 가중치이다. 선원항은 간섭성 진폭 합이 아니라 강도로서 더해지는데, 이는 비탄성 산란이 서로 다른 선원 위치 사이의 위상 관계를 파괴한다고 가정하기 때문이다.

---

## Master Pattern

EBSD 마스터 패턴은 위 식에서 결정에 고유한 동역학적 회절 성분을 방향 격자에 저장한다. 국소 후방산란 소스의 경우 출사 방향을 따라 경로 길이 $t$까지 누적한 강도는 다음과 같다.

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

여기서 $u$는 표면에서부터 출사 방향을 따라 잰 거리이다. 원자 위치 $\mathbf r_n$에서 국소 후방산란 소스의 가중치는 다음과 같다.

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

$k_{vac}$는 진공에서의 전자 파수, $\gamma_{\mathrm{rel}}$은 상대론적 보정 인자, $\Omega$는 단위 격자 부피, $\mathrm{occ}_n$은 점유율이다. 흡수 산란 인자 $f'_{n,\mathrm{back}}(\mathbf 0)$는 $\mathbf g=\mathbf h=\mathbf 0$에서 열 확산 산란(TDS)을 후방 반구 전체에 걸쳐 적분해 구한다. 가중치 $w_n$의 단위는 nm⁻¹이며 몬테카를로 계산으로 구한 깊이와 에너지 분포와는 별개이다.

구현에서는 상반 블로흐파를 각 원자 위치에서 평가한다.

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

그런 다음 코드는 블로흐파 쌍 행렬

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

과 해석적 두께 적분

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

을 형성하며, 따라서 master pattern은 다음과 같이 평가된다.

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

분모가 0에 가까운 축퇴 극한에서는 $\mathcal F_{jj'}(t)\to t$ 가 된다.

---

## 방향 공간 샘플링

master pattern은 검출기 영상 자체가 아니라, 결정 고정 방향 공간에서의 강도 분포이다. ReciPro는 면적 보존 Roşca–Lambert 투영으로 그 방향 공간을 샘플링하고, $+Z$ 와 $-Z$ 반구를 별도의 평면 배열로 저장한다. 면적 보존 샘플링은 극과 적도 사이의 밀도 편향을 줄인다.

이 단계에서 마스터 패턴은 결정 구조, 가속 전압, 경로 길이, 에너지, 후방산란 소스 모델 및 흡수 모델에 따라 달라진다. 패턴 중심이나 스크린 위치와 같은 검출기 기하는 아직 적용되지 않았다.

---

## 몬테카를로 가중치와 검출기 패턴

실험에서 관측하는 것과 가까운 EBSD 검출기 패턴을 얻으려면 깊이, 에너지, 방향별로 방출되는 후방산란 전자의 수에 따라 마스터 패턴에 가중치를 적용해야 한다. 경로 길이 구간 $(t_{j-1},t_j]$의 수송 가중치를

$$W_j(E;\widehat{\mathbf s})$$

로 쓰고 검출기 픽셀 $\mathbf p$에 대응하는 결정 좌표계의 방향을 $\widehat{\mathbf s}(\mathbf p)$로 나타내면, 기본 합성 모델에서 추가 보정을 적용하기 전의 강도는 다음과 같다.

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

에너지와 경로 길이 구간에 대한 이산 합이다. 방향과 에너지 인수를 생략하면 구간 평균은 다음과 같다.

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

몬테카를로 계산에서는 탄성 산란, 비탄성 산란, 에너지 손실, 시료 표면을 통한 탈출을 추적한다. 후방산란 전자에 대해서는 깊이, 에너지, 출사 방향의 분포를 구한다. 소스 깊이에는 마지막 비탄성 산란 사건(기본값), 마지막 수송 사건, 마지막 결맞음 상실 사건의 깊이 중 하나를 쓸 수 있다. 선택한 사건이 없으면 마지막 수송 사건을 사용한다. 세 모드 모두 에너지는 출사 에너지를 쓴다.

### 선원 깊이와 경로 길이

상반 정리에 의해 방향 $\widehat{\mathbf s}$ 의 master pattern은 $-\widehat{\mathbf s}$ 방향으로 입사하는 평면파 문제로서, 방향마다 결정 표면을 $\widehat{\mathbf s}$ 에 수직으로 보고 풀린다. 따라서 두께 좌표 $t$ 는 출사 방향을 따라 잰 길이이다. 반면 몬테카를로가 주는 선원 깊이 $z$ 는 기울어진 시료 표면의 법선 방향으로 잰 깊이이다. 출사 방향과 표면 법선이 이루는 각을 $\chi$, $\mu=\cos\chi$ 라 하면, 깊이 $z$ 의 선원에서 표면까지 출사 방향을 따른 경로 길이는

$$t=\frac{z}{\mu}$$

이다. ReciPro는 출사 방향 구간과 에너지별로 깊이 분포를 지수 함수 $\propto e^{-z/\lambda_z(E)}$에 맞춘다. 이어서 검출기 각 픽셀의 $\mu$를 사용해 $\lambda_t=\lambda_z/\mu$로 환산하고, 깊이 배열의 범위 안에서 정규화한 분포를 마스터 패턴의 두께 구간별로 적분한다. 위 합의 $W_j$는 이 경로 길이 구간의 가중치에 에너지 분포와 출사 방향 분포를 결합한 값이다. 각 픽셀의 가중치는 $\widehat{\mathbf s}$뿐 아니라 그 픽셀의 $\mu$에도 의존한다. 표면을 스치듯 출사할수록($\mu$가 작을수록) 같은 깊이에서 방출된 전자가 더 긴 경로를 지나므로 두꺼운 슬라이스의 가중치가 상대적으로 커진다.

자동 설정되는 깊이 배열은 검출기에 도달하는 전자의 경로 길이 $z/\mu$ 의 99.9 백분위(유효숫자 2자리로 올림)를 상한으로 하며, 표면에 가까울수록 촘촘한 40점의 부등간격이다.

---

## 후방산란 소스와 흡수 모델

**비국소 후방산란 소스**(`IncludeTDSBackground`)를 켜면 위에서 설명한 국소 소스 대신 비국소 소스를 사용한다. ReciPro는 빔 쌍마다 TDS 기여를 다음 후방 반구에 걸쳐 적분한다.

$$\pi/2\leq\theta\leq\pi$$

이렇게 얻은 행렬을 $U'_{\mathrm{back}}$이라 하자. $\boldsymbol\psi$가 상반파의 빔 진폭 벡터이면 단위 경로 길이당 강도는 $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$이다. 이 강도를 경로 길이에 대해 적분하면 마스터 패턴을 얻는다.

`UseNonLocalAbsorption` 이 활성화되면, 흡수 퍼텐셜은 단지 $U'_{\mathbf g-\mathbf h}$ 로서가 아니라 방향과 빔 쌍에 의존하는 비국소 형태로 취급된다. 이는 정확도를 향상시킬 수 있지만, master pattern 격자의 방향들에 대해 흡수 행렬을 다시 구축해야 하므로 계산 시간을 상당히 증가시킬 수 있다.

---

## 실용적 매개변수

- **빔 수**: 빔이 너무 적으면 기쿠치 밴드의 세부와 HOLZ 밴드 구조를 잃는다. 저지수 정대축은 수백 개의 빔을 필요로 할 수 있다.
- **깊이 및 에너지 배열**: 이것이 몬테카를로 가중치 $W_j(E;\widehat{\mathbf s})$ 의 변동 스케일보다 거칠면, 에너지 의존적인 밴드 폭과 채널링 깊이 효과가 평균화되어 사라진다.
- **검출기 기하학**: 패턴 중심, 스크린 거리, 시료 기울기가 사상 $\widehat{\mathbf s}(\mathbf p)$ 를 결정하므로, master pattern이 변하지 않아도 검출기 패턴은 바뀔 수 있다.
- **상반성 해석**: master pattern은 검출기 영상이 아니다. 몬테카를로 가중과 검출기 투영을 거친 후에야 비로소 검출기 패턴이 된다.
- **비국소 후방산란 소스**를 켜면 비국소 모델(기본값), 끄면 국소 모델을 사용한다. 두 모델 모두 TDS에 의한 후방산란을 고려한다.

## 함께 보기

- [동역학적 계산 (공통 코어)](calculation.md)
- [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)
- [12. EBSD 시뮬레이션](../../12-ebsd-simulation.md)
