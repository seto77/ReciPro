# A4.1. Symboles des groupes d'espace et diagrammes de symétrie

Cette page explique tout ce qui est affiché dans la moitié supérieure d'[Informations de symétrie](../../2-symmetry-information.md) (le panneau d'identité du groupe d'espace et les onglets **Opérations**/**Propriétés**/**Réglages**), ainsi que les deux diagrammes schématiques au bas de la fenêtre. Toute la notation suit les *International Tables for Crystallography* (ITA), Vol. A.

---

## Symboles de Hermann–Mauguin (HM)

Un symbole de Hermann–Mauguin comporte deux niveaux : le **symbole de groupe ponctuel** (cadre du haut, *Groupe ponctuel*) décrit la seule symétrie macroscopique du cristal, et le **symbole de groupe d'espace** (cadre du bas, *Groupe d'espace*) ajoute le centrage du réseau et les éventuelles composantes hélicoïdales/de glissement.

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

Après la lettre de réseau, chaque position restante du symbole correspond à une **direction de symétrie** — une direction du cristal le long de laquelle se trouve un axe de rotation/hélicoïdal, et/ou perpendiculairement à laquelle se trouve un plan miroir/de glissement. Les directions physiques auxquelles ces positions se réfèrent, et leur ordre, sont fixés par le système cristallin :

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
- Un axe hélicoïdal $n_p$ (par ex. $2_1$, $4_2$, $6_3$) : une rotation de $360°/n$ *combinée à* une translation de $p/n$ de la période du réseau le long de l'axe. Par exemple $2_1$ (un « axe hélicoïdal binaire ») signifie tourner de $180°$ **et** se décaler d'une demi-arête de maille le long de l'axe ; $6_3$ signifie tourner de $60°$ et se décaler d'une demi-arête le long de $c$.
- Une lettre seule ($m,a,b,c,n,d,e$) sans nombre de rotation qui la précède : un **plan miroir ou de glissement** perpendiculaire à cette direction (la signification de la lettre est la même que pour les diagrammes, ci-dessous).
- $n/m$ ou $n_p/m$ : un axe de rotation/hélicoïdal **avec** un miroir perpendiculaire à lui (les deux éléments partagent la même direction, l'un le long de l'axe et l'autre en travers).
- $-n$ (par ex. $-1,-3,-4,-6$) : un axe de **rotoinversion** (tourner de $360°/n$, puis inverser par un point de l'axe). $-1$ seul désigne un centre d'inversion pur ; une rotoinversion binaire ($-2$) équivaut à une réflexion et se note $m$ dans la notation de Hermann–Mauguin.

### Symbole court et symbole complet

Le symbole HM **court** (celui que l'on cite habituellement) omet les éléments de symétrie déjà impliqués par ceux qui sont écrits ; le symbole **complet** explicite chaque direction. Par exemple, le groupe d'espace No. 62 s'écrit $Pnma$ en forme courte et $P\,2_1/n\,2_1/m\,2_1/a$ en forme complète — les trois axes hélicoïdaux $2_1$ sont impliqués par les trois plans de glissement/miroir joints au groupe ponctuel $mmm$ du groupe d'espace, si bien que le symbole court les omet. Les champs *Symbole HM (court)* et *Symbole HM (complet)* de ReciPro affichent les deux ; pour la plupart des groupes d'espace ils coïncident.

### Symboles de Schoenflies (SF) et de Hall

Le **symbole de Schoenflies** (par ex. $D_{2h}^{16}$) nomme le type de groupe ponctuel ($D_{2h}$) et ajoute un exposant qui ne fait qu'énumérer *quel* groupe d'espace de cette famille de groupe ponctuel il s'agit — contrairement au symbole HM, l'exposant ne porte par lui-même aucune signification géométrique directe ; il faut le chercher dans une table. ReciPro affiche le symbole de Schoenflies pour le groupe ponctuel comme pour le groupe d'espace.

Le **symbole de Hall** est une notation différente, fondée sur des générateurs et conçue pour un traitement informatique sans ambiguïté : il liste un ensemble minimal d'opérations génératrices accompagné d'une origine explicite, de sorte qu'un programme peut reconstruire l'ensemble exact des coordonnées sans consulter une table pour savoir « quel setting/choix d'origine ce symbole HM implique ». Un symbole de Hall n'est pas la *seule* façon possible d'encoder un ensemble d'opérations donné (des choix de générateurs différents donnent des chaînes de Hall différentes et tout aussi valables pour le même groupe), mais chacun est pleinement explicite et réversible par lui-même. ReciPro affiche un symbole de Hall généré systématiquement pour le setting actuel ; l'onglet **Réglages** (ci-dessous) liste tous les choix d'origine/setting tabulés qui partagent le numéro du groupe d'espace actuel, chacun avec ses propres symboles HM et Hall.

---

## Opérations de symétrie (onglet Opérations)

L'onglet **Opérations** liste chaque opération de symétrie de la position générale pour le setting actuel (translations de centrage du réseau déjà développées), en trois notations parallèles :

| Colonne | Exemple | Signification |
|---|---|---|
| Coordonnées | `-y, x-y, z+1/3` | Le triplet de coordonnées $(x,y,z)\mapsto(x',y',z')$, c'est-à-dire l'application affine $x'=Rx+t$ écrite algébriquement (convention ITA/CIF). |
| Seitz | `3+ [111]` | Un symbole compact : ordre et sens de la rotation/hélice (`3+`), direction de l'axe (`[111]`) et — le cas échéant — la translation de l'opération, par ex. `2₁ [001] 0,0,1/2`. Un miroir pur est `m`, l'identité `1`, l'inversion `-1`. |
| Type | `3-fold rotation (3+) [111]` | Une classification en langage clair de l'opération : `Identity`, `Inversion centre at …`, `n-fold rotation`, `nₚ screw axis`, `Mirror plane m`, un `glide plane` de type `a/b/c/n/d`, ou une `rotoinversion` d'ordre `n`, chacune avec sa direction (et, pour le centre d'inversion, sa position). |

Le bouton **Copier (CIF)** place la liste complète des opérations dans le presse-papiers sous forme de boucle CIF `_space_group_symop_operation_xyz`. Ce vocabulaire — symbole de Seitz et type géométrique — réapparaît tout au long d'[A4.2](group-subgroup-relations.md), où chaque générateur conservé/perdu d'une relation de sous-groupe est décrit de la même manière.

---

## Classification en théorie des groupes (onglet Propriétés)

L'onglet **Propriétés** rapporte un ensemble de classifications standard du groupe d'espace actuel. Certaines d'entre elles — centrosymétrique, Sohncke et polaire (et, à partir d'elles, les propriétés physiques autorisées ci-dessous) — découlent directement de la **partie matricielle** $R$ de chaque opération (la partie linéaire, de rotation ou de réflexion). La centrosymétrie exige une opération de partie matricielle $R=-I$. Sa partie translation détermine la position du centre d'inversion. Les autres — caractère symmorphique, partenaire énantiomorphe, famille cristalline/système réticulaire/type de Bravais, classe cristalline arithmétique et symétrie de Patterson — sont des propriétés du *type* de groupe d'espace dans son ensemble (son numéro IT, son type de réseau et sa classe de Laue) plutôt que d'une opération particulière. Rien de tout cela ne requiert de métrique (forme de la maille) — seuls comptent le contenu de symétrie abstrait et la classification du type de groupe d'espace.

**Centrosymétrique** — l'ensemble des opérations contient une opération de la forme $\{-I \mid t\}$ (une inversion par le point $t/2$, qui n'est pas nécessairement l'origine). Les propriétés de Sohncke et polaire (ci-dessous) sont mutuellement exclusives avec celle-ci : un centre d'inversion renverse toutes les directions, donc un groupe centrosymétrique ne peut jamais être polaire, et $-I$ a pour déterminant $-1$, donc un groupe centrosymétrique ne peut jamais être de Sohncke.

**Groupe de Sohncke (préservant l'orientation)** — la partie matricielle de *chaque* opération vérifie $\det R=+1$ : le groupe ne contient que l'identité, des translations, des rotations propres et des rotations hélicoïdales, jamais de miroir, de glissement, d'inversion ni de rotoinversion. 65 des 230 types de groupes d'espace sont des groupes de Sohncke. Être un groupe de Sohncke est la condition de symétrie pour qu'une structure soit compatible avec des objets de chiralité définie (molécules chirales, protéines, quartz, …) sans contenir aussi leurs images miroir. C'est plus large que d'être l'un des membres d'une véritable *paire* de types de groupes d'espace images miroir l'un de l'autre — voir **Partenaire énantiomorphe**, ci-après.

**Partenaire énantiomorphe** — parmi les 65 types de Sohncke, 11 paires (22 types) ne sont reliées entre elles *que* par une transformation renversant l'orientation, et par aucune transformation propre (préservant l'orientation) : appliquer un miroir à un cristal de l'un de ces groupes d'espace le transforme en l'autre membre de la paire, jamais en lui-même quel que soit le renommage des axes. Les 11 paires sont celles bâties sur des axes hélicoïdaux de pas opposés :

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

Les $65-22=43$ types de Sohncke restants sont leur propre image miroir (achiraux *en tant que types de groupes d'espace*, même si chaque structure individuelle qui s'y décrit reste, elle, chirale).

**Symmorphique** — pour ces 73 types de groupes d'espace, on peut choisir une origine commune et un représentant de chaque classe modulo les translations du réseau de telle sorte que tous les représentants choisis aient une partie translation nulle. De façon équivalente, il existe dans la maille un point dont le groupe de symétrie de site est isomorphe au groupe ponctuel entier. Les translations de centrage subsistent, car la propriété porte sur les représentants des opérations du groupe ponctuel. Avec cette origine, le groupe ponctuel et les translations du réseau suffisent à engendrer le groupe d'espace, sans recourir à des axes hélicoïdaux ni à des plans de glissement. C'est l'origine retenue par les ITA pour un type symmorphique. Les symboles standard, court et complet, ne comportent donc aucun symbole d'axe hélicoïdal ou de plan de glissement. Un changement d'origine peut modifier les coordonnées de la partie translation d'une opération, mais sa composante hélicoïdale ou de glissement intrinsèque reste invariante. Même dans un groupe symmorphique, la combinaison d'opérations avec des translations du réseau peut produire des rotations hélicoïdales ou des réflexions avec glissement.

**Polaire** — indique si une direction est laissée invariante, $Rv=v$, par la partie matricielle de *chaque* opération (pas $\pm v$ : une vraie direction polaire doit être préservée exactement, et non simplement renversée ou laissée comme axe binaire). Les cas possibles sont : **aucune** (pas de telle direction) &nbsp;/&nbsp; un seul axe $[uvw]$ &nbsp;/&nbsp; tout un plan (n'importe quelle direction de ce plan) &nbsp;/&nbsp; **n'importe quelle** direction (seulement pour le groupe ponctuel $1$). Un axe polaire est la direction le long de laquelle une polarisation électrique spontanée est autorisée par la symétrie (voir la table des propriétés physiques ci-dessous).

**Famille cristalline, système réticulaire, type de Bravais** — les classifications de l'IUCr pour la symétrie cristalline et les réseaux distinguent 6 **familles cristallines**, 7 **systèmes cristallins**, 7 **systèmes réticulaires** et 14 **types de réseaux de Bravais**. La subtilité est la **famille cristalline hexagonale** : comme **systèmes cristallins**, elle se scinde en *trigonal* et *hexagonal*, mais comme **systèmes réticulaires** elle se scinde différemment, en *hexagonal* et *rhomboédrique* — un groupe d'espace trigonal relève du système réticulaire hexagonal si son réseau est de type $P$, ou du système réticulaire rhomboédrique s'il est centré $R$. Tous les groupes d'espace du système cristallin hexagonal appartiennent au système réticulaire hexagonal. Lorsque le symbole de réseau du repère choisi diffère du type de Bravais standard, les deux sont affichés, p. ex. `oS (oA)`, `mS (mI)`, `aP (aC)`. <!-- 261106Cl 作者の決定 B8 -->

**Classe cristalline arithmétique** — l'appariement d'un symbole de groupe ponctuel (éventuellement résolu en directions) avec une lettre de réseau de Bravais, par ex. `4mmP` ; il existe 73 classes cristallines arithmétiques au total. Comme quelques symboles de groupe ponctuel (`3m1` vs `31m`, pour les deux façons inéquivalentes dont un groupe ponctuel $3m$ peut se placer par rapport à un réseau hexagonal) encodent déjà leur orientation par rapport au réseau, citer le symbole de groupe ponctuel orienté avec la lettre de réseau suffit à nommer la classe sans ambiguïté.

**Symétrie de Patterson** — le type de réseau joint à la *classe de Laue* (le groupe ponctuel centrosymétrique obtenu en ajoutant $-1$ au groupe ponctuel du groupe d'espace), toute information hélicoïdale/de glissement supprimée, par ex. `Pmmm` pour n'importe lequel des 30 groupes d'espace orthorhombiques à réseau $P$, qu'ils possèdent ou non des plans de glissement. C'est la symétrie de la fonction de Patterson calculée à partir des *intensités* de diffraction $|F|^2$ dans l'approximation cinématique, car $|F|^2$ est insensible au déphasage qu'introduit une translation de glissement/hélicoïdale (même si les extinctions systématiques qu'elle provoque, ainsi que les pics de Harker de la carte de Patterson, peuvent encore trahir indirectement sa présence). Pour la diffraction électronique dynamique, cette image cinématique ne tient pas exactement ; voir l'[Annexe A3](../a3-bloch-wave/index.md).

### Propriétés physiques autorisées

Les dernières lignes de l'onglet Propriétés indiquent si une propriété physique macroscopique donnée est **autorisée par la symétrie** pour le groupe ponctuel actuel — une condition nécessaire, et non la garantie que l'effet soit grand, ni même présent, dans un cristal réel (la convention du « Physical Properties of Crystals » de Nye) :

| Propriété | Condition de symétrie | Groupes ponctuels |
|---|---|---|
| Pyroélectrique / ferroélectrique | Polaire (un vecteur polaire de rang 1 — la polarisation spontanée — est autorisé) | les 10 groupes ponctuels polaires |
| Piézoélectrique | Non centrosymétrique **et** groupe ponctuel $\ne 432$ | 20 des 21 groupes ponctuels non centrosymétriques |
| Génération de seconde harmonique ($\chi^{(2)}$ dipolaire électrique de volume) | Même condition que la piézoélectricité (un tenseur polaire de rang 3) | les 20 mêmes groupes ponctuels |
| Activité optique (gyrotropie naturelle) | Les 11 groupes ponctuels ne contenant que des rotations propres, plus quatre autres qui permettent l'activité optique malgré la présence de réflexions ou de rotoinversions | $1,2,3,4,6,222,32,422,622,23,432$ et $m,mm2,\bar4,\bar42m$ — 15 groupes ponctuels au total |

$432$ est le seul groupe ponctuel non centrosymétrique qui interdit à la fois la piézoélectricité et la génération de seconde harmonique (SHG) dipolaire électrique en volume. Sa symétrie de rotation impose la nullité des tenseurs polaires de rang trois correspondants, symétriques par rapport à leurs deux derniers indices.

!!! note "Autorisé par la symétrie, pas nécessairement observé"
    Ces lignes énoncent ce que le groupe ponctuel *permet*. Qu'un cristal réel commute effectivement sa polarisation (vraie ferroélectricité), ou présente une réponse piézoélectrique ou SHG utilisable en pratique, dépend de la chimie et des détails structuraux au-delà de la seule symétrie.

### Onglet Réglages

Liste tous les choix d'origine/setting d'axes tabulés qui partagent le numéro IT du groupe d'espace actuel (par ex. les deux choix d'origine de $Fd\bar 3m$, ou les différents choix de maille d'un groupe monoclinique), chacun avec ses symboles HM et Hall ; la ligne du setting actuellement affiché est marquée. Cet onglet ne sert qu'à parcourir les alternatives — sélectionner une ligne ne modifie pas le cristal.

---

## Diagramme des éléments de symétrie {#symmetry-element-diagram}

![Diagrammes des éléments de symétrie et des positions générales](../../../assets/cap-fr-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

Le diagramme de gauche reproduit le diagramme de symétrie schématique de l'ITA Vol. A pour le setting actuel, projeté le long de l'axe choisi avec la commande **Direction** (`a`/`b`/`c`).

**Les axes perpendiculaires à la page** sont dessinés comme des symboles ponctuels pleins dont la forme encode l'ordre de rotation, avec de petits appendices (« ailettes ») ajoutés pour un axe hélicoïdal (leur nombre et leur disposition encodent à la fois la translation axiale ($p/n$ de la période du réseau pour $n_p$) et le sens de l'hélice, de sorte que par ex. $3_1$ et $3_2$ — des hélices de même ordre mais de sens opposés — sont dessinés comme des motifs d'ailettes images miroir l'un de l'autre, et non simplement avec un nombre d'ailettes différent) :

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

Les **plans perpendiculaires à la page** sont représentés par les types de traits du tableau ci-dessous. Des symboles dans les angles indiquent les plans parallèles à la page. Pour un plan de glissement, la lettre indique la direction cristallographique du vecteur de glissement ou précise qu'il s'agit d'un glissement diagonal ou d'un quart de maille. C'est l'axe de projection choisi qui détermine si la translation est dans le plan de la page ou hors de ce plan.

| Style de ligne | Plan |
|---|---|
| Ligne continue | Plan miroir $m$ |
| Tirets longs | Glissement axial dont la translation est dans le plan de la page ($a$ ou $b$ en projection suivant $c$) |
| Ligne pointillée | Glissement axial dont la translation est parallèle à l'axe de projection ($c$ en projection suivant $c$) |
| Ligne tiret-point | Glissement diagonal $n$ |
| Ligne tiret-point avec flèche | Glissement « diamant » $d$ (translation d'un quart de maille ; n'existe que dans les mailles centrées) |
| Trait mixte à deux points (tiret-point-point) | Double glissement $e$ — deux vecteurs de glissement axiaux perpendiculaires entre eux se trouvent dans le même plan. Ce cas n'existe que dans les mailles centrées, où un glissement et celui qui s'en déduit par une translation de centrage ont le même plan. |

Une étiquette de hauteur fractionnaire (par ex. `1/4`) à côté d'un symbole donne sa coordonnée le long de l'axe de projection chaque fois que l'élément ne se trouve pas dans le plan de hauteur 0.

!!! note "Groupes cubiques à réseau F : seule une partie de la maille est dessinée"
    Pour les groupes d'espace cubiques centrés $F$, ReciPro ne dessine que le quart supérieur gauche de la maille projetée (le diagramme serait sinon trop dense pour être lisible) ; le reste de la maille le répète par les translations de centrage et par les éléments de symétrie dessinés eux-mêmes. Les mêmes éléments de symétrie peuvent aussi être superposés directement au modèle 3D dans le [Visualiseur de structure](../../5-structure-viewer.md).

---

## Diagramme des positions générales

Le diagramme de droite trace les positions équivalentes générales — l'orbite d'un point générique $(x,y,z)$ sous toutes les opérations du groupe d'espace — là encore dans le style de l'ITA :

- Chaque **cercle** indique la position projetée d'un ou de plusieurs points équivalents par symétrie.
- Une **virgule** à l'intérieur d'un cercle marque une copie engendrée par une opération *de seconde espèce* (miroir, glissement, inversion ou rotoinversion) — elle a la chiralité opposée à celle d'un objet test chiral placé au point d'origine, exactement comme les paires main plane/main en miroir utilisées dans l'ITA elle-même.
- Un **cercle scindé** (moitié simple, moitié avec virgule) marque une position où une copie issue d'une opération propre et une copie issue d'une opération impropre se projettent au même point.
- L'étiquette de hauteur à côté d'un cercle (`+`, `−`, `½+`, …) exprime la coordonnée fractionnaire suivant l'axe de projection en fonction des coordonnées du point initial. Par exemple, en projection suivant $c$, `+` désigne $z$, `−` désigne $-z$ et `½+` désigne $z+\tfrac12$.
- (Groupes d'espace cubiques uniquement) de fines lignes auxiliaires relient trois cercles reliés par un axe d'ordre 3 selon une diagonale du volume $\langle111\rangle$.
- Si plusieurs points équivalents de même chiralité coïncident en projection, un cercle ou une moitié de cercle scindé peut porter plusieurs étiquettes de hauteur. Pour les réseaux cubiques à faces centrées, seul le quart supérieur gauche de la maille projetée est représenté. Le nombre de cercles ne suffit donc pas à déterminer la **multiplicité** de la position générale. Vérifiez-la dans l'onglet [Positions de Wyckoff](../../2-symmetry-information.md).

Les trois cases étiquetées **a** / **b** / **c**, à côté du bouton **Copier** des positions générales ($x$, $y$, $z$ fractionnaires ; plage −1 à 1), permettent de déplacer le point test $(x,y,z)$ hors de la position par défaut du groupe d'espace pour ce groupe ponctuel, ce qui est parfois utile pour désencombrer un diagramme où plusieurs cercles coïncideraient.

---

## Voir aussi

- [2. Informations de symétrie](../../2-symmetry-information.md) — le guide de la GUI que cette annexe explique.
- [A4.2. Relations groupe–sous-groupe](group-subgroup-relations.md) — réutilise le vocabulaire des symboles de Seitz/types géométriques introduit ici.
- [Annexe A4. Symétrie et groupes d'espace](index.md)
