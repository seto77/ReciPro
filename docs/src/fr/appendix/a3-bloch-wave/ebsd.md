# Calcul EBSD

L'EBSD (diffraction des électrons rétrodiffusés) utilise le même cœur Bethe / ondes de Bloch que le CBED et le STEM, mais le problème est posé différemment. Le CBED et le STEM sont des **problèmes de faisceau incident** : une onde électronique pénètre dans l'échantillon depuis l'extérieur et l'onde de sortie est calculée. L'EBSD est un **problème de direction de sortie** : les électrons qui ont subi une diffusion inélastique à l'intérieur de l'échantillon en ressortent sous forme d'électrons rétrodiffusés, et le calcul détermine quelle intensité émerge dans chaque direction externe.

ReciPro convertit ce problème de direction de sortie en un problème ordinaire de faisceau incident grâce au théorème de réciprocité. Il calcule d'abord un **master pattern** dans l'espace des directions, puis combine ce master pattern avec des poids Monte-Carlo de profondeur / énergie / direction et la géométrie du détecteur pour former le pattern du détecteur.

---

## Reformulation par le théorème de réciprocité

Si l'on calculait directement l'amplitude depuis un point source interne $\mathbf r_n$ vers une direction externe $\widehat{\mathbf s}$, un problème de diffusion distinct serait nécessaire pour chaque point source. Cela n'est pas réalisable.

Le théorème de réciprocité réécrit le problème comme suit : l'amplitude pour qu'un électron partant de $\mathbf r_n$ apparaisse dans la direction de champ lointain $\widehat{\mathbf s}$ est égale à l'amplitude, en $\mathbf r_n$, d'une onde réciproque incidente depuis la direction externe $-\widehat{\mathbf s}$. Cette onde réciproque est une solution usuelle du problème de Bethe par ondes de Bloch. En la notant $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, l'intensité EBSD de sources locales mutuellement incohérentes dans la direction $\widehat{\mathbf s}$ peut s'écrire

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

où $\sigma_n(E,z)$ est le poids de la diffusion inélastique au voisinage de la position atomique $\mathbf r_n$ vers le canal de rétrodiffusion à l'énergie $E$ et à la profondeur $z$. Les termes sources sont additionnés en tant qu'intensités, et non en tant que somme cohérente d'amplitudes, car on suppose que la diffusion inélastique détruit la relation de phase entre les différentes positions sources.

---

## Master pattern

Sur une grille de directions, le master pattern EBSD enregistre la contribution de la diffraction dynamique propre au cristal dans l'expression ci-dessus. Pour des sources locales de rétrodiffusion, l'intensité cumulée jusqu'à une longueur de trajet $t$ dans la direction de sortie s'écrit

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

où $u$ est la distance à la surface mesurée dans la direction de sortie. La source locale de rétrodiffusion à la position atomique $\mathbf r_n$ a pour poids

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

où $k_{vac}$ est le nombre d'onde de l'électron dans le vide, $\gamma_{\mathrm{rel}}$ le facteur de correction relativiste, $\Omega$ le volume de la maille et $\mathrm{occ}_n$ le taux d'occupation. Le facteur de diffusion d'absorption $f'_{n,\mathrm{back}}(\mathbf 0)$ est évalué en $\mathbf g=\mathbf h=\mathbf 0$ par intégration de la diffusion thermique diffuse (TDS) sur l'hémisphère arrière. Le poids $w_n$, en nm⁻¹, est distinct de la distribution en profondeur et en énergie obtenue par simulation Monte-Carlo.

Dans l'implémentation, l'onde de Bloch réciproque est évaluée à chaque position atomique :

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

Le code forme ensuite la matrice de paires d'ondes de Bloch

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

et l'intégrale d'épaisseur analytique

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

de sorte que le master pattern est évalué comme

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

