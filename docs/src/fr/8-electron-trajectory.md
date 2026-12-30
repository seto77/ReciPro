# Trajectoires électroniques

Le **Simulateur de trajectoires (méthode de Monte-Carlo)** calcule par la **méthode de Monte-Carlo** les trajectoires des électrons qui subissent des diffusions élastiques et inélastiques à l'intérieur d'un échantillon. Pour les électrons rétrodiffusés (BSE), il donne les distributions de direction, d'énergie à l'échappement, de profondeur de pénétration et d'étalement latéral.

La [12. Simulation EBSD](12-ebsd-simulation.md) utilise le même moteur de Monte-Carlo, mais l'exécute avec ses propres réglages ; les résultats de cette fenêtre ne lui sont pas transmis.

![Electron Trajectory](../assets/cap-fr-auto/FormTrajectory.png)

La fenêtre comporte trois colonnes : la **vue 3-D des trajectoires** à gauche, les **Statistiques** et le stéréonet de **Distribution directionnelle des BSE** au centre, et trois **histogrammes** à droite. La composition et la densité de l'échantillon proviennent du cristal sélectionné dans la fenêtre principale.

---

## Raccourcis clavier et souris

La vue 3-D utilise la [navigation de vue](21-shortcuts.md) standard de ReciPro, mais **le déplacement est désactivé**.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser avec le bouton gauche | Faire pivoter le modèle |
| Glisser vers le haut/bas avec le bouton droit, ou molette de la souris | Zoom |
| <kbd>CTRL</kbd> + Double-clic droit | Basculer entre la projection orthographique / perspective |

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour une vue d'ensemble de toutes les fenêtres.

---

## Conditions de calcul

- **Simuler les trajectoires** : lance le calcul de Monte-Carlo. La barre d'état indique le temps écoulé pour le calcul des trajectoires, le tracé des graphiques et le rendu 3-D.
- **Number of trajectories** (100–1 000 000, 100 000 par défaut) : nombre d'électrons incidents à suivre. Davantage d'électrons réduisent le bruit statistique des distributions, au prix d'un temps d'exécution qui croît linéairement.
- **Inclinaison de l'échantillon** (°, −90 à 0, 0 par défaut) : inclinaison de la surface de l'échantillon autour de l'axe *X*. Laissez 0 pour une incidence normale ; utilisez **−70°** pour reproduire la géométrie du [simulateur EBSD](12-ebsd-simulation.md), où la forte inclinaison augmente le rendement de rétrodiffusion.
- **Énergie** (keV) / **Long. d'onde** / **Unit** : l'énergie cinétique des électrons incidents et la longueur d'onde relativiste correspondante ; modifier l'une met l'autre à jour. Au cours du suivi, les paramètres de diffusion élastique et inélastique sont évalués à l'énergie instantanée de l'électron.

Modifier **Inclinaison de l'échantillon** ou **Énergie** après un calcul ne change pas le résultat affiché tant que **Simuler les trajectoires** n'est pas pressé de nouveau.

Un électron est suivi jusqu'à ce qu'il quitte l'échantillon ou que son énergie tombe à **2 keV** (seuil fixe). Les électrons qui sortent avec plus de 2 keV sont comptés comme électrons rétrodiffusés ; l'énergie BSE moyenne, le stéréonet et les histogrammes sont calculés à partir de ces seuls électrons.

Les modèles de diffusion ne sont pas sélectionnables par l'utilisateur : les sections efficaces élastiques proviennent de la table de Mott NIST (formule de Rutherford écrantée hors de son domaine), et le pouvoir d'arrêt de la formule relativiste de Bethe avec la correction de Joy–Luo. Voir [Atténuation et transport](appendix/a2-beam-interaction/attenuation-transport.md) pour les formules et leurs domaines.

### Vue 3-D des trajectoires

Les trajectoires des électrons rétrodiffusés sont tracées en **rouge**, celles des électrons dont le suivi s'arrête dans l'échantillon en **bleu** ; la couleur s'estompe vers le blanc/transparent en 16 paliers à mesure que l'électron perd de l'énergie. Le trajet après l'échappement est un court segment **orange** dont la longueur est proportionnelle à l'énergie d'échappement. Les cercles de repère concentriques sont gradués en nm (ou µm), et **+X**, **+Y**, **+Z (=beam)** indiquent les axes.

