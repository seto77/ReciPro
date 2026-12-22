# Fonctions intégrées

Référence complète des classes et fonctions disponibles dans les macros ReciPro.

---

## Classe File

| Fonction | Description |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Afficher le dialogue de sélection de dossier, renvoyer le chemin choisi ; avec `filename`, renvoie plutôt le dossier qui le contient |
| `File.GetFileName()` | Afficher le dialogue de sélection de fichier, renvoyer le chemin choisi |
| `File.GetFileNames()` | Afficher le dialogue de sélection de fichiers multiples, renvoyer la liste des chemins |
| `File.ReadCrystalList(filename)` | Charger un fichier de liste de cristaux (*.xml) ; sans `filename`, une boîte de dialogue s'ouvre |
| `File.ReadCrystal(filename)` | Charger un fichier de cristal CIF/AMC ; sans `filename`, une boîte de dialogue s'ouvre. Si le fichier indiqué ne peut pas être lu, la macro s'arrête avec une erreur et le cristal courant reste inchangé |
| `File.ExportAsCIF(filename)` | Exporter le cristal actuel au format CIF ; sans `filename`, une boîte de dialogue s'ouvre |
| `File.ReadText(filename)` | Lire un fichier texte en UTF-8 et le renvoyer comme chaîne ; sans `filename`, une boîte de dialogue s'ouvre. À associer à `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Enregistrer des données texte dans un fichier ; écrit `textData` en UTF-8 ; sans `filename`, une boîte de dialogue d'enregistrement s'ouvre |

---

## Classe Crystal

Lit le cristal sélectionné et, via un brouillon en attente, crée et modifie des cristaux.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexe un cliché de taches mesuré : à partir des distances interréticulaires (Å) de deux taches et de l'angle (degrés) entre elles, avec le faisceau direct comme sommet, renvoie les axes de zone candidats, le meilleur d'abord, sous forme de lignes `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valeurs calculées). Chaque candidat a toutes ses erreurs dans les tolérances ; `score` les classe. Par défaut : 2 %, 2°, 10 résultats ; `d3` (la distance entre les taches exprimée en distance interréticulaire) est une vérification facultative ; les taches interdites sont exclues sauf avec `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Pics de diffraction sur poudre du cristal actuel, une ligne par réflexion : `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d en Å, 2θ en degrés, intensités relatives avec le pic le plus fort = 100), par d décroissant ; les réflexions de même d partagent le numéro de pic. `radiation` vaut `'xray'` (par défaut), `'neutron'` ou `'electron'` ; `wavelengthInAng` 0 signifie Cu Kα1 pour les rayons X et 200 kV pour les électrons (obligatoire pour les neutrons) ; le domaine est 2θ ≤ `twoThetaMaxDeg` (120° par défaut) et d ≥ `dMinInAng` (0,8 Å par défaut pour les électrons). Intensités cinématiques avec le facteur de Lorentz-polarisation pour les rayons X ; les réflexions interdites par le groupe d'espace sont omises |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trajectoires d'électrons par Monte Carlo (le modèle de la fenêtre des trajectoires d'électrons) dans un échantillon plan et épais de la composition et de la densité du cristal courant, à `voltageKv` (5 à 30 kV, 20 par défaut), inclinaison `tiltDeg` (0 à 80°, 0 par défaut) et `electrons` électrons (100 à 20000, 5000 par défaut). Renvoie `[profondeur de pénétration p50, p90, p95, profondeur de perte p50, p90, p95, rayon de perte p50, p90, p95, coefficient de rétrodiffusion, son intervalle à 95 % bas, haut, énergie moyenne des rétrodiffusés (keV), portée de Kanaya–Okayama]`, longueurs en nm. La profondeur de pénétration est le point le plus profond de chaque électron ; le p90 de la perte est la profondeur (ou distance au point d'entrée) qui contient 90 % de l'énergie déposée. Tirage aléatoire : les valeurs varient légèrement. Même calcul que l'outil MCP `electron_trajectory` |

### Création et édition (brouillon → Commit)

Un cristal se construit dans un **brouillon en attente** : on le démarre, on le remplit avec les setters, puis `Commit()` valide tout, construit le cristal et l'applique comme cristal courant en une seule étape (l'interface et tous les simulateurs ouverts se mettent à jour, comme au chargement d'un fichier CIF). Un `Commit()` en échec signale toutes les erreurs de validation ensemble, ne change rien et conserve le brouillon, qui peut donc être corrigé puis recommitté.

| Fonction | Description |
|---|---|
| `Crystal.BeginCreate(name)` | Démarrer un brouillon pour un nouveau cristal |
| `Crystal.BeginEdit()` | Démarrer un brouillon depuis le cristal courant (maille, groupe d'espace, atomes et orientation sont repris) |
| `Crystal.LoadCifText(cifText)` | Démarrer un brouillon depuis un texte CIF (le contenu d'un fichier .cif, pas un chemin) |
| `Crystal.SetName(name)` | Renommer le brouillon |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de maille en **Å et degrés**. Chaque appel remplace toute la maille ; les arguments omis sont déduits des contraintes du groupe d'espace (pour un cristal cubique, `a` suffit), et les valeurs explicites qui les contredisent déclenchent une erreur |
| `Crystal.SetSpaceGroup(symbol)` | Groupe d'espace par symbole (HM court/complet ou Hall ; espaces et `_` ignorés). Ajoutez la configuration (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quand le groupe en a plusieurs — un symbole ambigu déclenche une erreur listant les candidats |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Groupe d'espace par numéro IT (1–230) ; `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) choisit parmi plusieurs configurations |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Ajouter un atome de l'unité asymétrique : symbole de l'élément, coordonnées fractionnaires, occupation (0 < occ ≤ 1, défaut 1) et B isotrope en Å² (défaut 0). Positions équivalentes, lettres de Wyckoff et multiplicités sont déduites automatiquement |
| `Crystal.ClearAtoms()` | Retirer tous les atomes du brouillon |
| `Crystal.Commit()` | Valider, construire et appliquer le brouillon |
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

