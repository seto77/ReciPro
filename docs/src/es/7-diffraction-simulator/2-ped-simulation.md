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
| **Paso** | Número de direcciones de haz paralelo calculadas a intervalos iguales sobre el cono de precesión (2–1080). El tiempo de cálculo es proporcional a él | **Auto** |
| **Auto** | Fija **Paso** a partir del ángulo de precesión y el espesor (activado por defecto). Desactívelo para introducir un número | Activado |
| **Comparar pasos** | Abre una ventana que compara las intensidades calculadas con distintos números de pasos ([véase abajo](#compare-steps)) | — |

### Número de pasos {#precession-steps}

Cuanto mayor es el ángulo de precesión y más gruesa la muestra, más varía la intensidad a lo largo del cono y más direcciones hacen falta. **Auto** usa 0,16 × ángulo de precesión (mrad) × espesor (nm), redondeado al múltiplo de 36 superior, con un mínimo de 36 y un máximo de 1080. Mientras se gira el cristal (con el ratón o con la rotación automática de la ventana principal), el patrón se dibuja con 36 pasos; al detenerse, se vuelve a dibujar con el número automático.

La tabla muestra la diferencia de las intensidades respecto a un cálculo con al menos cuatro veces más pasos que **Auto**: la suma de las diferencias absolutas de todas las reflexiones salvo 000, dividida por la intensidad total (Si y GaAs, 200 kV, 240 ondas difractadas, a 0,5° de [001]).

| Ángulo de precesión | Espesor | 36 pasos | 72 pasos | Auto |
|---|---|---:|---:|---:|
| 17,5 mrad | 20 nm | 0,05–0,13 % | 0,01–0,04 % | 0,01–0,04 % (72) |
| 17,5 mrad | 50 nm | 6,9–11,0 % | 0,30–0,68 % | 0,02–0,05 % (144) |
| 17,5 mrad | 100 nm | 20–26 % | 8,4–11,5 % | 0,04–0,08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2,6–5,7 % | 0,03–0,05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0,04–0,09 % (432) |

Esta diferencia se debe solo al número de pasos. En las reflexiones débiles y en las de zonas de Laue de orden superior puede ser mayor; compruebe con **Comparar pasos** las reflexiones que utilice.

### Comparación de pasos de precesión {#compare-steps}

La ventana calcula una vez con el número indicado en **Máx. de pasos** y muestra, para cada reflexión, la intensidad obtenida con 1/4, 1/2 y todos los pasos, junto con las diferencias respecto al máximo (ΔI, %). **Diferencia total** es la magnitud definida arriba. Aunque la diferencia con 1/2 sea pequeña, aumente **Máx. de pasos** una vez más y compruebe que las reflexiones que utiliza no cambian. El cristal, la orientación, el ángulo de precesión, el espesor y el número de ondas difractadas son los del simulador de difracción, cuyo patrón no cambia. La tabla se puede guardar en CSV o copiar al portapapeles.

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
