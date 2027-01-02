---
title: HRTEM / STEM Simulator
---

# Simulateur HRTEM / STEM

Le **Simulateur HRTEM/STEM** simule les images de franges de réseau en MET (HRTEM), les images STEM et les potentiels cristallins projetés pour le cristal et l'orientation sélectionnés. Cliquez sur **Simuler** pour lancer le calcul.

![Simulateur HRTEM/STEM](../../assets/cap-fr-auto/FormImageSimulator.png)

La fenêtre est divisée en deux moitiés. Le **côté gauche** affiche le résultat de la simulation et en règle l'apparence (volets d'image, luminosité, couleur, barre d'échelle, etc.) ; le **côté droit** regroupe les conditions de calcul (**Propriétés optiques** et **Paramètres de simulation**).

---

## Cette page et les pages des modes

Cette page décrit les opérations communes à tous les modes et les **commandes d'affichage et d'ajustement du résultat situées à gauche**. Pour les réglages qui apparaissent sur le **côté droit**, voir la page de chaque mode.

| Mode | Contenu | Page |
|------|---------|------|
| **HRTEM** | Images de franges de réseau en MET haute résolution | [Simulation HRTEM](1-hrtem-simulation.md) |
| **STEM** | Images de microscopie électronique en transmission à balayage (BF / ABF / LAADF / HAADF) | [Simulation STEM](2-stem-simulation.md) |
| **Potentiel** | Potentiel cristallin projeté ($U_g$ / $U'_g$) | [Simulation du potentiel](3-potential-simulation.md) |

---

## Raccourcis clavier et souris

Les résultats sont affichés sous la forme d'un ou plusieurs volets d'image, qui se déplacent et zooment ensemble.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (grille d'images sélectionnée) | Copier la ou les images dans le presse-papiers sous forme de métafichier |
| Glisser avec le bouton gauche / le bouton du milieu | Déplacer l'image (tous les volets se déplacent ensemble) |
| Molette vers le haut / vers le bas | Zoom avant (×2) / arrière (×1/2) à la position du curseur |
| Glisser un rectangle avec le bouton droit | Zoomer sur la région sélectionnée |
| Clic droit / double-clic droit | Dézoomer (×1/1.2, le double-clic compte deux fois) |
| <kbd>CTRL</kbd> + glisser un rectangle avec le bouton droit | Sélectionner une zone rectangulaire |
| Double-clic gauche sur un volet | Agrandir ce volet / restaurer la grille (dispositions à plusieurs volets) |
| Déplacer la souris (sans bouton) | Lire la position (pm) et la valeur du pixel à la position du curseur |

Le menu **Aide raccourcis clavier** de la fenêtre répertorie aussi ces combinaisons.

→ Voir **[21. Raccourcis clavier et souris](../21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Itinéraires rapides par objectif

| Objectif | Point de départ | Référence |
|------|------------|-----------|
| Calculer une image HRTEM | Régler **Mode image** sur **HRTEM**, puis définir la tension d'accélération et la défocalisation dans **Conditions TEM** | [Simulation HRTEM](1-hrtem-simulation.md), [Formation de l'image HRTEM](../appendix/a3-bloch-wave/hrtem.md) |
| Calculer une image STEM | Régler **Mode image** sur **STEM**, puis définir l'angle de convergence et le détecteur dans **Options STEM** | [Simulation STEM](2-stem-simulation.md), [Calcul STEM](../appendix/a3-bloch-wave/stem.md) |
| Visualiser le potentiel projeté | Régler **Mode image** sur **Potentiel** | [Simulation du potentiel](3-potential-simulation.md) |
| Générer une série en épaisseur / défocalisation | En HRTEM, configurer **Mode unique/série** et les conditions d'image | [Simulation HRTEM](1-hrtem-simulation.md) |
| Utiliser HAADF-STEM avec TDS | Définir des facteurs de température atomiques non nuls et placer le détecteur STEM en LAADF / HAADF | [Calcul STEM](../appendix/a3-bloch-wave/stem.md) |

---

## Flux de travail de base

1. Sélectionnez le cristal et l'orientation dans la fenêtre principale, puis ouvrez cette fenêtre.
2. Choisissez HRTEM, STEM ou Potential dans **Mode image**.
3. Définissez la tension d'accélération, la défocalisation, les aberrations, le diaphragme, l'angle de convergence STEM, etc. dans **Propriétés optiques** (voir les pages des modes).
4. Définissez l'épaisseur, la taille de l'image, la résolution, le nombre d'ondes de Bloch, le modèle de cohérence partielle, etc. dans **Paramètres de simulation** (voir les pages des modes).
5. Cliquez sur **Simuler**, puis ajustez l'apparence avec **Ajuster**, **Normalisation** et **Affichage** à gauche si nécessaire.

---

## Sélection du mode image

![Mode image](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

**Mode image**, en haut à droite, sélectionne le type de calcul. Les panneaux de droite (**Propriétés optiques** et **Paramètres de simulation**) s'adaptent au mode choisi.<div style="clear: both;"></div>

---

## Zone d'image (côté gauche)

La moitié gauche de la fenêtre affiche l'image simulée. La barre d'état en haut indique la position du curseur (**X:**, **Y:**) et la valeur de l'image **Valeur:** (intensité) sous le curseur, à côté d'une échelle d'intensité **Bas → Haut** qui reflète la carte de couleurs et la plage de luminosité actuelles.

Lorsque plusieurs images sont produites (image en série, ou module/phase d'un potentiel), elles sont disposées en grille.

---

## Affichage et ajustement des résultats (panneau de gauche) {#display-settings}

Le panneau en bas à gauche règle l'apparence du résultat. Les réglages s'appliquent à tous les modes et prennent effet sans recalcul.

### Ajuster

![Ajuster](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : extrémités inférieure (noir) et supérieure (blanc) de la plage d'intensité affichée. Utilisez les curseurs pour régler le contraste.
- **Couleur** : échelle de couleurs de l'image — **Gray scale** (niveaux de gris) ou **Cold-warm** (du bleu au rouge).
- **Flou gaussien (FWHM)** : lorsque cette case est cochée, applique un flou gaussien dont la largeur à mi-hauteur (pm) est indiquée à droite, pour simuler une résolution finie (fonction d'étalement du point). Les images nouvellement calculées sont elles aussi floutées. La FWHM est convertie en pixels avec la **Résolution** (pm/px) avec laquelle chaque image a été calculée.

### Normalisation

![Normalisation](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **Par image** : lorsque cette case est cochée, chaque image est normalisée séparément (décochée, toute la série partage une échelle commune).
- **Min** / **Max** : fixe l'extrémité inférieure / supérieure de la normalisation à la valeur indiquée à droite, au lieu du minimum / maximum de l'image.
- **EDX commun** : affiché uniquement lorsqu'une [carte EDX](2-stem-simulation.md#stem-edx) est affichée et que le calcul a produit plus d'un canal. Place les canaux d'une même grandeur (lacunes de couche interne ou photons X) sur une même plage d'affichage. L'extrémité inférieure de la plage d'affichage des cartes EDX est toujours 0, et l'extrémité supérieure suit **Par image** / **EDX commun** (**Min** / **Max** ne s'appliquent pas).
- Ce groupe est masqué en mode Potentiel.

### Image STEM

![Image STEM](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Affiché uniquement en mode STEM. Sélectionne la composante de diffusion de l'image STEM calculée qui est affichée (**Élast.**, **TDS** ou **Élast. &TDS**, ainsi que **EDX** si le calcul a aussi produit des [cartes STEM-EDX](2-stem-simulation.md#stem-edx)). Pour les détails, voir [Simulation STEM](2-stem-simulation.md#stem-display-target).

### Affichage

![Affichage](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Définit les éléments superposés à l'image.

- **Maille** : superpose le contour de la maille projetée au centre de l'image. Les arêtes parallèles à **a**, **b** et **c** sont tracées en rouge, vert et bleu.
- **Texte** : superpose l'étiquette de chaque panneau — l'épaisseur `t=` et la défocalisation `f=` (nm) en HRTEM / STEM, ou le nom du panneau (par exemple *Ug magnitude*) en mode Potentiel. La **Taille** (taille de police) et la **Couleur** peuvent être spécifiées.
- **Échelle** : superpose une barre d'échelle. La **Long.** (longueur, nm) et la **Couleur** peuvent être spécifiées.

---

## Lancement de la simulation

![Simulation actions](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simuler** : lance le calcul avec le cristal, les conditions du microscope, l'épaisseur, la défocalisation et les réglages d'affichage actuels.
- **Arrêter** : interrompt le calcul en cours (affiché uniquement pendant le calcul).
- **Temps réel** : lorsque cette case est cochée, recalcule immédiatement lorsque le cristal est tourné (masqué en mode STEM).
- **Préréglages** : affiche ou masque la fenêtre de la [liste des préréglages](#preset-list).

### Liste des préréglages {#preset-list}

Cette fenêtre conserve des instantanés nommés des réglages du simulateur. La liste est enregistrée avec les réglages de ReciPro et survit à un redémarrage. Un instantané enregistre :

- le mode image, la tension d'accélération, Cs, Cc, ΔV, la défocalisation, β, le diaphragme objectif (taille et décalage), le modèle de cohérence partielle HRTEM, l'épaisseur, la taille et la résolution de l'image et le nombre d'ondes de Bloch
- le mode unique/série, les grandeurs balayées par une série (épaisseur / défocalisation), leurs **Début / Pas / N** et les listes de valeurs
- pour les images de potentiel, les choix d'affichage (**Ug** / **U′g**, module et phase ou parties réelle et imaginaire, et ceux qui sont affichés)
- pour le STEM, l'angle de convergence, les angles du détecteur, la taille de source, l'épaisseur de tranche, la résolution angulaire (**Auto** ou une valeur), la méthode de calcul, **Calculer les cartes EDX** et **Séries de raies (Kα, Lα…)**

Lorsque vous chargez des préréglages ou des fichiers `.rpis` enregistrés avec la v.4.957 ou une version antérieure, la résolution angulaire STEM passe sur **Auto** ; les fichiers de la v.4.956 ou antérieurs laissent en outre inchangée la méthode STEM en cours. Vérifiez ces deux réglages avant de comparer les résultats. Les fichiers de la v.4.957 ou antérieurs laissent aussi inchangés les choix d'affichage du potentiel. Les préréglages sans les réglages du mode unique/série laissent ces réglages inchangés. Les autres champs absents prennent les valeurs initiales de la fenêtre.

- Cliquer sur une entrée l'applique immédiatement.
- **OK** ferme la fenêtre en conservant les réglages actuels ; **Annuler** (ou <kbd>Esc</kbd>) la ferme et restaure les réglages en vigueur à l'ouverture de la fenêtre.
- **Gérer la liste des préréglages** : lorsque cette case est cochée, cliquer sur une entrée ne fait que la sélectionner (elle n'est pas appliquée), et le champ **Nom** apparaît avec **Ajouter** / **Remplacer** / **Renommer** / **Supprimer**. **Ajouter** ajoute les réglages actuels sous le nom indiqué, **Remplacer** écrase l'entrée sélectionnée avec les réglages actuels et le nom du champ **Nom**, et **Renommer** ne change que son nom.

Les préréglages de microscope (ARM300F, 2100F, …) se trouvent dans le menu contextuel (clic droit) de **Conditions TEM** (voir [Simulation HRTEM](1-hrtem-simulation.md#tem-conditions)).

---

## Menu Fichier

![Menu Fichier](../../assets/cap-fr-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Enregistrer l'image** : enregistre **Comme image (format PNG)...**, **Comme image (format TIFF)...** ou **Comme métafichier (EMF/SVG/PDF)...**. **Enregistrer individuellement en mode série** (activé par défaut) écrit chaque panneau dans son propre fichier au lieu d'une seule image en mosaïque.
    - PNG et le métafichier (EMF, SVG ou PDF, selon le type de fichier choisi dans la boîte de dialogue d'enregistrement) enregistrent ce qui est affiché (plage d'affichage et échelle de couleurs).
    - TIFF écrit toujours un fichier à virgule flottante par panneau. Les valeurs des pixels tiennent compte de **Normalisation** (HRTEM et STEM seulement) et de **Flou gaussien (FWHM)** (sauf pour les images de phase), mais pas de la plage d'affichage **Ajuster** ; avec les valeurs par défaut (**Min** 0, **Max** 1, **Par image**), chaque image, sauf les cartes EDX, est ramenée à l'intervalle 0–1. Pour exporter les valeurs calculées d'origine, désactivez **Min**, **Max** et **Flou gaussien (FWHM)**.
    - La balise TIFF *ImageDescription* indique la signification des valeurs de pixel (grandeur, mise à l'échelle éventuelle pour l'affichage, flou), ainsi que l'épaisseur, la défocalisation et la taille de pixel. Elle consigne aussi les conditions du calcul et la version de ReciPro. Les fichiers PNG portent le même texte dans *Description*. Les fonctions de macro `STEM.RunInfo()` et `HRTEM.RunInfo()` renvoient ces conditions sous forme de texte.
- **Copier l'image** : copie dans le presse-papiers **comme image** ou **comme métafichier (EMF)**.
- **Surimprimer les symboles** (activé par défaut) : Superpose la maille, les légendes et la barre d’échelle aux fichiers PNG, EMF, SVG et PDF et aux images du presse-papiers. Le TIFF conserve les valeurs sans superposition.
- **Charger les paramètres TEM...** / **Enregistrer les paramètres TEM...** : lisent ou écrivent dans un fichier XML (`*.rpis`) les mêmes éléments qu'un [préréglage](#preset-list), de sorte que les conditions peuvent être conservées ou partagées entre ordinateurs. Les éléments inconnus sont ignorés. Le chargement ne recalcule pas l'image.

## Menu Aide

![Menu Aide](../../assets/cap-fr-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Concept de base de la simulation HRTEM** : ouvre l'explication de la formation de l'image HRTEM ([Annexe A3.2](../appendix/a3-bloch-wave/hrtem.md)).

La synthèse d'image HRTEM utilise automatiquement la bibliothèque native (C++/Eigen) lorsqu'elle est disponible. Pour ne plus l'utiliser, activez **Options ▸ Désactiver la bibliothèque Crystallography.Native (redémarrage requis)** dans la [fenêtre principale](../0-main-window.md).

---

## Voir aussi

- [Simulation HRTEM](1-hrtem-simulation.md)
- [Simulation STEM](2-stem-simulation.md)
- [Simulation du potentiel](3-potential-simulation.md)
- [Diffraction dynamique (onde de Bloch)](../appendix/a3-bloch-wave/index.md)
- [Simulateur de diffraction](../7-diffraction-simulator/index.md)
- [Trajectoires électroniques](../8-electron-trajectory.md)
