# Simulation STEM

La simulation **STEM (Scanning Transmission Electron Microscopy)** calcule des images de microscopie électronique en transmission à balayage.

![Simulateur en mode STEM](../../assets/cap-fr-auto/FormImageSimulator-stem.png)

> Cette page répertorie tous les réglages qui apparaissent à droite lorsque **Image mode = STEM**. Pour les commandes d'affichage du résultat, de luminosité et de normalisation situées à gauche, voir la [page de présentation](index.md). Seule la **cible d'affichage** spécifique au STEM est reprise ci-dessous.

!!! tip "Pour un premier calcul"
    1. Dans la fenêtre principale, choisissez le cristal et la direction du faisceau. Sélectionnez **STEM**.
    2. Indiquez la tension d’accélération, le demi-angle de convergence, les angles interne et externe du détecteur et l’épaisseur de l’échantillon.
    3. Laissez **Méthode** et **Résolution angulaire** sur **Auto**. Pour l’EDX, cochez **Calculer les cartes EDX**.
    4. Vérifiez la méthode prévue, indiquée sous les réglages de la méthode, et cliquez sur **Simuler**.
    5. Vérifiez les réglages utilisés sous les commandes et les avertissements de la barre d’état. Avant de comparer les intensités, vérifiez la convergence comme indiqué dans [Précision et limites](#method-accuracy).

---

## Présentation

Un faisceau électronique convergent est balayé sur l'échantillon, et les électrons transmis et diffusés à chaque position de balayage sont collectés par des détecteurs annulaires. ReciPro simule l'image STEM par un calcul de diffraction dynamique.

### Déroulement du calcul

1. Calculer, selon la théorie dynamique de la diffraction, comment les ondes électroniques se propagent dans le cristal pour les directions d'incidence de la sonde convergente. Il existe deux [méthodes de calcul](#calculation-methods). La méthode par défaut, **Matrice commune**, traite ensemble de nombreuses directions d'incidence.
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

> **Réglages de détecteur typiques** (chacun disponible en un clic depuis le menu contextuel des options STEM ; les valeurs conviennent à un demi-angle de convergence α d’environ 25 mrad) :
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Ces réglages ne modifient que les angles du détecteur ; α reste inchangé. L’ABF (12–24 mrad) ne se trouve dans le disque de champ clair que si α vaut 24 mrad ou plus, comme pour une sonde corrigée des aberrations (Cs ≈ 0). Si l’on augmente α avec la valeur par défaut Cs = 1 mm, la sonde devient large, dans l’expérience aussi ; voir [Demi-angle de convergence recommandé](#recommended-alpha).

---

## Paramètres de l'échantillon

![Paramètres de l'échantillon](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Épaisseur** : épaisseur de l'échantillon (nm). Cette valeur n'est ignorée que si **Épaisseur (nm)** est coché en mode **Image en série**.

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
| **Demi-angle conv. α** | Demi-angle de la sonde convergente (mrad). Si les aberrations sont faibles, augmenter le demi-angle affine la sonde. Modifier le demi-angle change aussi le contraste de diffraction. Voir [Demi-angle de convergence recommandé](#recommended-alpha) | 10 mrad (par défaut) ; environ 10 mrad sans correcteur d’aberrations (Cs ≈ 1 mm), 20–30 mrad avec correcteur |
| **Détecteur annulaire — Interne** | Demi-angle de collection interne du détecteur annulaire (mrad). Le signal à l'intérieur de cet angle est exclu | 80 (par défaut, HAADF) ; BF: 0 |
| **Détecteur annulaire — Externe** | Demi-angle de collection externe du détecteur annulaire (mrad). Le signal est exclu dès que l’angle de diffusion atteint ou dépasse cette valeur | 250 (par défaut, HAADF) ; BF: 5 |
| **Taille effective de la source (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Taille effective de la source d'électrons (pm). Chaque image élastique, TDS ou EDX est convoluée avec une gaussienne de cette largeur, même si celle-ci est inférieure à la taille d'un pixel. Des valeurs plus grandes brouillent l'image et réduisent le contraste des détails fins | 20 pm (par défaut) |

Les angles du détecteur ne s'appliquent qu'à l'image STEM de référence (Élast. / TDS / Élast. &TDS) ; les cartes STEM-EDX ne les utilisent pas. Les valeurs par défaut ne s'appliquent qu'au premier démarrage ; ensuite, les dernières valeurs utilisées sont restaurées. Sur un microscope, les angles interne et externe d'un détecteur annulaire ne peuvent pas être changés indépendamment : tous deux varient avec la longueur de caméra, et leur rapport est fixé par le détecteur. Saisissez la paire d'angles correspondant à la longueur de caméra utilisée dans l'expérience.

### Demi-angle de convergence recommandé {#recommended-alpha}

Cs est une propriété de la lentille objectif et ne peut pas être modifié lors d'une expérience, tandis que le demi-angle de convergence α est choisi par l'expérimentateur (diaphragme condenseur et réglages des lentilles). Un α plus grand ne donne pas toujours une sonde plus fine : au-delà d'un certain angle, l'aberration sphérique élargit la sonde. On utilise couramment la condition de Scherzer pour le STEM (Kirkland), qui donne la sonde la plus fine pour un Cs et une longueur d'onde λ donnés :

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Chaque case donne α_opt (mrad) / Δf_opt (nm ; négatif : sous-focalisation).

- Dans ces conditions, la **Résolution angulaire** automatique de « Par direction » (0,4 mrad) empêche elle aussi les sondes répétées de se chevaucher (voir [Précision et limites](#method-accuracy)) jusqu'à une épaisseur d'environ 200 nm ou plus. La défocalisation par défaut, −57,8 nm, est la défocalisation de Scherzer en HRTEM pour 200 kV et Cs = 1 mm ; elle est proche de Δf_opt.
- Avec un α plus grand, la sonde est plus large dans l'expérience aussi, et le calcul demande une résolution angulaire plus fine. Avec « Matrice commune » et **Résolution angulaire** sur **Auto**, le pas devient plus fin à mesure que la sonde s'élargit.
- Avec un correcteur d'aberrations (Cs de quelques µm ou moins), la formule donne 50 mrad ou plus, mais en pratique les aberrations d'ordre supérieur (comme C5), que ReciPro ne prend pas en compte, limitent α à environ 20–30 mrad. Avec Cs ≈ 0, la sonde s'élargit surtout dans l'épaisseur ($R \approx t\alpha$) ; à 200 kV et α = 25 mrad, les 0,4 mrad de « Par direction » suffisent encore jusqu'à environ 120 nm.
- Le meilleur α expérimental dépend aussi de la taille de la source, de l'aberration chromatique et du but ; en ABF, par exemple, α doit être au moins égal à l'angle externe du détecteur.

---

## Options STEM (simulation)

![Options STEM (simulation)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Méthode** : façon de calculer l'image : **Auto** (par défaut), **Matrice commune** ou **Par direction**. **Auto** utilise « Matrice commune », sauf si une macro a défini une option qui n'existe que pour « Par direction » (comme `STEM.HolzBothSides` ou `STEM.TdsKernel`). La ligne située en dessous indique la méthode pour les conditions actuelles, et les champs que cette méthode n'utilise pas sont masqués. « Matrice commune » n'utilise ni **Ondes** ni **Épaisseur de tranche (TDS)**. Voir [Méthodes de calcul](#calculation-methods).
- **Résolution angulaire** : pas entre les directions d'incidence de la sonde (mrad). Choisissez **Auto** (par défaut) ou saisissez une valeur.
    - **Auto** : « Matrice commune » choisit les pas d'après les aberrations de la lentille, l'épaisseur de l'échantillon et le cristal. Les ondes dans le cristal ne sont calculées que pour des directions d'incidence espacées d'un pas grossier, puis interpolées entre ces directions (lorsque l'interpolation ne ferait pas gagner de temps, toutes les directions sont calculées). Les aberrations de la lentille et le diaphragme sont pris en compte avec un pas fin. Les pas sont choisis pendant le calcul ; le champ affiche donc « — ». Après le calcul, la ligne **Calculé** indique le pas grossier. « Par direction » utilise 0,4 mrad, ou un pas plus fin si le demi-angle de convergence est petit.
    - **Valeur fixe** : décochez **Auto** pour saisir le pas. Des valeurs plus petites échantillonnent la sonde plus finement, mais le calcul est plus long ; le nombre de directions croît comme le carré de $\alpha/\Delta\alpha$. « Matrice commune » divise les vecteurs du réseau réciproque en pas égaux qui ne dépassent pas cette valeur et calcule toutes les directions, sans interpolation. La ligne sous le champ indique le nombre de directions et le pas (par exemple `12,597 directions incidentes, pas 0.399 mrad`). Utilisez ce réglage pour vérifier le résultat de **Auto**.
    - Le long d'un axe de zone perpendiculaire à la surface de l'échantillon, « Par direction » utilise aussi une grille alignée sur le réseau réciproque, à condition que toutes les réflexions utilisées, y compris les réflexions HOLZ, tombent sur cette grille. Sinon, cette méthode utilise une grille carrée $N\times N$ avec $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, dont seules sont calculées les directions situées dans un disque environ 5 % plus grand que l'angle de convergence (marge pour l'interpolation). La ligne sous le champ indique alors la division de la grille carrée (par exemple `Grille : 132²`). Pour la convergence mesurée sur la grille carrée, voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Épaisseur de tranche (TDS)** (Par direction seulement) : épaisseur de tranche de l'échantillon (nm, 1 par défaut, plage 0.1–10) utilisée lors du calcul de l'intensité TDS (thermique diffuse, inélastique). Réduire cette épaisseur affine l'intégration en profondeur et allonge le calcul.
- **Calculé** (**Base utilisée** pour « Par direction ») : conditions utilisées pour l'image affichée. Pour « Matrice commune » avec la résolution angulaire automatique, cette ligne donne le nombre de directions d'incidence pour lesquelles les ondes dans le cristal ont réellement été calculées, ainsi que leur espacement, par exemple `Calculé : 517 directions, pas 2.19 mrad`. Une ligne orange `Vibration limitée à B = 20 Å²` énumère les atomes dont les paramètres de déplacement sont trop grands et ont été limités à cette valeur dans le calcul (voir [Précision et limites](#method-accuracy)). Pour « Par direction », voir [Sélection des faisceaux en mode Par direction](#per-direction-basis). Pour en savoir plus, survolez la barre d'état ou utilisez la macro `STEM.BasisSummary()`.

---

## Méthodes de calcul {#calculation-methods}

| | Matrice commune | Par direction |
|---|---|---|
| Principe du calcul | Le cristal est divisé en couches d'atomes, que les ondes traversent l'une après l'autre. De nombreuses directions d'incidence partagent une même matrice de diffusion | Le problème aux valeurs propres des ondes de Bloch est résolu pour chaque direction d'incidence |
| Ondes prises en compte | Choisies automatiquement d'après le détecteur et le cristal, y compris la diffusion dans les zones de Laue d'ordre supérieur (HOLZ) et la diffusion élastique aux grands angles | Environ le nombre fixé dans **Ondes** |
| Diffusion thermique diffuse (TDS) | Les électrons diffusés sont suivis jusqu'à la surface de sortie, y compris leur diffraction ultérieure et leurs nouvelles diffusions thermiques diffuses | Seulement la première diffusion thermique diffuse, avec une approximation locale du noyau du détecteur. La diffraction ultérieure n'est pas prise en compte |
| EDX | L'ionisation par les électrons diffusés thermiquement est prise en compte, y compris la façon dont ces électrons se concentrent le long des colonnes atomiques | On suppose que les électrons diffusés thermiquement se répartissent uniformément dans la maille |
| Grille des directions d'incidence | Alignée sur le réseau réciproque. Avec la résolution angulaire automatique, calcul avec un pas grossier, puis interpolation | Alignée sur le réseau réciproque pour un faisceau suivant un axe de zone normal à la surface de l'échantillon, si toutes les réflexions utilisées tombent sur cette grille ; sinon, grille carrée avec interpolation |
| Orientation du cristal | Quelconque | Quelconque |
| Déplacements atomiques | Isotropes, anisotropes ou nuls (réseau statique) | Isotropes, anisotropes ou nuls (réseau statique) |

Normalement, laissez **Méthode** sur **Auto** ; ReciPro calcule alors avec « Matrice commune ». Utilisez « Par direction » pour comparer avec des résultats de versions antérieures, ou pour choisir les ondes diffractées et étudier leur contribution à l'image. La macro `STEM.RunInfo()` indique elle aussi la méthode utilisée pour l'image affichée.

**Pourquoi de nombreuses directions peuvent partager une matrice de diffusion.** Dans un cristal parfait, les ondes incidentes dont les vecteurs d'onde transverses diffèrent d'un vecteur du réseau réciproque se couplent avec le même ensemble d'ondes diffractées. Leurs solutions sont des colonnes différentes d'une même matrice de diffusion et peuvent donc être calculées ensemble. ReciPro divise le cristal en couches d'atomes et calcule successivement la diffusion dans chaque couche et la propagation jusqu'à la suivante. Les hauteurs des atomes sont conservées ; la diffusion dans les zones de Laue d'ordre supérieur est donc prise en compte sans qu'il faille choisir le nombre de ces zones. Pour la théorie et la bibliographie, voir l'[annexe A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Électrons diffusés par les vibrations thermiques.** « Matrice commune » suit les électrons diffusés thermiquement depuis chaque atome jusqu'à la surface de sortie. Cela comprend leur concentration le long des colonnes atomiques et leurs nouvelles diffusions thermiques. Le modèle physique est celui de la méthode des phonons gelés : les atomes vibrent indépendamment les uns des autres. Aucun nombre aléatoire n'est utilisé ; il n'y a donc pas de bruit statistique, contrairement à la méthode des phonons gelés.

**Surfaces de l'échantillon.** « Matrice commune » suppose que les deux surfaces de l'échantillon sont perpendiculaires au faisceau. Pour un échantillon réel, on ne connaît pas la hauteur à laquelle la surface coupe chaque colonne atomique. On fait donc la moyenne des images obtenues pour différentes hauteurs de coupe. Les colonnes qui ne diffèrent que par cette hauteur (celles que relie une translation du réseau, ou un axe hélicoïdal ou un plan de glissement parallèle au faisceau) ont la même luminosité. Dans un échantillon mince réel, des colonnes de même nature peuvent avoir des luminosités différentes, car la surface les coupe à des hauteurs différentes. Pour l'aegyrine (NaFeSi₂O₆) suivant [011], par exemple (200 kV, α = 20 mrad, détecteur 80–250 mrad), la luminosité des colonnes de Fe peut aller de 83 à 107 % de la moyenne pour une épaisseur de 5 nm, et de 95 à 105 % pour 20 nm. Les effets d'une structure de surface connue dans un échantillon mince, ou de la forme d'une nanoparticule, ne peuvent pas être calculés.

**Exemples de temps de calcul.** Des images HAADF ont été calculées avec 8 threads sur un PC à 16 cœurs (AMD Ryzen 9 9950X), suivant [001] ([110] pour GaAs et Si), à 200 kV avec α = 10 mrad, un détecteur de 80–250 mrad, une épaisseur de 20 nm, 64 × 64 pixels et la résolution angulaire automatique. SrTiO₃, Au, GaAs, Si et le quartz ont pris 2–4 s, l'olivine 5 s, l'albite 6 s, le pyrope 9–10 s et l'enstatite 15–16 s. Les grandes mailles de basse symétrie, les axes de zone d'indices élevés, les grands demi-angles de convergence et les cartes EDX demandent plus de temps.

### Précision et limites {#method-accuracy}

!!! warning "Avant de comparer les intensités avec une expérience"
    Les précisions indiquées ici proviennent de comparaisons avec des calculs plus rigoureux qui utilisent le même modèle des atomes. Les écarts par rapport à une expérience comprennent aussi des effets extérieurs à ce calcul, comme les erreurs sur les paramètres de déplacement atomique et sur l'épaisseur de l'échantillon, la réponse du détecteur, les couches superficielles amorphes et la diffusion par excitation de plasmons.

**Matrice commune**

- **Comparaison avec la méthode des phonons gelés.** Les images ont été comparées à des calculs multislice effectués par un autre programme avec la méthode des phonons gelés. Pour 81 points dans 24 conditions, dont SrTiO₃, Au, WC et des solutions solides (30–1000 kV, épaisseur de 0,8–41 nm, détecteur 80–250 mrad), l'écart quadratique moyen (RMS) de l'intensité moyenne était de 0,5 %. Le plus grand écart était de 2,6 %, pour Au à 1000 kV.
- **Résolution angulaire automatique.** Les images ont été comparées à des calculs de toutes les directions avec un pas fin dans 27 conditions, dont des axes de zone d'indices élevés, des détecteurs à petits angles et de grands demi-angles de convergence. Les moyennes des images différaient de moins de 0,3 %, et les pixels individuels de moins d'environ 1 % de la moyenne de l'image.
- **Conditions où les erreurs sont plus grandes.** Pour les échantillons épais contenant des éléments lourds (comme 60 nm de PbTe ou de Pt), l'intensité aux grands angles est trop faible d'environ 1 %. Avec les détecteurs dont la plage angulaire est étroite, environ 10 mrad, les erreurs peuvent atteindre 1–2 % ; avec les éléments lourds à 1000 kV, elles peuvent atteindre 1–3 %. Dans les structures où un atome lourd de taux d'occupation inférieur à 1 est réparti sur deux sites distants de 0,03–0,1 nm, l'intensité aux grands angles peut être fausse de plusieurs pour cent.
- **Fortes vibrations thermiques.** Les atomes dont le déplacement équivaut à un $B$ isotrope supérieur à 20 Å² sont calculés avec 20 Å². La ligne orange du cadre **Options STEM** de la section **Paramètres de simulation** et l'infobulle de la barre d'état énumèrent ces atomes et leurs valeurs d'origine. Vérifiez que ces valeurs sont correctes.
- Pour vérifier un résultat, décochez **Auto** pour **Résolution angulaire** et comparez avec des images calculées pour toutes les directions avec des pas de plus en plus petits.

**Par direction**

- **Traitement de la diffusion thermique diffuse.** La diffraction ultérieure des électrons diffusés et leurs nouvelles diffusions thermiques diffuses ne sont pas calculées, et le noyau du détecteur utilise une approximation locale. Le nombre d'ondes diffractées est lui aussi limité. Les intensités des images en champ sombre peuvent donc différer de plusieurs dizaines de pour cent de celles de « Matrice commune », et augmenter le nombre d'ondes diffractées ne supprime pas cet écart. Le tableau donne l'intervalle de l'écart relatif de la moyenne de l'image par rapport à « Matrice commune » (suivant [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² pour Au), 10–40 nm, 80–400 ondes diffractées). Ne comparez pas les intensités absolues d'images calculées avec des méthodes différentes.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Détecteur (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Nombre d'ondes diffractées.** Augmentez progressivement **Ondes** jusqu'à ce que ni les intensités aux positions qui vous intéressent ni la moyenne de l'image ne changent plus.
- **Grille carrée.** Sur la grille carrée, les amplitudes sont interpolées entre les directions d'incidence, et un pas grossier représente mal les bords du diaphragme et du détecteur. Les intensités locales et le contraste peuvent changer pour les échantillons épais, les détecteurs en champ clair étroits et les grandes aberrations ; vérifiez-le avec une valeur plus petite de **Résolution angulaire**. Sur la grille alignée sur le réseau réciproque, rien n'est interpolé, et les bords du diaphragme et du détecteur sont pris en compte par leur aire. Pour Au [001] (200 kV, α = 20 mrad, 10 nm, détecteur 30–100 mrad, Cs = 0), l'erreur de contraste à **Résolution angulaire** égale était inférieure au cinquième de celle de la grille carrée.
- **Intensités négatives.** L'approximation utilisée pour la détection de la TDS peut produire des intensités négatives, physiquement impossibles.

**Les deux méthodes**

- **Sondes répétées.** Échantillonner les directions d'incidence avec un pas Δθ fait se répéter la sonde calculée avec une période λ/Δθ (6,3 nm pour 0,4 mrad à 200 kV), de même qu'un calcul multislice répète la sonde avec la taille de sa cellule périodique (supercellule). Si l'aberration sphérique, la défocalisation et l'épaisseur de l'échantillon élargissent la sonde jusqu'à un rayon $R$ supérieur à la moitié de cette période, les sondes répétées se chevauchent et interfèrent, et le contraste peut être faux de plusieurs dizaines de pour cent. Avec « Matrice commune » et **Résolution angulaire** sur **Auto**, le pas est choisi de façon à éviter ce chevauchement, et le problème ne se produit normalement pas. Avec un pas fixe, ainsi qu'avec « Par direction », ReciPro estime $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ pour des angles θ jusqu'à α et des profondeurs z jusqu'à l'épaisseur (Δf < 0 : sous-focalisation). Si le pas est trop grossier, la barre d'état affiche un avertissement ; l'infobulle donne $R$ et le pas nécessaire, $\lambda/(2R)$. L'image elle-même n'est pas modifiée. Par exemple, à 200 kV avec Cs = 1 mm, la défocalisation de Scherzer et α = 25 mrad, $R$ vaut environ 14 nm et le pas doit être inférieur à environ 0,09 mrad. À α = 10 mrad (valeur par défaut), $R$ vaut environ 1 nm et 0,4 mrad suffit. Ce qu'il faut changer dépend de ce qui peut l'être :

    - La **Résolution angulaire** n'est qu'un réglage de calcul. Une valeur de $\lambda/(2R)$ ou moins supprime le chevauchement avec les deux méthodes, sans changer les conditions. Avec « Matrice commune », **Auto** suffit aussi.
    - Le demi-angle de convergence α peut être modifié dans l'expérience. S'il dépasse l'angle qui donne la sonde la plus fine pour ce Cs (voir [Demi-angle de convergence recommandé](#recommended-alpha)), la sonde est large dans l'expérience aussi, et l'infobulle le signale. Vérifiez que α correspond à l'expérience.
    - Cs et le rapport entre les angles interne et externe du détecteur sont fixés par l'instrument. Saisissez les valeurs de l'instrument au lieu de les modifier pour éviter l'avertissement.
- **Taille de pixel.** Choisissez une taille de pixel (**Résolution**) inférieure à $\lambda/(4\sin\alpha)$ : 25 pm à 200 kV pour α = 25 mrad, 6,3 pm pour α = 100 mrad. Des pixels plus grands ne restituent pas les détails les plus fins que la sonde peut produire, et la moyenne de l'image peut être faussée.
- **Correction des pixels négatifs.** Après application du flou dû à la taille de la source, ReciPro ramène les pixels négatifs à 0 séparément dans l'image élastique et dans l'image TDS, puis additionne les deux images. Pour chacune de ces deux images, la barre d'état affiche un avertissement si le minimum avant correction est inférieur à −10⁻⁸ et si au moins une des deux conditions suivantes est remplie : sa valeur absolue dépasse 5 % du maximum avant correction, ou l'augmentation de la moyenne dépasse 1 % de la moyenne corrigée. L'infobulle donne les valeurs. Avec « Matrice commune », aucun pixel n'était négatif avant cette correction dans les conditions utilisées pour vérifier la précision.

### Sélection des faisceaux en mode Par direction {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base utilisée** et **Faisceaux élastiques dans l'anneau** décrivent les faisceaux utilisés pour calculer l'image STEM affichée. Avant le premier calcul, les champs indiquent « — ». La première ligne donne le nombre de faisceaux et, sur un axe de zone, leur répartition par couche de Laue *l*. La couche `l=0` est la zone de Laue d'ordre zéro. Les valeurs positives de *l* correspondent au côté de la sphère d'Ewald, où apparaît l'anneau HOLZ (par exemple `Base utilisée : 305 faisceaux (l=-1/0/1: 92/121/92)`). Pour les autres orientations, la mention « hors axe de zone » remplace la répartition. La deuxième ligne indique combien de faisceaux élastiques ont leur centre dans l'anneau du détecteur et combien d'entre eux sont des faisceaux HOLZ.

- **Anneau HOLZ** apparaît sur une troisième ligne si le faisceau est aligné sur un axe de zone et qu'un anneau HOLZ recoupe la plage angulaire du détecteur. Cette ligne indique l'anneau de plus faible ordre répondant à ce critère et le nombre de ses faisceaux candidats inclus dans le calcul (par exemple `Anneau HOLZ 111–114 mrad (l=1) : 44 des 228 faisceaux de la bande`). La bande regroupe les faisceaux de cette couche dont le facteur de structure élastique est non négligeable et qui peuvent satisfaire la condition de Bragg pour au moins une direction du cône de convergence ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimation paraxiale). Leurs angles de sortie se situent entre les deux valeurs affichées (du centre au bord du cône, pour un alignement exact sur l'axe de zone). Seuls ces faisceaux apportent à l'image l'intensité élastique de l'anneau. Le logiciel ignore les couches dont toutes les réflexions ont un facteur de structure nul (par exemple *l* = 2 pour Si [111]), même si la diffusion multiple peut leur conférer une certaine intensité. Pour les grandes mailles, la bande est estimée par échantillonnage et signalée par « ~ ». Les deuxième et troisième lignes passent à l'orange si le calcul inclut moins de la moitié des faisceaux candidats. Cette couleur invite à refaire le calcul avec davantage de faisceaux. À elle seule, elle ne permet de juger ni de la précision ni de la convergence du résultat.

**Nombre de faisceaux et intensité moyenne**

La méthode par défaut estime l'importance des faisceaux pour déterminer le nombre à retenir dans chaque zone de Laue. Lors d'essais à 200 kV (sonde de 25 mrad, détecteur de 80–200 mrad, épaisseur de 20–80 nm), l'intensité moyenne de l'image était proche de celle d'un calcul de référence, même avec moins de la moitié des faisceaux candidats. Pour Si [001] (anneau à 96–99 mrad, 352 faisceaux dans la bande), l'écart était de 1,5 % à 300 faisceaux dont 68 de la bande, et de 1,0 % à 600 dont 128. Pour Au [001] (111–114 mrad, 228 faisceaux dans la bande), il était de 2,9 % à 300 dont 44, et de 1,1 % à 600 dont 108. Pour Si [111] (*l* = 3, 126–129 mrad), il était de 1,6 % à 300 sans aucun faisceau de la bande.

**Sélection des faisceaux**

Les faisceaux HOLZ (*l* ≠ 0) sont sélectionnés par paires (g, −g). Seules les paires d'importance suffisante sont retenues. À 200 kV avec 80 faisceaux, le calcul en retient 24 pour Si [001] et 36 pour Si [111], mais aucun pour Au [001] et SrTiO₃ [001]. La base s'étend de part et d'autre de la couche zéro. L'ensemble des candidats est invariant par g → −g, si bien que les couches −l et +l comptent autant de faisceaux. Chaque paire est classée selon la somme des importances au premier ordre de ses deux faisceaux. Pour chacun, cette importance est la moyenne de $\min(1, |U_g/Q_g|)$ sur le cercle de convergence, où $Q_g$ tient compte de la variation de la direction d'incidence. Le classement détermine le nombre de faisceaux de chaque couche de Laue. La couche zéro est ensuite remplie par ordre croissant de $|g|$, par groupes entiers de même norme, y compris les réflexions interdites que la diffusion multiple dans cette couche peut exciter. Le total peut donc différer légèrement du nombre demandé. La propriété de macro `STEM.HolzBothSides = false` rétablit la base d'un seul côté (surtout celui de la sphère d'Ewald). Lors d'essais, cette base sous-estimait la TDS de quelques pour cent même avec de nombreux faisceaux. La propriété expérimentale `STEM.TdsKernel` sélectionne le noyau du détecteur pour le calcul de la TDS. La première ligne indique ces options lorsqu'elles sont activées. Après le calcul, survolez la barre d'état pour connaître l'étendue de chaque couche dans le plan. La fonction de macro `STEM.BasisSummary()` renvoie le même détail.

---

## Mode unique/série

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Mode unique/série](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Image unique** : calcule une seule image STEM à l'épaisseur courante.
- **Image en série** : génère une série d'images avec l'épaisseur / la défocalisation variées par paliers (définies via **Début / Pas / N** ; la liste ci-dessous peut aussi être modifiée directement).

---

## Propriétés de l'image

![Propriétés de l'image](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Taille (L×H)** : nombre de pixels de l'image balayée (par défaut 512×512). Avec **Par direction**, la résolution du problème aux valeurs propres et le calcul de $I(Q)$ (étapes 1–4 dans la barre d'état) n'en dépendent pas ; elle n'intervient que dans la synthèse finale de l'image dans l'espace réel à partir des coefficients $I(Q)$, dont le coût est proportionnel au nombre de pixels × nombre de vecteurs $Q$.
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

Dans le cadre **Image STEM**, en bas à gauche de la fenêtre, choisissez la composante de l’image STEM à afficher. Vous pouvez passer de l’une à l’autre sans relancer le calcul.

| Cible d'affichage | Description |
|----------------|-------------|
| **Élast.** | Image issue uniquement de la diffusion élastique |
| **TDS** | Image issue uniquement de la diffusion thermique diffuse |
| **Élast. &TDS** | Somme des signaux élastique et TDS |
| **EDX** | Carte de rayons X caractéristiques. La raie à afficher (par exemple `O-K`) se choisit dans la liste déroulante en dessous, et **EDX commun** dans *Normalisation* place les canaux de même grandeur (canaux de couche : lacunes ; séries de raies : photons X) sur une même plage d'affichage partagée, de sorte que passer de l'un à l'autre ne remet pas l'image à l'échelle |

!!! note
    Les trois images sont reconstruites à partir de la partie réelle de la somme de Fourier, de sorte que **Élast. &TDS** est exactement la somme des deux autres. Jusqu'à la version 4.944, c'est le module qui était pris, ce qui rompait cette identité et éclaircissait légèrement les pixels sombres. Voir [Reconstruction d'une image réelle](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valeurs des pixels"
    **Élast.**, **TDS** et **Élast. &TDS** donnent la fraction calculée des électrons incidents qui atteignent le détecteur. Avec un détecteur couvrant tous les angles, à épaisseur nulle, la limite vaut 1 pour **Élast.** et **Élast. &TDS**, et 0 pour **TDS**. Les valeurs négatives sont ramenées à 0 (voir [Précision et limites](#method-accuracy)). Ces valeurs sont écrites dans le TIFF lorsque **Min** et **Max** sous *Normalisation* et **Flou gaussien (FWHM)** sous *Ajuster* sont tous décochés, et sont renvoyées par la fonction de macro `STEM.GetImageValues()`. Jusqu'à la version 4.956, la division se faisait par (div/2)², où div est le nombre de directions de la sonde le long d'un côté de la grille (`Grille : div²` sous **Résolution angulaire**), au lieu du nombre de directions incidentes (sur la grille alignée, la somme de leurs poids) ; les valeurs étaient donc environ 2,7 fois plus grandes, d'un facteur qui dépend légèrement de div. Les images affichées ne changent pas. Sur la grille carrée, la plage du détecteur inclut son angle intérieur et exclut son angle extérieur ; sur la grille alignée, les faisceaux situés au bord sont comptés selon l'aire. Dans les deux cas, des détecteurs annulaires adjacents ne comptent pas deux fois un faisceau élastique situé sur leur limite commune.

---

## Cartes élémentaires STEM-EDX {#stem-edx}

![Cartes élémentaires STEM-EDX](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Cochez **Calculer les cartes EDX** pour obtenir les cartes de rayons X caractéristiques en même temps que l’image STEM. Un seul calcul fournit les signaux élastique, TDS et EDX. Vous pouvez ensuite passer de l’un à l’autre dans [Image STEM](#stem-display-target) sans relancer le calcul.

Il n'y a pas de sélecteur d'élément. Lorsque la case est cochée, **tous les canaux élément/couche calculables pour ce cristal à cette tension d'accélération** sont calculés, et la ligne sous la case les énumère (par exemple `3 carte(s) : O-K, Mg-K, Al-K`). Un canal est disponible lorsque la tension d'accélération se situe dans la plage 30–400 kV (celle de la table fournie), que le seuil d'ionisation se situe en dessous et que la couche est couverte par les données fournies — K : C–Sn (Z = 6–50), L1–L3 : Ca–Rn (Z = 20–86), M1–M3 : Zn–Rn (Z = 30–86), M4–M5 : As–Rn (Z = 33–86) ; les canaux L et M additionnent les sous-couches présentes. La table fournie contient, pour chaque canal, des facteurs de forme d'ionisation entièrement relativistes jusqu'à un vecteur de diffusion de 16 Å⁻¹, ou moins aux basses tensions d'accélération. Rien n'est extrapolé : là où le calcul demande un vecteur de diffusion plus grand que celui que couvre une ligne de la table, le facteur de forme est mis à zéro et le canal est marqué ⚠ dans la liste déroulante EDX. Si aucun canal n'est disponible, le calcul est refusé avec un message explicatif plutôt que de produire une carte vide.

Avec « Matrice commune », vous n'avez pas à vous préoccuper de la division de la grille. Avec « Par direction », le nombre de directions d'incidence et leur pas s’affichent sous **Résolution angulaire** dans le cadre **Options STEM** de la section **Paramètres de simulation** si toutes les réflexions, y compris les réflexions HOLZ, peuvent tomber sur la grille alignée. Sinon, c’est la division de la grille carrée qui s’affiche, accompagnée de la division recommandée si la case **Calculer les cartes EDX** est cochée, par exemple `Grille : 132² (recommandé : ≥48²)`. Cette grille est déterminée par **Résolution angulaire** et par l’angle de convergence (voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). En dessous de la division recommandée, le résidu hermitien en ±q peut dépasser la tolérance et provoquer l’arrêt du calcul. La valeur s’affiche donc en orange et ReciPro demande confirmation avant de lancer le calcul.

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

### Précision et coût {#edx-accuracy}

ReciPro calcule les cartes EDX en même temps que l’image STEM et avec la même [méthode](#calculation-methods). Les deux méthodes additionnent, sur l’épaisseur de l’échantillon, l’ionisation des couches internes provoquée par les électrons dans l’échantillon.

**Matrice commune**

- L’ionisation par les ondes diffusées élastiquement et par les électrons diffusés thermiquement est calculée à partir de l’intensité électronique au niveau des atomes. Cela comprend la concentration des électrons diffusés près des colonnes atomiques. Les hauteurs des atomes sont conservées ; il est donc aussi possible de calculer des cristaux de longue période dans la direction du faisceau.
- Par rapport à la méthode des phonons gelés, les intensités moyennes différaient de moins de 0,6 % pour les raies K de SrTiO₃ et de la forstérite et pour la raie Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), et de moins de 0,9 % pour les raies L₃ et M₅ de Au.
- Le faible signal d’un élément léger qui apparaît sur une colonne lourde voisine peut comporter une erreur de plusieurs pour cent. Dans des cristaux contenant du Pb, l’intensité O-K sur les colonnes de Pb (1/7 à 1/35 de celle sur les positions de O) était trop élevée de 1–7 %.
- Avec $B$ = 0, les intensités EDX peuvent elles aussi s’écarter fortement de la réalité. Attribuez aux atomes des valeurs de $B$ appropriées.

**Par direction**

- L’ionisation par les électrons qui ont subi une diffusion thermique diffuse est ajoutée sous la forme $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Ici, $C(\mathbf R,z)$ est la fraction des électrons qui, pour la position $\mathbf R$ de la sonde, n’ont pas été diffusés thermiquement jusqu’à la profondeur $z$, et $\mu_{00}$ est l’ionisation par unité de profondeur moyennée sur la maille. On suppose ainsi que les électrons diffusés se répartissent uniformément dans la maille. En réalité, une partie d’entre eux reste près des colonnes atomiques ; les intensités sont donc trop faibles pour les échantillons épais contenant des éléments lourds.
- Si le nombre d’ondes diffractées (**Ondes**) est trop faible, le calcul peut sous-estimer l’ionisation des couches internes, qui se produit près des noyaux. Les cartes EDX nécessitent plus d’ondes diffractées que l’image STEM. Pour SrTiO₃ [001] avec $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), les intensités moyennes étaient plus faibles que celles de « Matrice commune ». L’écart était d’environ 21 % (80 faisceaux) et 12 % (160 faisceaux) pour Ti-K, et d’environ 6 % et 1 % respectivement pour O-K. Il dépend de l’élément, de la couche électronique et de l’épaisseur. N’utilisez donc pas ces valeurs comme facteurs de correction ; augmentez le nombre d’ondes diffractées jusqu’à ce que les intensités ne changent plus.
- **Épaisseur de tranche (TDS)** fixe le pas d’intégration en profondeur. À titre indicatif, l’erreur d’intégration croît à peu près proportionnellement à **Épaisseur de tranche (TDS)** : environ 2–3 % pour 1 nm, 4–8 % pour 2 nm et 12–23 % pour 4 nm (erreur rapportée au maximum d’intensité, SrTiO₃ de 39 nm d’épaisseur). Diviser l’épaisseur de tranche par deux réduit l’erreur de moitié environ et double à peu près le nombre d’opérations nécessaires à l’intégration en profondeur.

Avec **Par direction** sur la grille carrée, en présence d’aberrations (par exemple Cs = 1 mm avec la défocalisation de Scherzer à α = 25 mrad), la phase d’aberration oscille rapidement sur la grille des directions de la sonde. Même sur une grille fine, ReciPro peut refuser de calculer les cartes STEM-EDX et signaler une erreur *non-Hermitian residual*. Cet arrêt évite des artefacts de discrétisation de quelques pour cent sur les cartes. Diminuez nettement la valeur de **Résolution angulaire**, au prix d’un calcul plus long. En théorie, la moyenne d’une carte EDX sur une période complète du cristal est indépendante des aberrations. Les intensités des colonnes atomiques prises individuellement et la moyenne sur un champ de vue limité en dépendent. Sur la grille alignée sur le réseau réciproque (voir **Résolution angulaire**), il n’y a pas d’interpolation, ce qui évite normalement cette erreur. La carte reste toutefois fausse si le pas est trop grossier pour la sonde (voir la sonde répétée dans [Précision et limites](#method-accuracy)). Vérifiez qu’une valeur plus faible de **Résolution angulaire** donne le même résultat.

Avec les deux méthodes, ReciPro ramène à 0 les valeurs négatives des pixels des cartes EDX. Un avertissement s’affiche dans la barre d’état si l’intensité du pixel le plus négatif dépasse en valeur absolue 5 % de l’intensité maximale ou si la correction augmente l’intensité moyenne de plus de 1 % de la moyenne corrigée. L’infobulle donne les détails pour chaque canal concerné.

---

## Coût de calcul

La simulation STEM est coûteuse en calcul, il convient donc de régler les paramètres suivants de manière appropriée.

| Facteur | Impact |
|--------|--------|
| **Angle de convergence** | Plus grand → plus de recouvrement des disques CBED → coût plus élevé |
| **Ondes de Bloch** (Par direction) | Le coût du problème aux valeurs propres varie comme N³ |
| **Cristal et direction du faisceau** (Matrice commune) | Maille plus grande, symétrie plus basse ou indices de l'axe de zone plus élevés → calcul plus long et plus de mémoire |
| **Paramètres de déplacement atomique** (Matrice commune) | Absents ou très petits → beaucoup plus de directions d'incidence sont nécessaires → calcul bien plus long, surtout pour les cartes EDX |
| **Épaisseur** (Matrice commune) | Plus grande → les ondes sont propagées sur une plus longue distance → plus long |
| **Cartes EDX** | Plus de canaux élément/couche → calcul plus long et plus de mémoire |
| **Résolution angulaire** | Avec « Matrice commune », **Auto** est généralement le réglage le plus rapide. Avec un pas fixe, le nombre de directions d'incidence croît comme l'inverse du carré du pas |
| **Pixels de l'image (Taille)** | Avec **Par direction**, seule la synthèse finale dans l'espace réel (pixels × nombre de vecteurs $Q$) ; les étapes 1–4 n'en dépendent pas |

---

## Importance du facteur de température

Pour modéliser la diffusion thermique diffuse en HAADF-STEM, indiquez les paramètres de déplacement atomique appropriés pour chaque site (B isotrope ou paramètres anisotropes). Ils déterminent le facteur de Debye–Waller. Utilisez des valeurs connues, tirées par exemple de la littérature. Si la valeur est inconnue, vous pouvez essayer $B \approx 0.5\ \text{Å}^2$. Les sites de déplacement nul ne contribuent pas à la TDS. Si le déplacement est nul sur tous les sites, l'intensité TDS est nulle et l'image HAADF est incorrecte. Une ligne orange apparaît alors dans le cadre des options STEM, **Aucun paramètre de déplacement atomique effectif : calcul sans vibration thermique (TDS = 0). Les images en champ sombre peuvent différer fortement des images expérimentales.** Le calcul reste possible. La ligne disparaît dès qu'un site de taux d'occupation non nul possède un paramètre de déplacement effectif positif. Vérifiez donc vous-même tous les sites.

Le calcul du signal TDS dépend de la [méthode](#calculation-methods). « Matrice commune » suit les électrons diffusés thermiquement jusqu'à la surface de sortie. « Par direction » utilise une approximation locale du noyau du détecteur et ne calcule pas la diffraction après la diffusion diffuse. L'approximation locale est moins précise pour les détecteurs étroits, les éléments lourds et les basses tensions d'accélération. Consultez [Précision et limites](#method-accuracy) avant d'utiliser des intensités absolues.

| Détecteur | Plage | Contribution principale |
|----------|-------|-------------------|
| BF, ABF | À l'intérieur de l'angle de convergence | Élastique |
| LAADF, HAADF | À l'extérieur de l'angle de convergence | Inélastique (TDS) |

---

## Comparaison avec Dr. Probe

La figure ci-dessous compare les images STEM calculées avec ReciPro et avec le logiciel couramment utilisé Dr. Probe (interface graphique v1.10). Elle couvre les détecteurs BF, ABF, LAADF et HAADF et des épaisseurs de 2,96 à 60,05 nm. À gauche, la sonde est exempte d’aberrations. À droite, Cs vaut 0,2 mm et la défocalisation −25,9 nm. Les résultats concordent étroitement pour tous les détecteurs et toutes les épaisseurs de cette série. Cette comparaison porte sur ReciPro v4.854, avant les modifications de la base de faisceaux et de la normalisation et avant l’ajout de la méthode **Matrice commune**. Pour une comparaison de cette méthode avec un autre logiciel, voir [Précision et limites](#method-accuracy).

![Comparaison de simulation STEM : Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Un rapport plus détaillé est disponible au format PDF : [Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparaison avec py_multislice {#py-multislice}

Les cartes STEM-EDX de ReciPro ont aussi été comparées à celles de [py_multislice](https://github.com/HamishGBrown/py_multislice), un logiciel indépendant qui utilise la méthode multislice avec phonons gelés. La figure ci-dessous compare les cartes O-K, Ti-K et Sr-L de SrTiO₃ suivant [001] à 200 kV pour une série d’épaisseurs de 3,91 à 62,48 nm, sans aberrations à gauche et avec Cs = 0,2 mm et une défocalisation de −25,9 nm à droite. Les cartes de ReciPro ont été calculées avec la méthode **Par direction** de la v4.945.

![Comparaison de simulations STEM-EDX : py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Les formes normalisées des cartes concordent à 1–2 % pour Ti-K et Sr-L dans la limite mince. Les **totaux** diffèrent de ±10–17 % car les deux codes tirent leurs sections efficaces d'ionisation de sources différentes (Bote–Salvat dans ReciPro, tables du groupe Allen dans py_multislice). Dans cette figure (v4.945), le rapport ReciPro / py_multislice décroît aussi avec l'épaisseur, car cette version ne comptait pas l'ionisation par les électrons diffusés thermiquement. Les versions suivantes en tiennent compte. Sans aberrations et avec « Matrice commune », le rapport des totaux entre 3,91 et 62,48 nm est de 1,10–1,09 pour O-K, 0,97–0,94 pour Ti-K et 1,00–0,99 pour Sr-L (sans cette ionisation : 1,09–0,90, 0,94–0,71 et 0,93–0,69). À 62,48 nm, le rapport Ti-K / O-K vaut 0,86 fois celui de py_multislice. Pour Au [001] à 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L atteint 1,02 fois la valeur d'un calcul à phonons gelés. <!-- 261226Cl 測り直し: 新しい行列共有 -->

Le rapport complet, avec les courbes quantitatives et l'analyse en fréquence spatiale, est disponible en PDF : [Comparaison de simulations STEM-EDX par py_multislice et ReciPro (v4.945, jeu de données d'ionisation v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Voir aussi

- [Simulateur HRTEM/STEM (présentation)](index.md)
- [Simulation HRTEM](1-hrtem-simulation.md)
- [Simulation de potentiel](3-potential-simulation.md)
- [Annexe A3.4 — Calcul STEM](../appendix/a3-bloch-wave/stem.md)
