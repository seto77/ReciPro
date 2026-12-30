# Spot ID v1

**Spot ID v1** (l'ancien **TEM ID**) recherche des axes de zone candidats à partir des distances et des angles entre taches d'un à trois clichés de diffraction, saisis en valeurs numériques. La détection, l'ajustement et l'indexation des taches sur une image s'effectuent dans [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-fr-auto/FormSpotIDv1.png)

---

## Raccourcis clavier et souris

<kbd>F1</kbd> ouvre cette page. Double-cliquez sur une ligne de la liste des résultats pour sélectionner ce cristal et le faire pivoter vers l'axe de zone correspondant.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de toutes les fenêtres.

---

## Recherche d'axe de zone à partir de la géométrie des taches (ancien TEM ID)

Saisissez les conditions d'observation MET et la géométrie des taches, puis appuyez sur **Trouver l'axe de zone** d'une photo, ou sur **Trouver les axes de zone à partir de deux/trois clichés** pour utiliser plusieurs photos ensemble.

### Conditions du MET

Saisissez **Tension accél.** (kV, 200 par défaut) et **Longueur de caméra** (mm, 1000 par défaut). La **Longueur d'onde** (nm) est calculée à partir de la tension et affichée en lecture seule.

### Photo 1, 2, 3

Définissez de l'une des deux manières suivantes le triangle formé par la tache directe (000) et deux taches de diffraction.

- **Mode Trois côtés** : saisissez les longueurs des trois côtés. L'angle θ est calculé.
- **Mode Deux côtés et un angle** : saisissez les distances de la tache directe aux deux taches de diffraction et l'angle entre elles. Le troisième côté l3 est calculé.

Saisissez une longueur dans le champ **mm** (distance entre deux taches sur le détecteur), le champ **Å** (distance interréticulaire *d*) ou le champ **nm⁻¹** (longueur réciproque 1/*d*), par exemple *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹.

- Tolérances (les champs **±**) : en % pour chaque longueur (0–50, 5 par défaut) et en degrés pour θ (0–30, 3 par défaut).
- **Conditions du porte-objet** : **Tilt 1** / **Tilt 2** (°) du porte-objet goniométrique auxquels la photo a été prise, chacun avec une tolérance (0–10°, 3° par défaut). Les angles entre les réglages du porte-objet des différentes photos sont calculés et affichés.
- **Photo 2** et **Photo 3** activent les deuxième et troisième clichés. Les cases entre deux clichés recopient la longueur l1 (ou l2) du cliché précédent dans le champ correspondant du suivant et verrouillent ce champ. La recherche n'impose pas que les deux réflexions aient les mêmes indices.
- **Trouver l'axe de zone** n'utilise que les valeurs d'un seul cliché. **Trouver les axes de zone à partir de deux clichés** ou **Trouver les axes de zone à partir de trois clichés** recherche les combinaisons compatibles avec les clichés et les angles d'inclinaison du porte-objet entre les prises de vue. Le cliché 3 n'est pris en compte que si la case **Photo 3** est cochée et tous ses champs sont remplis.
- La recherche porte sur tous les cristaux sélectionnés dans la liste de la fenêtre principale (la sélection multiple est possible tant que Spot ID v1 est ouvert). Au-delà de 1000 candidats, aucune liste ne s'affiche et vous êtes invité à préciser les critères.
- Le signe de chaque axe de zone suit **g**₁ × **g**₂.

---

## Voir aussi

- [Spot ID v2](11-spot-id-v2.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Fenêtre principale](0-main-window.md)
- [Base de données de cristaux](1-crystal-database.md)
- [Simulation EBSD](12-ebsd-simulation.md)
