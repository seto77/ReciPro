# Trajectoires électroniques

Le **Simulateur de trajectoires (méthode de Monte-Carlo)** calcule les trajectoires électroniques à l'intérieur d'un échantillon par la **méthode de Monte-Carlo** : les électrons incidents subissent une diffusion élastique et inélastique, et les distributions résultantes des électrons rétrodiffusés (BSE) — direction, énergie à l'échappement, profondeur de pénétration et étalement latéral — sont accumulées.
La [12. Simulation EBSD](12-ebsd-simulation.md) utilise le même moteur de Monte-Carlo pour sa pondération angulaire/énergétique/en profondeur, mais l'exécute en interne avec ses propres réglages ; les résultats de cette fenêtre ne lui sont pas transmis.

![Electron Trajectory](../assets/cap-fr-auto/FormTrajectory.png)

La fenêtre comporte trois colonnes : la **vue 3-D des trajectoires** à gauche, les **Statistiques** et le stéréonet de **Distribution directionnelle des BSE** au centre, et trois **histogrammes** à droite. La composition et la densité de l'échantillon proviennent du cristal sélectionné dans la fenêtre principale ; seuls l'énergie du faisceau, l'inclinaison de l'échantillon et le nombre de trajectoires se règlent ici.

---

## Raccourcis clavier et souris

Les trajectoires sont affichées dans une vue 3-D OpenGL. Elle utilise la [navigation de vue](21-shortcuts.md) standard de ReciPro, mais **le déplacement est désactivé** — utilisez les boutons de préréglage de vue pour passer aux orientations standard.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser avec le bouton gauche | Faire pivoter le modèle |
| Glisser vers le haut/bas avec le bouton droit, ou molette de la souris | Zoom |
| <kbd>CTRL</kbd> + Double-clic droit | Basculer entre la projection orthographique / perspective |

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour une vue d'ensemble de toutes les fenêtres.

---

## Conditions de calcul

Les commandes situées en haut de la fenêtre définissent le calcul :

- **Simuler les trajectoires** : lance le calcul de Monte-Carlo. La barre d'état en bas de la fenêtre indique séparément le temps écoulé pour le calcul des trajectoires, le tracé des graphiques et le rendu 3-D.
- **Number of trajectories** (100–1 000 000, 100 000 par défaut) : nombre d'électrons incidents à suivre. Davantage d'électrons réduisent le bruit statistique de toutes les distributions ci-dessous, au prix d'un temps d'exécution qui croît linéairement.
- **Inclinaison de l'échantillon** (°, −90 à 0, 0 par défaut) : inclinaison de la surface de l'échantillon autour de l'axe *X*. Laissez 0 pour une incidence normale ; utilisez **−70°** pour reproduire la géométrie du [simulateur EBSD](12-ebsd-simulation.md), où la forte inclinaison augmente le rendement de rétrodiffusion.
- **Énergie** (keV) / **Long. d'onde** / **Unit** indiquent l'énergie cinétique des électrons incidents et la longueur d'onde relativiste correspondante. Au cours du suivi, les paramètres de diffusion élastique et inélastique sont évalués à l'énergie instantanée de l'électron.

Modifier **Inclinaison de l'échantillon** ou **Énergie** après un calcul ne change pas le résultat affiché : tant que **Simuler les trajectoires** n'est pas pressé de nouveau, chaque nouveau tracé (vue 3-D, stéréonet, histogrammes) utilise l'inclinaison et l'énergie avec lesquelles les trajectoires ont été calculées. <!-- 261105Cl 監査: FormTrajectory.cs calcTilt/calcEnergy (9890ced0) -->

Un électron est suivi jusqu'à ce qu'il quitte l'échantillon ou que son énergie tombe à **2 keV** (seuil fixe). Les électrons qui sortent avec plus de 2 keV sont comptés comme électrons rétrodiffusés ; η (leur fraction parmi tous les électrons incidents), l'énergie BSE moyenne, le stéréonet et les histogrammes ci-dessous sont calculés à partir de ces électrons. La section efficace, le libre parcours moyen et le pouvoir d'arrêt affichés dans **Statistiques** sont des valeurs de modèle à l'énergie du faisceau.

Les modèles de diffusion eux-mêmes ne sont pas sélectionnables par l'utilisateur : les sections efficaces élastiques proviennent de la table de Mott NIST fournie (avec repli sur la formule de Rutherford écrantée hors de son domaine), et le pouvoir d'arrêt de la formule relativiste de Bethe avec la correction de Joy–Luo. Le modèle effectivement utilisé est indiqué à côté de la section efficace et du pouvoir d'arrêt dans **Statistiques**. Voir [Atténuation et transport](appendix/a2-beam-interaction/attenuation-transport.md) pour la description de ces modèles.

### Vue 3-D des trajectoires

