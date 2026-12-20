# Facteur de structure

Le facteur de diffusion atomique décrit un seul atome ; le **facteur de structure** décrit comment tous les atomes de la maille diffusent *ensemble*. C'est la grandeur que l'onglet **Réflexions** tabule (`F_real`, `F_inv`, $\lvert F\rvert$, $F^2$), et il constitue le lien entre la physique atomique de la page précédente et les intensités diffractées.

=== "X-ray"
    ![Réflexions — X-ray](../../../assets/cap-fr-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Réflexions — electron](../../../assets/cap-fr-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Réflexions — neutron](../../../assets/cap-fr-auto/FormBeamInteraction-neutron-reflections.png)

---

## Interférence sur la maille

Le facteur de structure de la réflexion $\mathbf g = (hkl)$ est la somme cohérente des facteurs de diffusion atomiques, chacun pondéré par la phase issue de la position fractionnaire $\mathbf r_j = (x_j,y_j,z_j)$ de l'atome :

$$F_{\mathbf g} = \sum_{j} o_j\, f_j(s,E)\, T_j(\mathbf g)\, \exp\!\left(-2\pi i\,(h x_j + k y_j + l z_j)\right).$$

- $o_j$ : **occupancy** du site (taux d'occupation, fractionnaire, pour une occupation partielle ou mixte).
- $f_j(s,E)$ : le facteur de diffusion atomique de l'atome $j$ pour le faisceau courant — $f_0+f'-if''$ pour les rayons X dans la [convention de phase](index.md#phase-convention) de ReciPro, $f_e$ pour les électrons, $b$ pour les neutrons.
- $T_j(\mathbf g)$ : le facteur de Debye–Waller (ci-dessous).
- La phase $-2\pi i$ suit la [convention](index.md#phase-convention) de ReciPro.

L'intensité est le module au carré,

$$I_{\mathbf g} \;\propto\; \lvert F_{\mathbf g}\rvert^2 = F_\text{real}^2 + F_\text{inv}^2 ,$$

ce qui correspond à la colonne $F^2$ du tableau. `F_real` et `F_inv` sont les parties réelle et imaginaire du facteur de structure complexe. Même avec des facteurs atomiques purement réels, $F_{\mathbf g}$ est en général complexe pour une structure non centrosymétrique (ou pour une origine décalée) ; la dispersion anomale des rayons X ($f$ complexe) et les longueurs de diffusion neutronique complexes ajoutent une contribution imaginaire supplémentaire. `F_inv` ne s'annule pour *toutes* les réflexions que lorsque la structure est centrosymétrique avec l'origine en un centre de symétrie et que tous les facteurs sont réels.

---

## Le facteur de Debye–Waller

Les atomes vibrent autour de leurs sites d'équilibre, étalant la densité de diffusion et réduisant les facteurs aux grands angles. Pour un mouvement isotrope,

$$T_j = \exp\!\left(-B_j\, s^2\right), \qquad B_j = 8\pi^2\langle u_j^2\rangle,$$

où $\langle u_j^2\rangle$ est le déplacement quadratique moyen le long de la direction de diffusion et $B_j$ le paramètre de déplacement isotrope (Å²). Un mouvement anisotrope généralise ceci en

$$T_j = \exp\!\left(-2\pi^2\,\mathbf g^{\mathsf T}\!\mathbf U_j\,\mathbf g\right),$$

avec $\mathbf U_j$ le tenseur de déplacement et $\mathbf g$ le vecteur du réseau réciproque ($|\mathbf g|=1/d$, et non $Q=2\pi\lvert\mathbf g\rvert$). Pour un solide de Debye, le déplacement quadratique moyen est lui-même une fonction de la température $T$, de la masse atomique $M$ et de la température de Debye $\Theta_D$,

$$\langle u^2\rangle = \frac{3\hbar^2}{M k_B \Theta_D}\left[\frac14 + \left(\frac{T}{\Theta_D}\right)^2\!\int_0^{\Theta_D/T}\frac{x}{e^x-1}\,dx\right],$$

de sorte que $B$ croît avec la température et décroît pour les atomes lourds. ReciPro utilise directement les valeurs $B_j$ tabulées ou saisies. Depuis la v.4.955, dans les calculs cinématiques et dynamiques, il ramène à 0 tout $B_j$ négatif. Cette correction s'applique si $U_\mathrm{iso}$ est négatif ou si le tenseur anisotrope donne une valeur négative dans la direction du vecteur de diffusion. Dans ce dernier cas, elle ne s'applique que dans cette direction, pour chaque site équivalent. Ainsi, $T_j$ ne dépasse jamais 1. Comme $T_j$ multiplie le facteur de diffusion, l'onglet **Facteurs de diffusion** peut appliquer le même amortissement $e^{-Bs^2}$ aux courbes tracées. L'amortissement croît avec la température et avec $s$, ce qui explique pourquoi la diffusion thermique diffuse (intensité retirée des faisceaux de Bragg cohérents et redistribuée dans un fond diffus) alimente le potentiel absorptif dans la théorie dynamique ([Annexe A3](../a3-bloch-wave/index.md)).

---

## Extinctions : systématiques vs accidentelles

Une réflexion peut être **absente** pour deux raisons distinctes :

- **Extinctions systématiques (liées au groupe d'espace).** Le centrage du réseau et les éléments de symétrie possédant une composante de translation (axes hélicoïdaux, plans de glissement) font disparaître *exactement* des classes entières de réflexions, pour chaque cristal de ce groupe d'espace, indépendamment du contenu atomique. Ce sont les règles qui sous-tendent **Masquer les plans interdits**.
- **Quasi-extinctions accidentelles.** Lorsque les contributions atomiques s'annulent par hasard pour une structure particulière, l'intensité est faible mais non interdite par la symétrie, et elle peut réapparaître si la composition ou les positions changent. Celles-ci ne sont *pas* supprimées par les règles d'extinction.

Une extinction systématique est une annulation de phase entre les copies de la maille reliées par symétrie. Pour des translations de centrage $\mathbf t_\alpha$, le facteur de structure porte un facteur commun

$$F_{\mathbf g} \propto \sum_\alpha e^{-2\pi i\,\mathbf g\cdot\mathbf t_\alpha},$$

qui est nul pour certains $hkl$. Pour le centrage interne (body-centring, $\mathbf t = \tfrac12,\tfrac12,\tfrac12$),

$$1 + e^{-\pi i (h+k+l)} = 0 \quad\Longleftrightarrow\quad h+k+l \ \text{odd}.$$

Les extinctions systématiques les plus courantes sont :

| Élément de symétrie | Condition d'extinction | Réflexions affectées |
|---|---|---|
| $I$ (centré interne) | $h+k+l$ impair | tous les $hkl$ |
| $F$ (centré face) | $h,k,l$ de parité mixte | tous les $hkl$ |
| $C$ (centré C) | $h+k$ impair | tous les $hkl$ |
| axe hélicoïdal $2_1$ $\parallel b$ | $k$ impair | $0k0$ |
| plan de glissement $a$ $\perp b$ | $h$ impair | $h0l$ |
| plan de glissement $c$ $\perp b$ | $l$ impair | $h0l$ |

Les conditions de centrage s'appliquent à chaque réflexion ; les conditions d'axe hélicoïdal et de plan de glissement ne s'appliquent qu'à la rangée axiale ou à la zone correspondante, ce qui est précisément ce qui les rend diagnostiques du groupe d'espace.

---

## La loi de Friedel et sa rupture

Pour une structure à facteurs de diffusion réels (non résonants), conjuguer la somme et inverser le signe de $\mathbf g$ montre directement que (en omettant les poids réels $o_j T_j$ par souci de clarté)

$$F_{-\mathbf g} = \sum_j f_j\, e^{+2\pi i\,\mathbf g\cdot\mathbf r_j} = \left(\sum_j f_j\, e^{-2\pi i\,\mathbf g\cdot\mathbf r_j}\right)^{*} = F_{\mathbf g}^{*}, \qquad\text{hence}\qquad \lvert F_{hkl}\rvert = \lvert F_{\bar h\bar k\bar l}\rvert \quad\text{(Friedel's law).}$$

La figure de diffraction paraît alors centrosymétrique même si le cristal ne l'est pas. **La dispersion anomale peut rompre cette symétrie.** Notons $A_{\mathbf g}$ et $B_{\mathbf g}$ les contributions respectives de $f_0+f'$ et de $f''$. On a $F_{\mathbf g} = A_{\mathbf g} - i B_{\mathbf g}$ et $F_{-\mathbf g} = A_{\mathbf g}^{*} - i B_{\mathbf g}^{*}$ dans la convention $f = f_0 + f' - i f''$ de ReciPro. On en déduit la **différence de Bijvoet**

$$\lvert F_{\mathbf g}\rvert^2 - \lvert F_{-\mathbf g}\rvert^2 = -4\,\operatorname{Im}\!\left(A_{\mathbf g}\, B_{\mathbf g}^{*}\right),$$

qui est non nulle si et seulement si $A_{\mathbf g}$ et $B_{\mathbf g}$ sont tous deux non nuls et que leur déphasage n'est pas un multiple entier de $\pi$. La différence s'annule si la structure est centrosymétrique ou si tous les facteurs de diffusion atomiques sont des multiples réels d'un même nombre complexe. Les différences de Bijvoet permettent de déterminer la structure absolue d'un cristal non centrosymétrique, même achiral. Près d'un seuil d'absorption, ReciPro peut donner des valeurs de $\lvert F\rvert$ différentes pour les deux réflexions d'une paire de Friedel. Une valeur non nulle de `F_inv` ne suffit pas à établir l'existence d'une différence de Bijvoet.

---

## Du facteur de structure à l'intensité sur poudre

Activer **Intensités de diffraction des poudres (optique de Bragg-Brentano)** convertit $\lvert F\rvert^2$ en une intensité relative sur poudre en intégrant la géométrie d'un polycristal orienté aléatoirement :

$$I_{hkl} \;\propto\; m_{hkl}\, \lvert F_{hkl}\rvert^2\, L p(\theta),$$

- $m_{hkl}$ : **multiplicité** — le nombre de plans équivalents par symétrie qui se superposent au même $2\theta$ (la colonne *Multi.* du tableau).
- $Lp(\theta)$ : le facteur de **Lorentz–polarisation** pour l'optique Bragg–Brentano, $Lp = \dfrac{1+\cos^2 2\theta}{\sin^2\theta\,\cos\theta}$, qui rehausse fortement les pics aux petits angles.

Comme les plans équivalents sont fusionnés en une seule raie dans ce mode, ReciPro force également *Masquer les plans équivalents* et *Masquer les plans interdits*.

---

## Voir aussi

- [Facteurs de diffusion atomiques](scattering-factor.md) — les $f_j$ qui entrent dans la somme.
- [Atténuation & transport](attenuation-transport.md) — ce qu'il advient du faisceau entre les événements de diffusion.
- [3. Interaction du faisceau → onglet Réflexions](../../3-beam-interaction.md#reflections-tab)
- [Annexe A3. Diffraction dynamique](../a3-bloch-wave/index.md) — lorsque $\lvert F\rvert^2$ (cinématique) ne suffit plus.