Après un `Commit()` réussi, le `BeginEdit()` suivant part du cristal **mis à jour** : les changements s'accumulent — pour un balayage en valeurs absolues, lisez les valeurs de base avant la boucle, comme ci-dessus. Pour inscrire le cristal dans la liste des cristaux, appelez `CrystalList.Add()`.

---

## Classe CrystalList

| Fonction / Propriété | Description |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obtenir/définir l'index du cristal sélectionné |
| `CrystalList.SelectByName(name)` | Sélectionne uniquement la première correspondance exacte en respectant la casse et renvoie True. Si le nom est vide ou introuvable, renvoie False sans modifier la sélection. |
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
| `Dir.Euler(phi, theta, psi)` | Définir l'orientation par les angles d'Euler (radians) |
| `Dir.EulerInDegree(phi, theta, psi)` | Définir l'orientation par les angles d'Euler (degrés) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias pour `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Tourner autour d'un axe arbitraire (radians) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Tourner autour d'un axe arbitraire (degrés) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Tourner autour de l'axe de zone [uvw] (radians) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Tourner autour de l'axe de zone [uvw] (degrés) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Tourner autour de la normale au plan (hkl) (radians) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Tourner autour de la normale au plan (hkl) (degrés) |
| `Dir.ProjectAlongPlane(h, k, l)` | Placer la normale au plan perpendiculaire à l'écran |
| `Dir.ProjectAlongAxis(u, v, w)` | Placer l'axe de zone perpendiculaire à l'écran |
| `Dir.GetEuler()` | Obtenir l'orientation actuelle en angles d'Euler Z-X-Z `[phi, theta, psi]` (radians) |
| `Dir.GetEulerInDeg()` | Obtenir l'orientation actuelle en angles d'Euler Z-X-Z `[phi, theta, psi]` (degrés) |
| `Dir.GetRotationMatrix()` | Obtenir la matrice de rotation actuelle sous forme de tableau à neuf éléments `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — la même convention que `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Définir l'orientation à partir de neuf éléments de matrice de rotation (validés et réorthonormalisés avant application) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Guide du porte-objet à double inclinaison : en prenant l'orientation actuelle comme celle des inclinaisons `tiltX`, `tiltY` (degrés), renvoie les Tilt X et Tilt Y qui amènent l'axe de zone [uvw] (et, avec `includeEquivalent`, ses axes équivalents, inversion comprise) le long du faisceau, sous forme de lignes `[u, v, w, tiltX, tiltY, angle, reachable]` (angles en degrés, `reachable` 1 ou 0), les accessibles et les plus proches d'abord. Les réglages sont ceux de la fenêtre Simulation du porte-objet MET : `tiltXDirection` est la direction de l'écran vers laquelle une inclinaison X positive déplace le faisceau sur le cristal (−29° par défaut ; l'axe de rotation est à 90° de celle-ci), `tiltYPlus` la polarité de Tilt Y, et les limites valent ±30° par défaut (valeur indicative) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Les axes de zone d'indices jusqu'à `maxIndex` (1–6) accessibles dans les limites d'inclinaison, le plus proche d'abord, dans les mêmes lignes que `HolderTilts` (20 résultats par défaut) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Position du pôle du plan (i1 i2 i3) (`isPlane` True, par défaut) ou de la direction [i1 i2 i3] du cristal courant sur une projection stéréographique centrée sur la direction [`centerU` `centerV` `centerW`] (par défaut [001]), sous la forme `[x, y, angle au centre, azimut, supérieur]`. x et y sont sur le cercle unité de la projection (droite et haut positifs), angles en degrés, azimut dans le sens trigonométrique depuis la droite (NaN au centre), supérieur 1 (côté de l'observateur) ou 0 (côté opposé, à la position miroir). Wulff (conforme) par défaut, Schmidt (équivalent) si `schmidt` vaut True. Le haut est l'axe c projeté sur la figure (l'axe b si le centre est selon c), indépendamment de l'orientation de la fenêtre principale. Même calcul que l'outil MCP `stereonet` |

Les angles d'Euler ne sont pas uniques aux positions de blocage de cardan (θ = 0 ou 180°) : `GetEuler()` après `Euler()` reproduit la même orientation, mais pas nécessairement les mêmes nombres. Pour enregistrer et restaurer exactement l'orientation, utilisez `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convention complète est décrite dans [4. Géométrie de rotation](../4-rotation-geometry.md).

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
| `CameraLength2` | double | Longueur de caméra (mm) |
| `ExcitationError` | double | Rayon des taches (nm⁻¹) : en mode cinématique/erreur d'excitation, `SpotInfo()` exporte les réflexions dont \|Sg\| est inférieur ou égal à cette valeur |
| `SkipRendering` | bool | Effectif uniquement en mode dynamique (`Calc_Dynamical()`) : le calcul des ondes de Bloch s'exécute toujours (de sorte que `SpotInfo()` reste valide), mais aucune tache n'est dessinée — les images enregistrées pendant ce temps ne contiennent aucune tache. Sans effet en mode cinématique / erreur d'excitation |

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
| `Foot(x, y)` | Position (mm) du pied de la perpendiculaire abaissée de l'échantillon sur le détecteur, mesurée depuis le centre de l'image ; le centre de l'image lui-même se trouve aux coordonnées détecteur (−x, −y). `Foot(0, 0)` place le pied au centre de l'image |

