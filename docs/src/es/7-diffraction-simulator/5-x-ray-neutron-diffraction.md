# Simulación de difracción de rayos X / neutrones

La **simulación de difracción de rayos X / neutrones** calcula patrones de difracción de monocristal para rayos X y neutrones. Es uno de los modos principales del [simulador de difracción](index.md).

> Para las operaciones comunes a todos los modos, como dibujar y guardar, consulte la [página de descripción general](index.md).

Condiciones de la GUI: Fuente de ondas = Rayos X / Neutrones · Óptica = Haz paralelo / Precesión (rayos X, ZOLZ) / Laue posterior (rayos X) · Cálculo de intensidad = Solo error de exc. / Cinemática & err. exc.

![Simulador de difracción en modo rayos X / neutrones](../../assets/cap-es-auto/FormDiffractionSimulator-xray.png)

---

## Descripción general

Los rayos X de uso habitual en difracción tienen longitudes de onda mayores que las de los electrones en un microscopio electrónico de transmisión típico. Por ello, la esfera de Ewald tiene mayor curvatura y, en general, menos nodos de la red recíproca cumplen simultáneamente la condición de difracción. Si la dispersión múltiple es débil, la teoría cinemática permite aproximar las intensidades. ReciPro solo admite cálculos de difracción dinámica para electrones.

---

## Fuente de ondas {#wave-length}

