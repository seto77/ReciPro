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
| **Pas** | Nombre de directions de faisceau parallèle calculées à intervalles égaux sur le cône de précession (2–1080). Le temps de calcul lui est proportionnel | **Auto** |
| **Auto** | Fixe **Pas** d'après l'angle de précession et l'épaisseur (activé par défaut). Décochez pour saisir vous-même un nombre | Activé |
| **Comparer les pas** | Ouvre une fenêtre qui compare les intensités calculées avec différents nombres de pas ([voir ci-dessous](#compare-steps)) | — |

### Nombre de pas {#precession-steps}

Plus l'angle de précession est grand et l'échantillon épais, plus l'intensité varie le long du cône et plus il faut de directions. **Auto** utilise 0,16 × angle de précession (mrad) × épaisseur (nm), arrondi au multiple de 36 supérieur, avec un minimum de 36 et un maximum de 1080. Pendant la rotation du cristal (à la souris ou par la rotation automatique de la fenêtre principale), le cliché est tracé avec 36 pas ; à l'arrêt, il est retracé avec le nombre automatique.

Le tableau donne l'écart des intensités par rapport à un calcul comportant au moins quatre fois plus de pas que **Auto** : somme des écarts absolus sur toutes les réflexions sauf 000, divisée par l'intensité totale (Si et GaAs, 200 kV, 240 ondes diffractées, à 0,5° de [001]).

| Angle de précession | Épaisseur | 36 pas | 72 pas | Auto |
|---|---|---:|---:|---:|
| 17,5 mrad | 20 nm | 0,05–0,13 % | 0,01–0,04 % | 0,01–0,04 % (72) |
| 17,5 mrad | 50 nm | 6,9–11,0 % | 0,30–0,68 % | 0,02–0,05 % (144) |
| 17,5 mrad | 100 nm | 20–26 % | 8,4–11,5 % | 0,04–0,08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2,6–5,7 % | 0,03–0,05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0,04–0,09 % (432) |

Cet écart ne vient que du nombre de pas. Les réflexions faibles et celles des zones de Laue d'ordre supérieur peuvent présenter un écart plus grand ; vérifiez les réflexions que vous utilisez avec **Comparer les pas**.

### Comparaison des pas de précession {#compare-steps}

La fenêtre effectue un seul calcul avec le nombre indiqué dans **Nombre max. de pas** et donne, pour chaque réflexion, l'intensité obtenue avec 1/4, 1/2 et la totalité des pas, ainsi que les écarts par rapport au maximum (ΔI, %). **Écart total** est la grandeur définie ci-dessus. Même si l'écart à 1/2 est petit, augmentez encore une fois **Nombre max. de pas** et vérifiez que les réflexions utilisées ne changent pas. Le cristal, l'orientation, l'angle de précession, l'épaisseur et le nombre d'ondes diffractées sont ceux du simulateur de diffraction, dont le cliché ne change pas. Le tableau peut être enregistré en CSV ou copié dans le presse-papiers.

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
