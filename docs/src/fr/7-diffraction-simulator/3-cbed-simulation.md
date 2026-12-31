# Simulation CBED

La **simulation CBED (Convergent-Beam Electron Diffraction)** calcule et affiche des clichés de diffraction à faisceau convergent à l'aide de la méthode des ondes de Bloch (Bethe). Les clichés CBED montrent des disques de diffraction au lieu de taches et contiennent de riches informations sur la symétrie, l'épaisseur et la structure du cristal.

> Cette fenêtre de paramètres s'ouvre lorsque vous sélectionnez **Optique** = **Convergence (électrons)** dans le [Simulateur de diffraction](index.md). La fermer avec son bouton × ramène **Optique** sur **Faisceau parallèle**. Les disques calculés peuvent être enregistrés ou copiés via **Fichier > Enregistrer les disques CBED** / **Copier les disques CBED** de la fenêtre principale du simulateur.

Conditions GUI : Source d'onde = Électrons · Optique = Convergence (électrons) · Calcul d'intensité = Théorie dynamique (automatique)

![Simulation CBED](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.png)

---

## Paramètres d'entrée

![Paramètres d'entrée](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Tant que cette fenêtre est ouverte, les panneaux **Paramètres des ondes de Bloch** et **Apparence** de la fenêtre principale sont désactivés ; le nombre d'ondes et les épaisseurs sont pris ici.

| Paramètre | Description | Par défaut / Typique |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED** : cliché standard où chaque disque correspond à une réflexion, avec le disque transmis (000) au centre. **LACBED** (Large-Angle CBED) : LACBED en champ clair ne montrant que le disque transmis (000). Les disques voisins ne sont pas ajoutés, de sorte qu'un demi-angle supérieur aux angles de Bragg peut être utilisé (le mode ne modifie pas lui-même le demi-angle). Utile pour observer les lignes HOLZ (higher-order Laue zone) et la symétrie | CBED |
| **Demi-angle conv. α (mrad)** | Demi-angle du cône du faisceau convergent (0–2000 mrad). Détermine la taille de chaque disque de diffraction (son diamètre angulaire est $2\alpha$ ; son diamètre dans l'espace réciproque est $2\sin\alpha/\lambda$) | 6 mrad par défaut ; typiquement 5–30 mrad |
| **Résolution des disques** (mrad/px) | Pas angulaire à l'intérieur de chaque disque. Le disque est échantillonné sur une grille $N\times N$ avec $N = \lceil 2\alpha / \text{resolution} \rceil$ ($N \ge 2$), et chaque point à l'intérieur du cercle (direction du faisceau incident) exige un calcul d'ondes de Bloch. Leur nombre est affiché sous **Pixels totaux**. Diviser le pas par deux multiplie le temps de calcul par quatre environ | 0.1 mrad/px par défaut |
| **Ondes diffractées** | Nombre demandé de faisceaux à inclure dans le calcul des ondes de Bloch pour chaque direction de faisceau incident (1–2048). Augmenter ce nombre peut améliorer la précision, mais le coût du problème aux valeurs propres croît comme $O(N^3)$ | 64 par défaut ; typiquement 100–500 |
| **Correction des faisceaux faibles** | Prend en compte les faisceaux diffractés faibles que le calcul classique néglige, ainsi que les réflexions HOLZ jusqu'à 60 nm⁻¹ (pour la recherche). **Ondes diffractées** devient alors le nombre de faisceaux de base (300 par défaut). Pour Si à 100 et 200 kV, l'erreur maximale des intensités des disques (intensité incidente = 1) est passée de 0,05–0,15 avec 64 faisceaux classiques à environ 0,0003, en 4,5 à environ 40 fois plus de temps. Avec l'absorption non locale ou si la mémoire ne suffit pas, le calcul classique est utilisé et la barre d'état l'indique | désactivé |
| **Épaisseur de / à / par pas de** | Valeurs de début, de fin et de pas de l'épaisseur de l'échantillon (nm, chacune 1–1000). Plusieurs épaisseurs sont calculées ensemble | 20 à 200 nm par défaut, pas de 20 nm |
| **Solveur** | Moteur de calcul : **Auto**, **Eigenproblem** (diagonalisation) ou **Matrix exponential** (exponentielle de matrice). **Auto** utilise la méthode de l'exponentielle de matrice lorsque la bibliothèque native est disponible, sinon le problème aux valeurs propres. Il passe aussi au problème aux valeurs propres lorsque les épaisseurs ne sont pas régulièrement espacées. **Eigenproblem** et **Matrix exponential** sont masqués lorsque la bibliothèque native n'est pas disponible | Auto |
| **Threads** | Nombre de threads parallèles (1–128). Désactivé pour **Auto** ; sélectionner un solveur le règle sur le nombre de processeurs logiques | — |
| **Tracer les cercles guides** | Lorsqu'elle est cochée, trace des cercles jaunes indiquant la limite de chaque disque de diffraction sur le cliché principal (en LACBED, un cercle pour 000 et des croix pour les autres réflexions) | activée |

---

## Run / Stop

- **Simuler** : démarre la simulation CBED avec les paramètres d'entrée actuels.
- **Arrêter** : annule le calcul en cours. Le résultat du dernier calcul terminé reste affiché (aussi lorsqu'un calcul échoue).

---

## Paramètres de sortie

![Paramètres de sortie](../../assets/cap-fr-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Une fois le calcul terminé, les paramètres de sortie deviennent disponibles. Tous modifient uniquement l'affichage sans recalculer.

| Paramètre | Description |
|-----------|-------------|
| **Épaisseur** | Déplacez le curseur pour choisir l'épaisseur à afficher parmi celles du dernier calcul terminé. Modifier les épaisseurs saisies reste sans effet jusqu'au prochain calcul |
| **Ajuster la luminosité** | **pour tous les disques** : une seule échelle de luminosité, normalisée au maximum sur tous les disques. **pour les disques individuels** : chaque disque est normalisé à son propre maximum (γ est remis à 0 et désactivé) |
| **Luminosité (Max / Min)** | Limites supérieure et inférieure de l'intensité affichée, en fractions du maximum (la position du curseur est appliquée à la puissance 4). À ajuster lorsque vous souhaitez accentuer des détails faibles |
| **Gamma (renforcer les disques externes)** | Multiplie chaque pixel par $\exp(\gamma\,r)$, où $r$ est sa distance au centre du cliché, afin de rendre les disques externes sombres à grand angle plus faciles à voir par rapport au disque transmis central. Actif uniquement avec **pour tous les disques** |
| **Dégradé** | Sélectionne la gradation d'intensité parmi **Positive** / **Negative** (noir et blanc inversés) |
| **Couleur** | Carte de couleurs utilisée pour l'affichage : **Gray**, **Cold-warm**, **Spectrum** ou **Fire** |

---

## Contexte physique

En CBED, le faisceau convergent est traité comme un grand nombre d'ondes planes de directions différentes. Pour chaque direction, les intensités de diffraction sont calculées par la méthode des ondes de Bloch et placées à la position correspondante dans les disques. Les lignes HOLZ (higher-order Laue zone) apparaissent sous forme de fines lignes sombres/claires à l'intérieur des disques. Pour une incidence suivant un axe de zone, elles sont sensibles à la périodicité du cristal le long du faisceau incident et sont utiles pour l'analyse structurale tridimensionnelle.

Là où des disques se recouvrent, leurs intensités sont additionnées de façon incohérente ; l'interférence entre eux n'est pas calculée.

Pour les détails théoriques, voir [Calcul CBED](../appendix/a3-bloch-wave/cbed.md).

---

## Voir aussi

- [Simulateur de diffraction (aperçu)](index.md)
- [Simulation SAED](1-saed-simulation.md)
- [Simulation PED](2-ped-simulation.md)
- [Calcul CBED](../appendix/a3-bloch-wave/cbed.md)
