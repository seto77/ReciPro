# Simulation CBED

La **simulation CBED (Convergent-Beam Electron Diffraction)** calcule et affiche des clichés de diffraction à faisceau convergent à l'aide de la méthode des ondes de Bloch (Bethe). Les clichés CBED montrent des disques de diffraction au lieu de taches et contiennent de riches informations sur la symétrie, l'épaisseur et la structure du cristal.

> Cette page liste tous les paramètres de la fenêtre dédiée qui s'ouvre lorsque vous sélectionnez **Source d'onde = Électrons** et **Optique = Convergence (électrons)** dans le [Simulateur de diffraction](index.md). La sélection de **Convergence (électrons)** bascule automatiquement **Calcul d'intensité** sur **Théorie dynamique**, et cette fenêtre de paramètres CBED s'ouvre. Fermer cette fenêtre avec son bouton × ramène **Optique** sur **Faisceau parallèle**. <!-- 261105Cl 監査: FormDiffractionSimulatorMultislice_FormClosing (UserClosing) --> Les disques calculés peuvent être enregistrés via **Fichier > Enregistrer les disques CBED** / **Copier les disques CBED** de la fenêtre principale du simulateur. Pour le tracé et l'enregistrement des clichés de diffraction ainsi que pour les autres opérations communes au simulateur de diffraction, voir la [page d'aperçu](index.md).

Conditions GUI : Source d'onde = Électrons · Optique = Convergence (électrons) · Calcul d'intensité = Théorie dynamique (automatique)

![Simulation CBED](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.png)

---

## Paramètres d'entrée

