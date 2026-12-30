# A4.2. Group–Subgroup Relations

**Group relations…** is a browser for the maximal-subgroup / minimal-supergroup relations of the 230 space-group types, opened from the **Options** panel of [Symmetry Information](../../2-symmetry-information.md). Every relation is computed directly from the current space group's own symmetry operations (see [A4.1](symbols-and-diagrams.md#symmetry-operations-operations-tab)), so the browser can also be used to check the entries of *International Tables*, Vol. A1.

---

## Hermann's theorem: *t*-, *k*-, and isomorphic subgroups

A subgroup $H<G$ is **maximal** if no subgroup of $G$ lies strictly between $H$ and $G$. A theorem due to Carl Hermann (1929) says that, for the 3-dimensional space groups tabulated here, every maximal subgroup of a space group $G$ is one of two kinds:

- **translationengleiche (*t*-) subgroup** — "translations-equal": $H$ keeps *all* of $G$'s translations (the same lattice, the same cell), but a smaller point group. The index $[G:H]$ equals the point-group index $[P_G:P_H]$.
- **klassengleiche (*k*-) subgroup** — "class-equal": $H$ keeps the *same geometric crystal class* (point-group type) as $G$, but only a sublattice of $G$'s translations — a larger conventional cell, and/or fewer centring vectors. The index equals the translation-lattice index $[T_G:T_H]$, the ratio of the subgroup to the parent primitive-cell volume.

**Isomorphic subgroups** are *k*-subgroups of the *same affine space-group type* as $G$ (including its enantiomorphic partner, if it has one); the tree shows them in a branch of their own for convenience. Among the maximal subgroups of $G$, there are only finitely many *t*-subgroups and non-isomorphic *k*-subgroups, but isomorphic subgroups form infinite series. The index of a *maximal* isomorphic subgroup is always a prime power ($p$, and in three dimensions occasionally $p^2$ or $p^3$). The transformation to the sublattice can involve new directions of the basis vectors and an origin shift.

Every finite-index subgroup can be reached as a chain of maximal steps, so ITA Vol. A1 and this browser list only maximal subgroups and, in the other direction, minimal supergroups.

### Index, as a coset count

The index is **the number of cosets of $H$ in $G$**. Space groups are infinite, so it cannot be obtained as an order ratio $|G|/|H|$. The tree shows the index in square brackets, for example `[2]`; the **Matrix** tab shows it with the kind, for example `kind = t` and `index = 2`.

### Conjugate subgroups and conjugacy class

Subgroups of the same type can differ in the location or orientation of their symmetry elements in $G$. Two such subgroups $H$ and $H'$ are conjugate **within $G$** if $H' = gHg^{-1}$ for some $g\in G$. The browser groups conjugate subgroups into a single entry (a *conjugacy class*) and reports how many there are. Subgroups of the same type and index can still split into several conjugacy classes. The classification under the Euclidean or affine normalizer of $G$, which ITA sometimes uses, is coarser and can merge such classes.

---

## Navigating the browser

![Group relations browser](../../../assets/cap-en-auto/FormGroupRelations.png)

