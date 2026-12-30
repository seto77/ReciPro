# Simulation ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** détermine **quel site occupe un dopant** en mesurant les rendements de rayons X caractéristiques pendant que le cristal est incliné le long d'une rangée systématique, puis en exploitant la dépendance en orientation. Le simulateur ALCHEMI de ReciPro calcule, en direct (forward), la **courbe d'inclinaison (rendement d'ionisation en fonction de l'orientation)** à partir d'une structure cristalline et d'un jeu d'hypothèses de site.

> **Il s'agit d'une fonction en version préliminaire.** La v1 n'effectue qu'un **calcul direct unidimensionnel** ; l'ajustement aux données expérimentales et la carte 2D (2D-HARECXS) ne sont pas implémentés. **À la connaissance des auteurs, il n'existe aucun autre simulateur direct ALCHEMI accessible au public.** Lisez [Domaine de validité et limites connues](#domaine-de-validité-et-limites-connues) avant d'exploiter les résultats de façon quantitative.

Ouvrez-le depuis le menu **Options** du [Simulateur de diffraction](index.md) → **Simulateur ALCHEMI...**

Conditions GUI : Source d'onde = Électrons (le cristal, la tension d'accélération et l'orientation proviennent du simulateur de diffraction parent). Les autres sources ne peuvent pas être calculées ; l'avis suivant s'affiche : *ALCHEMI est réservé aux électrons. Réglez la source du simulateur de diffraction sur Électron.*

![Simulateur ALCHEMI](../../assets/cap-fr-auto/FormALCHEMI.png)

---

## Ce qui est calculé

Pour chaque direction d'incidence, ReciPro calcule le champ d'onde dans le cristal par la méthode des ondes de Bloch. Pour chaque couple formé d'un site et d'un canal d'ionisation, il obtient le rendement d'ionisation par électron incident jusqu'à l'épaisseur $t$. Le rendement est la somme de deux composantes. Les formules, les définitions et les données figurent dans [A3.6. Calcul ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

- Le **rendement par chenalisation** provient de l'ionisation produite par le champ de Bloch cohérent au niveau des atomes de chaque site, dans l'**approximation du facteur de forme local** d'ICSC (Oxley & Allen 2003).
- La **composante déchenalisée** provient de l'ionisation causée dans l'épaisseur restante par les électrons que la diffusion thermique diffuse a retirés du champ cohérent. On suppose qu'ils se propagent dans des directions aléatoires.

### Composante déchenalisée

Décochez **Inclure la composante déchenalisée** dans le cadre **Calcul** pour supprimer ce terme. Selon l'épaisseur, il peut représenter plusieurs dizaines de pour cent du rendement total ; l'omettre peut donc exagérer le contraste entre sites après normalisation.

### Grandeur de sortie {#output-quantity}

La grandeur de sortie dépend du type de canal choisi sous **Canaux d'ionisation**.

- **Couche** : le **nombre de lacunes de couche interne créées par électron incident**.
- **Série de raies X** (Kα, Kβ, Lα, Lβ, Mα ; décochée par défaut) : le **nombre de photons X générés par électron incident** (dans toutes les directions). Les rendements de fluorescence, les cascades Coster–Kronig et radiatives et le branchement des raies de xraylib 4.2.1 sont appliqués. La cascade Auger n'est pas incluse.

⚠ **Ni l'un ni l'autre n'est un nombre de coups.** Trois étapes les séparent d'une intensité EDX mesurée. Pour une couche, aucune de ces étapes n'est calculée ; pour une série de raies, les étapes 2 et 3 et la cascade Auger de l'étape 1 ne le sont pas. Tenez-en compte séparément lorsque vous comparez à des intensités mesurées, à des facteurs k ou à des compositions.

1. **lacune → photon** : rendement de fluorescence et branchement des raies de la couche
2. **photon → photon sortant de l'échantillon** : auto-absorption des rayons X. Elle dépend de la **profondeur à laquelle le photon a été créé** et de l'angle de sortie ; multiplier la courbe finie par un unique facteur d'absorption ne la corrige donc pas
3. **photon → coup** : efficacité du détecteur, angle solide et traitement du spectre

La normalisation ICP divise chaque courbe par sa moyenne sur le balayage. Les **facteurs multiplicatifs indépendants de l'orientation** s'annulent alors, même pour des raies d'énergies très différentes. Un fond additif ou un recouvrement de pics peut subsister. **L'auto-absorption ne s'annule généralement pas** : la chenalisation modifie la répartition en profondeur des lacunes créées, et la fraction absorbée varie donc au cours du balayage. Choisir des raies d'énergies proches peut réduire l'écart dû à cet effet.

---

## Volet gauche : réglages

### Balayage d'inclinaison

| Élément | Description | Défaut |
|---------|-------------|--------|
| **Rangée g = ( h k l )** | Rangée systématique à balayer, donnée par les indices de réflexion $(h\,k\,l)$ de son vecteur du réseau réciproque $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (et non une direction $[u\,v\,w]$). Le cristal est incliné autour de l'axe perpendiculaire à la fois au faisceau et à $\mathbf{g}$, de sorte que le balayage traverse les conditions de Bragg de cette rangée | (1 0 0) |
| **Plage ±** | Demi-largeur du balayage en inclinaison (mrad). Si la largeur totale du balayage dépasse 10 mrad, vérifiez la convergence avec expanded-basis dans le [diagnostic de base](#diagnostic-de-base). Au-delà d'une largeur totale de 30 mrad, le balayage sort du domaine d'exactitude garanti par la v1 | 8 mrad |
| **Points** | Nombre de points de balayage (3–1001) | 101 |

La ligne suivante indique l'angle de Bragg $\theta_B$ de la rangée choisie, la demi-largeur du balayage en unités de $\theta_B$ et le pas d'inclinaison.

⚠ **La valeur par défaut de ±8 mrad est un point de départ commode, pas un optimum.** Choisissez l'étendue en unités de $\theta_B$ de sorte que les traits que vous voulez comparer tombent à l'intérieur du balayage. L'indication de Jones (2002) selon laquelle on peut ouvrir l'éclairement jusqu'à **environ l'angle de Bragg** porte sur le **demi-angle de convergence du cône incident**. Ce n'est **pas** une recommandation pour la demi-largeur du balayage.

### Épaisseur

Donnez le début, la fin et le pas (nm). **Toutes les épaisseurs sont calculées ensemble en une seule exécution.** La case **Épaisseur** sous la courbe choisit celle qui est affichée.

Le contraste de site varie fortement — et peut même changer de signe — entre échantillons minces et épais ; vérifiez donc plusieurs épaisseurs avant de conclure.

### Calcul

| Élément | Description | Défaut |
|---------|-------------|--------|
| **Ondes diffr. max.** | Nombre demandé de faisceaux diffractés par orientation (1–1600). Les ex æquo au seuil de sélection sont inclus. Le calcul utilise l'union des réflexions retenues pour toutes les orientations du balayage. | 120 |
| **Solveur** | Moteur de calcul du problème aux valeurs propres : **Natif** (Eigen C++) ou **Managé** (.NET). Là où le solveur natif est indisponible, le choix est fixé à Managé | Natif |
| **Inclure la composante déchenalisée** | Ajouter ou non la [composante déchenalisée](#composante-déchenalisée) | activé |
| **Étalement angulaire** | Convolue la courbe avec l'étalement angulaire du faisceau incident le long de l'axe d'inclinaison : **Aucun** ou **Gaussian** avec une largeur à mi-hauteur en mrad. Appliqué **avant** la normalisation d'affichage | Aucun |

Les facteurs de forme d'ionisation sont tabulés pour $s \le 16\ \text{Å}^{-1}$. La première ligne du [diagnostic de base](#diagnostic-de-base) indique la borne supérieure de $s$ estimée pour les réflexions retenues.

### Canaux d'ionisation

La liste indique les couches électroniques et les séries de raies X caractéristiques des éléments du cristal actuel sous la forme `élément (Z) couche   énergie de seuil   U = surtension`, avec une étiquette entre parenthèses là où la prudence s'impose.

- Les canaux qui **ne peuvent pas être excités** (l'énergie incidente est sous le seuil d'absorption) ou qui sont **hors de la plage d'énergie incidente tabulée** ne peuvent pas être cochés
- Les canaux dont la surtension $U = E_0/E_\text{seuil}$ est inférieure à 1,2 portent un avertissement, la section efficace y étant moins fiable

### Hypothèses de site

Liste des sites atomiques dont le rendement est calculé séparément, affichés sous la forme `étiquette élément (x, y, z) ×multiplicité Occ occupation`.

⚠ **Dans l'approximation traceur, un canal peut être associé à n'importe quel site.** Pour supposer qu'un dopant occupe un site hôte, associez le canal d'ionisation du dopant à la géométrie de ce site (position, ADP, occupation). Les éléments du canal et du site n'ont pas besoin de coïncider. **Toutes les combinaisons** des canaux et sites cochés sont calculées.

### Simuler / Arrêter

**Simuler** lance le balayage et **Arrêter** l'interrompt. La progression est affichée dans la barre d'état. Si la rangée **g** est parallèle au faisceau, l'axe d'inclinaison est indéfini et le balayage ne peut pas être calculé.

---

## Volet droit : onglet Courbe

Une courbe est tracée par couple site × canal. La légende se lit `étiquette de site / canal`. Si le cristal ou la tension d'accélération est modifié ensuite, les courbes et les diagnostics sont effacés.

| Élément | Description |
|---------|-------------|
| **Épaisseur** | Sélectionne l'épaisseur affichée parmi celles calculées. Les boutons fléchés les parcourent et une valeur saisie est ramenée à la plus proche. Désactivée lorsqu'une seule épaisseur a été calculée |
| **Normalisation** | **Moyenne du balayage (ICP)** = diviser par la moyenne sur tout le balayage (la grandeur normalement utilisée en ALCHEMI) / **Maximum = 1** / **Brut (par électron)** |
| **Axe X** | Bascule entre **mrad** et **θ_B** (en unités de l'angle de Bragg de la rangée balayée) |
| **Conditions de Bragg** | Trace des traits verticaux en $\theta = n\,\theta_B$ |
| **Exporter en CSV** | Écrit les courbes brutes pour chaque orientation, épaisseur, site et canal dans un fichier CSV ([ci-dessous](#export-csv)) |

⚠ **La normalisation n'est qu'une transformation d'affichage.** Le fichier CSV contient les valeurs par électron incident ([Grandeur de sortie](#output-quantity)). Pour obtenir l'ICP, divisez chaque courbe par sa moyenne sur tout le balayage. **Maximum = 1 sert uniquement à l'affichage.**

### Contraste et corrélation

Les dernières lignes de la zone de diagnostic sous la courbe donnent, par série, le **contraste** $(\max-\min)/\text{moyenne}$ et le **coefficient de corrélation** $r$ par rapport à la première série. Ils indiquent si les sites peuvent être distingués à partir des courbes d'inclinaison : deux séries dont $r$ est proche de $+1$ varient de façon similaire avec l'orientation, ce qui rend les contributions des sites difficiles à distinguer à partir de ces seules données.

### Diagnostic de base

Les premières lignes de la zone de diagnostic indiquent l'état de la base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptitude au fit NON évaluée (la v1 ne certifie pas les ajustements quantitatifs d'occupation)
⚠ Experimental : vérifié uniquement face à un code multislice (beta-AlCo [001], 250 keV)
```

- **basis N** donne le nombre de réflexions utilisées dans le calcul (celles retenues au centre du balayage plus celles ajoutées par les autres orientations).
- **s ≤ … Å⁻¹** indique une borne supérieure de l'argument $s$ du facteur de forme, estimée à partir des réflexions retenues.
- **expanded-basis** donne l'écart obtenu lorsque les rendements sont recalculés au point central du balayage et aux deux extrémités avec 1,25 fois le nombre demandé de faisceaux (plus grand écart absolu divisé par la plus grande valeur absolue des rendements recalculés). C'est un **indicateur de l'erreur de convergence** ; plus il est faible, mieux c'est. Il utilise des rendements non normalisés : les variations de l'ICP peuvent donc être plus grandes ou plus petites.
- **aptitude au fit** indique toujours **NON évaluée**. **La v1 ne certifie pas les ajustements quantitatifs des taux d'occupation.** La valeur expanded-basis peut manquer des variations relatives de signaux faibles, et elle peut ne montrer aucun écart parce que la base retenue ne s'est pas réellement agrandie ; elle ne permet donc pas de certifier l'aptitude d'un résultat.
- **Experimental** : chaque exécution porte cette étiquette, car seul β-AlCo a été contrôlé quantitativement

Dans les situations suivantes, des lignes d'avertissement précédées de ⚠ sont ajoutées.

- **Tension d'accélération de 30 kV inclus à 80 kV exclus** : la table des facteurs de forme ne garantit pas la couverture de $s$ jusqu'à $16\ \text{Å}^{-1}$. Cette limite reste sans effet tant que les valeurs de $s$ requises restent dans la plage certifiée, et **le calcul se poursuit**
- **Troncature du facteur de forme** : là où $F(s)$ au-delà de la plage certifiée a été tronqué à zéro, **la borne d'erreur correspondante $|F| \le \varepsilon$ est affichée numériquement**

---

## Export CSV {#export-csv}

**Exporter en CSV** écrit un en-tête au format `# key: value` (abrégé ci-dessous) suivi d'un tableau comportant une ligne par combinaison d'orientation, d'épaisseur, de site et de canal. L'en-tête contient toutes les conditions nécessaires pour reproduire le calcul.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (rendement par chenalisation) / `dechannelled` (composante déchenalisée) / `total` sont des valeurs par électron incident avant la normalisation d'affichage. Les colonnes `*_conv` n'apparaissent que si l'étalement angulaire est activé et contiennent les valeurs convoluées. Le séparateur décimal est toujours un point.

---

## Domaine de validité et limites connues

### Pas d'exactitude ±% générale — trois choses à distinguer

ReciPro **ne** donne **pas** d'exactitude générale du type « occupations de site à ±N % ». Les erreurs d'occupation publiées appartiennent à un système mesuré par une procédure ; elles ne mesurent ni l'exactitude d'ALCHEMI en général, ni celle de ce simulateur. Pour juger un résultat, distinguez trois choses.

- **Précision** : la reproductibilité du nombre lorsque la mesure et l'analyse sont répétées. Un faible résidu d'ajustement, ou un coefficient de corrélation proche de 1, n'établit pas à lui seul que le modèle est juste.
- **Biais de modèle** : l'erreur systématique due aux hypothèses et aux approximations du modèle (voir ci-dessous). Elle ne diminue pas si l'on accumule plus de coups ou si l'on ajoute des points de balayage. Inclure davantage de réflexions ne réduit que l'erreur **numérique** de troncature, que le [diagnostic de base](#diagnostic-de-base) rapporte.
- **Vérifications indépendantes** : la comparaison avec un calcul formulé indépendamment éprouve la formulation et la programmation ; la comparaison avec l'expérience éprouve la physique. Seule la première a été faite ici, pour un cristal.

### Domaine vérifié quantitativement

**β-AlCo [001] à 250 keV, canaux Al-K / Co-K / Co-L** uniquement. Le tableau donne la comparaison initiale (données de facteurs de forme v3) avec un calcul multislice avec phonons gelés (py_multislice). Chaque valeur est le résidu RMS de l'ICP divisé par l'amplitude crête à crête de l'ICP de py_multislice (%).

| Canal | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (site Al, colonne légère) | 3,24 | 1,60 | 0,40 | 0,37 | 0,55 |
| Co-K (site Co, colonne lourde) | 3,30 | 1,09 | 6,18 | 9,08 | 8,43 |
| Co-L (site Co, colonne lourde) | 4,07 | 2,14 | 16,52 | 11,16 | 4,70 |

Les autres systèmes, éléments, couches et tensions n'ont pas fait l'objet des mêmes vérifications quantitatives. **Aucune comparaison avec des données expérimentales n'a été effectuée.**

### Erreur systématique connue — le terme déchenalisé n'a pas de corrélation de site

Dans la v1, la composante déchenalisée n'a pas de corrélation avec le site. En réalité, on s'attend à ce qu'une partie des électrons diffusés thermiquement soit de nouveau chenalisée, **de préférence dans les colonnes lourdes**. C'est une cause possible des résidus plus élevés de Co-K et de Co-L à partir de 10 nm dans la comparaison. Pour Co-K à 10, 20 et 30 nm, la fraction de fond déduite d'un ajustement à fond constant dépassait la fraction déchenalisée calculée d'**environ 10 à 19 points de pourcentage**. Ce chiffre est un diagnostic ; le simulateur ne l'applique pas comme correction.

### Non inclus dans le modèle direct

Rien de ce qui suit n'est inclus. La convolution par l'**Étalement angulaire** du cadre **Calcul** (étalement angulaire du faisceau incident dû au demi-angle de convergence ou à la dérive) n'y supplée pas.

- **Distribution d'épaisseur** et **flexion** de l'échantillon
- **Auto-absorption** des rayons X
- **Efficacité et angle solide du détecteur**
- **Fond continu** (rayonnement de freinage, raies superposées)

### Raies de basse énergie — là où l'approximation locale est la plus faible {#local-approximation}

La matrice d'ionisation de la v1 est fonction du seul vecteur $G = \mathbf{g}_h - \mathbf{g}_g$ (approximation du facteur de forme local). Une portée d'interaction finie **est** conservée, mais pas la dépendance distincte à l'égard des deux transferts de quantité de mouvement. En général, plus la perte d'énergie est faible, plus l'ionisation des couches internes est délocalisée, et plus l'erreur de cette approximation tend à augmenter.

ICSC indique que l'approximation est raisonnable pour des couches internes fortement liées dont l'émission caractéristique se situe **au-dessus d'environ 3–4 keV** (Oxley & Allen 2003, p. 941). C'est un repère empirique et dépendant du modèle ; l'exactitude dépend aussi de l'extension spatiale de la couche, de l'orientation, de l'épaisseur et des vecteurs réciproques inclus. Les raies situées en dessous sont calculées normalement (Al-K, à 1,49 keV, et Co-L, à 0,79 keV, figurent toutes deux dans la comparaison ci-dessus), mais elles demandent une attention particulière.

Lorsque le choix existe, comparer des raies d'**énergies voisines** peut réduire l'écart entre leurs biais de délocalisation. Jones (2002) le recommande, de même que de préférer une rangée systématique, géométrie que calcule la v1, à un axe de zone, qui demande une correction de délocalisation plus grande.

⚠ Les raies de basse énergie souffrent aussi fortement de l'**auto-absorption des rayons X**. C'est une source d'erreur **distincte**, qui n'est pas modélisée (voir [Grandeur de sortie](#output-quantity)).

### Hypothèses du modèle

- **Approximation traceur uniquement** : la superposition linéaire des réponses de site n'est valable que dans la limite diluée où le dopant ne perturbe pas le champ d'onde élastique. La VCA à concentration finie n'est pas prise en charge
- **Approximation du facteur de forme local** : la MDFF à deux impulsions n'est pas utilisée. L'approximation est la plus faible pour les couches K des éléments légers et les seuils de basse énergie — voir [ci-dessus](#local-approximation)
- **Tension d'accélération** : la couverture complète de la table des facteurs de forme jusqu'à $s = 16\ \text{Å}^{-1}$ est garantie pour **80–400 kV**. Le calcul est aussi possible de 30 kV inclus à 80 kV exclus

---

## Voir aussi

- [Simulateur de diffraction (aperçu)](index.md)
- [Simulation CBED](3-cbed-simulation.md)
- [Calcul dynamique (cœur commun)](../appendix/a3-bloch-wave/calculation.md)
- [Simulation STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, qui utilise la même base de données d'ionisation
- [Interaction du faisceau](../3-beam-interaction.md) — données de sections efficaces et de seuils d'absorption