- **Depuis l'axe Z (= direction du faisceau)** / **Depuis l'axe X (axe de rotation)** / **Normale de surface** : orientent la vue selon les directions standard.
- **Nombre de trajectoires à tracer** (1–100 000, 500 par défaut) : nombre maximal de trajectoires affichées. De grands nombres sont lents à tracer et difficiles à lire. Les trajectoires sont retenues dans l'ordre du calcul. Si celles qui s'arrêtent dans l'échantillon sont masquées, seuls les électrons rétrodiffusés sont comptés.
- **Tracer les axes** / **Cercles de repère** : les flèches des axes et l'échelle des distances.
- **Tracer les trajectoires qui finissent dans l’échantillon** trace aussi les électrons dont l’énergie tombe à 2 keV ou moins dans l’échantillon.
- **Tracer le trajet après l'échappement** : continue à tracer le trajet d'un électron rétrodiffusé après qu'il a quitté la surface.

---

## Statistiques

![Statistiques](../assets/cap-fr-auto/FormTrajectory.panel2.groupBoxStatistics.png)

La section efficace, le libre parcours moyen élastique et le pouvoir d'arrêt sont des valeurs de modèle à l'énergie incidente du dernier calcul. La section efficace et le pouvoir d'arrêt portent entre crochets le nom du modèle utilisé.

- **Section efficace élastique (σ_E)** (nm²) — section efficace élastique totale par atome.
- **Libre parcours moyen élastique (λ)** (nm) — distance moyenne entre deux événements de diffusion élastique.
- **Pouvoir d'arrêt (dE/ds)** (eV/nm, négatif) — variation de l'énergie de l'électron par unité de longueur de trajet.
- **Coefficient de rétrodiffusion électronique, η** (%) — fraction des électrons incidents qui ressortent par la surface d'entrée avec une énergie strictement supérieure à 2 keV. Le contraste de l'imagerie BSE repose sur cette grandeur.
- **Énergie BSE moyenne** (keV) — énergie moyenne des électrons rétrodiffusés au moment de leur échappement. Affichée « - » lorsqu'aucun électron n'est rétrodiffusé.

---

## Distribution directionnelle des BSE

![Distribution directionnelle des BSE](../assets/cap-fr-auto/FormTrajectory.panel2.groupBoxDirectionDistribution.png)

Distribution angulaire des électrons rétrodiffusés, tracée sur un stéréonet dont le centre correspond à la direction de la normale à la surface.

- **Fréquence** / **Énergie moyenne** / **Écart-type de l'énergie** : la grandeur représentée en couleur — le nombre d'électrons de chaque classe de directions divisé par l'aire projetée de cette classe, leur énergie moyenne, ou la dispersion de cette énergie.
- **Tracer les axes** : superpose les directions +X / ±Y / ±Z.
- **Min** et **Max** fixent les limites de l’échelle de couleurs. **Résolution** règle la résolution angulaire de la projection, en degrés. **Couleur** permet de choisir la palette.

---

## Histogrammes

![Histogrammes](../assets/cap-fr-auto/FormTrajectory.flowLayoutPanelProfiles.png)

Trois distributions des électrons rétrodiffusés. Chaque classe contient la fraction de tous les électrons rétrodiffusés qui y tombent (la somme des valeurs vaut 1 ; elles ne sont pas divisées par la largeur de classe).

### Distribution énergétique des BSE à l'échappement

Histogramme de l'**énergie que les électrons rétrodiffusés possèdent encore lorsqu'ils quittent l'échantillon** (keV) — et non de leur perte d'énergie.

### Distance maximale des BSE parallèle à la surface

Histogramme de la distance **latérale** maximale (nm) de chaque électron rétrodiffusé à son point d'entrée, mesurée le long de la surface de l'échantillon. Il montre l'étalement latéral des électrons, qui influe sur la résolution spatiale en imagerie BSE et en EBSD.

### Profondeur de pénétration maximale des BSE

Histogramme de la profondeur maximale **perpendiculairement à la surface** (nm) atteinte par chaque électron rétrodiffusé avant son échappement.

---

## Voir aussi

- [Simulation EBSD](12-ebsd-simulation.md)
- [Calcul EBSD](appendix/a3-bloch-wave/ebsd.md)
- [Atténuation et transport](appendix/a2-beam-interaction/attenuation-transport.md)
- [Diffraction dynamique (onde de Bloch)](appendix/a3-bloch-wave/index.md)
- [Simulateur HRTEM/STEM](9-hrtem-stem-simulator/index.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
