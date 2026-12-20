# Simulation ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** détermine **quel site occupe un dopant** en mesurant les rendements de rayons X caractéristiques pendant que le cristal est incliné le long d'une rangée systématique, puis en exploitant la dépendance en orientation. Le simulateur ALCHEMI de ReciPro calcule, en direct (forward), la **courbe d'inclinaison (rendement d'ionisation en fonction de l'orientation)** à partir d'une structure cristalline et d'un jeu d'hypothèses de site.

> **Il s'agit d'une fonction en version préliminaire.** La v1 n'effectue qu'un **calcul direct unidimensionnel** ; l'ajustement aux données expérimentales et la carte 2D (2D-HARECXS) ne sont pas implémentés (ces onglets sont masqués). **À la connaissance des auteurs, il n'existe aucun autre simulateur direct ALCHEMI accessible au public.** Lisez [Domaine de validité et limites connues](#domaine-de-validité-et-limites-connues) avant d'exploiter les résultats de façon quantitative.

Ouvrez-le depuis le menu **Options** du [Simulateur de diffraction](index.md) → **Simulateur ALCHEMI...**

Conditions GUI : Source d'onde = Électrons (le cristal, la tension d'accélération et l'orientation proviennent du simulateur de diffraction parent). Avec une autre source, la fenêtre s'ouvre quand même, mais l'affichage de θ_B et **Simuler** ne montrent que l'avis *ALCHEMI est réservé aux électrons. Réglez la source du simulateur de diffraction sur Électron.* <!-- 261105Cl 監査: FormALCHEMI.cs NotElectronNotice (6ae7a85) -->

![Simulateur ALCHEMI](../../assets/cap-fr-auto/FormALCHEMI.png)

La fenêtre présente **les réglages à gauche** (balayage, épaisseur, calcul, canaux d'ionisation, hypothèses de site) et **le résultat à droite** (onglet Courbe).

---

## Ce qui est calculé

Pour chaque direction d'incidence, ReciPro calcule le champ d'onde dans le cristal par la méthode des ondes de Bloch. Pour chaque couple formé d'un site et d'un canal d'ionisation, il intègre analytiquement le rendement d'ionisation par électron incident jusqu'à l'épaisseur $t$. Le rendement est la somme de deux composantes.

- Le **rendement par chenalisation** provient de l'ionisation produite par le champ de Bloch cohérent au niveau des atomes de chaque site. Le calcul utilise les sections efficaces totales d'ionisation du modèle **Bote–Salvat**, les facteurs de forme d'ionisation normalisés des tables DHFS générées par **Temari** (les mêmes que pour [STEM-EDX](../9-hrtem-stem-simulator/2-stem-simulation.md)) et les facteurs de Debye-Waller, qui prennent en compte les déplacements atomiques anisotropes. Cela correspond à l'**approximation du facteur de forme local** d'ICSC (Oxley & Allen 2003).
- La **composante déchenalisée** provient des électrons que l'absorption thermique diffuse retire du champ cohérent. Ils poursuivent leur trajet dans des directions aléatoires et ionisent des atomes dans l'épaisseur restante.

Les formules et les définitions des symboles figurent dans [A3.6. Calcul ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

### Composante déchenalisée

Décochez **Inclure la composante déchenalisée** dans le cadre **Calcul** pour supprimer ce terme. Selon l'épaisseur, il peut représenter plusieurs dizaines de pour cent du rendement total. L'omettre peut exagérer le contraste entre sites après normalisation.

### Grandeur de sortie {#output-quantity}

Pour un canal de couche, la grandeur primaire est le **nombre de lacunes de couche interne créées par électron incident** ; la conversion en photons X (rendement de fluorescence et branchement des raies) n'est pas appliquée. Pour une série de raies X (Kα, Kβ, Lα, Lβ, Mα), listée après les couches sous **Canaux d'ionisation** et décochée par défaut, c'est le **nombre de photons X générés par électron incident** (dans toutes les directions) : les rendements de fluorescence, les cascades Coster–Kronig et radiatives et le branchement des raies de xraylib 4.2.1 sont appliqués, et la cascade Auger n'est pas incluse. **L'auto-absorption des rayons X dans l'échantillon, ainsi que l'efficacité et l'angle solide du détecteur, NE sont appliqués dans AUCUN des deux cas.**

⚠ **Ni les lacunes ni les photons générés ne sont des coups.** Entre les lacunes et une intensité EDX mesurée s'intercalent trois étapes supplémentaires — atomique, échantillon et instrumentale. ReciPro n'en effectue aucune pour un canal de couche, et seulement l'étape 1 (sans la cascade Auger) pour une série de raies.

1. **lacune → photon** : rendement de fluorescence et branchement des raies de la couche
2. **photon → photon sortant de l'échantillon** : auto-absorption des rayons X, qui dépend de la **profondeur à laquelle le photon a été créé** et de l'angle de sortie
3. **photon → coup** : efficacité du détecteur, angle solide et traitement du spectre

L'étape 2 en particulier ne se rattrape pas après coup en multipliant la courbe finie par un unique facteur d'absorption : il faudrait d'abord résoudre le rendement en profondeur. Comparer ces courbes à des intensités mesurées, à des facteurs k ou à des compositions suppose donc d'effectuer en dehors de ReciPro les étapes que ReciPro n'effectue pas : les trois pour un canal de couche et, pour une série de raies, les étapes 2 et 3 ainsi que la cascade Auger de l'étape 1.

La normalisation ICP divise chaque courbe par sa moyenne sur le balayage. Les effets des étapes 1 et 3 et ceux de l'absorption s'annulent lorsqu'ils interviennent comme **facteurs multiplicatifs indépendants de l'orientation**, même pour des raies d'énergies très différentes. Un fond additif ou un recouvrement de pics peut subsister. **L'auto-absorption ne s'annule généralement pas.** La canalisation modifie la répartition en profondeur des lacunes créées. La fraction absorbée varie donc au cours du balayage et son effet persiste après normalisation. Choisir des raies d'énergies proches aide à limiter cet effet résiduel.

---

## Volet gauche : réglages

### Balayage d'inclinaison

| Élément | Description | Défaut |
|---------|-------------|--------|
| **Rangée g = ( h k l )** | Rangée systématique à balayer, donnée par les indices de réflexion $(h\,k\,l)$ de son vecteur du réseau réciproque $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ — et non une direction $[u\,v\,w]$. L'axe d'inclinaison est pris perpendiculaire à la fois au faisceau et à ce $\mathbf{g}$, de sorte que le balayage traverse les conditions de Bragg de cette rangée | (1 0 0) |
| **Plage ±** | Demi-largeur du balayage en inclinaison (mrad). Les avertissements portent sur la largeur totale. Au-delà de 10 mrad, vérifiez la convergence avec la base élargie. Au-delà de 30 mrad, le balayage sort du domaine garanti pour la base fixe de la v1. Le réglage par défaut de ±8 mrad dépasse déjà le premier seuil. | 8 mrad |
| **Points** | Nombre de points de balayage (3–1001) | 101 |

La ligne suivante indique l'angle de Bragg $\theta_B$ de la rangée choisie, la demi-largeur du balayage en unités de $\theta_B$ et le pas d'inclinaison. Vous connaissez ainsi l'étendue réelle du balayage avant de lancer le calcul.

⚠ **La valeur par défaut de ±8 mrad est un point de départ commode, pas un optimum de la littérature.** La revue de Jones (2002) ne prescrit aucune largeur de balayage chiffrée en mrad, et les bornes supérieures citées dans le tableau ci-dessus sont des limites du calcul numérique de la v1, non des recommandations. Jugez plutôt l'étendue en unités de $\theta_B$ (c'est ce qu'indique la ligne sous le tableau) et choisissez-la de sorte que les traits dynamiques que vous voulez comparer tombent à l'intérieur du balayage.

⚠ Pour la condition optimisée en rangée systématique, Jones indique qu'on peut ouvrir le cône d'éclairement jusqu'à **environ l'angle de Bragg**. Il s'agit du **demi-angle de convergence du cône incident**. Le réglage **Étalement angulaire** du cadre **Calcul** attend la largeur à mi-hauteur d'une gaussienne. L'indication de Jones ne constitue **pas** une recommandation pour la demi-largeur du balayage.

### Épaisseur

Donnez le début, la fin et le pas (nm). **Toutes les épaisseurs sont calculées ensemble en une seule exécution** ; le résultat se sélectionne avec la case **Épaisseur** sous la courbe (les boutons fléchés parcourent les épaisseurs calculées ; une valeur saisie est ramenée à la plus proche). Si le début et la fin ne donnent qu'une seule épaisseur, il n'y a rien à sélectionner et la case est désactivée.

Le contraste de site varie fortement — et peut même changer de signe — entre échantillons minces et épais ; vérifiez donc plusieurs épaisseurs avant de conclure. C'est pourquoi le sélecteur d'épaisseur se trouve juste sous la courbe.

### Calcul

| Élément | Description | Défaut |
|---------|-------------|--------|
| **Ondes diffr. max.** | Nombre demandé de faisceaux diffractés par orientation (1–1600). Les ex æquo au seuil de sélection peuvent augmenter le nombre réel. Le calcul utilise l'union des réflexions retenues pour toutes les orientations du balayage. | 120 |
| **Solveur** | Moteur de calcul du problème aux valeurs propres : **Natif** (Eigen C++) ou **Managé** (.NET). Là où le solveur natif est indisponible, le choix est fixé à Managé | Natif |
| **Inclure la composante déchenalisée** | Ajouter ou non la composante déchenalisée ($Y_\text{dech}$ dans [A3.6](../appendix/a3-bloch-wave/alchemi.md)) | activé |
| **Étalement angulaire** | Convolue la courbe avec l'étalement angulaire du faisceau incident : **Aucun** ou **Gaussian** avec une largeur à mi-hauteur en mrad. C'est un post-traitement sur l'axe des orientations, appliqué **avant** la normalisation d'affichage | Aucun |

La limite de saisie de 1600 faisceaux a été choisie en tenant compte de la plage tabulée $s \le 16\ \text{Å}^{-1}$. Lors d'un essai sur β-AlCo, une demande de 1600 faisceaux a donné une borne supérieure d'environ 10,5 Å⁻¹. Dans d'autres conditions, la plage tabulée peut être dépassée. La première ligne du [diagnostic de base](#diagnostic-de-base) sous le graphique indique la borne supérieure estimée pour la base retenue.

### Canaux d'ionisation

La liste indique les couches électroniques et les séries de raies X caractéristiques prises en charge pour les éléments du cristal actuel. Chaque ligne se lit `élément (Z) couche   énergie de seuil   U = surtension`, avec une étiquette entre parenthèses là où la prudence s'impose.

- Les canaux qui **ne peuvent pas être excités** (l'énergie incidente est sous le seuil d'absorption) ou qui sont **hors de la plage d'énergie incidente tabulée** sont listés avec le motif et ne peuvent pas être cochés
- Les canaux dont la surtension $U = E_0/E_\text{seuil}$ est inférieure à 1,2 portent un avertissement, la section efficace y étant moins fiable

### Hypothèses de site

Liste des sites atomiques dont le rendement est calculé séparément, affichés sous la forme `étiquette élément (x, y, z) ×multiplicité Occ occupation`.

⚠ **Dans l'approximation traceur, un canal peut être associé à n'importe quel site.** Associer le canal d'ionisation d'un dopant à la géométrie d'un site hôte (position, ADP, occupation) est l'usage prévu ; restreindre l'association aux éléments identiques serait une erreur. **Toutes les combinaisons** des canaux et sites cochés sont calculées.

### Simuler / Arrêter

**Simuler** lance le balayage. La progression est indiquée dans la barre d'état en cinq étapes (résolution des données d'ionisation → construction de la base union → construction des matrices d'ionisation → résolution des orientations → vérification de la base élargie) ; **Arrêter** interrompt à tout moment. Si la rangée **g** est parallèle au faisceau, le balayage ne peut pas la faire passer par ses conditions de Bragg ; **Simuler** se contente alors d'indiquer cette raison dans la barre d'état. <!-- 261105Cl 監査: FormALCHEMI.cs BuildRequest (732813e) -->

---

## Volet droit : onglet Courbe

Une fois le calcul terminé, une courbe est tracée par couple site × canal. La légende se lit `étiquette de site / canal`. Si le cristal ou la tension d'accélération est modifié ensuite (y compris pendant que la fenêtre est fermée), les courbes, les diagnostics et le choix d'épaisseur sont effacés et la ligne d'état en indique la raison. <!-- 261106Cl 作者の決定 ALCHEMI -->

| Élément | Description |
|---------|-------------|
| **Épaisseur** | Sélectionne l'épaisseur affichée ; les boutons fléchés parcourent les épaisseurs calculées et une valeur saisie est ramenée à la plus proche (rien n'est recalculé) |
| **Normalisation** | **Moyenne du balayage (ICP)** = diviser par la moyenne sur tout le balayage (la grandeur normalement utilisée en ALCHEMI) / **Maximum = 1** / **Brut (par électron)** |
| **Axe X** | Bascule entre **mrad** et **θ_B** (en unités de l'angle de Bragg de la rangée balayée) |
| **Conditions de Bragg** | Trace des traits verticaux en $\theta = n\,\theta_B$ |
| **Exporter en CSV** | Écrit les courbes brutes pour chaque orientation, épaisseur, site et canal dans un fichier CSV ([ci-dessous](#export-csv)) |

⚠ **La normalisation n'est qu'une transformation d'affichage.** La grandeur stockée est le nombre de lacunes créées par électron incident pour un canal de couche et le nombre de photons X générés par électron incident pour une série de raies, et **Maximum = 1 sert uniquement à l'affichage** — il ne doit pas servir de référence ICP.

### Contraste et corrélation

Les dernières lignes de la zone de diagnostic en lecture seule sous la courbe (faire défiler pour la suite ; le texte peut être sélectionné et copié) donnent, par série, le **contraste** $(\max-\min)/\text{moyenne}$ et le **coefficient de corrélation** $r$ par rapport à la première série. Ces indications aident à distinguer les contributions des sites. Deux séries dont $r$ est proche de $+1$ varient de façon similaire avec l'orientation. Il peut alors être difficile de distinguer les contributions des sites à partir de ces seules données.

### Diagnostic de base

Les premières lignes de la zone de diagnostic indiquent l'état de la base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptitude au fit NON évaluée (la v1 ne certifie pas les ajustements quantitatifs d'occupation)
⚠ Experimental : vérifié uniquement face à un code multislice (beta-AlCo [001], 250 keV)
```

- **basis N** donne le nombre de réflexions distinctes retenues pour l'ensemble des orientations du balayage. Les deux nombres entre parenthèses indiquent combien sont retenues au centre du balayage et combien s'y ajoutent pour les autres orientations.
- **s ≤ … Å⁻¹** indique une borne supérieure de l'argument $s$ du facteur de forme, estimée à partir de la plus grande norme des vecteurs du réseau réciproque de la base.
- **expanded-basis** fournit un **indicateur de l'erreur de convergence**. Le nombre demandé de faisceaux par orientation est multiplié par 1,25, puis la base est reconstruite par union des réflexions. Les rendements sont recalculés au point central du balayage et aux deux extrémités. Le diagnostic rapporte le plus grand écart absolu à la plus grande valeur absolue des rendements recalculés, toutes comparaisons confondues.
- **aptitude au fit**. La v1 indique toujours **NON évaluée**. Le diagnostic présente trois limites. Son dénominateur est la
  plus grande valeur absolue des rendements recalculés, toutes comparaisons confondues. Il utilise des rendements non normalisés et peut donner un écart nul si la base retenue
  ne s'agrandit pas effectivement. Certifier l'aptitude à l'ajustement risquerait donc de donner une fausse assurance.
- **Experimental** : chaque exécution porte cette étiquette avec le domaine vérifié, car seul β-AlCo a été contrôlé quantitativement

⚠ **La v1 ne certifie pas les ajustements quantitatifs des taux d'occupation.** Plus la valeur brute affichée est faible, mieux c'est. Elle ne fournit toutefois aucun seuil de validation. Le diagnostic utilise les **rendements non normalisés**. Après division par la moyenne du balayage, les variations de l'ICP peuvent être plus grandes ou plus petites.

D'autres avertissements sont ajoutés sous forme de lignes séparées (chacune précédée de ⚠) dans la zone de diagnostic, dans les situations suivantes.

- **Tension d'accélération de 30 kV inclus à 80 kV exclus**. Dans cet intervalle, la table des facteurs de forme ne garantit pas la couverture de $s$ jusqu'à $16\ \text{Å}^{-1}$. Cette limite reste sans effet tant que les valeurs de $s$ requises par la base restent dans la plage certifiée. Il s'agit d'un **avertissement qui ne bloque pas le calcul**.
- **Troncature du facteur de forme** : là où $F(s)$ au-delà de la plage certifiée a été tronqué à zéro, **la borne d'erreur correspondante $|F| \le \varepsilon$ est affichée numériquement**. Rien n'est extrapolé en silence

---

## Export CSV {#export-csv}

**Exporter en CSV** écrit un tableau au format long précédé d'un en-tête au format `# key: value` (abrégé ci-dessous). L'en-tête est conçu pour que le fichier seul énonce les conditions nécessaires à sa reproduction ; `scan_origin_rotation_matrix` consigne l'orientation du cristal à l'origine du balayage (inclinaison 0) sous forme de matrice de rotation stockée ligne par ligne. <!-- 261105Cl 監査: FormALCHEMI.cs buttonExport_Click の Key("scan_origin_rotation_matrix", ...) -->

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# model: LocalFormFactor (local form-factor approximation; NOT the two-momentum MDFF)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# cell_nm: a 0.808000 b 0.808000 c 0.808000 alpha 90.0000 beta 90.0000 gamma 90.0000 deg
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# processing_order: forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)
# basis: 202 beams (120 centre-only + 82 added by the union), hash 1F3A...
# expanded_basis_max_rel_diff: 9.500e-004
# fit_eligibility: NotEvaluated (v1 does not certify quantitative occupancy fits; raw diagnostic AcceptedForFit=True at tolerance 3e-3)
# occupancy_coupling: Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented
# verification: Experimental. Quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L). ...
# not_modelled: X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, background, specimen thickness distribution, specimen bending
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# site[AlM]: atom indices 0, occupancy from the crystal
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` / `dechannelled` / `total` sont stockés séparément, de sorte que **la contribution de la composante déchenalisée peut être évaluée après coup**. Les colonnes `*_conv` n'apparaissent que si l'étalement angulaire est activé et contiennent les courbes convoluées : le fichier porte donc à la fois le résultat brut reproductible et celui à comparer à une expérience. Les valeurs sont brutes (par électron incident) et ne passent pas par la normalisation d'affichage ; le séparateur décimal est toujours un point.

---

## Domaine de validité et limites connues

« Calculable » et « vérifié quantitativement » sont deux choses différentes. Cette section précise la seconde.

### Pas d'exactitude ±% générale — trois choses à distinguer

ReciPro **ne** donne délibérément **pas** d'exactitude générale du type « occupations de site à ±N % ». La revue de Jones (2002) ne rapporte pas non plus d'erreur d'occupation universelle, et les chiffres publiés de cette forme appartiennent à un système mesuré par une procédure : ils ne sont pas une propriété de la méthode, encore moins de ce simulateur.

Pour juger un résultat, distinguez trois choses différentes.

**Précision** : la reproductibilité du nombre — statistique de comptage, barre d'erreur renvoyée par une régression, dispersion entre répétitions. Un faible résidu d'ajustement, ou un coefficient de corrélation proche de 1, n'établit pas à lui seul que le modèle est juste. Dans le cas discuté par Jones, l'ajout d'une constante libre à l'ajustement en a amélioré la précision sans démontrer une meilleure exactitude.

**Biais de modèle** : l'erreur systématique du calcul direct lui-même — l'absence de corrélation de site du terme déchenalisé, l'approximation du facteur de forme local, l'absence de distribution d'épaisseur et de courbure (tout cela ci-dessous). Cette physique manquante ne diminue pas si l'on accumule plus de coups ou si l'on ajoute des points de balayage. (Agrandir la base est autre chose : cela réduit l'erreur **numérique** de troncature, que le [diagnostic de base](#diagnostic-de-base) rapporte séparément.)

**Vérifications indépendantes** : l'accord avec quelque chose qui ne partage pas les mêmes hypothèses — et il y en a deux niveaux. La comparaison avec une **implémentation** formulée indépendamment (code contre code) éprouve la formulation et la programmation ; c'est ce qui a été fait ici, pour un système. La comparaison avec l'**expérience**, seule à confronter la physique au réel, n'a pas été faite.

### Domaine vérifié quantitativement

La comparaison initiale se limite à **β-AlCo [001] à 250 keV, canaux Al-K, Co-K et Co-L**. Elle repose sur les données de facteurs de forme v3 et un calcul multislice indépendant avec phonons gelés (py_multislice). Les valeurs ci-dessous correspondent respectivement à 2, 4, 10, 20 et 30 nm. Chaque valeur est le rapport entre la racine de la moyenne des carrés des résidus (RMS) et l'amplitude crête à crête de l'ICP de py_multislice.

- **Site Al (colonne légère)**. Pour Al-K, les résidus relatifs valent 3,24, 1,60, 0,40, 0,37 et 0,55 %.
- **Site Co (colonne lourde)**. Ils valent 3,30, 1,09, 6,18, 9,08 et 8,43 % pour Co-K et 4,07, 2,14, 16,52, 11,16 et 4,70 % pour Co-L.

Les autres systèmes, éléments, couches et tensions pris en charge n'ont pas fait l'objet des mêmes vérifications quantitatives.

**Aucune comparaison avec des données expérimentales n'a été effectuée.** La comparaison ci-dessus est une comparaison entre codes, sur $t$ = 2–30 nm. La valeur de 10–19 points citée dans la section suivante est un *diagnostic* servant à isoler la cause de l'écart : ce n'est pas une correction appliquée par le simulateur, et l'accord obtenu après son application n'est pas revendiqué comme une vérification.

### Erreur systématique connue — le terme déchenalisé n'a pas de corrélation de site

Dans la v1, le rendement de la composante déchenalisée dépend du flux cohérent perdu à chaque orientation, sans corrélation avec le site. Il peut réduire la modulation de l'ICP. Une explication possible de l'écart est qu'une partie des électrons diffusés thermiquement se canalise à nouveau, de préférence dans les colonnes lourdes. Pour Co-K à 10, 20 et 30 nm, la fraction effective de fond déduite d'un ajustement à fond constant dépassait la fraction déchenalisée calculée d'**environ 10 à 19 points de pourcentage**.

→ **Dans cette comparaison, les résidus relatifs de Co-K et de Co-L étaient plus élevés à 10, 20 et 30 nm qu'à 2 et 4 nm. Pour Al-K, le résidu relatif restait inférieur à 0,6 % à 10, 20 et 30 nm.** L'introduction d'un modèle de réinjection tenant compte des corrélations avec les sites est reportée à la v1.1 ou à une version ultérieure.

### Non inclus dans le modèle direct

**Une simple convolution par l'élargissement angulaire ne reproduira pas une expérience.** Rien de ce qui suit n'est inclus.

- **Distribution d'épaisseur** et **flexion** de l'échantillon
- **Auto-absorption** des rayons X
- **Efficacité et angle solide du détecteur**
- **Fond continu** (rayonnement de freinage, raies superposées)

L'**étalement angulaire du faisceau incident** (demi-angle de convergence, dérive) *est* modélisé — voir **Étalement angulaire** dans le cadre Calcul — mais la convolution ne remplace aucun des points ci-dessus.

### Raies de basse énergie — là où l'approximation locale est la plus faible {#local-approximation}

La matrice d'ionisation de la v1 est fonction du seul vecteur $G = \mathbf{g}_h - \mathbf{g}_g$ (approximation du facteur de forme local). ICSC indique que cela est raisonnable pour des couches internes fortement liées dont l'émission caractéristique se situe **au-dessus d'environ 3–4 keV** (Oxley & Allen 2003, p. 941).

⚠ **Ce chiffre est un repère empirique et dépendant du modèle, pas un seuil strict — et ReciPro ne s'en sert pas pour rejeter quoi que ce soit.** Les raies situées en dessous sont calculées normalement, et ce sont souvent celles qui intéressent : Al-K est à 1,49 keV et Co-L à 0,79 keV, toutes deux appartenant au jeu β-AlCo utilisé pour la comparaison entre codes ci-dessus.

Cette valeur indique à partir de quand la réduction à un **seul** vecteur $G$ devient insuffisante. En général, plus la perte d'énergie est faible, plus l'ionisation des couches internes par le faisceau d'électrons est délocalisée dans l'espace. La dépendance de $F_c(|G|/2)$ vis-à-vis du transfert de quantité de mouvement **préserve** une portée d'interaction finie. En revanche, l'approximation néglige la dépendance distincte à l'égard des deux transferts de quantité de mouvement, c'est-à-dire la structure non locale de la MDFF complète. Cette structure devient importante quand la délocalisation augmente.

L'énergie de la raie ne suffit pas à certifier un résultat : l'extension spatiale de la couche, l'orientation, l'épaisseur et les vecteurs réciproques réellement exigés par la base interviennent tous. Traitez 3–4 keV comme une invitation à regarder de plus près, non comme une note de réussite. Lorsque le choix existe, comparer des raies d'**énergies voisines** rend les biais de délocalisation des deux plus comparables ; Jones (2002) recommande précisément cela comme première mesure pratique, et comme seconde de préférer une rangée systématique à un axe de zone — c'est la géométrie que calcule la v1 (un axe de zone canalise plus fortement, mais demande une correction de délocalisation plus grande).

⚠ Les basses énergies d'émission souffrent aussi le plus de l'**auto-absorption des rayons X** — l'ampleur dépendant toutefois de la composition de l'échantillon et de ses seuils d'absorption, de la longueur de trajet et de l'angle de sortie, et non de la seule énergie émise. C'est une source d'erreur **distincte**, absolument pas modélisée (voir [Grandeur de sortie](#output-quantity) plus haut), et elle fausse la comparaison avec une expérience indépendamment de ce que fait l'approximation locale.

### Hypothèses du modèle

- **Approximation traceur uniquement** : la superposition linéaire des réponses de site n'est valable que dans la limite diluée où le dopant ne perturbe pas le champ d'onde élastique. La VCA à concentration finie est hors du périmètre de la v1
- **Approximation du facteur de forme local** : la matrice d'ionisation $\mu$ ([A3.6](../appendix/a3-bloch-wave/alchemi.md)) n'est fonction que de $G = \mathbf{g}_h - \mathbf{g}_g$, et non de la MDFF à deux impulsions (Modèle A d'OAR 1999). L'approximation est la plus faible pour les couches K des éléments légers et les seuils de basse énergie — voir [ci-dessus](#local-approximation)
- **Des lacunes pour les canaux de couche, des photons X générés pour les séries de raies** : le rendement de fluorescence et le branchement des raies ne sont appliqués qu'aux séries de raies, sans la cascade Auger
- **Les tensions d'accélération prises en charge vont de 30 à 400 kV.** La couverture complète jusqu'à $s = 16\ \text{Å}^{-1}$ est garantie de 80 à 400 kV. Aux tensions plus basses comprises dans la plage prise en charge, le domaine certifié de $s$ peut être plus restreint.

---

## Voir aussi

- [Simulateur de diffraction (aperçu)](index.md)
- [Simulation CBED](3-cbed-simulation.md)
- [Calcul dynamique (cœur commun)](../appendix/a3-bloch-wave/calculation.md)
- [Simulation STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, qui utilise la même base de données d'ionisation
- [Interaction du faisceau](../3-beam-interaction.md) — données de sections efficaces et de seuils d'absorption
