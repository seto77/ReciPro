# Fonctions intégrées

Référence complète des classes et fonctions disponibles dans les macros ReciPro.

---

## Classe File

Sans `filename`, une boîte de dialogue s'ouvre.

| Fonction | Description |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Afficher le dialogue de sélection de dossier, renvoyer le chemin choisi ; avec `filename`, renvoie plutôt le dossier qui le contient |
| `File.GetFileName()` | Afficher le dialogue de sélection de fichier, renvoyer le chemin choisi |
| `File.GetFileNames()` | Afficher le dialogue de sélection de fichiers multiples, renvoyer la liste des chemins |
| `File.ReadCrystalList(filename)` | Charger un fichier de liste de cristaux (*.xml) |
| `File.ReadCrystal(filename)` | Charger un fichier de cristal CIF/AMC. Si le fichier indiqué ne peut pas être lu, la macro s'arrête avec une erreur |
| `File.ExportAsCIF(filename)` | Exporter le cristal actuel au format CIF |
| `File.ReadText(filename)` | Lire un fichier texte (UTF-8) et le renvoyer comme chaîne |
| `File.SaveText(textData, filename)` | Enregistrer `textData` dans un fichier (UTF-8) |

---

## Classe Crystal

Lit le cristal sélectionné, et crée et modifie des cristaux.

### Lecture

| Propriété / Fonction | Description |
|---|---|
| `Crystal.Name` | Nom du cristal |
| `Crystal.ChemicalFormula` | Formule chimique |
| `Crystal.Density` | Densité (g/cm³) |
| `Crystal.GetCellInAng()` | Constantes de maille sous la forme `[a, b, c, alpha, beta, gamma]` (Å, degrés) |
| `Crystal.SpaceGroupName` | Symbole Hermann–Mauguin du groupe d'espace, avec le suffixe de configuration (`:2`, `:H`, …) le cas échéant |
| `Crystal.SpaceGroupNumber` | Numéro du groupe d'espace des International Tables (1–230) |
| `Crystal.HasPending` | Si un brouillon est ouvert |
| `Crystal.GetDSpacingInAng(h, k, l)` | Distance interréticulaire de (hkl) en Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Angle entre les normales de deux plans (degrés ; 180 = antiparallèles) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Angle entre deux directions (degrés) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Angle entre la normale d'un plan et une direction (degrés ; 90 = la direction est dans le plan) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Axe de zone `[u, v, w]` de deux plans (plus petits entiers ; `[0, 0, 0]` s'ils sont parallèles) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Plan `[h, k, l]` contenant deux directions |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Plans / directions équivalents dans la classe de Laue ; leur nombre est la multiplicité |
| `Crystal.GetExtinctionRule(h, k, l)` | La règle d'extinction qui interdit (hkl), ou `''` si la réflexion est permise |
| `Crystal.GetStructureFactor(h, k, l, source)` | Facteur de structure cinématique `[amplitude, phase (degrés)]` avec les paramètres de déplacement ; `source` = `'electron'` (Å, par défaut) ou `'xray'` (électrons) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexe un cliché de taches mesuré : à partir des distances interréticulaires (Å) de deux taches et de l'angle (degrés) entre elles, avec le faisceau direct comme sommet, renvoie les axes de zone candidats dans les tolérances, le meilleur `score` d'abord, sous forme de lignes `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valeurs calculées). Par défaut : 2 %, 2°, 10 résultats ; `d3` (la distance entre les taches exprimée en distance interréticulaire) est une vérification facultative ; les taches interdites sont exclues sauf avec `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Pics de diffraction sur poudre, une ligne par réflexion : `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d en Å, 2θ en degrés, pic le plus fort = 100), par d décroissant ; les réflexions de même d partagent le numéro de pic. `radiation` vaut `'xray'` (par défaut), `'neutron'` ou `'electron'` ; `wavelengthInAng` 0 signifie Cu Kα1 pour les rayons X et 200 kV pour les électrons (obligatoire pour les neutrons) ; le domaine est 2θ ≤ `twoThetaMaxDeg` (120° par défaut) et d ≥ `dMinInAng` (0,8 Å par défaut pour les électrons). Intensités cinématiques ; pour les rayons X, avec le facteur de Lorentz-polarisation et, si `anomalousDispersion` vaut `True` (par défaut), f′ et f″ ; les réflexions interdites par le groupe d'espace sont omises |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trajectoires d'électrons par Monte Carlo (le modèle de la fenêtre des trajectoires d'électrons) dans un échantillon plan et épais de la composition et de la densité du cristal courant, à `voltageKv` (5 à 30 kV, 20 par défaut), inclinaison `tiltDeg` (0 à 80°, 0 par défaut) et `electrons` électrons (100 à 20000, 5000 par défaut). Renvoie `[profondeur de pénétration p50, p90, p95, profondeur de perte p50, p90, p95, rayon de perte p50, p90, p95, coefficient de rétrodiffusion, son intervalle à 95 % bas, haut, énergie moyenne des rétrodiffusés (keV), portée de Kanaya–Okayama]` (longueurs en nm ; p50, etc. sont des centiles). La profondeur de pénétration est le point le plus profond de chaque électron ; le p90 de la perte est la profondeur (ou distance au point d'entrée) qui contient 90 % de l'énergie déposée. Les valeurs varient légèrement d'une exécution à l'autre |
| `Crystal.GetAtoms()` | Atomes du cristal courant sous forme de tableau d’objets, dans l’ordre de la liste des atomes, avec `Label`, `Element`, `X`, `Y`, `Z` (coordonnées fractionnaires), `Occ` (occupation), `BIso` (B en Å² ; valeur équivalente pour un atome anisotrope ; 0 = non donnée), `UAniso` (`[U11, U22, U33, U12, U13, U23]` en Å² ; `None` pour un atome isotrope), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` et `EquivalentPositions` (toutes les positions équivalentes `[x, y, z]` de la maille). B = 8π²U. Si B n’est pas donné, les calculs d’EBSD et de lignes de Kikuchi dynamiques utilisent 0,5 Å², les autres 0 |

