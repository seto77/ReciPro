---
title: Macro
---

# Macro

ReciPro inclut un système de macros basé sur **IronPython** permettant d'automatiser les opérations sur les cristaux, les simulations de diffraction et les simulations d'images au moyen de scripts.

![Éditeur de macros](../../assets/cap-fr-auto/FormMacro.png)

Dans la capture d'écran ci-dessus, l'option **Afficher les exemples** est activée, ce qui affiche les macros d'exemple intégrées. La liste des macros se trouve à gauche, l'éditeur de code à droite, et une table d'aide des fonctions intégrées en bas.

---

## Raccourcis clavier et souris

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Enregistrer le texte de l'éditeur dans l'entrée sélectionnée de la liste des macros si le nom saisi correspond à celui de cette entrée |
| <kbd>F10</kbd> | Avancer d'un pas (pendant l'exécution pas à pas) |
| Double-cliquer sur une ligne de la liste d'aide des fonctions | Insérer la signature de cette fonction à l'emplacement du curseur |
| Déposer un fichier `.mcr` sur la fenêtre | Le charger dans l'éditeur et l'ajouter à la liste des macros (le nom du fichier devient le nom de la macro) |

Les boutons **Run macro**, **Step by step** et **Stop** n'ont pas de raccourci clavier. Après avoir cliqué sur **Step by step**, cliquez sur **Next step (F10)** ou appuyez sur <kbd>F10</kbd> pour passer à l'étape suivante.

→ Voir **[21. Raccourcis clavier et souris](../21-shortcuts.md)** pour avoir une vue d'ensemble de chaque fenêtre.

---

## Présentation

Les macros sont écrites en syntaxe Python. À l'aide des classes et fonctions intégrées de ReciPro, vous pouvez effectuer par programmation les mêmes opérations que celles disponibles via l'interface graphique.

- **Langage** : Python 3 (IronPython 3.4)
- **Stockage** : format binaire compressé dans le Registre Windows (conservé d'une session à l'autre)
- **Accès** : **Macro > Editor** dans le menu de la fenêtre principale ouvre l'éditeur de macros. Chaque macro de la liste est aussi ajoutée comme élément du menu **Macro** ; la choisir l'exécute directement

---

## Fenêtre de l'éditeur

L'éditeur de macros se compose des zones suivantes :

| Zone | Rôle |
|------|---------|
| **Liste des macros** (à gauche) | Macros enregistrées. `Add` ajoute une nouvelle macro, `Replace` écrase celle sélectionnée, `Delete` la supprime. Les boutons ↑ et ↓ modifient l'ordre de la liste. |
| **Champ de nom** (en haut) | Identifiant de la macro en cours d'édition. |
| **Menu File** | **Load file...** lit un fichier `.mcr` (UTF-8) et l'ajoute à la liste ; **Save file...** écrit le texte de l'éditeur dans un fichier `.mcr`. |
| **Zone de code** (à droite) | Éditeur de code Python avec gouttière de numéros de ligne, indentation automatique et fenêtre d'aide de syntaxe. |
| **Table des fonctions intégrées** (en bas) | Liste des fonctions/propriétés intégrées fournies par ReciPro, chacune accompagnée d'une description d'aide. Une référence pendant l'écriture du code. |
| **Barre d'état** (tout en bas) | Affiche la position actuelle du curseur sous la forme `Line N, Col M`. |
| **Panneau de débogage** (visible en mode pas à pas) | Liste les variables locales à la ligne courante. |

La barre de titre affiche **`Macro*`** (avec un astérisque) tant qu'il existe des modifications non enregistrées, et revient à **`Macro`** après Add / Replace / <kbd>CTRL</kbd>+<kbd>S</kbd>.

### Macros d'exemple

