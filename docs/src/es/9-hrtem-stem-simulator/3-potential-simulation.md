# Simulación de potencial

La **simulación de potencial** calcula y muestra la distribución 2D del potencial proyectado del cristal.

![Potential mode of the simulator](../../assets/cap-es-auto/FormImageSimulator-potential.png)

> Para los controles del lado izquierdo (visualización del resultado y brillo), consulte la [página de resumen](index.md#display-settings).

---

## Resumen

Como este modo no incluye ni aberraciones de la lente, ni efectos del detector, ni efectos dinámicos dependientes del espesor, resulta muy adecuado para inspeccionar la estructura cristalina en sí.

> En el modo de potencial no se muestran los paneles de espesor de la muestra, normalización de intensidad y **Modo único/en serie**.

---

## Condiciones TEM

![Condiciones TEM](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **Voltaje de acel.** : tensión de aceleración (kV). Determina la longitud de onda del electrón y se utiliza para calcular los coeficientes de Fourier $U_g$ del potencial.

> **Defocus, Cs, Cc, β, ΔV y la CTF están inactivos en el modo de potencial** y aparecen atenuados.

---

## Opciones de potencial

![Opciones de potencial](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

Selecciona qué potencial se muestra y cómo se representa.

### Potencial objetivo

| Tipo | Descripción |
|------|-------------|
| **$U_g$ — potencial de dispersión elástica** | El potencial (electrostático) del cristal responsable de la dispersión elástica. Representa la intensidad de dispersión |
| **$U'_g$ — potencial de absorción** | El potencial imaginario (de absorción) que surge de la dispersión térmica difusa (TDS). Representa la pérdida del canal elástico |

$U_g$ y $U'_g$ pueden mostrarse al mismo tiempo (se añade un panel por cada uno que se marque).

### Método de visualización

| Modo | Opciones |
|------|---------|
| **Magnitud y fase** | **Ambos** / **Solo magnitud** / **Solo fase** (la fase se representa con una rueda de color y debajo se muestra una escala de fase) |
| **Parte real e imaginaria** | **Ambas** / **Solo parte real** / **Solo parte imaginaria** |

---

## Propiedad de la imagen

![Propiedades de imagen](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamaño (An×Al)** : dimensiones en píxeles de la imagen generada (predeterminado 512×512).
- **Resolución** : resolución de muestreo (pm/px).

---

## Ondas

![Ondas](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Número de haces difractados usados en la síntesis de Fourier del potencial (predeterminado 80). Valores mayores incluyen frecuencias espaciales más altas y reproducen detalles más finos del potencial.

---

## Ajuste de la imagen (lado izquierdo)

El brillo (Min / Max), la escala de color y la superposición de la cuadrícula de la celda elemental se configuran en el lado izquierdo, en **Ajuste** y **Visualización** (consulte la [página de resumen](index.md#display-settings)).

---

## Véase también

- [Simulador HRTEM/STEM (resumen)](index.md)
- [Simulación HRTEM](1-hrtem-simulation.md)
- [Simulación STEM](2-stem-simulation.md)