### Inclinaison du porte-échantillon et CBED

| Fonction | Description |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Règle les inclinaisons absolues X et Y en degrés et renvoie la paire appliquée. Direction et polarité comme pour Dir.HolderTilts. Avec `linkOnly=True`, associe l’orientation actuelle aux angles indiqués sans faire tourner le cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Même opération avec tous les angles en radians. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Règle le demi-angle de convergence et le pas (mrad), la première épaisseur (nm) et le nombre de faisceaux. Sans endNm, une seule épaisseur est utilisée. Pour une série, stepNm doit diviser exactement l’intervalle. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Ouvre la fenêtre de diffraction électronique et attend la fin du calcul CBED. Renvoie le nombre d’épaisseurs et affiche la première. |
| `SelectCBEDThickness(index)` | Affiche l’épaisseur à l’indice donné (à partir de 0) et renvoie sa valeur en nm. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixels sur le diamètre du disque 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Sortie

| Fonction | Description |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. Enregistre le cliché avec les superpositions et les couleurs affichées. Sans nom de fichier, ouvre une boîte de dialogue. |
| `SaveAsEmf(filename)` | EMF. Enregistre le cliché avec les superpositions et les couleurs affichées. Si le nom de fichier se termine par `.svg` ou `.pdf`, enregistre en SVG ou en PDF. Sans nom de fichier, ouvre une boîte de dialogue. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Enregistrer le diagramme actuel au format PNG ; sans `filename`, une boîte de dialogue s'ouvre |
| `SpotInfo()` | Obtenir les données des taches sous forme de chaîne CSV. En SAED dynamique, φ est l’amplitude complexe à la sortie. En PED, `φ_re` est la racine carrée de l’intensité moyennée sur les orientations et `φ_im` est nul. |

