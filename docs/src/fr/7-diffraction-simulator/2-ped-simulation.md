# Simulation de la diffraction électronique en précession (PED)

La simulation **PED (Precession Electron Diffraction)** calcule les clichés de diffraction électronique obtenus en faisant précesser le faisceau incident sur un cône autour de l'axe optique.

> Pour les opérations communes à tous les modes, telles que le dessin et l'enregistrement, consultez la [page de présentation](index.md).

Conditions GUI : **Source d'onde = Électrons, Optique = Précession (électrons), Calcul d'intensité = Théorie dynamique (automatique)**

![Simulateur de diffraction en mode PED](../../assets/cap-fr-auto/FormDiffractionSimulator-ped.png)

---

## Présentation

En PED, le faisceau électronique est mis en précession sur un cône autour de l'axe optique, et les intensités diffractées sont moyennées sur les directions du faisceau le long du cône de précession. Cette moyenne peut réduire les effets dynamiques, mais ne les supprime pas : les intensités dépendent toujours de l'épaisseur et ne sont pas des intensités cinématiques.

---

## Source d'onde {#wavelength-setup}

![Source d'onde](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Choisissez **Électrons** dans **Source d'onde** et saisissez l'énergie ou la longueur d'onde (comme en [SAED](1-saed-simulation.md#wave-length)).

---

## Optique {#incident-beam}

![Optique](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Dans **Optique** (la géométrie du faisceau incident), sélectionnez **Précession (électrons)**. **Calcul d'intensité** est alors fixé sur **Théorie dynamique**, et le panneau de réglages de la méthode des ondes de Bloch ainsi que le panneau de réglages de la précession apparaissent.

---

## Réglages de la précession

![Paramètres de précession](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Paramètre | Description | Recommandé |
|-----------|-------------|-------------|
| **Angle préc.** | Demi-angle au sommet du cône de précession (mrad ; 0.1–500, 50 par défaut). La valeur par défaut de 50 mrad dépasse la plage recommandée ; saisissez l'angle de votre expérience | 10–40 mrad |
| **Pas** | Nombre de directions de faisceau parallèle échantillonnées sur le cône de précession (2–1080, 36 par défaut). Le temps de calcul croît linéairement avec ce nombre. Les échantillons épais demandent plus de directions : dans des essais sur Si et GaAs (200 kV, angle de précession 17,5 mrad), passer de 32 à 64 directions changeait les intensités de moins de 0,05 % à 20 nm, mais de 7–8 % à 100 nm (différence L2 relative) | 36–72 |

---

## Calcul d'intensité et réglages des ondes de Bloch

Les intensités de diffraction pour chaque direction du faisceau sont calculées par la méthode des ondes de Bloch, puis l'intensité de chaque réflexion est moyennée sur toutes les directions pour former le cliché PED.

![Paramètres des ondes de Bloch](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Paramètre | Description | Recommandé |
|-----------|-------------|-------------|
| **Ondes diffractées** | Nombre demandé de faisceaux diffractés pour chaque direction d'incidence (8–1000, 240 par défaut). Les ex æquo au seuil de sélection peuvent augmenter le nombre réel. Le coût du calcul des valeurs propres croît en $O(N^3)$ | Partir de la valeur par défaut et vérifier la convergence en l'augmentant |
| **Épaisseur** | Épaisseur de l'échantillon utilisée dans le calcul dynamique (nm ; 0.01–10000, 50 par défaut) | — |

Pour les détails du calcul dynamique, consultez [Calcul dynamique (méthode des ondes de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aspect des taches

![Aspect](../../assets/cap-fr-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Les réglages sont les mêmes que dans l'[apparence des taches de la SAED](1-saed-simulation.md#spot-appearance) pour **Théorie dynamique**, avec des intensités moyennées sur toutes les directions du faisceau.

---

## Comparaison avec la SAED

| Caractéristique | SAED | PED |
|---------|------|-----|
| Faisceau | Parallèle, fixe | En précession (balayage conique) |
| Effets dynamiques | Parfois importants | Peuvent être réduits par la moyenne sur les orientations |
| Réflexions HOLZ | Parfois difficiles à observer | Peuvent être plus visibles |
| Fiabilité de l'intensité | Peut être insuffisante pour l'analyse structurale | Convient souvent mieux à l'analyse structurale que SAED |
| Temps de calcul | Court | Long |

---

## Voir aussi

- [Simulateur de diffraction (présentation)](index.md)
- [Simulation de diffraction des rayons X](5-x-ray-neutron-diffraction.md)
- [Simulation SAED](1-saed-simulation.md)
- [Calcul dynamique (méthode des ondes de Bloch)](../appendix/a3-bloch-wave/calculation.md)
