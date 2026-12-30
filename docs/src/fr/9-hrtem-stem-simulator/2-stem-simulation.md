# Simulation STEM

La simulation **STEM (Scanning Transmission Electron Microscopy)** calcule des images de microscopie électronique en transmission à balayage.

![Simulateur en mode STEM](../../assets/cap-fr-auto/FormImageSimulator-stem.png)

> Pour les commandes situées à gauche (affichage du résultat, luminosité et normalisation), voir la [page de présentation](index.md#display-settings).

!!! tip "Pour un premier calcul"
    1. Dans la fenêtre principale, choisissez le cristal et la direction du faisceau. Sélectionnez **STEM**.
    2. Indiquez la tension d’accélération, le demi-angle de convergence, les angles interne et externe du détecteur et l’épaisseur de l’échantillon.
    3. Laissez **Méthode** et **Résolution angulaire** sur **Auto**. Pour l’EDX, cochez **Calculer les cartes EDX**.
    4. Vérifiez la méthode prévue, indiquée sous les réglages de la méthode, et cliquez sur **Simuler**.
    5. Vérifiez les réglages utilisés sous les commandes et les avertissements de la barre d’état. Avant de comparer les intensités, vérifiez la convergence comme indiqué dans [Précision et limites](#method-accuracy).

---

## Présentation

Un faisceau électronique convergent est balayé sur l'échantillon, et les électrons transmis et diffusés à chaque position de balayage sont collectés par des détecteurs annulaires.

### Déroulement du calcul

1. Calculer, selon la théorie dynamique de la diffraction, comment les ondes électroniques se propagent dans le cristal pour les directions d'incidence de la sonde convergente ([méthodes de calcul](#calculation-methods)).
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

> **Réglages de détecteur typiques** (disponibles depuis le menu contextuel des options STEM ; les valeurs conviennent à un demi-angle de convergence α d’environ 25 mrad) :
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Ces réglages ne modifient que les angles du détecteur, pas α. L’ABF (12–24 mrad) ne se trouve dans le disque de champ clair que si α vaut 24 mrad ou plus, comme pour une sonde corrigée des aberrations (Cs ≈ 0). Si l’on augmente α avec la valeur par défaut Cs = 1 mm, la sonde devient large, dans l’expérience aussi ; voir [Demi-angle de convergence recommandé](#recommended-alpha).

---

## Paramètres de l'échantillon

![Paramètres de l'échantillon](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Épaisseur** : épaisseur de l'échantillon (nm). Cette valeur n'est ignorée que si **Épaisseur (nm)** est coché en mode **Image en série**.

---

## Conditions MET

![Conditions MET](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Paramètre | Description | Par défaut / typique |
|-----------|-------------|-------------------|
| **Tension d'accél.** | Tension d'accélération (kV). La longueur d'onde des électrons corrigée relativistiquement est affichée à côté | 200 kV |
| **Défocalisation Δf** | Défocalisation de la lentille objectif (lentille formant la sonde) (nm) | −57.8 nm |
| **Cs** | Coefficient d'aberration sphérique (mm). Affecte la taille de la sonde | 0.5–1.0 mm |
| **Cc** | Coefficient d'aberration chromatique (mm) | 1.0–2.0 mm |
| **ΔV** | Largeur à mi-hauteur de la dispersion en énergie des électrons (eV) | 0.5–2.0 eV |

> **β (demi-angle d'illumination) est désactivé en mode STEM**, car l'angle de convergence α en assume le rôle. La fonction d'aberration $\chi$, le signe de Δf (négatif = sous-focalisation) et le menu contextuel de **Conditions TEM** (aberrations à zéro, défocalisation de Scherzer, préréglages de microscope) sont les mêmes que dans la [Simulation HRTEM](1-hrtem-simulation.md#tem-conditions).

---

## Options STEM (optique)

![Options STEM (optique)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Définissez la géométrie de la sonde convergente et du détecteur annulaire. Chaque angle est également affiché à droite après conversion en rayon dans l'espace réciproque $\sin\theta/\lambda$ (nm⁻¹).

| Paramètre | Description | Par défaut / typique |
|-----------|-------------|-------------------|
| **Demi-angle conv. α** | Demi-angle de la sonde convergente (mrad). Si les aberrations sont faibles, augmenter le demi-angle affine la sonde. Modifier le demi-angle change aussi le contraste de diffraction. Voir [Demi-angle de convergence recommandé](#recommended-alpha) | 10 mrad (par défaut) ; environ 10 mrad sans correcteur d’aberrations (Cs ≈ 1 mm), 20–30 mrad avec correcteur |
| **Détecteur annulaire — Interne** | Demi-angle de collection interne du détecteur annulaire (mrad). Le signal à l'intérieur de cet angle est exclu | 80 (par défaut, HAADF) ; BF: 0 |
| **Détecteur annulaire — Externe** | Demi-angle de collection externe du détecteur annulaire (mrad). Le signal est exclu dès que l’angle de diffusion atteint ou dépasse cette valeur | 250 (par défaut, HAADF) ; BF: 5 |
| **Taille effective de la source (FWHM)** | Taille effective de la source d'électrons (pm). Chaque image élastique, TDS ou EDX est convoluée avec une gaussienne de cette largeur, même si celle-ci est inférieure à la taille d'un pixel. Des valeurs plus grandes brouillent l'image et réduisent le contraste des détails fins | 20 pm (par défaut) |

Les angles du détecteur ne s'appliquent qu'aux images Élast. / TDS / Élast. &TDS, pas aux cartes STEM-EDX. Les valeurs par défaut ne s'appliquent qu'au premier démarrage ; ensuite, les dernières valeurs utilisées sont restaurées. Sur un microscope, les angles interne et externe d'un détecteur annulaire varient tous deux avec la longueur de caméra, et leur rapport est fixé par le détecteur. Saisissez la paire d'angles correspondant à la longueur de caméra utilisée dans l'expérience.

### Demi-angle de convergence recommandé {#recommended-alpha}

Cs est une propriété de la lentille objectif et ne peut pas être modifié lors d'une expérience, mais le demi-angle de convergence α peut être choisi (diaphragme condenseur et réglages des lentilles). Au-delà d'un certain α, l'aberration sphérique élargit la sonde. On utilise couramment la condition de Scherzer pour le STEM (Kirkland), qui donne la sonde la plus fine pour un Cs et une longueur d'onde λ donnés :

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Chaque case donne α_opt (mrad) / Δf_opt (nm ; négatif : sous-focalisation).

- Dans ces conditions, les sondes répétées ne se chevauchent pas jusqu'à une épaisseur d'environ 200 nm ou plus, même avec la **Résolution angulaire** automatique de « Par direction » (0,4 mrad ; voir [Précision et limites](#method-accuracy)). La défocalisation par défaut, −57,8 nm, est la défocalisation de Scherzer en HRTEM (200 kV, Cs = 1 mm) ; elle est proche de Δf_opt.
- Un α plus grand demande une résolution angulaire plus fine. Avec **Auto** dans « Matrice commune », le pas devient plus fin à mesure que la sonde s'élargit.
- Avec un correcteur d'aberrations (Cs de quelques µm ou moins), la formule donne 50 mrad ou plus, mais en pratique les aberrations d'ordre supérieur (comme C5), que ReciPro ne prend pas en compte, limitent α à environ 20–30 mrad. Avec Cs ≈ 0, la sonde s'élargit surtout dans l'épaisseur ($R \approx t\alpha$) ; à 200 kV et α = 25 mrad, les 0,4 mrad de « Par direction » suffisent encore jusqu'à environ 120 nm.
- Le meilleur α dépend aussi de la taille de la source, de l'aberration chromatique et du but ; en ABF, par exemple, α doit être au moins égal à l'angle externe du détecteur.

---

## Options STEM (simulation)

![Options STEM (simulation)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Méthode** : **Auto** (par défaut), **Matrice commune** ou **Par direction** (voir [Méthodes de calcul](#calculation-methods)). **Auto** utilise « Matrice commune », sauf si une macro a défini une option qui n'existe que pour « Par direction » (comme `STEM.HolzBothSides` ou `STEM.TdsKernel`). La ligne située en dessous indique la méthode pour les conditions actuelles, et les champs que cette méthode n'utilise pas sont masqués.
- **Résolution angulaire** : pas entre les directions d'incidence de la sonde (mrad). Choisissez **Auto** (par défaut) ou saisissez une valeur.
    - **Auto** : « Matrice commune » choisit les pas d'après les aberrations de la lentille, l'épaisseur de l'échantillon et le cristal. Le champ affiche « — » ; après le calcul, la ligne **Calculé** indique le pas grossier avec lequel les ondes dans le cristal ont été calculées (pour le pas grossier et l'interpolation, voir l'[annexe A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix)). « Par direction » utilise 0,4 mrad, ou un pas plus fin si le demi-angle de convergence est petit.
    - **Valeur fixe** : décochez **Auto** pour saisir le pas. Des valeurs plus petites échantillonnent la sonde plus finement, mais le calcul est plus long. « Matrice commune » divise les vecteurs du réseau réciproque en pas égaux qui ne dépassent pas cette valeur et calcule toutes les directions, sans interpolation. La ligne sous le champ indique le nombre de directions et le pas (par exemple `12,597 directions incidentes, pas 0.399 mrad`).
    - Lorsque « Par direction » utilise la grille carrée (voir le tableau des [Méthodes de calcul](#calculation-methods)), la ligne sous le champ indique sa division (par exemple `Grille : 132²`). Pour la formule et la convergence mesurée, voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Épaisseur de tranche (TDS)** (Par direction seulement) : épaisseur de tranche de l'échantillon (nm, 1 par défaut, plage 0.1–10) utilisée lors du calcul de l'intensité TDS (thermique diffuse, inélastique). Des valeurs plus petites affinent l'intégration en profondeur, mais le calcul est plus long.
- **Calculé** (**Base utilisée** pour « Par direction ») : conditions utilisées pour l'image affichée. Pour « Matrice commune » avec la résolution angulaire automatique, cette ligne donne le nombre de directions d'incidence pour lesquelles les ondes dans le cristal ont réellement été calculées, ainsi que leur espacement, par exemple `Calculé : 517 directions, pas 2.19 mrad`. Une ligne orange `Vibration limitée à B = 20 Å²` énumère les atomes dont les paramètres de déplacement sont trop grands (voir [Précision et limites](#method-accuracy)). Pour « Par direction », voir [Sélection des faisceaux en mode Par direction](#per-direction-basis). Pour en savoir plus, survolez la barre d'état ou utilisez la macro `STEM.BasisSummary()`.

---

## Méthodes de calcul {#calculation-methods}

| | Matrice commune | Par direction |
|---|---|---|
| Principe du calcul | Le cristal est divisé en couches d'atomes, que les ondes traversent l'une après l'autre. De nombreuses directions d'incidence partagent une même matrice de diffusion | Le problème aux valeurs propres des ondes de Bloch est résolu pour chaque direction d'incidence |
| Ondes prises en compte | Choisies automatiquement d'après le détecteur et le cristal, y compris la diffusion dans les zones de Laue d'ordre supérieur (HOLZ) et la diffusion élastique aux grands angles | Environ le nombre fixé dans **Ondes** |
| Diffusion thermique diffuse (TDS) | Les électrons diffusés sont suivis jusqu'à la surface de sortie, y compris leur diffraction ultérieure et leurs nouvelles diffusions thermiques diffuses | Seulement la première diffusion thermique diffuse, avec une approximation locale du noyau du détecteur. La diffraction ultérieure n'est pas prise en compte |
| EDX | L'ionisation par les électrons diffusés thermiquement est prise en compte, y compris la façon dont ces électrons se concentrent le long des colonnes atomiques | On suppose que les électrons diffusés thermiquement se répartissent uniformément dans la maille |
| Grille des directions d'incidence | Alignée sur le réseau réciproque. Avec la résolution angulaire automatique, calcul avec un pas grossier, puis interpolation | Alignée sur le réseau réciproque pour un faisceau suivant un axe de zone normal à la surface de l'échantillon, si toutes les réflexions utilisées tombent sur cette grille ; sinon, grille carrée avec interpolation |

Les deux méthodes conviennent à toute orientation du cristal et à des déplacements atomiques isotropes, anisotropes ou nuls (réseau statique).

Normalement, laissez **Méthode** sur **Auto** ; ReciPro calcule alors avec « Matrice commune ». Utilisez « Par direction » pour comparer avec des résultats de versions antérieures, ou pour choisir les ondes diffractées et étudier leur contribution à l'image.

**Théorie de « Matrice commune ».** Le modèle physique est celui de la méthode des phonons gelés : les atomes vibrent indépendamment les uns des autres. Aucun nombre aléatoire n'est utilisé ; il n'y a donc pas de bruit statistique, contrairement à la méthode des phonons gelés. L'[annexe A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) explique pourquoi de nombreuses directions peuvent partager une matrice de diffusion et donne la bibliographie.

**Surfaces de l'échantillon.** « Matrice commune » suppose que les deux surfaces de l'échantillon sont perpendiculaires au faisceau et fait la moyenne des images obtenues pour différentes hauteurs auxquelles la surface coupe les colonnes atomiques. Les colonnes qui ne diffèrent que par cette hauteur (celles que relie une translation du réseau, ou un axe hélicoïdal ou un plan de glissement parallèle au faisceau) ont donc la même luminosité, alors qu'elles peuvent différer dans un échantillon mince réel. Pour l'aegyrine (NaFeSi₂O₆) suivant [011], par exemple (200 kV, α = 20 mrad, détecteur 80–250 mrad), la luminosité des colonnes de Fe peut aller de 83 à 107 % de la moyenne pour une épaisseur de 5 nm, et de 95 à 105 % pour 20 nm. Les effets d'une structure de surface connue dans un échantillon mince, ou de la forme d'une nanoparticule, ne peuvent pas être calculés.

**Exemples de temps de calcul.** Avec 8 threads sur un AMD Ryzen 9 9950X, des images HAADF suivant [001] ([110] pour GaAs et Si) à 200 kV (α = 10 mrad, détecteur 80–250 mrad, épaisseur 20 nm, 64 × 64 pixels, résolution angulaire automatique) ont pris 2–4 s pour SrTiO₃, Au, GaAs, Si et le quartz, 5–6 s pour l'olivine et l'albite, 9–10 s pour le pyrope et 15–16 s pour l'enstatite.

### Précision et limites {#method-accuracy}

!!! warning "Avant de comparer les intensités avec une expérience"
    Les précisions indiquées ici proviennent de comparaisons avec des calculs plus rigoureux qui utilisent le même modèle des atomes. Les écarts par rapport à une expérience comprennent aussi d'autres effets, comme les erreurs sur les paramètres de déplacement atomique et sur l'épaisseur de l'échantillon, la réponse du détecteur, les couches superficielles amorphes et la diffusion par excitation de plasmons.

**Matrice commune**

- **Comparaison avec la méthode des phonons gelés.** Par rapport à des calculs multislice à phonons gelés effectués par un autre programme dans 24 conditions, dont SrTiO₃, Au, WC et des solutions solides (30–1000 kV, épaisseur de 0,8–41 nm, détecteur 80–250 mrad), l'écart quadratique moyen (RMS) de l'intensité moyenne était de 0,5 % et le plus grand de 2,6 %, pour Au à 1000 kV.
- **Résolution angulaire automatique.** Par rapport à des calculs de toutes les directions avec un pas fin dans 27 conditions, dont des axes de zone d'indices élevés, des détecteurs à petits angles et de grands demi-angles de convergence, les moyennes des images différaient de moins de 0,3 %, et les pixels individuels de moins d'environ 1 % de la moyenne de l'image.
- **Conditions où les erreurs sont plus grandes.** Pour les échantillons épais contenant des éléments lourds (comme 60 nm de PbTe ou de Pt), l'intensité aux grands angles est trop faible d'environ 1 %. Avec les détecteurs dont la plage angulaire est étroite, environ 10 mrad, les erreurs peuvent atteindre 1–2 % ; avec les éléments lourds à 1000 kV, elles peuvent atteindre 1–3 %. Dans les structures où un atome lourd de taux d'occupation inférieur à 1 est réparti sur deux sites distants de 0,03–0,1 nm, l'intensité aux grands angles peut être fausse de plusieurs pour cent.
- **Fortes vibrations thermiques.** Les atomes dont le déplacement équivaut à un $B$ isotrope supérieur à 20 Å² sont calculés avec 20 Å². La ligne orange du cadre **Options STEM** de la section **Paramètres de simulation** et l'infobulle de la barre d'état énumèrent ces atomes et leurs valeurs d'origine ; vérifiez que ces valeurs sont correctes.
- Pour vérifier un résultat, décochez **Auto** pour **Résolution angulaire** et comparez avec des images calculées pour toutes les directions avec des pas de plus en plus petits.

**Par direction**

- **Traitement de la diffusion thermique diffuse.** La diffraction ultérieure des électrons diffusés et leurs nouvelles diffusions thermiques diffuses ne sont pas calculées. Le noyau du détecteur utilise une approximation locale, moins précise pour les détecteurs étroits, les éléments lourds et les basses tensions d'accélération. Les intensités des images en champ sombre peuvent donc différer de plusieurs dizaines de pour cent de celles de « Matrice commune », et augmenter le nombre d'ondes diffractées ne supprime pas cet écart. Ne comparez pas les intensités absolues d'images calculées avec des méthodes différentes. Le tableau donne l'intervalle de l'écart relatif de la moyenne de l'image par rapport à « Matrice commune » (suivant [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² pour Au), 10–40 nm, 80–400 ondes diffractées).

    | Détecteur (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Nombre d'ondes diffractées.** Augmentez progressivement **Ondes** jusqu'à ce que ni les intensités aux positions qui vous intéressent ni la moyenne de l'image ne changent plus.
- **Grille carrée.** Sur la grille carrée, les amplitudes sont interpolées entre les directions d'incidence, et un pas grossier représente mal les bords du diaphragme et du détecteur. Les intensités locales et le contraste peuvent changer pour les échantillons épais, les détecteurs en champ clair étroits et les grandes aberrations ; vérifiez-le avec une valeur plus petite de **Résolution angulaire**.

**Les deux méthodes**

- **Sondes répétées.** Échantillonner les directions d'incidence avec un pas Δθ fait se répéter la sonde calculée avec une période λ/Δθ (6,3 nm pour 0,4 mrad à 200 kV). Si l'aberration sphérique, la défocalisation et l'épaisseur de l'échantillon élargissent la sonde jusqu'à un rayon $R$ supérieur à la moitié de cette période, les sondes répétées se chevauchent et interfèrent, et le contraste peut être faux de plusieurs dizaines de pour cent. Avec « Matrice commune » et **Résolution angulaire** sur **Auto**, le pas est choisi de façon à éviter ce chevauchement. Avec un pas fixe, ainsi qu'avec « Par direction », ReciPro estime $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ pour des angles θ jusqu'à α et des profondeurs z jusqu'à l'épaisseur (Δf < 0 : sous-focalisation). Si le pas est trop grossier, la barre d'état affiche un avertissement (l'image n'est pas modifiée) ; l'infobulle donne $R$ et le pas nécessaire, $\lambda/(2R)$. Par exemple, à 200 kV avec Cs = 1 mm, la défocalisation de Scherzer et α = 25 mrad, $R$ vaut environ 14 nm et le pas doit être inférieur à environ 0,09 mrad. À α = 10 mrad (valeur par défaut), $R$ vaut environ 1 nm et 0,4 mrad suffit. Si l'avertissement apparaît :

    - Réglez la **Résolution angulaire** sur $\lambda/(2R)$ ou moins, ou utilisez **Auto** avec « Matrice commune ». Ce n'est qu'un réglage de calcul : il supprime donc le chevauchement sans changer les conditions.
    - Vérifiez que le demi-angle de convergence α correspond à l'expérience. S'il dépasse l'angle qui donne la sonde la plus fine pour ce Cs (voir [Demi-angle de convergence recommandé](#recommended-alpha)), la sonde est large dans l'expérience aussi, et l'infobulle le signale.
    - Cs et le rapport entre les angles interne et externe du détecteur sont fixés par l'instrument. Saisissez les valeurs de l'instrument au lieu de les modifier pour éviter l'avertissement.
- **Taille de pixel.** Choisissez une taille de pixel (**Résolution**) inférieure à $\lambda/(4\sin\alpha)$ : 25 pm à 200 kV pour α = 25 mrad, 6,3 pm pour α = 100 mrad. Des pixels plus grands ne restituent pas les détails les plus fins que la sonde peut produire, et la moyenne de l'image peut être faussée.
- **Correction des pixels négatifs.** Avec « Par direction », l'approximation utilisée pour la détection de la TDS peut produire des intensités négatives, physiquement impossibles. Après application du flou dû à la taille de la source, ReciPro ramène les pixels négatifs à 0 séparément dans l'image élastique et dans l'image TDS, puis additionne les deux images. La barre d'état affiche un avertissement si la valeur absolue du minimum avant correction dépasse 5 % du maximum, ou si la correction augmente la moyenne de plus de 1 % de la moyenne corrigée. L'infobulle donne les valeurs.

### Sélection des faisceaux en mode Par direction {#per-direction-basis}

- **Base utilisée** et **Faisceaux élastiques dans l'anneau** décrivent les faisceaux utilisés pour calculer l'image STEM affichée (« — » avant le premier calcul). La première ligne donne le nombre de faisceaux et, sur un axe de zone, leur répartition par couche de Laue *l*. La couche `l=0` est la zone de Laue d'ordre zéro. Les valeurs positives de *l* correspondent au côté de la sphère d'Ewald, où apparaît l'anneau HOLZ (par exemple `Base utilisée : 305 faisceaux (l=-1/0/1: 92/121/92)`). Pour les autres orientations, la mention « hors axe de zone » remplace la répartition. La deuxième ligne indique combien de faisceaux élastiques ont leur centre dans l'anneau du détecteur et combien d'entre eux sont des faisceaux HOLZ.

- **Anneau HOLZ** : si le faisceau est aligné sur un axe de zone et qu'un anneau HOLZ recoupe la plage angulaire du détecteur, une troisième ligne donne les angles de l'anneau de plus faible ordre, le nombre de faisceaux de sa bande et combien d'entre eux figurent dans la base (par exemple `Anneau HOLZ 111–114 mrad (l=1) : 44 des 228 faisceaux de la bande`).
    - La bande regroupe les faisceaux de cette couche dont le facteur de structure élastique est non négligeable et qui peuvent satisfaire la condition de Bragg pour au moins une direction du cône de convergence ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimation paraxiale). L'intensité élastique de l'anneau n'atteint l'image que par les faisceaux de la bande présents dans la base. Les couches dont toutes les réflexions ont un facteur de structure nul (par exemple *l* = 2 pour Si [111]) sont ignorées, même si la diffusion multiple peut leur conférer une certaine intensité. Pour les grandes mailles, la bande est une estimation, signalée par « ~ ».
    - Les deuxième et troisième lignes passent à l'orange si la base inclut moins de la moitié des faisceaux de la bande. Cette couleur invite à refaire le calcul avec davantage de faisceaux ; à elle seule, elle ne permet de juger ni de la précision ni de la convergence. Même avec moins de la moitié d'entre eux, l'erreur sur l'intensité moyenne peut être faible (voir le tableau sous *Ondes* ci-dessous).

**Sélection des faisceaux**

Les faisceaux HOLZ (*l* ≠ 0) sont sélectionnés par paires (g, −g), si bien que les couches −l et +l comptent autant de faisceaux. Les paires sont classées selon la somme des importances de leurs faisceaux, c'est-à-dire la moyenne de $\min(1, |U_g/Q_g|)$ sur le cercle de convergence ($Q_g$ tient compte de la variation de la direction d'incidence), et ce classement détermine le nombre de faisceaux de chaque couche de Laue. Seules les paires d'importance suffisante sont retenues ; la base peut donc ne contenir aucun faisceau HOLZ (par exemple Au [001] à 200 kV avec 80 faisceaux). La couche zéro est remplie par ordre croissant de $|g|$, par groupes entiers de même norme, y compris les réflexions interdites que la diffusion multiple dans cette couche peut exciter. Le total peut donc différer légèrement du nombre demandé.

La propriété de macro `STEM.HolzBothSides` permet de choisir la base d'un seul côté, et la propriété expérimentale `STEM.TdsKernel` sélectionne le noyau du détecteur pour le calcul de la TDS (voir [Fonctions intégrées](../20-macro/1-built-in-functions.md)). La première ligne indique ces options lorsqu'elles sont activées.

---

## Mode unique/série

![Mode unique/série](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Image unique** : calcule une seule image STEM à l'épaisseur courante.
- **Image en série** : génère une série d'images avec l'épaisseur / la défocalisation variées par paliers (définies via **Début / Pas / N** ; la liste ci-dessous peut aussi être modifiée directement).

---

## Propriétés de l'image

![Propriétés de l'image](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Taille (L×H)** : nombre de pixels de l'image balayée (par défaut 512×512).
- **Résolution** : résolution d'échantillonnage (pm/px).

---

## Ondes

![Ondes](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Utilisé seulement par Par direction** ; le champ est masqué lorsque Matrice commune s’applique. Nombre d'ondes diffractées demandé pour la méthode de Bethe (par défaut 80). Le coût du problème aux valeurs propres croît comme le cube de ce nombre. **La valeur par défaut sert à un aperçu rapide ; vérifiez un résultat en augmentant ce nombre.** Les écarts ne diminuent pas toujours régulièrement ; comparez donc plus de deux nombres. Les cristaux à grande maille (p. ex. orthopyroxène) peuvent en nécessiter 1000 ou plus.

    Le tableau donne l'écart de la moyenne de l'image (TDS et total, le plus grand entre 20 et 80 nm) par rapport à un calcul de référence avec 600–2000 faisceaux, à 200 kV avec un demi-angle de convergence de 25 mrad, un détecteur de 80–200 mrad et $B$ = 0,5 Å². Des pixels isolés peuvent s'écarter davantage (33 % du maximum de l'image pour SrTiO₃ avec 80 faisceaux).

    | Cristal et direction | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

    Pour les images BF et ABF (0–10 et 11–22 mrad), les plus grandes erreurs par pixel étaient de 1–2 % pour Si et de 6–11 % pour SrTiO₃ avec 300 faisceaux, et de 1 % et 2–4 % avec 600. Pour les cartes EDX de SrTiO₃ (jusqu'à 39 nm d'épaisseur), elles étaient de 3–6 % avec 128 faisceaux et d'environ 1 % avec 300.

---

## Fonction de transfert de contraste (STEM) {#ctf-stem}

La case **Fonction de transfert de contraste (CTF)** de **Conditions TEM** ouvre la même fenêtre CTF qu'en mode HRTEM. En mode STEM, elle propose deux choix :

- **Imagerie cohérente** : trace $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF et ACTF comme en HRTEM, mais $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ est tirée de la taille effective de la source ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), et PCTF / ACTF sont coupées à l'angle de convergence.
- **Imagerie incohérente** : trace la fonction de transfert incohérente, calculée en intégrant la fonction de lentille sur le recouvrement de deux diaphragmes formant la sonde et en multipliant par $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Cible d'affichage STEM (côté résultat) {#stem-display-target}

![Image STEM](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Dans le cadre **Image STEM**, en bas à gauche de la fenêtre, choisissez la composante de l’image STEM déjà calculée à afficher, sans relancer le calcul.

| Cible d'affichage | Description |
|----------------|-------------|
| **Élast.** | Image issue uniquement de la diffusion élastique |
| **TDS** | Image issue uniquement de la diffusion thermique diffuse |
| **Élast. &TDS** | Somme des signaux élastique et TDS (exactement la somme des deux images ci-dessus, car toutes sont [reconstruites à partir de la partie réelle](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)) |
| **EDX** | Carte de rayons X caractéristiques. Le canal à afficher (par exemple `O-K`) se choisit dans la liste déroulante en dessous. Pour placer les canaux sur une même plage d'affichage, activez **EDX commun** dans *Normalisation* (voir la [page de présentation](index.md#display-settings)) |

!!! note "Valeurs des pixels"
    **Élast.**, **TDS** et **Élast. &TDS** donnent la fraction calculée des électrons incidents qui atteignent le détecteur. Avec un détecteur couvrant tous les angles, à épaisseur nulle, la limite vaut 1 pour **Élast.** et **Élast. &TDS**, et 0 pour **TDS**. Des détecteurs annulaires adjacents ne comptent pas deux fois un faisceau élastique situé sur leur limite commune. Ces valeurs sont écrites dans le TIFF lorsque **Min** et **Max** sous *Normalisation* et **Flou gaussien (FWHM)** sous *Ajuster* sont tous décochés, et sont renvoyées par la fonction de macro `STEM.GetImageValues()`. Les valeurs enregistrées avec la v.4.956 ou une version antérieure sont environ 2,7 fois plus grandes, d'un facteur qui dépend légèrement de la division de la grille.

---

## Cartes élémentaires STEM-EDX {#stem-edx}

![Cartes élémentaires STEM-EDX](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Cochez **Calculer les cartes EDX** pour obtenir les cartes de rayons X caractéristiques en même temps que l’image STEM. Vous pouvez ensuite passer des unes à l’autre dans [Image STEM](#stem-display-target) sans relancer le calcul.

**Tous les canaux élément/couche calculables pour ce cristal à cette tension d'accélération** sont calculés, et la ligne sous la case les énumère (par exemple `3 carte(s) : O-K, Mg-K, Al-K`). Un canal est disponible lorsque la tension d'accélération se situe dans la plage 30–400 kV, que le seuil d'ionisation se situe en dessous et que la couche est couverte par les données fournies — K : C–Sn (Z = 6–50), L1–L3 : Ca–Rn (Z = 20–86), M1–M3 : Zn–Rn (Z = 30–86), M4–M5 : As–Rn (Z = 33–86). Les canaux L et M additionnent les sous-couches présentes. Les facteurs de forme d'ionisation, entièrement relativistes, s'étendent jusqu'à un vecteur de diffusion de 16 Å⁻¹, ou moins aux basses tensions d'accélération. Là où le calcul demande un vecteur de diffusion plus grand, le facteur de forme est mis à zéro et le canal est marqué ⚠ dans la liste déroulante EDX. Si aucun canal n'est disponible, le calcul est refusé avec un message explicatif.

Lorsque « Par direction » utilise la grille carrée, la ligne sous **Résolution angulaire** dans le cadre **Options STEM** de la section **Paramètres de simulation** indique sa division et la division recommandée, par exemple `Grille : 132² (recommandé : ≥48²)`. La division est déterminée par **Résolution angulaire** et par l’angle de convergence (voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). En dessous de la valeur recommandée, elle s’affiche en orange et ReciPro demande confirmation avant de lancer le calcul, car le résidu hermitien en ±q peut dépasser la tolérance et provoquer l’arrêt du calcul.

!!! warning "Ce que représentent les valeurs"
    Pour un canal de couche (K, L, M), la carte donne le **nombre de lacunes de couche interne créées par électron incident** ; aucun rendement de fluorescence n'est appliqué. Pour une série de raies (Kα, Kβ, Lα, Lβ, Mα), calculée lorsque **Séries de raies (Kα, Lα…)** est cochée, elle donne le **nombre de photons X générés par électron incident**, dans toutes les directions et avant détection : rendement de fluorescence, cascades Coster–Kronig et radiatives et branchement des raies (xraylib 4.2.1) sont appliqués, la cascade Auger ne l'est pas. Dans les deux cas, l'auto-absorption dans l'échantillon, l'angle solide du détecteur et l'efficacité du détecteur ne sont **pas** appliqués. Utilisez les cartes pour la distribution spatiale et pour comparer épaisseurs ou orientations, pas pour une quantification absolue.

### Paramètres du détecteur (réservés)

**Auto-absorption**, **Angle de sortie** et **Détecteur** sont affichés mais désactivés, car le modèle de détecteur n'est pas encore implémenté. Le tableau montre comment chaque facteur agit sur les rapports d'intensité dans une même carte et entre éléments.

| Facteur | Contraste pixel à pixel dans une carte | Rapport entre cartes élémentaires |
|---|---|---|
| Auto-absorption (angle de sortie) | **le modifie** | **le modifie** |
| Fenêtre du détecteur / couche morte / efficacité | aucun effet | **le modifie fortement** |
| Angle solide du détecteur, courant de faisceau, temps de séjour | aucun effet | aucun effet |

### Précision et coût {#edx-accuracy}

Les cartes EDX sont calculées avec la même [méthode](#calculation-methods) que l’image STEM, en additionnant sur l’épaisseur de l’échantillon l’ionisation des couches internes provoquée par les électrons dans l’échantillon.

**Matrice commune**

- Par rapport à la méthode des phonons gelés, les intensités moyennes différaient de moins de 0,6 % pour les raies K de SrTiO₃ et de la forstérite et pour la raie Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), et de moins de 0,9 % pour les raies L₃ et M₅ de Au.
- Le faible signal d’un élément léger qui apparaît sur une colonne lourde voisine peut comporter une erreur de plusieurs pour cent. Dans des cristaux contenant du Pb, l’intensité O-K sur les colonnes de Pb (1/7 à 1/35 de celle sur les positions de O) était trop élevée de 1–7 %.
- Avec $B$ = 0, les intensités EDX peuvent elles aussi s’écarter fortement de la réalité.

**Par direction**

- L’ionisation par les électrons qui ont subi une diffusion thermique diffuse est ajoutée sous la forme $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Ici, $C(\mathbf R,z)$ est la fraction des électrons qui, pour la position $\mathbf R$ de la sonde, n’ont pas été diffusés thermiquement jusqu’à la profondeur $z$, et $\mu_{00}$ est l’ionisation par unité de profondeur moyennée sur la maille. On suppose ainsi que les électrons diffusés se répartissent uniformément dans la maille ; les intensités sont donc trop faibles pour les échantillons épais contenant des éléments lourds.
- Si le nombre d’ondes diffractées (**Ondes**) est trop faible, le calcul peut sous-estimer l’ionisation des couches internes, qui se produit près des noyaux ; les cartes EDX en nécessitent plus que l’image STEM. Pour SrTiO₃ [001] avec $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), les intensités moyennes étaient plus faibles que celles de « Matrice commune ». L’écart était d’environ 21 % (80 faisceaux) et 12 % (160 faisceaux) pour Ti-K, et d’environ 6 % et 1 % respectivement pour O-K. Il dépend de l’élément, de la couche électronique et de l’épaisseur. N’utilisez donc pas ces valeurs comme facteurs de correction ; augmentez le nombre d’ondes diffractées jusqu’à ce que les intensités ne changent plus.
- L’erreur d’intégration en profondeur croît à peu près proportionnellement à **Épaisseur de tranche (TDS)** : environ 2–3 % pour 1 nm, 4–8 % pour 2 nm et 12–23 % pour 4 nm (erreur rapportée au maximum d’intensité, SrTiO₃ de 39 nm d’épaisseur).
- Sur la grille carrée, en présence d’aberrations (par exemple Cs = 1 mm avec la défocalisation de Scherzer à α = 25 mrad), le calcul peut être refusé avec une erreur *non-Hermitian residual*, même sur une grille fine. Ce refus évite sur la carte des artefacts de quelques pour cent dus à un échantillonnage angulaire trop grossier. Diminuez nettement la valeur de **Résolution angulaire**. Sur la grille alignée sur le réseau réciproque, cette erreur ne se produit normalement pas, mais la carte reste fausse si le pas est trop grossier pour la sonde (voir les sondes répétées dans [Précision et limites](#method-accuracy)). Vérifiez qu’une valeur plus faible de **Résolution angulaire** donne le même résultat.

En théorie, la moyenne d’une carte EDX sur une période complète du cristal est indépendante des aberrations ; les intensités des colonnes atomiques prises individuellement et la moyenne sur un champ de vue limité en dépendent.

Avec les deux méthodes, ReciPro ramène à 0 les valeurs négatives des pixels des cartes EDX et les signale dans la barre d’état selon les mêmes critères que pour l’image STEM (voir [Précision et limites](#method-accuracy)). L’infobulle donne les détails pour chaque canal concerné.

---

## Coût de calcul

| Facteur | Impact |
|--------|--------|
| **Angle de convergence** | Plus grand → plus de recouvrement des disques CBED → coût plus élevé |
| **Ondes diffractées** (Par direction) | Le coût du problème aux valeurs propres varie comme N³ |
| **Cristal et direction du faisceau** (Matrice commune) | Maille plus grande, symétrie plus basse ou indices de l'axe de zone plus élevés → calcul plus long et plus de mémoire |
| **Paramètres de déplacement atomique** (Matrice commune) | Absents ou très petits → beaucoup plus de directions d'incidence sont nécessaires → calcul bien plus long, surtout pour les cartes EDX |
| **Épaisseur** (Matrice commune) | Plus grande → les ondes sont propagées sur une plus longue distance → plus long |
| **Cartes EDX** | Plus de canaux élément/couche → calcul plus long et plus de mémoire |
| **Résolution angulaire** | Avec « Matrice commune », **Auto** est généralement le réglage le plus rapide. Avec un pas fixe, le nombre de directions d'incidence croît comme l'inverse du carré du pas |
| **Pixels de l'image (Taille)** | Avec **Par direction**, seule la synthèse finale dans l'espace réel en dépend (pixels × nombre de vecteurs $Q$) |

---

## Importance du facteur de température

Pour modéliser la diffusion thermique diffuse en HAADF-STEM, indiquez les paramètres de déplacement atomique appropriés pour chaque site (B isotrope ou paramètres anisotropes). Utilisez des valeurs connues, tirées par exemple de la littérature. Si la valeur est inconnue, vous pouvez essayer $B \approx 0.5\ \text{Å}^2$.

Les sites de déplacement nul ne contribuent pas à la TDS. Si le déplacement est nul sur tous les sites, l'intensité TDS est nulle, et les images en champ sombre peuvent différer fortement d'une expérience. Une ligne orange apparaît alors dans le cadre des options STEM, **Aucun paramètre de déplacement atomique effectif : calcul sans vibration thermique (TDS = 0).** La ligne disparaît dès qu'un site de taux d'occupation non nul possède un paramètre de déplacement effectif positif ; vérifiez donc vous-même tous les sites.

---

## Comparaison avec Dr. Probe

La figure compare ReciPro avec le logiciel couramment utilisé Dr. Probe (interface graphique v1.10) pour les détecteurs BF, ABF, LAADF et HAADF et une série d’épaisseurs (2,96–60,05 nm), sans aberrations (à gauche) et avec Cs = 0,2 mm et une défocalisation de −25,9 nm (à droite). Les résultats concordent étroitement pour tous les détecteurs et toutes les épaisseurs. La version v4.854 de ReciPro utilisée ici est antérieure à la méthode **Matrice commune**, et sa base de faisceaux et sa normalisation diffèrent de celles d’aujourd’hui. Pour la comparaison de « Matrice commune » avec un autre logiciel, voir [Précision et limites](#method-accuracy).

![Comparaison de simulation STEM : Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Un rapport plus détaillé est disponible au format PDF : [Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparaison avec py_multislice {#py-multislice}

Les cartes STEM-EDX de ReciPro ont aussi été comparées à celles de [py_multislice](https://github.com/HamishGBrown/py_multislice), un logiciel indépendant qui utilise la méthode multislice avec phonons gelés. La figure ci-dessous montre les cartes O-K, Ti-K et Sr-L de SrTiO₃ suivant [001] à 200 kV pour une série d’épaisseurs de 3,91 à 62,48 nm, sans aberrations à gauche et avec Cs = 0,2 mm et une défocalisation de −25,9 nm à droite. Les cartes de ReciPro ont été calculées avec la méthode **Par direction** de la v4.945.

![Comparaison de simulations STEM-EDX : py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Les formes normalisées des cartes concordent à 1–2 % pour Ti-K et Sr-L dans la limite mince. Les **totaux** diffèrent de ±10–17 % car les deux codes tirent leurs sections efficaces d'ionisation de sources différentes (Bote–Salvat dans ReciPro, tables du groupe Allen dans py_multislice). Dans la figure, le rapport ReciPro / py_multislice des totaux décroît aussi avec l'épaisseur, car la v4.945 ne comptait pas l'ionisation par les électrons diffusés thermiquement. Avec la **Matrice commune** actuelle, qui en tient compte, ce rapport entre 3,91 et 62,48 nm (sans aberrations) est de 1,10–1,09 pour O-K, 0,97–0,94 pour Ti-K et 1,00–0,99 pour Sr-L.

Le rapport complet, avec les courbes quantitatives et l'analyse en fréquence spatiale, est disponible en PDF : [Comparaison de simulations STEM-EDX par py_multislice et ReciPro (v4.945, jeu de données d'ionisation v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Voir aussi

- [Simulateur HRTEM/STEM (présentation)](index.md)
- [Simulation HRTEM](1-hrtem-simulation.md)
- [Simulation de potentiel](3-potential-simulation.md)
- [Annexe A3.4 — Calcul STEM](../appendix/a3-bloch-wave/stem.md)
