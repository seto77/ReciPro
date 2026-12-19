# Simulation STEM

La simulation **STEM (Scanning Transmission Electron Microscopy)** calcule des images de microscopie électronique en transmission à balayage à l'aide de la méthode des ondes de Bloch.

![Simulateur en mode STEM](../../assets/cap-fr-auto/FormImageSimulator-stem.png)

> Cette page répertorie tous les réglages qui apparaissent à droite lorsque **Image mode = STEM**. Pour les commandes d'affichage du résultat, de luminosité et de normalisation situées à gauche, voir la [page de présentation](index.md). Seule la **cible d'affichage** spécifique au STEM est reprise ci-dessous.

---

## Présentation

Un faisceau électronique convergent est balayé sur l'échantillon, et les électrons transmis et diffusés à chaque position de balayage sont collectés par des détecteurs annulaires. ReciPro calcule l'image STEM avec la méthode des ondes de Bloch (calcul dynamique).

### Déroulement du calcul

1. Résoudre la diffraction dynamique pour les directions d'incidence de la sonde convergente, avec l'une des deux [méthodes de calcul](#calculation-methods).
2. Intégrer l'intensité diffusée sur la plage angulaire du détecteur.
3. Les contributions de la diffusion élastique et de la diffusion thermique diffuse (TDS) peuvent toutes deux être calculées.

Voir l'[Annexe A3.4 — Calcul STEM](../appendix/a3-bloch-wave/stem.md) pour la théorie.

---

## Types de détecteurs

| Détecteur | Plage angulaire | Contribution principale | Contraste |
|----------|-------------|-------------------|----------|
| **BF** (fond clair) | 0 – angle de convergence | Élastique | Contraste de phase |
| **ABF** (fond clair annulaire) | Partie interne de l'angle de convergence | Élastique | Sensible aux éléments légers |
| **LAADF** (fond noir annulaire à petit angle) | Juste à l'extérieur de l'angle de convergence | Élastique + TDS | Sensible aux déformations |
| **HAADF** (fond noir annulaire à grand angle) | Bien à l'extérieur de l'angle de convergence | TDS (inélastique) | Contraste en Z ($\propto Z^2$) |

> **Réglages de détecteur typiques** (chacun disponible en un clic depuis le menu contextuel des options STEM, tous avec un angle de convergence α = 25 mrad) :
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## Paramètres de l'échantillon

![Paramètres de l'échantillon](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Épaisseur** : épaisseur de l'échantillon (nm). Cette valeur est ignorée en mode **Image en série**.

---

## Conditions MET

![Conditions MET](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Paramètre | Description | Par défaut / typique |
|-----------|-------------|-------------------|
| **Tension d'accél.** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Tension d'accélération (kV). La longueur d'onde des électrons corrigée relativistiquement est affichée à côté | 200 kV |
| **Défocalisation Δf** | Défocalisation de la lentille objectif (lentille formant la sonde) (nm) | −57.8 nm |
| **Cs** | Coefficient d'aberration sphérique (mm). Affecte la taille de la sonde | 0.5–1.0 mm |
| **Cc** | Coefficient d'aberration chromatique (mm) | 1.0–2.0 mm |
| **ΔV** | Largeur à mi-hauteur de la dispersion en énergie des électrons (eV) | 0.5–2.0 eV |

> **β (demi-angle d'illumination) est désactivé en mode STEM**, car l'angle de convergence α en assume le rôle. La défocalisation et Cs agissent sur la sonde à travers la même fonction d'aberration $\chi$ qu'en HRTEM (Δf négative = sous-focalisation ; voir [Simulation HRTEM](1-hrtem-simulation.md#tem-conditions)). Le menu contextuel de **Conditions TEM** (aberrations à zéro, défocalisation de Scherzer, préréglages de microscope) fonctionne ici aussi.

---

## Options STEM (optique)

![Options STEM (optique)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Définissez la géométrie de la sonde convergente et du détecteur annulaire. Chaque angle est également affiché à droite après conversion en rayon dans l'espace réciproque $\sin\theta/\lambda$ (nm⁻¹).

| Paramètre | Description | Par défaut / typique |
|-----------|-------------|-------------------|
| **Demi-angle conv. α** | Demi-angle de la sonde convergente (mrad). Des valeurs plus grandes donnent une sonde plus fine et modifient le contraste de diffraction | 25 mrad (par défaut) ; 15–25 mrad |
| **Détecteur annulaire — Interne** | Demi-angle de collection interne du détecteur annulaire (mrad). Le signal à l'intérieur de cet angle est exclu | 0 (par défaut) ; BF: 0, HAADF: 80 |
| **Détecteur annulaire — Externe** | Demi-angle de collection externe du détecteur annulaire (mrad). Le signal à l'extérieur de cet angle est exclu | 20 (par défaut) ; BF: 5, HAADF: 250 |
| **Taille effective de la source (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Taille effective de la source d'électrons (pm). Appliquée après le calcul sous forme de convolution gaussienne de chaque image Élast. / TDS / EDX. Des valeurs plus grandes brouillent l'image et réduisent le contraste des détails fins | 20 pm (par défaut) |

Les angles du détecteur ne s'appliquent qu'à l'image STEM de référence (Élast. / TDS / Élast. & TDS) ; les cartes STEM-EDX ne les utilisent pas. Les valeurs par défaut ne s'appliquent qu'au premier démarrage ; ensuite, les dernières valeurs utilisées sont restaurées.

---

## Options STEM (simulation)

![Options STEM (simulation)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Méthode** : façon de calculer l'image : **Auto** (par défaut), **Matrice commune** ou **Par direction**. Voir [Méthodes de calcul](#calculation-methods). La ligne qui commence par « → » indique la méthode pour les conditions actuelles : pour Matrice commune, le nombre de matrices (avant réduction par la symétrie du cristal) et leur dimension (le nombre de faisceaux dans une matrice) ; pour Par direction, la raison pour laquelle Matrice commune ne peut pas être utilisée, s'il y en a une. Les champs que la méthode n'utilise pas sont masqués ; les réglages dont la modification pourrait permettre Matrice commune restent visibles.
- **Couches HOLZ** (Matrice commune seulement) : nombre de zones de Laue d'ordre supérieur incluses de chaque côté de la zone d'ordre zéro, **Auto** (par défaut) ou 0 à 3. Voir [Couches HOLZ](#holz-layers).
- **Limite de diffusion élastique** (Matrice commune seulement) : plus grand angle de diffusion élastique pris en compte (mrad). Elle remplace **Ondes** : une limite plus grande met plus de faisceaux dans chaque matrice et allonge le calcul. Elle est indépendante de l'angle extérieur du détecteur. **Auto** inclut les vecteurs d'onde transverses jusqu'au bord de la sonde, $\sin\alpha/\lambda$, plus 20 nm⁻¹, et au moins jusqu'à 30 nm⁻¹ ; à 200 kV et α = 25 mrad, cela fait environ 75 mrad. Si l'anneau de la première zone de Laue doit être inclus, Auto étend la limite lorsque c'est possible. La diffusion élastique au-delà de la limite n'est pas dans l'image : avec une limite de 75 mrad, l'image d'un détecteur de 80–250 mrad ne contient que le TDS, et elle est nulle pour un réseau statique. Le TDS est calculé sur tout le détecteur.
- **Résolution angulaire** : pas entre les directions d'incidence de la sonde (mrad, 0.4 par défaut). Des valeurs plus petites échantillonnent la sonde plus finement mais sont plus lentes. Matrice commune divise les vecteurs du réseau réciproque en pas égaux qui ne dépassent pas cette valeur, et la ligne sous le champ indique le résultat (par exemple `13,053 directions incidentes, pas 0.388 mrad`). Par direction utilise une grille carrée $N\times N$ avec $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, dont seules sont calculées les directions situées dans un disque environ 5 % plus grand que l'angle de convergence (marge pour l'interpolation), et la ligne indique la grille (par exemple `Grille : 132²`). Dans les deux cas, le nombre de directions croît comme le carré de $\alpha/\Delta\alpha$. Pour la convergence mesurée, voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Épaisseur de tranche (TDS)** (Par direction seulement) : épaisseur de tranche de l'échantillon (nm, 1 par défaut, plage 0.1–10) utilisée lors du calcul de l'intensité TDS (thermique diffuse, inélastique). Des valeurs plus petites sont plus précises mais plus lentes.
- **Utilisé** (**Base utilisée** pour Par direction) : les lignes au bas du cadre décrivent le calcul de l'image affichée. Pour Matrice commune, elles donnent le nombre de matrices résolues, leur plus grande dimension, les couches HOLZ et la limite de diffusion élastique. Une ligne orange signifie que tout ou partie de l'anneau de la première zone de Laue manque alors que son amortissement thermique estimé est faible ; les intensités en champ clair des échantillons épais peuvent alors être trop élevées de plusieurs pour cent. Pour Par direction, voir [Faisceaux de Par direction](#per-direction-basis). Pour les détails, pointez la barre d'état ou utilisez la macro `STEM.BasisSummary()`.

---

## Méthodes de calcul {#calculation-methods}

!!! tip "Pour un premier calcul"
    Laissez **Méthode**, **Couches HOLZ** et **Limite de diffusion élastique** sur **Auto**. La ligne « → » indique la méthode avant le calcul, et les lignes au bas du cadre indiquent ce qui a servi pour l'image affichée. Avant de comparer des intensités de façon quantitative, vérifiez la convergence comme indiqué dans [Précision et limites](#method-accuracy).

| | Matrice commune | Par direction |
|---|---|---|
| Matrices à résoudre | Une matrice partagée par de nombreuses directions d'incidence | Une matrice pour chaque direction d'incidence |
| Grille des directions d'incidence | Alignée sur le réseau réciproque | Carrée |
| Entre les directions | Pas d'interpolation | Les amplitudes sont interpolées |
| Faisceaux dans une matrice | Tous les faisceaux à l'intérieur de **Limite de diffusion élastique**, dans les zones de Laue données par **Couches HOLZ** | Environ le nombre demandé dans **Ondes** |
| TDS (par défaut) | Utilise les impulsions individuelles des deux ondes qui interfèrent ; intégration numérique sur la profondeur (Gauss–Legendre) | Approximation locale du noyau du détecteur ; intégration par tranches |
| S'applique à | Faisceau suivant un axe de zone de bas indices et perpendiculaire à la surface de l'échantillon ; paramètres de déplacement isotropes ou réseau statique | Toute orientation, paramètres de déplacement anisotropes, STEM-EDX |

**Auto** utilise Matrice commune lorsque c'est possible, et Par direction sinon. Outre les conditions du tableau, Auto exige assez de mémoire et une dimension de matrice estimée à 20 000 au plus (avec la TDS, également un nombre estimé de 5000 vecteurs d'onde transverses au plus à la surface de sortie). Si **Couches HOLZ** est aussi sur Auto, la zone de Laue du premier ordre n'est incluse que si son anneau est susceptible d'être visible. Si les matrices deviennent alors trop grandes, ReciPro revient d'abord à la limite habituelle de l'angle de diffusion élastique, puis essaie 0 couche. Si vous choisissez vous-même Matrice commune et qu'elle ne peut pas être utilisée, ReciPro en affiche la raison et ne calcule pas. La macro `STEM.RunInfo()` indique la méthode utilisée pour l'image affichée.

**Pourquoi de nombreuses directions peuvent partager une matrice.** Dans un cristal parfait, les ondes incidentes dont les vecteurs d'onde transverses diffèrent d'un vecteur du réseau réciproque perpendiculaire au faisceau se mélangent avec le même ensemble d'ondes diffractées. Leurs solutions sont des colonnes différentes d'une même matrice de diffusion et peuvent être calculées ensemble. C'est ce qu'on appelle la diagonalisation par blocs du problème grâce à la symétrie de translation. ReciPro n'obtient que les colonnes nécessaires de la matrice de diffusion, en propageant les ondes à travers le cristal à l'aide de transformées de Fourier rapides (FFT). Il ne construit pas la matrice de structure complète et ne la diagonalise pas. Lorsque la grille des directions d'incidence est alignée sur le réseau réciproque, chaque amplitude nécessaire à l'image est calculée directement, sans interpolation. Pour la théorie et la bibliographie, voir l'[annexe A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Exemple.** Spinelle (MgAl₂O₄) suivant [001] à 200 kV, avec α = 25 mrad et une résolution angulaire de 0,4 mrad : le pas devient 0,388 mrad et la sonde contient 13 053 directions d'incidence. Avec 0 couche HOLZ, elles se partagent 256 matrices, soit environ 51 directions chacune, et la symétrie du cristal laisse 45 matrices à résoudre. Chaque matrice contient environ 460 faisceaux ; c'est sa dimension.

Avec la limite automatique, chaque matrice est plus grande que les 80 faisceaux de Par direction, mais les matrices sont beaucoup moins nombreuses et il n'est pas nécessaire de les diagonaliser. Pour cet exemple avec $B$ = 0,5 Å², une épaisseur de 20 nm et une image en champ clair de 512 × 512 pixels, Matrice commune a pris 2 s sur un PC doté d'un processeur à 16 cœurs (AMD Ryzen 9 9950X) ; Par direction a pris 2 s avec 80 faisceaux et 22 s avec 300 faisceaux. Le rapport dépend du cristal et des conditions, et la précision des images varie aussi avec la méthode et le nombre de faisceaux.

### Précision et limites {#method-accuracy}

- Par direction interpole les amplitudes entre les directions d'incidence. Cela peut modifier les intensités locales et le contraste, surtout pour les échantillons épais. Matrice commune n'a pas cette erreur.
- Avec les deux méthodes, une **Résolution angulaire** grossière représente mal les bords du diaphragme et du détecteur. L'effet est le plus fort pour les détecteurs en champ clair étroits et les grandes aberrations.
- Pour vérifier un résultat, réduisez **Résolution angulaire** et comparez à la fois la moyenne et le contraste de l'image. Modifiez ensuite **Limite de diffusion élastique** et **Couches HOLZ** (Matrice commune) ou **Ondes** (Par direction).
- Aucune des deux méthodes ne calcule la diffraction des électrons après la diffusion diffuse ; la répartition du TDS selon l'angle de diffusion comporte donc une erreur. Le tableau compare Matrice commune à un calcul multislice à phonons gelés (abTEM) pour Si [001] à 200 kV, α = 25 mrad, $B$ = 0,5 Å² et 40 nm, en moyenne sur 16 positions de la sonde. La partie élastique concordait à 1 % près, du champ clair jusqu'au détecteur annulaire aux petits angles. Dans le champ clair étroit (0–5 mrad), le TDS calculé ne représente que 39 % de l'intensité diffuse de la référence ; la partie diffuse y représente environ 2 % de l'intensité totale.

    | Détecteur (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensité diffuse avec phonons gelés | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

### Couches HOLZ {#holz-layers}

Avec 0, le potentiel du cristal est projeté suivant le faisceau et seule la zone de Laue d'ordre zéro est calculée. Avec 1, la première zone de Laue est incluse des deux côtés ; à limite de diffusion élastique égale, la dimension des matrices est environ triplée et, dans nos essais, le calcul durait 2 à 11 fois plus longtemps. Le tableau donne le rapport entre la moyenne de l'image avec 0 et celle avec 1 pour huit cristaux suivant [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quartz et spinelle ; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, faisceaux jusqu'à 30 nm⁻¹ dans les deux cas). Il montre l'effet des couches, pas l'erreur par rapport à une expérience.

| Détecteur (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Moyenne de l'image, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Lorsque les vibrations thermiques sont faibles, davantage d'électrons sont diffusés dans l'anneau HOLZ et perdus pour le champ clair. Pour Al₂O₃ avec $B$ = 0,2 Å², la moyenne en champ clair avec 0 était plus élevée qu'avec 1, d'un écart qui croissait avec l'épaisseur jusqu'à 1,7 % à 40 nm.

**Auto** utilise normalement 0. Il estime par $\exp(-B p^2/2)$ ce qui reste du premier anneau après l'amortissement thermique, où $p$ est le rayon de l'anneau pour un faisceau suivant l'axe de zone (nm⁻¹) et $B$ le plus petit paramètre de déplacement des atomes (nm² ; 1 Å² = 0,01 nm²). Si cette valeur atteint 0,2, il essaie 1 et, si la limite de diffusion élastique est aussi automatique, l'étend au-delà de l'anneau lorsque c'est possible. Si les matrices devaient être trop grandes ou si l'axe de zone ne le permet pas, 0 est utilisé. Pour des intensités absolues aux grands angles, comparez avec 1 et une limite de diffusion élastique plus grande.

### Faisceaux de Par direction {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base utilisée** / **Faisceaux élastiques dans l’anneau** : deux lignes au bas du cadre qui décrivent la base de faisceaux de l’image STEM affichée ; elles affichent « — » jusqu’au premier calcul. La première ligne donne le nombre de faisceaux et, en axe de zone, le nombre dans chaque couche *l* de zone de Laue : `l=0` est la zone de Laue d’ordre zéro, et *l* positif le côté de la sphère d’Ewald, où apparaît l’anneau HOLZ (par exemple `Base utilisée : 305 faisceaux (l=-1/0/1: 92/121/92)`) ; hors d’un axe de zone, elle affiche « hors axe de zone ». La deuxième ligne compte les faisceaux élastiques dont le centre tombe dans l’anneau du détecteur, et combien d’entre eux sont des faisceaux HOLZ. Sur un axe de zone, une troisième ligne en dessous indique le plus bas anneau HOLZ dont les faisceaux peuvent atteindre le détecteur et combien de faisceaux de sa bande sont dans la base (par exemple `Anneau HOLZ 111–114 mrad (l=1) : 44 des 228 faisceaux de la bande`). La bande regroupe les faisceaux de cette couche qu’une direction d’incidence du cône de la sonde excite exactement ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, une estimation paraxiale) ; ils sortent entre les deux angles affichés (du centre au bord du cône, pour l’axe de zone exact), de sorte que l’intensité élastique de l’anneau n’atteint l’image que par eux. Une couche dont toutes les réflexions ont un facteur de structure nul (par exemple *l* = 2 selon Si [111]) est sautée, bien que la diffusion multiple puisse encore lui donner un peu d’intensité ; pour les grandes mailles, la bande est estimée sur un échantillon et marquée « ~ ». Les deuxième et troisième lignes sont orange tant que moins de la moitié de la bande est incluse. L’orange est un rappel pour vérifier le résultat en augmentant le nombre de faisceaux ; il ne signifie pas que le résultat est faux. La base par défaut prend d’abord les faisceaux de plus grande importance estimée et, dans des essais à 200 kV (convergence de 25 mrad, détecteur de 80–200 mrad, épaisseur 20–80 nm), l’écart de la moyenne de l’image par rapport à un calcul de référence était déjà faible avant que la moitié de la bande soit incluse. Si [001] (anneau à 96–99 mrad, 352 faisceaux de bande) : 1,5 % à 300 faisceaux, dont 68 de la bande, et 1,0 % à 600 avec 128. Au [001] (111–114 mrad, 228 faisceaux de bande) : 2,9 % à 300 avec 44, et 1,1 % à 600 avec 108. Si [111] (*l* = 3, 126–129 mrad) : 1,6 % à 300 sans aucun. Les faisceaux HOLZ (*l* ≠ 0) sont eux aussi pris par paires (g, −g) et n’entrent que si la paire est assez importante : à 200 kV avec 80 faisceaux, Si [001] en prend 24 et Si [111] 36, tandis que Au [001] et SrTiO₃ [001] n’en prennent aucun. La base contient les deux côtés de la couche zéro : les faisceaux candidats sont fermés sous g → −g, de sorte que la couche −l a autant de faisceaux que la couche +l. Chaque paire est classée selon la somme de son importance au premier ordre, $\min(1, |U_g/Q_g|)$ moyennée sur le cercle de convergence, où $Q_g$ inclut la variation avec la direction d’incidence. Ce classement fixe le nombre de faisceaux de chaque couche de Laue. La couche zéro est ensuite remplie par $|g|$ croissant, par groupes entiers de même $|g|$, y compris les réflexions interdites que la diffusion multiple dans la couche zéro peut exciter ; le total peut donc différer un peu du nombre demandé. La propriété de macro `STEM.HolzBothSides = false` revient à la base d’un seul côté (surtout le côté de la sphère d’Ewald, qui, dans des essais, donnait un TDS trop faible de quelques pour cent même avec beaucoup de faisceaux), et la propriété expérimentale `STEM.TdsKernel` choisit le noyau de détecteur du calcul TDS. La première ligne mentionne ces options lorsqu’elles sont activées. Après le calcul, survolez la barre d’état pour voir l’étendue de chaque couche dans le plan ; la fonction de macro `STEM.BasisSummary()` renvoie le même détail.

---

## Mode unique/série

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Mode unique/série](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Image unique** : calcule une seule image STEM à l'épaisseur courante.
- **Image en série** : génère une série d'images avec l'épaisseur / la défocalisation variées par paliers (définies via **Début / Pas / N** ; la liste ci-dessous peut aussi être modifiée directement).

---

## Propriétés de l'image

![Propriétés de l'image](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Taille (L×H)** : nombre de pixels de l'image balayée (par défaut 512×512). La solution propre et le calcul de $I(Q)$ (étapes 1–4 dans la barre d'état) n'en dépendent pas ; elle n'intervient que dans la synthèse finale de l'image dans l'espace réel à partir des coefficients $I(Q)$, dont le coût est proportionnel au nombre de pixels × nombre de vecteurs $Q$.
- **Résolution** : résolution d'échantillonnage (pm/px).

---

## Ondes

![Ondes](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Utilisé seulement par Par direction** ; le champ est masqué lorsque Matrice commune s’applique. Nombre d'ondes de Bloch demandé pour la méthode de Bethe (par défaut 80). Le coût du problème aux valeurs propres croît comme le cube de ce nombre. **La valeur par défaut sert à un aperçu rapide ; vérifiez un résultat en augmentant ce nombre.** Le tableau donne l'écart de la moyenne de l'image (TDS et total, le plus grand entre 20 et 80 nm) par rapport à un calcul de référence avec 600–2000 faisceaux, à 200 kV avec un demi-angle de convergence de 25 mrad, un détecteur de 80–200 mrad et $B$ = 0,5 Å². Des pixels isolés peuvent s'écarter davantage (33 % du maximum de l'image pour SrTiO₃ avec 80 faisceaux). La référence elle-même est incertaine d'environ 1 % pour Fe₃O₄. Les écarts ne diminuent pas toujours régulièrement ; comparez donc plus de deux nombres. Les cristaux à grande maille (p. ex. orthopyroxène) peuvent en nécessiter 1000 ou plus. Pour les images BF et ABF (0–10 et 11–22 mrad), les plus grandes erreurs par pixel étaient de 1–2 % pour Si et de 6–11 % pour SrTiO₃ avec 300 faisceaux, et de 1 % et 2–4 % avec 600. Pour les cartes EDX de SrTiO₃ (jusqu'à 39 nm d'épaisseur), elles étaient de 3–6 % avec 128 faisceaux et d'environ 1 % avec 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Cristal et direction | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## Fonction de transfert de contraste (STEM) {#ctf-stem}

La case **Fonction de transfert de contraste (CTF)** de **Conditions TEM** ouvre la même fenêtre CTF qu'en mode HRTEM. En mode STEM, elle propose deux choix :

- **Imagerie cohérente** : trace $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF et ACTF comme en HRTEM, mais $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ est tirée de la taille effective de la source ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), et PCTF / ACTF sont coupées à l'angle de convergence.
- **Imagerie incohérente** : trace la fonction de transfert incohérente, calculée en intégrant la fonction de lentille sur le recouvrement de deux diaphragmes formant la sonde (échantillonnage 192 × 192 du diaphragme) et en multipliant par $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Cible d'affichage STEM (côté résultat) {#stem-display-target}

![Image STEM](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Le sélecteur d'affichage en bas à gauche de la fenêtre choisit quelle composante de diffusion de l'image STEM déjà calculée afficher (commutable sans recalcul).

| Cible d'affichage | Description |
|----------------|-------------|
| **Élast.** | Image issue uniquement de la diffusion élastique |
| **TDS** | Image issue uniquement de la diffusion thermique diffuse |
| **Élast. & TDS** | Somme de l'élastique + TDS |
| **EDX** | Carte de rayons X caractéristiques. La raie à afficher (par exemple `O-K`) se choisit dans la liste déroulante en dessous, et **EDX commun** dans *Normalisation* place les canaux de même grandeur (canaux de couche : lacunes ; séries de raies : photons X) sur une même plage d'affichage partagée, de sorte que passer de l'un à l'autre ne remet pas l'image à l'échelle |

!!! note
    Les trois images sont reconstruites à partir de la partie réelle de la somme de Fourier, de sorte que **Elastic & TDS** est exactement la somme des deux autres. Jusqu'à la version 4.944, c'est le module qui était pris, ce qui rompait cette identité et éclaircissait légèrement les pixels sombres. Voir [Reconstruction d'une image réelle](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valeurs des pixels"
    **Élast.**, **TDS** et **Élast. & TDS** donnent la fraction des électrons incidents qui atteint le détecteur : un détecteur couvrant tous les angles donne 1 pour une épaisseur nulle. Ces valeurs sont écrites dans le TIFF lorsque **Min** / **Max** de *Normalisation* sont décochés, et sont renvoyées par la fonction de macro `STEM.GetImageValues()`. Jusqu'à la version 4.956, la division se faisait par (div/2)², où div est le nombre de directions de la sonde le long d'un côté de la grille (`Grid: div²` sous **Résolution angulaire**), au lieu du nombre de directions incidentes ; les valeurs étaient donc environ 2,7 fois plus grandes, d'un facteur qui dépend légèrement de div. Les images affichées ne changent pas. La plage du détecteur inclut son angle intérieur et exclut son angle extérieur, de sorte que des détecteurs annulaires adjacents ne comptent pas deux fois un faisceau élastique situé sur leur limite commune.

---

## Cartes élémentaires STEM-EDX {#stem-edx}

![Cartes élémentaires STEM-EDX](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Cochez **Calculer les cartes EDX** pour calculer des cartes de rayons X caractéristiques en parallèle de l'image de type ADF. Il ne s'agit pas d'un mode séparé : les signaux élastique, TDS et EDX sont issus du même calcul STEM, et l'on bascule ensuite de l'un à l'autre dans [Cible d'affichage STEM](#stem-display-target) sans recalcul.

Il n'y a pas de sélecteur d'élément. Lorsque la case est cochée, **tous les canaux élément/couche calculables pour ce cristal à cette tension d'accélération** sont calculés, et la ligne sous la case les énumère (par exemple `3 carte(s) : O-K, Mg-K, Al-K`). Un canal est disponible lorsque la tension d'accélération se situe dans la plage 30–400 kV (celle de la table fournie), que le seuil d'ionisation se situe en dessous et que la couche est couverte par les données fournies — K : C–Sn (Z = 6–50), L1–L3 : Ca–Rn (Z = 20–86), M1–M3 : Zn–Rn (Z = 30–86), M4–M5 : As–Rn (Z = 33–86) ; les canaux L et M additionnent les sous-couches présentes. La table fournie contient, pour chaque canal, des facteurs de forme d'ionisation entièrement relativistes jusqu'à un vecteur de diffusion de 16 Å⁻¹, ou moins aux basses tensions d'accélération. Rien n'est extrapolé : là où le calcul demande un vecteur de diffusion plus grand que celui que couvre une ligne de la table, le facteur de forme est mis à zéro et le canal est marqué ⚠ dans la liste déroulante EDX. Si aucun canal n'est disponible, le calcul est refusé avec un message explicatif plutôt que de produire une carte vide.

La grille des directions de la sonde est indiquée sous **Résolution angulaire** dans *Options STEM (simulation)* ; tant que **Calculer les cartes EDX** est coché, elle ajoute la division recommandée, par exemple `Grille : 132² (recommandé : ≥48²)`. Cette grille est déterminée par **Résolution angulaire** et par l'angle de convergence ; voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling). En dessous de la division recommandée, le résidu hermitien ±q peut dépasser la tolérance et interrompre le calcul ; c'est pourquoi la valeur passe en orange et une boîte de dialogue de confirmation s'affiche avant le lancement du calcul.

!!! warning "Ce que représentent les valeurs"
    Pour un canal de couche (K, L, M), la carte donne le **nombre de lacunes de couche interne créées par électron incident** ; aucun rendement de fluorescence n'est appliqué. Pour une série de raies (Kα, Kβ, Lα, Lβ, Mα), calculée lorsque **Séries de raies (Kα, Lα…)** est cochée, elle donne le **nombre de photons X générés par électron incident**, dans toutes les directions et avant détection : rendement de fluorescence, cascades Coster–Kronig et radiatives et branchement des raies (xraylib 4.2.1) sont appliqués, la cascade Auger ne l'est pas. Dans les deux cas, ce sont des grandeurs du modèle, pas des nombres de rayons X prédits : l'auto-absorption dans l'échantillon, l'angle solide du détecteur et l'efficacité du détecteur ne sont **pas** appliqués. Utilisez les cartes pour la distribution spatiale et pour comparer épaisseurs ou orientations, pas pour une quantification absolue.

### Paramètres du détecteur (réservés)

**Auto-absorption**, **Angle de sortie** et **Détecteur** sont disposés mais désactivés : ils appartiennent au modèle de détecteur qui n'est pas encore implémenté. Ils sont affichés afin que le panneau ne bouge pas lorsque ce modèle arrivera. Leur effet à terme diffère par nature :

| Facteur | Contraste pixel à pixel dans une carte | Rapport entre cartes élémentaires |
|---|---|---|
| Auto-absorption (angle de sortie) | **le modifie** | **le modifie** |
| Fenêtre du détecteur / couche morte / efficacité | aucun effet | **le modifie fortement** |
| Angle solide du détecteur, courant de faisceau, temps de séjour | aucun effet | aucun effet |

La dernière ligne explique pourquoi ReciPro n'expose ni le courant de faisceau ni le temps de séjour : ils multiplient chaque pixel de chaque carte par le même nombre, s'annulent dans tout rapport et sont invisibles après la normalisation d'affichage.

### Précision et coût

Le STEM-EDX utilise [Par direction](#calculation-methods) et n'impose aucune limite supplémentaire sur le nombre de faisceaux ni sur l'épaisseur de tranche. Lorsque **Méthode** est sur Auto, cocher **Calculer les cartes EDX** fait donc aussi passer à Par direction l'image STEM du même calcul. Pour comparer des images avec et sans EDX, utilisez la même méthode et le même nombre d'**Ondes**.

La précision est laissée à votre appréciation, exactement comme pour le nombre d'ondes ou la résolution angulaire. À titre de référence, l'erreur d'intégration en profondeur croît à peu près proportionnellement à **Épaisseur de tranche (TDS)** — environ 2–3 % à 1 nm, 4–8 % à 2 nm et 12–23 % à 4 nm (relatif au pic, SrTiO₃ à 39 nm). Diviser par deux l'épaisseur de tranche divise environ par deux l'erreur et double environ le travail d'intégration en profondeur.

Si des aberrations sont définies (par exemple Cs = 1 mm avec la défocalisation de Scherzer à α = 25 mrad), la phase d'aberration oscille rapidement sur la grille de directions de la sonde, et STEM-EDX peut refuser le calcul avec une erreur *non-Hermitian residual* même sur une grille fine — ce refus protège la carte d'artefacts de grille de quelques pour cent. Réduisez Cs et la défocalisation (la moyenne de balayage d'une carte EDX ne dépend pas du tout des aberrations), ou rendez la **Résolution angulaire** nettement plus fine en acceptant un calcul plus long.

---

## Coût de calcul

La simulation STEM est coûteuse en calcul, il convient donc de régler les paramètres suivants de manière appropriée.

| Facteur | Impact |
|--------|--------|
| **Angle de convergence** | Plus grand → plus de recouvrement des disques CBED → coût plus élevé |
| **Ondes de Bloch** (Par direction) | Le coût du problème aux valeurs propres varie comme N³ |
| **Limite de diffusion élastique** (Matrice commune) | La dimension des matrices croît comme son carré ; le temps et la mémoire augmentent aussi |
| **Couches HOLZ** (Matrice commune) | Dans nos essais, 1 prenait 2 à 11 fois plus de temps que 0 |
| **Épaisseur** (Matrice commune) | Plus grande → les ondes sont propagées sur une plus longue distance → plus long |
| **Résolution angulaire** | Plus fine → plus précise mais le coût varie comme N² |
| **Pixels de l'image (Taille)** | Seule la synthèse finale dans l'espace réel (pixels × nombre de vecteurs $Q$) ; les étapes 1–4 n'en dépendent pas |

---

## Importance du facteur de température

Pour la simulation HAADF-STEM, les atomes doivent posséder un facteur de température isotrope (facteur de Debye-Waller) non nul. Utilisez les valeurs connues, par exemple celles de la littérature. Si la valeur est inconnue, vous pouvez utiliser $B \approx 0.5\ \text{Å}^2$ pour un calcul d'essai. Avec un facteur de température nul, l'intensité TDS est nulle et l'image HAADF n'est pas calculée correctement.

Le calcul du signal TDS dépend de la [méthode](#calculation-methods) : par défaut, Matrice commune utilise les impulsions individuelles des deux ondes qui interfèrent, et Par direction une approximation locale du noyau du détecteur, moins précise pour les détecteurs étroits, les éléments lourds et les basses tensions d'accélération. Aucune des deux méthodes ne calcule la diffraction après la diffusion diffuse. Consultez [Précision et limites](#method-accuracy) avant d'utiliser des intensités absolues.

| Détecteur | Plage | Contribution principale |
|----------|-------|-------------------|
| BF, ABF | À l'intérieur de l'angle de convergence | Élastique |
| LAADF, HAADF | À l'extérieur de l'angle de convergence | Inélastique (TDS) |

---

## Comparaison avec Dr. Probe

Il a été confirmé que les simulations STEM de ReciPro concordent étroitement avec l'interface graphique largement utilisée Dr. Probe (v1.10). La figure ci-dessous compare les deux pour les détecteurs BF, ABF, LAADF et HAADF sur une série d'épaisseurs (2.96–60.05 nm), à la fois sans aberration (à gauche) et avec Cs = 0.2 mm, défocalisation = −25.9 nm (à droite). Les deux codes concordent pour tous les types de détecteurs et toutes les épaisseurs. La comparaison a été faite avec ReciPro v4.854, avant des modifications ultérieures de la base de faisceaux et de la normalisation.

![Comparaison de simulation STEM : Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Un rapport plus détaillé est disponible au format PDF : [Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparaison avec py_multislice

Les cartes STEM-EDX de ReciPro ont également été vérifiées avec [py_multislice](https://github.com/HamishGBrown/py_multislice), un code multislice / phonon gelé indépendant. La figure ci-dessous compare les cartes O-K, Ti-K et Sr-L de SrTiO₃ [001] à 200 kV sur une série d'épaisseurs (3,91–62,48 nm), sans aberration (à gauche) et avec Cs = 0,2 mm, défocalisation = −25,9 nm (à droite).

![Comparaison de simulations STEM-EDX : py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Les formes normalisées des cartes concordent à 1–2 % pour Ti-K et Sr-L dans la limite mince. Les **totaux** diffèrent de ±10–17 % car les deux codes tirent leurs sections efficaces d'ionisation de sources différentes (Bote–Salvat dans ReciPro, tables du groupe Allen dans py_multislice). Le rapport ReciPro / py_multislice décroît aussi avec l'épaisseur, parce que le modèle absorptif de ReciPro retire les électrons diffusés thermiquement alors que le phonon gelé les laisse ioniser — ce qui quantifie l'erreur pratique de l'approximation absorptive pour l'EDX.

Le rapport complet, avec les courbes quantitatives et l'analyse en fréquence spatiale, est disponible en PDF : [Comparaison de simulations STEM-EDX par py_multislice et ReciPro (v4.945, jeu de données d'ionisation v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Voir aussi

- [Simulateur HRTEM/STEM (présentation)](index.md)
- [Simulation HRTEM](1-hrtem-simulation.md)
- [Simulation de potentiel](3-potential-simulation.md)
- [Annexe A3.4 — Calcul STEM](../appendix/a3-bloch-wave/stem.md)
