---
title: Utiliser ReciPro avec un assistant IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->
<!-- 261220Cl 全面改稿: 日本語版 (作者の指示と codex2 の査読 a35) と同じ構成に。アプリからの登録を主にし、手動の登録とツールの一覧は後ろへ -->

# Utiliser ReciPro avec un assistant IA (MCP) — Version préliminaire

Enregistrez ReciPro auprès d’un **assistant IA** comme Claude ou ChatGPT. Vous pourrez alors lui demander dans la conversation de rechercher des cristaux ou de calculer des clichés de diffraction et des images de microscopie électronique. Vous n’avez aucune commande ni macro à apprendre. Voici un exemple de demande.

> Utilise ReciPro pour calculer en théorie dynamique les clichés SAED du quartz suivant [0001] à 200 kV, pour des épaisseurs de 10 à 200 nm par pas de 10 nm. Montre-moi le cliché à 200 nm et l’évolution des intensités en fonction de l’épaisseur.

![Cliché SAED du quartz suivant [0001] pour une épaisseur de 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensités diffractées par le quartz en fonction de l’épaisseur](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

Commencez par [enregistrer ReciPro](#register) auprès de l’assistant IA de votre choix. L’assistant lancera ensuite ReciPro en arrière-plan. Vous pouvez donc fermer ReciPro. Si une fenêtre de ReciPro est déjà ouverte, l’assistant ne reprend ni le cristal ni son orientation. Précisez le cristal et les conditions dans la conversation.

!!! warning "Si vous travaillez sur des données inédites"
    Les calculs s’effectuent sur votre PC, mais vos messages et les réponses de ReciPro à l’assistant IA sont généralement envoyés dans le cloud. Par défaut, pour vos propres fichiers CIF, ReciPro ne transmet à l’assistant ni les coordonnées atomiques, ni les figures, ni les intensités. L’assistant peut toutefois y accéder en lisant directement vos fichiers ou par la sortie d’une macro que vous avez autorisée. Voir [Utiliser vos propres cristaux](#own-crystals).

!!! note "Qu’est-ce que le MCP ?"
    Le *Model Context Protocol* (MCP) est une norme ouverte qui permet aux assistants IA d’utiliser les fonctions d’autres logiciels. La prise en charge du MCP dans ReciPro est proposée en version préliminaire. Les fonctions et leur mode d’emploi peuvent évoluer.

---

## Assistants IA compatibles

Vous pouvez utiliser les applications ci-dessous si elles sont installées sur le même PC Windows que ReciPro.

| Nom dans ReciPro | Applications |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop et Claude Code (terminal et extension VS Code). Si ReciPro détecte les deux applications, il s’enregistre auprès des deux à la fois. |
| **ChatGPT/Codex** | L’application de bureau ChatGPT et Codex (terminal et extension pour environnement de développement). Dans l’application de bureau ChatGPT, sélectionnez **Codex**, puis **This computer** sous **Work in**. Une conversation ordinaire ne permet pas toujours d’appeler ReciPro. |
| **Google Antigravity** | L’application Antigravity, son environnement de développement et sa version pour terminal. |

Les assistants IA dans un navigateur web ou sur un smartphone ne peuvent pas utiliser ReciPro de cette façon. Si votre assistant peut lancer un serveur MCP sur votre PC, vous pouvez aussi [enregistrer ReciPro manuellement](#manual).

---

## Enregistrement depuis ReciPro {#register}

1. Dans ReciPro, ouvrez **Options → Intégration de l’IA (MCP)…**.
2. Cliquez sur **Enregistrer** en face de l’assistant IA de votre choix. ReciPro affiche le fichier de configuration concerné et les modifications prévues.
3. Quittez l’assistant IA, puis cliquez sur **Appliquer**. ReciPro crée une copie de sauvegarde de chaque fichier de configuration existant dans son dossier d’origine. Pour utiliser plusieurs assistants, répétez les opérations **Enregistrer** et **Appliquer** sur chaque ligne concernée.
4. Relancez l’assistant IA.

![Fenêtre Intégration de l’IA](../../assets/mcp/setup-fr.png){ width="530" }

### Vérifier l’enregistrement

Adressez la demande ci-dessous à l’assistant IA. S’il vous demande l’autorisation d’utiliser un outil, vérifiez que cet outil appartient bien à ReciPro avant de l’autoriser.

> Avec ReciPro, donne-moi la distance interréticulaire des plans (101) du quartz et le numéro AMCSD du cristal utilisé.

Pour le quartz de référence, vous devriez obtenir une distance d’environ 3,34 Å et le numéro AMCSD 0006362. Si les appels d’outils apparaissent dans la conversation, vérifiez que les outils `resolve_crystal` et `crystal_geometry` de ReciPro ont bien été exécutés. L’assistant peut connaître les deux valeurs sans avoir consulté ReciPro.

??? info "Mise à jour, suppression et états affichés dans la fenêtre"

    - **Après une mise à jour de ReciPro**, vous n’avez rien à faire si `ReciPro.exe` se trouve toujours au même endroit. Si vous avez déplacé le dossier de la version portable (ZIP) ou extrait une nouvelle version dans un autre dossier, ouvrez cette fenêtre depuis la version de ReciPro à utiliser et cliquez sur **Mettre à jour**. Quittez l’assistant, cliquez sur **Appliquer**, puis relancez l’assistant.
    - **Pour supprimer l’enregistrement**, cliquez sur **Supprimer**, quittez l’assistant IA, puis cliquez sur **Appliquer**. Vos résultats, les cristaux importés et les autorisations accordées aux macros sont conservés.
    - **Paramètres introuvables**. Lancez une première fois l’assistant IA, puis rouvrez cette fenêtre.
    - **Partiellement enregistré**. Une seule des deux applications (Claude Desktop et Claude Code) est configurée pour utiliser ReciPro. Le champ **Modifications** indique l’état de chacune.
    - **Nom déjà utilisé**. Les paramètres de l’assistant IA contiennent déjà une autre entrée nommée `recipro`. Vérifiez cette entrée. ReciPro la laisse intacte.
    - **Plusieurs fichiers de configuration**. ReciPro a trouvé plusieurs fichiers de configuration de Claude Desktop. Ouvrez celui que Claude Desktop utilise et [enregistrez ReciPro manuellement](#manual).
    - **Impossible à modifier sans risque**. Vérifiez l’emplacement, le format et les droits d’accès du fichier de configuration. Dans cet état, ReciPro laisse les paramètres intacts.

---

## Que peut-on demander à l’assistant ?

| Objectif | Exemple de demande |
|------|----------|
| Rechercher un cristal | Trouve une structure de forstérite mesurée à température et pression ambiantes. Les paramètres de déplacement sont-ils renseignés ? |
| | Combien de fiches de l’AMCSD contiennent des groupes CO₃ ? |
| Distances interréticulaires, angles et facteurs de structure | Quelles sont les distances interréticulaires des plans (111) et (220) du silicium et quel angle forment les normales à ces plans ? |
| | Compare les facteurs de structure des réflexions 111, 220 et 222 du silicium en diffraction électronique. |
| Indexer un cliché de diffraction expérimental | Sur un cliché de diffraction électronique du silicium, deux taches correspondent à des distances interréticulaires de 3,14 Å et 1,92 Å. Elles forment un angle de 90° au niveau de la tache du faisceau direct. Quels sont les axes de zone et les indices possibles ? |
| Incliner le porte-objet | Simule d’abord un cliché SAED du silicium [001]. Prends cette orientation comme point de départ, les deux inclinaisons à 0°. Comment régler le porte-objet à double inclinaison pour aligner [103] sur le faisceau ? |
| Pics de diffraction sur poudre | Dresse la liste des pics de diffraction des rayons X du quartz en poudre (Cu Kα1) pour 2θ compris entre 20 et 60°. |
| Tracer un stéréonet | Trace un stéréonet du silicium centré sur [001], avec les pôles des plans {111} et {110}. |
| Tracer une carte de Kikuchi | Trace une carte de Kikuchi autour de [110] du silicium à 200 kV et indique les axes de zone voisins. |
| Clichés de diffraction électronique (SAED, CBED) | Calcule le cliché CBED du silicium suivant [110] à 200 kV, pour un demi-angle de convergence de 3 mrad et une épaisseur de 100 nm. |
| Images STEM | Calcule les images HAADF et BF du silicium suivant [110] à 200 kV, pour un demi-angle de convergence de 25 mrad et des épaisseurs de 10 à 40 nm par pas de 10 nm. |
| Images HRTEM | Montre-moi les images HRTEM du silicium suivant [110] à 200 kV, pour une épaisseur de 20 nm et des défocalisations de −80 à −40 nm par pas de 10 nm. |
| Figures EBSD | Calcule la figure EBSD du silicium à 20 kV pour un échantillon incliné de 70° vers le détecteur, avec (001) comme plan de surface et [100] dirigé vers le bas de la pente. |
| Pénétration des électrons en MEB | Jusqu’à quelle profondeur les électrons pénètrent-ils dans le quartz à 15 kV en incidence normale ? |
| Poursuivre dans les fenêtres de ReciPro | Ouvre le simulateur STEM de ReciPro avec les réglages utilisés pour cette image STEM. |

Vous pouvez également utiliser [vos propres fichiers CIF](#own-crystals) et [vos propres macros](#own-macros).

### Conditions de calcul

- Précisez de préférence dès le départ les conditions importantes (tension d’accélération, épaisseur, demi-angle de convergence, etc.). Pour les autres, ReciPro utilise ses valeurs par défaut ou l’assistant IA choisit les valeurs.
- ReciPro renvoie un résumé des conditions de calcul et des **notes** sur les valeurs par défaut et les limites du calcul. Lors de la recherche du cristal, vous pouvez aussi vérifier la fiche retenue. Si ces renseignements manquent dans la conversation, demandez « Montre-moi les réglages, la fiche du cristal et les notes de ce calcul. »
- Vous disposez des cristaux de référence (quartz et silicium), d’environ 22 000 fiches de la base de structures cristallines **AMCSD** fournie et de vos propres fichiers CIF. Pour obtenir une structure précise, indiquez son numéro AMCSD, son groupe d’espace, la température ou la pression.

??? info "Choix de la fiche et paramètres de déplacement"

    - Pour départager les fiches d’une même phase, ReciPro tient compte de l’origine de la structure (mesure ou modélisation), de la proximité des températures et pressions avec les valeurs demandées et de la présence de paramètres de déplacement. Par défaut, il recherche les conditions ambiantes. Pour le classement, il remplace les valeurs manquantes par 298 K et 0 GPa. Il propose par défaut jusqu’à cinq candidats. Un cristal de référence demandé par son nom est prioritaire.
    - « Quartz » désigne le quartz droit (AMCSD 0006362). Pour l’autre forme, demandez du « quartz gauche ». Le silicium de référence associe la structure de la fiche AMCSD 0012843 au paramètre de déplacement isotrope B = 0,4691 Å² à 293 K de Flensburg et Stewart (1999). Si vous demandez directement la fiche AMCSD 0012843, cette valeur de B n’est pas ajoutée.
    - Les paramètres de déplacement servent à calculer l’atténuation des intensités diffractées par les vibrations thermiques et la diffusion thermique diffuse. Pour les sites sans valeur, ReciPro prend B = 0 (0,5 Å² en EBSD) et le signale dans une note. Si aucun site occupé n’a de paramètre de déplacement positif, le calcul d’images STEM est impossible pour les détecteurs dont le demi-angle intérieur est supérieur ou égal au demi-angle de convergence, comme en HAADF. Pour un demi-angle intérieur plus petit, ReciPro calcule une image du réseau statique sans diffusion thermique diffuse.

### Calculs longs

Selon les conditions, les calculs STEM, CBED et EBSD peuvent prendre plusieurs minutes, voire davantage. Le `job_id` reçu au départ identifie le calcul soumis. Si le résultat ne s’affiche pas, demandez « Attends la fin de ce calcul et montre-moi les résultats et les notes. » Cet identifiant permet aussi de retrouver les résultats plus tard. Le calcul se poursuit même si vous fermez la conversation. Vous pourrez donc demander ensuite « Dresse la liste des calculs effectués aujourd’hui par ReciPro » ou « Annule ce calcul ». Un redémarrage du PC interrompt les calculs en cours.

### Exploitation quantitative {#quantitative}

- Les niveaux de gris et la taille des taches sont adaptés pour faciliter la lecture des figures. Pour comparer les intensités, utilisez les valeurs numériques (fichiers CSV et tableaux NumPy) du [dossier de résultats](#files).
- Faites varier un seul réglage à la fois et vérifiez que les variations des intensités étudiées sont assez faibles pour votre application. En STEM, gardez la même méthode et réduisez le pas angulaire. Faites ensuite varier la limite de diffusion élastique et le nombre de couches HOLZ avec **Matrice commune**, ou le nombre d’ondes diffractées avec **Par direction** (voir [Précision et limites du calcul STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Vérifiez que la structure cristalline et les paramètres de déplacement conviennent à votre échantillon.

??? info "Définition des intensités"

    | Calcul | Intensité |
    |------|------|
    | SAED (dynamique) | Intensité \|ψ~g~\|² de chaque onde diffractée à la surface de sortie pour une onde incidente d’amplitude 1. Les intensités ne sont pas renormalisées à chaque épaisseur. |
    | SAED (cinématique) | Carré du module du facteur de structure en diffraction électronique, \|F~g~\|², et intensité relative à la réflexion la plus intense sur toute la plage de calcul, même si vous ne demandez qu’un sous-ensemble de réflexions. Le tableau indique l’erreur d’excitation. Ni celle-ci ni l’épaisseur n’interviennent dans la pondération des intensités. |
    | CBED | Intensité diffractée pour chaque direction d’incidence, pour une onde incidente d’amplitude 1. Là où les disques se recouvrent, la figure montre la somme des intensités (les interférences ne sont pas calculées). |
    | STEM | Fraction estimée des électrons incidents qui atteignent le détecteur, diffusion élastique et diffusion thermique diffuse comprises. Si la limite de diffusion élastique de **Matrice commune** est inférieure à l’angle intérieur du détecteur, l’image ne contient que la diffusion thermique diffuse modélisée. Le signal réel du détecteur peut aussi comporter une contribution élastique. |
    | HRTEM | Intensité rapportée à l’intensité incidente sans échantillon ni diaphragme objectif. |
    | EBSD | Unités arbitraires. |

---

## Utiliser vos propres cristaux (CIF) {#own-crystals}

Indiquez le chemin complet d’un fichier CIF sur votre PC (dans l’Explorateur de fichiers, faites un clic droit sur le fichier et choisissez **Copier en tant que chemin d’accès**). Pour des données inédites, évitez de joindre le fichier CIF à la conversation. Demandez à l’assistant d’utiliser l’outil `import_input` de ReciPro sans lire lui-même le contenu du fichier.

> Utilise ReciPro pour lire C:\Users\me\Desktop\sample.cif et calculer le cliché SAED suivant [110] à 200 kV pour une épaisseur de 50 nm.

Avec le réglage par défaut, l’assistant reçoit notamment la formule chimique, le groupe d’espace et les paramètres de maille, mais **ni les coordonnées atomiques, ni les figures, ni les intensités**. Pour voir les figures enregistrées, demandez « Où se trouve le dossier de résultats ? » et ouvrez-le vous-même. En SAED, CBED, STEM et HRTEM, vous pouvez aussi demander « Ouvre le résultat dans ReciPro » pour transférer tout ou partie des réglages au simulateur et refaire le calcul.

ReciPro conserve une copie de la structure sur votre PC pour vos prochaines conversations. Vous pouvez demander « Liste les cristaux importés » ou « Supprime la copie de ce cristal ». La suppression laisse intacts le fichier CIF d’origine et les dossiers de résultats. Ces dossiers peuvent contenir le chemin du fichier d’origine et un fichier `show_*.cif` créé pour ouvrir le calcul dans ReciPro. L’identifiant du cristal devient invalide. Pour utiliser `show_result` avec un calcul antérieur portant sur ce cristal, réimportez le même bloc de données du même fichier CIF.

??? info "Fichiers CIF acceptés"

    - ReciPro ne peut lire ni les fichiers sur un réseau ni ceux de plus de 8 Mio.
    - Si plusieurs blocs contiennent à la fois les paramètres de maille et les sites atomiques, précisez le numéro du bloc (`block_index`, 1–1000). Comptez à partir du premier bloc du fichier, y compris les blocs sans structure.
    - Le fichier doit contenir un symbole de groupe d’espace reconnu ou la liste complète des opérations de symétrie. Le numéro du groupe d’espace seul ne suffit pas.
    - ReciPro signale tout ajustement des paramètres de maille imposé par le groupe d’espace et toute moyenne des paramètres de déplacement anisotropes imposée par la symétrie du site.
    - Le calcul utilise les facteurs de diffusion des atomes neutres pour tous les atomes, y compris les ions tels que Fe³⁺.

### Choisir les informations transmises à l’assistant IA

Pour afficher les figures dans la conversation ou limiter les informations transmises, créez un fichier de configuration. Cette étape est généralement inutile.

| Réglage | Informations que l’assistant IA reçoit sur vos cristaux |
|------|--------------|
| `by_origin` (par défaut) | Formule chimique, groupe d’espace, paramètres de maille, nombre de sites atomiques, types de paramètres de déplacement et nombre de sites sans valeur, certains réglages du calcul et grandeurs géométriques (distances interréticulaires, angles, positions des pics de diffraction sur poudre, etc.). Les calculs de trajectoires électroniques renvoient aussi des propriétés du matériau comme la masse volumique et le numéro atomique moyen, ainsi que des statistiques de simulation. Les coordonnées atomiques, facteurs de structure, figures et intensités sont exclus. |
| `strict` | Identifiant du cristal, dates et heures d’importation, nombre de sites atomiques, présence de paramètres de déplacement, identifiant et type du calcul, heure de soumission, état, temps écoulé, codes d’erreur et notes. Si une note risque de révéler la structure, seule son existence est signalée. Les outils de calcul des distances interréticulaires, d’indexation, de diffraction sur poudre, de tracé du stéréonet et de calcul des trajectoires électroniques, entre autres, sont indisponibles pour vos cristaux. |
| `all` | Chaque outil peut renvoyer sa réponse complète, y compris, le cas échéant, les coordonnées atomiques, les facteurs de structure, les figures, les intensités et le chemin du fichier CIF d’origine. Pour les tableaux NumPy et `manifest.json`, `job_result` ne fournit que les chemins des fichiers. |

!!! warning "Le réglage `all` s’applique aussi aux anciens résultats"
    Le réglage vaut pour tous les assistants IA et toutes les conversations qui partagent les paramètres MCP de ReciPro du même utilisateur Windows. Il s’étend aux cristaux déjà importés et aux résultats antérieurs. Les résultats des cristaux de référence et des fiches AMCSD fournies restent accessibles même avec `strict`. Revenir au réglage précédent n’annule pas les envois déjà effectués.

??? info "Créer le fichier de configuration"

    Créez le fichier ci-dessous avec un éditeur de texte tel que le Bloc-notes. S’il existe déjà, conservez les autres lignes et modifiez uniquement la valeur de `return_policy`. Cet exemple limite au minimum les informations transmises. Pour autoriser l’affichage des figures dans la conversation, remplacez `"strict"` par `"all"`. Pour rétablir le réglage par défaut, utilisez `"by_origin"`. Vérifiez que le nom du fichier ne se termine pas par `.txt`. La modification prend effet au prochain appel d’un outil ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro utilise `by_origin` si le fichier est absent ou ne contient que `{}`. Si le fichier est illisible, si la clé `return_policy` est mal orthographiée ou si sa valeur est invalide, ReciPro utilise `strict` par précaution.

Ce réglage ne porte que sur les réponses de ReciPro. Un assistant IA capable d’ouvrir des fichiers sur votre PC peut aussi lire directement le fichier CIF et les résultats. Tout chemin saisi dans la conversation est transmis tel quel à l’assistant. Vérifiez qu’il ne contient aucun nom d’utilisateur ou d’échantillon à garder confidentiel.

---

## Fichiers de résultats {#files}

ReciPro enregistre les résultats des calculs SAED, CBED, STEM, HRTEM et EBSD et des macros sur votre PC, dans un sous-dossier distinct portant le `job_id` de chaque calcul. Collez le chemin ci-dessous dans la barre d’adresse de l’Explorateur de fichiers. Vous pouvez aussi demander « Où se trouve le dossier de résultats ? »

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

ReciPro n’enregistre pas les stéréonets, les cartes de Kikuchi ni les tracés de trajectoires électroniques dans des fichiers. Avec `by_origin`, ces figures n’apparaissent pas non plus dans la conversation pour vos propres fichiers CIF. Pour les voir sur votre PC, utilisez le simulateur correspondant dans ReciPro.

??? info "Contenu du dossier"

    | Fichier | Contenu |
    |----------|------|
    | `pattern.png` | Cliché SAED ou CBED. Pour une série d’épaisseurs, le cliché correspond à la dernière épaisseur. |
    | `thickness_curves.png` | En SAED dynamique, intensité en fonction de l’épaisseur si la série comporte plusieurs épaisseurs et au moins un faisceau diffracté autre que le faisceau transmis. Jusqu’à cinq groupes de courbes, classés par intensité maximale sur la série. Une même courbe représente les réflexions dont les intensités évoluent presque à l’identique. La légende en indique le nombre (par exemple ×6). |
    | `reflections.csv` | En SAED, indices, distance interréticulaire (nm), position dans l’espace réciproque (nm⁻¹) et intensité des réflexions (à chaque épaisseur en théorie dynamique). |
    | `bright_field.png` | En CBED, disque transmis (000, champ clair) à chaque épaisseur. |
    | `disks.csv`, `disks.npy` | En CBED, tableau des intensités moyenne et maximale de chaque disque et intensités de tous les pixels des disques (tableau NumPy [épaisseur, disque, ligne, colonne]). Pour sélectionner un disque, utilisez `disk_index` dans le CSV (numérotation à partir de 0). Les pixels extérieurs au disque valent `NaN`. Les disques qui se recouvrent sont enregistrés séparément. |
    | `haadf.png` (`bf.png`, `abf.png`, `laadf.png` ou `stem.png` pour des angles de détection personnalisés ou si le demi-angle de convergence change le classement du préréglage entre champ clair et champ sombre) | En STEM, images pour chaque épaisseur et chaque défocalisation, avec une échelle de gris commune à toute la figure. |
    | `components.png` | En STEM, images du signal total, de la diffusion élastique et de la diffusion thermique diffuse (TDS) à la dernière épaisseur et à la défocalisation la plus proche de 0. Chaque image a sa propre échelle de gris. |
    | `haadf.npy` (nom selon le détecteur), `series.csv` | En STEM, valeurs numériques des images (tableau NumPy [épaisseur, défocalisation, composante, ligne, colonne], avec dans l’ordre le signal total, la composante élastique et la TDS) et statistiques des images, dont la moyenne, le minimum et le maximum. `rms_contrast` est l’écart type de l’intensité totale divisé par sa moyenne. `tds_fraction` est l’intensité moyenne de la TDS divisée par l’intensité totale moyenne. Ces deux champs restent vides si l’intensité totale moyenne est nulle. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | En HRTEM, images avec une échelle de gris propre à chaque vue. Si l’épaisseur et la défocalisation varient toutes deux, les lignes correspondent aux épaisseurs et les colonnes aux défocalisations. Sinon, lisez de gauche à droite puis de haut en bas. Le tableau NumPy a pour dimensions [épaisseur, défocalisation, ligne, colonne]. Le CSV donne la moyenne, le minimum, le maximum et le contraste, défini par (max − min)/(max + min) et fixé à zéro si le dénominateur est nul ou négatif. |
    | `pattern.png`, `pattern_flattened.png` (pour plusieurs orientations, `pattern_1.png`, `pattern_1_flattened.png`, etc., ainsi que `overview.png` et `overview_flattened.png`. Pour plusieurs orientations, seules les vues d’ensemble sont renvoyées par défaut. Demandez chaque figure par son numéro d’orientation.) | En EBSD, figure calculée et figure après correction du fond. |
    | `patterns.npy`, `zone_axes.csv` | En EBSD, intensités avant correction du fond (tableau NumPy [orientation, ligne, colonne]) et positions des axes de zone dans chaque figure. |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro exécutée, arguments, sortie de `print()`, messages d’erreur et fichiers enregistrés par la macro. |
    | `show_*.cif`, `show_*.mcr` | Cristal et macro utilisés pour ouvrir le résultat dans ReciPro. |
    | `manifest.json` | Compte rendu du calcul avec la version de ReciPro, les conditions demandées et utilisées, la définition des grandeurs telles que l’intensité et les empreintes des fichiers. |
    | `error.json` | Erreur en cas d’échec du calcul. |

---

## Dépannage

| Problème | Points à vérifier |
|------|----------|
| L’assistant IA n’utilise pas ReciPro | Écrivez « Utilise ReciPro » dans votre demande. Si cela ne suffit pas, vérifiez que la [fenêtre d’intégration de l’IA](#register) indique **Enregistré**, puis quittez et relancez l’assistant. |
| ReciPro est enregistré mais aucun calcul ne fonctionne | Vérifiez si `ReciPro.exe` a été déplacé. Si c’est le cas, cliquez sur **Mettre à jour**, puis sur **Appliquer**. |
| Aucune fenêtre de ReciPro ne s’ouvre | Les calculs se déroulent normalement en arrière-plan. En SAED, CBED, STEM et HRTEM, demandez « Ouvre le résultat dans ReciPro » pour réutiliser les réglages. Pour voir les figures enregistrées, ouvrez le [dossier de résultats](#files). |
| Les figures de mon propre cristal n’apparaissent pas dans la conversation | Par défaut, ReciPro ne transmet pas ces figures à l’assistant IA. Voir [Utiliser vos propres cristaux](#own-crystals). |
| Le calcul des images HAADF-STEM est impossible | Vérifiez qu’au moins un site occupé possède un paramètre de déplacement effectif positif. Sinon, recherchez une fiche appropriée ou ajoutez des valeurs documentées adaptées à votre échantillon et à sa température, puis réimportez le fichier CIF. |
| Un calcul ne démarre pas | Vérifiez son état. Un calcul à l’état `queued` peut attendre la fin d’un autre calcul du même groupe (voir [Liste des outils](#tools)). Vous pouvez demander « Liste les calculs en attente » et « Annule ce calcul ». |
| La première recherche est lente ou échoue | Si la version portable se trouve dans OneDrive (sur le Bureau, par exemple), faites un clic droit sur son dossier et choisissez **Toujours conserver sur cet appareil**. |
| Le bouton **Enregistrer** est indisponible (version portable) | Extrayez l’intégralité du ZIP dans un dossier permanent et lancez ReciPro depuis ce dossier. |
| La mise à jour de ReciPro échoue (fichier en cours d’utilisation) | Attendez la fin des calculs, quittez l’assistant IA, puis lancez la mise à jour. |
| La cause reste incertaine | Si le dossier de résultats contient un fichier `error.json`, celui-ci décrit l’erreur. Le journal MCP de l’assistant IA contient également les messages de ReciPro. |

---

## Autoriser l’assistant IA à exécuter vos macros {#own-macros}

L’assistant IA peut aussi exécuter les macros que vous avez enregistrées dans l’[éditeur de macros](index.md). C’est utile pour travailler sur votre liste de cristaux ou répéter une opération. Vous devez autoriser chaque macro avant que l’assistant puisse l’exécuter.

!!! warning "Avant d’autoriser une macro"
    - Une macro s’exécute avec vos droits et peut lire, modifier et supprimer des fichiers. N’autorisez que les macros dont vous comprenez le fonctionnement et qui restent sûres quels que soient les arguments fournis par l’assistant IA.
    - Même avec `strict`, l’assistant peut obtenir les noms et descriptions des macros autorisées ainsi que les noms, types, valeurs par défaut et descriptions de leurs arguments. Une macro qui déclare `# mcp-return: output` peut aussi transmettre la sortie de `print()` avec `by_origin` ou `all`, y compris des informations sur vos propres cristaux. Veillez à exclure toute information confidentielle de ces champs et de ces sorties.

1. Dans ReciPro, ouvrez l’éditeur de macros par **Macro → Editor**. Comme dans l’exemple ci-dessous, indiquez en tête de la macro sa description et, au besoin, ses arguments. Saisissez un nom unique de 200 caractères au maximum et cliquez sur **Add** (ou **Replace** pour modifier une macro déjà présente dans la liste).
2. Ouvrez **Options → Intégration de l’IA (MCP)…** et cliquez sur **Macros…**.
3. Sélectionnez une macro dans la liste, lisez son contenu et cochez-la. Cochez ensuite **Autoriser l’IA à exécuter les macros cochées ci-dessous**. Votre choix est enregistré immédiatement. Il est inutile de relancer l’assistant IA.

Chaque autorisation vaut pour tous les assistants IA auprès desquels vous avez enregistré ReciPro. Si vous modifiez le nom ou le contenu d’une macro, autorisez-la de nouveau. Pour révoquer une autorisation, décochez la case correspondante. La révocation n’interrompt pas une macro en cours. Au besoin, demandez aussi à l’assistant de l’annuler.

??? example "Rechercher dans la liste les cristaux présentant une distance interréticulaire donnée"

    Pour chaque cristal, la macro recherche, parmi les plans d’indices compris entre −3 et 3, celui dont la distance interréticulaire est la plus proche de la valeur demandée. Elle ignore les réflexions interdites par le groupe d’espace et ne calcule pas les intensités. **Avec `by_origin` ou `all`, l’assistant reçoit les noms des cristaux, les indices des plans et les écarts par rapport à la distance demandée.**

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

    Placez les lignes qui commencent par `# mcp` en tête de la macro, avant toute autre instruction.

    | Ligne | Rôle |
    |----|------|
    | `# mcp: description` | Décrit la fonction de la macro. Cette ligne est obligatoire. Vous pouvez poursuivre la description sur d’autres lignes `# mcp:`. |
    | `# mcp-arg: name type default description` | Une ligne par argument. Dans la macro, lisez sa valeur avec `mcp_args["name"]`. Le nom comporte au plus 40 caractères (lettres ASCII, chiffres ou traits de soulignement). Il doit commencer par une lettre ASCII ou un trait de soulignement. Vous pouvez déclarer jusqu’à 32 arguments. La description est facultative. |
    | `# mcp-return: output` | Autorise l’assistant à recevoir la sortie de `print()`. En l’absence de cette ligne ou avec `strict`, la sortie reste sur votre PC. L’assistant peut toujours vérifier l’état du calcul et savoir si la macro a réussi. |

    Le tableau suivant donne les types d’arguments et la syntaxe des valeurs par défaut.

    | Type | Contenu | Exemple de valeur par défaut |
    |----|------|------|
    | `number` | Nombre | `3.34` |
    | `integer` | Entier | `5` |
    | `boolean` | Vrai ou faux | `true` |
    | `string` | Texte | `"Quartz"` |

??? info "Exécution des macros et informations transmises"

    - **Liste des cristaux et réglages**. La macro s’exécute dans une nouvelle instance de ReciPro avec la liste des cristaux et les réglages de la dernière fermeture du logiciel. Les modifications que la macro y apporte ne sont pas enregistrées.
    - **Essai de la macro**. Vous pouvez d’abord l’exécuter dans l’éditeur de macros. Les arguments prennent alors leur valeur par défaut et la sortie de `print()` ne s’affiche pas.
    - **Volume de la sortie**. ReciPro enregistre sur votre PC jusqu’à 1 000 000 de caractères à partir du début de la sortie de `print()`. Il en renvoie au plus les 20 000 premiers si la macro a réussi, déclare `# mcp-return: output` et reste autorisée sous le même nom et avec le même contenu au moment de la récupération du résultat. Avec `strict`, la sortie n’est pas transmise. Les réglages en vigueur lors de la récupération s’appliquent aussi aux exécutions antérieures.
    - **Erreurs**. Si une erreur interrompt la macro, le message est enregistré sur votre PC et n’est pas transmis à l’assistant IA.
    - **Enregistrement de fichiers**. Sans chemin complet, les fichiers sont enregistrés dans `work`, dans le dossier de résultats. Indiquez toujours un nom de fichier, comme dans `ReciPro.File.SaveText(text, "result.txt")`. Si une boîte de sélection de fichier s’ouvre, la macro attend indéfiniment une réponse.
    - **Durée maximale**. Par défaut, la limite est de 10 minutes à compter du démarrage du processus ReciPro qui exécute la macro. À la soumission du calcul, l’assistant peut fixer `timeout_minutes` entre 0,1 et 60. Ce délai ne peut pas être prolongé en cours d’exécution. Une macro interrompue peut déjà avoir modifié des fichiers.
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

    Pour Claude Desktop, ouvrez `claude_desktop_config.json` avec **Settings → Developer → Edit Config**. Pour Antigravity, modifiez `%USERPROFILE%\.gemini\config\mcp_config.json`. L’exemple ci-dessous correspond à un nouveau fichier. Si votre fichier contient déjà `mcpServers`, conservez les autres entrées et ajoutez-y `recipro`. Remplacez `<you>` par votre nom d’utilisateur. En JSON, écrivez deux fois le caractère `\`.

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

Voici les outils de ReciPro utilisés par l’assistant IA. Vous n’avez généralement pas besoin de connaître leur nom. Cette liste vous permet de vérifier les valeurs par défaut et les plages admises.

??? info "Recherche de cristaux, analyse et tracé"

    | Outil | Fonction |
    |------|----------|
    | `resolve_crystal` | Recherche un cristal par nom, formule chimique ou numéro AMCSD (par exemple "amcsd:0000501") et renvoie le `crystal_id` utilisé par les autres outils. Les noms japonais sont reconnus pour certains cristaux, dont le quartz et le silicium. Si plusieurs phases ont la même formule (par exemple SiO₂), l’outil propose des candidats pour chaque phase. |
    | `search_crystals` | Filtre les fiches AMCSD par nom du minéral, éléments, groupe d’espace, paramètres de maille, masse volumique, température et pression, référence bibliographique, distances interréticulaires, etc. Renvoie le nombre total de résultats et une liste de fiches (50 par page par défaut, 500 au maximum). Pour obtenir seulement le nombre, fixez `limit` à 0. L’outil peut aussi sélectionner les structures selon la présence de groupes comme CO₃ ou de tétraèdres SiO₄, ou selon la classe de silicates. Il détermine ces caractéristiques à partir des coordonnées atomiques. |
    | `import_input` | Lit un fichier CIF sur votre PC et renvoie un `crystal_id`. |
    | `list_imported_crystals` | Renvoie la liste des cristaux importés. |
    | `forget_imported_crystal` | Supprime la copie importée et les fichiers écrits par `crystal_structure`, sauf les fichiers modifiés ou en cours d’utilisation. Les fichiers des dossiers de calcul, y compris `show_*.cif`, restent sur votre PC. |
    | `crystal_structure` | Examine la maille, le groupe d’espace et les sites atomiques (coordonnées, taux d’occupation, lettre de Wyckoff, symétrie du site et paramètres de déplacement). Enregistre `structure.cif` et `atoms.csv` dans un dossier propre au cristal sous `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. Pour vos propres cristaux, l’assistant ne reçoit le tableau des atomes qu’avec `all`. |
    | `crystal_geometry` | Renvoie pour les plans (hkl) la distance interréticulaire, l’angle de Bragg, la règle d’extinction, les plans équivalents et les facteurs de structure (électrons et rayons X), et pour les directions [uvw] la période et les directions équivalentes. Donne aussi les angles entre plans et directions ainsi que les axes de zone. |
    | `index_spot_pattern` | Propose des axes de zone et des indices pour huit cristaux candidats au maximum. Donnez les distances interréticulaires (Å) de deux taches d’une même zone de Laue d’ordre zéro et l’angle (en degrés) qu’elles forment au niveau de la tache du faisceau direct. Si vous indiquez plusieurs cristaux, l’outil les classe selon leur accord avec les mesures. |
    | `holder_tilt` | Donne les réglages Inclinaison X et Inclinaison Y qui alignent l’axe de zone visé sur le faisceau avec un porte-objet à double inclinaison. Indiquez l’orientation actuelle à partir d’un cliché calculé ou donnez les directions de deux taches d’indices connus (0° vers la droite de l’écran, sens antihoraire) et les inclinaisons actuelles. Le calcul est le même que dans la [simulation du porte-objet MET](../7-diffraction-simulator/index.md). Par défaut, les candidats incluent les axes équivalents au sens de Laue, y compris la direction opposée. Pour viser uniquement la direction indiquée, réglez `include_equivalent` sur `false`. L’angle `tilt_x_direction_deg` indique la direction du déplacement du faisceau sur le cristal lorsque la valeur d’Inclinaison X augmente. Cette direction fait 90° avec l’axe de rotation. Avant d’utiliser le résultat, vérifiez les plages et les sens d’inclinaison de votre porte-objet ainsi que les éventuelles rotations ou inversions du cliché. |
    | `powder_pattern` | Renvoie les positions, distances interréticulaires, intensités relatives et multiplicités des pics de diffraction sur poudre (rayons X, neutrons ou électrons). Les intensités sont cinématiques. Pour les rayons X, ReciPro tient compte du facteur de Lorentz-polarisation et, par défaut, de la dispersion anomale. Si la bibliothèque requise est indisponible, il omet la dispersion anomale et le signale dans une note. Pour vos propres cristaux, `by_origin` exclut les intensités. |
    | `stereonet` | Trace un stéréonet des pôles de plans et des directions (canevas de Wulff à angles égaux ou de Schmidt à aires égales). Vous pouvez préciser le centre et la direction verticale ascendante et ajouter les plans équivalents et les cercles de zone. |
    | `kikuchi_map` | Trace les bandes de Kikuchi autour d’un axe de zone et indique la position des axes voisins. La teinte plus ou moins sombre des lignes dépend des facteurs de structure. Le contraste réel des bandes n’est pas calculé. Une fois ajustée au cliché expérimental, l’orientation peut être transmise à `holder_tilt`. |
    | `electron_trajectory` | Simule les trajectoires électroniques dans un échantillon au MEB (méthode de Monte-Carlo, 5–30 kV). Renvoie les 50e, 90e et 95e centiles des distributions de la profondeur maximale de pénétration, de la profondeur et de l’étalement latéral des pertes d’énergie et de la profondeur atteinte par les électrons rétrodiffusés, ainsi que le coefficient de rétrodiffusion et un tracé des trajectoires. L’échantillon est supposé plan, homogène et épais, sans canalisation. Le suivi s’arrête à 2 keV. L’énergie résiduelle est exclue des distributions de pertes d’énergie. La profondeur maximale atteinte par les électrons rétrodiffusés diffère de la profondeur d’information en EBSD. L’emploi de nombres aléatoires entraîne de légères variations d’une simulation à l’autre. |

??? info "Calculs en arrière-plan"

    Indiquez l’épaisseur et la défocalisation en nm, sous forme d’une valeur unique ou d’une série définie par un début, une fin et un pas positif. Les deux bornes sont incluses et leur différence doit être un multiple entier du pas. Une défocalisation négative correspond à une sous-focalisation. Les images STEM et HRTEM sont carrées, de 8 à 512 pixels de côté, dans la limite de 4 194 304 pixels pour toute la série. La mémoire et les autres ressources disponibles peuvent imposer de réduire la taille du calcul.

    | Outil | Calcul | Principaux réglages par défaut et plages admises |
    |------|----------|----------|
    | `simulate_saed` | Cliché SAED et intensités en fonction de l’épaisseur (méthode des ondes de Bloch). Avec `kinematical`, cliché cinématique obtenu à partir des facteurs de structure de la zone de Laue d’ordre zéro | 200 kV. En théorie dynamique, 240 faisceaux (`beams` de 8 à 1000), épaisseur de 50 nm, jusqu’à 1001 épaisseurs. Le modèle cinématique ignore le nombre de faisceaux et l’épaisseur. La norme maximale des vecteurs du réseau réciproque vaut alors 10 nm⁻¹ par défaut (`g_max_nm_inv` de 1 à 50). Avec `reflections`, sélectionnez jusqu’à 64 réflexions pour le tableau et les courbes sans modifier le cliché complet. |
    | `simulate_cbed` | Cliché CBED et intensité de chaque disque (méthode des ondes de Bloch) | 200 kV, demi-angle de convergence de 6 mrad, résolution des disques de 0,1 mrad/px, 64 faisceaux (8–1000), épaisseur de 50 nm. Jusqu’à 41 épaisseurs, de 2 à 600 pixels sur le diamètre d’un disque et taille estimée du tableau des amplitudes limitée à 2 Gio. Consultez `direction_spacing_mrad` pour connaître le pas réel entre les directions incidentes. |
    | `simulate_stem` | Images STEM (diffusion élastique et diffusion thermique diffuse), un détecteur à la fois | 200 kV, HAADF, demi-angle de convergence de 25 mrad, résolution angulaire de 0,4 mrad, sans aberrations, épaisseur de 20 nm, champ de 2 nm, pixel de 0,01 nm. Détecteurs BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad), HAADF (80–250 mrad) ou angles personnalisés avec `detector_mrad` (0 ≤ angle intérieur < angle extérieur ≤ 1000 mrad). Indiquez soit `detector`, soit `detector_mrad`. Le paramètre `method` définit la [méthode de calcul](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) (`auto` par défaut). Pour `shared_matrix`, utilisez `holz_layers` (0–8) et `elastic_limit_mrad` (du demi-angle de convergence à 250 mrad). Omettez l’un ou l’autre pour laisser ReciPro choisir sa valeur. Pour `per_direction`, utilisez `beams` (80 par défaut, de 8 à 1000). Jusqu’à 21 épaisseurs et 21 défocalisations, dans la limite de 64 images au total. Pour les cartes EDX, utilisez la fenêtre STEM ou une macro. |
    | `simulate_hrtem` | Images HRTEM. Renvoie aussi la résolution ponctuelle et la limite d’information | 200 kV, Cs de 1 mm, Cc de 1,4 mm, dispersion en énergie de 0,8 eV, diaphragme objectif de 12 mrad, défocalisation de Scherzer, 80 faisceaux (8–1000), épaisseur de 20 nm, champ de 2 nm, pixel de 0,01 nm. Le modèle d’image linéaire est utilisé par défaut (`coherence_model` accepte `linear` ou `tcc`). Jusqu’à 21 épaisseurs et 21 défocalisations, dans la limite de 64 images au total. |
    | `simulate_ebsd` | Figures EBSD (même méthode que dans le [simulateur EBSD](../12-ebsd-simulation.md)). Définissez chaque orientation par le plan parallèle à la surface de l’échantillon et la direction qui pointe vers le bas de la pente | 20 kV, inclinaison de l’échantillon de −70° (même convention de signe que dans le simulateur EBSD, soit +70° dans `electron_trajectory`), 32 faisceaux par direction dans le master pattern (16–128), détecteur de 400 × 400 pixels, 2 millions d’électrons incidents. Jusqu’à 12 orientations à la fois. |
    | `run_saved_macro` | Exécute une [macro que vous avez autorisée](#own-macros) (liste fournie par `list_saved_macros`) | Durée maximale de 10 minutes par défaut, réglable de 0,1 à 60 minutes à la soumission du calcul. |

    ReciPro traite séparément les calculs SAED et HRTEM (groupe 1), les calculs CBED, STEM et EBSD (groupe 2) et les macros (groupe 3). Les calculs d’un même groupe se succèdent et ceux de groupes différents s’exécutent en parallèle. Au plus 32 calculs peuvent être en attente ou en cours d’exécution au total. Les simulations s’exécutent à basse priorité. Le processus ReciPro qui exécute une macro a une priorité normale.

??? info "Gestion des calculs"

    | Outil | Fonction |
    |------|----------|
    | `job_status` | Renvoie l’état d’avancement d’un calcul. Par défaut, l’outil attend jusqu’à 10 secondes la fin du calcul. Réglez `wait_s` entre 0 et 50 secondes, avec 0 pour une réponse immédiate. |
    | `job_result` | Renvoie le résumé, les figures et le tableau d’un calcul terminé, selon les éléments disponibles. Les tableaux sont transmis par pages de 200 lignes par défaut, avec un maximum de 1000 lignes par appel. Utilisez `offset` pour les pages suivantes et `artifact_id` pour demander une figure précise. La réponse dépend de la valeur de `return_policy` au moment de l’appel. |
    | `job_list` | Liste les calculs enregistrés sur ce PC, du plus récent au plus ancien (20 par défaut, 100 au maximum par appel). Réglez `state` sur `active` pour ne voir que les calculs en attente, en cours d’exécution ou en cours d’annulation. |
    | `job_cancel` | Demande l’annulation. L’état `cancelling` indique que la demande est acceptée. L’état `cancelled` confirme l’arrêt du calcul. |
    | `show_result` | Ouvre un simulateur de ReciPro avec le cristal et les conditions d’un calcul terminé (SAED, CBED, STEM ou HRTEM). Le simulateur refait le calcul et ses résultats peuvent donc différer des figures enregistrées. En SAED dynamique, il utilise la dernière épaisseur de la série. En HRTEM, le calcul démarre automatiquement si les réglages peuvent être transférés fidèlement. En STEM, cliquez sur **Simuler**. En CBED, seuls le cristal, l’orientation et la tension d’accélération sont transférés. Le simulateur s’ouvre en faisceau parallèle. Passez en faisceau convergent et saisissez de nouveau les réglages CBED. À la fermeture, cette instance de ReciPro ne sauvegarde ni ses réglages ni sa liste de cristaux. Les macros que vous modifiez sont enregistrées. |

En SAED, CBED, STEM et HRTEM, `zone` vaut [001] par défaut. L’axe de zone indiqué pointe vers l’observateur (+Z) et les électrons se propagent suivant −Z. Pour les cristaux décrits en axes hexagonaux (a = b, α = β = 90°, γ = 120°), vous pouvez aussi spécifier l’axe de zone par quatre indices [UVTW] avec U + V + T = 0, par exemple [0001]. Utilisez trois indices pour `up_hkl` et pour `reflections` en SAED.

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
