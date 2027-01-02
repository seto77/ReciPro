---
title: Macro
---

# Macro

ReciPro inclut un système de macros basé sur **IronPython** permettant d'automatiser les opérations sur les cristaux, les simulations de diffraction et les simulations d'images au moyen de scripts.

![Éditeur de macros](../../assets/cap-fr-auto/FormMacro.png)

Dans la capture d'écran ci-dessus, l'option **Afficher les exemples** est activée, ce qui affiche les macros d'exemple intégrées.

---

## Raccourcis clavier et souris

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Enregistrer le texte de l'éditeur dans l'entrée sélectionnée de la liste des macros si le nom saisi correspond à celui de cette entrée |
| <kbd>F10</kbd> | Avancer d'un pas (pendant l'exécution pas à pas) |
| Double-cliquer sur une ligne de la liste d'aide des fonctions | Insérer la signature de cette fonction à l'emplacement du curseur |
| Déposer un fichier `.mcr` sur la fenêtre | Le charger dans l'éditeur et l'ajouter à la liste des macros (le nom du fichier devient le nom de la macro) |

→ Voir **[21. Raccourcis clavier et souris](../21-shortcuts.md)** pour avoir une vue d'ensemble de chaque fenêtre.

---

## Présentation

- **Langage** : Python 3 (IronPython 3.4)
- **Stockage** : Registre Windows (conservé d'une session à l'autre)
- **Accès** : **Macro > Éditeur** dans le menu de la fenêtre principale ouvre l'éditeur de macros. Chaque macro de la liste est aussi un élément du menu **Macro** ; la choisir l'exécute directement

---

## Fenêtre de l'éditeur

| Zone | Rôle |
|------|---------|
| **Liste des macros** (à gauche) | Macros enregistrées. `Add` ajoute une nouvelle macro, `Replace` écrase celle sélectionnée, `Delete` la supprime. Les boutons ↑ et ↓ modifient l'ordre de la liste. |
| **Champ de nom** (en haut) | Identifiant de la macro en cours d'édition. |
| **Menu File** | **Load file...** lit un fichier `.mcr` (UTF-8) et l'ajoute à la liste ; **Save file...** écrit le texte de l'éditeur dans un fichier `.mcr`. |
| **Zone de code** (à droite) | Éditeur de code Python avec gouttière de numéros de ligne, indentation automatique et fenêtre d'aide de syntaxe. |
| **Table des fonctions intégrées** (en bas) | Fonctions/propriétés intégrées de ReciPro, chacune accompagnée d'une description d'aide. |
| **Barre d'état** (tout en bas) | Affiche la position actuelle du curseur sous la forme `Line N, Col M`. |
| **Panneau de débogage** (visible en mode pas à pas) | Liste les variables locales à la ligne courante. |

La barre de titre affiche **`Macro*`** (avec un astérisque) tant qu'il existe des modifications non enregistrées.

### Macros d'exemple

L'activation de **Afficher les exemples** (en haut à gauche) remplace temporairement votre liste de macros par les macros d'exemple intégrées (boucles et conditions, rotation et orientation, parcours de la liste des cristaux, simulation de diffraction/d'image, séries d'inclinaison/d'énergie, et plus encore) ; en la désactivant, vos propres macros sont restaurées. Les exemples sont en lecture seule, mais vous pouvez les copier.

---

## Fonctionnalités d'édition

- **Indentation automatique** : <kbd>ENTER</kbd> commence la ligne suivante avec l'indentation de la ligne courante. Après une ligne qui se termine par `:` (`def`/`if`/`for`/etc.), un niveau supplémentaire (4 espaces) est ajouté.
- **Retour arrière intelligent** : à l'intérieur des espaces de début, <kbd>BACKSPACE</kbd> supprime un niveau d'indentation complet (4 espaces).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>** : insère / supprime un niveau d'indentation à l'emplacement du curseur, ou sur chaque ligne sélectionnée.
- **Autocomplétion** : pendant la saisie, une fenêtre liste les noms de fonctions et les mots-clés du langage correspondants, avec une infobulle décrivant l'entrée en surbrillance. Les touches fléchées permettent de naviguer, <kbd>ENTER</kbd> ou <kbd>TAB</kbd> valide, <kbd>ESC</kbd> annule.

---

## Exécution des macros

- **Run macro** : exécute le code jusqu'à la fin. L'exécution ne peut pas être interrompue.
- **Step by step** : met en pause avant chaque ligne, avec les variables locales dans le panneau de débogage. Utilisez <kbd>F10</kbd> ou le bouton **Next step (F10)** pour avancer, ou **Stop** pour interrompre.

---

## Prise en charge du langage Python

Les macros s'exécutent sous **IronPython 3.4** ; toutes les fonctionnalités de Python ne sont donc pas disponibles.

### Préimporté

- **`math`** : utilisez `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. sans `import`.

### Utilisable

- Flux de contrôle : `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Littéraux : `True`, `False`, `None`
- Fonctions intégrées : `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- La disponibilité des modules de la bibliothèque standard autres que `math` dépend de l'environnement d'exécution.

### Sortie et fichiers

- **`print()`** : l'éditeur de macros n'affiche pas la sortie. Pour examiner les valeurs, utilisez **Step by step** et le panneau de débogage. La sortie peut être récupérée lorsque la macro est exécutée avec l'option de ligne de commande `/o`, par le [canal nommé](3-external-control.md) ou par un [assistant IA](4-ai-mcp.md#own-macros).
- **Entrées/sorties de fichiers** (`open`, `with open`) : utilisez plutôt les fonctions `ReciPro.File.*`.

### Fonctionnalités indisponibles

- **`input()`**. Il n'y a pas d'entrée standard.
- **Paquets à extension C** : `numpy`, `scipy`, `pandas`, `matplotlib` — non compatibles avec IronPython.

---

## Accès à l'API

Les classes intégrées de l'API de macros sont des champs de **`ReciPro`** :

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristal courant : lire, créer, modifier
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2) : détection des taches et recherche d'orientation
ReciPro.StructureViewer.*  # Export d’images et de modèles 3D (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD : orientation à partir d’une figure mesurée, figures calculées
ReciPro.ApiVersion     # Version de l’API des macros (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

La fenêtre d'autocomplétion insère la forme complète `ReciPro.Class.Member`, si bien que vous avez rarement besoin de taper le préfixe à la main.

Voir [20.1. Fonctions intégrées](1-built-in-functions.md) pour la référence complète de l'API.

---

## Messages d'erreur

Lorsqu'une macro échoue, une boîte de dialogue affiche le traceback Python :

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

L'éditeur sélectionne automatiquement la ligne signalée dans le traceback (le cadre le plus interne). Les erreurs de syntaxe sont signalées avec leurs numéros de ligne avant le démarrage de l'exécution.

---

## Voir aussi

- [20.1. Fonctions intégrées](1-built-in-functions.md)
- [20.2. Exemples](2-examples.md)
- [20.3. Contrôle externe (ligne de commande et tube nommé)](3-external-control.md)
- [20.4. Utiliser ReciPro avec un assistant IA (MCP)](4-ai-mcp.md)