Cet exemple enregistre une image TIFF du cristal actif pour chacune des épaisseurs de 10, 20 et 30 nm.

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

Pilote [Spot ID v2](../11-spot-id-v2.md) depuis une macro : charger une image ou une liste de taches, détecter les taches, chercher les orientations et récupérer les candidats, sans toucher à la fenêtre. `FindSpots()` et `Identify()` ne rendent la main qu'une fois le travail terminé et peuvent donc s'enchaîner directement.

### Contrôle de la fenêtre

`SpotID.Open()` / `SpotID.Close()`

### Source d'onde

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Déroulement

| Fonction | Description |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Charger un fichier comme le fait **File > Load** : un `.csv` est lu comme liste de taches (une image doit avoir été chargée au préalable), toute autre extension comme image de cliché de diffraction (dm3, dm4, mrc, ipa, tif et autres formats pris en charge). Sans `filename`, une boîte de dialogue s'ouvre |
| `SpotID.FindSpots()` | Détecter les taches de l'image chargée et les ajuster, comme le fait le bouton **Détecter & ajuster les taches** <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Chercher les orientations qui expliquent les taches détectées, comme le fait le bouton **Identifier les taches**, et renvoyer le nombre de candidats. Les cristaux testés sont ceux sélectionnés dans la liste de cristaux de la fenêtre principale. Renvoie 0 sans chercher si aucune image n'est chargée, si moins de deux taches sont enregistrées ou si aucun cristal n'est sélectionné |
| `SpotID.CandidateList()` | Renvoyer la liste des orientations candidates sous forme de texte CSV |
| `SpotID.SpotList()` | Renvoyer les taches observées sous forme de texte CSV, avec les mêmes colonnes que le bouton **Enregistrer** de **Informations sur la tache**. Associé à `File.SaveText()`, il produit un fichier que `LoadFile()` sait relire |

`CandidateList()` donne, pour chaque candidat : le nom du cristal, les angles d'Euler Z-X-Z (degrés), les neuf éléments R11–R33 de la matrice de rotation (repère du cristal vers le repère du laboratoire, appliquée à des vecteurs colonnes), le résidu quadratique moyen (nm⁻²) et l'affectation des taches observées à des indices *hkl*. Les candidats sont classés par nombre de taches affectées (décroissant), puis par résidu (croissant). Les nombres sont écrits en culture invariante : le séparateur décimal est toujours un point.