![Fuente de ondas](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Seleccione **Rayos X** como **Fuente de ondas**. Los rayos X pueden especificarse de dos maneras: rayos X característicos y radiación de sincrotrón.

### Rayos X característicos

Elegir un **elemento** y una **transición** fija la longitud de onda de los rayos X característicos. La transición se especifica en notación de Siegbahn (Kα₁ / Kα₂ / Kβ, etc.). Longitudes de onda Kα₁ de elementos representativos:

| Elemento | Línea | Longitud de onda (Å) | Energía (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Radiación de sincrotrón

Establezca **Elemento** en **0: Custom** e introduzca directamente la energía (keV) o la longitud de onda (Å). Puede utilizarse cualquier longitud de onda.

---

## Óptica {#incident-beam-mode}

![Óptica](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Hay tres modos disponibles para los rayos X.

### Haz paralelo {#parallel}

Una onda plana incide sobre el cristal.

### Precesión (rayos X, ZOLZ) — cámara de precesión {#precession-x-ray--precession-camera}

Simula una fotografía de precesión de rayos X, que registra solo la capa de la zona de Laue de orden cero (ZOLZ) de la red recíproca. Los anillos de Debye se dibujan como círculos de radio $2L_2\sin\theta$ ($L_2$ = longitud de cámara 2), igual que los círculos de la escala 2θ.

### Laue posterior (rayos X) — Laue de retrorreflexión {#back-laue-back-reflection-laue}

Simula un patrón de Laue de retrorreflexión con rayos X blancos (policromáticos). Las casillas de energía / longitud de onda y el selector de elemento del control **Fuente de ondas** se ocultan y en su lugar se muestra **Flat white**. Los puntos se proyectan sobre un detector plano **perpendicular al haz**, situado a la longitud de cámara en el lado de la fuente. La inclinación del detector **Tau / Phi** de [Geometría del detector](index.md#detector-geometry) no se usa.

- El espectro blanco se corta en **50 keV**: se recogen reflexiones hasta $d = \lambda(50\ \text{keV})/2$, y no se aplica ninguna ponderación espectral.
- Los armónicos $n\mathbf{g}$ situados sobre la misma recta que pasa por el origen caen en el mismo punto; sus $\lvert F\rvert^2$ se suman y se normalizan al punto más intenso.
- **Dispersión anómala (f', f'')** está desactivada (la energía no tiene un valor único), y **Radio del punto** no tiene unidad en este modo.
- 2θ (posición del ratón, etiquetas de los puntos y escala 2θ) es el ángulo de dispersión: 180° en el orificio del haz, en el centro, y decrece hacia fuera.
- Con más de un cristal (o con **Color por cristal** activado), los puntos de cada cristal toman el color de ese cristal.

---

## Cálculo de la intensidad

![Intensity](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Las descripciones siguientes se aplican a la difracción de rayos X con haz paralelo y por precesión. En **Laue posterior (rayos X)**, ambas opciones usan el cuadrado del módulo del factor de estructura y suman las intensidades de los armónicos que se solapan.

### Solo error de exc.

El tamaño o el brillo del punto depende de la distancia radial a la esfera de Ewald en el caso del haz paralelo y de la distancia al plano de la zona de Laue de orden cero en el de la precesión. El umbral de exclusión y las opciones que aparecen solo en este modo (reflexiones prohibidas, etc.) son los mismos que en [SAED](1-saed-simulation.md#solo-error-de-excitación).

### Cinemática & err. exc.

Además del error de excitación, el cuadrado del módulo del factor de estructura cinemático $\lvert F_{hkl} \rvert^2$ se incorpora a la intensidad. Los factores de Lorentz y de polarización no se incluyen.

- **Dispersión anómala (f', f'')** (solo rayos X, activada por defecto) : añade las correcciones de dispersión anómala f′ y f″ a los factores de dispersión atómicos a la energía de rayos X actual, incluidos los que se usan para los anillos de Debye. En un cristal no centrosimétrico, esto puede romper la ley de Friedel y dar intensidades distintas para $hkl$ y $\bar h\bar k\bar l$ (par de Bijvoet). Consulte [Factor de estructura](../appendix/a2-beam-interaction/structure-factor.md).

---

## Apariencia de los puntos

![Appearance](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Los elementos son los mismos que en [Apariencia de los puntos de SAED](1-saed-simulation.md#spot-appearance).

---

## Anillos de Debye (policristalino)

Active **Anillos de Debye** en la barra de herramientas para mostrar los anillos de Debye de una muestra policristalina. Los ajustes se encuentran en la pestaña Anillos de Debye de las [Pestañas de superposición del dibujo](index.md#drawing-overlay-tabs).

---

## Difracción de neutrones

Seleccionar **Neutrones** en **Fuente de ondas** calcula un patrón de difracción de neutrones.
Introduzca la energía (meV) o la longitud de onda (Å o nm, conmutable; por defecto Å). **Óptica** solo puede ser **Haz paralelo**, y el cálculo de la intensidad, **Solo error de exc.** o **Cinemática & err. exc.** La intensidad cinemática utiliza la longitud de dispersión de neutrones en lugar del factor de dispersión atómico.

---

## Diferencias entre la difracción de rayos X y de electrones

| Característica | Difracción de rayos X | Difracción de electrones |
|---------|-------------------|----------------------|
| Longitud de onda | Larga (0.5–2.5 Å) | Corta (0.02–0.04 Å) |
| Curvatura de la esfera de Ewald | Grande | Pequeña (casi plana) |
| Reflexiones simultáneas | Pocas | Muchas |
| Factor de dispersión | Factor de dispersión atómico $f(s)$ | Factor de dispersión de electrones $f_e(s)$ |
| Efectos dinámicos | Generalmente pequeños | Grandes |
| Reglas de extinción | Se cumplen en el cálculo cinemático. En los experimentos, la difracción múltiple puede dar lugar a reflexiones prohibidas | Pueden incumplirse por la dispersión múltiple |

---

## Operaciones comunes

La geometría del detector se configura en la ventana siguiente (consulte [Geometría del detector](index.md#detector-geometry)).

![Ajustes de geometría del detector](../../assets/cap-es-auto/FormDiffractionSimulatorGeometry.png)

---

## Véase también

- [Simulador de difracción (descripción general)](index.md)
- [Simulación SAED](1-saed-simulation.md)
- [Simulación de difracción de electrones por precesión (PED)](2-ped-simulation.md)
- [Simulación de difracción de electrones de haz convergente (CBED)](3-cbed-simulation.md)
- [Sistema de coordenadas — orientación del cristal](../appendix/a1-coordinate-system/1-orientation.md)
