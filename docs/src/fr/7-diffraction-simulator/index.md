---
title: Diffraction Simulator
---

# Simulateur de diffraction

Le **Simulateur de diffraction** simule les diagrammes de diffraction des rayons X, des neutrons et des électrons d'un monocristal.

![Simulateur de diffraction](../../assets/cap-fr-auto/FormDiffractionSimulator.png)

La zone de tracé du diagramme de diffraction se trouve à gauche et le panneau **Paramètres de simulation** à droite. La combinaison de la source d'onde et de l'optique détermine le mode (diffraction des rayons X, diffraction des neutrons, SAED, PED, CBED), et les panneaux de droite changent en conséquence.

---

## Comment cette page et les pages de mode se répartissent le travail

Cette page décrit les opérations communes à tous les modes. Pour les éléments des **Paramètres de simulation**, voir la page de chaque mode dans l'[aperçu rapide des modes](#aperçu-rapide-des-modes).

Le **simulateur ALCHEMI** n'est pas un mode, mais une fenêtre enfant ouverte depuis le menu **Options** ([Simulation ALCHEMI](4-alchemi-simulation.md)).

Masquer le simulateur de diffraction masque aussi toutes ses fenêtres enfants. Lorsqu'il est de nouveau affiché, seule la fenêtre CBED (en mode convergence) se rouvre d'elle-même.

---

## Aperçu rapide des modes