### Propriétés

| Propriété | Type | Description |
|-----------|------|-------------|
| `Energy` | double | Énergie du faisceau (keV pour les rayons X et les électrons, meV pour les neutrons) |
| `CameraLength` | double | Longueur de caméra (mm) |
| `PixelSizeInMM` | double | Taille de pixel (mm). L'écrire bascule l'unité de taille de pixel en mm ; la lire renvoie la valeur convertie en mm sans changer l'unité <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Taille de pixel (nm⁻¹). L'écrire bascule l'unité en nm⁻¹ ; la lire renvoie la valeur convertie en nm⁻¹ sans changer l'unité |
| `MaxNumberOfSpots` | int | Nombre maximal de taches que `FindSpots()` peut détecter |
| `NearestNeighbor` | int | Écart minimal autorisé entre taches détectées (pixels) |
| `FittingRange` | double | Rayon de la région autour de chaque tache servant à l'ajustement du pic (pixels) |
| `AcceptableError` | double | Tolérance sur l'écart relatif de distance *d* lors de l'appariement des taches aux réflexions (%) |
| `IgnoreProhibitedReflections` | bool | Ignorer les réflexions cinématiquement interdites, qui peuvent tout de même apparaître par diffraction multiple. Toujours `true` pour les rayons X et les neutrons ; une valeur définie prend alors effet lorsque la source repasse aux électrons <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Chercher plusieurs grains ; `False` signifie un grain unique |
| `MaxNumberOfGrains` | int | Nombre maximal d'orientations de grains recherchées lorsque `MultiGrain` vaut `True` |
| `NumberOfDetectedSpots` | int | Nombre de taches détectées (lecture seule) |
| `NumberOfCandidates` | int | Nombre de candidats trouvés par le dernier `Identify()` (lecture seule) |

---

## Classe StructureViewer

Pilote la visionneuse de structure depuis une macro. `SaveImage()` et `Export3DModel()` ouvrent d'abord la fenêtre si nécessaire, car le modèle 3D est construit à l'affichage de la fenêtre.

