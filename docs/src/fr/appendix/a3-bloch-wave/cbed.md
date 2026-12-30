# Calcul CBED

Le CBED (diffraction électronique en faisceau convergent) traite chaque point à l'intérieur du diaphragme de formation de la sonde (condenseur) comme une **onde plane incidente partielle**, effectue le [calcul dynamique](calculation.md) pour chaque direction d'incidence et place les intensités obtenues aux positions correspondantes dans les disques de diffraction.

---

## Représentation du faisceau convergent

À la surface d'entrée, la sonde convergente peut s'écrire comme une somme d'ondes planes, en utilisant la position de la sonde $\mathbf R_0$, la phase de la lentille $\chi(\mathbf K)$ et la fonction d'ouverture $A(\mathbf K)$ :

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

Ici, $\mathbf K$ est la composante du vecteur d'onde incident parallèle à la surface de l'échantillon. Pour un diaphragme de formation de la sonde circulaire idéal avec un demi-angle de convergence $\alpha$ et une longueur d'onde électronique $\lambda$,

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

Une phase de lentille représentative, utilisant la défocalisation $\Delta f$ et l'aberration sphérique $C_s$, s'écrit

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

Parmi ces paramètres, la simulation CBED de ReciPro n'utilise que le demi-angle de convergence ; les aberrations ne sont pas prises en compte.

---

## Calcul dynamique pour chaque direction

Chaque $\mathbf K$ à l'intérieur du diaphragme est traité comme un faisceau incident parallèle :

1. Déterminez le vecteur d'onde de référence réfracté $\mathbf k_0(\mathbf K)$ à partir de $\mathbf K$ et de la normale à la surface de l'échantillon.
2. Sélectionnez les faisceaux réfléchis à l'aide de la grandeur de classement $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$.
3. Construisez la matrice de structure $\mathbf A$ et calculez les coefficients de transmission $T_{\mathbf g}(t;\mathbf K)$ à l'épaisseur $t$.

---

## Assemblage des disques de diffraction

En plaçant les ondes de sortie de toutes les directions $\mathbf K$ dans le plan de diffraction, on obtient l'intensité à l'intérieur du disque transmis et des disques diffractés. Si $\mathbf Q$ est la coordonnée du plan de diffraction, le CBED moyenné en position ou les conditions de faible cohérence peuvent être approchés par une somme d'intensités incohérente :

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

ReciPro additionne aussi les intensités là où les disques se recouvrent ; l'interférence entre les disques n'est pas calculée. Le mode LACBED ne fournit que le disque transmis (000) et exclut les contributions des disques voisins qui le recouvrent.

---

## Ce que montre le CBED

- Une modification de l'épaisseur modifie les oscillations à l'intérieur des disques, les lignes HOLZ et les franges de Kossel–Möllenstedt.
- Une modification de l'orientation incidente modifie quelles réflexions sont fortement excitées.
- Une augmentation de l'angle de convergence élargit les disques et peut révéler des recouvrements ainsi que des informations issues des zones de Laue d'ordre supérieur.

---

## Paramètres pratiques

- **Nombre de faisceaux** : Les conditions d'axe de zone fortes et le détail des lignes HOLZ exigent de nombreux faisceaux réfléchis. Vérifiez comment l'intérieur des disques évolue lorsque le nombre maximal d'ondes de Bloch est augmenté.
- **Échantillonnage angulaire** : Si l'échantillonnage de $\mathbf K$ à l'intérieur du diaphragme est trop grossier, l'intensité des disques devient granuleuse. Des angles de convergence plus grands exigent un échantillonnage plus fin.

## Voir aussi

- [Calcul dynamique (cœur commun)](calculation.md)
- [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md)
- [7.3. Simulation CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
