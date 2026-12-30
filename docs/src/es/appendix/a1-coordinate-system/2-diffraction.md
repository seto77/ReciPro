# Apéndice A1.2. Sistema de coordenadas para la simulación de difracción

En el **Simulador de difracción**, el detector es un plano finito situado a una distancia fija de la muestra y puede estar inclinado respecto al haz incidente. Esta página define los sistemas de coordenadas que describen la geometría del detector y la muestra. Para el sistema de coordenadas básico (de orientación), véase [A1.1. Sistema de coordenadas básico y orientación del cristal](1-orientation.md).

!!! note "Z y Y difieren del sistema de orientación"
    En el sistema de coordenadas reales usado para la simulación de difracción, <span class="rp-steel">$Z$</span> es paralelo al haz e <span class="rp-steel">$Y$</span> apunta hacia abajo. En el sistema de coordenadas de orientación, el haz sigue la dirección <span class="rp-blue">$-Z$</span> e <span class="rp-green">$Y$</span> apunta hacia arriba.

## Antes de la rotación (detector normal al haz)

![Sistema de coordenadas del detector con el detector normal al haz](../../../assets/references/Coordinates4.png){width=500px}

Se definen tres sistemas de coordenadas:

- <span class="rp-steel">**Coordenadas reales** ($X$, $Y$, $Z$)</span> : coordenadas cartesianas 3D en mm, con la <span class="rp-steel">**muestra**</span> como origen. <span class="rp-steel">$Z$</span> es paralelo al haz; visto a lo largo de <span class="rp-steel">$Z$</span>, <span class="rp-steel">$X$</span> apunta a la derecha e <span class="rp-steel">$Y$</span> apunta hacia abajo. Cuando el detector es normal al haz, <span class="rp-steel">$X$ / $Y$</span> son paralelos a <span class="rp-brown">$X'$ / $Y'$</span>.
- <span class="rp-brown">**Coordenadas del detector** ($X'$, $Y'$)</span> : coordenadas 2D en mm sobre el plano del detector, con el pie de la perpendicular trazada desde la muestra al plano del detector (<span class="rp-brown">**foot**</span> en la figura) como origen. <span class="rp-brown">$X'$ / $Y'$</span> apuntan a la derecha / abajo en el detector y son paralelos a <span class="rp-cyan">$X''$ / $Y''$</span>.
- <span class="rp-cyan">**Coordenadas de píxel** ($X''$, $Y''$)</span> : coordenadas 2D en unidades de píxel, con la <span class="rp-cyan">**esquina superior izquierda**</span> del detector como origen, siguiendo las filas y columnas de píxeles del detector.

Cuando el detector es perpendicular al haz, el <span class="rp-brown">**pie de la perpendicular**</span> y el <span class="rp-red">**punto del haz directo** (*direct spot*)</span> coinciden, y <span class="rp-red">**longitud de cámara 1**</span> es igual a <span class="rp-brown">**longitud de cámara 2**</span>.

## Después de la rotación (detector inclinado)

![Sistema de coordenadas del detector con un detector inclinado](../../../assets/references/Coordinates5.png){width=500px}

La inclinación del detector se describe mediante dos parámetros:

| Parámetro | Descripción |
|-----------|-------------|
| <span class="rp-grass">$\varphi$</span> | Dirección del <span class="rp-grass">eje de rotación</span> — su ángulo respecto al eje <span class="rp-steel">$X$</span>, medido en el plano <span class="rp-steel">$XY$</span> (<span class="rp-steel">$Z$</span> = 0) |
| <span class="rp-grass">$\tau$</span> | Ángulo de rotación en torno a ese eje (regla de la mano derecha) |

Una vez inclinado el detector, el <span class="rp-red">**punto del haz directo**</span> y el <span class="rp-brown">**pie de la perpendicular**</span> ya no coinciden, y la <span class="rp-red">**Longitud de cámara 1**</span> y la <span class="rp-brown">**Longitud de cámara 2**</span> son distintas. En general, las direcciones <span class="rp-steel">$X$ / $Y$</span> tampoco coinciden con <span class="rp-brown">$X'$ / $Y'$</span>.

## Glosario de parámetros

| Término | Definición |
|------|------------|
| <span class="rp-red">**Punto del haz directo** (*Direct spot*)</span> | Intersección del haz incidente con el detector |
| <span class="rp-brown">**Pie de la perpendicular** (*Foot*)</span> | Punto donde la perpendicular trazada desde la muestra corta el plano del detector. Es el origen de las coordenadas del detector y solo coincide con el punto del haz directo cuando el detector es perpendicular al haz. Para superponer una imagen, indique la posición del pie en coordenadas de píxel |
| <span class="rp-red">**Longitud de cámara 1** (*Camera length 1*) ($C_1$)</span> | Distancia desde la muestra hasta el punto del haz directo (mm) |
| <span class="rp-brown">**Longitud de cámara 2** (*Camera length 2*) ($C_2$)</span> | Distancia desde la muestra hasta el pie de la perpendicular (mm) |
| **Tamaño de píxel** | Longitud del lado del píxel (mm). Solo se admiten píxeles cuadrados |
| **Ancho y alto del detector** | Número de píxeles en horizontal y en vertical |

## Dos definiciones del error de excitación $S_g$

ReciPro utiliza dos definiciones distintas del error de excitación:

- **Visualización cinemática y `SpotInfo()` (modo cinemático/de error de excitación)** : la distancia **radial** con signo desde el punto de la red recíproca hasta la esfera de Ewald, $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$, con el centro de la esfera $\boldsymbol{C} = (0, 0, k)$ y $k = 1/\lambda$. $S_g > 0$ significa que el punto está dentro de la esfera. No depende de la orientación de la superficie de la muestra.
- **Cálculo dinámico (Bethe)** : la distancia medida **a lo largo de la normal a la superficie de la muestra** $\boldsymbol{n}$, $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$, con $P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$ y $Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$. Se deduce de la condición de contorno en la superficie de la muestra.

Ambas coinciden casi por completo en incidencia normal (normal a la superficie paralela al haz), pero **no son la misma magnitud**; no las mezcle.