- **Tree** (left pane) has two roots, **Maximal subgroups** and **Minimal supergroups**, each split into a **`t — translationengleiche`** branch, a **`k — klassengleiche`** branch, and an **`isomorphic (series)`** branch. Conjugacy classes with identical labels are distinguished by a `· class n` suffix. In the **isomorphic** branch of Maximal subgroups, classes that are equivalent under the *affine normalizer* of $G$ are grouped in one row (*"… — m classes (normalizer-equivalent)"*), the same granularity as the IIc entries of ITA Vol. A1. The index limit is set by **Isomorphic subgroups: index ≤** on the toolbar (2–27, default 4).
- **Diagram** tab is a simplified Bärnighausen tree: the current group in the middle (highlighted), its minimal supergroups above and its maximal subgroups below.
    - Every edge is labelled with its kind and index (`t2`, `k3`, `i3`) and coloured blue for *t*, teal for *k*, and orange for isomorphic.
    - Classes that share the same target type, kind, and index are merged into one node, with the class count on the edge label (e.g. `k2 ·2 cls`). Relations that do not fit in the row are collected into a dashed `+N` node (not clickable). Use the tree to inspect them individually.
    - Isomorphic edges are limited to index 4 (the corner note reads `i: index ≤ 4 only`).
    - When you double-click your way down through subgroups, the groups you passed through are drawn as a purple column above the current group (e.g. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Ascending or pressing **Back** shortens it; beyond three groups, the rest is abbreviated as `⋮ +N`.
- **Single-click** (a tree node, or a Diagram node) selects a relation and fills the detail tabs on the right. **Double-click** navigates to the selected space group if its setting has been identified and differs from the current one.
- **Back / Forward / Home** step through your navigation history; **Home** returns to the space group of the currently selected crystal.
- The **breadcrumb** (top) shows the space group being viewed (`HM symbol (No. n)`). The **context banner** below it is green ("Viewing the current crystal's space group.") when the space group and setting match those of your crystal, and amber ("Viewing … — not the current crystal (…).") otherwise. Browsing does *not* change your crystal.

![Diagram tab](../../../assets/cap-en-auto/FormGroupRelations-tabDiagram.png)

---

## Matrix tab

Shows the basis change and origin shift between the parent setting and the child setting, using ITA's convention: the new basis vectors are $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, and a point's parent-setting coordinates are $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. The $3\times3$ matrix $P$ and the origin shift $\mathbf p$ are printed as fractions.

- For a relation chosen from **Maximal subgroups**, $P$ and $\mathbf p$ (parent → child) are shown under the caption *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"*.
- For a relation chosen from **Minimal supergroups**, the inverse transformation, $P^{-1}$ and $-P^{-1}p$, is shown under the caption *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*. It refers to the axes of the setting being browsed (for example $P2_1/n$), not to a standard setting.
- The **number of conjugate subgroups** $n$ is shown in the tree as `×n` after the index when $n>1$.
- A generators table lists every coset representative, tagged **retained** (still present in $H$) or **lost** (present in $G$ but not in $H$), with its Seitz symbol and geometric type (see [A4.1](symbols-and-diagrams.md#symmetry-operations-operations-tab)).
- If the space-group type of a relation could not be identified, the tab says so and shows only the point-group symbol.

---

## Orbit splitting tab

Shows how each of the *parent* group's Wyckoff positions splits when the symmetry is lowered to $H$: one row per parent position, listing the parent's multiplicity/letter/site-symmetry, the number of pieces, the child multiplicities/letters (joined with `+` if there is more than one), and the distinct child site symmetries.

The splitting is found by applying both groups' operations to **one fixed, generic sample point** of each position. Unlike a symbolic Wyckoff-splitting analysis (as in WYCKSPLIT), it does not detect coincidences that occur only for special values of $x,y,z$.

For a ***k*- or isomorphic relation**, the tab shows how each parent orbit splits as lattice translations are lost. The child multiplicities are counted **per conventional subgroup cell**: if its volume is $n$ times the parent's conventional-cell volume, the multiplicities of the pieces sum to $n$ times the parent multiplicity. Losing centring translations alone need not enlarge the conventional cell.

![Orbit splitting tab](../../../assets/cap-en-auto/FormGroupRelations-tabOrbit.png)

---

## Domains & twins tab

When a crystal transforms from $G$ to a subgroup $H$, each of the $[G:H]$ cosets of $H$ in $G$ corresponds to one possible **domain state**. The identity coset is the reference state; each other coset, represented by one "lost" operation from the Matrix tab, is the domain state related to the reference by that operation.

For a ***t*-subgroup**, the translation lattice is unchanged ($T_G=T_H$), so there are no **antiphase (translation) domains**. All $[G:H]$ domain states are **orientation domains**, and the tab always reports `antiphase = 1` and `orientation = total`.

For a ***k*- or isomorphic** transition, the point group is unchanged, so there is only **one orientation state**, and the lost lattice translations generate **antiphase (translation) domains**. The tab reports `orientation = 1` and `antiphase = total`, and lists each lost translation as a Seitz symbol with the antiphase vector in the subgroup cell. The fundamental reflections of antiphase domains coincide exactly; only the superlattice reflections (see the **New reflections** tab) carry a phase difference across an antiphase boundary.

The **twin law** for a pair of orientation domains is the matrix part of the lost operation. Applied to the direct or reciprocal lattice, it maps one domain's lattice orientation onto the other's. For a *t*-subgroup transition, this operation is a symmetry of the *parent* group $G$'s lattice. If the low-symmetry structure's metric still has that symmetry, the two reciprocal lattices coincide and the diffraction spots overlap, although their intensities can differ (*merohedral* twinning). In a real transition, a small spontaneous strain often makes the overlap only approximate (*pseudo-merohedral* twinning). The tab reports the group-theoretical twin law, assuming that the lattice symmetry of the parent is kept.

If there is no coset representative other than the reference, the tab shows `(single domain)`.

![Domains & twins tab](../../../assets/cap-en-auto/FormGroupRelations-tabDomains.png)

---

## New reflections tab

For a *t*-subgroup transition, lists the reflections that were systematically absent in $G$ (see the [Conditions](../../2-symmetry-information.md) tab) but are allowed in $H$. The **Search window** spinner sets the limit of $|h|,|k|,|l|$ (2 to 8, default 4).

Because a *t*-subgroup never enlarges the unit cell, these are **not** superstructure/fractional-index reflections. They have integer $(h,k,l)$ in the parent cell and become allowed because a glide plane or screw axis is lost. A reflection appearing here is only symmetry-*permitted*; whether it is observed depends on the structure factor of the real, lower-symmetry structure.

For a ***k*- or isomorphic relation**, the tab lists the new reflections **indexed on the subgroup cell** and classifies each one in the last column:

- **superlattice reflections** appear because the cell enlarged. They map to *fractional* parent indices, shown in parentheses (e.g. `(1/2 0 1)`);
- **released reflections** are integer in the parent cell but were forbidden there. The lifted parent rule is shown (including the loss of centring translations, e.g. the $h+k+l$ even condition of an $I$-centred parent).

Reflections allowed in both parent and child (fundamental reflections) are not listed. If the child's space-group type could not be identified, the tab says that the prediction is not possible.

---

## Point groups tab

This tab shows the **Hasse diagram of the 32 crystallographic point-group types** (geometric crystal classes): which type occurs as a subgroup of which. Each node is one point-group type; the vertical axis is the group order (1 at the bottom, 48 at the top, on a logarithmic scale), with the trigonal and hexagonal point groups on the left and the cubic, tetragonal and orthorhombic ones on the right. The 80 edges are *maximal* subgroup relations, with no third type in between.

- The point group of the space group you are browsing carries a pale-blue halo and is the *focused* type by default.
- **Click** a node to focus it: its **subgroup types highlight blue**, its **supergroup types orange**, and the numbers on its own edges are the **index** (order ratio). Unrelated types stay grey. Clicking empty space returns the focus to the current point group. Clicking does not change the space group you are browsing.
- The caption at the top shows the Hermann–Mauguin and Schoenflies symbols of the focused type, the group order $|G|$, how many of the 230 space-group types belong to it, and the numbers of its subgroup and supergroup types.

One *t*-subgroup step in the tree moves down exactly one edge here, and its space-group index equals the index on the edge. *k*- and isomorphic steps stay on the same node.

![Point groups tab](../../../assets/cap-en-auto/FormGroupRelations-tabPointGroups.png)

---

## Elements & positions tab

This tab shows the retained and lost operations of the **Matrix** tab in two figures: on the left, the parent's [symmetry-element diagram](symbols-and-diagrams.md#symmetry-element-diagram) (axes, planes and inversion centres); on the right, the parent's **general-position diagram**. In both, **what survives in $H$ is black, what is lost is yellow**, and the unit cell is blue. The projection direction (⟂ *a*, *b* or *c*) is chosen automatically for the parent's crystal system, and the header names the relation, its kind and index, and the projection.

**Left — symmetry elements.**

- The parent's elements that are lost are drawn in yellow, and the symmetry elements derived from $H$'s own operations are drawn over them in black.
- Where a lower symmetry element survives, only its symbol is shown: if a 4-fold axis keeps only its 2-fold, just the **black 2-fold symbol** appears. A lost element is shown in yellow only where nothing survives at its position.

What is drawn depends on how the subgroup's cell relates to the parent's:

- **Same conventional cell** — *t*-subgroups, and *k*-subgroups that only remove centring vectors ($\det$ of the sublattice basis $= 1$). The overlay is a single parent-cell diagram. (For an $I$- or $F$-centred $\to$ primitive relation, the screw axes and glide planes generated by the centring turn yellow.)
- **In-plane cell enlargement** — *k*- or isomorphic relations whose enlargement lies in the *a*–*b* plane ($a'=n_a a$, $b'=n_b b$, with *c* unchanged) in an orthorhombic, tetragonal or cubic parent. The enlarged cell is drawn (projected ⟂ *c*) as an $n_a\times n_b$ grid of parent-cell tiles, and **each tile is coloured independently**. When the cell is doubled along one axis, for example, every other copy of a symmetry element can turn yellow.
- **Otherwise** (enlargement along $c$, oblique/non-orthogonal cell changes, hexagonal/trigonal/monoclinic parents) the lost symmetry cannot be drawn unambiguously in a 2-D projection, so the tab shows a note pointing to the **Domains & twins** and **New reflections** tabs.

**Right — general positions.** The points, a single orbit under $G$, split into $[G:H]$ sub-orbits under $H$ (compare the **Orbit splitting** tab). The sub-orbit containing the representative point is drawn **black**; the points no longer equivalent to it are **yellow**. If a split circle (see [A4.1](symbols-and-diagrams.md#general-position-diagram)) includes any lost positions, **its dividing line and the corresponding height labels are yellow**, and the comma takes the colour of the mirror-image side. The colouring is shown only when the conventional cell is unchanged; for cell-enlarging relations the right panel shows a note instead.

For R space groups in the rhombohedral-axes (Rho) setting, neither figure can be drawn and the tab shows a note instead. Both are available in the hexagonal-axes (Hex) setting of the same R space group.

![Elements & positions tab](../../../assets/cap-en-auto/FormGroupRelations-tabElements.png)

---

## Current limitations

- **Isomorphic subgroups are enumerated up to the index limit set on the toolbar.** The series continues indefinitely, so a greyed-out note on the branch states the current limit. The grouping by the affine normalizer is not proven to be complete for every group: an orbit could be displayed split into several rows, but different orbits are never merged.
- ***k*-supergroups** are computed in the background on first use. Until they are ready, the tree shows a greyed-out *"computing…"* node and the Diagram a *"k: computing…"* note.

---

## See also

- [2. Symmetry information](../../2-symmetry-information.md) — the GUI guide this appendix explains.
- [A4.1. Space-group symbols and symmetry diagrams](symbols-and-diagrams.md) — the Seitz-symbol/geometric-type vocabulary used throughout the Matrix and Domains & twins tabs.
- [Appendix A4. Symmetry and Space Groups](index.md)
