# Base de données de cristaux

La **Base de données de cristaux** recherche et importe des structures cristallines à partir de deux sources, sélectionnables (aussi ensemble) au moyen des cases à cocher **AMCSD** et **COD** :

- **AMCSD** : la [American Mineralogist Crystal Structure Database](https://www.rruff.net/) fournie avec le logiciel (plus de 20 000 structures).
- **COD** : la [Crystallography Open Database](https://www.crystallography.net/cod/). Elle n'est pas fournie avec le programme d'installation ; le fichier est téléchargé automatiquement lors de la première utilisation, puis chaque fois que le fichier du serveur est plus récent.

Veuillez citer les références suivantes lorsque vous les utilisez.

Lors de l'utilisation de **AMCSD** :

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

Lors de l'utilisation de **COD** :

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Base de données de cristaux](../assets/cap-fr-auto/FormCrystalDatabase.png)

---

## Raccourcis clavier et souris

<kbd>F1</kbd> ouvre cette page. <kbd>ENTER</kbd> dans n'importe quel champ de recherche lance la recherche, comme le bouton **Rechercher**.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Tableau

![Tableau de la base de données de cristaux](../assets/cap-fr-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Le tableau affiche les cristaux qui répondent aux critères de recherche. Cliquez sur une ligne pour charger le cristal dans **Informations sur le cristal** de la fenêtre principale. Cliquez-y sur **↑ Ajouter ↑** pour l'ajouter à la fin de la **Liste des cristaux** ou sur **↑ Remplacer ↑** pour remplacer l'entrée sélectionnée.

---

## Options de recherche

![Options de recherche](../assets/cap-fr-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Saisissez les critères et appuyez sur le bouton **Rechercher** ou sur la touche <kbd>ENTER</kbd>. Seuls les cristaux qui satisfont tous les critères cochés sont listés.

### Name

Correspondance en texte libre avec le nom du cristal (partielle, sans distinction de casse).

### Éléments {#element}

Appuyez sur le bouton **Tableau périodique** pour ouvrir le sélecteur d'éléments. Chaque clic sur un bouton d'élément passe à l'état suivant :

- **peut inclure ou non** (par défaut – jaune)
- **doit inclure** (bleu)
- **doit exclure** (rouge)

Un cristal doit contenir tous les éléments *doit inclure* et aucun des éléments *doit exclure* ; tant que le critère **Éléments** est actif, les entrées sans données atomiques sont exclues. Les trois boutons en haut mettent tous les éléments dans le même état en un seul clic.

### Référence

Correspondance en texte libre (partielle, insensible à la casse) avec les métadonnées de la publication : titre de l'article, nom de la revue et liste des auteurs.

### Système cristallin

Restreint la recherche à un système cristallin spécifique (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). Le premier élément, *Unknown*, n'applique aucune restriction.

### Recherche par paramètres de maille

![Recherche par paramètres de maille](../assets/cap-fr-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Saisissez les constantes du réseau cibles *a*, *b*, *c* (Å) et *α*, *β*, *γ* (°) ainsi que les erreurs acceptables : une tolérance relative (±%) commune à *a*, *b*, *c*, et une tolérance absolue (±°) commune aux angles. Une valeur de 0 signifie que le paramètre est ignoré.

### Distances d

Saisissez jusqu'à trois distances *d* (Å ; cochez chacune pour l'utiliser), chacune avec une tolérance relative (±%). Un cristal correspond lorsque chaque valeur saisie concorde avec l'une de ses réflexions les plus fortes (jusqu'à 16, classées par intensité de diffraction X sur poudre à λ = 1.54 Å). Lorsque **Ignorer le facteur de diffusion** est coché, les valeurs sont comparées à toutes les distances *d* géométriquement possibles de la maille (y compris les réflexions systématiquement éteintes) ; c'est utile lorsque seules les positions des pics sont connues.

### Densité

Filtre par masse volumique (g/cm³) avec une tolérance relative (±%).

---

## Voir aussi

- [Fenêtre principale](0-main-window.md)
- [Informations de symétrie](2-symmetry-information.md)
- [Interaction du faisceau](3-beam-interaction.md)
- [Visualiseur de structure](5-structure-viewer.md)