### Création et édition (brouillon → Commit)

Démarrez un **brouillon en attente**, remplissez-le avec les setters, puis appelez `Commit()` : il valide tout et applique le brouillon comme cristal courant (la fenêtre principale et tous les simulateurs ouverts se mettent à jour). Un `Commit()` en échec signale toutes les erreurs de validation ensemble, ne change rien et conserve le brouillon, qui peut donc être corrigé puis recommitté.

| Fonction | Description |
|---|---|
| `Crystal.BeginCreate(name)` | Démarrer un brouillon pour un nouveau cristal |
| `Crystal.BeginEdit()` | Démarrer un brouillon depuis le cristal courant (maille, groupe d'espace, atomes et orientation sont repris) |
| `Crystal.LoadCifText(cifText)` | Démarrer un brouillon depuis un texte CIF (le contenu d'un fichier .cif, pas un chemin) |
| `Crystal.SetName(name)` | Renommer le brouillon |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de maille en **Å et degrés**. Les arguments omis ne gardent pas leur valeur précédente, mais sont déduits des contraintes du groupe d'espace (pour un cristal cubique, `a` suffit) ; les valeurs explicites qui les contredisent déclenchent une erreur |
| `Crystal.SetSpaceGroup(symbol)` | Groupe d'espace par symbole (HM court/complet ou Hall ; espaces et `_` ignorés). Ajoutez la configuration (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quand le groupe en a plusieurs — un symbole ambigu déclenche une erreur listant les candidats |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Groupe d'espace par numéro IT (1–230) ; `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) choisit parmi plusieurs configurations |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Ajouter un atome de l'unité asymétrique : symbole de l'élément, coordonnées fractionnaires, occupation (0 < occ ≤ 1, défaut 1) et B isotrope en Å² (défaut 0). Positions équivalentes, lettres de Wyckoff et multiplicités sont déduites automatiquement |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Modifier un atome du brouillon. `index` est son numéro (à partir de 0) dans `GetAtoms()` juste après `BeginEdit()` ; les atomes ajoutés par `AddAtom` viennent ensuite. Seuls les arguments donnés sont modifiés ; leurs unités et leurs limites sont celles de `AddAtom`. Avec `bIso`, l’atome devient isotrope. Les autres atomes du même site ne changent pas : modifiez-les aussi pour que la somme des occupations ne dépasse pas 1. Pour un brouillon issu de `LoadCifText`, appelez d’abord `Commit()` puis `BeginEdit()` |
| `Crystal.ClearAtoms()` | Retirer tous les atomes du brouillon |
| `Crystal.Commit()` | Valider le brouillon et l'appliquer comme cristal courant |
| `Crystal.Cancel()` | Abandonner le brouillon |

```python
ReciPro.Crystal.BeginCreate('NaCl')
ReciPro.Crystal.SetSpaceGroup('Fm-3m')
ReciPro.Crystal.SetCellInAng(5.6402)
ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
ReciPro.Crystal.Commit()

base = ReciPro.Crystal.GetCellInAng()
for k in range(-2, 3):
    ReciPro.Crystal.BeginEdit()
    ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
    ReciPro.Crystal.Commit()
```

Le `BeginEdit()` suivant part du cristal **mis à jour** : les changements s'accumulent — pour un balayage en valeurs absolues, lisez les valeurs de base avant la boucle, comme ci-dessus. Pour inscrire le cristal dans la liste des cristaux, appelez `CrystalList.Add()`. Redéfinir `CrystalList.SelectedIndex` ramène au cristal de la liste.

---

## Classe CrystalList

| Fonction / Propriété | Description |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obtenir/définir l'index du cristal sélectionné |
| `CrystalList.SelectByName(name)` | Sélectionner la première correspondance exacte (casse respectée, espaces au début et à la fin ignorés) et renvoyer True. Si le nom est vide ou introuvable, renvoie False sans modifier la sélection |
| `CrystalList.Count` | Nombre de cristaux présents dans la liste |
| `CrystalList.Add()` | Ajouter le cristal actuel à la liste |
| `CrystalList.Replace()` | Remplacer le cristal sélectionné |
| `CrystalList.Delete()` | Supprimer le cristal sélectionné |
| `CrystalList.ClearAll()` | Effacer tous les cristaux |
| `CrystalList.MoveUp()` | Déplacer le cristal sélectionné vers le haut |
| `CrystalList.MoveDown()` | Déplacer le cristal sélectionné vers le bas |

---

## Classe Dir

| Fonction | Description |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Définir l'orientation par les angles d'Euler (radians / degrés). `Dir.EulerInDegree` est identique à `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Tourner autour d'un axe arbitraire (radians / degrés) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Tourner autour de l'axe de zone [uvw] (radians / degrés) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Tourner autour de la normale au plan (hkl) (radians / degrés) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Placer la normale au plan perpendiculaire à l'écran, dirigée vers vous. `upAxis` : la direction `[u, v, w]` de ce plan qui pointe vers le haut de l’écran. Si elle est omise, l’axe affiché dans la fenêtre principale est utilisé s’il est dans le plan ; sinon, le haut est choisi automatiquement. Pour un échantillon EBSD, donnez la surface comme plan et la direction descendante de la pente comme `upAxis` |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Placer l'axe de zone perpendiculaire à l'écran. `upPlaneNormal` : le plan `[h, k, l]` dont la normale pointe vers le haut de l’écran. S’il est omis, le plan affiché dans la fenêtre principale est utilisé s’il contient l’axe ; sinon, le haut est choisi automatiquement |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Obtenir l'orientation actuelle en angles d'Euler Z-X-Z `[phi, theta, psi]` (radians / degrés) |
| `Dir.GetRotationMatrix()` | Obtenir la matrice de rotation actuelle sous forme de tableau à neuf éléments `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — la même convention que `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Définir l'orientation à partir de neuf éléments de matrice de rotation (validés et réorthonormalisés avant application) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | En prenant l'orientation actuelle comme celle des inclinaisons `tiltX`, `tiltY` (degrés) d'un porte-objet à double inclinaison, renvoie les Tilt X et Tilt Y qui amènent l'axe de zone [uvw] (et, avec `includeEquivalent`, ses axes équivalents, inversion comprise) le long du faisceau, sous forme de lignes `[u, v, w, tiltX, tiltY, angle, reachable]` (angles en degrés, `reachable` 1 ou 0), les accessibles et les plus proches d'abord. Les réglages sont ceux de la fenêtre Simulation du porte-objet MET : `tiltXDirection` est la direction de l'écran vers laquelle une inclinaison X positive déplace le faisceau sur le cristal (−29° par défaut ; l'axe de rotation est à 90° de celle-ci), `tiltYPlus` la polarité de Tilt Y, et les limites valent ±30° par défaut (valeur indicative) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Les axes de zone d'indices jusqu'à `maxIndex` (1–6) accessibles dans les limites d'inclinaison, le plus proche d'abord, dans les mêmes lignes que `HolderTilts` (20 résultats par défaut) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Position du pôle du plan (i1 i2 i3) (`isPlane` True, par défaut) ou de la direction [i1 i2 i3] du cristal courant sur une projection stéréographique centrée sur la direction [`centerU` `centerV` `centerW`] (par défaut [001]), sous la forme `[x, y, angle au centre, azimut, supérieur]`. x et y sont sur le cercle unité de la projection (droite et haut positifs), angles en degrés, azimut dans le sens trigonométrique depuis la droite (NaN au centre), supérieur 1 (côté de l'observateur) ou 0 (côté opposé, à la position miroir). Wulff (conforme) par défaut, Schmidt (équivalent) si `schmidt` vaut True. Le haut est l'axe c projeté sur la figure (l'axe b si le centre est selon c), indépendamment de l'orientation de la fenêtre principale |

Les angles d'Euler ne sont pas uniques pour θ = 0 ou 180° : `GetEuler()` peut renvoyer d'autres nombres que ceux donnés à `Euler()`, pour la même orientation. Pour enregistrer et restaurer exactement l'orientation, utilisez `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convention complète est décrite dans [4. Géométrie de rotation](../4-rotation-geometry.md).

---

## Classe DifSim

### Contrôle de la fenêtre

`DifSim.Open()` / `DifSim.Close()`

### Source d'ondes

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Propriétés

| Propriété | Type | Description |
|----------|------|-------------|
| `Energy` | double | Énergie (keV pour les rayons X et les électrons, meV pour les neutrons) |
| `Wavelength` | double | Longueur d'onde (nm) |
| `Thickness` | double | Épaisseur de l'échantillon (nm) |
| `NumberOfDiffractedWaves` | int | Nombre d'ondes de Bloch |
| `PrecessionAngle` | double | Demi-angle au sommet du cône de précession en mode précession (électrons) (mrad) |
| `PrecessionSteps` | int | Nombre de directions du faisceau sur le cône de précession. 0 = automatique (par défaut), d'après l'angle de précession et l'épaisseur |
| `CameraLength2` | double | Longueur de caméra (mm) |
| `ExcitationError` | double | Rayon des taches (nm⁻¹) : en mode cinématique/erreur d'excitation, `SpotInfo()` exporte les réflexions dont \|Sg\| est inférieur ou égal à cette valeur |
| `SkipRendering` | bool | Effectif uniquement en mode dynamique (`Calc_Dynamical()`) : le calcul s'exécute toujours (`SpotInfo()` reste valide), mais les taches ne sont pas dessinées à l'écran. Les images enregistrées les contiennent |

### Mode de faisceau

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Mode de calcul

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Paramètres d'image

| Propriété / Fonction | Description |
|---------------------|-------------|
| `ImageResolutionInMM` | Résolution (mm/pixel) |
| `ImageResolutionInNMinv` | Résolution (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | Taille de l'image (pixels) |
| `ImageSize(w, h)` | Définir la taille de l'image |

### Détecteur

| Propriété | Description |
|----------|-------------|
| `Tau` / `TauInDeg` | Angle d'inclinaison du détecteur τ (rad / deg) |
| `Phi` / `PhiInDeg` | Axe de rotation du détecteur φ (rad / deg) |
| `Foot(x, y)` | Position (mm) du pied de la perpendiculaire abaissée de l'échantillon sur le détecteur, mesurée depuis le centre de l'image ; le centre de l'image lui-même se trouve aux coordonnées détecteur (−x, −y). Désactive **Fixer** |

### Inclinaison du porte-échantillon et CBED

| Fonction | Description |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Règle les inclinaisons absolues X et Y en degrés et renvoie la paire appliquée. Direction et polarité comme pour Dir.HolderTilts. Avec `linkOnly=True`, associe l’orientation actuelle aux angles indiqués sans faire tourner le cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Identique, avec tous les angles en radians. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Règle le demi-angle de convergence et le pas (mrad), la première épaisseur (nm) et le nombre de faisceaux. Sans endNm, une seule épaisseur est utilisée. Pour une série, stepNm doit diviser exactement l’intervalle. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Ouvre la fenêtre de diffraction électronique et attend la fin du calcul CBED. Renvoie le nombre d’épaisseurs et affiche la première |
| `SelectCBEDThickness(index)` | Affiche l’épaisseur à l’indice donné (à partir de 0) et renvoie sa valeur en nm |
| `CBEDDiskInfo()` | Renvoie l’intensité moyenne et maximale de chaque disque à chaque épaisseur sous forme de texte CSV, avec les indices, `d(nm)` (`Infinity` pour le faisceau direct) et les composantes de **g**. `ThicknessIndex` est le numéro à donner à `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Nombre n de pixels sur le diamètre d’un disque (2 × `convergenceMrad` / `angularStepMrad`, arrondi à l’entier supérieur) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Renvoie les intensités d’un disque sous forme de tableau de n × n valeurs, ligne par ligne depuis le haut et de gauche à droite : `values[row * n + column]`. Les pixels hors du cercle valent NaN. En sin θ, le pas des pixels est 2 sin α/(n − 1) (α : demi-angle de convergence) et le centre est en (n − 1)/2 ; les pixels les plus à l’extérieur dépassent donc légèrement α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixels sur le diamètre du disque 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

Les trois dernières renvoient les résultats de `SimulateCBED()` ; appelez-les pendant que la fenêtre CBED est ouverte. Les intensités correspondent à une onde incidente d’intensité 1 dans chaque direction, avant l’addition des disques qui se recouvrent. En LACBED, seul le disque 000 est disponible. Appelez `Source_Electron()` avant de régler `Energy`. Le réglage **Correction des faisceaux faibles** de la fenêtre CBED s’applique aussi aux macros.

La macro suivante remplace une partie du Mg du site M1 de la forstérite par du Fe et enregistre les intensités des disques pour chaque composition.

```python
if not ReciPro.CrystalList.SelectByName("Mg2SiO4 (forsterite)"):
    raise ValueError("forsterite is not in the crystal list")
c, d = ReciPro.Crystal, ReciPro.DifSim
atoms = c.GetAtoms()
m1 = [a.Label for a in atoms].index("Mg1")
c.BeginEdit()
c.UpdateAtom(m1, occ=0.999)
c.AddAtom("Fe1", "Fe", atoms[m1].X, atoms[m1].Y, atoms[m1].Z, 0.001, atoms[m1].BIso)
c.Commit()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
d.Source_Electron()
d.Energy = 200
d.SetCBED(3, 0.5, 50, 64)
text = ""
for x in [0.1, 0.2, 0.3]:
    c.BeginEdit()
    c.UpdateAtom(m1, occ=1 - x)
    c.UpdateAtom(len(atoms), occ=x)
    c.Commit()
    d.SimulateCBED()
    text += "# Fe on M1 = %g\n" % x + d.CBEDDiskInfo()
ReciPro.File.SaveText(text)
```

### Sortie

Sans `filename`, une boîte de dialogue s'ouvre.

| Fonction | Description |
|----------|-------------|
| `SaveAsTif(filename)` | Enregistrer le cliché au format TIFF, avec les superpositions et les couleurs affichées |
| `SaveAsEmf(filename)` | Enregistrer le cliché et les superpositions au format EMF (SVG ou PDF si le nom de fichier se termine par `.svg` ou `.pdf`) |
| `SaveAsPng(filename)` | Enregistrer le diagramme actuel au format PNG |
| `RunInfo()` | Renvoie sous forme de texte en anglais les conditions du cliché actuel : cristal, tension ou longueur d'onde, épaisseur, nombre de faisceaux, orientation du cristal, modèles et géométrie du détecteur. `SaveAsPng` et `SaveAsTif` enregistrent les mêmes conditions dans le fichier. En mode CBED, ce sont les conditions des disques calculés |
| `SpotInfo()` | Obtenir les données des taches sous forme de chaîne CSV. En SAED dynamique, φ est l’amplitude complexe à la sortie. En PED, `φ_re` est la racine carrée de l’intensité moyennée sur les orientations et `φ_im` est nul |

Exemple : enregistrer des images TIFF à 10, 20 et 30 nm pour le cristal actif.

```python
d = ReciPro.DifSim
d.Source_Electron()
d.Energy = 200
d.SetCBED(2, 0.5, 10, 64, 30, 10)
for i in range(d.SimulateCBED()):
    nm = d.SelectCBEDThickness(i)
    d.SaveAsTif("cbed_%g_nm.tif" % nm)
```

---

## Classe SpotID

Pilote [Spot ID v2](../11-spot-id-v2.md) depuis une macro, sans toucher à la fenêtre. `FindSpots()` et `Identify()` ne rendent la main qu'une fois le travail terminé.

### Contrôle de la fenêtre

`SpotID.Open()` / `SpotID.Close()`

### Source d'onde

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Déroulement

| Fonction | Description |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Charger un fichier comme le fait **Fichier > Charger** : un `.csv` est lu comme liste de taches (une image doit avoir été chargée au préalable), toute autre extension comme image de cliché de diffraction (dm3, dm4, mrc, ipa, tif et autres formats pris en charge). Sans `filename`, une boîte de dialogue s'ouvre |
| `SpotID.FindSpots()` | Détecter les taches de l'image chargée et les ajuster, comme le fait le bouton **Détecter & ajuster les taches** |
| `SpotID.Identify()` | Chercher les orientations qui expliquent les taches détectées, comme le fait le bouton **Identifier les taches**, et renvoyer le nombre de candidats. Les cristaux testés sont ceux sélectionnés dans la liste de cristaux de la fenêtre principale. Renvoie 0 sans chercher si aucune image n'est chargée, si moins de deux taches sont enregistrées ou si aucun cristal n'est sélectionné |
| `SpotID.CandidateList()` | Renvoyer la liste des orientations candidates sous forme de texte CSV |
| `SpotID.SpotList()` | Renvoyer les taches observées sous forme de texte CSV, avec les mêmes colonnes que le bouton **Enregistrer** de **Informations sur la tache**. Associé à `File.SaveText()`, il produit un fichier que `LoadFile()` sait relire |

`CandidateList()` donne, pour chaque candidat : le nom du cristal, les angles d'Euler Z-X-Z (degrés), les neuf éléments R11–R33 de la matrice de rotation (repère du cristal vers le repère du laboratoire, appliquée à des vecteurs colonnes), le résidu quadratique moyen (nm⁻²) et l'affectation des taches observées à des indices *hkl*. Les candidats sont classés par nombre de taches affectées (décroissant), puis par résidu (croissant). Le séparateur décimal est toujours un point.

### Propriétés

| Propriété | Type | Description |
|-----------|------|-------------|
| `Energy` | double | Énergie du faisceau (keV pour les rayons X et les électrons, meV pour les neutrons) |
| `CameraLength` | double | Longueur de caméra (mm) |
| `PixelSizeInMM` | double | Taille de pixel (mm). L'écrire bascule l'unité de taille de pixel en mm ; la lire ne la change pas |
| `PixelSizeInNMinv` | double | Taille de pixel (nm⁻¹). L'écrire bascule l'unité en nm⁻¹ ; la lire ne la change pas |
| `MaxNumberOfSpots` | int | Nombre maximal de taches que `FindSpots()` peut détecter |
| `NearestNeighbor` | int | Écart minimal autorisé entre taches détectées (pixels) |
| `FittingRange` | double | Rayon de la région autour de chaque tache servant à l'ajustement du pic (pixels) |
| `AcceptableError` | double | Tolérance sur l'écart relatif de distance *d* lors de l'appariement des taches aux réflexions (%) |
| `IgnoreProhibitedReflections` | bool | Ignorer les réflexions cinématiquement interdites, qui peuvent tout de même apparaître par diffraction multiple. Toujours `true` pour les rayons X et les neutrons ; une valeur définie prend alors effet lorsque la source repasse aux électrons |
| `MultiGrain` | bool | Chercher plusieurs grains ; `False` signifie un grain unique |
| `MaxNumberOfGrains` | int | Nombre maximal d'orientations de grains recherchées lorsque `MultiGrain` vaut `True` |
| `NumberOfDetectedSpots` | int | Nombre de taches détectées (lecture seule) |
| `NumberOfCandidates` | int | Nombre de candidats trouvés par le dernier `Identify()` (lecture seule) |
| `SearchIncomplete` | bool | Indique si le dernier `Identify()` n'a examiné qu'une partie des orientations compatibles, trop nombreuses (grande maille ou `AcceptableError` élevé), de sorte que d'autres peuvent convenir tout aussi bien (lecture seule) |

---

## Classe StructureViewer

`SaveImage()` et `Export3DModel()` ouvrent d'abord la fenêtre si nécessaire.

| Fonction | Description |
|---|---|
| `StructureViewer.Open()` | Ouvrir la fenêtre de la visionneuse de structure |
| `StructureViewer.Close()` | Fermer la fenêtre de la visionneuse de structure |
| `StructureViewer.SaveImage(filename)` | Enregistrer la vue principale rendue en PNG, à la taille en pixels du champ **Taille (L×H)** ; sans `filename`, une boîte de dialogue s'ouvre |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exporter la structure affichée sous forme de modèle 3D, comme avec **Exporter le modèle 3D (3MF/STL/GLB)...** du menu **Fichier**. Seul `filename` est requis ; son extension détermine le format (`.stl` monochrome / `.3mf` en couleur selon l'élément / `.glb` pour la visualisation à l'écran ; aucune boîte de dialogue n'est ouverte). Le format GLB conserve l'orientation actuelle et ignore l'épaississement des liaisons. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (pour tous les formats ; pour reproduire la boîte de dialogue GLB, indiquez `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Avec `fixedScaleInMMperNm` > 0, plusieurs modèles partagent la même échelle. Renvoie une chaîne avec le nombre de triangles et les dimensions du modèle exporté |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classes HRTEM / STEM / Potential

Ces classes partagent de nombreux membres ; les tableaux ci-dessous utilisent donc des espaces réservés :

- **`#`** : commun à **HRTEM**, **STEM** et **Potential**. Remplacez `#` par le nom de la classe (par ex. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : commun à **HRTEM** et **STEM** uniquement.
- Les membres écrits avec un nom de classe explicite (`STEM.…` / `HRTEM.…`) appartiennent uniquement à cette classe. **Potential** n'a aucun membre propre.

### Contrôle de la fenêtre

| Fonction | Description |
|----------|-------------|
| `#.Open()` | Ouvrir la fenêtre du Simulateur HRTEM/STEM |
| `#.Close()` | Fermer la fenêtre du Simulateur HRTEM/STEM |
| `#.Simulate()` | Lancer la simulation avec les paramètres actuels ; lève une erreur tant qu'un calcul STEM est en cours |

### Microscope / optique

| Propriété / Fonction | Description |
|---------------------|-------------|
| `#.AccVol` | Tension d'accélération (kV) |
| `$.Thickness` | Épaisseur de l'échantillon (nm) |
| `$.Defocus` | Défocalisation (nm) |
| `$.Cs` | Aberration sphérique Cs (mm) |
| `$.Cc` | Aberration chromatique Cc (mm) |
| `$.DeltaV` | Dispersion en énergie ΔV, FWHM (eV) |
| `$.Scherzer` | Défocalisation de Scherzer (nm, lecture seule) |
| `STEM.ConvergenceAngle` | Demi-angle de convergence (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Demi-angle interne/externe du détecteur annulaire (mrad) |
| `STEM.EffectiveSourceSize` | Taille effective de la source, FWHM (pm) |
| `HRTEM.Beta` | Demi-angle d'illumination β (radians) |
| `HRTEM.ApertureSemiangle` | Demi-angle du diaphragme objectif (radians) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Décalage du diaphragme objectif (radians) |
| `HRTEM.OpenAperture` | Diaphragme objectif ouvert (true/false) |
| `HRTEM.PointResolution` | Résolution ponctuelle 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, lecture seule ; NaN si Cs = 0) |
| `HRTEM.InformationLimit` | Limite d'information √(πλΔ/2), où l'enveloppe de cohérence temporelle tombe à e<sup>−2</sup> (nm, lecture seule ; Δ est l'étalement de focalisation issu de Cc et ΔV ; NaN si l'un des deux vaut 0) |

### Propriétés de simulation

| Propriété / Fonction | Description |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Nombre demandé d'ondes diffractées (de Bloch) (non utilisé par `"shared_matrix"` de STEM) |
| `#.ImageWidth` / `#.ImageHeight` | Taille de l'image (pixels) |
| `#.ImageSize(width, height)` | Définir la taille de l'image (pixels) |
| `#.ImageResolution` | Résolution de l'image (nm/pixel) |
| `STEM.AngularResolution` | Résolution angulaire du faisceau convergent (mrad). La valeur 0 (par défaut) correspond au mode automatique ; une valeur spécifiée doit être comprise entre 0,001 et 1 et inférieure à `STEM.ConvergenceAngle`. Voir **Résolution angulaire** dans [Simulation STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) pour l'effet de chacune |
| `STEM.SliceThickness` | Épaisseur de tranche pour le calcul TDS (nm) ; utilisée seulement par la méthode Par direction |
| `STEM.Method` | Méthode de calcul : `"auto"` (par défaut ; utilise `"shared_matrix"`, ou `"per_direction"` si une option propre à `"per_direction"` est définie), `"shared_matrix"` (Matrice commune) ou `"per_direction"` (Par direction). Voir [Méthodes de calcul](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). À définir en premier : cela remet `TdsKernel` et `HolzBothSides` à leurs valeurs par défaut lorsque la méthode ne peut pas les utiliser (toujours avec `"auto"`) |
| `STEM.HolzBothSides` | Méthode Par direction seulement. Inclut dans la base de faisceaux les zones de Laue d’ordre supérieur des deux côtés de la couche zéro (true/false ; true par défaut). Voir [Sélection des faisceaux en mode Par direction](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = surtout le côté de la sphère d’Ewald seulement, ce qui, dans des essais, donnait un TDS trop faible de quelques pour cent même avec beaucoup de faisceaux. Non enregistré |
| `STEM.TdsKernel` | Méthode Par direction seulement. Noyau de détecteur du calcul TDS : `"default"` (identique à `"local"`), `"local"` (approximation locale ; peut donner une intensité diffuse négative dans un détecteur en champ clair étroit) ou `"midpoint"` (expérimental ; l’anneau du détecteur est décalé de l’impulsion moyenne de chaque paire de faisceaux). Avec des paramètres de déplacement anisotropes, `"local"` suit l'option **Utiliser le tenseur de déplacement complet pour l'absorption** et `"midpoint"` utilise la valeur B dans la direction de chaque réflexion. Non enregistré |
| `STEM.Threads` | Nombre maximal de threads utilisés pour le calcul STEM (0, par défaut = nombre de processeurs logiques disponibles). Utilisez une valeur positive, par exemple, si d’autres programmes sollicitent déjà le processeur ; l’image reste identique aux erreurs d’arrondi près. Non enregistré |
| `HRTEM.Mode_LinearImage()` | Utiliser le modèle d'image linéaire (quasi-cohérent) |
| `HRTEM.Mode_TCC()` | Utiliser le modèle TCC (transmission cross coefficient) |

### Mode image unique / série

| Propriété / Fonction | Description |
|---------------------|-------------|
| `$.SingleImageMode()` | Passer en mode image unique |
| `$.SerialImageMode(withThickness, withDefocus)` | Passer en mode image en série |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Épaisseur en série : début (nm) / pas (nm) / nombre |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Défocalisation en série : début (nm) / pas (nm) / nombre |

### Propriétés d'image

| Propriété / Fonction | Description |
|---------------------|-------------|
| `#.UnitCellVisible` | Afficher la maille élémentaire (true/false) |
| `#.LabelVisible` | Afficher l'étiquette de l'image (true/false) |
| `#.LabelSize` | Taille de police de l'étiquette |
| `#.ScaleBarVisible` | Afficher la barre d'échelle (true/false) |
| `#.ScaleBarLength` | Longueur de la barre d'échelle (nm) |
| `#.GaussianBlurEnabled` | Appliquer un flou gaussien (true/false) |
| `#.GaussianBlurFWHM` | FWHM du flou gaussien (pm) |
| `STEM.DisplayBoth()` | Afficher à la fois la composante élastique et la composante TDS |
| `STEM.DisplayElastic()` | Afficher uniquement la composante élastique |
| `STEM.DisplayTDS()` | Afficher uniquement la composante TDS (inélastique) |
| `STEM.EdxEnabled` | Calcule les cartes EDX (lacunes créées dans chaque couche interne). Pour calculer aussi les cartes de photons X caractéristiques, cochez **Séries de raies (Kα, Lα…)** dans la fenêtre STEM |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Renvoie les valeurs du signal STEM affiché (**Élast. &TDS**, **Élast.**, **TDS** ou carte EDX sélectionnée) du dernier calcul, avant la normalisation et le flou d’affichage, sous forme de tableau unidimensionnel contenant les lignes successives de l’image (largeur × hauteur éléments, ligne 0 en haut). Pour les trois premiers modes, chaque valeur représente la fraction des électrons incidents qui atteignent le détecteur. Les indices `thicknessIndex` et `defocusIndex` commencent à 0 et suivent l’ordre des images de la série. Omettez-les pour une image unique |
| `STEM.BasisSummary()` | Renvoie un résumé de la base de faisceaux du dernier calcul STEM. Par direction : nombre de faisceaux (demandé et réel), axe de zone et son écart par rapport au faisceau incident, faisceaux de chaque couche l de zone de Laue avec leur étendue dans le plan, faisceaux élastiques centrés dans l’anneau du détecteur, plus bas anneau HOLZ dans le détecteur avec le nombre de ses faisceaux dans la base, et options utilisées. Matrice commune : nombre et période des couches d'atomes, nombre et espacement des directions d'incidence pour lesquelles les ondes dans le cristal ont été calculées, et atomes dont la vibration thermique a été limitée |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Renvoie les valeurs de la dernière image HRTEM (intensité, avec le faisceau incident = 1) sous la même forme que `STEM.GetImageValues`. L’appel échoue si le dernier calcul ne concernait pas une image HRTEM ou s’il ne s’est pas terminé |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Renvoie sous forme de texte les conditions utilisées dans le dernier calcul STEM ou HRTEM (et non les réglages actuels) : cristal (avec un identifiant de sa structure), tension, nombre de faisceaux demandé et réel (sauf pour Matrice commune), optique, épaisseurs et valeurs de défocalisation, orientation du cristal, modèles de facteurs de diffusion et d'absorption, solveur et réglages du modèle différents de la valeur par défaut. L'appel échoue si le dernier calcul était de l'autre type ou ne s'est pas terminé |

### Enregistrer l'image

| Propriété / Fonction | Description |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Enregistrer au format PNG (dialogue si filename omis) |
| `#.SaveImageAsTif(filename)` | Enregistrer au format TIFF (dialogue si filename omis) |
| `#.SaveImageAsEmf(filename)` | Avec un nom de fichier, enregistre toujours en EMF ; `.emf` est ajouté s'il manque, même après `.svg` ou `.pdf`. Omettez le nom pour choisir EMF, SVG ou PDF dans la boîte de dialogue |
| `#.SaveIndividually` | En mode série, enregistrer chaque image séparément (true/false) |
| `#.OverprintSymbols` | Surimprimer maille élémentaire / étiquettes / barre d'échelle sur les images enregistrées (true/false) |

---

## Classe EBSD

Recherche l’orientation du cristal courant qui explique le mieux une figure EBSD mesurée, et calcule la figure de l’orientation courante. L’orientation est recherchée de la même façon que dans [Orientation à partir d’une figure EBSD mesurée](4-ai-mcp.md#ebsd-image). Vous y trouverez les images utilisables, la signification des résultats et les erreurs qu’une seule figure ne permet pas toujours de déceler (phase, inclinaisons, inversion gauche-droite).

| Fonction | Description |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Renvoie les orientations qui s’ajustent à la figure. Les arguments à partir de `voltageKv` peuvent être omis. Si le cristal, la tension ou l’inclinaison de l’échantillon diffère de l’appel précédent, le master pattern est d’abord calculé (une à deux minutes) ; pour comparer plusieurs phases sur de nombreuses images, placez donc la boucle sur les phases à l’extérieur |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Calcule la figure du cristal courant dans son orientation courante et l’enregistre en `.tif` (valeurs sur 32 bits), en `.csv` (valeurs) ou en `.png` (pour l’affichage ; le fond lisse est soustrait et les niveaux de gris sont étirés pour chaque image). L’orientation est celle du cristal par rapport à l’échantillon : n’y ajoutez pas l’inclinaison de l’échantillon. `width` et `height` sont les nombres de pixels du détecteur (32 à 2048). Les valeurs comprennent le fond lisse et leurs unités sont arbitraires : ne les comparez qu’entre des orientations du même cristal calculées avec les mêmes arguments. Les pixels qu’aucun électron n’atteint valent 0. Les autres arguments et la durée du calcul du master pattern sont ceux de `FitOrientation` |

| Argument | Description |
|----------|-------------|
| `filename` | Fichier image de la figure |
| `pixelSizeInMM` | Taille d’un pixel sur le détecteur (mm) : largeur du détecteur ÷ largeur de l’image. Elle est plus grande pour une image acquise avec binning |
| `patternCenterX`, `patternCenterY` | Centre de la figure depuis les bords gauche et **supérieur**, en fraction de la largeur et de la hauteur de l’image. Si votre logiciel EBSD compte depuis le bas, indiquez 1 − y |
| `distanceInMM` | Distance entre l’échantillon et le détecteur (mm) |
| `voltageKv` | Tension d’accélération (kV, 20 par défaut) |
| `sampleTiltDeg` | Inclinaison de l’échantillon (degrés, −70 par défaut). L’inclinaison habituelle de 70° vers le détecteur vaut −70 |
| `detectorTiltDeg` | Inclinaison du détecteur depuis l’horizontale (degrés, 90 par défaut = vertical) |
| `flipLeftRight` | `True` si l’image est inversée de gauche à droite par rapport à la vue depuis le détecteur vers l’échantillon (`False` par défaut) |
| `refineDetector` | Affiner aussi la position du détecteur (`True` par défaut). Le calcul dure alors environ dix fois plus longtemps : pour plusieurs images de même géométrie, affinez cette position sur une image, puis donnez les valeurs obtenues aux autres avec `False` |
| `maskRadius`, `maskColumn`, `maskRow` | Pour n’utiliser que l’intérieur d’un cercle : son rayon et son centre (pixels ; le pixel en haut à gauche est 0, 0). Un rayon de 0 (par défaut) utilise toute l’image. Si le centre est omis, c’est celui de l’image |
| `figureFilename` | Fichier PNG pour une image montrant côte à côte la figure mesurée et la figure ajustée. À partir de la deuxième candidate, le suffixe `_2`, `_3`, … est ajouté avant l’extension ; les fichiers d’un appel précédent ne sont pas supprimés, consultez donc `FigurePaths`. Si cet argument est omis, aucune image n’est enregistrée |

| Résultat | Description |
|----------|-------------|
| `Status` | Résultat : `"found"`, `"ambiguous"` ou `"not_found"` |
| `Warning` | Codes d’avertissement en une seule chaîne, séparés par `"; "` (vide s’il n’y en a pas) : `"EBSD_ORIENTATION_AMBIGUOUS"` = une autre orientation s’ajuste presque aussi bien, `"EBSD_FIT_NOT_CLEAR"` = l’ajustement n’est pas assez net, `"EBSD_DETECTOR_AT_LIMIT"` = la position du détecteur a atteint la limite de son domaine, `"IMAGE_SATURATED"` = l’image est peut-être saturée |
| `PatternWidth`, `PatternHeight` | Largeur et hauteur de l’image (pixels) |
| `FigurePaths` | Fichiers des images enregistrées, dans l’ordre de `Candidates` |
| `Candidates` | Tableau des orientations candidates, la meilleure en premier (vide pour `"not_found"`). Chaque candidate comporte les valeurs suivantes |
| `Rotation` | Neuf éléments de la matrice de rotation (du repère du cristal à celui de l’échantillon). Si vous les passez à `Dir.SetRotationMatrix()`, le simulateur EBSD trace la figure de cette orientation, à condition qu’un master pattern du cristal y soit calculé ; donnez-lui la même inclinaison de l’échantillon et les mêmes réglages du détecteur. Dans la fenêtre principale, la normale à la surface de l’échantillon pointe alors vers l’observateur |
| `Rmse`, `Correlation` | Écart entre la figure mesurée et la figure calculée (en niveaux de gris de l’image) et leur coefficient de corrélation |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Centre de la figure et distance après affinement, sous la même forme que les arguments |
| `DetectorX`, `DetectorY`, `DetectorZ` | Position du centre du détecteur après affinement (mm) : X, Y et Z du simulateur EBSD |

La macro suivante ajuste le cristal courant aux images choisies et enregistre les résultats et la figure calculée après chaque image.

```python
files = [f for f in ReciPro.File.GetFileNames() if not f.endswith("_calc.tif")]
csv = "file,status,warning,rmse,R11,R12,R13,R21,R22,R23,R31,R32,R33\n"
for f in files:
    r = ReciPro.EBSD.FitOrientation(f, pixelSizeInMM=0.05, patternCenterX=0.5, patternCenterY=0.3, distanceInMM=15)
    row = ['"%s"' % f, r.Status, r.Warning] + [""] * 10
    if len(r.Candidates) > 0:
        c = r.Candidates[0]
        ReciPro.Dir.SetRotationMatrix(*c.Rotation)
        ReciPro.EBSD.SimulatePattern(f + "_calc.tif", 0.05, c.PatternCenterX, c.PatternCenterY, c.DistanceInMM, r.PatternWidth, r.PatternHeight)
        row[3:] = [c.Rmse] + list(c.Rotation)
    csv += ",".join(str(v) for v in row) + "\n"
    ReciPro.File.SaveText(csv, files[0] + ".csv")
```

---

## Fonctions globales

| Fonction | Description |
|----------|-------------|
| `ReciPro.ApiVersion` | Version de l’API des macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → `STEM.HolzLayers`, `STEM.ElasticLimit` et le choix `"momentum"` de `STEM.TdsKernel` ont été supprimés ; `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` et `EBSD.FitOrientation` ont été ajoutés |
| `ReciPro.Sleep(ms)` | Attendre le nombre de millisecondes spécifié |

---

## Voir aussi

- [20. Macro](index.md)
- [20.2. Exemples](2-examples.md)
