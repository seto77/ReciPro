# Interaction du faisceau

L'**Interaction du faisceau** décrit comment le cristal sélectionné interagit avec un faisceau incident de **rayons X, d'électrons ou de neutrons**. Pour un rayonnement choisi, elle calcule les réflexions autorisées et leurs facteurs de structure, l'atténuation et le transport du faisceau à travers le matériau, les facteurs de diffusion atomiques de chaque élément et (pour les rayons X) les raies de fluorescence caractéristiques. Le changement du type de rayonnement en haut recalcule tout, de sorte que le même cristal peut être comparé entre les techniques de diffraction et de spectroscopie.

![Interaction du faisceau](../assets/cap-fr-auto/FormBeamInteraction.png)

Le faisceau incident est sélectionné dans le bandeau en haut de la fenêtre ; les quatre onglets en dessous — **Réflexions**, **Atténuations & transport**, **Facteurs de diffusion** et **Fluorescence** — montrent les différents aspects de l'interaction. Chaque section d'onglet ci-dessous montre l'onglet sous les faisceaux **X-ray / Electron / Neutron** (utilisez les onglets dans chaque figure) ; le contenu change nettement selon le faisceau.

!!! tip "Contexte de physique du solide (Annexe A2)"
    La diffusion et la physique du solide sous-jacentes à ces quatre onglets — facteurs de diffusion atomiques, facteur de structure, atténuation et transport du faisceau, et fluorescence — sont expliquées dans **[Annexe A2. Interaction du faisceau (contexte de physique du solide)](appendix/a2-beam-interaction/index.md)**.

!!! note "Données de rayons X et bibliothèque xraylib intégrée"
    De nombreuses grandeurs relatives aux rayons X (dispersion anomale $f'/f''$, la décomposition de la diffusion en $F(q)+S(q)$, la décomposition photo / Rayleigh / Compton de l'atténuation massique, les sauts aux seuils d'absorption et les rendements de fluorescence) sont évaluées avec la bibliothèque **[xraylib](https://github.com/tschoonj/xraylib)** intégrée. Si xraylib n'est pas disponible, ReciPro se rabat sur ses tables internes (atténuation par photoabsorption uniquement, énergies des raies caractéristiques uniquement) et les cellules concernées affichent **N/A** ou restent vides. La ligne **source** de chaque tableau indique quel jeu de données a été utilisé.

---

## Raccourcis clavier et souris

Cette fenêtre n'a pas de combinaison de touches particulière. <kbd>F1</kbd> ouvre cette page du manuel. Dans **Facteurs de diffusion**, **faites glisser** le curseur vertical pour lire les facteurs de diffusion de chaque élément à la position choisie. Pour copier un tableau, cliquez sur **Copier** dans l'onglet **Réflexions**. Dans les autres onglets, faites un clic droit sur le tableau et choisissez **Copier le tableau**.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour toutes les fenêtres en un coup d'œil.

---

## Faisceau et longueur d'onde

Le bandeau supérieur est un **Wave Length Control** partagé avec les autres simulateurs.

![Wave Length Control](../assets/cap-fr-auto/FormBeamInteraction.waveLengthControl.png)

- **Rayons X / Électrons / Neutrons** : les facteurs de diffusion atomiques et la physique de l'interaction diffèrent selon le type de faisceau incident, ils sont donc commutés ici.
- Pour les **Rayons X**, le choix de l'**Element** (matériau de l'anode) et de la raie caractéristique (Kα, etc.) fixe automatiquement la longueur d'onde de ce rayonnement X caractéristique.
- Les champs **Énergie** (keV pour les rayons X et les électrons, meV pour les neutrons) et **Long. d'onde** (Å ou nm) sont liés. Modifier l'un actualise l'autre. Le choix d'une raie X caractéristique fixe les deux valeurs. Le tableau **Réflexions** utilise la longueur d'onde pour calculer 2θ.
- **Unit (Å / nm)** change l'unité de longueur utilisée pour les distances d et les grandeurs similaires.
- Changer de source restaure l'énergie utilisée en dernier avec cette source (pour les rayons X, aussi l'élément et la raie). Une source pas encore utilisée part de Cu Kα pour les rayons X, de 200 keV pour les électrons et de 25,3 meV (neutrons thermiques). Ces valeurs ne sont pas conservées après la fermeture de ReciPro. <!-- 261106Cl 作者の決定 J18 -->

