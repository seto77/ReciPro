# Interaction du faisceau

L'**Interaction du faisceau** calcule comment le cristal sélectionné interagit avec un faisceau incident de **rayons X, d'électrons ou de neutrons** : les réflexions autorisées et leurs facteurs de structure, l'atténuation et le transport du faisceau, les facteurs de diffusion atomiques de chaque élément et (pour les rayons X) les raies de fluorescence caractéristiques.

![Interaction du faisceau](../assets/cap-fr-auto/FormBeamInteraction.png)

Sélectionnez le faisceau incident en haut de la fenêtre et lisez les résultats dans les onglets **Réflexions**, **Atténuations & transport**, **Facteurs de diffusion** et **Fluorescence**. Les onglets **X-ray / Electron / Neutron** des figures ci-dessous montrent la fenêtre pour chaque faisceau.

!!! tip "Contexte de physique du solide (Annexe A2)"
    La signification des grandeurs de chaque onglet et leur mode de calcul sont expliqués dans l'**[Annexe A2. Interaction du faisceau (contexte de physique du solide)](appendix/a2-beam-interaction/index.md)**.

!!! note "Données de rayons X et bibliothèque xraylib intégrée"
    La dispersion anomale $f'/f''$, les sauts aux seuils d'absorption, les rendements de fluorescence, $F(q)+S(q)$ et la décomposition photo / Rayleigh / Compton de l'atténuation massique sont évalués avec la bibliothèque **[xraylib](https://github.com/tschoonj/xraylib)** intégrée. Si xraylib n'est pas disponible, ReciPro utilise ses tables internes (atténuation par photoabsorption uniquement, énergies des raies caractéristiques uniquement). Les valeurs indisponibles affichent **N/A** ou restent vides, et la ligne **source** de chaque tableau indique quelles données ont été utilisées.

---

## Raccourcis clavier et souris

Cette fenêtre n'a pas de combinaison de touches particulière. <kbd>F1</kbd> ouvre cette page du manuel.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour toutes les fenêtres en un coup d'œil.

---

## Faisceau et longueur d'onde

![Wave Length Control](../assets/cap-fr-auto/FormBeamInteraction.waveLengthControl.png)

- **Rayons X / Électrons / Neutrons** : le type de faisceau incident.
- Pour les **Rayons X**, le choix de l'**Élément** (matériau de l'anode) et de la raie caractéristique (Kα, etc.) fixe la longueur d'onde de cette raie.
- Les champs **Énergie** (keV pour les rayons X et les électrons, meV pour les neutrons) et **Long. d'onde** (Å ou nm) sont liés ; modifier l'un actualise l'autre.
- **Unit (Å / nm)** change l'unité de longueur utilisée pour les distances d et les grandeurs similaires.
- Changer de faisceau restaure les réglages utilisés en dernier avec ce faisceau. Les réglages initiaux sont Cu Kα pour les rayons X, 200 keV pour les électrons et 25,3 meV (neutrons thermiques). Ils ne sont pas conservés après la fermeture de ReciPro.

Les onglets disponibles et leur contenu dépendent du faisceau :