Dans le cas limite dégénéré où le dénominateur est proche de zéro, $\mathcal F_{jj'}(t)\to t$.

---

## Échantillonnage de l'espace des directions

Le master pattern n'est pas l'image du détecteur elle-même ; c'est une distribution d'intensité dans l'espace des directions lié au cristal. ReciPro échantillonne cet espace des directions avec une projection équivalente Roşca–Lambert et stocke les hémisphères $+Z$ et $-Z$ comme des tableaux plans distincts. L'échantillonnage à aire égale réduit le biais de densité entre les pôles et l'équateur.

À ce stade, le master pattern dépend de la structure cristalline, de la tension d'accélération, de la longueur du trajet, de l'énergie, du modèle de source de rétrodiffusion et du modèle d'absorption. La géométrie du détecteur, telle que le centre de la figure et la position de l'écran, n'a pas encore été appliquée.

---

## Poids Monte-Carlo et pattern du détecteur

Pour obtenir sur le détecteur une figure EBSD comparable à celle de l'expérience, on pondère le master pattern par le nombre d'électrons rétrodiffusés pour chaque profondeur, énergie et direction de sortie. Notons le poids de transport pour l'intervalle de longueurs de trajet $(t_{j-1},t_j]$

$$W_j(E;\widehat{\mathbf s})$$

et $\widehat{\mathbf s}(\mathbf p)$ la direction, dans le repère du cristal, correspondant au pixel $\mathbf p$ du détecteur. Avant les corrections supplémentaires, le modèle de combinaison par défaut donne l'intensité suivante

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

sous forme de somme discrète sur les énergies et les intervalles de longueurs de trajet. En omettant les arguments de direction et d'énergie, la moyenne sur l'intervalle s'écrit

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

La simulation Monte-Carlo suit la diffusion élastique, la diffusion inélastique, les pertes d'énergie et la sortie des électrons par la surface de l'échantillon. Pour les électrons rétrodiffusés, elle établit les distributions de profondeur, d'énergie et de direction de sortie. La profondeur de la source peut être celle du dernier événement inélastique (par défaut), du dernier événement de transport ou du dernier événement de décohérence. En l'absence de l'événement choisi, le dernier événement de transport est retenu. Les trois modes utilisent l'énergie de sortie.

### Profondeur de la source et longueur de trajet

Par réciprocité, pour calculer le master pattern dans une direction $\widehat{\mathbf s}$, on considère une onde plane incidente se propageant suivant $-\widehat{\mathbf s}$. Pour chaque direction, on suppose la surface du cristal perpendiculaire à $\widehat{\mathbf s}$. L'épaisseur $t$ se mesure donc suivant la direction de sortie. La simulation Monte-Carlo donne la profondeur de la source $z$ suivant la normale à la surface inclinée de l'échantillon. Posons $\mu=\cos\chi$, où $\chi$ est l'angle entre la direction de sortie et la normale à la surface. Pour un électron issu d'une source à la profondeur $z$, la longueur du trajet jusqu'à la surface dans la direction de sortie vaut

$$t=\frac{z}{\mu}$$

dans cette géométrie. Pour chaque classe de directions de sortie et chaque énergie, ReciPro ajuste la distribution des profondeurs par une exponentielle $\propto e^{-z/\lambda_z(E)}$. Pour chaque pixel du détecteur, il utilise le $\mu$ du pixel pour en déduire la longueur caractéristique $\lambda_t=\lambda_z/\mu$ de la distribution des longueurs de trajet. Il normalise cette distribution sur la plage de profondeurs du tableau et l'intègre sur chaque intervalle d'épaisseur du master pattern. Dans la somme ci-dessus, $W_j$ combine le poids de cet intervalle de longueurs de trajet avec la distribution en énergie et en direction de sortie. Le poids de chaque pixel dépend à la fois de son $\mu$ et de $\widehat{\mathbf s}$. En sortie rasante ($\mu$ petit), un électron émis à la même profondeur parcourt une plus grande distance. Les tranches de plus grande épaisseur ont donc un poids relatif plus élevé.

Le tableau de profondeurs automatique s'arrête au 99,9e centile de la longueur de trajet $z/\mu$ des électrons qui atteignent le détecteur, arrondi par excès à deux chiffres significatifs, et compte 40 points plus rapprochés près de la surface.

---

## Modèles de source de rétrodiffusion et d'absorption

L'option **Source non locale** du simulateur EBSD remplace la source locale décrite ci-dessus par une source non locale. Pour chaque paire de faisceaux, ReciPro intègre la contribution de la TDS sur l'hémisphère arrière,

$$\pi/2\leq\theta\leq\pi$$

pour former la matrice $U'_{\mathrm{back}}$. Si $\boldsymbol\psi$ est le vecteur des amplitudes des faisceaux de l'onde réciproque, l'intensité par unité de longueur de trajet vaut $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. L'intégration de cette intensité le long du trajet donne le master pattern.

Lorsque l'option **Absorption non locale** du simulateur EBSD est activée, le potentiel absorbant n'est pas traité simplement comme $U'_{\mathbf g-\mathbf h}$, mais sous une forme non locale qui dépend de la direction et des paires de faisceaux. Cela peut améliorer la précision, mais nécessite aussi de reconstruire la matrice d'absorption pour les directions de la grille du master pattern, ce qui peut augmenter considérablement le temps de calcul.

---

## Paramètres pratiques

- **Nombre de faisceaux** : Un nombre de faisceaux trop faible fait perdre le détail des bandes de Kikuchi et la structure des bandes HOLZ. Les axes de zone de bas indices peuvent nécessiter plusieurs centaines de faisceaux.
- **Tableaux de profondeur et d'énergie** : S'ils sont plus grossiers que l'échelle de variation du poids Monte-Carlo $W_j(E;\widehat{\mathbf s})$, les largeurs de bande dépendant de l'énergie et la dépendance de la canalisation en profondeur sont moyennés.
- **Géométrie du détecteur** : Le centre du pattern, la distance à l'écran et l'inclinaison de l'échantillon déterminent l'application $\widehat{\mathbf s}(\mathbf p)$, de sorte que le pattern du détecteur peut changer même lorsque le master pattern reste inchangé.
- **Interprétation par réciprocité** : Le master pattern n'est pas l'image du détecteur. Il ne devient un pattern de détecteur qu'après la pondération Monte-Carlo et la projection sur le détecteur.
- **Source non locale** sélectionne le modèle non local si la case est cochée (par défaut) et le modèle local si elle est décochée. Les deux modèles tiennent compte de la rétrodiffusion par diffusion thermique diffuse.

## Voir aussi

- [Calcul dynamique (cœur commun)](calculation.md)
- [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md)
- [12. Simulation EBSD](../../12-ebsd-simulation.md)
