# Calcul dynamique (noyau commun)

Les simulateurs de diffraction et d'imagerie de ReciPro partagent un **noyau commun de diffusion dynamique par ondes de Bloch (Bethe)**, décrit sur cette page (potentiel cristallin, termes de Debye–Waller et d'absorption, problème aux valeurs propres, coefficients de transmission et intensités). Les protocoles propres à chaque méthode s'appuient sur ce noyau :

- [SAED en faisceau parallèle](#parallel-beam-saed)
- [Formation de l'image HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Pour la théorie sous-jacente (équation de Schrödinger, théorème de Bloch, équation dynamique de Bethe, problème aux valeurs propres et définitions de la sphère d'Ewald), voir [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md).

---

## Constantes

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : facteur de correction relativiste ; $E$ : tension d'accélération ; $m_0$, $m$ : masse de l'électron au repos et relativiste.
- $\Omega$ : volume de la maille élémentaire.
- $k_{vac}$ : nombre d'onde de l'électron dans le vide.

---

## Potentiel cristallin pour la diffusion élastique

Nous adoptons la convention de phase de l'annexe A2. Pour la ligne $\mathbf g$ et la colonne $\mathbf h$, les expressions ci-dessous utilisent $\mathbf g-\mathbf h$. Le code passe la différence opposée $\mathbf h-\mathbf g$ et utilise un signe positif dans l'exposant. Si $o_k$ est le taux d'occupation de l'atome $k$ situé en $\mathbf r_k$, le coefficient de Fourier du potentiel cristallin de diffusion élastique s'écrit

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

où le **facteur de diffusion atomique** des atomes neutres est donné par défaut par le modèle de Kirkland. Avec $q_K=|\mathbf g|=2s$ et les coefficients $a_i,b_i,c_i,d_i$ propres à chaque élément, il s'écrit

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Les coefficients de Kirkland supposent $q_K$ en Å⁻¹ et donnent $f_k$ en Å. ReciPro convertit les longueurs en nm pour le calcul. L'approximation de Peng à cinq gaussiennes (partie finie pour les ions) s'écrit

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
    Les valeurs $U_{\mathbf g}$ affichées dans la table **Détails des taches** du simulateur de diffraction sont les valeurs brutes *avant* application du facteur relativiste $\gamma$.

---

## Potentiel d'absorption (diffusion thermique diffuse)

Le potentiel imaginaire (d'absorption) qui rend compte de la diffusion thermique diffuse (TDS) s'écrit

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

avec le **facteur de diffusion d'absorption** — une intégrale qui convole le facteur de diffusion élastique $f_e$ sur la sphère d'Ewald :

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Ici, $\mathbf K$ est le vecteur d'onde *diffusé*, qui parcourt la sphère $|\mathbf K| = k_{vac}$ avec l'élément d'angle solide $\mathrm d\Omega$ ; $\mathbf K-\mathbf k_{vac}$ est donc le vecteur de diffusion de cette direction. De façon équivalente, les deux arguments sont $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ et $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$, forme sous laquelle ReciPro les évalue. ReciPro évalue cette intégrale numériquement par quadrature de Gauss–Legendre (l'intégrande présente un pic aigu vers l'avant ; l'angle polaire est donc découpé en intervalles géométriques du module du vecteur de diffusion pour le résoudre). Pour la TDS collectée par un détecteur annulaire STEM, ou la TDS rétrodiffusée en EBSD, **le même intégrande** est intégré sur le domaine angulaire du détecteur (un anneau ou l'hémisphère arrière).

!!! note "Atomes à paramètres de déplacement anisotropes"
    L'absorption dans le problème aux valeurs propres utilise la forme locale de l'intégrale ci-dessus, dans laquelle $\mathbf g$ et $\mathbf h$ sont remplacés par $\pm\mathbf G/2$ avec $\mathbf G=\mathbf g-\mathbf h$, de sorte qu'elle ne dépend que de $\mathbf G$ ; $M_k$ y est un scalaire. Pour les atomes ayant un tenseur de déplacement anisotrope $\mathbf U_k$, les calculs en faisceau parallèle (SAED), HRTEM, en précession (PED), CBED et STEM utilisent à la place le tenseur pour chaque vecteur de diffusion. La contribution de l'atome $k$, facteur de Debye–Waller compris, est

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    La valeur dépend de la direction du faisceau en plus de $\mathbf G$. En PED, elle est calculée pour chaque direction du faisceau ; le $U'_g$ affiché pour les réflexions moyennées est la valeur sur l'axe de précession. En CBED, la direction du faisceau change dans le disque : la valeur est calculée en des nœuds espacés de 8 mrad autour de la direction interne du faisceau au centre du disque, puis interpolée bilinéairement pour chaque direction (lors de tests à 20 et 200 keV avec des demi-angles jusqu'à 30 mrad, l'écart RMS relatif des intensités des réflexions par rapport à un calcul direction par direction était inférieur à 0,001 %). Les directions à plus de 60° du centre du disque, et toutes les directions lorsque la table des nœuds dépasserait 1 Gio, sont calculées directement. Le $U'_g$ des **Détails des taches** en CBED est la valeur au centre du disque. La sélection des faisceaux avec dressed tail en CBED conserve l'absorption antérieure. Avec la méthode STEM **Par direction**, les mêmes nœuds autour de la direction interne du faisceau au centre de la sonde donnent l'absorption pour la propagation de chaque direction du faisceau convergent (lors d'un test sur le quartz [123] à 20 keV avec un demi-angle de 15 mrad, les images différaient de moins de 0,0001 % d'un calcul direction par direction) ; avec **Matrice commune**, la valeur pour une incidence suivant l'axe de zone sert pour toutes les directions. Le noyau du détecteur du signal TDS annulaire utilise lui aussi le tenseur pour chaque vecteur de diffusion (jusqu'à la v.4.957, le scalaire $M_k$ dans la direction de $\mathbf G$). Dans le noyau d'ionisation EDX, les déplacements n'interviennent que par le facteur de Debye–Waller de $\mathbf G$ ; le scalaire dans la direction de $\mathbf G$ y est donc exact. Lorsque **Options ▸ Utiliser le tenseur de déplacement complet pour l'absorption** est désactivé, le scalaire $M_k$ dans la direction de $\mathbf G$ est utilisé dans toute l'intégrale, comme dans l'absorption de v.4.954 et des versions antérieures (CBED et STEM : v.4.955 et antérieures) ; avec la méthode STEM **Par direction**, le noyau du détecteur reprend alors aussi la forme de la v.4.957 et des versions antérieures. Cette forme n'est pas la variance d'un potentiel déplacé thermiquement ; la matrice d'absorption peut donc avoir des valeurs propres négatives non physiques pour des atomes fortement anisotropes. L'option n'agit pas sur les autres calculs (EBSD, ALCHEMI, lignes de Kikuchi, noyau d'ionisation EDX en STEM, et noyau TDS par défaut de la méthode STEM **Matrice commune**, qui utilise toujours le tenseur) ni sur le $U'_g$ des **Détails des taches** cinématiques ; l'affinement dynamique de Spot ID utilise le calcul CBED et suit l'option. Les cristaux dont les paramètres de déplacement de tous les sites sont isotropes donnent les mêmes valeurs dans les deux cas.

Le facteur élastique $f_{e,k}$ de l'intégrande provient de deux sources. Pour les **atomes neutres avec $Z = 1\text{–}86$**, c'est, pour $0 \le s \le 6$ Å⁻¹, le $f_e$ calculé ab initio de **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415) ; voir la [page des facteurs de diffusion](../a2-beam-interaction/scattering-factor.md)), et au-delà de $s = 6$ Å⁻¹ la **relation de Mott–Bethe** évaluée directement avec le facteur de rayons X de Waasmaier–Kirfel $f_0(s)$ ; **la partie au-delà de 6 Å⁻¹ n'est pas une valeur de Temari**. Les deux sont raccordées en $s = 6$ Å⁻¹ sans ajustement des valeurs (le saut y est de 0,005–0,041 % pour Si, Fe et Au). Pour les **entrées ioniques** et $Z = 87\text{–}98$, que dataset-factors v2.0.0 ne couvre pas, la partie à bas $s$ est l'**ajustement à 5 gaussiennes de Peng**, raccordé de façon lisse à la même queue de Mott–Bethe entre $1{,}5$ et $2{,}5$ Å⁻¹. Dans les calculs dynamiques, les entrées ioniques ne sont utilisées que si **Options ▸ Utiliser les facteurs de diffusion ioniques** est activé dans la fenêtre principale ; par défaut, les atomes auxquels un ion est attribué y sont traités comme des atomes neutres et utilisent donc aussi, pour $Z = 1\text{–}86$, le $f_e$ de Temari ci-dessus. Une queue est nécessaire parce qu'une somme gaussienne décroît beaucoup trop vite au-delà de $s \gtrsim 2$ Å⁻¹ (les queues gaussiennes s'éteignent exponentiellement, alors que le vrai $f_e$ possède une queue en $1/s^2$), ce qui sous-estimerait la rétrodiffusion de plusieurs ordres de grandeur à $s$ de l'ordre de $k_{vac}$ (environ 40 Å⁻¹ à 200 kV). Deux détails d'implémentation : $f_0(s)$ est borné à $[0, Z]$ (certaines formes ajustées divergent hors de leur domaine d'ajustement), et le $f_0$ de l'atome neutre est utilisé même pour les entrées ioniques (à haut $s$, seule la charge nucléaire est vue, pas le nuage électronique).

!!! note "Poids de la queue de Mott–Bethe"
    La partie au-delà de $s = 6$ Å⁻¹ représente 1,5–4,7 % de $f'(0)$ (80–300 kV, $B = 0{,}3\text{–}1{,}0$ Å², Si/Fe/Au, $|\mathbf g|/2 \le 25$ nm⁻¹ ; 1,3–3,7 % à 20 kV). Changer de modèle de queue ne modifie $f'$ que de 0,04–0,43 % de $f'(0)$. Utiliser Temari en dessous de 6 Å⁻¹ plutôt que l'ajustement de Peng raccordé de façon lisse à la queue de Mott–Bethe entre 1,5 et 2,5 Å⁻¹ modifie $f'$ de 0,06–0,27 % de $f'(0)$, et les observables simulées (CBED, STEM, HRTEM) d'au plus 0,45 % (norme L2 relative ; Si, Au, quartz, graphite et Fe₃O₄ ; 80–300 kV ; $B = 0{,}3\text{–}1{,}0$ Å² ; STEM et HRTEM à 10 et 20 nm, CBED à 20–100 nm). Les tables de Temari sont des valeurs calculées publiées sans borne d'erreur certifiée (`certification_status = not_certified`).

!!! note
    Lorsque $f_e$ est une somme de gaussiennes pures, l'intégrale s'exprime analytiquement par une double somme de gaussiennes. Les anciennes versions de ReciPro l'utilisaient comme facteur de diffusion d'absorption. Cette formule ne s'applique plus au facteur $f_e$ actuel en raison de son comportement aux grandes valeurs de $s$. ReciPro utilise donc une quadrature numérique, vérifiée par comparaison au résultat analytique pour une somme de gaussiennes pures.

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

La SAED ordinaire (diffraction électronique en aire sélectionnée) est traitée comme une **diffraction en faisceau parallèle** avec une seule direction d'incidence. Contrairement au CBED, elle ne balaie pas de nombreux points $\mathbf K$ à l'intérieur d'une ouverture convergente. L'orientation actuelle du cristal et la tension d'accélération définissent un seul vecteur d'onde incident $\mathbf k_0$, et ReciPro évalue la position et l'intensité de chaque réflexion $\mathbf g$ pour cette condition.

Le calcul peut être organisé comme suit.

1. Utiliser l'orientation du cristal, la tension d'accélération, la longueur d'onde, la longueur de caméra et la géométrie du détecteur pour définir le vecteur d'onde incident dans le vide $\mathbf k_{vac}$ et le plan du détecteur.
2. Appliquer la correction de réfraction issue du potentiel interne moyen $U_0$ et obtenir le vecteur d'onde de référence du cristal $\mathbf k_0$.
3. Énumérer les vecteurs candidats du réseau réciproque $\mathbf g$ et évaluer leur distance à la sphère d'Ewald au moyen de grandeurs telles que $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ et l'erreur d'excitation $S_g$.
4. Calculer l'intensité de chaque réflexion à l'aide du mode d'intensité sélectionné.
5. Projeter la direction de $\mathbf k_0+\mathbf g$ sur le plan du détecteur et la tracer comme une tache de diffraction.

Le mode SAED de ReciPro propose principalement les modèles d'intensité suivants.

| Mode | Calcul | Usage typique |
|------|-------------|-------------|
| Erreur d'excitation seule | Estime l'intensité uniquement à partir de la proximité de la réflexion à la sphère d'Ewald. Les facteurs de structure ne sont pas utilisés. | Vérifications rapides des positions des taches et de la géométrie de l'axe de zone. |
| Cinématique + erreur d'excitation | Utilise $\lvert F_{\mathbf g}\rvert^2$ conjointement avec l'amortissement par l'erreur d'excitation. La diffusion multiple n'est pas incluse. | Échantillons minces, diffraction faible et vérification des règles d'extinction. |
| Théorie dynamique | Utilise le noyau d'ondes de Bloch de cette page pour obtenir $T_{\mathbf g}(t)$ et pose $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$. | Dépendance en épaisseur, diffusion multiple et réflexions fortes de la diffraction électronique. |

Les modes d'affichage des nœuds du réseau réciproque, tels que les sections de sphères pleines et les taches gaussiennes, contrôlent principalement le profil de tracé. Dans le mode de théorie dynamique, l'intensité physique de la réflexion est déterminée par la valeur d'onde de Bloch $|T_{\mathbf g}|^2$, et cette intensité est ensuite attribuée au profil d'affichage choisi.

La PED peut être vue comme l'intégration de ce calcul SAED en faisceau parallèle sur les directions de précession, tandis que le CBED peut être vu comme la disposition de nombreuses directions d'incidence à l'intérieur des disques de diffraction.

---

## Potentiel interne moyen et réfraction

Lorsque l'électron entre dans le cristal depuis le vide, le potentiel interne moyen $U_0$ modifie légèrement le vecteur d'onde de référence à l'intérieur du cristal. La composante parallèle à la surface est fixée par la condition aux limites, de sorte que le vecteur d'onde dans le vide $\mathbf k_{vac}$ et le vecteur d'onde de référence du cristal $\mathbf k_0$ peuvent s'écrire

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

où $x$ est la correction le long de la normale à la surface. Elle s'obtient à partir de

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Ce $\mathbf k_0$ réfracté est utilisé lors de l'évaluation de $P_g$, $Q_g$, des erreurs d'excitation et de la matrice de structure $\mathbf A$ sur la [page de présentation](index.md). Le potentiel d'absorption possède également une composante $\mathbf g=\mathbf 0$, $U'_0$, qui agit comme une atténuation moyenne commune pour les ondes se propageant à travers le cristal.

---

## Sélection des faisceaux

Le calcul par ondes de Bloch ne peut pas inclure une infinité de vecteurs du réseau réciproque ; ReciPro sélectionne donc un ensemble fini de faisceaux $\{\mathbf g\}$. La grandeur de classement est

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

et les faisceaux dont le $R_{\mathbf g}$ est plus petit sont inclus en premier. Cela privilégie les faisceaux dont les vecteurs du réseau réciproque sont courts et qui sont en même temps proches de la sphère d'Ewald.

Le classement s'applique à un ensemble limité de candidats : au plus environ $8N$ réflexions qui satisfont un critère de proximité à la sphère d'Ewald, recueillies à partir de l'origine vers l'extérieur. Les $N$ faisceaux comprennent le faisceau incident, et, par défaut, les faisceaux dont les scores sont égaux à la tolérance près au seuil de sélection sont retenus ensemble. Le nombre réel peut donc dépasser $N$. Augmenter $N$ relève la limite du nombre de candidats mais n'assouplit pas le critère de proximité ; comparer différents $N$ ne montre donc pas l'effet de ce critère. Décrire le même cristal avec une autre maille (par exemple une maille F en P1) change à la fois le critère et la recherche, et peut changer la base. STEM utilise une autre règle ; voir [9.2. Simulation STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Dans les calculs pratiques, il est important de vérifier dans quelle mesure l'intensité ou l'image change lorsque le nombre demandé d'ondes de Bloch est augmenté. Les conditions d'axe de zone fortes et les clichés CBED présentant des détails de lignes HOLZ peuvent nécessiter plusieurs centaines de faisceaux, tandis que les conditions hors axe de zone peuvent converger avec moins de faisceaux.

---

## Choix du solveur

Une fois l'ensemble fini de faisceaux choisi, ReciPro utilise principalement deux voies équivalentes pour obtenir les coefficients de transmission.

| Méthode | Caractéristique | Usage typique |
|--------|---------|-------------|
| Méthode des valeurs propres | Diagonalise la matrice de structure $\mathbf A$ et obtient les valeurs propres $\lambda^{(j)}$ et les vecteurs propres $C_{\mathbf g}^{(j)}$. La dépendance en épaisseur est ensuite évaluée via $e^{2\pi i\lambda^{(j)}t}$. | Séries en épaisseur, ainsi que calculs CBED et EBSD qui balaient de nombreuses profondeurs ou énergies |
| Méthode de l'exponentielle de matrice | Évalue directement la matrice de diffusion $\exp(2\pi i\mathbf A t)$ sans recourir explicitement à une décomposition propre. | Calculs STEM à épaisseur unique et calculs intégrés tranche par tranche |

Les deux méthodes résolvent la même équation de Bethe. Dans l'implémentation, le code choisit entre la méthode des valeurs propres, la méthode de l'exponentielle de matrice, les routines managées .NET et la bibliothèque native Eigen selon le nombre de faisceaux, le tableau d'épaisseurs et la disponibilité de la bibliothèque native.

---

## Vérifications de convergence

Pour les calculs dynamiques, vérifier que la base est suffisamment grande est aussi important que la formule elle-même. Un diagnostic utile est la variation relative lorsque le nombre de faisceaux passe de $N-\Delta N$ à $N$ :

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Pour le STEM, vérifiez cela conjointement avec le réglage de l'angle du détecteur. Pour le CBED, inspectez l'intérieur des disques et les lignes HOLZ. Pour l'EBSD, comparez en outre les largeurs des bandes de Kikuchi et le fond du master pattern. Cela relie la convergence numérique aux caractéristiques physiques visibles dans le résultat simulé.

---

## Voir aussi

- [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md)
- [7.1. Simulation SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulation CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulateur de diffraction](../../7-diffraction-simulator/index.md)