![Paramètres d'entrée](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Tant que cette fenêtre est ouverte, les panneaux **Paramètres des ondes de Bloch** et **Apparence** de la fenêtre principale sont désactivés ; le nombre d'ondes et les épaisseurs sont pris ici.

| Paramètre | Description | Par défaut / Typique |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED** : cliché standard à faisceau convergent où chaque disque correspond à une réflexion, avec le disque transmis (000) au centre. **LACBED** (Large-Angle CBED) : seul le disque transmis (000) est calculé et dessiné, sans ajouter les disques voisins qui le recouvrent, de sorte qu'un demi-angle supérieur aux angles de Bragg peut être utilisé (LACBED en champ clair ; le mode n'élargit pas lui-même le demi-angle). <!-- 261105Cl 監査: BetheMethod.cs cbed_DoWork (LACBED は 000 だけ)、radioButtonLACBED.ToolTip。「ディスクが重なる」は誤り --> Utile pour observer les lignes HOLZ (higher-order Laue zone) et la symétrie | CBED |
| **Demi-angle conv. α (mrad)** | Demi-angle du cône du faisceau convergent (0–2000 mrad). Détermine la taille de chaque disque de diffraction (son diamètre angulaire est $2\alpha$ ; son diamètre dans l'espace réciproque est $2\sin\alpha/\lambda$) | 6 mrad par défaut ; typiquement 5–30 mrad |
| **Résolution des disques** (mrad/px) | Résolution angulaire à l'intérieur de chaque disque. Le disque est échantillonné sur une grille $N\times N$ avec $N = \lceil 2\alpha / \text{resolution} \rceil$, et seuls les points à l'intérieur du cercle sont calculés. Le calcul exige $N \ge 2$. Des valeurs plus petites donnent une résolution plus élevée, mais le nombre de directions de faisceau croît comme le carré, de sorte que le temps de calcul augmente lui aussi de manière quadratique. Le nombre résultant — le nombre de pixels de chaque disque, c.-à-d. les directions du faisceau incident à l'intérieur du cercle de convergence, chacune exigeant un calcul d'ondes de Bloch — est affiché sous **Pixels totaux :** <!-- 261105Cl 監査: label2/labelDivisionNumber.ToolTip --> | 0.1 mrad/px par défaut |
| **Ondes diffractées** | Nombre demandé de faisceaux à inclure dans le calcul des ondes de Bloch pour chaque direction de faisceau incident (1–2048). Augmenter ce nombre peut améliorer la précision, mais le coût du problème aux valeurs propres croît comme $O(N^3)$ | 64 par défaut ; typiquement 100–500 |
| **Épaisseur de / à / par pas de** | Valeurs de début, de fin et de pas de l'épaisseur de l'échantillon (nm, chacune 1–1000). Plusieurs épaisseurs sont calculées ensemble et commutées à l'aide du curseur d'épaisseur du côté de la sortie | 20 à 200 nm par défaut, pas de 20 nm |
| **Solveur** | Moteur de calcul. **Auto** ; **Eigenproblem** (diagonalisation) ; **Matrix exponential** (méthode de l'exponentielle de matrice, v4.794). **Auto** utilise la méthode de l'exponentielle de matrice avec tous les processeurs logiques lorsque la bibliothèque native est disponible, sinon le problème aux valeurs propres en code managé (Math.NET). La voie de l'exponentielle de matrice exige des épaisseurs régulièrement espacées et se rabat sinon sur le problème aux valeurs propres. **Eigenproblem** et **Matrix exponential** sont masquées lorsque la bibliothèque native n'est pas disponible | Auto |
| **Threads** | Nombre de threads parallèles (1–128). Désactivé pour **Auto** ; sélectionner un solveur le règle sur le nombre de processeurs logiques | — |
| **Tracer les cercles guides** | Lorsqu'elle est cochée, trace des cercles jaunes indiquant la limite de chaque disque de diffraction sur le cliché principal (en LACBED, un cercle pour 000 et des croix pour les autres réflexions) | activée |

---

## Run / Stop

- **Simuler** : démarre la simulation CBED avec les paramètres d'entrée actuels.
- **Arrêter** : annule le calcul en cours. Le résultat du dernier calcul terminé reste affiché (aussi lorsqu'un calcul échoue). <!-- 261105Cl 監査: Bethe_CbedCompleted (completedDisks ほか) -->

---

## Paramètres de sortie

![Paramètres de sortie](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Une fois le calcul terminé, les paramètres de sortie deviennent disponibles. Tous modifient uniquement l'affichage sans recalculer.

| Paramètre | Description |
|-----------|-------------|
| **Épaisseur** | Déplacez le curseur pour choisir l'épaisseur à afficher parmi celles du dernier calcul terminé. Modifier les épaisseurs saisies ne change pas cette série. La fenêtre des [informations sur les taches de diffraction](index.md#diffraction-spot-information) indique l'épaisseur choisie au-dessus du tableau. Celui-ci ne donne ni les amplitudes ni les intensités à l'intérieur des disques. <!-- 261105Cl 監査: CompletedThicknesses (最後に完了した計算の厚み) --> |
| **Ajuster la luminosité** | **pour tous les disques** : une seule échelle de luminosité, normalisée au maximum sur tous les disques. **pour les disques individuels** : chaque disque est normalisé à son propre maximum (γ est remis à 0 et désactivé) |
| **Luminosité (Max / Min)** | Limites supérieure et inférieure de l'intensité affichée, en fractions du maximum (la position du curseur est appliquée à la puissance 4). À ajuster lorsque vous souhaitez accentuer des détails faibles |
| **Gamma (renforcer les disques externes)** | Multiplie chaque pixel par $\exp(\gamma\,r)$, où $r$ est sa distance au centre du cliché, afin de rendre les disques externes sombres à grand angle plus faciles à voir par rapport au disque transmis central. Actif uniquement avec **pour tous les disques** |
| **Dégradé** | Sélectionne la gradation d'intensité parmi **Positive** / **Negative** (noir et blanc inversés) |
| **Couleur** | Carte de couleurs utilisée pour l'affichage : **Gray**, **Cold-warm**, **Spectrum** ou **Fire** |

---

## Contexte physique

En CBED, le faisceau incident est considéré comme un cône d'ondes planes de directions différentes. Pour chaque direction (chaque point à l'intérieur du diaphragme de convergence = une onde plane incidente partielle), la méthode des ondes de Bloch résout l'équation de Schrödinger des électrons à l'intérieur du cristal, et les résultats sont réorganisés en disques de diffraction. Les lignes HOLZ (higher-order Laue zone) apparaissent sous forme de fines lignes sombres/claires à l'intérieur des disques, provenant de réflexions dans les zones de Laue supérieures. Pour une incidence suivant un axe de zone, elles sont sensibles à la périodicité du cristal le long du faisceau incident et sont utiles pour l'analyse structurale tridimensionnelle.

Là où des disques se recouvrent, les intensités des disques sont additionnées ; l'interférence entre eux n'est pas calculée (la somme des intensités correspond à une sonde incohérente). En LACBED, seul le disque 000 est calculé.

Pour les détails théoriques, voir [Calcul CBED](../appendix/a3-bloch-wave/cbed.md).

---

## Voir aussi

- [Simulateur de diffraction (aperçu)](index.md)
- [Simulation SAED](1-saed-simulation.md)
- [Simulation PED](2-ped-simulation.md)
- [Calcul CBED](../appendix/a3-bloch-wave/cbed.md)
