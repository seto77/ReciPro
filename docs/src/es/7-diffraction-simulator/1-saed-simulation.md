# Simulación SAED (Selected Area Electron Diffraction)

La simulación **SAED (Selected Area Electron Diffraction)** calcula los patrones de difracción de electrones de monocristal producidos por un haz de electrones paralelo. Este es el modo predeterminado del [simulador de difracción](index.md).

> Para las operaciones comunes a todos los modos, como los menús, la información del detector, la visualización del espacio recíproco, las líneas de Kikuchi y el guardado, consulte la [página de resumen](index.md).

Condiciones de la GUI: Fuente de ondas = Electrones, Óptica = Haz paralelo, Cálculo de intensidad = Solo error de exc. / Cinemática & err. exc. / Teoría dinámica.

![Simulador de difracción en modo SAED](../../assets/cap-es-auto/FormDiffractionSimulator-saed.png)

---

## Resumen

Las posiciones de los spots se deducen de la relación geométrica entre la esfera de Ewald y los puntos de la red recíproca, y el brillo se calcula según el modo de cálculo de intensidad seleccionado.

---

## Fuente de ondas {#wave-length}

![Fuente de ondas](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Establezca la fuente de radiación en **Electrones**. Introduzca la energía de los electrones (keV) o la longitud de onda (Å o nm, por defecto Å). La otra magnitud se calcula mediante la relación relativista entre energía y longitud de onda. El valor inicial es 200 keV.

---

## Óptica {#incident-beam-mode}

![Óptica](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Establezca **Óptica** (la geometría del haz incidente) en **Haz paralelo**. Para las demás opciones, consulte la [Referencia rápida de modos](index.md#referencia-rápida-de-modos).

---

## Cálculo de intensidad

![Cálculo de intensidad](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Selecciona cómo se calculan las intensidades de los spots.

### Solo error de excitación

El tamaño o el brillo de un punto depende de la distancia radial entre el nodo de la red recíproca y la esfera de Ewald. Con **Esfera sólida** se omiten los puntos cuya distancia es igual o superior al **Radio del punto**. Con **Gaussiana**, se omiten a partir de tres veces ese radio. El factor de estructura del cristal no se tiene en cuenta. Este es el modo más rápido y resulta útil para comprobar las posiciones de los puntos de difracción.

Solo en este modo aparecen las opciones siguientes:

| Opción | Descripción |
|--------|-------------|
| **Excluir todas las reflexiones prohibidas** | Oculta todas las reflexiones prohibidas por el grupo espacial (centrado de la red, ejes helicoidales y planos de deslizamiento). Al marcarla se marca y bloquea también la opción siguiente. |
| **Excluir reflexiones prohibidas por centrado de red** | Oculta solo las reflexiones prohibidas por el centrado de la red (activada por defecto). |
| **Dibujar todos los puntos con el mismo radio** | Muestra cada punto incluido con el tamaño y el brillo que tendría sobre la esfera de Ewald. El umbral de exclusión no cambia. |

Las reflexiones prohibidas que siguen visibles se dibujan con los colores **Puntos extintos** (véase [Apariencia de los puntos](#spot-appearance)).

### Cinemática

Además del error de excitación, el cuadrado del módulo del factor de estructura cinemático $\lvert F_{hkl} \rvert^2$ se incorpora a la intensidad. Las reglas de extinción se reflejan correctamente, lo que hace que este modo sea adecuado para muestras delgadas o difracción débil.

### Dinámica (método de ondas de Bloch, solo electrón)

El método de las ondas de Bloch (método de Bethe) tiene en cuenta la dispersión múltiple. Resulta útil para muestras gruesas o reflexiones fuertemente excitadas. Para la teoría, consulte [Apéndice A3. Método de ondas de Bloch](../appendix/a3-bloch-wave/calculation.md).

---

## Ajustes de ondas de Bloch (teoría dinámica)

![Bloch wave parameters](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Se muestra solo cuando **Cálculo de intensidad** = **Teoría dinámica**.

| Parámetro | Descripción |
|-----------|-------------|
| **Ondas difractadas** | Número solicitado de haces difractados (8–1000, por defecto 240). Los empates en el umbral de selección pueden aumentar el número real de haces. Compruebe la convergencia aumentando el número de haces. El coste del cálculo de los valores propios crece como $O(N^3)$ |
| **Espesor** | Espesor de la muestra (nm) utilizado en el cálculo dinámico (0.01–10000 nm, por defecto 50 nm) |

---

## Apariencia de los puntos {#spot-appearance}

![Apariencia](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

- **Esfera sólida / Gaussiana** : el modelo geométrico del punto de la red recíproca (por defecto **Esfera sólida**).
    - **Esfera sólida** : dibuja la sección transversal (un círculo) entre una esfera y la esfera de Ewald. El radio de la esfera es $R\,I^{1/3}$ con **Cinemática & err. exc.** (volumen de la esfera ∝ intensidad) y $R$ con **Solo error de exc.**. Con **Teoría dinámica** se dibuja un disco de radio $R\,I_\text{dyn}^{1/2}$ (área ∝ intensidad) sin el corte de la esfera de Ewald.
    - **Gaussiana** : dibuja una gaussiana 2D con $\sigma = R$. En los modos de error de excitación y de difracción cinemática es una sección de una gaussiana 3D. En el modo dinámico, su integral es proporcional a la intensidad de difracción en escala lineal.
- **Opacidad** : opacidad del punto (0–100 %; el 100 % es opaco). Con **Gaussiana**, el ajuste solo modifica la opacidad dependiente de la intensidad cuando se usa la escala de color **Gray**.
- **Radio del punto (R)** : radio virtual del punto de la red recíproca (nm⁻¹; 0.01–1, por defecto 0.2).
- **Brillo**, **Escala de color**, **Escala log.** : solo se muestran en el modo **Gaussiana**. **Brillo** escala la intensidad integrada de la gaussiana dibujada; **Escala de color** es **Gray** (spots con los colores de spot indicados abajo), **Cold-warm**, **Spectrum** o **Fire**; **Escala log.** muestra las intensidades en escala logarítmica (útil para patrones con gran contraste de intensidad).
- **Color del punto** : se muestra mientras la **Escala de color** es **Gray** (el ajuste inicial). **Puntos generales**, **Puntos extintos (tornillo/desl.)** y **Puntos extintos (centrado)** fijan los colores de las reflexiones permitidas y prohibidas.
- **Color por cristal** : cuando está marcado, los spots se dibujan con el color asignado a cada cristal (también con un solo cristal).

---

## Etiquetas de los puntos

Las etiquetas superpuestas sobre los spots se seleccionan desde la [barra de herramientas](index.md#toolbar). Las unidades de $d$, $1/d$ y el error de excitación siguen la unidad de longitud de la ventana principal (Å o nm).

| Etiqueta | Contenido |
|-------|---------|
| **Índices** | índices de Miller $(hkl)$; cuatro índices $(hkil)$ cuando **Opciones ▸ Usar índices de Miller-Bravais (hkil)** de la ventana principal está activado y el cristal usa ejes hexagonales (las etiquetas de las líneas de Kikuchi, de los anillos de Debye y de la vista 3D siguen el mismo ajuste) |
| **d** | distancia interplanar $d$ |
| **1/d** | inverso de la distancia interplanar $1/d$ |
| **Distancia** | distancia en el detector desde el spot hasta el haz transmitido (directo) (mm). También es válida para un detector inclinado y la cámara de precesión de rayos X. En Back Laue se mide desde el orificio del haz. No se muestra cuando el haz transmitido no cae en el detector |
| **2θ** | ángulo de dispersión $2\theta$ |
| **χ** | ángulo azimutal $\chi$, medido desde la dirección hacia arriba (las 12 en punto), positivo en sentido horario |
| **Err. excit.** | Error de excitación $S_g$ en modo dinámico o desviación radial con signo respecto a la esfera de Ewald en los demás modos |
| **Intensidad** | intensidad relativa (%) en el modo **Cinemática & err. exc.**; en el modo **Teoría dinámica**, la intensidad relativa (% del haz difractado más intenso, excluido el 000) y la amplitud compleja en la superficie de salida. No se muestra nada con **Solo error de exc.** |

---

## Véase también

- [Simulador de difracción (resumen)](index.md)
- [Información de los reflejos de difracción](index.md#diffraction-spot-information) — lista de los valores de cada reflexión del cálculo dinámico
- [Cálculo SAED con haz paralelo](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md)
- [Simulación de difracción de electrones por precesión (PED)](2-ped-simulation.md)
- [Definición del sistema de coordenadas](../appendix/a1-coordinate-system/1-orientation.md)