| Source d'onde | Optique | Mode | Page |
|------------|--------------------|------|------|
| Électrons | Faisceau parallèle | SAED (diffraction électronique à sélection d'aire) | [Simulation SAED](1-saed-simulation.md) |
| Électrons | Précession (électrons) | PED (diffraction électronique en précession) | [Simulation PED](2-ped-simulation.md) |
| Électrons | Convergence (électrons) | CBED (diffraction électronique en faisceau convergent) | [Simulation CBED](3-cbed-simulation.md) |
| Rayons X | Faisceau parallèle | Diffraction des rayons X | [Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md) |
| Rayons X | Précession (rayons X, ZOLZ) | Précession rayons X (caméra de précession) | [Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md) |
| Rayons X | Laue en retour (rayons X) | Laue en rétroréflexion | [Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md) |
| Neutrons | Faisceau parallèle | Diffraction des neutrons | [section neutrons de la Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md) |

> **Note** : Changer de source d'onde ramène toujours l'optique sur **Faisceau parallèle**. Sélectionner **Précession (électrons)** ou **Convergence (électrons)** bascule automatiquement le calcul d'intensité sur **Théorie dynamique**. **Théorie dynamique** n'est proposée que pour les électrons (choisir les rayons X ou les neutrons revient à **Cinématique & err. exc.**).

---

## Raccourcis clavier et souris

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glissement gauche près du centre | Incliner le cristal |
| Glissement gauche dans la zone extérieure | Faire pivoter le cristal autour de l'axe du faisceau |
| Double-clic gauche sur une réflexion | Afficher les détails de la réflexion (indice, *d*, facteur de structure, erreur d'excitation) |
| Glissement milieu | Déplacer le diagramme |
| <kbd>CTRL</kbd> + Glissement milieu | Déplacer le centre du détecteur (lorsque la zone du détecteur est affichée) |
| Molette de la souris | Zoomer / dézoomer d'un facteur ×2 par cran ; le point sous le curseur est amené au centre de la vue (avec **Fixer** coché, le centre fixe est conservé) |
| Clic droit | Dézoomer (×1/1.2) |
| Glissement droit d'un cadre | Zoomer sur la région sélectionnée |
| Double-clic droit sur la barre d'état | Copier un résumé textuel des réglages actuels (cristal et angles d'Euler, source, optique, calcul d'intensité, géométrie du détecteur, etc.) |
| Double-clic droit sur un bouton de couche actif (**Taches** / **Lignes de Kikuchi** / **Anneaux de Debye** / **Échelle**) | Faire clignoter cette couche |

Le menu **Aide raccourcis clavier** de la fenêtre contient aussi cette liste. Les raccourcis de rotation du cristal de la fenêtre principale (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + touches fléchées) fonctionnent ici aussi.

→ Voir **[21. Raccourcis clavier et souris](../21-shortcuts.md)** pour toutes les fenêtres, y compris les fenêtres enfants.

---

## Zone principale

### Position de la souris

La ligne **Position de la souris :** au-dessus du diagramme affiche, pour la position du curseur, *d* et *d*⁻¹ (en nm et nm⁻¹ ou en Å et Å⁻¹, selon l'unité de longueur de la fenêtre principale) et 2θ (en degrés et en rad, ou en mrad en dessous de 0.1 rad). Cocher **Détails** ajoute les coordonnées du détecteur (mm, origine = pied de la perpendiculaire issue de l'échantillon), les coordonnées de l'espace réel (mm, origine = cristal) et les coordonnées de l'espace réciproque (nm⁻¹). En mode Laue en retour, les valeurs de *d* et de l'espace réciproque sont affichées sous la forme « - », et 2θ est l'angle de diffusion (180° au trou du faisceau, au centre, et décroissant vers l'extérieur).

---

## Menu Fichier

![Menu Fichier](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Élément de menu | Description |
|-----------|-------------|
| **Enregistrer l'image** | Enregistrer le diagramme de diffraction affiché, **Comme image (format PNG)** ou **Comme métafichier (EMF/SVG/PDF)**. Le type de fichier choisi dans la boîte de dialogue d'enregistrement détermine le format du métafichier. Les taches, les indices et les étiquettes restent vectoriels ; en PDF, certains textes peuvent être convertis en tracés. Les fichiers PNG contiennent aussi les conditions du calcul sous forme de texte en anglais (*Description*). |
| **Enregistrer la zone du détecteur** | Enregistrer uniquement la zone du détecteur (PNG / EMF / SVG / PDF) sur la grille de pixels du détecteur. Affiché uniquement lorsque la zone du détecteur est visible. Si une image superposée est chargée, on vous demande s'il faut l'inclure. |
| **Enregistrer les disques CBED** | Mode CBED uniquement : enregistrer les disques calculés **comme images individuelles (format PNG / TIFF)** ou **comme image collective (format PNG / TIFF)**. Toujours les disques CBED, même lorsque la zone du détecteur est affichée. Le TIFF contient l'intensité calculée (faisceau incident = 1), indépendante de la luminosité et de γ ; le PNG contient les couleurs affichées. Les deux contiennent les conditions du calcul sous forme de texte en anglais. |
| **Copier** | Copier l'image affichée dans le presse-papiers (**comme image** / **comme métafichier (EMF)**). |
| **Copier la zone du détecteur** | Copier dans le presse-papiers la même zone que **Enregistrer la zone du détecteur**. |
| **Copier les disques CBED** | Mode CBED uniquement : copier les disques **comme image collective**. |
| **Enregistrer la vidéo** | Enregistrer une vidéo du **Cliché de diffraction** ou de la vue **Espace réciproque**. |
| **Mise en page / Aperçu avant impression / Imprimer** | Imprimer le diagramme affiché. |

### Préréglages

![Menu Préréglages](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Ne règle que le rayonnement et son énergie : **Électron 300 kV**, **Électron 200 kV**, **Électron 120 kV**, **Rayons X 30 keV**, **Rayons X 20 keV**, **Rayons X 17.48 keV (MoKα₁)** et **Rayons X 8.048 keV (CuKα₁)** (les deux derniers sélectionnent respectivement les raies caractéristiques Kα₁ du Mo et du Cu).

### Menus Options et Aide

| Élément de menu | Description |
|-----------|-------------|
| **Options > Compression dynamique** | Ouvre la fenêtre [Compression dynamique](#compression-dynamique) (avec la fenêtre de géométrie du détecteur). |
| **Options > Simulateur ALCHEMI...** | Ouvre le [simulateur ALCHEMI](4-alchemi-simulation.md). |
| **Aide > Concept de base de la méthode de Bethe** | Ouvre l'[annexe sur les ondes de Bloch](../appendix/a3-bloch-wave/index.md) du manuel en ligne dans le navigateur. |

---

## Barre d'outils {#toolbar}

![Barre d'outils](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Bouton | Description |
|--------|-------------|
| Taches / Lignes de Kikuchi / Anneaux de Debye / Échelle | Afficher / masquer chaque couche |
| Index / d / 1/d / Distance / 2θ / χ / Err. d'excit. / Intensité | Choix de l'étiquette attachée à chaque réflexion |

---

## Informations sur l'écran et le détecteur

### Écran

![Paramètres d'affichage](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Élément | Description |
|------|-------------|
| **Résolution** | La taille d'un pixel d'écran, en **mm/px** (sur le plan du détecteur) ou en **nm⁻¹/px** (au choix ; 0.08 mm/px par défaut). C'est une échelle d'affichage : elle n'a pas besoin de correspondre à la taille réelle des pixels du détecteur et change lorsque vous zoomez avec la souris. |
| **Taille (L×H)** | Largeur et hauteur en pixels de la zone de tracé. La limite supérieure dépend de la résolution de votre écran. |
| **Définir le centre à / Fixer** | Place le centre de la zone de tracé sur le pied de la perpendiculaire (**pied de perpend.**), la **tache directe** ou le centre du **détecteur** (ce dernier uniquement lorsqu'une zone de détecteur est définie). Avec **Fixer** coché (par défaut), le centre reste à cet endroit et le déplacement à la souris est désactivé. |
| **Retournement horizontal / Retournement vertical / Image négative** | Retournements horizontal et vertical et inversion des couleurs, pour faire correspondre l'orientation ou le contraste d'une image expérimentale. **Image négative** n'inverse pas les couleurs des cristaux, les échelles de couleurs de l'affichage gaussien, la vue 3-D ni une image superposée. |
| **Espace réciproque** | Ouvre, à côté du diagramme, une vue 3-D de la sphère d'Ewald et des points du réseau réciproque, montrant quelles réflexions sont excitées. Son panneau **Options** règle les couleurs (taches proches / éloignées de la sphère d'Ewald, sphère d'Ewald, origine, guide de direction), le rayon des taches en 3-D (nm⁻¹), le seuil d'intensité relative (%), la transparence des taches éloignées de la sphère d'Ewald, les étiquettes et la direction de vue (boutons fléchés avec un **Pas** angulaire, **Réinit. la vue**). |

### Détecteur (longueur de caméra)

![Géométrie détecteur & image superposée](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Long. caméra 2** : Distance (mm) de l'échantillon au pied de la perpendiculaire abaissée sur le plan du détecteur (1000 mm par défaut). Elle est égale à la longueur de caméra usuelle lorsque le détecteur n'est pas incliné (τ = 0).
- **Détails** : Ouvre la fenêtre des réglages de [Géométrie du détecteur](#detector-geometry).

### Divers {#misc}

![Divers](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Sensibilité de rotation** : Amplitude de la rotation du cristal par pixel de glissement de la souris.
- **Simulation du porte-objet MET** : Ouvre la fenêtre décrite dans la section suivante.

---

## Simulation du porte-objet MET

![Simulation du porte-objet MET](../../assets/cap-fr-auto/FormDiffractionSimulatorHolder.png)

Le réglage des angles d'inclinaison d'un **porte-objet MET** à double inclinaison (**Inclinaison X** = rotation primaire, **Inclinaison Y** = rotation secondaire) met à jour le diagramme de diffraction et l'orientation du cristal. Les orientations accessibles peuvent être affichées sur un stéréonet.

- **Lier à la direction actuelle** : prend l'orientation actuelle du cristal comme référence du porte-objet, aux valeurs Inclinaison X / Inclinaison Y indiquées.
- **Réglages MET** : la direction sur le stéréonet vers laquelle une inclinaison X positive déplace le repère du porte-objet (−29° par défaut ; l'axe de rotation de l'inclinaison X est à 90° de celle-ci) et la polarité de l'inclinaison Y (+ : une inclinaison Y positive déplace le repère à 90° dans le sens antihoraire de cette direction).
- **↻ rotation 180°** : fait tourner le cristal de 180° autour du faisceau, même lorsqu'un axe ou un plan est fixé dans la fenêtre principale.
- **Double-clic gauche sur le stéréonet** : règle l'inclinaison du porte-objet sur ce point.
- **Activer les touches fléchées** : si coché, ←/→ modifient l'inclinaison X et ↑/↓ l'inclinaison Y tant que cette fenêtre est active (pas de 0.1–2°, 0.2° par défaut).

Si le cristal ou son orientation a été modifié dans une autre fenêtre, l'orientation et l'inclinaison à cet instant deviennent la nouvelle référence lorsque cette fenêtre est de nouveau affichée ou lorsque Inclinaison X / Inclinaison Y est modifiée.

---

## Onglets de superposition du tracé {#drawing-overlay-tabs}

Les onglets Lignes de Kikuchi, Anneaux de Debye et Échelle sont actifs lorsque la couche correspondante est activée dans la barre d'outils.

### Général

![Onglet Général](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Définit la **Taille du texte** des étiquettes, ainsi que les couleurs du **Texte** des étiquettes, du repère **Pied de perpendiculaire de l'échantillon**, du repère **Position directe** et du **Fond** (les deux repères peuvent être désactivés). Les couleurs des taches se règlent dans **Apparence** de chaque mode.

### Lignes de Kikuchi

![Onglet Lignes de Kikuchi](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Onglet Kikuchi (mode Dynamique)](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- **Sélection des réflexions** : Choisit quelles réflexions génèrent les lignes de Kikuchi. Soit **Facteur de structure** (les *N* premières réflexions selon $\lvert F_{hkl}\rvert$ décroissant, avec les réflexions équivalentes par symétrie qui suivent immédiatement la dernière retenue, champ **Max.** ; 1–1000, 100 par défaut), soit **Seuil 1/d** (toutes les réflexions dont le 1/d est inférieur au seuil ; 0–100 nm⁻¹, 10 par défaut).
- **Mode** : Manière de tracer les lignes de Kikuchi (**Cinématique** par défaut).
    - **Géométrique** : toutes les lignes sélectionnées dans une couleur fixe.
    - **Cinématique** : l'obscurité des lignes suit l'intensité relative cinématique de chaque réflexion.
    - **Dynamique** : profils de bandes dynamiques à deux ondes ayant pour source la diffusion thermique diffuse. Des lignes claires d'excès apparaissent du côté des grands angles et des lignes sombres de déficit vers le faisceau direct. L'épaisseur de l'échantillon est partagée avec les réglages d'intensité. Seules les formes relatives des profils sont significatives ; ne considérez l'asymétrie excès/déficit des bandes faibles que comme une indication. Des lignes géométriques sont tracées pendant le calcul ainsi que pour les rayons X et les neutrons (l'avis indique alors *Électrons seulement : lignes*).
- **Réglages Géométrique / Cinématique** : **Couleur des lignes de Kikuchi** et **Largeur de ligne**.
- **Réglages Dynamique** :
    - **Excès** / **Déficit** : couleurs du côté clair (contraste positif) et sombre (contraste négatif) des bandes.
    - **Bandes** : Nombre de bandes tracées (les *N* meilleures par contraste dynamique ; 1–50, 30 par défaut).
    - **Qualité** : Points d'échantillonnage à travers chaque bande (Rapide 65 / Standard 129 / Élevée 257 ; Standard par défaut).
    - **Contraste** : Gain d'affichage appliqué au contraste des bandes avant compression.
    - **Échelle** : Courbe de compression de luminosité (Linear / Log / Tanh ; Tanh par défaut). C'est une transformation d'affichage, pas une réponse physique de caméra.
    - **Luminosité fixe** : Fige la normalisation de luminosité, p. ex. pour comparer différentes orientations ou épaisseurs.
    - La ligne grise affiche des avis et le nombre de bandes tracées. *source-loss unbalanced* signifie que la génération de la diffusion diffuse et l'absorption de l'onde électronique sont calculées avec des modèles différents. *B→0.5 Å²* signifie que *B* = 0,5 Å² est utilisé pour les atomes dont le *B* n'est pas défini ou est pratiquement nul (les données du cristal ne sont pas modifiées).

### Anneaux de Debye

![Onglet Anneaux de Debye](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Ignorer l'intensité de diffraction** : Trace tous les anneaux de Debye avec la même couleur et la même intensité, en ignorant le facteur de structure du cristal. Utilisez-le pour une comparaison purement géométrique.
- **Afficher les étiquettes d'indices** : Affiche les indices {*hkl*} à proximité de chaque anneau (quatre indices {*hkil*} lorsque **Options ▸ Utiliser l'indice de Miller-Bravais (hkil)** est activé dans la fenêtre principale et que le cristal utilise des axes hexagonaux).

### Échelle

![Onglet Échelle](../../assets/cap-fr-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **Ligne d'échelle 2θ / Ligne d'échelle azimutale** : **2θ** représente un angle de diffusion constant (cercles concentriques ; le centre vaut 180° en mode Laue en retour), l'**azimut** représente un angle azimutal constant (lignes radiales depuis le centre). Les couleurs sont configurables indépendamment.
- **Largeur de ligne** : Épaisseur des lignes d'échelle.
- **Division** : Densité des lignes d'échelle, **Fine** / **Moyenne** (par défaut) / **Grossière**.
- **Afficher les étiquettes d'échelle** : Indique si des étiquettes numériques sont tracées sur les lignes d'échelle.

---

## Informations sur les réflexions de diffraction {#diffraction-spot-information}

Pour consulter les grandeurs calculées pour chaque réflexion, cliquez sur **Détails des taches** dans le panneau **Calcul d'intensité**. Les colonnes Φ, intensité et intensité cumulée ont un sens en SAED dynamique et en PED. Les amplitudes et les intensités à l'intérieur des disques CBED n'y figurent pas. Pour les rayons X et les neutrons, $S_g$, $P_g$ et $Q_g$ sont calculés avec la longueur d'onde réelle (sans correction de réfraction) et les colonnes de potentiel sont masquées.

![Informations sur les réflexions de diffraction](../../assets/cap-fr-auto/FormDiffractionSpotInfo.png)

### Schéma et définitions

Le schéma (en haut à gauche) montre les vecteurs sur la sphère d'Ewald et définit les grandeurs utilisées dans le tableau ($\hat{\mathbf{n}}$ est le vecteur unitaire normal à la surface de l'échantillon, $\mathbf{k}$ est le vecteur d'onde incident, $\mathbf{g}$ est le vecteur du réseau réciproque).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Erreur d'excitation :** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Fonction d'évaluation** : $R = |\mathbf{g}|\, Q_g^2$ — les réflexions de plus faible valeur sont incluses en premier dans le calcul dynamique. Pour le faisceau transmis $g=0$, on a $R=0$. En SAED dynamique et en PED, le tableau présente normalement les réflexions par ordre croissant de $R$.

### Colonnes du tableau

| Colonne | Signification |
|--------|---------|
| **R** | fonction d'évaluation (ci-dessus) |
| **h, k, (i,) l** | indices de Miller (*i* ne s'affiche que pour les cristaux décrits en axes hexagonaux, lorsque les indices de Miller–Bravais sont activés) |
| **d** | distance interréticulaire (nm) |
| **gX, gY, gZ** | composantes du vecteur du réseau réciproque *g* (1/nm) |
| **\|g\|** | norme de *g* (1/nm) |
| **Vg re / Vg im** | coefficient de Fourier du potentiel cristallin pour la diffusion élastique, $V_g$ (réel / imaginaire) |
| **V'g re / V'g im** | potentiel imaginaire (d'absorption) pour la diffusion thermique diffuse (TDS), $V'_g$ (réel / imaginaire) |
| **Sg** | erreur d'excitation (ci-dessus ; 1/nm) |
| **Pg, Qg** | grandeurs auxiliaires (ci-dessus) |
| **Φ re / Φ im** | Parties réelle et imaginaire de l'amplitude complexe $\Phi$ à la surface de sortie en SAED dynamique. En PED, la partie réelle vaut la racine carrée de l'intensité moyennée sur les orientations et la partie imaginaire est nulle. Aucune information de phase n'est conservée. |
| **\|Φ\|^2** | intensité diffractée $\lvert\Phi\rvert^2$ de cette réflexion |
| **Σ\|Φ\|^2** | Somme des $\lvert\Phi\rvert^2$ jusqu'à la ligne courante incluse. La somme finale permet de vérifier approximativement la conservation de l'intensité si l'absorption est négligeable et les faisceaux presque parallèles. |

### Unités de potentiel et autres commandes

- **Unité de potentiel :** fait basculer le potentiel affiché entre **Vg [eV]** (énergie potentielle de l'électron, eV) et **Ug [nm⁻²]** (la grandeur mise à l'échelle $U_g = (2 m_0/h^2)\, V_g$ qui entre dans les équations des ondes de Bloch). Les en-têtes de colonnes changent en conséquence entre *Vg / V'g* et *Ug / U'g*. Affiché uniquement pour les électrons.
- Au-dessus du tableau sont affichés la tension d'accélération, la longueur d'onde ($\lambda = 1/k_\text{vac}$), le rapport de masse relativiste $m/m_0$, le rapport de vitesse $v/c$, le volume de la maille, l'épaisseur de l'échantillon (calcul dynamique ; en CBED, l'épaisseur choisie dans la fenêtre CBED) et le demi-angle de convergence α (CBED). Les éléments sans objet affichent « - ».
- **Note 1 :** l'unité de longueur est le **nm**, pas l'Å. **Note 2 :** l'unité de nombre d'onde est le **1/nm**, pas le 2π/nm.
- **Chiffre significatif** fixe le nombre de chiffres significatifs affichés dans le tableau (1–16, 4 par défaut). **Ajuster auto. la largeur des colonnes** adapte la largeur de chaque colonne à son contenu.
- **Copier dans le presse-papiers** / **Enregistrer en CSV** : exporte les colonnes visibles sous forme de texte pouvant être collé dans un tableur, ou dans un fichier CSV. Tous deux commencent par des lignes `# key: value` donnant les conditions de calcul. Le séparateur décimal du fichier CSV est toujours le point. La copie regroupe les indices dans une cellule ; le CSV les sépare en colonnes distinctes.

---

## Géométrie du détecteur {#detector-geometry}

Une fenêtre pour régler la géométrie du détecteur (longueur de caméra, inclinaison) et superposer une image expérimentale. Ouvrez-la via **Détails** dans le panneau **Géométrie détecteur & image superposée**. Pour les définitions du système de coordonnées, voir [Système de coordonnées du détecteur](../appendix/a1-coordinate-system/2-diffraction.md).

![Géométrie du détecteur](../../assets/cap-fr-auto/FormDiffractionSimulatorGeometry.png)

### Réglages de la géométrie du détecteur

![Réglages de la géométrie du détecteur](../../assets/cap-fr-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Spécifiez la **Longueur de caméra 2** (mm, 1–10000, 1000 par défaut) et l'inclinaison du détecteur **τ** (−200 à 200°) autour d'un axe situé dans le plan du détecteur, à l'azimut **φ**. Pour [Laue en retour](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue), seule la **Longueur de caméra 2** est utilisée.

Déposer un fichier `.prm` charge les éléments qui y sont enregistrés (source et longueur d'onde, longueur de caméra 2, τ, φ, position du pied, taille des pixels et taille du détecteur) et active la zone du détecteur. Les éléments absents du fichier restent inchangés.

### Zone du détecteur et image superposée

![Zone du détecteur et image superposée](../../assets/cap-fr-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Cochez **Définir la zone du détecteur & l'image superposée.** pour spécifier la taille du détecteur en pixels (1024 × 1024 par défaut), la **Taille de pixel** (mm, 0.1 par défaut) et la position du **Pied** **fx, fy** (px, 512, 512 par défaut). Il s'agit du pied de la perpendiculaire abaissée de l'échantillon sur le plan du détecteur, qui ne coïncide avec la position du faisceau direct que lorsque le détecteur n'est pas incliné (τ = 0).

Chargez une image expérimentale (**Charger** ou dépôt) et ajustez la géométrie du détecteur jusqu'à ce que ses taches coïncident avec la simulation. La superposition se règle avec **Opacité**, **Dégradé** (film positif/négatif), **Échelle 1** (log/linéaire), **Échelle 2** (Gray / Cold-warm / Spectrum / Fire), **Int. max./min.**, **Rot 90°** et **Effacer**. Le chargement d'une image `.ipa` règle τ = 0 (le fichier ne contient pas d'inclinaison), place le pied au centre de l'image et règle la longueur de caméra 2 sur la distance du film. **Schéma de principe** affiche un croquis de la géométrie.

---

## Compression dynamique

![Compression dynamique](../../assets/cap-fr-auto/FormDiffractionSimulatorDynamicCompression.png)

Une fenêtre pour simuler la diffraction d'un échantillon soumis à un choc (compression dynamique).

1. Déposez un fichier `.txt` séparé par des tabulations à trois colonnes (profondeur en µm, temps en ns, pression en MBar). Le curseur **Temps** (ns) sélectionne le profil affiché dans le graphique (axe horizontal : profondeur).
2. Faites glisser les deux lignes verticales du graphique (**Avant** / **Arrière**) pour régler l'avant et l'arrière de la compression.
3. Réglez le modèle de compression (**2018 model** ou **2019 model**), la vitesse de l'onde de choc **Us** et celle de l'onde de détente **Ur** (km/s), l'**EOS** (K0, K'0), le **Plan choqué** / **Plan de glissement**, les distributions de rotation des zones comprimée et détendue et le coefficient d'absorption massique. Si la largeur σ de la distribution des angles de rotation (ou **Div. de l’angle**) vaut 0, un seul angle de rotation est calculé pour cet axe.
4. Si nécessaire, réglez l'incrémentation de Ω et **Enregistrer** (`#.tif`), puis appuyez sur **Simuler**. Le cristal et son orientation sont ensuite restaurés.

---

## Simulateur ALCHEMI

Une fenêtre enfant qui calcule des **courbes d'inclinaison d'ionisation résolues par site**. Elle s'ouvre depuis le menu **Options**. Pour les réglages et le domaine de validité, voir **[Simulation ALCHEMI](4-alchemi-simulation.md)**.

---

## Sujets connexes

- [Calcul dynamique (cœur partagé)](../appendix/a3-bloch-wave/calculation.md)
- [Système de coordonnées du détecteur](../appendix/a1-coordinate-system/2-diffraction.md)