L'activation de **Afficher les exemples** (en haut à gauche) remplace temporairement votre liste de macros par les macros d'exemple intégrées (boucles et conditions de base, fonctions mathématiques, rotation/alignement, parcours de la liste des cristaux, simulation de diffraction/d'image, séries d'inclinaison/d'énergie, informations sur les réflexions, et plus encore). Les exemples sont en lecture seule et affichés dans la langue actuelle de l'interface ; utilisez-les pour apprendre ou comme point de départ à copier. En la désactivant, vos propres macros sont restaurées.

---

## Fonctionnalités d'édition

- **Indentation automatique** : lorsque vous appuyez sur <kbd>ENTER</kbd>, la ligne suivante hérite des espaces de début de la ligne courante. Si la ligne se termine par `:` (après `def`/`if`/`for`/etc.), un niveau d'indentation supplémentaire (4 espaces) est ajouté automatiquement.
- **Retour arrière intelligent** : à l'intérieur des espaces de début, <kbd>BACKSPACE</kbd> supprime un niveau d'indentation complet (4 espaces) au lieu d'un seul caractère.
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>** :
  - Sans sélection : insère / supprime un niveau d'indentation à l'emplacement du curseur.
  - Sélection multiligne : indente / désindente toutes les lignes sélectionnées en une fois.
- **Autocomplétion** : pendant la saisie, une fenêtre liste les noms de fonctions et les mots-clés du langage correspondants. Les touches fléchées permettent de naviguer, <kbd>ENTER</kbd> ou <kbd>TAB</kbd> valide, <kbd>ESC</kbd> annule.
- **Aide par infobulle** : survoler une entrée d'autocomplétion sélectionnée affiche sa documentation.

### Raccourcis clavier

| Raccourci | Action |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Remplacer le contenu de la macro sélectionnée par le code actuel si le nom saisi correspond à celui de cette macro |
| <kbd>F10</kbd> | Passer à la ligne suivante (en mode pas à pas) |
| <kbd>ENTER</kbd> | Insérer un saut de ligne avec indentation automatique |
| <kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd> | Indenter / désindenter |
| <kbd>BACKSPACE</kbd> | Supprimer un niveau d'indentation si l'on se trouve dans les espaces de début |
| <kbd>CTRL</kbd>+<kbd>↑</kbd> / <kbd>CTRL</kbd>+<kbd>↓</kbd> | Sans effet — utilisez les boutons ↑ et ↓ pour réordonner les macros |

---

## Exécution des macros

Deux modes d'exécution :

- **Run macro** : exécute le code jusqu'à la fin. En cas d'erreur, une boîte de dialogue apparaît affichant le traceback Python et la ligne fautive est mise en surbrillance dans l'éditeur.
- **Step by step** : met en pause avant chaque ligne. Le panneau de débogage affiche les variables locales. Utilisez <kbd>F10</kbd> (ou le bouton **Next step (F10)**) pour avancer, ou **Stop** pour interrompre.

**Stop** ne fonctionne qu’en mode **Step by step**. Une macro lancée avec **Run macro** s’exécute sur le thread de l’interface et ne peut pas être interrompue, car IronPython ne tient pas compte de `CancellationToken`.

---

## Prise en charge du langage Python

Cet environnement de macros est **IronPython 3.4**. Toutes les fonctionnalités de Python n'ont pas de sens ici.

### Préimporté

- **`math`** est importé au démarrage. Utilisez directement `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc.

### Utilisable

- Flux de contrôle : `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Littéraux : `True`, `False`, `None`
- Fonctions intégrées : `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- `math` est déjà importé. La disponibilité des autres modules de la bibliothèque standard dépend de l'environnement d'exécution.

Ces éléments de base sont préenregistrés dans la fenêtre d'autocomplétion, vous pouvez donc les découvrir en tapant les premières lettres.

### Sortie et fichiers

- **`print()`**. L'éditeur de macros n'affiche pas la sortie. Pour examiner les valeurs, utilisez **Step by step** et le panneau de débogage. Lors d'une exécution externe, la sortie peut être récupérée avec l'option de ligne de commande `/o`, par le [canal nommé](3-external-control.md) ou par un [assistant IA](4-ai-mcp.md#own-macros).
- **Fichiers**. Utilisez `ReciPro.File.*` pour lire et écrire des données cristallographiques et du texte. Si vous utilisez la fonction Python `open()`, placez-la dans un bloc `with open(...)` pour assurer la fermeture du fichier.

### Fonctionnalités indisponibles

- **`input()`**. Il n'y a pas d'entrée standard.
- **Paquets à extension C** : `numpy`, `scipy`, `pandas`, `matplotlib` — non compatibles avec IronPython.

---

## Accès à l'API

L'API de macros de ReciPro est exposée sous le nom de premier niveau **`ReciPro`**. Chaque classe intégrée est un champ de `ReciPro` :

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristal courant : lire, créer, modifier
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2) : détection des taches et recherche d'orientation
ReciPro.StructureViewer.*  # Visionneuse de structure : export d'image et de modèle 3D
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.ApiVersion     # Version de l’API des macros (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

La fenêtre d'autocomplétion affiche toujours la forme complète `ReciPro.Class.Member` et l'insère telle quelle, si bien que vous avez rarement besoin de taper le préfixe à la main.

Voir [20.1. Fonctions intégrées](1-built-in-functions.md) pour la référence complète de l'API.

---

## Messages d'erreur

Lorsqu'une macro échoue, une boîte de dialogue affiche le traceback Python au format standard :

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

L'éditeur sélectionne automatiquement la ligne signalée dans le traceback (le cadre le plus interne), de sorte que vous pouvez corriger le problème immédiatement. Les erreurs de syntaxe sont également signalées avec leurs numéros de ligne, avant le démarrage de l'exécution.

---

## Voir aussi

- [20.1. Fonctions intégrées](1-built-in-functions.md)
- [20.2. Exemples](2-examples.md)
- [20.3. Contrôle externe (ligne de commande et tube nommé)](3-external-control.md)
- [20.4. Utiliser ReciPro avec un assistant IA (MCP)](4-ai-mcp.md)
