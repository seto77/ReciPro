# Simulación de difracción de electrones por precesión (PED)

La simulación de **PED (Precession Electron Diffraction)** calcula los patrones de difracción de electrones obtenidos al hacer precesar el haz incidente sobre un cono alrededor del eje óptico.

> Para las operaciones comunes a todos los modos, como dibujar y guardar, consulte la [página de descripción general](index.md).

Condiciones de la GUI: **Fuente de ondas = Electrones, Óptica = Precesión (electrones), Cálculo de intensidad = Teoría dinámica (automático)**

![Simulador de difracción en modo PED](../../assets/cap-es-auto/FormDiffractionSimulator-ped.png)

---

## Descripción general

En la PED, el haz de electrones describe un cono de precesión alrededor del eje óptico, y las intensidades de difracción se promedian sobre las direcciones del haz en el cono. El promedio puede reducir los efectos dinámicos, pero no los elimina: las intensidades siguen dependiendo del espesor y no son intensidades cinemáticas.

---

## Fuente de ondas {#wavelength-setup}

![Fuente de ondas](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Seleccione **Electrones** en **Fuente de ondas** e introduzca la energía o la longitud de onda (igual que en [SAED](1-saed-simulation.md#wave-length)).

---

## Óptica {#incident-beam}

![Óptica](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

En **Óptica** (la geometría del haz incidente), seleccione **Precesión (electrones)**. **Cálculo de intensidad** queda entonces fijado en **Teoría dinámica**, y aparecen el panel de ajustes del método de ondas de Bloch y el panel de ajustes de precesión.

---

## Ajustes de precesión

![Parámetros de precesión](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Parámetro | Descripción | Recomendado |
|-----------|-------------|-------------|
| **Áng. prec.** | Semiángulo del vértice del cono de precesión (mrad; 0.1–500, por defecto 50). El valor por defecto de 50 mrad está por encima del intervalo recomendado; introduzca el ángulo de su experimento | 10–40 mrad |
| **Paso** | Número de direcciones de haz paralelo muestreadas sobre el cono de precesión (2–1080, por defecto 36). El tiempo de cálculo aumenta linealmente con él. Las muestras gruesas necesitan más direcciones: en pruebas con Si y GaAs (200 kV, ángulo de precesión 17,5 mrad), pasar de 32 a 64 direcciones cambió las intensidades menos de un 0,05 % a 20 nm, pero un 7–8 % a 100 nm (diferencia L2 relativa) | 36–72 |

---

## Cálculo de intensidad y ajustes del método de ondas de Bloch

Las intensidades de difracción de cada dirección del haz se calculan mediante el método de las ondas de Bloch, y el patrón PED se obtiene promediando la intensidad de cada reflexión sobre todas las direcciones.

![Parámetros del método de ondas de Bloch](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parámetro | Descripción | Recomendado |
|-----------|-------------|-------------|
| **Ondas difractadas** | Número solicitado de haces difractados para cada dirección de incidencia (8–1000, por defecto 240). Los empates en el umbral de selección pueden aumentar el número real de haces. El coste del cálculo de los valores propios crece como $O(N^3)$ | Empezar con el valor predeterminado y comprobar la convergencia al aumentarlo |
| **Espesor** | Espesor de la muestra utilizado en el cálculo dinámico (nm; 0.01–10000, por defecto 50) | — |

Para más detalles sobre el cálculo dinámico, consulte [Cálculo dinámico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Apariencia de los reflejos

![Apariencia](../../assets/cap-es-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Los elementos son los mismos que en [Apariencia de los puntos de SAED](1-saed-simulation.md#spot-appearance) con **Teoría dinámica**, con las intensidades promediadas sobre todas las direcciones del haz.

---

## Comparación con SAED

| Característica | SAED | PED |
|---------|------|-----|
| Haz | Paralelo, fijo | En precesión (barrido cónico) |
| Efectos dinámicos | Pueden ser importantes | Pueden reducirse al promediar sobre las orientaciones |
| Reflexiones HOLZ | Pueden ser difíciles de observar | Pueden verse con mayor claridad |
| Fiabilidad de la intensidad | Puede ser insuficiente para el análisis estructural | A menudo más adecuada para el análisis estructural que la de SAED |
| Tiempo de cálculo | Corto | Largo |

---

## Véase también

- [Simulador de difracción (descripción general)](index.md)
- [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md)
- [Simulación SAED](1-saed-simulation.md)
- [Cálculo dinámico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md)
