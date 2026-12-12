# Simulation de la diffraction électronique en précession (PED)

La simulation **PED (Precession Electron Diffraction)** calcule les clichés de diffraction électronique obtenus en faisant précesser le faisceau incident sur un cône autour de l'axe optique.

> Cette page recense tous les paramètres qui apparaissent sur le côté droit lorsque vous sélectionnez **Source d'onde = Électrons, Optique = Précession (électrons), Calcul d'intensité = Théorie dynamique (automatique)**. Notez que **la sélection de Précession (électrons) dans Optique bascule automatiquement le calcul d'intensité sur Théorie dynamique**. Pour les opérations à l'échelle de la fenêtre, telles que le dessin et l'enregistrement, consultez la [page de présentation](index.md).

Conditions GUI : **Source d'onde = Électrons, Optique = Précession (électrons), Calcul d'intensité = Théorie dynamique (automatique)**

![Simulateur de diffraction en mode PED](../../assets/cap-fr-auto/FormDiffractionSimulator-ped.png)

---

## Présentation

En PED, le faisceau électronique est mis en précession sur un cône autour de l'axe optique, et les clichés de diffraction obtenus pour chaque direction de faisceau sur le cône de précession sont intégrés. Par rapport à la SAED conventionnelle, cela offre les avantages suivants :

- Les effets dynamiques sont réduits par la moyenne sur les directions du faisceau, mais pas supprimés : les intensités dépendent toujours de l'épaisseur et ne sont pas des intensités cinématiques
- Les réflexions des zones de Laue d'ordre supérieur (HOLZ) sont observées plus clairement
- Les intensités conviennent souvent mieux à l'analyse structurale que celles de SAED

---

## Source d'onde {#wavelength-setup}

![Source d'onde](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Puisque la PED est une diffraction électronique, sélectionnez **Électrons** comme **Source d'onde**. La saisie de l'énergie des électrons (keV) ou de la longueur d'onde (Å ou nm, au choix ; Å par défaut) calcule la longueur d'onde corrigée relativistement.

---

## Optique {#incident-beam}

![Optique](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Dans **Optique** (la géométrie du faisceau incident), sélectionnez **Précession (électrons)** (disponible uniquement lorsque **Électrons** est sélectionné).

> **Note** : La sélection de **Précession (électrons)** **bascule automatiquement le calcul d'intensité sur Théorie dynamique**, et le panneau de réglages de la méthode des ondes de Bloch ainsi que le panneau de réglages de la précession apparaissent. **Erreur d'excitation** / **Cinématique & err. exc.** ne peuvent plus être sélectionnés.

---

## Réglages de la précession

![Paramètres de précession](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Définissez la forme et l'échantillonnage du cône de précession.

| Paramètre | Description | Recommandé |
|-----------|-------------|-------------|
| **Angle préc.** | Angle de précession, c'est-à-dire le demi-angle au sommet du cône de précession (mrad ; 0.1–500, 50 par défaut) <!-- 261106Cl 仕上げ R3 D1: 欄名 Demi-angle → Angle préc. -->. La valeur par défaut de 50 mrad dépasse la plage recommandée ; saisissez l'angle de votre expérience | 10–40 mrad |
| **Pas** | Nombre de directions de faisceau parallèle échantillonnées sur le cône de précession (2–1080, 36 par défaut). Des valeurs plus grandes donnent une intégration plus lisse mais augmentent linéairement le temps de calcul. Les échantillons épais demandent plus de directions : dans des essais sur Si et GaAs à 200 kV et 17,5 mrad avec 64 et 128 ondes, passer de 32 à 64 directions changeait l'ensemble des intensités de moins de 0,05 % à 20 nm, mais de 7–8 % à 100 nm (différence L2 relative, faisceau direct compris) | 36–72 |

---

## Calcul d'intensité et réglages des ondes de Bloch

Dès que **Précession (électrons)** est sélectionné, **Calcul d'intensité** est fixé sur **Théorie dynamique** (automatique). Pour le faisceau parallèle dans chaque direction de précession, l'intensité de diffraction est calculée par la méthode des ondes de Bloch (calcul dynamique), et l'intégration sur toutes les directions donne le cliché PED.

![Paramètres des ondes de Bloch](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Paramètre | Description | Recommandé |
|-----------|-------------|-------------|
| **Nombre d'ondes diffractées** | Nombre d'ondes de Bloch incluses dans le problème aux valeurs propres (8–1000, 240 par défaut). Des valeurs plus grandes donnent des intensités plus précises, mais le temps de calcul croît en $O(N^3)$ | Partir de la valeur par défaut et vérifier en l'augmentant |
| **Épaisseur** | Épaisseur de l'échantillon utilisée dans le calcul dynamique (nm ; 0.01–10000, 50 par défaut) | — |

Le coût de calcul correspond à peu près à « nombre d'étapes × calcul des ondes de Bloch par direction ». Pour les détails du calcul dynamique, consultez [Calcul dynamique (méthode des ondes de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aspect des taches

![Aspect](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Contrôle la manière dont chaque tache de diffraction est dessinée.

- **Sphère pleine / Gaussienne** : Modèle géométrique des nœuds du réseau réciproque. **Sphère pleine** dessine la section d'une sphère de rayon $R$ avec la sphère d'Ewald, et **Gaussienne** dessine la section (une gaussienne 2D) d'une gaussienne 3D avec $\sigma = R$ et la sphère d'Ewald.
- **Opacité** : Transparence de la tache (0 = transparent, 1 = opaque).
- **Rayon de tache (R)** : Rayon des nœuds du réseau réciproque. Pour les intensités dynamiques, l'intégrale gaussienne $=$ Luminosité $\times I_\text{dyn}$, et Sphère pleine utilise le rayon $R \times I_\text{dyn}^{1/2}$ (de sorte que l'aire est proportionnelle à l'intensité dynamique).
- **Luminosité**, **Échelle de couleurs**, **Échelle log** : affichés uniquement en mode **Gaussienne**. **Luminosité** met à l'échelle l'intensité intégrée de la gaussienne dessinée ; **Échelle de couleurs** vaut **Gray** (taches dans les couleurs de taches ci-dessous), **Cold-warm**, **Spectrum** ou **Fire** ; **Échelle log** affiche l'intensité sur une échelle logarithmique.
- **Couleur de tache** : affiché tant que l'**Échelle de couleurs** est **Gray** (réglage initial) : **Taches générales** / **Taches éteintes (hélic./gliss.)** / **Taches éteintes (centrage)**.
- **Couleur par cristal** : Dessine les taches dans la couleur attribuée à chaque cristal.

---

## Comparaison avec la SAED

| Caractéristique | SAED | PED |
|---------|------|-----|
| Faisceau | Parallèle, fixe | En précession (balayage conique) |
| Effets dynamiques | Importants | Moyennés, plus faibles |
| Réflexions HOLZ | Faibles | Apparaissent fortement |
| Fiabilité de l'intensité | Peut être insuffisante pour l'analyse structurale | Convient souvent mieux à l'analyse structurale que SAED |
| Temps de calcul | Court | Long |

---

## Voir aussi

- [Simulateur de diffraction (présentation)](index.md)
- [Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md)
- [Simulation SAED](1-saed-simulation.md)
- [Calcul dynamique (méthode des ondes de Bloch)](../appendix/a3-bloch-wave/calculation.md)