Le faisceau choisi détermine aussi quels onglets et quelles courbes ont un sens :

| Faisceau | Réflexions | Atténuations & transport | Facteurs de diffusion | Fluorescence |
|------|------|------|------|------|
| **Rayons X** | facteurs de structure incl. dispersion anomale | µ/ρ, µ, transmission + seuils d'absorption (vs énergie) | $f(s)$ (Waasmaier–Kirfel ou Temari) ou $F(q)+S(q)$ | raies caractéristiques + bâtons EDX |
| **Électrons** | facteurs de structure électroniques | σ, MFP, \|dE/ds\|, IMFP, parcours (vs énergie) | Peng / Kirkland / 8-Gaussians / Temari | — (masqué) |
| **Neutrons** | facteurs de structure nucléaires | longueurs de diffusion & sections efficaces (pas de courbe d'énergie) | longueurs de diffusion (pas de dépendance en *s*) | — (masqué) |

L'onglet **Fluorescence** est réservé aux rayons X et disparaît pour les faisceaux d'électrons et de neutrons. Pour les neutrons, les graphiques dépendant de l'énergie dans **Atténuations & transport** et **Facteurs de diffusion** sont remplacés par des tableaux par élément. La section efficace d'absorption est estimée à la longueur d'onde choisie.

---

## Onglet Réflexions {#reflections-tab}

Le tableau donne les réflexions permises du cristal, avec leur **facteur de structure** et leur intensité diffractée. Pour les rayons X, le facteur de structure inclut les termes de **dispersion anomale** $f'/f''$ à l'énergie choisie. Même sans dispersion anomale, les déphasages dus aux positions atomiques peuvent donner une partie imaginaire (`F_inv`) non nulle. Changer de faisceau peut modifier les facteurs de structure, les intensités, les intensités relatives et les valeurs de 2θ.

=== "X-ray"
    ![Réflexions — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Réflexions — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Réflexions — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-reflections.png)

**Options**

- **Intensités de diffraction des poudres (optique de Bragg-Brentano)** : calcule l'intensité relative comme une intensité de diffraction sur poudre (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, où $m$ est la multiplicité, $V$ le volume de la maille, et $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (facteur de Lorentz–polarisation) pour les rayons X ou $L = 1/(\sin 2\theta\,\sin\theta)$ (facteur de Lorentz seul, sans terme de polarisation) pour les électrons et les neutrons. Les réflexions que le faisceau ne peut pas atteindre (d < λ/2, 2θ affiché comme ∞) reçoivent une intensité de 0. <!-- 261105Cl 監査: J25 届かない反射の BB 強度は 0 --> Lorsqu'elle est désactivée, l'intensité du facteur de structure $\lvert F\rvert^2$ est affichée. L'activer force également *Masquer les plans équivalents* et *Masquer les plans interdits* et les grise.
- **Masquer les plans équivalents** (activé par défaut) : regroupe les plans cristallographiquement équivalents en une seule entrée. La colonne **Mult.** n'est affichée que lorsque cette option est active.
- **Masquer les plans interdits** (activé par défaut) : exclut les plans systématiquement éteints d'après les règles d'extinction. Lorsque cette option est désactivée, une colonne **Condition** indique la ou les conditions de réflexion qui interdisent chaque plan éteint.
- **Seuil distance d >** (1 Å par défaut) : exclut les réflexions dont la distance d est inférieure à cette valeur (l'unité de longueur suit la sélection **Unit**). La plus petite valeur acceptée est (a + b + c)/20 de la maille actuelle, dans la même unité. <!-- 261105Cl 監査: J8 numericBoxCutoffD.Minimum を表示単位に合わせた -->

Chaque ligne correspond à une réflexion (ou à un groupe de plans équivalents par symétrie) :

| Colonne | Signification |
|------|------|
| **h, k, l** | indices de Miller |
| **Mult.** | multiplicité (nombre de plans équivalents par symétrie) |
| **d (Å)** | distance interréticulaire |
| **q (2π/d)** | norme du vecteur de diffusion |
| **2θ (°)** | angle de diffraction pour la longueur d'onde sélectionnée |
| **F_real** | partie réelle du facteur de structure |
| **F_inv** | partie imaginaire du facteur de structure |
| **\|F\|** | amplitude du facteur de structure ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | intensité du facteur de structure ($\lvert F\rvert^2$) |
| **Rel. Int. (%)** | intensité relative, la réflexion la plus forte étant fixée à 100 |
| **Condition** | conditions de réflexion non satisfaites (colonne visible uniquement si *Masquer les plans interdits* est décoché) |
| **i** | l'indice de Miller–Bravais redondant $i=-(h+k)$ (affiché seulement lorsque **Options ▸ Utiliser l'indice de Miller-Bravais (hkil)** est activé dans la fenêtre principale et que le cristal utilise des axes hexagonaux — hexagonal, ou trigonal hors réglage à axes rhomboédriques) ; **Copier** l'écrit tel qu'affiché <!-- 261105Cl 監査: J9 i 列は表示している値をコピー --> |

**Diagramme des pics de diffraction.** Sous le tableau, les mêmes réflexions sont tracées sous forme de motif de bâtons, les pics les plus forts étant étiquetés par leur *hkl*.

- Le sélecteur d'axe horizontal permet de choisir entre **2θ** (angle de diffusion en degrés), **d** (distance entre plans réticulaires) et **Q** ($= 4\pi\sin\theta/\lambda$, norme du vecteur de diffusion, correspondant à un transfert de quantité de mouvement de norme ℏQ). Les trois options décrivent les mêmes réflexions ; seule l'échelle horizontale change.
- **Log I** bascule l'axe d'intensité entre linéaire et logarithmique. Les intensités de diffraction s'étendent sur plusieurs ordres de grandeur, aussi une échelle logarithmique étire le bas pour révéler les pics faibles qu'une échelle linéaire aplatit contre la ligne de base.
- Les champs **Plage** définissent les plages horizontale et d'intensité tracées.

---

## Onglet Atténuations & transport

À quelle profondeur le faisceau pénètre dans le matériau et comment il perd de l'énergie. Le contenu dépend du faisceau.

=== "X-ray"
    ![Atténuations & transport — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atténuations & transport — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atténuations & transport — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Les boutons radio choisissent le coefficient tracé en fonction de l'énergie des photons (calculé sur 1–60 keV avec un axe d'énergie linéaire ; l'axe vertical est logarithmique pour µ/ρ et µ, et linéaire pour T % ; si l'énergie actuelle est hors de cette plage, le titre du graphique l'indique, p. ex. *(0,5 keV actuels hors plage)*) : <!-- 261106Cl 作者の決定 J5 -->

- **µ/ρ** — le coefficient d'atténuation **massique** (cm²/g) : quotient du coefficient d'atténuation linéaire par la masse volumique (c'est la valeur que l'on trouve dans les tables de référence). Le graphique montre la valeur totale avec ses composantes **photo**, **Rayleigh** et **Compton**.
- **µ** — le coefficient d'atténuation **linéaire** $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹) : il régit la décroissance exponentielle de l'intensité avec la distance parcourue dans le matériau. L'intensité transmise suit $I = I_0\,e^{-\mu t}$, et $1/\mu$ est la distance sur laquelle l'intensité tombe à environ 37 % (1/e).
- **T %** — la **transmission** $T = e^{-\mu t}$ en pourcentage pour l'épaisseur d'échantillon **t** réglée dans le champ **Épaisseur t** (µm, 100 µm par défaut). 100 % = transparent, 0 % = totalement bloqué ; utilisez cela pour juger d'une épaisseur d'échantillon raisonnable à l'énergie actuelle.

La ligne verticale marque l'énergie actuelle. Le tableau scalaire à gauche liste, à l'énergie actuelle : **µ/ρ (total)**, **µ (linéaire)**, **Longueur d'atténuation** ($1/\mu$), **HVL** (couche de demi-atténuation, $\ln 2/\mu$), **Transmission** à l'épaisseur *t*, **µ_en/ρ** (coefficient d'absorption d'énergie massique), le décrément **δ** de la partie réelle de l'indice de réfraction des rayons X par rapport à l'unité et sa partie imaginaire **β** ($n = 1-\delta+i\beta$), l'angle **θc (critique)** de réflexion totale externe et la partie réelle de la densité de longueur de diffusion (**SLD rayons X (Re)**). Le tableau inférieur liste les énergies de **seuil** d'absorption **K** et **L3** ainsi que leurs rapports de **Saut** pour chaque élément.

### Electron

Le sélecteur de grandeur choisit ce qui est tracé en fonction de l'énergie du faisceau (calculé sur 1–50 keV ; la vue initiale montre 0–20 keV ; une énergie hors de cette plage est signalée dans le titre du graphique, p. ex. *(200 keV actuels hors plage)*) : <!-- 261106Cl 作者の決定 J5 -->

- **Tous (normalisés)** — superpose les trois courbes ci-dessous, chacune remise à l'échelle de son propre maximum afin que les formes puissent être comparées sur un seul graphique (lire les valeurs absolues dans le tableau).
- **σ élastique (nm²)** — section efficace de diffusion élastique : la probabilité qu'un seul atome dévie l'électron.
- **MFP élastique (nm)** — libre parcours moyen : la distance moyenne que l'électron parcourt entre deux événements de diffusion élastique.
- **|dE/ds| (keV/nm)** — norme du pouvoir d'arrêt : l'énergie que l'électron perd par nanomètre parcouru.
- **IMFP (nm)** — libre parcours moyen inélastique : la distance moyenne entre les collisions avec perte d'énergie.
- **Portée CSDA (µm)** — longueur du trajet estimée dans l'approximation du ralentissement continu. Dans ReciPro, l'intégration s'arrête à 0,2 keV.

Le tableau scalaire liste la longueur d’onde de l’électron **λ (électron)**, **σ élastique**, **MFP élastique**, **|dE/ds| (perte)**, **IMFP**, l’énergie du plasma **E plasma** et l'énergie d'excitation moyenne **J**, deux **portées** des électrons (l'estimation de profondeur de pénétration de Kanaya–Okayama et la longueur de trajet intégrée CSDA) et les **Z, A** moyens. Le tableau par élément donne, pour chaque élément, la fraction atomique et la section efficace élastique σ. Les sections efficaces élastiques utilisent les données **NIST Mott** (50 eV–36 keV) et se rabattent sur le **screened Rutherford** au-dessus de 36 keV.

### Neutron

Pour les neutrons, cet onglet ne présente que des tableaux. Le tableau des grandeurs scalaires donne la longueur de diffusion cohérente moyenne **b̄ (cohérent)**, la **SLD cohérente**, les sections efficaces moyennes de diffusion cohérente, de diffusion incohérente et d'absorption et la section efficace totale moyenne (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), la section efficace macroscopique totale **Σ_total (macro)** et la longueur d'atténuation correspondante (**Long. d'atténuation (1/Σ)**). La section efficace d'absorption est estimée par la loi en 1/v à la longueur d'onde choisie. Un astérisque accompagne sa valeur moyenne si l'échantillon contient du Cd, du Sm, de l'Eu ou du Gd, car l'absorption résonante peut rendre cette approximation peu fiable. Le tableau par élément donne **b_coh**, **σ_coh** et la fraction atomique.

---

## Onglet Facteurs de diffusion {#scattering-factors-tab}

Le facteur de diffusion atomique de chaque élément constitutif, tracé en fonction de $s = \sin\theta/\lambda$ (Å⁻¹). Chaque élément est dessiné dans sa propre couleur, et la **ligne de curseur verticale** peut être glissée pour lire le facteur de diffusion de chaque élément à cette position dans le tableau de gauche.

=== "X-ray"
    ![Facteurs de diffusion — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Facteurs de diffusion — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Facteurs de diffusion — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-scattering.png)

- Le mode **Rayons X** propose deux modes **Modèle** : **f(s)** trace le facteur de diffusion atomique des rayons X conventionnel (en unités d'électron) ; **F(q)+S(q)** trace le facteur de forme **cohérent** Rayleigh $F(q)$ avec la fonction de diffusion **incohérente** Compton $S(q)$ (depuis xraylib). Le tableau liste aussi les termes de dispersion anomale **f'(E)** et **f''(E)** à l'énergie actuelle, ainsi qu'une colonne **modèle** indiquant de quelle source provient la colonne f(s). Lorsque **f(s)** est sélectionné, une seconde ligne de boutons radio choisit **d'où provient la courbe** : **Waasmaier–Kirfel** (l'ajustement par défaut, qui couvre aussi les ions sur Z = 1–98) ou **Temari**. Elle est grisée pendant l'affichage de **F(q)+S(q)**, car ces deux courbes proviennent de xraylib et n'offrent pas de choix de source.
- Le mode **Électrons** propose quatre sources pour le facteur de diffusion électronique : **Peng**, **Kirkland**, **8-Gaussians** et **Temari**. Le tableau montre $f_e(s)$ (nm) et quel **modèle** l'a produit. **Kirkland** et **8-Gaussians** n'ont pas de paramètres pour les ions : pour les ions, leurs courbes sont donc omises et leurs cellules laissées vides (**Peng** donne des valeurs pour les ions). <!-- 261106Cl 作者の決定 J12 -->
- En mode **Neutrons**, les longueurs de diffusion ne dépendent pas de $s$, aussi aucune courbe n'est tracée ; le tableau liste, pour chaque élément, la longueur de diffusion cohérente **b_coh** et ses sections efficaces cohérente / incohérente.
- **Temari** n'est pas un ajustement mais une table calculée (Temari dataset-factors v2.0.0, CC-BY-4.0, issue d'un calcul de champ auto-cohérent de Dirac complet). Elle couvre **uniquement les atomes neutres Z = 1–86** : les ions et Z = 87–98 n'ont pas d'entrée, leurs courbes sont omises et leurs cellules laissées vides plutôt que remplies avec des valeurs d'atome neutre.
- **Déplacement (B)** multiplie chaque facteur par l'amortissement thermique $e^{-B s^2}$ en utilisant le paramètre de déplacement isotrope de chaque atome.

---

## Onglet Fluorescence {#fluorescence-tab}

Pour un faisceau de rayons X, l'émission de **fluorescence** caractéristique de l'échantillon. (Cet onglet est masqué pour les faisceaux d'électrons et de neutrons.)

![Fluorescence (X-ray)](../assets/cap-fr-auto/FormBeamInteraction-xray-fluorescence.png)

Le diagramme **Raies d'émission EDX (liste de référence ; excitation non prise en compte)** trace les raies caractéristiques (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) de chaque élément sous forme de bâtons à leurs énergies de photons, avec une hauteur proportionnelle au produit fraction atomique × rapport de branchement radiatif × rendement de fluorescence (un aperçu qualitatif de style EDX et une liste de référence : la section efficace d'excitation et l'efficacité du détecteur ne sont pas modélisées, de sorte que la « raie la plus intense » n'est pas forcément la plus forte d'un spectre mesuré). <!-- 261106Cl 作者の決定 J6 --> Le tableau inférieur liste, par raie, l'élément, le nom de la raie, l'énergie **E keV**, l'intensité relative **Rel.I** (la part de cette raie parmi les transitions radiatives qui comblent une lacune de sa couche, en %) et le rendement de fluorescence **ω**. Le tableau scalaire indique le rendement de la couche K **ω_K** de chaque élément, la **raie la plus intense (excit. ignorée)** du spectre et la **source** des valeurs : *xraylib (E, I, ω)* lorsque xraylib est disponible (énergies des raies, intensités relatives et rendements proviennent tous de xraylib), sinon *internal (E only)*. <!-- 261105Cl 監査: FormBeamInteraction.cs (Rel.I = LineRadRate × 100、出典の行, Controls c6d62ed) -->

---

## Copier dans le presse-papiers

Dans l'onglet **Réflexions**, cliquez sur **Copier**. Dans les autres onglets, faites un clic droit sur le tableau et choisissez **Copier le tableau**. Les deux commandes placent le tableau dans le presse-papiers sous forme de texte que vous pouvez coller dans un tableur comme Excel.

---

## Voir aussi

- [Base de données de cristaux](1-crystal-database.md) — définition du cristal dont l'interaction est calculée.
- [Simulateur de diffraction](7-diffraction-simulator/index.md) — simulation de figures de diffraction à l'aide des facteurs de structure.
- [Annexe A2. Interaction du faisceau (contexte de physique du solide)](appendix/a2-beam-interaction/index.md) — la diffusion et la physique du solide derrière chaque onglet.
