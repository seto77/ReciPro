# A4.1. Symboles des groupes d'espace et diagrammes de symétrie

Cette page explique comment lire le panneau d'identité du groupe d'espace, les onglets **Opérations**/**Propriétés**/**Réglages** et les deux diagrammes au bas d'[Informations de symétrie](../../2-symmetry-information.md). Toute la notation suit les *International Tables for Crystallography* (ITA), Vol. A.

---

## Symboles de Hermann–Mauguin (HM)

Le **symbole de groupe ponctuel** (cadre du haut, *Groupe ponctuel*) décrit la seule symétrie macroscopique du cristal ; le **symbole de groupe d'espace** (cadre du bas, *Groupe d'espace*) ajoute le centrage du réseau et les éventuelles composantes hélicoïdales/de glissement.

### Lettre de réseau

Le symbole de groupe d'espace commence par l'une des sept lettres de réseau standard :

| Lettre | Signification |
|---|---|
| `P` | Primitif |
| `A`, `B`, `C` | Centré sur une face (centrage de la face *bc*, *ac* ou *ab* respectivement) |
| `I` | Centré (un nœud au centre de la maille) |
| `F` | À toutes faces centrées |
| `R` | Rhomboédrique (son propre réseau trigonal ; souvent décrit en *axes hexagonaux*, la maille contenant alors trois nœuds du réseau) |

### Directions de symétrie

Après la lettre de réseau, chaque position du symbole correspond à une **direction de symétrie** fixée par le système cristallin : la direction d'un axe de rotation/hélicoïdal, ou la normale d'un plan miroir/de glissement.

| Système cristallin | 1re position | 2e position | 3e position |
|---|---|---|---|
| Triclinique | *(aucune — seulement `1` ou `-1`)* | | |
| Monoclinique | $[010]$ (axe unique $b$, convention de ReciPro) | | |
| Orthorhombique | $[100]$ | $[010]$ | $[001]$ |
| Quadratique (tétragonal) | $[001]$ | $[100],[010]$ | $[110],[1\bar 10]$ |
| Trigonal / Hexagonal | $[001]$ | $[100],[010],[\bar 1\bar 1 0]$ | $[1\bar 10],[120],[\bar 2\bar 1 0]$ |
| Cubique | $[100],[010],[001]$ | $[111]$ *(et les 3 autres diagonales du volume)* | $[1\bar 10],[110]$ *(et les 4 autres diagonales de faces)* |

Chaque position est remplie selon les règles suivantes :

