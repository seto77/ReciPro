# Simulación de difracción de electrones por precesión (PED)

La simulación de **PED (Precession Electron Diffraction)** calcula los patrones de difracción de electrones obtenidos al hacer precesar el haz incidente sobre un cono alrededor del eje óptico.

> Esta página enumera todos los ajustes que aparecen en el lado derecho cuando selecciona **Fuente de ondas = Electrones, Óptica = Precesión (electrones), Cálculo de intensidad = Teoría dinámica (automático)**. Tenga en cuenta que **al seleccionar Precesión (electrones) en Óptica, el cálculo de intensidad cambia automáticamente a Teoría dinámica**. Para operaciones que afectan a toda la ventana, como dibujar y guardar, consulte la [página de descripción general](index.md).

Condiciones de la GUI: **Fuente de ondas = Electrones, Óptica = Precesión (electrones), Cálculo de intensidad = Teoría dinámica (automático)**

![Simulador de difracción en modo PED](../../assets/cap-es-auto/FormDiffractionSimulator-ped.png)

---

## Descripción general

En la PED, el haz de electrones se hace precesar sobre un cono alrededor del eje óptico, y los patrones de difracción obtenidos para cada dirección del haz sobre el cono de precesión se integran. En comparación con la SAED convencional, esto ofrece las siguientes ventajas:

- Los efectos dinámicos se reducen al promediar sobre las direcciones del haz, pero no desaparecen: las intensidades siguen dependiendo del espesor y no son intensidades cinemáticas
- Las reflexiones de zonas de Laue de orden superior (HOLZ) se observan con mayor claridad
- Las intensidades suelen ser más adecuadas para el análisis estructural que las de SAED

---

## Fuente de ondas {#wavelength-setup}

![Fuente de ondas](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Dado que la PED es difracción de electrones, seleccione **Electrones** como **Fuente de ondas**. Al introducir la energía de los electrones (keV) o la longitud de onda (Å o nm, conmutable; por defecto Å) se calcula la longitud de onda corregida relativísticamente.

---

## Óptica {#incident-beam}

![Óptica](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

En **Óptica** (la geometría del haz incidente), seleccione **Precesión (electrones)** (disponible solo cuando se ha seleccionado **Electrones**).

> **Nota** : Al seleccionar **Precesión (electrones)** **el cálculo de intensidad cambia automáticamente a Teoría dinámica**, y aparecen el panel de ajustes del método de ondas de Bloch y el panel de ajustes de precesión. **Solo error de exc.** / **Cinemática & err. exc.** ya no se pueden seleccionar.

---

## Ajustes de precesión

![Parámetros de precesión](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Defina la forma y el muestreo del cono de precesión.

| Parámetro | Descripción | Recomendado |
|-----------|-------------|-------------|
| **Áng. prec.** | Ángulo de precesión, es decir, el semiángulo del vértice del cono de precesión (mrad; 0.1–500, por defecto 50) <!-- 261106Cl 仕上げ R3 D1: 欄名 Semiángulo → Áng. prec. -->. El valor por defecto de 50 mrad está por encima del intervalo recomendado; introduzca el ángulo de su experimento | 10–40 mrad |
| **Paso** | Número de direcciones de haz paralelo muestreadas sobre el cono de precesión (2–1080, por defecto 36). Los valores mayores producen una integración más suave, pero aumentan el tiempo de cálculo linealmente. Las muestras gruesas necesitan más direcciones: en pruebas con Si y GaAs a 200 kV y 17,5 mrad con 64 y 128 ondas, pasar de 32 a 64 direcciones cambió el conjunto de intensidades menos de un 0,05 % a 20 nm, pero un 7–8 % a 100 nm (diferencia L2 relativa, incluido el haz directo) | 36–72 |

---

## Cálculo de intensidad y ajustes del método de ondas de Bloch

En el momento en que se selecciona **Precesión (electrones)**, el **Cálculo de intensidad** queda fijado en **Teoría dinámica** (automático). Para el haz paralelo en cada dirección de precesión, la intensidad de difracción se calcula mediante el método de ondas de Bloch (cálculo dinámico), y la integración sobre todas las direcciones produce el patrón PED.

![Parámetros del método de ondas de Bloch](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parámetro | Descripción | Recomendado |
|-----------|-------------|-------------|
| **Número de ondas difractadas** | Número de ondas de Bloch incluidas en el problema de valores propios (8–1000, por defecto 240). Los valores mayores producen intensidades más precisas, pero el tiempo de cálculo crece como $O(N^3)$ | Empezar con el valor por defecto y comprobar aumentándolo |
| **Espesor** | Espesor de la muestra utilizado en el cálculo dinámico (nm; 0.01–10000, por defecto 50) | — |

El coste computacional equivale aproximadamente a "número de pasos × cálculo de ondas de Bloch por dirección". Para más detalles sobre el cálculo dinámico, consulte [Cálculo dinámico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Apariencia de los reflejos

![Apariencia](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controla cómo se dibuja cada reflejo de difracción.

- **Esfera sólida / Gaussiana** : Modelo geométrico de los puntos de la red recíproca. **Esfera sólida** dibuja la sección transversal de una esfera de radio $R$ con la esfera de Ewald, y **Gaussiana** dibuja la sección transversal (una gaussiana 2D) de una gaussiana 3D con $\sigma = R$ con la esfera de Ewald.
- **Opacidad** : Transparencia del reflejo (0 = transparente, 1 = opaco).
- **Radio del punto (R)** : Radio de los puntos de la red recíproca. Para intensidades dinámicas, la integral gaussiana $=$ Brillo $\times I_\text{dyn}$, y Esfera sólida utiliza el radio $R \times I_\text{dyn}^{1/2}$ (de modo que el área es proporcional a la intensidad dinámica).
- **Brillo**, **Escala de color**, **Escala log.** : solo se muestran en el modo **Gaussiana**. **Brillo** escala la intensidad integrada de la gaussiana dibujada; **Escala de color** es **Gray** (reflejos con los colores de punto indicados abajo), **Cold-warm**, **Spectrum** o **Fire**; **Escala log.** muestra la intensidad en una escala logarítmica.
- **Color del punto** : se muestra mientras la **Escala de color** es **Gray** (el ajuste inicial): **Puntos generales** / **Puntos extintos (tornillo/desl.)** / **Puntos extintos (centrado)**.
- **Color por cristal** : Dibuja los reflejos en el color asignado a cada cristal.

---

## Comparación con SAED

| Característica | SAED | PED |
|---------|------|-----|
| Haz | Paralelo, fijo | En precesión (barrido cónico) |
| Efectos dinámicos | Grandes | Promediados, menores |
| Reflexiones HOLZ | Débiles | Aparecen con fuerza |
| Fiabilidad de la intensidad | Puede ser insuficiente para el análisis estructural | A menudo más adecuada para el análisis estructural que la de SAED |
| Tiempo de cálculo | Corto | Largo |

---

## Véase también

- [Simulador de difracción (descripción general)](index.md)
- [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md)
- [Simulación SAED](1-saed-simulation.md)
- [Cálculo dinámico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md)
