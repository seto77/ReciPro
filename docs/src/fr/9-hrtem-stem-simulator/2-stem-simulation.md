# Simulation STEM

La simulation **STEM (Scanning Transmission Electron Microscopy)** calcule des images de microscopie électronique en transmission à balayage à l'aide de la méthode des ondes de Bloch.

![Simulateur en mode STEM](../../assets/cap-fr-auto/FormImageSimulator-stem.png)

> Cette page répertorie tous les réglages qui apparaissent à droite lorsque **Image mode = STEM**. Pour les commandes d'affichage du résultat, de luminosité et de normalisation situées à gauche, voir la [page de présentation](index.md). Seule la **cible d'affichage** spécifique au STEM est reprise ci-dessous.

!!! tip "Pour un premier calcul"
    1. Dans la fenêtre principale, choisissez le cristal et la direction du faisceau. Sélectionnez **STEM**.
    2. Indiquez la tension d’accélération, le demi-angle de convergence, les angles interne et externe du détecteur et l’épaisseur de l’échantillon.
    3. Laissez la méthode, les couches HOLZ et la limite de diffusion élastique sur **Auto**. Pour l’EDX, cochez **Calculer les cartes EDX**.
    4. Vérifiez la méthode prévue, indiquée sous les réglages de la méthode, et cliquez sur **Simuler**.
    5. Vérifiez les réglages utilisés sous les commandes et les avertissements de la barre d’état. Avant de comparer les intensités, vérifiez la convergence comme indiqué dans [Précision et limites](#method-accuracy).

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

> **Réglages de détecteur typiques** (chacun disponible en un clic depuis le menu contextuel des options STEM ; les valeurs conviennent à un demi-angle de convergence α d’environ 25 mrad) :
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Ces réglages ne modifient que les angles du détecteur ; α reste inchangé. L’ABF (12–24 mrad) ne se trouve dans le disque de champ clair que si α vaut 24 mrad ou plus, comme pour une sonde corrigée des aberrations (Cs ≈ 0). Si l’on augmente α avec la valeur par défaut Cs = 1 mm, la barre d’état peut signaler que la **Résolution angulaire** est trop grossière ; voir [Précision et limites](#method-accuracy).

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

- Avec ces réglages, la **Résolution angulaire** par défaut de 0,4 mrad empêche les sondes répétées de se chevaucher (voir [Précision et limites](#method-accuracy)) jusqu'à une épaisseur d'environ 200 nm ou plus. La défocalisation par défaut, −57,8 nm, est la défocalisation de Scherzer en HRTEM pour 200 kV et Cs = 1 mm ; elle est proche de Δf_opt.
- Avec un α plus grand, la sonde est plus large dans l'expérience aussi, et le calcul demande une résolution angulaire plus fine.
- Avec un correcteur d'aberrations (Cs de quelques µm ou moins), la formule donne 50 mrad ou plus, mais en pratique les aberrations d'ordre supérieur (comme C5), que ReciPro ne prend pas en compte, limitent α à environ 20–30 mrad. Avec Cs ≈ 0, la sonde s'élargit surtout dans l'épaisseur ($R \approx t\alpha$) ; à 200 kV et α = 25 mrad, 0,4 mrad suffit jusqu'à environ 120 nm.
- Le meilleur α expérimental dépend aussi de la taille de la source, de l'aberration chromatique et du but ; en ABF, par exemple, α doit être au moins égal à l'angle externe du détecteur.

---

## Options STEM (simulation)

![Options STEM (simulation)](../../assets/cap-fr-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Méthode** : façon de calculer l'image : **Auto** (par défaut), **Matrice commune** ou **Par direction**. Voir [Méthodes de calcul](#calculation-methods). La ligne située sous les réglages de la méthode indique la méthode pour les conditions actuelles : pour Matrice commune, le nombre de matrices (avant réduction par la symétrie du cristal) et leur dimension (le nombre de faisceaux dans une matrice) ; pour Par direction, la raison pour laquelle Matrice commune ne peut pas être utilisée, s'il y en a une. Les champs que la méthode n'utilise pas sont masqués ; les réglages dont la modification pourrait permettre Matrice commune restent visibles.
- **Couches HOLZ** (Matrice commune seulement) : nombre de zones de Laue d'ordre supérieur incluses de chaque côté de la zone d'ordre zéro, **Auto** (par défaut) ou 0 à 8. Voir [Couches HOLZ](#holz-layers).
- **Limite de diffusion élastique** (Matrice commune seulement) fixe le plus grand angle de diffusion élastique pris en compte (mrad). Ce paramètre remplace **Ondes**. Plus la limite est élevée, plus chaque matrice contient de faisceaux et plus le calcul est long. La limite est indépendante de l’angle externe du détecteur. En mode **Auto**, ReciPro retient les vecteurs d’onde transverses jusqu’à 20 nm⁻¹ au-delà du bord de la sonde ($\sin\alpha/\lambda$), avec un minimum de 30 nm⁻¹. À 200 kV et pour α = 25 mrad, cela correspond à environ 75 mrad. Si vous calculez aussi des cartes EDX, ReciPro relève cette limite de 10 à 30 nm⁻¹ selon l’amplitude des vibrations thermiques des atomes, soit environ 100 à 150 mrad dans cet exemple (voir [Précision et coût](#edx-accuracy)). La limite effective peut être plus basse si la mémoire est insuffisante. Si le calcul doit inclure l’anneau d’une zone de Laue d’ordre supérieur, **Auto** relève la limite dans la mesure du possible (voir [Couches HOLZ](#holz-layers)). La diffusion élastique au-delà de la limite ne contribue pas à l’image. Ainsi, pour une limite de 75 mrad et un détecteur couvrant 80–250 mrad, seule la TDS contribue à l’image, qui est donc nulle pour un réseau statique. La TDS est calculée sur toute la surface du détecteur.
- **Résolution angulaire** : pas entre les directions d'incidence de la sonde (mrad, 0.4 par défaut). Des valeurs plus petites échantillonnent la sonde plus finement mais sont plus lentes. Matrice commune divise les vecteurs du réseau réciproque en pas égaux qui ne dépassent pas cette valeur, et la ligne sous le champ indique le résultat (par exemple `13,289 directions incidentes, pas 0.388 mrad`). Le long d'un axe de zone perpendiculaire à la surface de l'échantillon, Par direction utilise une grille alignée du même type, à condition que toutes les réflexions utilisées, y compris les réflexions HOLZ, tombent sur cette grille ; sinon, il utilise une grille carrée $N\times N$ avec $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, dont seules sont calculées les directions situées dans un disque environ 5 % plus grand que l'angle de convergence (marge pour l'interpolation). La ligne indique alors la division de la grille carrée (par exemple `Grille : 132²`). Avec les deux méthodes, le nombre de directions croît comme le carré de $\alpha/\Delta\alpha$. Pour la convergence mesurée, voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Épaisseur de tranche (TDS)** (Par direction seulement) : épaisseur de tranche de l'échantillon (nm, 1 par défaut, plage 0.1–10) utilisée lors du calcul de l'intensité TDS (thermique diffuse, inélastique). Réduire cette épaisseur affine l'intégration en profondeur et allonge le calcul.
- **Matrices utilisées** (ou **Base utilisée** avec **Par direction**). Les lignes au bas du cadre décrivent le calcul de l'image affichée. Pour **Matrice commune**, elles indiquent le nombre de matrices résolues, leur dimension maximale, les couches HOLZ et la limite de diffusion élastique. Une ligne orange signale l'absence totale ou partielle de l'anneau d'une zone de Laue dont la sélection automatique prévoit une contribution importante (généralement celle du premier ordre), malgré un faible amortissement thermique estimé. Les intensités en champ clair des échantillons épais peuvent alors être surestimées de plusieurs pour cent. Pour **Par direction**, voir [Sélection des faisceaux en mode Par direction](#per-direction-basis). Pour en savoir plus, survolez la barre d'état ou utilisez la macro `STEM.BasisSummary()`.

---

## Méthodes de calcul {#calculation-methods}

| | Matrice commune | Par direction |
|---|---|---|
| Matrices à résoudre | Une matrice partagée par de nombreuses directions d'incidence | Une matrice pour chaque direction d'incidence |
| Grille des directions d'incidence | Alignée sur le réseau réciproque | Alignée sur le réseau réciproque en incidence selon un axe de zone normal à la surface, si toutes les réflexions utilisées tombent sur cette grille ; carrée sinon |
| Entre les directions | Pas d'interpolation | Pas d'interpolation sur la grille alignée ; les amplitudes sont interpolées sur la grille carrée |
| Faisceaux dans une matrice | Tous les faisceaux à l'intérieur de **Limite de diffusion élastique**, dans les zones de Laue données par **Couches HOLZ** | Environ le nombre demandé dans **Ondes** |
| TDS (par défaut) | Utilise les impulsions individuelles des deux ondes qui interfèrent ; intégration numérique sur la profondeur (Gauss–Legendre) | Approximation locale du noyau du détecteur ; intégration par tranches |
| S'applique à | Faisceau suivant un axe de zone de bas indices et perpendiculaire à la surface de l'échantillon. Nécessite la bibliothèque de calcul native de ReciPro | Toute orientation |
| Déplacements atomiques | Isotropes, anisotropes (tenseurs complets sans valeur principale négative) ou nuls (réseau statique) | Isotropes, anisotropes ou nuls (réseau statique) |

**Auto** choisit **Matrice commune** lorsque les conditions suivantes sont remplies et **Par direction** dans les autres cas. Outre les conditions du tableau, il faut disposer de suffisamment de mémoire. La dimension estimée des matrices doit être au plus de 20 000 et, avec la TDS ou l’EDX, le nombre estimé de vecteurs d'onde transverses à la surface de sortie ne doit pas dépasser 5 000. Si **Couches HOLZ** est aussi sur **Auto**, ReciPro ne retient que les zones de Laue d’ordre supérieur dont l’anneau devrait être visible. Si les matrices deviennent trop grandes et que la limite de diffusion élastique a été étendue automatiquement pour couvrir l'anneau, ReciPro réessaie d'abord avec la limite habituelle. Si nécessaire, il essaie ensuite avec 0 couche. Toute limite de diffusion élastique fixée manuellement est conservée. Si vous choisissez vous-même **Matrice commune** alors que cette méthode est inutilisable, ReciPro en indique la raison et ne lance pas le calcul. La macro `STEM.RunInfo()` indique la méthode utilisée pour l'image affichée.

**Pourquoi de nombreuses directions peuvent partager une matrice.** Dans un cristal parfait, les ondes incidentes dont les vecteurs d'onde transverses diffèrent d'un vecteur du réseau réciproque perpendiculaire au faisceau se mélangent avec le même ensemble d'ondes diffractées. Leurs solutions sont des colonnes différentes d'une même matrice de diffusion et peuvent être calculées ensemble. C'est ce qu'on appelle la diagonalisation par blocs du problème grâce à la symétrie de translation. ReciPro n'obtient que les colonnes nécessaires de la matrice de diffusion, en propageant les ondes à travers le cristal à l'aide de transformées de Fourier rapides (FFT). Il ne construit pas la matrice de structure complète et ne la diagonalise pas. Lorsque la grille des directions d'incidence est alignée sur le réseau réciproque, chaque amplitude nécessaire à l'image est calculée directement, sans interpolation. Pour la théorie et la bibliographie, voir l'[annexe A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Exemple.** Spinelle (MgAl₂O₄) suivant [001] à 200 kV, avec α = 25 mrad et une résolution angulaire de 0,4 mrad : le pas devient 0,388 mrad et la sonde contient 13 289 directions d'incidence, y compris celles du bord dont la cellule de grille n'est qu'en partie dans le diaphragme. Avec 0 couche HOLZ, elles se partagent 256 matrices, soit environ 52 directions chacune, et la symétrie du cristal laisse 45 matrices à résoudre. Chaque matrice contient environ 460 faisceaux ; c'est sa dimension.

Dans cet exemple du spinelle, la limite automatique de diffusion élastique conduit à plus de faisceaux par matrice que les 80 prévus par défaut avec **Par direction**. **Matrice commune** nécessite beaucoup moins de matrices et évite leur diagonalisation. Pour cet exemple avec $B$ = 0,5 Å², une épaisseur de 20 nm et une image en champ clair de 512 × 512 pixels, Matrice commune a pris 2 s sur un PC doté d'un processeur à 16 cœurs (AMD Ryzen 9 9950X) ; Par direction a pris 2 s avec 80 faisceaux et 22 s avec 300 faisceaux. Le rapport dépend du cristal et des conditions, et la précision des images varie aussi avec la méthode et le nombre de faisceaux.

### Précision et limites {#method-accuracy}

!!! warning "Avant de comparer quantitativement les intensités"
    **Auto** choisit les réglages à partir d'estimations de la taille des matrices, de la mémoire requise et de l'amortissement thermique de la diffusion dans les zones de Laue de faible ordre. Il ne vérifie pas la convergence de l'image à l'épaisseur demandée. Contrôlez à la fois l'intensité moyenne et les intensités locales, en particulier si l'échantillon est épais, le demi-angle de convergence grand, les déplacements atomiques faibles ou la période du cristal longue dans la direction du faisceau.

- Sur la grille carrée, les amplitudes sont interpolées entre les directions d'incidence. Cela peut modifier les intensités locales et le contraste, surtout pour les échantillons épais. Sur la grille alignée sur le réseau réciproque, il n'y a pas d'interpolation, et les bords du diaphragme et du détecteur sont pris en compte par leur aire : chaque paire de directions d'incidence est pondérée par la fraction de sa cellule de grille où les deux directions sont dans le diaphragme et, pour l'image élastique, où la direction de sortie est dans le détecteur. Pour Au [001] avec Par direction (200 kV, α = 20 mrad, 10 nm, détecteur 30–100 mrad, Cs = 0), l'erreur de contraste à **Résolution angulaire** égale était inférieure au cinquième de celle de la grille carrée. Pour Si [001] avec Matrice commune (200 kV, α = 10 mrad, 10 nm, Cs = 0, pas de 0,9 mrad), ces poids ont réduit l'erreur de contraste de l'image HAADF de 3 % à 0,1 % et l'erreur sur la moyenne ABF (5–10 mrad) de 0,8 % à 0,01 %.
- Sur la grille carrée, une **Résolution angulaire** grossière représente mal les bords du diaphragme et du détecteur. Sur la grille alignée, les bords sont pris en compte par leur aire, mais les amplitudes restent considérées comme constantes dans chaque cellule. Dans les deux cas, un pas grossier a le plus d'effet pour les détecteurs en champ clair étroits, les échantillons épais et les grandes aberrations.
- Échantillonner les directions d'incidence avec un pas Δθ fait se répéter la sonde calculée avec une période λ/Δθ (6,3 nm pour 0,4 mrad à 200 kV), de même qu'un calcul multislice répète la sonde avec la taille de sa cellule périodique (supercellule). Si l'aberration sphérique, la défocalisation et l'épaisseur de l'échantillon élargissent la sonde jusqu'à un rayon $R$ supérieur à la moitié de cette période, les sondes répétées se chevauchent et interfèrent. Avec les deux méthodes, le contraste peut alors être faux de plusieurs dizaines de pour cent. ReciPro estime $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ pour des angles θ jusqu'à α et des profondeurs z jusqu'à l'épaisseur (Δf < 0 : sous-focalisation). Si le pas est trop grossier, la barre d'état affiche un avertissement ; l'infobulle donne $R$ et le pas nécessaire $\lambda/(2R)$. L'image elle-même n'est pas modifiée. Par exemple, à 200 kV avec Cs = 1 mm, la défocalisation de Scherzer et α = 25 mrad, $R$ vaut environ 14 nm et le pas doit être inférieur à environ 0,09 mrad. À α = 10 mrad (valeur par défaut), $R$ vaut environ 1 nm et 0,4 mrad suffit. Ce qu'il faut changer dépend de ce qui peut l'être :

    - La **Résolution angulaire** n'est qu'un réglage de calcul. Une valeur de $\lambda/(2R)$ ou moins supprime le chevauchement sans changer les conditions ; seul le calcul est plus long.
    - Le demi-angle de convergence α peut être modifié dans l'expérience. S'il dépasse l'angle qui donne la sonde la plus fine pour ce Cs (voir [Demi-angle de convergence recommandé](#recommended-alpha)), la sonde est large dans l'expérience aussi, et l'infobulle le signale. Vérifiez que α correspond à l'expérience.
    - Cs et le rapport entre les angles interne et externe du détecteur sont fixés par l'instrument. Saisissez les valeurs de l'instrument au lieu de les modifier pour éviter l'avertissement.
- Pour vérifier un résultat, gardez la même méthode de calcul, réduisez la valeur de **Résolution angulaire** et comparez l'intensité moyenne, les intensités locales et le contraste. Avec **Matrice commune**, faites varier séparément **Limite de diffusion élastique** et **Couches HOLZ**. Fixez la limite de diffusion élastique pour comparer différents nombres de couches. Avec **Par direction**, augmentez progressivement la valeur d'**Ondes**. Comparez la moyenne de l'image et les intensités aux positions qui vous intéressent. Dans une supermaille, la première zone de Laue qui diffuse de façon appréciable peut être la deuxième ou une zone d’ordre supérieur. Essayez aussi 2 et 3 couches HOLZ.
- Avec **Matrice commune** et un détecteur à grand angle, vérifiez la **Limite de diffusion élastique**. Le calcul omet la diffusion élastique au-delà de cette limite. Si elle est inférieure à l'angle intérieur du détecteur, l'image calculée ne contient que la TDS. Une fraction de TDS de 100 % dans ces conditions ne permet pas de conclure que la diffusion élastique est négligeable dans l'échantillon réel.
- À titre indicatif, choisissez une taille de pixel (**Résolution**) inférieure à $\lambda/(4\sin\alpha)$, soit 25 pm à 200 kV pour α = 25 mrad et 6,3 pm pour α = 100 mrad. Des pixels plus grands ne restituent pas les détails les plus fins que la sonde peut produire et risquent de fausser la moyenne de l'image.
- La troncature des couches HOLZ ou l'approximation utilisée pour la détection de la TDS peuvent produire des intensités négatives, physiquement impossibles. Après application du flou dû à la taille de la source, ReciPro ramène les pixels négatifs à 0 séparément dans l'image élastique et l'image TDS, puis additionne les deux images. Pour chaque composante, la barre d'état affiche un avertissement si le minimum avant correction est inférieur à −10⁻⁸ et si au moins une des deux conditions suivantes est remplie. Sa valeur absolue dépasse 5 % du maximum avant correction, ou l'augmentation de la moyenne dépasse 1 % de la moyenne corrigée. L'infobulle donne les valeurs. Une composante diffuse peut subsister même là où le calcul a ramené la TDS à 0.
- Avec **Matrice commune**, la limitation du nombre de couches HOLZ peut aussi fausser l'intensité élastique totale. Pour un réseau statique, ReciPro vérifie la valeur absolue de l'écart à l'intensité incidente. En présence de vibrations thermiques, il ne contrôle que l'excès par rapport à l'intensité incidente. Un dépassement de 0,5 % pour une seule combinaison de direction incidente et d'épaisseur suffit à déclencher un avertissement. Ce diagnostic ne mesure pas l'erreur sur l'intensité au détecteur. L'absence d'avertissement ne prouve pas la convergence. Si l'infobulle de la barre d'état signale cet écart, faites varier le nombre de couches HOLZ et la limite de diffusion élastique, puis vérifiez la convergence de l'intensité au détecteur.
- Aucune des deux méthodes ne calcule la diffraction des électrons après diffusion diffuse, ce qui peut modifier la distribution angulaire de la TDS. Ni l'augmentation du nombre de faisceaux ou de couches HOLZ, ni un échantillonnage angulaire plus fin ne corrigent cette erreur de modélisation. Le tableau compare **Matrice commune** à un calcul multislice avec phonons gelés (abTEM) pour Si [001] à 200 kV, α = 25 mrad, $B$ = 0,5 Å² et une épaisseur de 40 nm, en moyenne sur 16 positions de sonde. Dans ces conditions, les intensités élastiques moyennes concordaient à 1 % près pour les détecteurs en champ clair et à faible angle. L'accord peut varier d'une position de sonde à l'autre ou pour d'autres échantillons et épaisseurs. Pour le détecteur en champ clair étroit (0–5 mrad), la TDS calculée représentait 39 % de l'intensité diffuse du calcul avec phonons gelés. Dans ce calcul de référence, la composante diffuse représente environ 2 % de l'intensité totale en champ clair.

    | Détecteur (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensité diffuse avec phonons gelés | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

- Avec « Par direction », les intensités des images en champ sombre peuvent différer de plusieurs dizaines de pour cent de celles de « Matrice commune ». Les causes sont l’approximation locale du noyau du détecteur et le nombre limité d’ondes diffractées. Augmenter ce nombre ne réduit qu’une partie de l’écart en HAADF. En LAADF, l’écart ne diminue pas toujours et peut même augmenter. Le tableau donne l’intervalle de l’écart relatif de la moyenne de l’image par rapport à « Matrice commune » (selon [001], 200 kV, α = 10 mrad, $B$ = 0,4–0,7 Å², 10–40 nm, 80–400 ondes diffractées). Ne comparez pas les intensités absolues d’images calculées avec des méthodes différentes.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Détecteur (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### Couches HOLZ {#holz-layers}

Avec 0, le potentiel du cristal est projeté suivant le faisceau et seule la zone de Laue d'ordre zéro est calculée. Avec 1, la première zone de Laue est incluse de chaque côté. **Matrice commune** compte les couches selon le plus petit espacement permis par le centrage du réseau. Ainsi, pour le silicium à faces centrées suivant [110], une couche de chaque côté correspond à `l=±2` dans l'affichage de **Par direction**. À limite de diffusion élastique égale, la dimension des matrices est environ triplée et, dans nos essais, le calcul durait 2 à 11 fois plus longtemps. Le tableau donne le rapport entre la moyenne de l'image avec 0 et celle avec 1 pour huit cristaux suivant [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quartz et spinelle ; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, faisceaux jusqu'à 30 nm⁻¹ dans les deux cas). Ces rapports mesurent la sensibilité au nombre de couches. Ils ne renseignent pas sur l'accord avec l'expérience. La limite de diffusion élastique étant ici d'environ 75 mrad, la colonne 80–250 mrad compare la TDS seule pour 0 et 1 couche. Elle ne permet pas de déterminer l'effet de couches supplémentaires sur les images HAADF qui incluent la diffusion élastique aux grands angles.

| Détecteur (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Moyenne de l'image, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Lorsque les déplacements atomiques sont faibles, négliger la diffusion dans les HOLZ peut conduire à surestimer l'intensité en champ clair. Pour Al₂O₃ avec $B$ = 0,2 Å² et une épaisseur de 40 nm, l'intensité moyenne en champ clair calculée avec 0 couche dépassait de 1,7 % celle obtenue avec 1 couche.

Une seule couche ne suffit pas toujours pour des atomes lourds et de faibles vibrations thermiques. Pour des réseaux statiques suivant [001] à 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm), passer de 1 à 3 couches a modifié la moyenne de l'image de 0,3 % au plus pour Si, 1 % pour GaAs, 4 % pour SrTiO₃ et 7 % pour Au.

**Auto** estime à la fois le pouvoir diffusant de chaque zone de Laue et l'amortissement thermique de la diffusion dans son anneau. Pour le premier, il somme les carrés des modules des coefficients de Fourier du potentiel de diffusion élastique pour les réflexions proches de l'origine de l'espace réciproque. La zone du premier ordre est généralement la principale candidate. Si la maille contient plusieurs répétitions exactes ou approchées de la même structure le long du faisceau, comme dans une supermaille ou une structure ordonnée, les zones de plus faible ordre diffusent peu. **Auto** remonte alors jusqu'à la zone qui contribue le plus à la diffusion.

Pour chaque zone, ReciPro estime la fraction de la diffusion dans l'anneau qui subsiste après amortissement thermique en prenant la moyenne de $\exp(-B G^2/2)$ sur le pourtour de l'anneau. Ici, $G$ est la norme du vecteur de diffusion entre le faisceau incident et l'anneau (nm⁻¹). Le paramètre $B$ est le plus petit paramètre de déplacement isotrope des sites atomiques occupés (nm², 1 Å² = 0,01 nm²). ReciPro calcule cette moyenne pour une incidence suivant l'axe de zone et pour une incidence au bord du cône de convergence, puis retient la plus grande des deux valeurs. Pour les sites à paramètres de déplacement anisotropes, $B G^2$ est remplacé par $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$, où $\mathbf B = 8\pi^2\mathbf U$ est le tenseur de déplacement du site, et la plus grande moyenne parmi tous les sites est retenue.

Une fraction résiduelle supérieure ou égale à 0,2 ne suffit pas à garantir l'inclusion de la zone. ReciPro réduit cette estimation pour les zones peu diffusantes et examine celles dont la valeur corrigée atteint au moins 0,2. Si une zone d'ordre supérieur contribue beaucoup plus que toutes les précédentes réunies, ReciPro peut essayer d'inclure les couches jusqu'à cet ordre. Si aucune zone ne remplit les critères, il retient 0 couche. Si la limite de diffusion élastique est également automatique, il l'étend si possible pour couvrir l'anneau. ReciPro revient à 0 couche si le calcul est trop volumineux ou si aucune grille de directions incidentes ne convient à l'axe de zone. À température ambiante, le choix se porte sur 0 pour de nombreux cristaux. La sélection est empirique. Pour une comparaison quantitative, faites varier tant le nombre de couches que la limite de diffusion élastique.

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

Avec **Matrice commune**, le nombre de directions incidentes de la sonde et leur espacement s’affichent sous **Résolution angulaire** dans le cadre **Options STEM** de la section **Paramètres de simulation**, par exemple `13,289 directions incidentes, pas 0.388 mrad`.

Avec **Par direction**, le nombre de directions incidentes et leur pas s’affichent au même endroit lorsque toutes les réflexions, y compris les réflexions HOLZ, peuvent tomber sur la grille alignée. Sinon, c’est la division de la grille carrée qui s’affiche, accompagnée du nombre de subdivisions recommandé si la case **Calculer les cartes EDX** est cochée, par exemple `Grille : 132² (recommandé : ≥48²)`. La grille dépend de la **Résolution angulaire** et de l’angle de convergence (voir [Échantillonnage angulaire de la sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). En dessous du nombre de subdivisions recommandé, le résidu hermitien en ±q peut dépasser la tolérance et provoquer l’arrêt du calcul. La valeur s’affiche alors en orange et ReciPro demande confirmation avant de lancer le calcul.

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

ReciPro calcule les cartes EDX en même temps que l’image STEM et avec la même [méthode](#calculation-methods). Les deux méthodes intègrent sur l’épaisseur de l’échantillon l’ionisation des couches internes due, à chaque profondeur, aux ondes diffusées élastiquement. L’ionisation par les électrons qui ont subi une diffusion thermique diffuse est ajoutée sous la forme $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Ici, $C(\mathbf R,z)$ est la fraction des électrons qui, pour la position $\mathbf R$ de la sonde, n’ont pas subi de diffusion thermique diffuse jusqu’à la profondeur $z$, et $\mu_{00}$ est l’ionisation par unité de profondeur moyennée sur la maille. On suppose que les électrons diffusés se répartissent uniformément dans la maille. En réalité, une partie d’entre eux reste près des colonnes atomiques ; les intensités restent donc trop faibles pour les échantillons épais contenant des éléments lourds (voir [Comparaison avec py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Matrice commune**

- L’ionisation des couches internes se produit surtout au voisinage des noyaux. L’intensité EDX est donc sensible aux ondes diffusées aux grands angles, d’autant plus que les vibrations thermiques sont faibles. Lorsque le paramètre **Limite de diffusion élastique** est réglé sur **Auto**, ReciPro relève la limite habituelle en fonction de la plus petite valeur de $B$ parmi les sites atomiques occupés (pour des déplacements anisotropes, la plus petite valeur principale dans le plan perpendiculaire au faisceau). La dernière colonne du tableau donne des exemples d’écarts d’intensité moyenne par rapport à un calcul effectué avec une limite encore plus élevée (incidence suivant [001], 200 kV, α = 25 mrad, épaisseur de 5 à 30 nm, paramètre **Couches HOLZ** fixé à 0). L’écart dépend de l’élément, de la couche électronique, de l’épaisseur et des conditions d’éclairement. Il peut être plus grand pour un pixel donné que pour la moyenne de l’image.

    | Valeur minimale de $B$ | Augmentation de la limite pour l’EDX | Limite typique à 200 kV et α = 25 mrad | Écart d’intensité moyenne (signal, rayon de référence) |
    |---|---|---|---|
    | 0,3 Å² ou plus | 10 nm⁻¹ | environ 100 mrad (40 nm⁻¹) | Pour $B$ = 0,5 Å², 0,2 % (SrTiO₃, Sr-K, 50 nm⁻¹) et 0,7 % (Au-L, 65 nm⁻¹) |
    | Strictement entre 0 et 0,3 Å² | 20 nm⁻¹ | environ 126 mrad (50 nm⁻¹) | Pour $B$ = 0,2 Å², 0,3 % (SrTiO₃, Sr-K, 80 nm⁻¹) et 0,8 % (Au-L, 80 nm⁻¹) |
    | 0 (sans vibrations thermiques) | 30 nm⁻¹ | environ 151 mrad (60 nm⁻¹) | 2,4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- Pour $B$ = 0, les intensités EDX convergent lentement. Pour Au [001] à 200 kV et α = 25 mrad, le mode **Auto** a sélectionné 1 couche HOLZ et une limite d’environ 151 mrad (60 nm⁻¹). Nous avons comparé les cartes Au-L et Au-M pour des épaisseurs de 5 et 20 nm à des cartes de référence calculées avec 3 couches HOLZ et une limite d’environ 228 mrad (90 nm⁻¹). En mode **Auto**, les intensités moyennes étaient supérieures de 9,1–24,5 % à celles des cartes de référence. Selon la carte, le plus grand écart absolu entre pixels correspondants représentait 29,1–64,4 % de l’intensité maximale de la carte de référence. Attribuez aux atomes des valeurs réalistes de $B$ avant de calculer les cartes EDX.
- Les réflexions HOLZ influent aussi sur l’intensité EDX, surtout lorsque les vibrations thermiques sont faibles. Pour SrTiO₃ [001] avec $B$ = 0 et une épaisseur de 20 nm (200 kV, α = 25 mrad, limite d’environ 151 mrad), avec 0 couche HOLZ, l’intensité moyenne de Sr-K était environ 35 % plus élevée qu’avec 1 couche. Pour les calculs courants, laissez **Couches HOLZ** sur **Auto**. Pour une analyse EDX quantitative, vérifiez les réglages retenus, puis faites varier séparément le nombre de couches HOLZ et la limite de diffusion élastique pour contrôler la convergence.
- Si la mémoire est insuffisante ou si les matrices risquent d’être trop grandes, ReciPro essaie successivement des limites automatiques plus basses, par pas de 10 nm⁻¹. L’infobulle de la barre d’état en indique les raisons. La macro `STEM.RunInfo()` et les fichiers TIFF enregistrés indiquent la limite retenue et la raison du rejet de la limite immédiatement supérieure. Si la limite redescend à la valeur utilisée sans EDX, l’erreur sur l’intensité EDX moyenne peut dépasser 10 % pour certains cristaux.
- La limite retenue s’applique aussi à l’image STEM calculée simultanément. Par exemple, avec une limite d’environ 75 mrad et un détecteur couvrant 80–250 mrad, seule la TDS contribue à l’image. Si le calcul des cartes EDX porte la limite à environ 100 mrad, l’image inclut aussi la diffusion élastique entre 80 et 100 mrad. Pour comparer des images STEM calculées avec et sans EDX, fixez les mêmes valeurs pour **Méthode**, **Couches HOLZ**, **Limite de diffusion élastique** et **Résolution angulaire**. L’activation de l’EDX peut modifier les réglages choisis par **Auto**.
- ReciPro utilise la distribution de probabilité d’ionisation moyennée sur une période du cristal dans la direction du faisceau. Cette moyenne masque en partie le lien entre la position d’un atome en profondeur et l’intensité de l’onde électronique à cette profondeur. Par rapport à un calcul qui conserve davantage de composantes de Fourier de cette distribution dans la direction du faisceau, l’écart d’intensité moyenne était d’environ 1 à 2 % pour Sr-K dans SrTiO₃ [001] et de l’ordre de 1 % ou moins pour Sr-L dans Sr₂TiO₄ [001], de période 1,26 nm. L’écart augmente lorsque la période est longue et que les atomes lourds n’en occupent qu’une partie. Dans une structure d’essai comportant une seule couche de Pb par période de 1,56 nm, il était d’environ 8 à 12 % pour Pb-L. Chaque valeur est une moyenne sur quatre images, la première à 5 ou 30 nm d’épaisseur, les suivantes à des épaisseurs croissantes par pas d’un quart de période. L’écart peut être plus grand à une épaisseur donnée ou sur une seule colonne atomique. Si la période du cristal le long du faisceau dépasse 1 nm, l’infobulle de la barre d’état le signale.

**Par direction**

- Si le nombre d’ondes diffractées (**Ondes**) est trop faible, le calcul peut sous-estimer l’ionisation des couches internes, qui se produit près des noyaux. Les cartes EDX nécessitent plus d’ondes diffractées que l’image STEM. Pour SrTiO₃ [001] avec $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), l’intensité moyenne de Ti-K était plus faible qu’avec **Matrice commune**. L’écart était d’environ 20 % avec 80 faisceaux et de 10 % avec 160 faisceaux. Pour O-K, la sous-estimation était respectivement d’environ 6 % et 2 %. Ces écarts dépendent de l’élément, de la couche électronique et de l’épaisseur. Ne les utilisez pas comme facteurs de correction. Augmentez le nombre d’ondes diffractées jusqu’à ce que les intensités se stabilisent.
- **Épaisseur de tranche (TDS)** fixe le pas d’intégration en profondeur. L’erreur d’intégration croît à peu près proportionnellement à ce pas. À titre indicatif, l’erreur était d’environ 2 à 3 % pour 1 nm, 4 à 8 % pour 2 nm et 12 à 23 % pour 4 nm (erreur rapportée au maximum d’intensité, SrTiO₃ de 39 nm d’épaisseur). Diviser l’épaisseur de tranche par deux réduit l’erreur de moitié environ et double à peu près le nombre d’opérations nécessaires à l’intégration en profondeur. **Matrice commune** choisit automatiquement les pas d’intégration.

Avec **Par direction** sur la grille carrée, en présence d’aberrations (par exemple Cs = 1 mm avec la défocalisation de Scherzer à α = 25 mrad), la phase d’aberration oscille rapidement sur la grille des directions de la sonde. Même sur une grille fine, ReciPro peut refuser de calculer les cartes STEM-EDX et signaler une erreur *non-Hermitian residual*. Cet arrêt évite des artefacts de discrétisation de quelques pour cent sur les cartes. Diminuez nettement la valeur de **Résolution angulaire**, au prix d’un calcul plus long. En théorie, la moyenne d’une carte EDX sur une période complète du cristal est indépendante des aberrations. Les intensités des colonnes atomiques prises individuellement et la moyenne sur un champ de vue limité en dépendent. Sur la grille alignée sur le réseau réciproque (voir **Résolution angulaire**), il n’y a pas d’interpolation, ce qui évite normalement cette erreur. La carte reste toutefois fausse si le pas est trop grossier pour la sonde (voir la sonde répétée dans [Précision et limites](#method-accuracy)). Vérifiez qu’une valeur plus faible de **Résolution angulaire** donne le même résultat.

Avec les deux méthodes, ReciPro ramène à 0 les valeurs négatives des pixels des cartes EDX. Un avertissement s’affiche dans la barre d’état si l’intensité du pixel le plus négatif dépasse en valeur absolue 5 % de l’intensité maximale ou si la correction augmente l’intensité moyenne de plus de 1 % de la moyenne corrigée. L’infobulle donne les détails pour chaque canal concerné.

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
| **Résolution angulaire** | Le nombre de directions incidentes croît approximativement comme l'inverse du carré du pas angulaire. L'effet sur la durée du calcul dépend de la méthode. |
| **Pixels de l'image (Taille)** | Avec **Par direction**, seule la synthèse finale dans l'espace réel (pixels × nombre de vecteurs $Q$) ; les étapes 1–4 n'en dépendent pas |

---

## Importance du facteur de température

Pour modéliser la diffusion thermique diffuse en HAADF-STEM, indiquez les paramètres de déplacement atomique appropriés pour chaque site (B isotrope ou paramètres anisotropes). Ils déterminent le facteur de Debye–Waller. Utilisez des valeurs connues, tirées par exemple de la littérature. Si la valeur est inconnue, vous pouvez essayer $B \approx 0.5\ \text{Å}^2$. Les sites de déplacement nul ne contribuent pas à la TDS. Si le déplacement est nul sur tous les sites, l'intensité TDS est nulle et l'image HAADF est incorrecte. Une ligne orange apparaît alors dans le cadre des options STEM, **Aucun paramètre de déplacement atomique effectif : calcul sans vibration thermique (TDS = 0). Les images en champ sombre peuvent être bien plus faibles qu'en expérience.** Le calcul reste possible. La ligne disparaît dès qu'un site de taux d'occupation non nul possède un paramètre de déplacement effectif positif. Vérifiez donc vous-même tous les sites.

Le calcul du signal TDS dépend de la [méthode](#calculation-methods) : par défaut, Matrice commune utilise les impulsions individuelles des deux ondes qui interfèrent, et Par direction une approximation locale du noyau du détecteur, moins précise pour les détecteurs étroits, les éléments lourds et les basses tensions d'accélération. Aucune des deux méthodes ne calcule la diffraction après la diffusion diffuse. Consultez [Précision et limites](#method-accuracy) avant d'utiliser des intensités absolues.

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

Les formes normalisées des cartes concordent à 1–2 % pour Ti-K et Sr-L dans la limite mince. Les **totaux** diffèrent de ±10–17 % car les deux codes tirent leurs sections efficaces d'ionisation de sources différentes (Bote–Salvat dans ReciPro, tables du groupe Allen dans py_multislice). Dans ces figures (v4.945), le rapport ReciPro / py_multislice décroît aussi avec l'épaisseur, car cette version ne comptait pas l'ionisation par les électrons diffusés thermiquement. Les versions postérieures à v4.957 l'ajoutent sous forme de contribution uniforme. Sans aberrations et avec « Matrice commune », le rapport des totaux entre 3,91 et 62,48 nm passe de 1,09–0,90 à 1,10–1,06 pour O-K, de 0,94–0,71 à 0,95–0,80 pour Ti-K et de 0,93–0,69 à 0,94–0,82 pour Sr-L. L'accord sur le rapport Ti-K / O-K se dégrade légèrement (à 62,48 nm, 0,75 fois le rapport de py_multislice au lieu de 0,78), car les électrons qui restent près des colonnes de Ti ne sont pas décrits. Pour Au [001] à 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L atteint 0,71 fois la valeur d'un calcul à phonons gelés (0,51 sans cette contribution). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

Le rapport complet, avec les courbes quantitatives et l'analyse en fréquence spatiale, est disponible en PDF : [Comparaison de simulations STEM-EDX par py_multislice et ReciPro (v4.945, jeu de données d'ionisation v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Voir aussi

- [Simulateur HRTEM/STEM (présentation)](index.md)
- [Simulation HRTEM](1-hrtem-simulation.md)
- [Simulation de potentiel](3-potential-simulation.md)
- [Annexe A3.4 — Calcul STEM](../appendix/a3-bloch-wave/stem.md)
