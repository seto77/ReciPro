# Simulation de diffraction des rayons X / des neutrons

La **simulation de diffraction des rayons X / des neutrons** calcule les figures de diffraction des rayons X et des neutrons sur monocristal. C'est l'un des principaux modes du [simulateur de diffraction](index.md).

> Cette page répertorie chaque réglage qui apparaît à droite lorsque vous sélectionnez **Source d'onde** = **Rayons X** (ou **Neutrons**). Pour les opérations à l'échelle de la fenêtre, telles que le tracé et l'enregistrement, voir la [page de présentation](index.md).

Conditions GUI : Source d'onde = Rayons X / Neutrons · Optique = Faisceau parallèle / Précession (rayons X, ZOLZ) / Laue en retour (rayons X) · Calcul d'intensité = Erreur d'excitation / Cinématique & err. exc.

![Simulateur de diffraction en mode rayons X / neutrons](../../assets/cap-fr-auto/FormDiffractionSimulator-xray.png)

---

## Présentation

Les rayons X couramment utilisés en diffraction (Cu Kα₁, 0,15406 nm = 1,5406 Å) ont une longueur d'onde plus grande que celle des électrons d'un microscope électronique en transmission classique. La courbure de la sphère d'Ewald est donc plus prononcée et moins de nœuds du réseau réciproque satisfont en général simultanément la condition de diffraction. Lorsque la diffusion multiple est faible, la théorie cinématique peut fournir une approximation des intensités. ReciPro ne propose le calcul dynamique que pour les électrons.

---

## Source d'onde {#wave-length}