Les trajectoires des électrons rétrodiffusés sont tracées en **rouge**, celles des électrons dont le suivi s'arrête dans l'échantillon à 2 keV ou moins en **bleu** ; le long de chaque trajet, la couleur s'estompe vers le blanc/transparent en 16 paliers à mesure que l'électron perd de l'énergie. Le trajet après l'échappement (voir ci-dessous) est tracé sous forme d'un court segment **orange** dont la longueur est proportionnelle à l'énergie d'échappement. Les cercles de repère concentriques sont gradués en nm (ou µm), et **+X**, **+Y**, **+Z (=beam)** indiquent les axes.

- **Depuis l'axe Z (= direction du faisceau)** / **Depuis l'axe X (axe de rotation)** / **Normale de surface** : orientent la vue selon les directions standard.
- **Nombre de trajectoires à tracer** (1–100 000, 500 par défaut) : nombre de trajectoires calculées à afficher (tracer chacune des 100 000 trajectoires serait illisible et lent). Les trajectoires sont retenues dans l'ordre du calcul. Si celles qui s'arrêtent dans l'échantillon sont masquées, seuls les électrons rétrodiffusés sont comptés.
- **Tracer les axes** / **Cercles de repère** : les flèches des axes et l'échelle des distances.
- **Tracer les trajectoires qui finissent dans l’échantillon** affiche aussi les trajectoires dont le suivi s’arrête dans l’échantillon lorsque l’énergie de l’électron tombe à 2 keV ou moins.
- **Tracer le trajet après l'échappement** : continue à tracer le trajet d'un électron rétrodiffusé après qu'il a quitté la surface.

---

## Statistiques

![Statistiques](../assets/cap-fr-auto/FormTrajectory.panel2.groupBoxStatistics.png)

La section efficace, le libre parcours moyen élastique et le pouvoir d'arrêt se rapportent à l'énergie incidente du dernier calcul. Le coefficient de rétrodiffusion et l'énergie moyenne de sortie sont calculés à partir des trajectoires. La section efficace et le pouvoir d'arrêt portent entre crochets le nom du modèle qui les a produits.

- **Section efficace élastique (σ_E)** (nm²) — section efficace élastique totale par atome.
- **Libre parcours moyen élastique (λ)** (nm) — distance moyenne entre deux événements de diffusion élastique.
- **Pouvoir d'arrêt (dE/ds)** (eV/nm, négatif) — variation algébrique de l'énergie de l'électron par unité de longueur de trajet.
- **Coefficient de rétrodiffusion électronique, η** (%) — fraction des électrons incidents qui ressortent par la surface d'entrée avec une énergie strictement supérieure à 2 keV. C'est la grandeur sur laquelle repose le contraste de l'imagerie BSE.
- **Énergie BSE moyenne** (keV) — énergie moyenne des électrons rétrodiffusés au moment de leur échappement. Affichée « - » lorsqu'aucun électron n'est rétrodiffusé (les histogrammes sont alors vides). <!-- 261105Cl 監査: FormTrajectory.cs DrawStatistics (count == 0) -->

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

Trois distributions des électrons rétrodiffusés. Chaque classe contient la fraction de tous les électrons rétrodiffusés qui y tombent (la somme des valeurs des classes vaut 1 ; elles ne sont pas divisées par la largeur de classe).

### Distribution énergétique des BSE à l'échappement

Histogramme de l'**énergie que les électrons rétrodiffusés possèdent encore lorsqu'ils quittent l'échantillon** (keV) — et non de leur perte d'énergie. Le simulateur EBSD pondère l'intégration en énergie du master pattern avec une distribution de ce type, issue de son propre calcul de Monte-Carlo.

### Distance maximale des BSE parallèle à la surface

Histogramme de la distance **latérale** maximale (nm) de chaque électron rétrodiffusé à son point d'entrée, mesurée sur la projection de sa trajectoire à la surface de l'échantillon. Cette distribution aide à évaluer l'étalement latéral des électrons et son effet sur la résolution spatiale en imagerie BSE et en EBSD.

### Profondeur de pénétration maximale des BSE

Histogramme de la profondeur maximale **perpendiculairement à la surface** (nm) atteinte par chaque électron rétrodiffusé avant son échappement.

---

## Voir aussi

- [Simulation EBSD](12-ebsd-simulation.md)
- [Calcul EBSD](appendix/a3-bloch-wave/ebsd.md)
- [Atténuation et transport](appendix/a2-beam-interaction/attenuation-transport.md) — les sections efficaces élastiques, le pouvoir d'arrêt et les parcours utilisés ici.
- [Diffraction dynamique (onde de Bloch)](appendix/a3-bloch-wave/index.md)
- [Simulateur HRTEM/STEM](9-hrtem-stem-simulator/index.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
