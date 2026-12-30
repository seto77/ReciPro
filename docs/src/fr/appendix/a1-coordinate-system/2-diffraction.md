# Annexe A1.2. Système de coordonnées pour la simulation de diffraction

Dans le **Simulateur de diffraction**, le détecteur est un plan fini placé à une distance fixe de l'échantillon, et il peut être incliné par rapport au faisceau incident. Cette page définit les systèmes de coordonnées qui décrivent la géométrie du détecteur et de l'échantillon. Pour le système de coordonnées de base (orientation), voir [A1.1. Système de coordonnées de base et orientation du cristal](1-orientation.md).

!!! note "Z et Y diffèrent du système d'orientation"
    Dans le repère de l'espace réel utilisé pour la simulation de diffraction, <span class="rp-steel">$Z$</span> est parallèle au faisceau et <span class="rp-steel">$Y$</span> pointe vers le bas. Dans le système de coordonnées d'orientation, le faisceau est dirigé selon <span class="rp-blue">$-Z$</span> et <span class="rp-green">$Y$</span> pointe vers le haut.

## Avant la rotation (détecteur perpendiculaire au faisceau)

![Système de coordonnées du détecteur avec le détecteur perpendiculaire au faisceau](../../../assets/references/Coordinates4.png){width=500px}

Trois systèmes de coordonnées sont définis :

- <span class="rp-steel">**Coordonnées réelles** ($X$, $Y$, $Z$)</span> : coordonnées cartésiennes 3D en mm, avec l'<span class="rp-steel">**échantillon**</span> comme origine. <span class="rp-steel">$Z$</span> est parallèle au faisceau ; vu selon <span class="rp-steel">$Z$</span>, <span class="rp-steel">$X$</span> pointe vers la droite et <span class="rp-steel">$Y$</span> vers le bas. Lorsque le détecteur est perpendiculaire au faisceau, <span class="rp-steel">$X$ / $Y$</span> sont parallèles à <span class="rp-brown">$X'$ / $Y'$</span>.
- <span class="rp-brown">**Coordonnées du détecteur** ($X'$, $Y'$)</span> : coordonnées 2D en mm sur le plan du détecteur, avec pour origine le pied de la perpendiculaire abaissée de l'échantillon sur le plan du détecteur (<span class="rp-brown">**foot**</span> sur la figure). <span class="rp-brown">$X'$ / $Y'$</span> pointent vers la droite / le bas sur le détecteur et sont parallèles à <span class="rp-cyan">$X''$ / $Y''$</span>.
- <span class="rp-cyan">**Coordonnées en pixels** ($X''$, $Y''$)</span> : coordonnées 2D en unités de pixels, avec le <span class="rp-cyan">**coin supérieur gauche**</span> du détecteur comme origine, suivant les lignes et colonnes de pixels du détecteur.

Lorsque le détecteur est perpendiculaire au faisceau, le <span class="rp-brown">**foot**</span> et le <span class="rp-red">**direct spot**</span> coïncident, et <span class="rp-red">**Camera length 1**</span> est égal à <span class="rp-brown">**Camera length 2**</span>.

## Après la rotation (détecteur incliné)

![Système de coordonnées du détecteur avec un détecteur incliné](../../../assets/references/Coordinates5.png){width=500px}

L'inclinaison du détecteur est décrite par deux paramètres :

| Paramètre | Description |
|-----------|-------------|
| <span class="rp-grass">$\varphi$</span> | Direction de l'<span class="rp-grass">axe de rotation</span> — son angle par rapport à l'axe <span class="rp-steel">$X$</span>, mesuré dans le plan <span class="rp-steel">$XY$</span> (<span class="rp-steel">$Z$</span> = 0) |
| <span class="rp-grass">$\tau$</span> | Angle de rotation autour de cet axe (vis à droite) |

Une fois le détecteur incliné, le <span class="rp-red">**direct spot**</span> et le <span class="rp-brown">**foot**</span> ne coïncident plus, et <span class="rp-red">**Camera length 1**</span> et <span class="rp-brown">**Camera length 2**</span> diffèrent. Les directions <span class="rp-steel">$X$ / $Y$</span> ne coïncident généralement plus non plus avec <span class="rp-brown">$X'$ / $Y'$</span>.

## Glossaire des paramètres

| Terme | Définition |
|------|------------|
| <span class="rp-red">**Direct spot**</span> | Intersection du faisceau incident avec le détecteur |
| <span class="rp-brown">**Foot**</span> | Le pied de la perpendiculaire abaissée de l'échantillon sur le plan du détecteur ; origine des coordonnées du détecteur. Ne coïncide avec le direct spot que lorsque le détecteur est perpendiculaire au faisceau. En mode image superposée, la position du foot est définie en coordonnées en pixels |
| <span class="rp-red">**Camera length 1** ($C_1$)</span> | Distance de l'échantillon au direct spot (mm) |
| <span class="rp-brown">**Camera length 2** ($C_2$)</span> | Distance de l'échantillon au foot (mm) |
| **Pixel size** | Longueur du côté d'un pixel (carré) (mm) ; seuls les pixels carrés sont pris en charge |
| **Detector width / height** | Nombre de pixels horizontalement / verticalement |

## Deux définitions de l'erreur d'excitation $S_g$

ReciPro utilise deux définitions différentes de l'erreur d'excitation :

- **Affichage cinématique et `SpotInfo()` (mode cinématique/erreur d'excitation)** : la distance **radiale** signée entre le nœud du réseau réciproque et la sphère d'Ewald, $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$, avec le centre de la sphère $\boldsymbol{C} = (0, 0, k)$ et $k = 1/\lambda$. $S_g > 0$ signifie que le nœud se trouve à l'intérieur de la sphère. Elle ne dépend pas de l'orientation de la surface de l'échantillon.
- **Calcul dynamique (Bethe)** : la distance mesurée **le long de la normale à la surface de l'échantillon** $\boldsymbol{n}$, $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$, avec $P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$ et $Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$. Elle découle de la condition aux limites à la surface de l'échantillon.

Les deux coïncident presque en incidence normale (normale à la surface parallèle au faisceau), mais ce **ne sont pas la même grandeur** ; ne les mélangez pas.
