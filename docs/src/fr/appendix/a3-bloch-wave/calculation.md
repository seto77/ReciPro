# Calcul dynamique (noyau commun)

Cette page décrit le **noyau de diffusion dynamique par ondes de Bloch (Bethe)** commun aux simulateurs de diffraction et d'imagerie de ReciPro. Les protocoles propres à chaque méthode sont décrits ici :

- [SAED en faisceau parallèle](#parallel-beam-saed)
- [Formation de l'image HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Pour la théorie sous-jacente, voir [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md).

---

## Constantes

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : facteur de correction relativiste ; $E$ : tension d'accélération ; $m_0$, $m$ : masse de l'électron au repos et relativiste.
- $\Omega$ : volume de la maille élémentaire.
- $k_{vac}$ : nombre d'onde de l'électron dans le vide.

---

## Potentiel cristallin pour la diffusion élastique

Nous adoptons la convention de phase de l'annexe A2. Pour la ligne $\mathbf g$ et la colonne $\mathbf h$, les expressions ci-dessous utilisent $\mathbf g-\mathbf h$. Si $o_k$ est le taux d'occupation de l'atome $k$ situé en $\mathbf r_k$, le coefficient de Fourier du potentiel cristallin de diffusion élastique s'écrit

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

où le **facteur de diffusion atomique** des atomes neutres est donné par défaut par le modèle de Kirkland. Avec $q_K=|\mathbf g|=2s$ et les coefficients $a_i,b_i,c_i,d_i$ propres à chaque élément, il s'écrit

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Les coefficients de Kirkland supposent $q_K$ en Å⁻¹ et donnent $f_k$ en Å. L'approximation de Peng à cinq gaussiennes (partie finie pour les ions) s'écrit

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

Dans ces expressions, $T_k$ est le **facteur de Debye–Waller (de température)**. Pour un facteur de température isotrope $M_k$,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

et pour un tenseur de déplacement atomique anisotrope $\mathbf U$,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

avec la forme quadratique

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

Les composantes cartésiennes de $\mathbf g$ s'obtiennent à partir des vecteurs de base réciproques et des indices de Miller :

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    Les valeurs $U_{\mathbf g}$ et $V_{\mathbf g}$ affichées dans la table **Détails des taches** du simulateur de diffraction sont les valeurs brutes *avant* application du facteur relativiste $\gamma$.

---

## Potentiel d'absorption (diffusion thermique diffuse)

Le potentiel imaginaire (d'absorption) qui rend compte de la diffusion thermique diffuse (TDS) s'écrit

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

avec le **facteur de diffusion d'absorption** — une intégrale qui convole le facteur de diffusion élastique $f_e$ sur la sphère d'Ewald :

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Ici, $\mathbf K$ est le vecteur d'onde *diffusé*, qui parcourt la sphère $|\mathbf K| = k_{vac}$ avec l'élément d'angle solide $\mathrm d\Omega$. En fonction du vecteur de diffusion $\mathbf K-\mathbf k_{vac}$, les deux arguments sont $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ et $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$. ReciPro évalue l'intégrale numériquement par quadrature de Gauss–Legendre. Pour la TDS collectée par un détecteur annulaire STEM, ou la TDS rétrodiffusée en EBSD, **le même intégrande** est intégré sur le domaine angulaire du détecteur (un anneau ou l'hémisphère arrière).

!!! note "Atomes à paramètres de déplacement anisotropes"
    L'absorption dans le problème aux valeurs propres utilise la forme locale de l'intégrale ci-dessus, dans laquelle $\mathbf g$ et $\mathbf h$ sont remplacés par $\pm\mathbf G/2$ avec $\mathbf G=\mathbf g-\mathbf h$, de sorte qu'elle ne dépend que de $\mathbf G$. Pour les atomes ayant un tenseur de déplacement anisotrope $\mathbf U_k$, les calculs en faisceau parallèle (SAED), HRTEM, en précession (PED), CBED et STEM utilisent le tenseur pour chaque vecteur de diffusion au lieu du scalaire $M_k$. La contribution de l'atome $k$, facteur de Debye–Waller compris, est

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    La valeur dépend de la direction du faisceau en plus de $\mathbf G$.

    - **PED** : calculée pour chaque direction du faisceau. Le $U'_g$ affiché pour les réflexions moyennées est la valeur sur l'axe de précession.
    - **CBED** et méthode STEM **Par direction** : calculée pour des directions du faisceau espacées de 8 mrad, puis interpolée entre elles. Lors de tests, l'écart par rapport à un calcul direction par direction était inférieur à 0,001 % pour les intensités des réflexions CBED (RMS relatif) et à 0,0001 % pour les images STEM. Le $U'_g$ des **Détails des taches** en CBED est la valeur au centre du disque.
    - Noyaux du détecteur de la méthode STEM **Par direction** : le noyau du signal TDS annulaire utilise lui aussi le tenseur. Dans le noyau d'ionisation EDX, les déplacements n'interviennent que par le facteur de Debye–Waller de $\mathbf G$ ; le scalaire dans la direction de $\mathbf G$ y est donc exact.
    - Méthode STEM **Matrice commune** : n'utilise pas ce potentiel d'absorption, et utilise toujours les tenseurs de déplacement (voir [Calcul STEM](stem.md#shared-matrix)).

    Lorsque **Options ▸ Utiliser le tenseur de déplacement complet pour l'absorption** est désactivé, le scalaire $M_k$ dans la direction de $\mathbf G$ est utilisé dans toute l'intégrale (et dans le noyau du détecteur de la méthode STEM **Par direction**). Cette forme n'est pas la variance d'un potentiel déplacé thermiquement ; la matrice d'absorption peut donc avoir des valeurs propres négatives non physiques pour des atomes fortement anisotropes. L'option ne modifie pas les calculs EBSD, ALCHEMI et des lignes de Kikuchi, la méthode STEM **Matrice commune**, le noyau d'ionisation EDX, ni le $U'_g$ des **Détails des taches** cinématiques. Les cartes EDX de **Par direction** changent, elles, par la propagation de la sonde.

Le facteur élastique $f_{e,k}$ de l'intégrande est le suivant :

- **Atomes neutres avec $Z = 1\text{–}86$** : pour $0 \le s \le 6$ Å⁻¹, le $f_e$ calculé ab initio de **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415) ; voir la [page des facteurs de diffusion](../a2-beam-interaction/scattering-factor.md)) ; au-delà de $s = 6$ Å⁻¹, la **relation de Mott–Bethe** évaluée directement avec le facteur de rayons X de Waasmaier–Kirfel $f_0(s)$. Le saut à la limite est de 0,005–0,041 % pour Si, Fe et Au.
- **$Z = 87\text{–}98$** : à bas $s$, l'**ajustement à 5 gaussiennes de Peng**, raccordé de façon lisse à la relation de Mott–Bethe entre $1{,}5$ et $2{,}5$ Å⁻¹.
- **Atomes auxquels un ion est attribué** : le facteur de l'atome neutre, même si **Options ▸ Utiliser les facteurs de diffusion ioniques** est activé dans la fenêtre principale. Cette option ne modifie que les coefficients élastiques $U_g$. Les grands angles qui dominent l'intégrale voient la charge nucléaire, et non la charge ionique.

La relation de Mott–Bethe est utilisée à haut $s$ parce qu'une somme gaussienne décroît beaucoup plus vite que le vrai $f_e$ (qui décroît en $1/s^2$) au-delà de $s \gtrsim 2$ Å⁻¹. En rétrodiffusion, $s$ est de l'ordre de $k_{vac}$ (environ 40 Å⁻¹ à 200 kV), et une somme gaussienne seule sous-estimerait le facteur de diffusion de plusieurs ordres de grandeur.

!!! note "Poids de la queue de Mott–Bethe"
    La partie au-delà de $s = 6$ Å⁻¹ représente 1,3–4,7 % de $f'(0)$ (Si, Fe et Au ; 20 kV et 80–300 kV). Y changer le modèle du facteur de diffusion ne modifie $f'$ que de 0,04–0,43 % de $f'(0)$. Les tables de Temari sont des valeurs calculées publiées sans borne d'erreur certifiée.

Les coefficients $U^{C}$ et $U'$ sont les entrées de la matrice de structure $\mathbf A$ dans l'[Annexe A3](index.md).

---

## De la solution propre à l'intensité diffractée

La diagonalisation de la matrice de structure (voir [Annexe A3](index.md)) donne les valeurs propres $\lambda^{(j)}$ et les amplitudes des ondes de Bloch $C_{\mathbf g}^{(j)}$. Les amplitudes des ondes sur la surface de sortie — les **coefficients de transmission** $T_{\mathbf g}$ — à l'épaisseur de l'échantillon $t$ s'écrivent

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

ou, composante par composante,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : les coefficients de pondération (d'excitation) de chaque onde de Bloch, fixés par la condition aux limites sur la surface d'entrée.
- $t$ : épaisseur de l'échantillon.

L'intensité diffractée du faisceau $\mathbf g$ est alors

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Calcul SAED en faisceau parallèle { #parallel-beam-saed }

La SAED ordinaire (diffraction électronique en aire sélectionnée) est traitée comme une **diffraction en faisceau parallèle** avec une seule direction d'incidence et se calcule comme suit.

1. Utiliser l'orientation du cristal, la tension d'accélération, la longueur d'onde, la longueur de caméra et la géométrie du détecteur pour définir le vecteur d'onde incident dans le vide $\mathbf k_{vac}$ et le plan du détecteur.
2. Appliquer la correction de réfraction issue du potentiel interne moyen $U_0$ et obtenir le vecteur d'onde de référence du cristal $\mathbf k_0$.
3. Énumérer les vecteurs candidats du réseau réciproque $\mathbf g$ et évaluer leur distance à la sphère d'Ewald au moyen de grandeurs telles que $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ et l'erreur d'excitation $S_g$.
4. Calculer l'intensité de chaque réflexion à l'aide du mode d'intensité sélectionné (voir [7.1. Simulation SAED](../../7-diffraction-simulator/1-saed-simulation.md#intensity-calculation)). **Théorie dynamique** utilise $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ issu du noyau d'ondes de Bloch de cette page.
5. Projeter la direction de $\mathbf k_0+\mathbf g$ sur le plan du détecteur et la tracer comme une tache de diffraction.

Pour la PED, ce calcul est répété pour chaque direction du faisceau au cours de la précession et les intensités sont intégrées.

---

## Potentiel interne moyen et réfraction

Lorsque l'électron entre dans le cristal depuis le vide, le potentiel interne moyen $U_0$ modifie légèrement son nombre d'onde. La composante parallèle à la surface est fixée par la condition aux limites, de sorte que le vecteur d'onde dans le vide $\mathbf k_{vac}$ et le vecteur d'onde de référence du cristal $\mathbf k_0$ peuvent s'écrire

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

où $x$ est la correction le long de la normale à la surface. Elle s'obtient à partir de

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Ce $\mathbf k_0$ est utilisé pour $P_g$, $Q_g$, les erreurs d'excitation et la matrice de structure $\mathbf A$ sur la [page de présentation](index.md). Le potentiel d'absorption possède également une composante $\mathbf g=\mathbf 0$, $U'_0$, qui agit comme une atténuation moyenne commune pour les ondes se propageant à travers le cristal.

---

## Sélection des faisceaux

L'ensemble fini de faisceaux $\{\mathbf g\}$ du calcul par ondes de Bloch est choisi par ordre croissant de

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

ce qui privilégie les vecteurs du réseau réciproque courts et en même temps proches de la sphère d'Ewald. Les simulations STEM sélectionnent les faisceaux autrement ([9.2. Simulation STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

Les candidats sont au plus environ $8N$ réflexions qui satisfont un critère de proximité à la sphère d'Ewald, recueillies à partir de l'origine vers l'extérieur. $N$ est le nombre de faisceaux demandé, faisceau incident compris. Par défaut, les faisceaux dont les scores sont égaux à la tolérance près au seuil de sélection sont retenus ensemble ; le nombre réel peut donc dépasser $N$. Augmenter $N$ n'assouplit pas le critère de proximité ; comparer différents $N$ ne montre donc pas l'effet de ce critère. Décrire le même cristal avec une autre maille (par exemple une maille F en P1) peut changer l'ensemble de faisceaux. STEM utilise une autre règle ; voir [9.2. Simulation STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Les conditions d'axe de zone fortes et les clichés CBED présentant des détails de lignes HOLZ peuvent nécessiter plusieurs centaines de faisceaux, tandis que les conditions hors axe de zone peuvent converger avec moins de faisceaux.

---

## Choix du solveur

Les coefficients de transmission s'obtiennent par l'une des deux méthodes suivantes, qui résolvent la même équation de Bethe.

| Méthode | Caractéristique | Utilisation |
|--------|---------|-------------|
| Méthode des valeurs propres | Diagonalise la matrice de structure $\mathbf A$ et obtient les valeurs propres $\lambda^{(j)}$ et les vecteurs propres $C_{\mathbf g}^{(j)}$. La dépendance en épaisseur est ensuite évaluée via $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI et EBSD ; STEM avec **Par direction** ; CBED avec **Solveur** réglé sur **Eigenproblem** |
| Méthode de l'exponentielle de matrice | Évalue directement la matrice de diffusion $\exp(2\pi i\mathbf A t)$. | CBED avec **Solveur** réglé sur **Auto** (par défaut) ou **Matrix exponential** |

En CBED, **Auto** passe à la méthode des valeurs propres dans certaines conditions (voir [7.3. Simulation CBED](../../7-diffraction-simulator/3-cbed-simulation.md)). En STEM, **Matrice commune** (par défaut) n'utilise aucune de ces deux méthodes : les ondes traversent les couches d'atomes l'une après l'autre (voir [Méthodes de calcul](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Vérifications de convergence

Pour vérifier que l'ensemble de faisceaux est suffisamment grand, examinez la variation relative lorsque le nombre de faisceaux passe de $N-\Delta N$ à $N$ :

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Pour le STEM, comparez l'intensité de l'image pour chaque domaine angulaire du détecteur ; pour le CBED, l'intérieur des disques et les lignes HOLZ ; pour l'EBSD, les largeurs des bandes de Kikuchi et le fond du master pattern.

---

## Voir aussi

- [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md)
- [7.1. Simulation SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulation CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulateur de diffraction](../../7-diffraction-simulator/index.md)
