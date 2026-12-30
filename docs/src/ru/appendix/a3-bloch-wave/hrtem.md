# Формирование HRTEM-изображения

HRTEM-изображение формируется из волновой функции на выходной поверхности — коэффициентов пропускания $T_{\mathbf g}$, полученных из [динамического ядра](calculation.md), — путём прохождения её через объективную линзу. ReciPro предлагает две модели: быстрое **квазикогерентное** приближение и модель **перекрёстного коэффициента пропускания (TCC)**, сохраняющую интерференцию между всеми парами пучков. О настройках см. страницу [Симулятор HRTEM](../../9-hrtem-stem-simulator/1-hrtem-simulation.md).

---

## Обозначения

| Symbol | Значение |
|--------|---------|
| $\mathbf R$ | X–Y-компонента в реальном пространстве (плоскость изображения) |
| $\mathbf K$ | X–Y-компонента волнового вектора падающего пучка |
| $\mathbf G, \mathbf H$ | X–Y-компоненты векторов обратной решётки |
| $\mathbf u$ | пространственная частота (например, $\mathbf K+\mathbf G$) |
| $\chi(\mathbf u)$ | функция аберрации линзы |
| $A(\mathbf u)$ | функция апертуры объектива |
| $\Delta f$ | значение дефокусировки |
| $C_s$ | коэффициент сферической аберрации |
| $C_c$ | коэффициент хроматической аберрации |
| $\beta$ | полуугол освещения (конечный размер источника) |
| $\Delta E$ | **стандартное отклонение** (среднеквадратичное) флуктуации энергии электрона. Поле **ΔV** в GUI принимает FWHM, поэтому $\Delta E = \mathrm{FWHM}/(2\sqrt{2\ln 2})$ |
| $\Delta_0$ | стандартное отклонение (гауссова) разброса дефокусировки, $\Delta_0 = C_c\,\Delta E / E$ |

---

## Функция аберрации линзы и апертура

$$\chi(\mathbf u) = \pi\lambda\Delta f\, u^2 + \tfrac{1}{2}\pi\lambda^3 C_s\, u^4 = \pi\lambda u^2\!\left(\Delta f + \tfrac{1}{2}\lambda^2 C_s u^2\right)$$

$$A(\mathbf u) = \begin{cases} 1 & (\mathbf u\ \text{inside the objective aperture})\\[2pt] 0 & (\mathbf u\ \text{outside the objective aperture})\end{cases}$$

---

## Квазикогерентная модель

Каждый дифрагированный пучок модулируется передачей линзы и затухает под действием огибающих когерентности, после чего суммируется когерентно.

$$I(\mathbf R) = |\psi(\mathbf R)|^2$$

$$\psi(\mathbf R) = \sum_{\mathbf g} T_{\mathbf g}\,\exp\!\left[2\pi i(\mathbf K+\mathbf G)\cdot\mathbf R\right]\exp\!\left[-i\chi(\mathbf K+\mathbf G)\right]A(\mathbf K+\mathbf G)\,E_c(\mathbf K+\mathbf G)\,E_s(\mathbf K+\mathbf G)$$

с **временно́й** и **пространственной огибающими когерентности**

$$E_c(\mathbf u) = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\, u^2\right)^2\right], \qquad E_s(\mathbf u) = \exp\!\left[-\pi^2\beta^2 u^2\!\left(\Delta f + \lambda^2 C_s u^2\right)^2\right]$$

---

## Модель перекрёстного коэффициента пропускания (TCC)

Эта модель учитывает частичную когерентность каждой пары пучков $(\mathbf g, \mathbf h)$, которая интерферирует через перекрёстный коэффициент пропускания. Две огибающие перемножаются, поэтому связь между разбросом фокуса и угловым разбросом освещения не учитывается, как и влияние углового разброса освещения на краю объективной апертуры.

$$I(\mathbf R) = \sum_{\mathbf g}\sum_{\mathbf h} T_{\mathbf g}\,T_{\mathbf h}^{*}\,\exp\!\left[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R\right]\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)$$

$$\mathrm{TCC}(\mathbf u, \mathbf u') = A(\mathbf u)\,A(\mathbf u')\,\exp\!\left[-i\{\chi(\mathbf u)-\chi(\mathbf u')\}\right]E_c(\mathbf u, \mathbf u')\,E_s(\mathbf u, \mathbf u')$$

со **смешанными** огибающими когерентности

$$E_c(\mathbf u, \mathbf u') = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\right)^2\!\left(u^2 - u'^2\right)^2\right]$$

$$E_s(\mathbf u, \mathbf u') = \exp\!\left[-\pi^2\beta^2\left\{\Delta f(\mathbf u-\mathbf u') + \lambda^2 C_s\!\left(u^2\mathbf u - u'^2\mathbf u'\right)\right\}^2\right]$$

Подстановка $\mathbf u' = \mathbf 0$ — интерференция пучка $\mathbf u$ с прошедшим пучком — даёт огибающие $E_c(\mathbf u)$ и $E_s(\mathbf u)$ квазикогерентной модели.

---

## Снижение вычислительных затрат модели TCC

Пучки вне апертуры объектива ($A=0$) не дают вклада, поэтому сумма берётся **только по пучкам внутри апертуры ($A=1$)**. Кроме того, TCC является эрмитовым,

$$\mathrm{TCC}(\mathbf u', \mathbf u) = \mathrm{TCC}(\mathbf u, \mathbf u')^{*}$$

поэтому члены $(\mathbf g,\mathbf h)$ и $(\mathbf h,\mathbf g)$ комплексно сопряжены друг другу, и их сумма равна удвоенной вещественной части. Если назначить пучкам произвольный порядок, двойная сумма сводится к диагональным членам ($\mathrm{TCC}(\mathbf u,\mathbf u)=A(\mathbf u)^2$) плюс верхний треугольник, что примерно вдвое уменьшает число вычислений $\mathrm{TCC}$:

$$I(\mathbf R) = \sum_{\mathbf g} |T_{\mathbf g}|^2\,A(\mathbf K+\mathbf G)^2 \;+\; 2\sum_{\mathbf g}\sum_{\mathbf h > \mathbf g} \mathrm{Re}\!\left\{ T_{\mathbf g}T_{\mathbf h}^{*}\,\exp[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R]\,\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)\right\}$$

---

## См. также

- [Динамический расчёт (общее ядро)](calculation.md) — общее ядро блоховских волн и коэффициенты пропускания $T_{\mathbf g}$
- [Приложение A3. Динамическая дифракция методом блоховских волн](index.md)
- [9.1. Моделирование HRTEM](../../9-hrtem-stem-simulator/1-hrtem-simulation.md)