- Un nombre seul $n$ ($n=1,2,3,4,6$) : un axe de **rotation** d'ordre $n$ le long de cette direction.
- Un axe hélicoïdal $n_p$ (par ex. $2_1$, $4_2$, $6_3$) : une rotation de $360°/n$ *combinée à* une translation de $p/n$ de la période du réseau le long de l'axe. Par exemple, $6_3$ signifie tourner de $60°$ et se décaler d'une demi-arête de maille le long de $c$.
- Une lettre seule ($m,a,b,c,n,d,e$) sans nombre de rotation qui la précède : un **plan miroir ou de glissement** perpendiculaire à cette direction (la signification de la lettre est la même que pour les diagrammes, ci-dessous).
- $n/m$ ou $n_p/m$ : un axe de rotation/hélicoïdal **avec** un miroir perpendiculaire à lui.
- $-n$ (par ex. $-1,-3,-4,-6$) : un axe de **rotoinversion** (tourner de $360°/n$, puis inverser par un point de l'axe). $-1$ seul désigne un centre d'inversion pur ; une rotoinversion binaire ($-2$) équivaut à une réflexion et se note $m$ dans la notation de Hermann–Mauguin.

### Symbole court et symbole complet

Le symbole **court** (celui que l'on cite habituellement) omet les éléments de symétrie impliqués par les autres ; le symbole **complet** explicite chaque direction (champs *Symbole HM (court)* et *Symbole HM (complet)*). Par exemple, le groupe d'espace No. 62 s'écrit $Pnma$ en forme courte et $P\,2_1/n\,2_1/m\,2_1/a$ en forme complète : les trois axes hélicoïdaux $2_1$ sont impliqués par les trois plans de glissement/miroir et le groupe ponctuel $mmm$, si bien que le symbole court les omet. Pour la plupart des groupes d'espace, les deux coïncident.

### Symboles de Schoenflies (SF) et de Hall

Le **symbole de Schoenflies** d'un groupe d'espace (par ex. $D_{2h}^{16}$) est le symbole du groupe ponctuel ($D_{2h}$) muni d'un exposant qui n'est qu'un numéro d'ordre au sein de ce groupe ponctuel ; il n'a aucune signification géométrique.

Le **symbole de Hall** est une notation conçue pour l'informatique : il donne le type de réseau, les opérations génératrices et, si nécessaire, un décalage d'origine. Le symbole définit à lui seul l'ensemble exact des opérations, sans table des settings et des choix d'origine. Des choix de générateurs différents donnent des symboles de Hall différents et tout aussi valables pour le même groupe.

---

## Opérations de symétrie (onglet Opérations)

L'onglet **Opérations** liste chaque opération de symétrie de la position générale pour le setting actuel (y compris celles engendrées par les translations de centrage du réseau) en trois notations :

| Colonne | Exemple | Signification |
|---|---|---|
| Coordonnées | `-y, x-y, z+1/3` | Le triplet de coordonnées $(x,y,z)\mapsto(x',y',z')$, c'est-à-dire l'application affine $x'=Rx+t$ écrite algébriquement (convention ITA/CIF). |
| Seitz | `3+ [111]` | Un symbole compact : ordre et sens de la rotation/hélice (`3+`), direction de l'axe (`[111]`) et — le cas échéant — la translation de l'opération, par ex. `2₁ [001] 0,0,1/2`. Un miroir pur est `m`, l'identité `1`, l'inversion `-1`. |
| Type | `3-fold rotation (3+) [111]` | Une classification en langage clair de l'opération : `Identity`, `Inversion centre at …`, `n-fold rotation`, `nₚ screw axis`, `Mirror plane m`, un `glide plane` de type `a/b/c/n/d`, ou une `rotoinversion` d'ordre `n`, chacune avec sa direction (et, pour le centre d'inversion, sa position). |

---

## Classification en théorie des groupes (onglet Propriétés)

L'onglet **Propriétés** rapporte des classifications standard du groupe d'espace actuel. Aucune d'elles ne requiert de métrique (forme de la maille) ; elles ne dépendent que de la symétrie du type de groupe d'espace.

**Centrosymétrique** — le groupe contient une opération de la forme $\{-I \mid t\}$ (une inversion par le point $t/2$, qui n'est pas nécessairement l'origine). Un centre d'inversion renverse toutes les directions, donc un groupe centrosymétrique ne peut jamais être polaire, et $-I$ a pour déterminant $-1$, donc il ne peut jamais être de Sohncke.

**Groupe de Sohncke (préservant l'orientation)** — la partie matricielle $R$ de *chaque* opération vérifie $\det R=+1$ : le groupe ne contient que l'identité, des translations, des rotations propres et des rotations hélicoïdales, jamais de miroir, de glissement, d'inversion ni de rotoinversion. 65 des 230 types de groupes d'espace sont des groupes de Sohncke. Un cristal d'un seul énantiomère, ou une structure cristalline chirale comme celle du quartz, a nécessairement un groupe de Sohncke.

**Partenaire énantiomorphe** — parmi les 65 types de Sohncke, 11 paires (22 types) ne sont reliées entre elles *que* par une transformation renversant l'orientation : un miroir transforme un membre de la paire en l'autre, et aucun renommage d'axes directs ne le ramène au premier. Les 11 paires sont bâties sur des axes hélicoïdaux de sens opposés :

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

Les $65-22=43$ types de Sohncke restants sont leur propre image miroir (achiraux *en tant que types de groupes d'espace*, même si chaque structure individuelle qui s'y décrit reste, elle, chirale).

**Symmorphique** — avec une origine commune convenable, les représentants de toutes les opérations modulo les translations du réseau (translations de centrage comprises) peuvent avoir une partie translation nulle. 73 des 230 types de groupes d'espace sont symmorphiques. De façon équivalente, il existe dans la maille un point dont le groupe de symétrie de site est isomorphe au groupe ponctuel entier. Le symbole HM standard ne comporte aucune lettre d'axe hélicoïdal ou de plan de glissement. Un changement d'origine peut introduire des parties translation dans les coordonnées, et la combinaison avec des translations du réseau peut produire des rotations hélicoïdales ou des réflexions avec glissement, mais la classification ne change pas.

**Polaire** — indique si une direction $v$ vérifie $Rv=v$ pour la partie matricielle de *chaque* opération (une direction renversée en $-v$ ne compte pas). Le résultat est **aucune** (pas de telle direction), un seul axe $[uvw]$, n'importe quelle direction d'un plan donné, ou **n'importe quelle** direction (seulement pour le groupe ponctuel $1$). Un axe polaire est la direction le long de laquelle une polarisation électrique spontanée est autorisée par la symétrie.

**Famille cristalline, système réticulaire, type de Bravais** — les classifications de l'IUCr pour la symétrie cristalline et les réseaux distinguent 6 **familles cristallines**, 7 **systèmes cristallins**, 7 **systèmes réticulaires** et 14 **types de réseaux de Bravais**. La subtilité est la **famille cristalline hexagonale** : comme **systèmes cristallins**, elle se scinde en *trigonal* et *hexagonal*, mais comme **systèmes réticulaires** en *hexagonal* et *rhomboédrique*. Un groupe d'espace trigonal relève du système réticulaire hexagonal si son réseau est de type $P$, ou du système réticulaire rhomboédrique s'il est centré $R$. Tous les groupes d'espace du système cristallin hexagonal appartiennent au système réticulaire hexagonal. Lorsque le symbole de réseau du repère choisi diffère du type de Bravais standard, les deux sont affichés, p. ex. `oS (oA)`, `mS (mI)`, `aP (aC)`.

**Classe cristalline arithmétique** — l'appariement d'un symbole de groupe ponctuel, orienté par rapport au réseau, avec une lettre de réseau de Bravais, par ex. `4mmP` ; il en existe 73 au total. `3m1` et `31m` sont les deux façons inéquivalentes dont un groupe ponctuel $3m$ peut se placer par rapport à un réseau hexagonal.

**Symétrie de Patterson** — le type de réseau joint à la *classe de Laue* (le groupe ponctuel centrosymétrique obtenu en ajoutant $-1$ au groupe ponctuel du groupe d'espace), sans aucune translation hélicoïdale/de glissement, par ex. `Pmmm` pour les 30 groupes d'espace orthorhombiques à réseau $P$. C'est la symétrie de la fonction de Patterson calculée à partir des *intensités* de diffraction $|F|^2$ dans l'approximation cinématique : une translation de glissement/hélicoïdale change la phase du facteur de structure mais pas $|F|^2$ (les extinctions systématiques et les pics de Harker de la carte de Patterson peuvent toutefois la suggérer). Pour la diffraction électronique dynamique, cela ne tient pas exactement ; voir l'[Annexe A3](../a3-bloch-wave/index.md).

### Propriétés physiques autorisées

Les dernières lignes de l'onglet Propriétés indiquent si une propriété physique macroscopique est **autorisée par la symétrie** pour le groupe ponctuel actuel (d'après Nye, « Physical Properties of Crystals »). Ce n'est qu'une condition nécessaire : la présence de l'effet dans un cristal réel (par exemple une polarisation commutable, c'est-à-dire une vraie ferroélectricité) et son ampleur dépendent de la chimie et de la structure du cristal.

| Propriété | Condition de symétrie | Groupes ponctuels |
|---|---|---|
| Pyroélectrique / ferroélectrique | Polaire (un vecteur polaire de rang 1 — la polarisation spontanée — est autorisé) | les 10 groupes ponctuels polaires |
| Piézoélectrique | Non centrosymétrique **et** groupe ponctuel $\ne 432$ | 20 des 21 groupes ponctuels non centrosymétriques |
| Génération de seconde harmonique ($\chi^{(2)}$ dipolaire électrique de volume) | Même condition que la piézoélectricité (un tenseur polaire de rang 3) | les 20 mêmes groupes ponctuels |
| Activité optique (gyrotropie naturelle) | Les 11 groupes ponctuels ne contenant que des rotations propres, plus quatre autres qui permettent l'activité optique malgré la présence de réflexions ou de rotoinversions | $1,2,3,4,6,222,32,422,622,23,432$ et $m,mm2,\bar4,\bar42m$ — 15 groupes ponctuels au total |

$432$ est le seul groupe ponctuel non centrosymétrique qui interdit à la fois la piézoélectricité et la génération de seconde harmonique (SHG) : sa symétrie de rotation impose la nullité des tenseurs polaires de rang trois correspondants.

### Onglet Réglages

Liste tous les choix d'origine/setting d'axes tabulés qui partagent le numéro IT du groupe d'espace actuel (par ex. les deux choix d'origine de $Fd\bar 3m$, ou les différents choix de maille d'un groupe monoclinique), chacun avec ses symboles HM et Hall.

---

## Diagramme des éléments de symétrie {#symmetry-element-diagram}

![Diagrammes des éléments de symétrie et des positions générales](../../../assets/cap-fr-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

Le diagramme de gauche est le diagramme de symétrie dans le style de l'ITA Vol. A pour le setting actuel, projeté le long de l'axe choisi avec la commande **Direction** (`a`/`b`/`c`).

**Les axes perpendiculaires à la page** sont dessinés comme des symboles ponctuels pleins dont la forme indique l'ordre de rotation. Le nombre et la disposition des petits appendices (« ailettes ») d'un axe hélicoïdal indiquent sa translation et le sens de l'hélice ; $3_1$ et $3_2$, par exemple, sont images miroir l'un de l'autre.

| Symbole | Élément |
|---|---|
| Lentille pleine (ovale pointu) | Axe de rotation d'ordre 2 |
| Lentille pleine avec une ailette | Axe hélicoïdal $2_1$ |
| Triangle plein | Axe de rotation d'ordre 3 |
| Triangle plein avec ailettes | Axe hélicoïdal $3_1$ / $3_2$ |
| Carré plein | Axe de rotation d'ordre 4 |
| Carré plein avec ailettes | Axe hélicoïdal $4_1$ / $4_2$ / $4_3$ |
| Hexagone plein | Axe de rotation d'ordre 6 |
| Hexagone plein avec ailettes | Axe hélicoïdal $6_1 \ldots 6_5$ |
| Petit cercle vide | Centre d'inversion ($-1$) |
| Symbole combiné vide/plein | Axe de rotoinversion ($-3,-4,-6$) |

Des flèches et les symboles associés indiquent la direction et le type des axes inclinés par rapport au plan de la page ou contenus dans ce plan. Dans le système cubique, on trouve par exemple des axes suivant les grandes diagonales $\langle 111\rangle$ du cube et les diagonales $\langle 110\rangle$ de ses faces.

Les **plans perpendiculaires à la page** sont représentés par les types de traits du tableau ci-dessous ; des symboles dans les angles indiquent les plans parallèles à la page. La lettre d'un plan de glissement donne la direction et la longueur du vecteur de glissement. L'axe de projection détermine si ce vecteur est dans le plan de la page.

| Style de ligne | Plan |
|---|---|
| Ligne continue | Plan miroir $m$ |
| Tirets longs | Glissement axial dont la translation est dans le plan de la page ($a$ ou $b$ en projection suivant $c$) |
| Ligne pointillée | Glissement axial dont la translation est parallèle à l'axe de projection ($c$ en projection suivant $c$) |
| Ligne tiret-point | Glissement diagonal $n$ |
| Ligne tiret-point avec flèche | Glissement « diamant » $d$ (translation d'un quart de maille ; n'existe que dans les mailles centrées) |
| Trait mixte à deux points (tiret-point-point) | Double glissement $e$ — deux vecteurs de glissement axiaux perpendiculaires entre eux dans le même plan (n'existe que dans les mailles centrées) |

Une étiquette de hauteur fractionnaire (par ex. `1/4`) à côté d'un symbole donne sa coordonnée le long de l'axe de projection chaque fois que l'élément ne se trouve pas dans le plan de hauteur 0.

!!! note "Groupes cubiques à réseau F : seule une partie de la maille est dessinée"
    Pour les groupes d'espace cubiques centrés $F$, seul le quart supérieur gauche de la maille projetée est dessiné, car le diagramme serait sinon trop dense pour être lisible. Le reste se déduit des translations de centrage et des éléments de symétrie dessinés.

---

## Diagramme des positions générales

Le diagramme de droite trace les positions équivalentes générales, c'est-à-dire l'orbite d'un point générique $(x,y,z)$ sous toutes les opérations du groupe d'espace, dans le style de l'ITA :

- Chaque **cercle** indique la position projetée d'un ou de plusieurs points équivalents par symétrie.
- Une **virgule** à l'intérieur d'un cercle marque une copie engendrée par une opération *de seconde espèce* (miroir, glissement, inversion ou rotoinversion) ; sa chiralité est opposée à celle du point initial.
- Un **cercle scindé** (moitié simple, moitié avec virgule) marque une position où une copie issue d'une opération propre et une copie issue d'une opération impropre se projettent au même point.
- L'étiquette de hauteur à côté d'un cercle (`+`, `−`, `½+`, …) donne la coordonnée fractionnaire suivant l'axe de projection. Par exemple, en projection suivant $c$, `+` désigne $z$, `−` désigne $-z$ et `½+` désigne $z+\tfrac12$.
- (Groupes d'espace cubiques uniquement) de fines lignes auxiliaires relient trois cercles reliés par un axe d'ordre 3 selon une diagonale du volume $\langle111\rangle$.
- Si plusieurs points équivalents de même chiralité coïncident en projection, un cercle ou une moitié de cercle scindé porte plusieurs étiquettes de hauteur. Pour les réseaux cubiques à faces centrées, seul le quart supérieur gauche de la maille projetée est représenté. Le nombre de cercles ne suffit donc pas à déterminer la **multiplicité** de la position générale ; vérifiez-la dans l'onglet [Positions de Wyckoff](../../2-symmetry-information.md).

Si des cercles se superposent et que le diagramme est difficile à lire, modifiez les coordonnées fractionnaires du point $(x,y,z)$ dans les cases **a** / **b** / **c**, à côté du bouton **Copier** des positions générales.

---

## Voir aussi

- [2. Informations de symétrie](../../2-symmetry-information.md) — le guide de la GUI que cette annexe explique.
- [A4.2. Relations groupe–sous-groupe](group-subgroup-relations.md) — réutilise le vocabulaire des symboles de Seitz/types géométriques introduit ici.
- [Annexe A4. Symétrie et groupes d'espace](index.md)
