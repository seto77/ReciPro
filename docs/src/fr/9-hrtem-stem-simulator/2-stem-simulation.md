# Simulation STEM

La simulation **STEM (Scanning Transmission Electron Microscopy)** calcule des images de microscopie électronique en transmission à balayage à l'aide de la méthode des ondes de Bloch.

![Simulateur en mode STEM](../../assets/cap-fr-auto/FormImageSimulator-stem.png)

> Cette page répertorie tous les réglages qui apparaissent à droite lorsque **Image mode = STEM**. Pour les commandes d'affichage du résultat, de luminosité et de normalisation situées à gauche, voir la [page de présentation](index.md). Seule la **cible d'affichage** spécifique au STEM est reprise ci-dessous.

---

## Présentation

Un faisceau électronique convergent est balayé sur l'échantillon, et les électrons transmis et diffusés à chaque position de balayage sont collectés par des détecteurs annulaires. ReciPro calcule l'image STEM avec la méthode des ondes de Bloch (calcul dynamique).

### Déroulement du calcul

1. À chaque position de balayage, calculer les intensités diffractées avec la méthode des ondes de Bloch pour chaque direction d'incidence de la sonde convergente.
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

- **Épaisseur de tranche (TDS)** : épaisseur de tranche de l'échantillon (nm, 1 par défaut, plage 0.1–10) utilisée lors du calcul de l'intensité TDS (thermique diffuse, inélastique). Des valeurs plus petites sont plus précises mais plus lentes.
- **Résolution angulaire** : résolution d'échantillonnage angulaire des directions d'incidence de la sonde (mrad, 0.4 par défaut). Des valeurs plus petites échantillonnent la sonde plus finement mais sont plus lentes. Les directions de la sonde forment une grille $N\times N$ avec $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, dont on calcule celles situées dans un disque environ 5 % plus grand que l'angle de convergence (marge pour l'interpolation) ; leur nombre croît donc comme le carré de $\alpha/\Delta\alpha$, ce qui en fait le principal levier sur le temps de calcul. La ligne sous le champ indique la grille (par exemple `Grille : 132²`) ; voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling) pour les mesures de convergence.
<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base utilisée** / **Faisceaux élastiques dans l’anneau** : deux lignes au bas du cadre qui décrivent la base de faisceaux de l’image STEM affichée ; elles affichent « — » jusqu’au premier calcul. La première ligne donne le nombre de faisceaux et, en axe de zone, le nombre dans chaque couche *l* de zone de Laue : `l=0` est la zone de Laue d’ordre zéro, et *l* positif le côté de la sphère d’Ewald, où apparaît l’anneau HOLZ (par exemple `Base utilisée : 305 faisceaux (l=0/1: 177/128)`) ; hors d’un axe de zone, elle affiche « hors axe de zone ». La deuxième ligne compte les faisceaux élastiques dont le centre tombe dans l’anneau du détecteur, et combien d’entre eux sont des faisceaux HOLZ. Sur un axe de zone, une troisième ligne en dessous indique le plus bas anneau HOLZ dont les faisceaux peuvent atteindre le détecteur et combien de faisceaux de sa bande sont dans la base (par exemple `Anneau HOLZ 96–99 mrad (l=1) : 24 des 352 faisceaux de la bande`). La bande regroupe les faisceaux de cette couche qu’une direction d’incidence du cône de la sonde excite exactement ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, une estimation paraxiale) ; ils sortent entre les deux angles affichés (du centre au bord du cône, pour l’axe de zone exact), de sorte que l’intensité élastique de l’anneau n’atteint l’image que par eux. Une couche dont toutes les réflexions ont un facteur de structure nul (par exemple *l* = 2 selon Si [111]) est sautée, bien que la diffusion multiple puisse encore lui donner un peu d’intensité ; pour les grandes mailles, la bande est estimée sur un échantillon et marquée « ~ ». Les deuxième et troisième lignes sont orange tant que moins de la moitié de la bande est incluse : peu de faisceaux de cet anneau sont alors dans la base, vérifiez donc le résultat en augmentant le nombre de faisceaux. À titre indicatif, à 200 kV avec une convergence de 25 mrad et un détecteur de 80–200 mrad (épaisseur 20–80 nm, par rapport à une base des deux côtés convergée) : pour Si [001] (anneau à 96–99 mrad, 352 faisceaux de bande), l’intensité ADF totale est trop basse de 3,7–4,7 % à 300–600 faisceaux, où presque rien de la bande n’est inclus, de 1,9 % à 800 (un quart) et de 0,3–0,5 % à 976 (la moitié) ; pour Au [001] (111–114 mrad, 228 faisceaux de bande), le TDS est trop élevé de 2,6–3,2 % à 300 et de 0,7–0,9 % à 600 (un tiers). La proportion n’est un repère que pour cet anneau : un anneau faible compte moins (selon Si [111], anneau *l* = 3 à 126–129 mrad, le total n’est trop bas que de 0,7–0,8 % à 300 faisceaux sans rien de la bande). Les faisceaux HOLZ (*l* ≠ 0) n’entrent qu’avec assez d’ondes diffractées, et il en faut d’autant moins que les couches le long de l’axe de zone sont rapprochées (à 200 kV : Si [001] à 300, pas à 80 ; Si [111] dès 80). La base contient les deux côtés de la couche zéro : les faisceaux candidats sont fermés sous g → −g, de sorte que la couche −l a autant de faisceaux que la couche +l, pour un nombre total proche du nombre demandé. La propriété de macro `STEM.HolzBothSides = false` revient à la base d’un seul côté (surtout le côté de la sphère d’Ewald, qui sous-estime le TDS de quelques pour cent quel que soit le nombre de faisceaux), et la propriété expérimentale `STEM.TdsKernel` choisit le noyau de détecteur du calcul TDS. La première ligne mentionne ces options lorsqu’elles sont activées. Après le calcul, survolez la barre d’état pour voir l’étendue de chaque couche dans le plan ; la fonction de macro `STEM.BasisSummary()` renvoie le même détail.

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