![Source d'onde](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Sélectionnez **Rayons X** comme **Source d'onde**. Les rayons X peuvent être spécifiés de deux manières : rayons X caractéristiques et rayonnement synchrotron.

### Rayons X caractéristiques

Le choix d'un **élément** et d'une **transition** fixe la longueur d'onde des rayons X caractéristiques. La transition est spécifiée en notation de Siegbahn (Kα₁ / Kα₂ / Kβ, etc.). Longueurs d'onde Kα₁ d'éléments représentatifs :

| Élément | Raie | Longueur d'onde (Å) | Énergie (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Rayonnement synchrotron

Réglez **Element** sur **0: Custom** et entrez directement l'énergie (keV) ou la longueur d'onde (Å). Toute longueur d'onde peut être utilisée.

---

## Optique {#incident-beam-mode}

![Optique](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Sélectionne la géométrie du faisceau incident. Trois modes sont disponibles pour les rayons X.

### Faisceau parallèle {#parallel}

L'onde plane standard. Un faisceau incident parallèle utilisé pour la SAED et la diffraction des rayons X sur monocristal.

### Précession (rayons X, ZOLZ) — chambre de précession {#precession-x-ray--precession-camera}

Simule une chambre de précession de rayons X. Il s'agit d'un cliché de précession qui capture une seule couche du réseau réciproque. Les anneaux de Debye sont dessinés comme des cercles de rayon $2L_2\sin\theta$ ($L_2$ = longueur de caméra 2), comme les cercles de l'échelle 2θ. <!-- 261105Cl 監査: DrawDebyeRing (C6) -->

### Laue en retour (rayons X) — Laue en réflexion {#back-laue-back-reflection-laue}

Simule une figure de Laue en réflexion avec des rayons X blancs (polychromatiques). Dans cette géométrie en réflexion, le détecteur est placé du côté de la source ; les champs d'énergie / de longueur d'onde et le sélecteur d'élément du contrôle **Source d'onde** sont masqués et **Flat white** est affiché à la place. Les taches sont projetées sur un détecteur plan **perpendiculaire au faisceau**, à la longueur de caméra, du côté de la source ; l'inclinaison du détecteur **Tau / Phi** de la [géométrie du détecteur](index.md#detector-geometry) n'est pas utilisée dans cette projection.

- Le spectre blanc est coupé à **50 keV** : les réflexions sont collectées jusqu'à $d = \lambda(50\ \text{keV})/2$, et aucune pondération spectrale n'est appliquée.
- Les harmoniques $n\mathbf{g}$ situées sur une même droite passant par l'origine tombent sur la même tache ; leurs $\lvert F\rvert^2$ sont additionnés sur la réflexion d'ordre le plus bas et les intensités des taches sont normalisées à la tache la plus intense.
- **Dispersion anomale (f', f'')** est désactivée (l'énergie n'est pas unique), et le **Rayon de tache** n'a pas d'unité dans ce mode.
- 2θ (position de la souris, étiquettes des taches et échelle 2θ) est l'angle de diffusion : 180° au trou du faisceau au centre, décroissant vers l'extérieur. <!-- 261105Cl 監査: Back Laue の 2θ (C13) -->
- Tous les cristaux sélectionnés sont dessinés ; avec plusieurs cristaux (ou avec **Couleur par cristal** activé), les taches de chaque cristal prennent la couleur de ce cristal. <!-- 261105Cl 監査: Back Laue の複数結晶 -->

> **Note** : Les options d'**Optique** suivent la source d'onde. **Précession (électrons)** et **Convergence (électrons)** n'apparaissent que lorsque **Électrons** est sélectionné, tandis que les options **Précession (rayons X, ZOLZ)** et **Laue en retour (rayons X)** ci-dessus n'apparaissent que lorsque **Rayons X** est sélectionné. Pour les neutrons, seul **Faisceau parallèle** est disponible. Selon l'état au moment de la capture, la capture d'écran peut ne pas afficher les options spécifiques aux rayons X.

---

## Calcul de l'intensité

![Intensity](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Ce réglage détermine le calcul des intensités des taches. Les descriptions qui suivent s'appliquent à la diffraction des rayons X en faisceau parallèle et en précession. En mode **Laue en retour (rayons X)**, les deux réglages utilisent le carré du module du facteur de structure et additionnent les intensités des harmoniques qui se superposent.

### Only excitation error

La taille ou la luminosité des taches dépend de la distance radiale à la sphère d'Ewald en faisceau parallèle, ou de la distance au plan de la zone de Laue d'ordre zéro en précession. La tache disparaît dès que cette distance atteint ou dépasse le **Rayon de tache** en mode **Sphère pleine**, ou trois fois ce rayon en mode **Gaussienne**. Le facteur de structure est ignoré.

Dans ce mode uniquement, les options suivantes apparaissent :

- **Exclure toutes les réflexions interdites** / **Exclure les réflexions interdites par le centrage du réseau** (par défaut : centrage du réseau uniquement) : masquer les réflexions interdites par le groupe d'espace. Les réflexions qui ne sont pas masquées sont dessinées dans les couleurs distinctes définies sous **Couleur de tache** (interdites par hélice/glissement et interdites par le réseau).
- **Dessiner toutes les taches avec le même rayon** donne à chaque tache retenue la taille et la luminosité qu'elle aurait si la condition de diffraction était satisfaite. Le seuil d'exclusion reste inchangé.

### Kinematical & excitation error

En plus de l'erreur d'excitation, le carré du module du facteur de structure $\lvert F_{hkl} \rvert^2$ est intégré à l'intensité. Ce calcul cinématique respecte les extinctions systématiques. Les facteurs de Lorentz et de polarisation ne sont pas inclus (il s'agit d'une simulation de la figure géométrique).

- **Dispersion anomale (f', f'')** (rayons X uniquement, activée par défaut) ajoute aux facteurs de diffusion atomiques, y compris ceux utilisés pour les anneaux de Debye, les corrections de dispersion anomale f′ et f″ à l'énergie choisie. Dans un cristal non centrosymétrique, la diffusion anomale peut rompre la loi de Friedel et donner des intensités différentes pour $hkl$ et $\bar h\bar k\bar l$ (paire de Bijvoet). L'écart dépend de la structure, de la réflexion et de l'énergie des rayons X. Cette option est désactivée en mode **Laue en retour (rayons X)**. Voir [Facteur de structure](../appendix/a2-beam-interaction/structure-factor.md).

> **Note** : La **théorie dynamique** est désactivée pour les rayons X (disponible uniquement lorsque le rayonnement électronique est sélectionné).

---

## Apparence des taches

![Appearance](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Contrôle la manière dont chaque tache de diffraction est rendue.

- **Sphère pleine / Gaussienne** : modèle géométrique du nœud du réseau réciproque. La description qui suit vaut pour un faisceau parallèle. **Sphère pleine** dessine la section transversale entre une sphère et la sphère d'Ewald ; avec **Cinématique & err. exc.**, le rayon de la sphère vaut $R \times I_\text{rel}^{1/3}$ (de sorte que le *volume* de la sphère est proportionnel à l'intensité relative), avec **Erreur d'excitation**, il vaut *R* lui-même. **Gaussienne** utilise la section transversale entre une gaussienne 3D avec σ = *R* et la sphère d'Ewald et omet les taches dont le nœud du réseau réciproque se trouve à une distance radiale de la sphère d'Ewald supérieure ou égale à $3R$.
- **Opacité** règle l'opacité des taches de 0 à 100 %. Pour **Sphère pleine**, 0 % correspond à une tache transparente et 100 % à une tache opaque. Pour **Gaussienne**, ce réglage multiplie l'opacité liée à l'intensité uniquement avec l'échelle de couleurs **Gray**.
- **Rayon de tache** (*R*) : rayon du point du réseau réciproque. La taille de la tache rendue est déterminée par la combinaison de **Apparence** et de **Calcul d'intensité**.
- **Luminosité** : actif uniquement en mode **Gaussienne**. Définit l'intensité intégrée de la gaussienne rendue.
- **Échelle de couleurs** (Gaussienne uniquement) : **Gray**, **Cold-warm**, **Spectrum** ou **Fire**.
- **Échelle log** (Gaussienne uniquement) : afficher les intensités sur une échelle logarithmique.
- **Couleur de tache** : couleurs des taches utilisées avec l'échelle de couleurs **Gray** (ce groupe est masqué pour les autres échelles de couleurs).
- **Couleur par cristal** : lorsque cette case est cochée, dessine les taches dans la couleur attribuée à chaque cristal.

---

## Anneaux de Debye (polycristallin)

Les anneaux de Debye d'un échantillon polycristallin peuvent être affichés. Activez **Anneaux de Debye** dans la barre d'outils (voir [Barre d'outils](index.md#toolbar)).

- **Ignorer l'intensité de diffraction** : dessine tous les anneaux avec la même couleur et la même intensité (utilisé pour une comparaison purement géométrique qui ignore le facteur de structure).
- **Afficher les étiquettes d'indices** : affiche les indices {*hkl*} près de chaque anneau (quatre indices {*hkil*} avec **Options ▸ Utiliser l'indice de Miller-Bravais (hkil)** activé, pour les axes hexagonaux). <!-- 261105Cl 監査: DrawDebyeRing (C23) -->

Les réglages détaillés se trouvent dans l'onglet Anneaux de Debye du [menu à onglets](index.md#drawing-overlay-tabs).

---

## Diffraction des neutrons

Pour simuler la diffraction des neutrons, sélectionnez **Neutrons** dans **Source d'onde**.
Entrez l'énergie (meV) ou la longueur d'onde (Å ou nm, au choix ; Å par défaut). **Optique** ne peut être que **Faisceau parallèle**. Le calcul de l'intensité peut être **Erreur d'excitation** ou **Cinématique & err. exc.** (**Théorie dynamique** n'est pas disponible). L'intensité cinématique utilise la longueur de diffusion des neutrons au lieu du facteur de diffusion atomique.

---

## Différences entre la diffraction des rayons X et des électrons

| Caractéristique | Diffraction des rayons X | Diffraction des électrons |
|---------|-------------------|----------------------|
| Longueur d'onde | Longue (0.5–2.5 Å) | Courte (0.02–0.04 Å) |
| Courbure de la sphère d'Ewald | Grande | Petite (presque plate) |
| Réflexions simultanées | Peu nombreuses | Nombreuses |
| Facteur de diffusion | Facteur de diffusion atomique $f(s)$ | Facteur de diffusion électronique $f_e(s)$ |
| Effets dynamiques | Généralement faibles | Importants |
| Règles d'extinction | Respectées en théorie cinématique. En pratique, la diffraction multiple peut faire apparaître des réflexions interdites | Peuvent être violées par la diffusion multiple |

---

## Opérations communes

Pour les opérations à l'échelle de la fenêtre, telles que la longueur de caméra, la géométrie du détecteur, l'enregistrement des figures et les réglages de couleur, voir la [page de présentation](index.md). La géométrie détaillée du détecteur est configurée dans la fenêtre de géométrie ci-dessous.

![Réglages de la géométrie du détecteur](../../assets/cap-fr-auto/FormDiffractionSimulatorGeometry.png)

---

## Voir aussi

- [Simulateur de diffraction (présentation)](index.md)
- [Simulation SAED](1-saed-simulation.md)
- [Simulation de diffraction électronique en précession (PED)](2-ped-simulation.md)
- [Simulation de diffraction électronique à faisceau convergent (CBED)](3-cbed-simulation.md)
- [Système de coordonnées — orientation du cristal](../appendix/a1-coordinate-system/1-orientation.md)