| Faisceau | Réflexions | Atténuations & transport | Facteurs de diffusion | Fluorescence |
|------|------|------|------|------|
| **Rayons X** | facteurs de structure incl. dispersion anomale | µ/ρ, µ, transmission + seuils d'absorption (vs énergie) | $f(s)$ (Waasmaier–Kirfel ou Temari) ou $F(q)+S(q)$ | raies caractéristiques + bâtons EDX |
| **Électrons** | facteurs de structure électroniques | σ, MFP, \|dE/ds\|, IMFP, parcours (vs énergie) | Peng / Kirkland / 8-Gaussians / Temari | — (masqué) |
| **Neutrons** | facteurs de structure nucléaires | longueurs de diffusion & sections efficaces (pas de courbe d'énergie) | longueurs de diffusion (pas de dépendance en *s*) | — (masqué) |

---

## Onglet Réflexions {#reflections-tab}

Le tableau donne les réflexions du cristal, avec leur **facteur de structure** et leur intensité diffractée. Pour les rayons X, le facteur de structure inclut les termes de **dispersion anomale** $f'/f''$ à l'énergie actuelle. Même sans dispersion anomale, les déphasages dus aux positions atomiques peuvent donner une partie imaginaire (`F_inv`) non nulle.

=== "X-ray"
    ![Réflexions — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Réflexions — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Réflexions — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-reflections.png)

**Options**

- **Intensités de diffraction des poudres (optique de Bragg-Brentano)** : calcule l'intensité relative comme une intensité de diffraction sur poudre (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, où $m$ est la multiplicité, $V$ le volume de la maille, et $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (facteur de Lorentz–polarisation) pour les rayons X ou $L = 1/(\sin 2\theta\,\sin\theta)$ (facteur de Lorentz seul) pour les électrons et les neutrons. Les réflexions que le faisceau ne peut pas atteindre (d < λ/2, 2θ affiché comme ∞) reçoivent une intensité de 0. L'activer active et verrouille aussi les deux options suivantes. Lorsqu'elle est désactivée, $\lvert F\rvert^2$ est affiché.
- **Masquer les plans équivalents** (activé par défaut) : regroupe les plans cristallographiquement équivalents en une seule entrée. La colonne **Mult.** n'est affichée que lorsque cette option est active.
- **Masquer les plans interdits** (activé par défaut) : exclut les plans systématiquement éteints d'après les règles d'extinction.
- **Seuil distance d >** (1 Å par défaut) : exclut les réflexions de distance d plus petite (l'unité de longueur suit la sélection **Unit**). La plus petite valeur acceptée est (a + b + c)/20 de la maille actuelle.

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
| **Int. rel. (%)** | intensité relative, la réflexion la plus forte étant fixée à 100 |
| **Condition** | conditions de réflexion non satisfaites (colonne visible uniquement si *Masquer les plans interdits* est décoché) |
| **i** | l'indice de Miller–Bravais redondant $i=-(h+k)$ (affiché seulement lorsque **Options ▸ Utiliser l'indice de Miller-Bravais (hkil)** est activé dans la fenêtre principale et que le cristal est hexagonal, ou trigonal en axes hexagonaux) |

**Diagramme des pics de diffraction.** Sous le tableau, les mêmes réflexions sont tracées sous forme de motif de bâtons, les pics les plus forts étant étiquetés par leur *hkl*.

- L'axe horizontal peut être **2θ** (angle de diffusion en degrés), **d** (distance entre plans réticulaires) ou **Q** ($= 4\pi\sin\theta/\lambda$, norme du vecteur de diffusion).
- **Log I** bascule l'axe d'intensité entre linéaire et logarithmique ; l'échelle logarithmique révèle les pics faibles.
- Les champs **Plage** définissent les plages horizontale et d'intensité tracées.

---

## Onglet Atténuations & transport

À quelle profondeur le faisceau pénètre dans le matériau et comment il perd de l'énergie. Pour les définitions et les formules, voir [Annexe A2. Atténuation et transport](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Atténuations & transport — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atténuations & transport — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atténuations & transport — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Les boutons radio choisissent la grandeur tracée en fonction de l'énergie des photons (1–60 keV). La ligne verticale marque l'énergie actuelle ; si elle est hors de cette plage, le titre du graphique l'indique, p. ex. *(0,5 keV actuels hors plage)*.

- **µ/ρ** : le coefficient d'atténuation **massique** (cm²/g) — la valeur **totale** avec ses composantes **photo**, **Rayleigh** et **Compton**.
- **µ** : le coefficient d'atténuation **linéaire** $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). L'intensité transmise suit $I = I_0\,e^{-\mu t}$.
- **T %** : la **transmission** $T = e^{-\mu t}$ en pourcentage pour l'épaisseur d'échantillon **t** réglée dans le champ **Épaisseur t** (µm, 100 µm par défaut) ; utile pour juger d'une épaisseur d'échantillon raisonnable.

Le tableau scalaire à gauche liste, à l'énergie actuelle : **µ/ρ (total)**, **µ (linéaire)**, **Longueur d'atténuation** ($1/\mu$), **HVL** (couche de demi-atténuation, $\ln 2/\mu$), **Transmission** à l'épaisseur *t*, **µ_en/ρ** (coefficient d'absorption d'énergie massique), **δ** et **β** de l'indice de réfraction complexe ($n = 1-\delta+i\beta$), l'angle **θc (critique)** de réflexion totale externe et la partie réelle de la densité de longueur de diffusion (**SLD rayons X (Re)**). Le tableau inférieur liste les énergies de **seuil** d'absorption **K** et **L3** ainsi que leurs rapports de **Saut** pour chaque élément.

### Electron

Les boutons radio choisissent la grandeur tracée en fonction de l'énergie du faisceau (1–50 keV ; la vue initiale montre 0–20 keV). Une énergie hors de cette plage est signalée dans le titre du graphique, p. ex. *(200 keV actuels hors plage)*.

- **Tous (normalisés)** : superpose la section efficace élastique, le libre parcours moyen élastique et le pouvoir d'arrêt, chacun remis à l'échelle de son propre maximum.
- **σ élastique (nm²)** : section efficace de diffusion élastique — la probabilité qu'un seul atome diffuse élastiquement l'électron.
- **MFP élastique (nm)** : libre parcours moyen élastique — la distance moyenne entre deux événements de diffusion élastique.
- **|dE/ds| (keV/nm)** : norme du pouvoir d'arrêt — l'énergie perdue par nanomètre parcouru.
- **IMFP (nm)** : libre parcours moyen inélastique — la distance moyenne entre deux événements de diffusion inélastique.
- **Portée CSDA (µm)** : longueur du trajet jusqu'à 0,2 keV dans l'approximation du ralentissement continu.

Le tableau scalaire liste ces valeurs à l'énergie actuelle, ainsi que la longueur d’onde **λ (électron)**, l’énergie du plasma **E plasma** et l'énergie d'excitation moyenne **J**, les **Z, A** moyens et la **portée** de Kanaya–Okayama (une estimation de la profondeur de pénétration). Le tableau par élément donne, pour chaque élément, la fraction atomique et la section efficace élastique σ. Les sections efficaces élastiques utilisent les données **NIST Mott** (50 eV–36 keV) et se rabattent sur le **screened Rutherford** au-dessus de 36 keV.

### Neutron

Pour les neutrons, cet onglet ne présente que des tableaux. Le tableau des grandeurs scalaires donne la longueur de diffusion cohérente moyenne **b̄ (cohérent)**, la **SLD cohérente**, les sections efficaces moyennes de diffusion cohérente, de diffusion incohérente et d'absorption et la section efficace totale moyenne (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), la section efficace macroscopique totale **Σ_total (macro)** et la longueur d'atténuation correspondante (**Long. d'atténuation (1/Σ)**). La section efficace d'absorption est estimée par la loi en 1/v à la longueur d'onde choisie. Un astérisque la signale si l'échantillon contient du Cd, du Sm, de l'Eu ou du Gd, car l'absorption résonante peut rendre cette approximation peu fiable. Le tableau par élément donne **b_coh**, **σ_coh** et la fraction atomique.

---

## Onglet Facteurs de diffusion {#scattering-factors-tab}

Le facteur de diffusion atomique de chaque élément constitutif, tracé dans sa propre couleur en fonction de $s = \sin\theta/\lambda$ (Å⁻¹). Faites glisser la **ligne de curseur verticale** pour lire les valeurs de chaque élément à cette position dans le tableau de gauche.

=== "X-ray"
    ![Facteurs de diffusion — X-ray](../assets/cap-fr-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Facteurs de diffusion — electron](../assets/cap-fr-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Facteurs de diffusion — neutron](../assets/cap-fr-auto/FormBeamInteraction-neutron-scattering.png)

- **Rayons X** propose deux modes **Modèle** : **f(s)**, le facteur de diffusion atomique des rayons X conventionnel (en unités d'électron), et **F(q)+S(q)**, le facteur de forme **cohérent** Rayleigh $F(q)$ avec la fonction de diffusion **incohérente** Compton $S(q)$ (depuis xraylib). Pour **f(s)**, la source peut être **Waasmaier–Kirfel** (par défaut ; atomes neutres Z = 1–98 et certains ions) ou **Temari**. Le tableau liste aussi la source de f(s) (colonne **modèle**) et les termes de dispersion anomale **f'(E)** et **f''(E)** à l'énergie actuelle.
- **Électrons** propose quatre sources : **Peng**, **Kirkland**, **8-Gaussians** et **Temari**. Le tableau montre $f_e(s)$ (nm) et quel **modèle** l'a produit. Seul **Peng** a des paramètres pour les ions. Pour les différences entre les modèles, voir [Annexe A2. Facteurs de diffusion atomiques](appendix/a2-beam-interaction/scattering-factor.md).
- En mode **Neutrons**, les longueurs de diffusion ne dépendent pas de $s$, aussi aucune courbe n'est tracée ; le tableau liste, pour chaque élément, la longueur de diffusion cohérente **b_coh** et ses sections efficaces cohérente / incohérente.
- **Temari** est une table issue d'un calcul de champ auto-cohérent de Dirac complet (Temari dataset-factors v2.0.0, CC-BY-4.0). Elle couvre **uniquement les atomes neutres Z = 1–86**.
- Lorsque la source choisie n'a pas de données pour un élément ou un ion, la courbe est omise et la cellule du tableau reste vide.
- **Déplacement (B)** multiplie chaque facteur par l'amortissement thermique $e^{-B s^2}$ en utilisant le paramètre de déplacement isotrope de chaque atome.

---

## Onglet Fluorescence {#fluorescence-tab}

L'émission de **fluorescence** caractéristique de l'échantillon (faisceau de rayons X uniquement).

![Fluorescence (X-ray)](../assets/cap-fr-auto/FormBeamInteraction-xray-fluorescence.png)

Le diagramme **Raies d'émission EDX (liste de référence ; excitation non prise en compte)** trace les raies caractéristiques (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) de chaque élément sous forme de bâtons à leurs énergies de photons, avec une hauteur proportionnelle au produit fraction atomique × rapport de branchement radiatif × rendement de fluorescence. La section efficace d'excitation et l'efficacité du détecteur ne sont pas modélisées, de sorte que la « raie la plus intense » n'est pas forcément la plus forte d'un spectre mesuré.

Le tableau inférieur liste, par raie, l'élément, le nom de la raie, l'énergie **E keV**, l'intensité relative **I rel.** (la part de cette raie parmi les transitions radiatives qui comblent une lacune de sa couche, en %) et le rendement de fluorescence **ω**. Le tableau scalaire indique le rendement de la couche K **ω_K** de chaque élément, la **raie la plus intense (excit. ignorée)** et la **source** des valeurs : *xraylib (E, I, ω)* lorsque toutes proviennent de xraylib, ou *internal (E only)* pour les énergies des raies issues de la table interne.

---

## Copier dans le presse-papiers

Dans l'onglet **Réflexions**, cliquez sur **Copier**. Dans les autres onglets, faites un clic droit sur le tableau et choisissez **Copier le tableau**. Le tableau est copié sous forme de texte que vous pouvez coller dans un tableur.

---

## Voir aussi

- [Base de données de cristaux](1-crystal-database.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Annexe A2. Interaction du faisceau (contexte de physique du solide)](appendix/a2-beam-interaction/index.md)
