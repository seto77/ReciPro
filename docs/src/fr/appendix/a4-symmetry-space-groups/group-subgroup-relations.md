# A4.2. Relations groupe–sous-groupe

**Relations de groupe...** est un navigateur des relations sous-groupe maximal / supergroupe minimal des 230 types de groupes d'espace, ouvert depuis le panneau **Options** d'[Informations de symétrie](../../2-symmetry-information.md). Chaque relation est calculée directement à partir des opérations de symétrie du groupe d'espace actuel lui-même (voir [A4.1](symbols-and-diagrams.md#opérations-de-symétrie-onglet-opérations)), de sorte que le navigateur peut aussi servir à vérifier les entrées des *International Tables*, Vol. A1.

---

## Théorème de Hermann : sous-groupes *t*, *k* et isomorphes

Un sous-groupe $H<G$ est **maximal** si aucun sous-groupe de $G$ ne se situe strictement entre $H$ et $G$. Un théorème dû à Carl Hermann (1929) affirme que, pour les groupes d'espace tridimensionnels tabulés ici, tout sous-groupe maximal d'un groupe d'espace $G$ appartient à l'une des deux catégories suivantes.

- **sous-groupe translationengleiche (*t*-)** — « à translations égales » : $H$ conserve *toutes* les translations de $G$ (le même réseau, la même maille), mais un groupe ponctuel plus petit. L'indice $[G:H]$ est égal à l'indice des groupes ponctuels $[P_G:P_H]$.
- **sous-groupe klassengleiche (*k*-)** — « à classe égale » : $H$ conserve la *même classe cristalline géométrique* (le même type de groupe ponctuel) que $G$, mais seulement un sous-réseau des translations de $G$ — une maille conventionnelle plus grande, et/ou moins de vecteurs de centrage. L'indice est égal à l'indice des réseaux de translations $[T_G:T_H]$, soit le rapport du volume de la maille primitive du sous-groupe à celui de la maille primitive du groupe parent.

Les **sous-groupes isomorphes** sont les sous-groupes de type *k* de même *type affine de groupe d'espace* que $G$ (y compris son partenaire énantiomorphe éventuel) ; par commodité, l'arbre les présente dans une branche à part. Parmi les sous-groupes maximaux de $G$, les sous-groupes de type *t* et ceux de type *k* non isomorphes sont en nombre fini, mais les sous-groupes isomorphes forment des séries infinies. L'indice d'un sous-groupe isomorphe *maximal* est toujours une puissance d'un nombre premier ($p$ et, en trois dimensions, parfois $p^2$ ou $p^3$). Le passage au sous-réseau peut comporter de nouvelles directions des vecteurs de base et un décalage d'origine.

Tout sous-groupe d'indice fini peut être atteint par une chaîne d'étapes maximales ; l'ITA Vol. A1 et ce navigateur ne listent donc que les sous-groupes maximaux et, dans l'autre sens, les supergroupes minimaux.

### L'indice comme nombre de classes latérales

L'indice est **le nombre de classes latérales (cosets) de $H$ dans $G$**. Les groupes d'espace étant infinis, il ne peut pas s'obtenir comme un rapport d'ordres $|G|/|H|$. L'arbre indique l'indice entre crochets, par exemple `[2]` ; l'onglet **Matrice** l'affiche avec le type, par exemple `kind = t` et `index = 2`.

### Sous-groupes conjugués et classe de conjugaison

Des sous-groupes de même type peuvent différer par la position ou l'orientation de leurs éléments de symétrie dans $G$. Deux tels sous-groupes $H$ et $H'$ sont conjugués **dans $G$** si $H' = gHg^{-1}$ pour un certain $g\in G$. Le navigateur regroupe les sous-groupes conjugués en une seule entrée (une *classe de conjugaison*) et rapporte leur nombre. Des sous-groupes de même type et de même indice peuvent encore se répartir en plusieurs classes de conjugaison. La classification sous le normalisateur euclidien ou affine de $G$, que l'ITA utilise parfois, est plus grossière et peut réunir de telles classes.

---

## Navigation dans le navigateur

![Navigateur Relations de groupe](../../../assets/cap-fr-auto/FormGroupRelations.png)

