---
title: Utiliser ReciPro avec un assistant IA (MCP)
---

# Utiliser ReciPro avec un assistant IA (MCP) — Version préliminaire

[Enregistrez](#register) ReciPro auprès d’un **assistant IA** comme Claude ou ChatGPT. Vous pourrez alors lui demander simplement dans la conversation de rechercher des cristaux ou de calculer des clichés de diffraction et des images de microscopie électronique. Par exemple :

> Utilise ReciPro pour calculer en théorie dynamique les clichés SAED du quartz suivant [0001] à 200 kV, pour des épaisseurs de 10 à 200 nm par pas de 10 nm. Montre-moi le cliché à 200 nm et l’évolution des intensités en fonction de l’épaisseur.

![Cliché SAED du quartz suivant [0001] pour une épaisseur de 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensités diffractées par le quartz en fonction de l’épaisseur](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

L’assistant IA lance ReciPro en arrière-plan ; vous n’avez donc pas besoin de garder ReciPro ouvert. Le cristal et l’orientation d’une fenêtre de ReciPro ouverte ne sont pas repris. Précisez le cristal et les conditions dans la conversation.

!!! warning "Si vous travaillez sur des données inédites"
    Les calculs s’effectuent sur votre PC, mais vos messages et les réponses de ReciPro à l’assistant IA sont généralement envoyés dans le cloud. Par défaut, ReciPro ne transmet ni les coordonnées atomiques, ni les figures, ni les intensités de vos propres fichiers CIF. L’assistant peut toutefois y accéder en lisant directement vos fichiers ou par la sortie d’une macro que vous avez autorisée ([Utiliser vos propres cristaux](#own-crystals)).

!!! note "Qu’est-ce que le MCP ?"
    Le *Model Context Protocol* (MCP) est une norme ouverte qui permet aux assistants IA d’utiliser les fonctions d’autres logiciels. La prise en charge dans ReciPro est proposée en version préliminaire. Les fonctions et leur mode d’emploi peuvent évoluer.

---

## Assistants IA compatibles

Vous pouvez utiliser les applications ci-dessous si elles sont installées sur le même PC Windows que ReciPro.

| Nom dans ReciPro | Applications |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop et Claude Code (terminal et extension VS Code), enregistrés ensemble si les deux sont détectés. |
| **ChatGPT/Codex** | L’application de bureau ChatGPT et Codex (terminal et extension pour environnement de développement). Dans l’application de bureau ChatGPT, sélectionnez **Codex**, puis **This computer** sous **Work in**. Une conversation ordinaire ne permet pas toujours d’appeler ReciPro. |
| **Google Antigravity** | L’application Antigravity, son environnement de développement et sa version pour terminal. |

Les assistants IA dans un navigateur web ou sur un smartphone ne peuvent pas utiliser ReciPro. Pour les autres assistants capables de lancer un serveur MCP sur votre PC, vous pouvez [enregistrer ReciPro manuellement](#manual).

---

## Enregistrement depuis ReciPro {#register}

1. Dans ReciPro, ouvrez **Options → Intégration de l’IA (MCP)…**.
2. Quittez l’assistant IA que vous souhaitez utiliser.
3. Cliquez sur **Enregistrer** en face du nom de cet assistant. ReciPro met immédiatement à jour le fichier de configuration. Le champ **Modifications** indique quels fichiers et quelles lignes ont été modifiés. ReciPro crée une copie de sauvegarde de chaque fichier de configuration existant dans son dossier d’origine.
4. Relancez l’assistant IA.

![Fenêtre Intégration de l’IA](../../assets/mcp/setup-fr.png){ width="530" }

### Vérifier l’enregistrement

Essayez la demande ci-dessous. Si l’autorisation d’utiliser un outil vous est demandée, vérifiez que cet outil appartient bien à ReciPro et autorisez-le.

> Avec ReciPro, donne-moi la distance interréticulaire des plans (101) du quartz et le numéro AMCSD du cristal utilisé.

La distance interréticulaire est d’environ 3,34 Å et le numéro AMCSD est 0006362. L’assistant IA peut connaître les deux valeurs sans avoir consulté ReciPro. Si les appels d’outils apparaissent dans la conversation, vérifiez donc que `resolve_crystal` et `crystal_geometry` ont bien été exécutés.

??? info "Mise à jour, suppression et états affichés dans la fenêtre"

    - **Après une mise à jour de ReciPro** : si `ReciPro.exe` se trouve toujours au même endroit, un nouvel enregistrement est inutile. Si vous avez déplacé le dossier de la version portable (ZIP) ou l’avez extraite dans un autre dossier, quittez l’assistant IA, ouvrez cette fenêtre depuis la version de ReciPro à utiliser, cliquez sur **Mettre à jour**, puis relancez l’assistant.
    - **Pour supprimer l’enregistrement**, quittez l’assistant IA, puis cliquez sur **Supprimer**. Vos résultats, les cristaux importés et les autorisations accordées aux macros sont conservés.
    - **Paramètres introuvables**. Lancez une première fois l’assistant IA, puis rouvrez cette fenêtre.
    - **Partiellement enregistré** : ReciPro n’est enregistré qu’auprès de l’une des deux applications, Claude Desktop ou Claude Code (voir le champ **Modifications**).
    - **Nom déjà utilisé** : il existe une autre entrée nommée `recipro`. ReciPro ne l’écrase pas. Vérifiez les paramètres de l’assistant IA.
    - **Plusieurs fichiers de configuration** : ReciPro a trouvé plusieurs fichiers de configuration de Claude Desktop. [Enregistrez ReciPro manuellement](#manual) dans celui qui est réellement utilisé.
    - **Impossible à modifier sans risque** : vérifiez l’emplacement, le format et les droits d’accès du fichier de configuration. ReciPro laisse les paramètres intacts.

---

## Que peut-on demander à l’assistant ?

| Objectif | Exemple de demande |
|------|----------|
| Rechercher ou compter des cristaux | Trouve une structure de forstérite mesurée à température et pression ambiantes. / Combien de fiches de l’AMCSD contiennent des groupes CO₃ ? |
| Distances interréticulaires, angles et facteurs de structure | Quels sont les distances interréticulaires et les facteurs de structure en diffraction électronique de (111) et (220) du silicium, et quel angle forment les normales à ces plans ? |
| Indexer un cliché de diffraction expérimental | Sur un cliché de diffraction électronique du silicium, deux taches correspondent à des distances interréticulaires de 3,14 Å et 1,92 Å. Elles forment un angle de 90° au niveau de la tache du faisceau direct. Quels sont les axes de zone et les indices possibles ? |
| Incliner le porte-objet | Simule un cliché SAED du silicium [001]. Si les deux inclinaisons sont à 0° dans cette orientation, quelles inclinaisons du porte-objet à double inclinaison alignent [103] sur le faisceau ? |
| Pics de diffraction sur poudre | Dresse la liste des pics de diffraction des rayons X du quartz en poudre (Cu Kα1) pour 2θ compris entre 20 et 60°. |
| Tracer un stéréonet | Trace un stéréonet du silicium centré sur [001], avec les pôles des plans {111} et {110}. |
| Tracer une carte de Kikuchi | Trace une carte de Kikuchi autour de [110] du silicium à 200 kV et indique les axes de zone voisins. |
| Clichés de diffraction électronique (SAED, CBED) | Calcule le cliché CBED du silicium suivant [110] à 200 kV, pour un demi-angle de convergence de 3 mrad et une épaisseur de 100 nm. |
| Images STEM | Calcule les images HAADF et BF du silicium suivant [110] à 200 kV, pour un demi-angle de convergence de 25 mrad et des épaisseurs de 10 à 40 nm par pas de 10 nm. |
| Images HRTEM | Montre-moi les images HRTEM du silicium suivant [110] à 200 kV, pour une épaisseur de 20 nm et des défocalisations de −80 à −40 nm par pas de 10 nm. |
| Figures EBSD | Calcule la figure EBSD du silicium à 20 kV pour un échantillon incliné de 70° vers le détecteur, avec (001) comme plan de surface et [100] dirigé vers le bas de la pente. |
| Orientation à partir d’une figure EBSD mesurée | Détermine l’orientation du silicium dans la figure EBSD C:\Users\me\Desktop\si.tif. 20 kV, échantillon incliné de 70°, 0,05 mm par pixel, centre de la figure à 50 % de la gauche et à 30 % du haut, distance au détecteur de 15 mm. ([Détails](#ebsd-image)) |
| Pénétration des électrons en MEB | Jusqu’à quelle profondeur les électrons pénètrent-ils dans le quartz à 15 kV en incidence normale ? |
| Poursuivre dans les fenêtres de ReciPro | Ouvre le simulateur STEM de ReciPro avec les réglages utilisés pour cette image STEM. |

Vous pouvez également utiliser [vos propres fichiers CIF](#own-crystals) et [vos propres macros](#own-macros).

### Conditions de calcul

- Précisez dès le départ les conditions importantes (tension d’accélération, épaisseur, demi-angle de convergence, etc.). Les autres prennent les valeurs par défaut de ReciPro ou des valeurs choisies par l’assistant IA.
- ReciPro renvoie aussi les réglages utilisés et des **notes** sur les valeurs par défaut et les limites. S’ils manquent dans la conversation, demandez « Montre-moi les réglages et les notes de ce calcul. »
- Vous disposez des cristaux de référence (quartz et silicium), d’environ 22 000 fiches de la base de structures cristallines **AMCSD** fournie et de vos propres fichiers CIF. Pour obtenir une structure précise, indiquez son numéro AMCSD, son groupe d’espace, la température ou la pression.

??? info "Choix de la fiche et paramètres de déplacement"

    - Les fiches d’une même phase sont classées selon l’origine de la structure (mesure ou modélisation), la proximité de la température et de la pression avec les valeurs demandées (conditions ambiantes par défaut) et la présence de paramètres de déplacement. Les valeurs manquantes sont remplacées par 298 K et 0 GPa. Jusqu’à cinq candidats sont proposés par défaut. Un cristal de référence demandé par son nom est prioritaire.
    - « Quartz » désigne le quartz droit (AMCSD 0006362). Pour l’autre forme, demandez du « quartz gauche ». Le silicium de référence associe la structure de la fiche AMCSD 0012843 au paramètre de déplacement isotrope B = 0,4691 Å² à 293 K de Flensburg et Stewart (1999). Si vous demandez directement la fiche AMCSD 0012843, cette valeur de B n’est pas ajoutée.
    - Les sites sans paramètre de déplacement sont calculés avec B = 0 (0,5 Å² en EBSD), et une note le signale. Si aucun site occupé n’a de paramètre de déplacement positif, le calcul d’images STEM est impossible pour les détecteurs dont le demi-angle intérieur est supérieur ou égal au demi-angle de convergence, comme en HAADF. Pour un demi-angle intérieur plus petit, ReciPro calcule une image du réseau statique sans diffusion thermique diffuse.

### Calculs longs

Selon les conditions, les calculs STEM, CBED et EBSD peuvent prendre plusieurs minutes, voire davantage. Si le résultat ne s’affiche pas, demandez « Attends la fin de ce calcul et montre-moi les résultats et les notes. » Le calcul se poursuit même si vous fermez la conversation, et vous pouvez demander plus tard « Dresse la liste des calculs effectués aujourd’hui par ReciPro » ou « Annule ce calcul ». Le `job_id` reçu au départ permet aussi de retrouver les résultats. Un redémarrage du PC interrompt les calculs en cours.

### Exploitation quantitative {#quantitative}

- Les niveaux de gris et la taille des taches sont adaptés pour faciliter la lecture des figures. Pour comparer les intensités, utilisez les valeurs numériques (fichiers CSV et tableaux NumPy) du [dossier de résultats](#files).
- Faites varier un seul réglage à la fois et vérifiez que les variations des intensités étudiées sont assez faibles pour votre application. En STEM, gardez la même méthode et faites varier des réglages comme la résolution angulaire (voir [Précision et limites du calcul STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Vérifiez que la structure cristalline et les paramètres de déplacement conviennent à votre échantillon.

??? info "Définition des intensités"

    | Calcul | Intensité |
    |------|------|
    | SAED (dynamique) | Intensité \|ψ~g~\|² de chaque onde diffractée à la surface de sortie pour une onde incidente d’amplitude 1. Les intensités ne sont pas renormalisées à chaque épaisseur. |
    | SAED (cinématique) | Carré du module du facteur de structure en diffraction électronique, \|F~g~\|², et intensité relative à la réflexion la plus intense sur toute la plage de calcul. Sans pondération par l’erreur d’excitation ni par l’épaisseur. |
    | CBED | Intensité diffractée pour chaque direction d’incidence, pour une onde incidente d’amplitude 1. Dans la figure, les disques qui se recouvrent sont additionnés (les interférences ne sont pas calculées). |
    | STEM | Fraction calculée des électrons incidents qui atteignent le détecteur (somme de la diffusion élastique et de la diffusion thermique diffuse). Les parts élastique et thermique diffuse sont aussi renvoyées séparément. |
    | HRTEM | Intensité rapportée à l’intensité incidente sans échantillon ni diaphragme objectif. |
    | EBSD | Unités arbitraires. |

---

## Utiliser vos propres cristaux (CIF) {#own-crystals}

Indiquez le chemin complet d’un fichier CIF sur votre PC (dans l’Explorateur de fichiers, faites un clic droit sur le fichier et choisissez **Copier en tant que chemin d’accès**). Pour des données inédites, évitez de joindre le fichier CIF à la conversation. Demandez à l’assistant d’utiliser l’outil `import_input` de ReciPro sans lire lui-même le contenu du fichier.

> Utilise ReciPro pour lire C:\Users\me\Desktop\sample.cif et calculer le cliché SAED suivant [110] à 200 kV pour une épaisseur de 50 nm.

Avec le réglage par défaut, l’assistant reçoit notamment la formule chimique, le groupe d’espace et les paramètres de maille, mais **ni les coordonnées atomiques, ni les figures, ni les intensités**. Pour voir les figures enregistrées, ouvrez vous-même le [dossier de résultats](#files). En SAED, CBED, STEM et HRTEM, vous pouvez aussi demander « Ouvre le résultat dans ReciPro » pour transférer tout ou partie des réglages au simulateur et refaire le calcul.

ReciPro conserve une copie de la structure sur votre PC pour vos prochaines conversations. Vous pouvez demander « Liste les cristaux importés » ou « Supprime la copie de ce cristal ». La suppression laisse intacts le fichier CIF d’origine et les dossiers de résultats (qui peuvent contenir le chemin du fichier d’origine et `show_*.cif`). Pour ouvrir avec `show_result` un calcul antérieur portant sur ce cristal, réimportez le même bloc de données du même fichier CIF.

??? info "Fichiers CIF acceptés"

    - ReciPro ne peut lire ni les fichiers sur un réseau ni ceux de plus de 8 Mio.
    - Si plusieurs blocs contiennent à la fois les paramètres de maille et les sites atomiques, précisez le numéro du bloc (`block_index`, 1–1000). Comptez à partir du premier bloc du fichier, y compris les blocs sans structure.
    - Le fichier doit contenir un symbole de groupe d’espace reconnu ou la liste complète des opérations de symétrie. Le numéro du groupe d’espace seul ne suffit pas.
    - ReciPro signale tout ajustement des paramètres de maille imposé par le groupe d’espace et toute moyenne des paramètres de déplacement anisotropes imposée par la symétrie du site.
    - Le calcul utilise les facteurs de diffusion des atomes neutres pour tous les atomes, y compris les ions tels que Fe³⁺.

### Choisir les informations transmises à l’assistant IA

Pour afficher les figures dans la conversation ou limiter les informations transmises, créez un fichier de configuration.

| Réglage | Informations que l’assistant IA reçoit sur vos cristaux |
|------|--------------|
| `by_origin` (par défaut) | Formule chimique, groupe d’espace, paramètres de maille, nombre de sites atomiques, types de paramètres de déplacement et nombre de sites sans valeur, certains réglages du calcul et grandeurs géométriques (distances interréticulaires, angles, positions des pics de diffraction sur poudre, etc.). Les calculs de trajectoires électroniques renvoient aussi des propriétés du matériau comme la masse volumique et le numéro atomique moyen, ainsi que des statistiques de simulation. Les coordonnées atomiques, facteurs de structure, figures et intensités sont exclus. |
| `strict` | Identifiant du cristal, dates et heures d’importation, nombre de sites atomiques, présence de paramètres de déplacement, identifiant et type du calcul, heure de soumission, état, temps écoulé, codes d’erreur et notes. Si une note risque de révéler la structure, seule son existence est signalée. Les outils de calcul des distances interréticulaires, d’indexation, de diffraction sur poudre, de tracé du stéréonet et de calcul des trajectoires électroniques, entre autres, sont indisponibles pour vos cristaux. |
| `all` | Chaque outil peut renvoyer sa réponse complète, y compris, le cas échéant, les coordonnées atomiques, les facteurs de structure, les figures, les intensités et le chemin du fichier CIF d’origine. Pour les tableaux NumPy et `manifest.json`, `job_result` ne fournit que les chemins des fichiers. |

!!! warning "Le réglage `all` s’applique aussi aux anciens résultats"
    Le réglage vaut pour tous les assistants IA et toutes les conversations du même utilisateur Windows, y compris les cristaux déjà importés et les résultats antérieurs. Les résultats des cristaux de référence et des fiches AMCSD fournies restent accessibles même avec `strict`, sauf les [orientations tirées de figures EBSD mesurées](#ebsd-image). Revenir au réglage précédent n’annule pas les envois déjà effectués.

??? info "Créer le fichier de configuration"

    Créez le fichier ci-dessous avec un éditeur de texte tel que le Bloc-notes (vérifiez que son nom ne se termine pas par `.txt`). S’il existe déjà, modifiez uniquement la valeur de `return_policy`. Choisissez l’une des trois valeurs du tableau ci-dessus (l’exemple utilise `strict`, qui transmet le moins d’informations). La modification prend effet au prochain appel d’un outil ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro utilise `by_origin` si le fichier est absent ou ne contient que `{}`. Si le fichier est illisible, si la clé `return_policy` est mal orthographiée ou si sa valeur est invalide, ReciPro utilise `strict` par précaution.

Ce réglage ne porte que sur les réponses de ReciPro. Un assistant IA capable d’ouvrir des fichiers sur votre PC peut aussi lire directement le fichier CIF et les résultats. Les chemins de fichiers saisis dans la conversation sont transmis tels quels. Vérifiez qu’ils ne contiennent aucun nom d’utilisateur ou d’échantillon à garder confidentiel.

---

## Orientation à partir d’une figure EBSD mesurée {#ebsd-image}

ReciPro compare une figure EBSD mesurée à des figures calculées et recherche l’orientation cristalline qui s’ajuste le mieux. Indiquez le chemin complet de l’image et les conditions de mesure :

- phase cristalline, tension d’accélération et inclinaison de l’échantillon
- taille d’un pixel sur le détecteur (largeur du détecteur ÷ largeur de l’image)
- centre de la figure (depuis les bords gauche et supérieur de l’image) et distance entre l’échantillon et le détecteur. Les logiciels EBSD définissent ces valeurs de différentes façons ; précisez donc aussi le nom du logiciel
- inclinaison du détecteur, si l’écran n’est pas vertical (mesurée depuis l’horizontale : 90° = vertical, moins de 90° si l’écran est tourné légèrement vers le haut)
- inversion gauche-droite éventuelle de l’image par rapport à la vue depuis le détecteur vers l’échantillon

Utilisez une image en niveaux de gris d’un seul grain, au format TIFF (8, 16 ou 32 bits), PNG, BMP ou JPEG (8 bits), de 64 à 2048 pixels par côté et de 32 Mo au plus. Il n’est pas nécessaire de retirer le fond. La position du détecteur est affinée en même temps que l’orientation, de 4 mm au plus latéralement et en distance et de 13 mm au plus verticalement.

| Résultat | Signification |
|------|----------|
| `found` | Une orientation s’ajuste nettement mieux que les autres. |
| `ambiguous` | L’orientation n’est pas établie. Une autre s’ajuste presque aussi bien (comparez `comparison.png`, `comparison_2.png`, etc.), la position du détecteur a atteint la limite de son domaine (vérifiez le centre de la figure, la distance et la taille du pixel) ou l’ajustement n’est pas assez net, par exemple à cause du bruit, d’un nombre de bandes insuffisant ou d’une phase incorrecte (utilisez une plus grande partie de l’image, comparez avec d’autres phases possibles, ou vérifiez dans `indexed.png` que les axes de zone tombent sur les croisements des bandes). |
| `not_found` | Aucune orientation ne s’ajuste nettement. Vérifiez la phase, les conditions et la qualité de l’image. Si seule une petite partie de l’image est utilisée, agrandissez-la. |

!!! warning "Des conditions erronées peuvent aussi donner `found`"
    Une seule figure ne permet pas toujours de déceler une phase incorrecte (surtout de structure voisine), une inclinaison erronée ou une inversion gauche-droite de l’image. Vérifiez ces informations séparément. Si vous n’êtes pas sûr de la phase, demandez l’orientation avec chaque phase possible sur la même image et comparez les écarts (RMSE) : le plus faible correspond normalement à la bonne phase, même si la différence peut être minime.

Par défaut, l’assistant IA ne reçoit que le résultat du tableau ci-dessus, la meilleure orientation avec son écart (RMSE) et la position du détecteur, la taille de l’image en pixels et le nombre de pixels utilisés, ainsi que les réglages et les notes du calcul ; avec `strict`, il ne reçoit même pas ces données. Cela vaut aussi pour les cristaux de référence et les fiches AMCSD, car l’image vous appartient. Pour comparer les images, ouvrez `comparison.png` et `indexed.png` dans le [dossier de résultats](#files). Ce dossier conserve aussi les valeurs des pixels de votre image.

---

## Fichiers de résultats {#files}

Les résultats des calculs SAED, CBED, STEM, HRTEM et EBSD et des macros sont enregistrés dans des sous-dossiers portant le `job_id`, sous le dossier ci-dessous (collez le chemin dans la barre d’adresse de l’Explorateur de fichiers). Vous pouvez aussi demander « Où se trouve le dossier de résultats ? »

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

Les stéréonets, les cartes de Kikuchi et les tracés de trajectoires électroniques ne sont pas enregistrés dans des fichiers. Avec `by_origin`, ils n’apparaissent pas non plus dans la conversation pour vos propres fichiers CIF. Utilisez alors le simulateur correspondant dans ReciPro.

??? info "Contenu du dossier"

    | Fichier | Contenu |
    |----------|------|
    | `pattern.png` | Cliché SAED ou CBED. Pour une série d’épaisseurs, le cliché correspond à la dernière épaisseur. |
    | `thickness_curves.png` | En SAED dynamique, intensité en fonction de l’épaisseur, pour plusieurs épaisseurs. Jusqu’à cinq groupes de courbes, classés par intensité maximale sur la série. Une même courbe représente les réflexions dont les intensités évoluent presque à l’identique. La légende en indique le nombre (par exemple ×6). |
    | `reflections.csv` | En SAED, indices, distance interréticulaire (nm), position dans l’espace réciproque (nm⁻¹) et intensité des réflexions (à chaque épaisseur en théorie dynamique). |
    | `bright_field.png` | En CBED, disque transmis (000, champ clair) à chaque épaisseur. |
    | `disks.csv`, `disks.npy` | En CBED, tableau des intensités moyenne et maximale de chaque disque et intensités de tous les pixels des disques (tableau NumPy [épaisseur, disque, ligne, colonne]). Pour sélectionner un disque, utilisez `disk_index` dans le CSV (numérotation à partir de 0). Les pixels extérieurs au disque valent `NaN`. |
    | `haadf.png` (`bf.png`, `abf.png` ou `laadf.png` selon le détecteur ; `stem.png` par exemple pour des angles de détection personnalisés) | En STEM, images pour chaque épaisseur et chaque défocalisation, avec une échelle de gris commune à toute la figure. |
    | `components.png` | En STEM, images du signal total, de la diffusion élastique et de la diffusion thermique diffuse (TDS) à la dernière épaisseur et à la défocalisation la plus proche de 0. Les échelles de gris sont indépendantes. |
    | `haadf.npy` (nom selon le détecteur), `series.csv` | En STEM, valeurs numériques des images (tableau NumPy [épaisseur, défocalisation, composante, ligne, colonne], avec dans l’ordre le signal total, la composante élastique et la TDS) et statistiques des images, dont la moyenne, le minimum et le maximum. `rms_contrast` est l’écart type de l’intensité totale divisé par sa moyenne. `tds_fraction` est l’intensité moyenne de la TDS divisée par l’intensité totale moyenne. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | En HRTEM, images avec des échelles de gris indépendantes (si l’épaisseur et la défocalisation varient toutes deux, les lignes correspondent aux épaisseurs et les colonnes aux défocalisations ; sinon, de gauche à droite puis de haut en bas), valeurs numériques des images (tableau NumPy [épaisseur, défocalisation, ligne, colonne]), et moyenne, minimum, maximum et contraste (max − min)/(max + min) de chaque image. |
    | `pattern.png`, `pattern_flattened.png` (pour plusieurs orientations, `pattern_1.png`, `pattern_1_flattened.png`, etc., ainsi que `overview.png` et `overview_flattened.png`. Seules les vues d’ensemble sont renvoyées par défaut ; demandez chaque figure par son numéro d’orientation.) | En EBSD, figure calculée et figure après correction du fond. |
    | `patterns.npy`, `zone_axes.csv` | En EBSD, intensités avant correction du fond (tableau NumPy [orientation, ligne, colonne]) et positions des axes de zone dans chaque figure. |
    | `comparison.png`, `indexed.png` (`comparison_2.png`, etc. pour les autres candidats) | Pour l’orientation à partir d’une figure EBSD, images mesurée et ajustée côte à côte, et image mesurée avec les axes de zone. |
    | `candidates.csv`, `measured.npy`, `fitted.npy`, `mask.npy` | Pour l’orientation à partir d’une figure EBSD, tableau des candidats, image mesurée, images ajustées (tableau NumPy [candidat, ligne, colonne]) et pixels utilisés (1). |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro exécutée, arguments, sortie de `print()`, messages d’erreur et fichiers enregistrés par la macro. |
    | `show_*.cif`, `show_*.mcr` | Cristal et macro utilisés pour ouvrir le résultat dans ReciPro. |
    | `manifest.json` | Compte rendu du calcul avec la version de ReciPro, les conditions demandées et utilisées, la définition des grandeurs telles que l’intensité et les empreintes des fichiers. |
    | `error.json` | Erreur en cas d’échec du calcul. |

---

## Dépannage

| Problème | Points à vérifier |
|------|----------|
| L’assistant IA n’utilise pas ReciPro | Écrivez « Utilise ReciPro » dans votre demande. Si cela ne suffit pas, vérifiez que la [fenêtre d’intégration de l’IA](#register) indique **Enregistré**, puis redémarrez l’assistant. |
| ReciPro est enregistré mais aucun calcul ne fonctionne | Si `ReciPro.exe` a été déplacé, quittez l’assistant IA et cliquez sur **Mettre à jour**. |
| Aucune fenêtre de ReciPro ne s’ouvre | C’est normal : les calculs se déroulent en arrière-plan. En SAED, CBED, STEM et HRTEM, demandez « Ouvre le résultat dans ReciPro » pour ouvrir le simulateur. |
| Les figures de mon propre cristal n’apparaissent pas dans la conversation | Par défaut, ReciPro ne transmet pas ces figures à l’assistant IA ([Utiliser vos propres cristaux](#own-crystals)). |
| Le calcul des images HAADF-STEM est impossible | Au moins un site occupé doit avoir un paramètre de déplacement positif. Recherchez une autre fiche adaptée à vos conditions, ou ajoutez des valeurs documentées au fichier CIF et réimportez-le. |
| Un calcul ne démarre pas | Il attend peut-être (`queued`) la fin d’un autre calcul du même groupe ([Liste des outils](#tools)). Vous pouvez demander « Liste les calculs en attente » et « Annule ce calcul ». |
| La première recherche est lente ou échoue | Si la version portable se trouve dans OneDrive (sur le Bureau, par exemple), faites un clic droit sur son dossier et choisissez **Toujours conserver sur cet appareil**. |
| Le bouton **Enregistrer** est indisponible (version portable) | Extrayez l’intégralité du ZIP dans un dossier permanent et lancez ReciPro depuis ce dossier. |
| La mise à jour de ReciPro échoue (fichier en cours d’utilisation) | Attendez la fin des calculs, quittez l’assistant IA, puis lancez la mise à jour. |
| La cause reste incertaine | Consultez `error.json` dans le dossier de résultats, s’il existe, et le journal MCP de l’assistant IA. |

---

## Autoriser l’assistant IA à exécuter vos macros {#own-macros}

L’assistant IA peut aussi exécuter les macros que vous avez enregistrées dans l’[éditeur de macros](index.md). Une macro ne peut pas être exécutée tant que vous ne l’avez pas autorisée.

!!! warning "Avant d’autoriser une macro"
    - Une macro s’exécute avec vos droits et peut lire, modifier et supprimer des fichiers. N’autorisez que les macros dont vous comprenez le fonctionnement et qui restent sûres quels que soient les arguments fournis par l’assistant IA.
    - Même avec `strict`, l’assistant peut obtenir les noms et descriptions des macros autorisées ainsi que les noms, types, valeurs par défaut et descriptions de leurs arguments. Une macro qui déclare `# mcp-return: output` transmet aussi la sortie de `print()` avec `by_origin` ou `all`, y compris des informations sur vos propres cristaux. Veillez à n’y faire figurer aucune information confidentielle.

1. Dans ReciPro, ouvrez l’éditeur de macros par **Macro → Éditeur**. Comme dans l’exemple ci-dessous, indiquez en tête de la macro sa description et, au besoin, ses arguments. Saisissez un nom unique de 200 caractères au maximum et cliquez sur **Add** (ou **Replace** pour modifier une macro déjà présente dans la liste).
2. Ouvrez **Options → Intégration de l’IA (MCP)…** et cliquez sur **Macros…**.
3. Sélectionnez une macro dans la liste, lisez son contenu et cochez-la. Cochez ensuite **Autoriser l’IA à exécuter les macros cochées ci-dessous**. Il est inutile de relancer l’assistant IA.

Chaque autorisation vaut pour tous les assistants IA auprès desquels vous avez enregistré ReciPro. Si vous modifiez le nom ou le contenu d’une macro, autorisez-la de nouveau. Pour révoquer une autorisation, décochez la case correspondante (une macro en cours continue ; demandez séparément à l’assistant de l’annuler).

??? example "Rechercher dans la liste les cristaux présentant une distance interréticulaire donnée"

    Pour chaque cristal, la macro recherche le plan (indices compris entre −3 et 3) dont la distance interréticulaire est la plus proche de la valeur demandée. Elle ignore les réflexions interdites par le groupe d’espace et ne calcule pas les intensités. **Avec `by_origin` ou `all`, l’assistant reçoit les noms des cristaux, les indices des plans et les écarts par rapport à la distance demandée.**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    Une fois la macro autorisée, vous pouvez poser cette question.

    > Avec ma macro ReciPro, trouve dans ma liste les cristaux dont au moins une famille de plans a une distance interréticulaire de 2,355 ± 0,005 Å.

??? info "Lignes à placer en tête de la macro"

    Placez les lignes qui commencent par `# mcp` avant toute autre instruction.

    | Ligne | Rôle |
    |----|------|
    | `# mcp: description` | Décrit la fonction de la macro (obligatoire). D’autres lignes `# mcp:` poursuivent la description. |
    | `# mcp-arg: name type default description` | Une ligne par argument. Dans la macro, lisez sa valeur avec `mcp_args["name"]`. Le nom comporte au plus 40 caractères (lettres ASCII, chiffres ou traits de soulignement) et ne commence pas par un chiffre. Jusqu’à 32 arguments. La description est facultative. |
    | `# mcp-return: output` | Autorise l’assistant à recevoir la sortie de `print()`. En l’absence de cette ligne ou avec `strict`, l’assistant sait seulement l’état du calcul et si la macro a réussi. |

    Types d’arguments, avec un exemple de valeur par défaut : `number` `3.34`, `integer` `5`, `boolean` `true`, `string` (texte) `"Quartz"`

??? info "Exécution des macros et informations transmises"

    - **Liste des cristaux et réglages**. La macro s’exécute dans une nouvelle instance de ReciPro avec la liste des cristaux et les réglages de la dernière fermeture du logiciel. Les modifications que la macro y apporte ne sont pas enregistrées.
    - **Essai de la macro** : vous pouvez d’abord l’exécuter dans l’éditeur de macros (les arguments prennent leur valeur par défaut et la sortie de `print()` ne s’affiche pas).
    - **Volume de la sortie** : jusqu’à 1 000 000 de caractères à partir du début de la sortie de `print()` sont enregistrés sur votre PC. Si une macro qui déclare `# mcp-return: output` réussit, au plus les 20 000 premiers caractères sont transmis à l’assistant IA. Leur transmission dépend, y compris pour les exécutions antérieures, de l’autorisation de la macro et de la valeur de `return_policy` au moment de la récupération du résultat.
    - **Erreurs** : les messages d’erreur sont enregistrés sur votre PC et ne sont pas transmis à l’assistant IA.
    - **Enregistrement de fichiers**. Sans chemin complet, les fichiers sont enregistrés dans `work`, dans le dossier de résultats. Indiquez toujours un nom de fichier, comme dans `ReciPro.File.SaveText(text, "result.txt")`. Si une boîte de sélection de fichier s’ouvre, la macro attend indéfiniment une réponse.
    - **Durée maximale** : la macro est arrêtée 10 minutes (par défaut) après le démarrage du processus ReciPro qui l’exécute. À la soumission du calcul, l’assistant peut fixer `timeout_minutes` entre 0,1 et 60, mais ne peut pas prolonger ce délai en cours d’exécution. Une macro interrompue peut déjà avoir modifié des fichiers.
    - **Après révocation d’une autorisation**, le nom des macros déjà exécutées reste dans l’historique des calculs.

---

## Enregistrement manuel {#manual}

En général, il suffit d’[enregistrer ReciPro depuis l’application](#register). Pour utiliser un autre assistant IA ou gérer vous-même les paramètres, indiquez les valeurs suivantes.

| Paramètre | Valeur |
|------|----------|
| Transport | stdio |
| Commande | Chemin complet de `ReciPro.exe`. Pour la version installée, `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`. Pour la version portable, `ReciPro.exe` dans le dossier d’extraction. |
| Argument | `--mcp` |

??? info "Exemples par assistant IA"

    **Claude Code** (dans PowerShell, avec la version pour terminal)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex et l’application de bureau ChatGPT** (dans PowerShell, avec la version pour terminal de Codex)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop et Google Antigravity** (modification du fichier de configuration)

    Pour Claude Desktop, ouvrez `claude_desktop_config.json` avec **Settings → Developer → Edit Config**. Pour Antigravity, modifiez `%USERPROFILE%\.gemini\config\mcp_config.json`. L’exemple ci-dessous correspond à un nouveau fichier. Si votre fichier contient déjà `mcpServers`, ajoutez-y l’entrée `recipro`. Remplacez `<you>` par votre nom d’utilisateur. En JSON, écrivez deux fois le caractère `\`.

    ```json
    {
      "mcpServers": {
        "recipro": {
          "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
          "args": ["--mcp"]
        }
      }
    }
    ```

    Enregistrez le fichier et relancez l’assistant IA.

---

## Liste des outils {#tools}

Les outils de ReciPro utilisés par l’assistant IA, avec leurs valeurs par défaut et leurs plages. Vous n’avez généralement pas besoin de connaître leur nom.

??? info "Recherche de cristaux, analyse et tracé"

    | Outil | Fonction |
    |------|----------|
    | `resolve_crystal` | Recherche un cristal par nom, formule chimique ou numéro AMCSD (par exemple "amcsd:0000501") et renvoie le `crystal_id` utilisé par les autres outils. Les noms japonais sont reconnus pour certains cristaux, dont le quartz et le silicium. Si plusieurs phases ont la même formule (par exemple SiO₂), l’outil propose des candidats pour chaque phase. |
    | `search_crystals` | Filtre les fiches AMCSD par nom du minéral, éléments, groupe d’espace, paramètres de maille, masse volumique, température et pression, référence bibliographique, distances interréticulaires et structure déterminée à partir des coordonnées atomiques (groupes comme CO₃ ou tétraèdres SiO₄, classe de silicates), et renvoie le nombre de résultats et une liste. La liste compte 50 fiches par défaut, 500 au maximum (`limit` à 0 pour le nombre seulement). |
    | `import_input` | Lit un fichier CIF sur votre PC et renvoie un `crystal_id`. `list_imported_crystals` donne la liste des cristaux importés. |
    | `forget_imported_crystal` | Supprime la copie importée et les fichiers écrits par `crystal_structure`, sauf les fichiers modifiés ou en cours d’utilisation. |
    | `crystal_structure` | Renvoie la maille, le groupe d’espace et les sites atomiques (coordonnées, taux d’occupation, lettre de Wyckoff, symétrie du site et paramètres de déplacement), et enregistre `structure.cif` et `atoms.csv` sous `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. |
    | `crystal_geometry` | Distance interréticulaire, angle de Bragg, règle d’extinction, plans équivalents et facteurs de structure (électrons et rayons X) des plans (hkl), période et directions équivalentes des directions [uvw], angles entre plans et directions, et axes de zone. |
    | `index_spot_pattern` | Propose des axes de zone et des indices pour les cristaux indiqués (huit au maximum), à partir des distances interréticulaires (Å) de deux taches d’une même zone de Laue d’ordre zéro et de l’angle (en degrés) qu’elles forment au niveau de la tache du faisceau direct. Plusieurs cristaux sont classés selon leur accord avec les mesures. |
    | `holder_tilt` | Donne les réglages Inclinaison X et Inclinaison Y qui alignent l’axe de zone visé sur le faisceau avec un porte-objet à double inclinaison. Indiquez l’orientation actuelle à partir d’un cliché calculé ou donnez les directions de deux taches d’indices connus (0° vers la droite de l’écran, sens antihoraire) et les inclinaisons actuelles. Le calcul est le même que dans la [simulation du porte-objet MET](../7-diffraction-simulator/index.md). Les candidats incluent les axes équivalents au sens de Laue et la direction opposée (réglez `include_equivalent` sur `false` pour la direction indiquée seulement). `tilt_x_direction_deg` est la direction du déplacement du faisceau sur le cristal lorsque la valeur d’Inclinaison X augmente, à 90° de l’axe de rotation. Avant d’utiliser le résultat, vérifiez les plages et les sens d’inclinaison de votre porte-objet ainsi que les éventuelles rotations ou inversions du cliché. |
    | `powder_pattern` | Positions, distances interréticulaires, intensités relatives et multiplicités des pics de diffraction sur poudre (rayons X, neutrons ou électrons). Les intensités sont cinématiques. Pour les rayons X, elles incluent le facteur de Lorentz-polarisation et, par défaut, la dispersion anomale (si elle ne peut pas être calculée, elle est omise et une note le signale). |
    | `stereonet` | Trace un stéréonet des pôles de plans et des directions (canevas de Wulff à angles égaux ou de Schmidt à aires égales). Vous pouvez préciser le centre et la direction verticale ascendante et ajouter les plans équivalents et les cercles de zone. |
    | `kikuchi_map` | Trace les bandes de Kikuchi autour d’un axe de zone et indique la position des axes voisins. La teinte plus ou moins sombre des lignes dépend des facteurs de structure, et non du contraste réel des bandes. Une fois ajustée au cliché expérimental, l’orientation peut être transmise à `holder_tilt`. |
    | `electron_trajectory` | Simule les trajectoires électroniques dans un échantillon au MEB (méthode de Monte-Carlo, 5–30 kV). Renvoie les 50e, 90e et 95e centiles des distributions de la profondeur maximale de pénétration, de la profondeur et de l’étalement latéral des pertes d’énergie et de la profondeur atteinte par les électrons rétrodiffusés, ainsi que le coefficient de rétrodiffusion et un tracé des trajectoires. L’échantillon est supposé plan, homogène et épais, sans canalisation. Le suivi s’arrête à 2 keV, et l’énergie résiduelle est exclue des distributions de pertes d’énergie. La profondeur maximale atteinte par les électrons rétrodiffusés diffère de la profondeur d’information en EBSD. Les valeurs varient légèrement d’une exécution à l’autre. |

??? info "Calculs en arrière-plan"

    Indiquez l’épaisseur et la défocalisation (nm ; une défocalisation négative correspond à une sous-focalisation) sous forme d’une valeur unique ou d’un début, d’une fin et d’un pas positif. Les deux bornes sont incluses et leur différence doit être un multiple entier du pas. Les images STEM et HRTEM sont carrées, de 8 à 512 pixels de côté, dans la limite de 4 194 304 pixels pour toute la série.

    | Outil | Calcul | Principaux réglages par défaut et plages admises |
    |------|----------|----------|
    | `simulate_saed` | Cliché SAED et intensités en fonction de l’épaisseur (méthode des ondes de Bloch). Avec `kinematical`, cliché cinématique obtenu à partir des facteurs de structure de la zone de Laue d’ordre zéro | 200 kV. En théorie dynamique, 240 faisceaux (`beams` de 8 à 1000), épaisseur de 50 nm, jusqu’à 1001 épaisseurs. Le modèle cinématique ignore le nombre de faisceaux et l’épaisseur. La norme maximale des vecteurs du réseau réciproque vaut alors 10 nm⁻¹ par défaut (`g_max_nm_inv` de 1 à 50). Avec `reflections`, sélectionnez jusqu’à 64 réflexions pour le tableau et les courbes. |
    | `simulate_cbed` | Cliché CBED et intensité de chaque disque (méthode des ondes de Bloch) | 200 kV, demi-angle de convergence de 6 mrad, résolution des disques de 0,1 mrad/px, 64 faisceaux (8–1000), épaisseur de 50 nm. Jusqu’à 41 épaisseurs, de 2 à 600 pixels sur le diamètre d’un disque et taille estimée du tableau des amplitudes limitée à 2 Gio. Consultez `direction_spacing_mrad` pour connaître le pas réel entre les directions incidentes. |
    | `simulate_stem` | Images STEM (diffusion élastique et diffusion thermique diffuse), un détecteur à la fois | 200 kV, HAADF, demi-angle de convergence de 25 mrad, résolution angulaire automatique, sans aberrations, épaisseur de 20 nm, champ de 2 nm, pixel de 0,01 nm. Indiquez soit `detector`, BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) ou HAADF (80–250 mrad), soit `detector_mrad` avec des angles personnalisés (0 ≤ angle intérieur < angle extérieur ≤ 1000 mrad). Le paramètre `method` définit la [méthode de calcul](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) (`auto` par défaut). `per_direction` accepte aussi `beams` (80 par défaut, de 8 à 1000). Jusqu’à 21 épaisseurs et 21 défocalisations, dans la limite de 64 images au total. Pour les cartes EDX, utilisez la fenêtre STEM ou une macro. |
    | `simulate_hrtem` | Images HRTEM. Renvoie aussi la résolution ponctuelle et la limite d’information | 200 kV, Cs de 1 mm, Cc de 1,4 mm, dispersion en énergie de 0,8 eV, diaphragme objectif de 12 mrad, défocalisation de Scherzer, 80 faisceaux (8–1000), épaisseur de 20 nm, champ de 2 nm, pixel de 0,01 nm. Le modèle d’image linéaire est utilisé par défaut (`coherence_model` accepte `linear` ou `tcc`). Jusqu’à 21 épaisseurs et 21 défocalisations, dans la limite de 64 images au total. |
    | `simulate_ebsd` | Figures EBSD (même méthode que dans le [simulateur EBSD](../12-ebsd-simulation.md)). Définissez chaque orientation par le plan parallèle à la surface de l’échantillon et la direction qui pointe vers le bas de la pente | 20 kV, inclinaison de l’échantillon de −70° (même convention de signe que dans le simulateur EBSD, soit +70° dans `electron_trajectory`), 32 faisceaux par direction dans le master pattern (16–128), master pattern de 256 × 256 points (128, 256, 384 ou 512 ; 384 dans le simulateur EBSD), détecteur de 400 × 400 pixels, 2 millions d’électrons incidents. Jusqu’à 12 orientations à la fois. |
    | `fit_ebsd_orientation` | [Orientation cristalline à partir d’une figure EBSD mesurée](#ebsd-image) | 20 kV, inclinaison de l’échantillon de −70°, inclinaison du détecteur de 90° (écran vertical), affinement de la position du détecteur (`refine_detector`), 32 faisceaux par direction dans le master pattern (16–128), master pattern de 384 × 384 points (128, 256, 384 ou 512), 2 millions d’électrons incidents. `mask_circle` limite l’ajustement à un cercle de l’image. |
    | `run_saved_macro` | Exécute une [macro que vous avez autorisée](#own-macros) (liste fournie par `list_saved_macros`) | Durée maximale de 10 minutes (`timeout_minutes` de 0,1 à 60) |

    Les calculs s’exécutent un par un dans chacun des trois groupes : (1) SAED et HRTEM, (2) CBED, STEM et EBSD, et (3) macros. Les groupes s’exécutent en parallèle. Au plus 32 calculs peuvent être en attente ou en cours d’exécution.

??? info "Gestion des calculs"

    | Outil | Fonction |
    |------|----------|
    | `job_status` | État d’avancement d’un calcul. Par défaut, l’outil attend jusqu’à 10 secondes la fin du calcul (`wait_s` de 0 à 50 secondes). |
    | `job_result` | Résumé, figures et tableau d’un calcul terminé. Les tableaux comptent 200 lignes par défaut, 1000 au maximum par appel (`offset` pour la suite). Utilisez `artifact_id` pour demander une figure précise. |
    | `job_list` | Calculs enregistrés sur ce PC, du plus récent au plus ancien (20 par défaut, 100 au maximum). Réglez `state` sur `active` pour ne voir que les calculs non terminés. |
    | `job_cancel` | Annule un calcul. `cancelling` indique que la demande est acceptée, `cancelled` que le calcul est arrêté. |
    | `show_result` | Ouvre un simulateur de ReciPro avec le cristal et les conditions d’un calcul terminé (SAED, CBED, STEM ou HRTEM). Le calcul est refait et les résultats peuvent donc différer de ceux enregistrés. En SAED dynamique, le simulateur utilise la dernière épaisseur de la série. En HRTEM, le calcul démarre automatiquement si les réglages peuvent être transférés fidèlement. En STEM, cliquez sur **Simuler**. En CBED, seuls le cristal, l’orientation et la tension d’accélération sont transférés : passez en faisceau convergent et saisissez de nouveau les réglages. À la fermeture, cette instance de ReciPro ne sauvegarde ni ses réglages ni sa liste de cristaux (les macros que vous modifiez sont enregistrées). |
    | `check_for_updates` | Indique si une version plus récente de ReciPro est disponible. Rien n’est téléchargé ni installé. |

En SAED, CBED, STEM et HRTEM, `zone` vaut [001] par défaut. L’axe de zone pointe vers l’observateur (+Z) et les électrons se propagent suivant −Z. Pour les cristaux en axes hexagonaux (a = b, α = β = 90°, γ = 120°), vous pouvez aussi utiliser quatre indices [UVTW] avec U + V + T = 0, par exemple [0001]. Utilisez trois indices pour `up_hkl` et pour `reflections` en SAED.

---

## Voir aussi

- [20. Macro](index.md)
- [20.3. Contrôle externe (ligne de commande et canal nommé)](3-external-control.md)
- [7.1. Simulation SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulation CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. Simulation HRTEM](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. Simulation STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. Simulation EBSD](../12-ebsd-simulation.md)
- [Annexe A3.1. Calcul dynamique](../appendix/a3-bloch-wave/calculation.md)