- Nombre maximal d'ondes de Bloch utilisées dans la méthode de Bethe (par défaut 80). Le coût du problème aux valeurs propres varie comme le cube du nombre d'ondes. À titre indicatif pour les images STEM ADF/HAADF : pour Si [001] à 200 kV (40–120 mrad), l'écart est d'environ 1,5 % avec 80 et 0,5 % avec 200 ; avec des atomes lourds et des angles de détecteur élevés (SrTiO₃, 64–200 mrad), il est d'environ 7 % avec 200 et 1 % avec 500. Les cristaux à grande maille (p. ex. orthopyroxène) et ceux dont l'anneau HOLZ tombe dans la plage angulaire du détecteur (p. ex. magnétite [001]) peuvent en nécessiter 1000 ou plus. <!-- 261111Cl 追加・変更: STEM の HAADF (TDS) の収束の実測 (|g| の順のビーム、Si [001] は和集合 1054 本・SrTiO₃ は 700 本を基準)。大きな単位胞・検出器の中の HOLZ の環の注意 (8 結晶の確かめ、STEM 設計書 §23) -->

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
    **Élast.**, **TDS** et **Élast. & TDS** donnent la fraction des électrons incidents qui atteint le détecteur : un détecteur couvrant tous les angles donne 1 pour une épaisseur nulle. Ces valeurs sont écrites dans le TIFF lorsque **Min** / **Max** de *Normalisation* sont décochés, et sont renvoyées par la fonction de macro `STEM.GetImageValues()`. Jusqu'à la version 4.956, la division se faisait par (div/2)², où div est le nombre de directions de la sonde le long d'un côté de la grille (`Grid: div²` sous **Résolution angulaire**), au lieu du nombre de directions incidentes ; les valeurs étaient donc environ 2,7 fois plus grandes, d'un facteur qui dépend légèrement de div. Les images affichées ne changent pas. La plage du détecteur inclut son angle intérieur et exclut son angle extérieur, de sorte que les images de détecteurs annulaires adjacents s'additionnent exactement.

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

Le STEM-EDX n'impose aucune limite supplémentaire sur le nombre d'ondes ni sur l'épaisseur de tranche : il emprunte les mêmes chemins de calcul que l'image de type ADF, de sorte que tout réglage qui convient au STEM convient aussi à l'EDX.

La précision est laissée à votre appréciation, exactement comme pour le nombre d'ondes ou la résolution angulaire. À titre de référence, l'erreur d'intégration en profondeur croît à peu près proportionnellement à **Épaisseur de tranche (TDS)** — environ 2–3 % à 1 nm, 4–8 % à 2 nm et 12–23 % à 4 nm (relatif au pic, SrTiO₃ à 39 nm). Diviser par deux l'épaisseur de tranche divise environ par deux l'erreur et double environ le travail d'intégration en profondeur.

Si des aberrations sont définies (par exemple Cs = 1 mm avec la défocalisation de Scherzer à α = 25 mrad), la phase d'aberration oscille rapidement sur la grille de directions de la sonde, et STEM-EDX peut refuser le calcul avec une erreur *non-Hermitian residual* même sur une grille fine — ce refus protège la carte d'artefacts de grille de quelques pour cent. Réduisez Cs et la défocalisation (la moyenne de balayage d'une carte EDX ne dépend pas du tout des aberrations), ou rendez la **Résolution angulaire** nettement plus fine en acceptant un calcul plus long.

---

## Coût de calcul

La simulation STEM est coûteuse en calcul, il convient donc de régler les paramètres suivants de manière appropriée.

| Facteur | Impact |
|--------|--------|
| **Angle de convergence** | Plus grand → plus de recouvrement des disques CBED → coût plus élevé |
| **Ondes de Bloch** | Le coût du problème aux valeurs propres varie comme N³ |
| **Résolution angulaire** | Plus fine → plus précise mais le coût varie comme N² |
| **Pixels de l'image (Taille)** | Seule la synthèse finale dans l'espace réel (pixels × nombre de vecteurs $Q$) ; les étapes 1–4 n'en dépendent pas |

---

## Importance du facteur de température

Pour la simulation HAADF-STEM, les atomes doivent posséder un facteur de température isotrope (facteur de Debye-Waller) non nul. Utilisez les valeurs connues, par exemple celles de la littérature. Si la valeur est inconnue, vous pouvez utiliser $B \approx 0.5\ \text{Å}^2$ pour un calcul d'essai. Avec un facteur de température nul, l'intensité TDS est nulle et l'image HAADF n'est pas calculée correctement.

| Détecteur | Plage | Contribution principale |
|----------|-------|-------------------|
| BF, ABF | À l'intérieur de l'angle de convergence | Élastique |
| LAADF, HAADF | À l'extérieur de l'angle de convergence | Inélastique (TDS) |

---

## Comparaison avec Dr. Probe

Il a été confirmé que les simulations STEM de ReciPro concordent étroitement avec l'interface graphique largement utilisée Dr. Probe (v1.10). La figure ci-dessous compare les deux pour les détecteurs BF, ABF, LAADF et HAADF sur une série d'épaisseurs (2.96–60.05 nm), à la fois sans aberration (à gauche) et avec Cs = 0.2 mm, défocalisation = −25.9 nm (à droite). Les deux codes concordent pour tous les types de détecteurs et toutes les épaisseurs.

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