- **L'arbre** (volet de gauche) possède deux racines, **Sous-groupes maximaux** et **Supergroupes minimaux**, chacune scindée en une branche **`t — translationengleiche`**, une branche **`k — klassengleiche`** et une branche **`isomorphes (série)`**. Les classes de conjugaison de même libellé se distinguent par le suffixe `· classe n`. Dans la branche **isomorphes** des Sous-groupes maximaux, les classes équivalentes sous le *normalisateur affine* de $G$ sont regroupées en une seule ligne (*« … — m classes (équivalentes par normalisateur) »*), avec la même granularité que les entrées IIc de l'ITA Vol. A1. La limite d'indice se règle avec **Sous-groupes isomorphes :  index ≤** dans la barre d'outils (2–27, 4 par défaut).
- L'onglet **Diagramme** est un arbre de Bärnighausen simplifié : le groupe actuel au centre (mis en évidence), ses supergroupes minimaux au-dessus et ses sous-groupes maximaux en dessous.
    - Chaque arête porte son type et son indice (`t2`, `k3`, `i3`), avec un code couleur : bleu pour *t*, bleu-vert pour *k* et orange pour isomorphe.
    - Les classes partageant le même type cible, le même genre et le même indice sont fusionnées en un seul nœud, et l'étiquette de l'arête indique le nombre de classes (par ex. `k2 ·2 cl.`). Les relations qui ne tiennent pas dans la rangée sont rassemblées dans un nœud en pointillés `+N` (non cliquable). Utilisez l'arbre pour les examiner individuellement.
    - Les arêtes isomorphes sont limitées à l'indice 4 (la note dans le coin indique `i: index ≤ 4 uniquement`).
    - Lorsque vous descendez de sous-groupe en sous-groupe par double-clics, les groupes traversés sont dessinés sous forme de colonne violette au-dessus du groupe actuel (par ex. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Remonter ou appuyer sur **Précédent** la raccourcit ; au-delà de trois groupes, le reste est abrégé par `⋮ +N`.
- **Un simple clic** sur un nœud de l'arbre ou du **Diagramme** sélectionne une relation et renseigne les onglets de détail à droite. **Un double-clic** ouvre le groupe d'espace sélectionné si son repère cristallographique a été identifié et diffère du repère actuel.
- **Précédent / Suivant / Accueil** parcourent votre historique de navigation ; **Accueil** revient au groupe d'espace du cristal actuellement sélectionné.
- Le **fil d'Ariane** (en haut) affiche le groupe d'espace présenté (`symbole HM (No. n)`). La **bannière de contexte** juste en dessous est verte (« Affichage du groupe d'espace du cristal actuel. ») quand le groupe d'espace et le repère cristallographique correspondent à ceux de votre cristal, et ambre (« Affichage de … — pas le cristal actuel (…). ») sinon. La navigation ne modifie *pas* votre cristal.

![Onglet Diagramme](../../../assets/cap-fr-auto/FormGroupRelations-tabDiagram.png)

---

## Onglet Matrice

Montre le changement de base et le décalage d'origine entre le setting parent et le setting fils, selon la convention de l'ITA : les nouveaux vecteurs de base sont $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, et les coordonnées d'un point dans le setting parent sont $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. La matrice $3\times3$ $P$ et le décalage d'origine $\mathbf p$ sont imprimés sous forme de fractions.

- Pour une relation choisie depuis **Sous-groupes maximaux**, $P$ et $\mathbf p$ (parent → fils) sont affichés sous la légende *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"*.
- Pour une relation choisie depuis **Supergroupes minimaux**, la transformation inverse, $P^{-1}$ et $-P^{-1}p$, est affichée sous la légende *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*. Elle se rapporte aux axes du setting parcouru (par exemple $P2_1/n$), et non à un setting standard.
- Le **nombre de sous-groupes conjugués** $n$ est indiqué dans l'arbre par `×n` après l'indice lorsque $n>1$.
- Une table des générateurs liste chaque représentant de classe latérale, étiqueté **conservé** (encore présent dans $H$) ou **perdu** (présent dans $G$ mais pas dans $H$), avec son symbole de Seitz et son type géométrique (voir [A4.1](symbols-and-diagrams.md#opérations-de-symétrie-onglet-opérations)).
- Si le type de groupe d'espace d'une relation n'a pas pu être identifié, l'onglet l'indique et n'affiche que le symbole du groupe ponctuel.

---

## Onglet Éclatement d'orbite

Montre comment chaque position de Wyckoff du groupe *parent* se scinde lorsque la symétrie s'abaisse vers $H$ : une ligne par position parent, listant la multiplicité/lettre/symétrie de site du parent, le nombre de morceaux, les multiplicités/lettres filles (jointes par `+` s'il y en a plusieurs) et les symétries de site filles distinctes.

L'éclatement s'obtient en appliquant les opérations des deux groupes à **un point échantillon générique fixé** de chaque position. Contrairement à une analyse symbolique de l'éclatement de Wyckoff (comme dans WYCKSPLIT), il ne détecte pas les coïncidences qui ne se produisent que pour des valeurs spéciales de $x,y,z$.

Pour une **relation de type *k* ou isomorphe**, l'onglet montre comment chaque orbite du parent se scinde lorsque des translations du réseau sont perdues. Les multiplicités filles sont comptées **par maille conventionnelle du sous-groupe** : si son volume vaut $n$ fois celui de la maille conventionnelle du parent, la somme des multiplicités des morceaux vaut $n$ fois la multiplicité du parent. La seule perte de translations de centrage n'entraîne pas nécessairement d'agrandissement de la maille conventionnelle.

![Onglet Éclatement d'orbite](../../../assets/cap-fr-auto/FormGroupRelations-tabOrbit.png)

---

## Onglet Domaines & Macles

Lorsqu'un cristal se transforme de $G$ vers un sous-groupe $H$, chacune des $[G:H]$ classes latérales de $H$ dans $G$ correspond à un **état de domaine** possible. La classe de l'identité est l'état de référence ; chaque autre classe, représentée par une opération « perdue » de l'onglet Matrice, est l'état de domaine relié à la référence par cette opération.

Pour un **sous-groupe *t*-**, le réseau de translation est inchangé ($T_G=T_H$) ; il n'y a donc pas de **domaines d'antiphase (de translation)**. Les $[G:H]$ états de domaine sont tous des **domaines d'orientation**, et l'onglet rapporte toujours `antiphase = 1` et `orientation = total`.

Pour une transition ***k*- ou isomorphe**, le groupe ponctuel est inchangé ; il n'y a donc qu'**un seul état d'orientation**, et les translations de réseau perdues engendrent des **domaines d'antiphase (de translation)**. L'onglet rapporte `orientation = 1` et `antiphase = total`, et liste chaque translation perdue sous forme de symbole de Seitz avec le vecteur d'antiphase dans la maille du sous-groupe. Les réflexions fondamentales des domaines d'antiphase coïncident exactement ; seules les réflexions de surstructure (voir l'onglet **Nouvelles réflexions**) portent une différence de phase à la traversée d'une paroi d'antiphase.

La **loi de macle** pour une paire de domaines d'orientation est la partie matricielle de l'opération perdue. Appliquée au réseau direct ou réciproque, elle amène l'orientation du réseau d'un domaine sur celle de l'autre. Pour une transition vers un sous-groupe *t*-, cette opération est une symétrie du réseau du groupe *parent* $G$. Si la métrique de la structure de basse symétrie conserve encore cette symétrie, les deux réseaux réciproques coïncident et les taches de diffraction se superposent, même si leurs intensités peuvent différer (maclage *par mériédrie*). Dans une transition réelle, une petite déformation spontanée rend souvent la superposition seulement approchée (maclage par *pseudo-mériédrie*). L'onglet rapporte la loi de macle au sens de la théorie des groupes, en supposant conservée la symétrie du réseau du parent.

S'il n'y a pas de représentant de classe latérale autre que la référence, l'onglet affiche `(domaine unique)`.

![Onglet Domaines & Macles](../../../assets/cap-fr-auto/FormGroupRelations-tabDomains.png)

---

## Onglet Nouvelles réflexions

Pour une transition vers un sous-groupe *t*-, liste les réflexions qui étaient systématiquement absentes dans $G$ (voir l'onglet [Conditions](../../2-symmetry-information.md)) mais sont autorisées dans $H$. Le compteur **Fenêtre de recherche** fixe la limite de $|h|,|k|,|l|$ (2 à 8, 4 par défaut).

Comme un sous-groupe *t*- n'agrandit jamais la maille, il ne s'agit **pas** de réflexions de surstructure/à indices fractionnaires. Elles ont des $(h,k,l)$ entiers dans la maille parent et deviennent autorisées parce qu'un plan de glissement ou un axe hélicoïdal est perdu. Une réflexion qui apparaît ici est seulement *permise* par la symétrie ; qu'elle soit observée dépend du facteur de structure de la structure réelle, de plus basse symétrie.

Pour une **relation de type *k* ou isomorphe**, l'onglet présente les nouvelles réflexions **indexées sur la maille du sous-groupe** et classe chacune d'elles dans la dernière colonne :

- les **réflexions de surstructure** apparaissent parce que la maille s'est agrandie. Elles correspondent à des indices parent *fractionnaires*, affichés entre parenthèses (par ex. `(1/2 0 1)`) ;
- les **réflexions libérées** sont entières dans la maille parent, mais y étaient interdites. La règle parent levée est affichée (y compris la perte de translations de centrage, par ex. la condition $h+k+l$ pair d'un parent centré $I$).

Les réflexions autorisées à la fois dans le parent et dans le fils (réflexions fondamentales) ne sont pas listées. Si le type de groupe d'espace du fils n'a pas pu être identifié, l'onglet indique que la prédiction n'est pas possible.

---

## Onglet Groupes ponctuels

Cet onglet présente le **diagramme de Hasse des 32 types de groupes ponctuels cristallographiques** (classes cristallines géométriques) : quel type est sous-groupe de quel autre. Chaque nœud représente un type de groupe ponctuel ; l'axe vertical indique l'ordre du groupe (1 en bas, 48 en haut, sur une échelle logarithmique), avec les groupes trigonaux et hexagonaux à gauche et les groupes cubiques, quadratiques et orthorhombiques à droite. Les 80 arêtes sont des relations de sous-groupe *maximal*, sans aucun autre type intermédiaire.

- Le groupe ponctuel du groupe d'espace que vous parcourez porte un halo bleu pâle et constitue par défaut le type *sélectionné*.
- **Cliquez** sur un nœud pour le sélectionner : ses **types de sous-groupes sont mis en évidence en bleu**, ses **types de supergroupes en orange**, et les nombres portés par ses propres arêtes sont l'**indice** (rapport des ordres). Les types sans relation avec lui restent gris. Cliquer sur un espace vide ramène la sélection sur le groupe ponctuel actuel. Cliquer ne change pas le groupe d'espace que vous parcourez.
- La légende en haut affiche les symboles de Hermann–Mauguin et de Schoenflies du type sélectionné, l'ordre du groupe $|G|$, le nombre de types de groupes d'espace, parmi les 230, qui lui appartiennent, et les nombres de ses types de sous-groupes et de supergroupes.

Une étape de sous-groupe *t*- dans l'arbre descend ici exactement d'une arête, et son indice de groupe d'espace est égal à l'indice porté par l'arête. Les étapes *k*- et isomorphes restent sur le même nœud.

![Onglet Groupes ponctuels](../../../assets/cap-fr-auto/FormGroupRelations-tabPointGroups.png)

---

## Onglet Éléments et positions

Cet onglet montre les opérations conservées et perdues de l'onglet **Matrice** dans deux figures : à gauche, le [diagramme des éléments de symétrie](symbols-and-diagrams.md#symmetry-element-diagram) du parent (axes, plans et centres d'inversion) ; à droite, le **diagramme des positions générales** du parent. Dans les deux, **ce qui survit dans $H$ est noir, ce qui est perdu est jaune**, et la maille est bleue. La direction de projection (⟂ *a*, *b* ou *c*) est choisie automatiquement selon le système cristallin du parent, et l'en-tête indique la relation, son type et son indice, ainsi que la projection.

**À gauche — Éléments de symétrie.**

- Les éléments du parent qui sont perdus sont dessinés en jaune, et les éléments de symétrie déduits des opérations propres de $H$ sont dessinés par-dessus en noir.
- Là où subsiste un élément de symétrie d'ordre inférieur, seul son symbole est affiché : si un axe d'ordre 4 ne conserve que son axe d'ordre 2, seul le **symbole noir d'ordre 2** apparaît. Un élément perdu n'est affiché en jaune que là où rien ne survit à son emplacement.

Ce qui est dessiné dépend de la façon dont la maille du sous-groupe se rapporte à celle du parent :

- **Même maille conventionnelle** — sous-groupes *t*-, et sous-groupes *k*- qui ne suppriment que des vecteurs de centrage ($\det$ de la base du sous-réseau $= 1$). La superposition est un diagramme d'une seule maille parente. (Pour une relation $I$- ou $F$-centré $\to$ primitif, les axes hélicoïdaux et les plans de glissement engendrés par le centrage passent au jaune.)
- **Agrandissement de maille dans le plan** — relations *k*- ou isomorphes dont l'agrandissement se situe dans le plan *a*–*b* ($a'=n_a a$, $b'=n_b b$, avec *c* inchangé) dans un parent orthorhombique, quadratique ou cubique. La maille agrandie est dessinée (projetée ⟂ *c*) comme une grille $n_a\times n_b$ de tuiles de la maille parente, et **chaque tuile est colorée indépendamment**. Lorsque la maille est doublée suivant un axe, par exemple, une copie sur deux d'un élément de symétrie peut passer au jaune.
- **Sinon** (agrandissement le long de $c$, changements de maille obliques/non orthogonaux, parents hexagonaux/trigonaux/monocliniques) la symétrie perdue ne peut être dessinée sans ambiguïté dans une projection 2-D, de sorte que l'onglet affiche une note renvoyant aux onglets **Domaines & Macles** et **Nouvelles réflexions**.

**À droite — Positions générales.** Les points, qui forment une seule orbite sous $G$, se scindent en $[G:H]$ sous-orbites sous $H$ (à comparer avec l'onglet **Éclatement d'orbite**). La sous-orbite contenant le point représentatif est dessinée en **noir** ; les points qui ne lui sont plus équivalents sont **jaunes**. Si un cercle scindé (voir [A4.1](symbols-and-diagrams.md#diagramme-des-positions-générales)) contient des positions perdues, **la ligne de séparation et les étiquettes de hauteur correspondantes sont jaunes**, et la virgule prend la couleur du côté de l'image miroir. La coloration n'est affichée que lorsque la maille conventionnelle est inchangée ; pour les relations qui agrandissent la maille, le panneau de droite affiche une note à la place.

Pour les groupes d'espace R dans le repère à axes rhomboédriques (Rho), aucune des deux figures ne peut être tracée et l'onglet affiche une note à la place. Les deux sont disponibles dans le repère à axes hexagonaux (Hex) du même groupe d'espace R.

![Onglet Éléments et positions](../../../assets/cap-fr-auto/FormGroupRelations-tabElements.png)

---

## Limitations actuelles

- **Les sous-groupes isomorphes sont énumérés jusqu'à la limite d'indice réglée dans la barre d'outils.** La série continue indéfiniment ; une note grisée sur la branche indique donc la limite actuelle. Le regroupement par le normalisateur affine n'est pas démontré complet pour chaque groupe : une orbite pourrait s'afficher scindée en plusieurs lignes, mais des orbites différentes ne sont jamais fusionnées.
- **Les supergroupes *k*-** sont calculés en arrière-plan à la première utilisation. Jusqu'à ce qu'ils soient prêts, l'arbre affiche un nœud grisé *« calcul en cours… »* et le Diagramme une note *« k: calcul en cours… »*.

---

## Voir aussi

- [2. Informations de symétrie](../../2-symmetry-information.md) — le guide de la GUI que cette annexe explique.
- [A4.1. Symboles des groupes d'espace et diagrammes de symétrie](symbols-and-diagrams.md) — le vocabulaire des symboles de Seitz/types géométriques utilisé dans les onglets Matrice et Domaines & Macles.
- [Annexe A4. Symétrie et groupes d'espace](index.md)
