# Spot ID v1

**Spot ID v1** (l'ancien **TEM ID**) recherche des axes de zone candidats à partir d'une géométrie de taches saisie numériquement, pour un à trois clichés de diffraction. La détection, l'ajustement et l'indexation des taches sur une image s'effectuent dans [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-fr-auto/FormSpotIDv1.png)

---

## Raccourcis clavier et souris

Dans Spot ID v1 (anciennement *TEM ID*), vous décrivez la géométrie des taches en **saisissant des valeurs numériques**. La fenêtre n'affiche pas d'image. Pour charger une image, zoomer à la souris, détecter les taches ou les sélectionner manuellement, utilisez [Spot ID v2](11-spot-id-v2.md). F1 ouvre l'aide dans la fenêtre de saisie comme dans celle des résultats. Cette dernière permet aussi le double-clic décrit ci-dessous.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Double-clic sur une ligne de la liste des résultats | Sélectionner ce cristal et le faire pivoter vers l'axe de zone correspondant |

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de toutes les fenêtres.

---

## Recherche d'axe de zone à partir de la géométrie des taches (ancien TEM ID)

Lorsque vous n'avez pas d'image à charger, vous pouvez tout de même rechercher des axes de zone candidats en saisissant à la main la géométrie d'un cliché de diffraction électronique en aire sélectionnée (SAED). Saisissez les conditions d'observation MET et la géométrie des taches, puis appuyez sur **Trouver l'axe de zone** d'une photo (ou sur **Trouver les axes de zone à partir de deux/trois clichés** pour utiliser plusieurs photos ensemble) afin de trouver des orientations cristallines candidates.

### Conditions du MET

Saisissez **Tension accél.** (kV, 200 par défaut) et **Longueur de caméra** (mm, 1000 par défaut). La **Longueur d'onde** (nm) est calculée à partir de la tension et affichée en lecture seule.

### Photo 1, 2, 3

Saisissez la géométrie des taches de diffraction.

- Pour saisir la distance entre deux taches sur le détecteur, utilisez le champ **mm**.
- Saisissez la distance interréticulaire *d* dans le champ **Å**, ou la norme du vecteur du réseau réciproque 1/*d* dans le champ **nm⁻¹** (par exemple *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹).

**Mode Trois côtés** : Saisissez les longueurs des trois côtés d'un triangle dont l'un des sommets est le direct spot.

**Mode Deux côtés et un angle** : Saisissez les longueurs de deux côtés (y compris le direct spot) ainsi que l'angle entre eux.

- Tolérances (les champs **±**) : chaque longueur a une tolérance en % (0–50, 5 par défaut) et θ une tolérance en degrés (0–30, 3 par défaut). La valeur non saisie (θ en mode trois côtés, l3 en mode deux côtés) est calculée et affichée, et un croquis du cliché obtenu est dessiné à côté des champs de saisie.
- **Conditions du porte-objet** : **Tilt 1** / **Tilt 2** (°) du porte-objet goniométrique auxquels la photo a été prise, chacun avec une tolérance (0–10°, 3° par défaut). Les angles entre les réglages du porte-objet des différentes photos sont calculés et affichés.
- **Photo 2** et **Photo 3** activent les deuxième et troisième clichés. Les cases entre deux clichés recopient la longueur l1 (ou l2) du cliché précédent dans le champ correspondant du suivant et verrouillent ce champ. La recherche n'impose pas que les réflexions aient les mêmes indices.
- **Trouver l'axe de zone** lance la recherche sur un seul cliché. **Trouver les axes de zone à partir de deux clichés** ou **Trouver les axes de zone à partir de trois clichés** recherche les combinaisons compatibles avec les clichés et les angles d'inclinaison du porte-objet entre les prises de vue. Le cliché 3 n’est pris en compte que si la case **Photo 3** est cochée et tous ses champs sont remplis. Sinon, la recherche porte sur deux clichés. Pour un seul cliché (**Trouver l'axe de zone**), le tableau affiche toujours g1, d1, g2 et d2, ainsi que g3 et d3 en mode **Trois côtés** ou θ en mode **Deux côtés et un angle**. <!-- 261105Cl 監査: buttonSearchAll_Click (afd65e0)、FormSpotIDv1Results.SetDataSet (46d91db) --> La recherche porte sur tous les cristaux sélectionnés dans la liste de la fenêtre principale (la sélection multiple est possible tant que Spot ID v1 est ouvert). Au-delà de 1000 candidats, aucune liste ne s'affiche et vous êtes invité à préciser les critères. La fenêtre des résultats s'ouvre pour 1 à 1000 candidats. Si la recherche n'en trouve aucun, un message s'affiche. Double-cliquez sur une ligne pour sélectionner le cristal et lui donner l'orientation indiquée. Le signe de chaque axe de zone candidat suit la convention usuelle **g**₁ × **g**₂. Il est donc inversé par rapport aux versions antérieures à 2026-11 (l'orientation reste la même). <!-- 261106Cl 作者の決定 B16 -->

---

## Voir aussi

- [Spot ID v2](11-spot-id-v2.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Fenêtre principale](0-main-window.md)
- [Base de données de cristaux](1-crystal-database.md)
- [Simulation EBSD](12-ebsd-simulation.md)
