# Fluorescência

Quando a **fotoabsorção** de raios X ejeta um elétron de uma camada interna (consulte [atenuação e transporte](attenuation-transport.md)), ela deixa uma vacância. Quando um elétron externo a preenche, é emitido um **fóton de raios X característico** (fluorescência) ou um segundo elétron (o processo **Auger**). A aba **Fluorescência** mostra as energias e as intensidades relativas aproximadas dos raios X característicos (apenas para feixe de raios X).

![Fluorescência (raios X)](../../../assets/cap-pt-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Linhas características

A energia do fóton emitido é a **diferença de duas energias de ligação**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

e é, portanto, característica do elemento:

- **Linhas K** : vacância na camada $K$ preenchida a partir de $L$ ($K\alpha$) ou $M$ ($K\beta$).
- **Linhas L** : vacância na camada $L$ preenchida a partir de $M$/$N$ ($L\alpha$, $L\beta$, …).

As regras de seleção determinam quais transições são permitidas por dipolo elétrico (linhas proibidas, multipolares e satélites mais fracas também existem). As energias das linhas seguem a **lei de Moseley**; na aproximação hidrogenoide blindada,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

com $\sigma$ sendo uma constante de blindagem. Para $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$), isso se reduz a $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. A energia aumenta com $Z$ e depende apenas fracamente do estado químico, o que a torna a base da identificação elementar (EDX/WDX).

---

## Rendimento de fluorescência

A competição entre a relaxação radiativa e a Auger é capturada pelo **rendimento de fluorescência**

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

a probabilidade de que uma vacância decaia emitindo um raio X característico ($\Gamma_r$, $\Gamma_a$ são as taxas radiativa e Auger).

- Para **elementos leves**, o canal Auger domina, de modo que $\omega_K$ é pequeno (bem abaixo de 1% para C, N, O), o que os torna difíceis de detectar por EDX.
- Para **elementos pesados**, o canal radiativo domina e $\omega_K$ se aproxima de 1.

O restante é o **rendimento Auger** $a = 1-\omega$, a probabilidade de emitir um elétron Auger. Dentro do canal radiativo, a fração de uma linha específica $\ell$ (por exemplo, $K\alpha_1$ ou $K\beta_1$) é sua **razão de ramificação**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

O ReciPro lista $\omega_K$ para cada elemento e a linha mais forte. A lista não considera a seção de choque de ionização de cada camada, de modo que essa linha não precisa ser a mais forte num espectro medido.

---

## O que a prévia modela e o que não modela

O gráfico de **linhas de emissão EDX** desenha cada linha característica como um traço na sua energia de fóton, com altura proporcional a

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

Esta prévia **qualitativa** serve para identificar linhas e comparar posições de picos, não para determinar a composição quantitativa. Ela omite os fatores que a quantificação exige:

- se a energia incidente está de fato **acima da borda de absorção** necessária para criar a vacância — uma linha é desenhada mesmo que não possa ser excitada na energia atual;
- a **seção de choque de excitação** (com que eficiência o feixe incidente cria a vacância na energia escolhida);
- a **autoabsorção** dos fótons emitidos dentro da amostra (efeitos de matriz);
- a **eficiência** e a resolução do detector.

---

## Da prévia à quantificação

A análise quantitativa por EDX ou XRF requer as seções de choque de excitação, a resposta do detector e correções da absorção e da fluorescência secundária na amostra. Em EDX com excitação por elétrons, a **correção ZAF** leva em conta os efeitos do número atômico ($Z$), a absorção ($A$) e a **fluorescência** secundária ($F$). Os principais fatores que determinam a intensidade medida da linha $\ell$ do elemento $i$ são

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

com $C_i$ sendo a concentração, $\Phi_0$ o fluxo incidente, $\sigma_\text{ion}$ a seção de choque de ionização, $\omega$ o rendimento de fluorescência, $p_{\ell\mid X}$ a razão de ramificação, $\epsilon$ a eficiência do detector e $A_\text{matrix}$ a correção de absorção / fluorescência secundária. A prévia do ReciPro usa apenas a parte $C_i\,p_{\ell\mid X}\,\omega$.

---

## Veja também

- [Atenuação e transporte](attenuation-transport.md) — fotoabsorção, a borda que cria a vacância.
- [Fatores de espalhamento atômico](scattering-factor.md) — os mesmos elétrons ligados, vistos no espalhamento.
- [3. Interação do feixe → aba Fluorescência](../../3-beam-interaction.md#fluorescence-tab)