| Fonction | Description |
|---|---|
| `StructureViewer.Open()` | Ouvrir la fenêtre de la visionneuse de structure |
| `StructureViewer.Close()` | Fermer la fenêtre de la visionneuse de structure |
| `StructureViewer.SaveImage(filename)` | Enregistrer la vue principale rendue en PNG, à la taille en pixels du champ **Taille (L×H)** ; sans `filename`, une boîte de dialogue s'ouvre |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exporter la structure affichée sous forme de modèle 3D, comme avec **Export 3D model (3MF/STL/GLB)...** du menu **Fichier**. L'extension détermine le format (`.stl` monochrome / `.3mf` en couleur selon l'élément / `.glb` pour la visualisation à l'écran). Le format GLB conserve l'orientation actuelle et ignore l'épaississement des liaisons. Seul `filename` est requis. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. La macro garde les valeurs d’impression. Pour reproduire celles de la boîte de dialogue GLB, indiquez `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Avec `fixedScaleInMMperNm` > 0, plusieurs modèles partagent la même échelle. `filename` doit se terminer par `.stl`, `.3mf` ou `.glb` (aucune boîte de dialogue n'est ouverte) ; renvoie une chaîne d'information avec le nombre de triangles et les dimensions du modèle exporté |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classes HRTEM / STEM / Potential

Ces trois classes de simulation d'image partagent de nombreux membres. Pour éviter les répétitions, les tableaux ci-dessous utilisent des espaces réservés :

- **`#`** : commun à **HRTEM**, **STEM** et **Potential**. Remplacez `#` par `HRTEM`, `STEM` ou `Potential` (par ex. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : commun à **HRTEM** et **STEM** uniquement. Remplacez `$` par `HRTEM` ou `STEM`.
- Les membres écrits avec un nom de classe explicite (`STEM.…` / `HRTEM.…`) appartiennent uniquement à cette classe. La classe **Potential** n'ajoute aucun membre propre ; elle utilise uniquement les membres `#`.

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
| `#.NumberOfDiffractedWaves` | Nombre demandé d'ondes diffractées (de Bloch) |
| `#.ImageWidth` / `#.ImageHeight` | Taille de l'image (pixels) |
| `#.ImageSize(width, height)` | Définir la taille de l'image (pixels) |
| `#.ImageResolution` | Résolution de l'image (nm/pixel) |
| `STEM.AngularResolution` | Résolution angulaire du faisceau convergent (mrad). La valeur doit être positive et inférieure à `STEM.ConvergenceAngle`. |
| `STEM.SliceThickness` | Épaisseur de tranche pour le calcul TDS (nm) ; utilisée seulement par la méthode Par direction |
| `STEM.Method` | Méthode de calcul : `"auto"` (par défaut ; `"shared_matrix"` lorsque c'est possible, sinon `"per_direction"`), `"shared_matrix"` (Matrice commune) ou `"per_direction"` (Par direction). Voir [Méthodes de calcul](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). À définir en premier : cela remet `TdsKernel` et `HolzBothSides` à leurs valeurs par défaut lorsque la méthode ne peut pas les utiliser (toujours avec `"auto"`) |
| `STEM.HolzLayers` | Méthode Matrice commune : nombre de zones de Laue d'ordre supérieur incluses de chaque côté de la zone d'ordre zéro, de 0 à 8. Le réglage −1 (par défaut) active la sélection automatique |
| `STEM.ElasticLimit` | Avec Matrice commune, angle maximal de diffusion élastique, du demi-angle de convergence à 523 mrad. À 0 (valeur par défaut), ReciPro choisit automatiquement la limite et la relève si le calcul inclut des cartes EDX. |
| `STEM.HolzBothSides` | Méthode Par direction seulement. Inclut dans la base de faisceaux les zones de Laue d’ordre supérieur des deux côtés de la couche zéro (true/false ; true par défaut). Les faisceaux candidats sont fermés sous g → −g et chaque paire (g, −g) est classée selon la somme de l’importance estimée de ses deux faisceaux ; ce classement fixe le nombre de faisceaux de chaque couche de Laue, jusqu’à environ le nombre demandé. À nombre de faisceaux égal, le calcul peut être plus long qu’avec la base d’un seul côté. false = base d’un seul côté (surtout le côté de la sphère d’Ewald), qui, dans des essais, donnait un TDS trop faible de quelques pour cent même avec beaucoup de faisceaux. Non enregistré |
| `STEM.TdsKernel` | Noyau de détecteur du calcul TDS : `"default"` (`"momentum"` avec Matrice commune, `"local"` avec Par direction), `"momentum"` (Matrice commune seulement ; utilise les impulsions individuelles des deux ondes qui interfèrent), `"local"` (approximation locale ; peut donner une intensité diffuse négative dans un détecteur en champ clair étroit) ou `"midpoint"` (Par direction seulement, expérimental ; l’anneau du détecteur est décalé de l’impulsion moyenne de chaque paire de faisceaux). Avec des paramètres de déplacement anisotropes, `"momentum"` utilise toujours les tenseurs de déplacement, `"local"` suit l'option **Utiliser le tenseur de déplacement complet pour l'absorption** et `"midpoint"` utilise la valeur B dans la direction de chaque réflexion. Non enregistré |
| `STEM.Threads` | Nombre maximal de threads utilisés pour le calcul STEM (0 par défaut). À 0, la limite est le nombre de processeurs logiques disponibles. Une valeur positive limite le parallélisme, par exemple si d’autres programmes sollicitent déjà le processeur. Le calcul prend alors plus de temps et l’image reste identique aux erreurs d’arrondi près. Ce réglage n’est pas enregistré. |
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
| `STEM.EdxEnabled` | Active les cartes EDX des lacunes créées dans chaque couche interne. Pour calculer aussi les cartes de photons X caractéristiques, cochez **Séries de raies (Kα, Lα…)** dans la fenêtre STEM. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Renvoie les valeurs brutes du signal STEM affiché (**Élast. &TDS**, **Élast.**, **TDS** ou carte EDX sélectionnée) pour le dernier calcul, avant la normalisation et le flou d’affichage. Le tableau unidimensionnel `double[]` contient les lignes successives de l’image (largeur × hauteur éléments, ligne 0 en haut). Pour les trois premiers modes, chaque valeur représente la fraction des électrons incidents qui atteignent le détecteur. Les indices `thicknessIndex` et `defocusIndex` commencent à 0 et suivent l’ordre des épaisseurs et des défocalisations de la série. Omettez-les pour une image unique. |
| `STEM.BasisSummary()` | Renvoie un résumé de la base de faisceaux du dernier calcul STEM (l’image que lit `STEM.GetImageValues`) : nombre de faisceaux (et nombre demandé), axe de zone et son écart par rapport au faisceau incident, faisceaux de chaque couche l de zone de Laue avec leur étendue dans le plan, faisceaux élastiques centrés dans l’anneau du détecteur, plus bas anneau HOLZ dans le détecteur avec le nombre de faisceaux de sa bande dans la base, et options utilisées. Pour Matrice commune : le nombre de directions d'incidence, le nombre et la dimension des matrices résolues, la limite de diffusion élastique, les zones de Laue, l'anneau de la première zone de Laue et le noyau TDS |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Renvoie les intensités brutes de la dernière image HRTEM calculée dans le simulateur d’images, avant la normalisation et le flou d’affichage (intensité incidente = 1). Le tableau unidimensionnel `double[]` contient les lignes successives de l’image (largeur × hauteur éléments, ligne 0 en haut). Les indices `thicknessIndex` et `defocusIndex` commencent à 0 et suivent l’ordre des épaisseurs et des défocalisations de la série. Omettez-les pour une image unique. L’appel échoue si le dernier calcul ne concernait pas une image HRTEM ou s’il ne s’est pas terminé. |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Renvoie sous forme de texte anglais les conditions du dernier calcul STEM ou HRTEM : cristal (avec un identifiant de sa structure), tension, nombre de faisceaux demandé et réel (pour Matrice commune, le plus grand nombre de faisceaux dans une matrice), optique, épaisseurs et valeurs de défocalisation, orientation du cristal, modèles de facteurs de diffusion et d'absorption, solveur et les réglages du modèle différents de la valeur par défaut. Ce sont les conditions utilisées dans ce calcul, et non les conditions actuelles ; l'appel échoue si le dernier calcul était de l'autre type ou ne s'est pas terminé. |

### Enregistrer l'image

| Propriété / Fonction | Description |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Enregistrer au format PNG (dialogue si filename omis) |
| `#.SaveImageAsTif(filename)` | Enregistrer au format TIFF (dialogue si filename omis) |
| `#.SaveImageAsEmf(filename)` | Avec un nom de fichier, enregistre en EMF. Ajoute `.emf` si nécessaire, même après `.svg` ou `.pdf`. Omettez le nom pour choisir EMF, SVG ou PDF dans la boîte de dialogue. |
| `#.SaveIndividually` | En mode série, enregistrer chaque image séparément (true/false) |
| `#.OverprintSymbols` | Surimprimer maille élémentaire / étiquettes / barre d'échelle sur les images enregistrées (true/false) |

---

## Fonctions globales

| Fonction | Description |
|----------|-------------|
| `ReciPro.ApiVersion` | Version de l’API des macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | Attendre le nombre de millisecondes spécifié. S'appelle sous la forme `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## Voir aussi

- [20. Macro](index.md)
- [20.2. Exemples](2-examples.md)
