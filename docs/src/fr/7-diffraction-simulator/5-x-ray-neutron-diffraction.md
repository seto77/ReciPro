# Simulation de diffraction des rayons X / des neutrons

La **simulation de diffraction des rayons X / des neutrons** calcule les figures de diffraction des rayons X et des neutrons sur monocristal. C'est l'un des principaux modes du [simulateur de diffraction](index.md).

> Pour les opérations communes à tous les modes, telles que le tracé et l'enregistrement, voir la [page de présentation](index.md).

Conditions GUI : Source d'onde = Rayons X / Neutrons · Optique = Faisceau parallèle / Précession (rayons X, ZOLZ) / Laue en retour (rayons X) · Calcul d'intensité = Erreur d'excitation / Cinématique & err. exc.

![Simulateur de diffraction en mode rayons X / neutrons](../../assets/cap-fr-auto/FormDiffractionSimulator-xray.png)

---

## Présentation

Les rayons X couramment utilisés en diffraction ont une longueur d'onde plus grande que celle des électrons d'un microscope électronique en transmission classique. La courbure de la sphère d'Ewald est donc plus prononcée et moins de nœuds du réseau réciproque satisfont en général simultanément la condition de diffraction. Lorsque la diffusion multiple est faible, la théorie cinématique peut fournir une approximation des intensités. ReciPro ne propose le calcul dynamique que pour les électrons.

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

Réglez **Élément** sur **0: Custom** et entrez directement l'énergie (keV) ou la longueur d'onde (Å). Toute longueur d'onde peut être utilisée.

---

## Optique {#incident-beam-mode}

![Optique](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Trois modes sont disponibles pour les rayons X.

### Faisceau parallèle {#parallel}

Une onde plane est incidente sur le cristal.

### Précession (rayons X, ZOLZ) — chambre de précession {#precession-x-ray--precession-camera}

Simule un cliché de précession de rayons X, qui n'enregistre que la couche de la zone de Laue d'ordre zéro (ZOLZ) du réseau réciproque. Les anneaux de Debye sont dessinés comme des cercles de rayon $2L_2\sin\theta$ ($L_2$ = longueur de caméra 2), comme les cercles de l'échelle 2θ.

### Laue en retour (rayons X) — Laue en réflexion {#back-laue-back-reflection-laue}

Simule une figure de Laue en réflexion avec des rayons X blancs (polychromatiques). Les champs d'énergie / de longueur d'onde et le sélecteur d'élément du contrôle **Source d'onde** sont masqués et **Flat white** est affiché à la place. Les taches sont projetées sur un détecteur plan **perpendiculaire au faisceau**, à la longueur de caméra, du côté de la source. L'inclinaison du détecteur **Tau / Phi** de la [géométrie du détecteur](index.md#detector-geometry) n'est pas utilisée.

- Le spectre blanc est coupé à **50 keV** : les réflexions sont collectées jusqu'à $d = \lambda(50\ \text{keV})/2$, et aucune pondération spectrale n'est appliquée.
- Les harmoniques $n\mathbf{g}$ situées sur une même droite passant par l'origine tombent sur la même tache ; leurs $\lvert F\rvert^2$ sont additionnés et normalisés à la tache la plus intense.
- **Dispersion anomale (f', f'')** est désactivée (l'énergie n'est pas unique), et le **Rayon de tache** n'a pas d'unité dans ce mode.
- 2θ (position de la souris, étiquettes des taches et échelle 2θ) est l'angle de diffusion : 180° au trou du faisceau au centre, décroissant vers l'extérieur.
- Avec plusieurs cristaux (ou avec **Couleur par cristal** activé), les taches de chaque cristal prennent la couleur de ce cristal.

---

## Calcul de l'intensité

![Intensity](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Les descriptions qui suivent s'appliquent à la diffraction des rayons X en faisceau parallèle et en précession. En mode **Laue en retour (rayons X)**, les deux réglages utilisent le carré du module du facteur de structure et additionnent les intensités des harmoniques qui se superposent.

### Only excitation error

La taille ou la luminosité des taches dépend de la distance radiale à la sphère d'Ewald en faisceau parallèle, ou de la distance au plan de la zone de Laue d'ordre zéro en précession. Le seuil d'exclusion et les options propres à ce mode (réflexions interdites, etc.) sont les mêmes qu'en [SAED](1-saed-simulation.md#erreur-dexcitation-seule).

### Kinematical & excitation error

En plus de l'erreur d'excitation, le carré du module du facteur de structure $\lvert F_{hkl} \rvert^2$ est intégré à l'intensité. Les facteurs de Lorentz et de polarisation ne sont pas inclus.

- **Dispersion anomale (f', f'')** (rayons X uniquement, activée par défaut) ajoute aux facteurs de diffusion atomiques, y compris ceux utilisés pour les anneaux de Debye, les corrections de dispersion anomale f′ et f″ à l'énergie choisie. Dans un cristal non centrosymétrique, cela peut rompre la loi de Friedel et donner des intensités différentes pour $hkl$ et $\bar h\bar k\bar l$ (paire de Bijvoet). Voir [Facteur de structure](../appendix/a2-beam-interaction/structure-factor.md).

---

## Apparence des taches

![Appearance](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Les réglages sont les mêmes que dans l'[apparence des taches de la SAED](1-saed-simulation.md#spot-appearance).

---

## Anneaux de Debye (polycristallin)

Activez **Anneaux de Debye** dans la barre d'outils pour afficher les anneaux de Debye d'un échantillon polycristallin. Les réglages se trouvent dans l'onglet Anneaux de Debye des [onglets de superposition du tracé](index.md#drawing-overlay-tabs).

---

## Diffraction des neutrons

Pour simuler la diffraction des neutrons, sélectionnez **Neutrons** dans **Source d'onde**.
Entrez l'énergie (meV) ou la longueur d'onde (Å ou nm, au choix ; Å par défaut). **Optique** ne peut être que **Faisceau parallèle**, et le calcul de l'intensité est **Erreur d'excitation** ou **Cinématique & err. exc.** L'intensité cinématique utilise la longueur de diffusion des neutrons au lieu du facteur de diffusion atomique.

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

La géométrie du détecteur se règle dans la fenêtre ci-dessous (voir [Géométrie du détecteur](index.md#detector-geometry)).

![Réglages de la géométrie du détecteur](../../assets/cap-fr-auto/FormDiffractionSimulatorGeometry.png)

---

## Voir aussi

- [Simulateur de diffraction (présentation)](index.md)
- [Simulation SAED](1-saed-simulation.md)
- [Simulation de diffraction électronique en précession (PED)](2-ped-simulation.md)
- [Simulation de diffraction électronique à faisceau convergent (CBED)](3-cbed-simulation.md)
- [Système de coordonnées — orientation du cristal](../appendix/a1-coordinate-system/1-orientation.md)
