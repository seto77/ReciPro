---
title: Calculs depuis un assistant IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Calculs depuis un assistant IA (MCP) — Aperçu

`ReciPro.exe --mcp` démarre ReciPro comme **serveur MCP** (Model Context Protocol, la norme ouverte par laquelle les assistants IA appellent des outils externes). Une fois enregistré, un assistant tel que **Claude Code**, **Claude Desktop** ou **Codex** peut exécuter les calculs de ReciPro pour vous et afficher les résultats dans la conversation.

- La fenêtre de ReciPro n'a pas besoin d'être ouverte. L'assistant démarre son propre processus ReciPro (sans fenêtre) et l'arrête à la fin de la session.
- Il s'agit d'un **aperçu**. Il couvre les structures cristallines et leur géométrie, l'indexation des clichés de taches, les angles d'un porte-objet double inclinaison, la diffraction des poudres et les calculs **SAED, CBED, STEM (BF, ABF, ADF) et HRTEM** (méthode des ondes de Bloch), pour les cristaux de la base **AMCSD** intégrée (environ 22 000 enregistrements) et pour **vos propres fichiers CIF**. Les outils sont énumérés dans le tableau ci-dessous.

---

## Exemple

Demandez simplement à l'assistant, par exemple :

> Montre le cliché SAED dynamique du quartz selon [0001] à 200 kV, et l'évolution des intensités avec l'épaisseur de 10 à 200 nm.

L'assistant trouve le cristal, lance le calcul, attend sa fin et affiche deux figures et un résumé. Le calcul lui-même dure environ une seconde.

![Cliché SAED du quartz selon [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensités en fonction de l'épaisseur](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Les réflexions dont les intensités coïncident à toutes les épaisseurs (équivalentes par symétrie) sont tracées comme une seule courbe ; l'étiquette indique combien la partagent (par ex. ×6).
- L'intensité est |ψg|² à la face de sortie pour une onde incidente d'amplitude unité. Elle n'est pas normalisée par épaisseur.
- L'assistant transmet aussi des **remarques (notes)** : l'enregistrement et les conditions utilisés et les valeurs par défaut complétées. Pour le quartz, par exemple, la forme droite est utilisée, sauf si vous demandez le quartz gauche.

---

## Enregistrer ReciPro auprès d'un assistant

### Enregistrement dans la fenêtre

Quittez l’assistant. Dans ReciPro, ouvrez **Options → Intégration de l’IA (MCP)…** ou lancez `ReciPro.exe --mcp-setup`. Cliquez sur **Enregistrer**, vérifiez les chemins, puis cliquez sur **Appliquer**. Redémarrez l’assistant. Si vous déplacez ReciPro, choisissez **Mettre à jour**. Si l’enregistrement ne contient aucun paramètre supplémentaire, choisissez **Supprimer** pour le retirer.

### Configuration manuelle

Enregistrez une fois le chemin de `ReciPro.exe` avec l'argument `--mcp`. Avec l'installateur (MSI), le chemin est

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Avec le ZIP portable, utilisez le dossier où vous l'avez extrait. Si ce dossier se trouve dans OneDrive (par exemple sur le Bureau), cliquez dessus avec le bouton droit et choisissez **Toujours conserver sur cet appareil**. Sinon, la base de données cristallines fournie peut n'être conservée qu'en ligne, et la première recherche de cristal peut attendre le téléchargement ou échouer.

### Claude Code

Dans PowerShell :

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

Dans PowerShell :

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Ouvrez **Settings → Developer → Edit Config** et ajoutez ReciPro dans `mcpServers` de `claude_desktop_config.json` (remplacez `<you>` par votre nom d'utilisateur ; en JSON les barres obliques inverses sont doublées). Redémarrez Claude Desktop.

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

Les autres clients MCP fonctionnent de la même façon : la commande est `ReciPro.exe` et le seul argument est `--mcp` (transport stdio).

---

## Ce que l'assistant peut appeler

| Outil | Rôle |
|-------|------|
| `resolve_crystal` | Trouve un cristal et renvoie un `crystal_id` : les cristaux standard par leur nom (anglais ou japonais, par ex. "quartz", "石英"), et toute la base AMCSD intégrée (environ 22 000 enregistrements) par nom de minéral anglais ("corundum"), formule chimique ("Mg2SiO4") ou numéro d'enregistrement ("amcsd:0000501"). |
| `search_crystals` | Compte et liste les enregistrements de la base AMCSD fournie qui remplissent les conditions données : éléments de la formule chimique (tous, au moins un, aucun, seulement ceux-ci), partie du nom du minéral, groupe d'espace ou système cristallin, température et pression de l'étude, et un groupe déterminé à partir des coordonnées atomiques (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄, ou un atome central ayant un nombre donné de voisins dans un rayon donné). Pour un groupe prédéfini, on peut aussi demander s'il est isolé ou partage de l'oxygène avec d'autres (par ex. PO₄ par rapport à P₂O₇) et, pour SiO₄, la classe de silicate (nésosilicate, sorosilicate, cyclosilicate, inosilicate, phyllosilicate, tectosilicate) d'après la topologie du réseau de Si et d'Al tétraédrique (ou de Si seul) ; cette classe géométrique peut différer des classifications usuelles comme celle de Strunz. On peut aussi filtrer par des mots de la référence (auteurs, revue, titre), l'année de publication, le nombre d'éléments, les paramètres de maille (avec une tolérance, éventuellement dans n'importe quel ordre des axes) et la densité, ainsi que par des distances interréticulaires (valeurs d) comparées aux raies fortes enregistrées (meilleures correspondances en premier) ; `one_per_name` garde un enregistrement par nom. Renvoie le nombre d'enregistrements et de noms distincts (pas le nombre d'espèces minérales), par ex. pour « combien de carbonates la base contient-elle ? » ; avec `limit` = 0, seulement les nombres. Pour un calcul, passez un enregistrement à `resolve_crystal`. Répond dans le même appel ; la première recherche avec un groupe prend quelques secondes. |
| `import_input` | Lit une structure cristalline dans un fichier CIF de votre ordinateur (chemin complet) et renvoie un `crystal_id` pour les autres outils. Ce qu'il renvoie sur le cristal dépend du réglage de confidentialité ci-dessous. |
| `list_imported_crystals` | Liste les cristaux lus depuis vos propres fichiers, y compris lors de sessions précédentes, avec leur `crystal_id` (ce qui est montré suit le réglage de confidentialité ci-dessous). |
| `forget_imported_crystal` | Supprime la copie d'un tel cristal que ReciPro conserve pour les sessions suivantes. Les résultats déjà calculés sont conservés. |
| `crystal_structure` | Renvoie la maille, le groupe d'espace et les sites atomiques (coordonnées, occupation, lettre de Wyckoff, symétrie de site, paramètres de déplacement), et enregistre la structure dans un fichier CIF. |
| `crystal_geometry` | Pour des plans (hkl) et des directions [uvw] : distances interréticulaires, angles de Bragg, réflexions interdites, plans et directions équivalents, facteurs de structure (électrons et rayons X), les angles entre eux et les axes de zone. Les cristaux décrits en axes hexagonaux (a = b, γ = 120°) acceptent aussi quatre indices. Répond immédiatement. |
| `index_spot_pattern` | Indexe un cliché de taches mesuré et classe les phases candidates : à partir des distances interréticulaires de deux taches et de l'angle entre elles, renvoie pour chaque cristal les axes de zone et indices candidats avec un score, et classe les cristaux selon l'accord géométrique. Répond immédiatement. |
| `holder_tilt` | Guide du porte-objet à double inclinaison : à partir de deux taches du cliché actuel d'indices connus avec leurs directions à l'écran (ou de la matrice de rotation de `simulate_saed`) et des inclinaisons actuelles, renvoie les Tilt X et Tilt Y qui amènent un axe de zone cible (et ses axes équivalents) le long du faisceau, chacun avec jusqu'à deux réflexions de contrôle et leur position attendue, pour confirmer l'arrivée ; sans cible, les axes de zone d'indices faibles accessibles, le plus proche d'abord. Les réglages suivent la fenêtre Simulation du porte-objet MET. Répond immédiatement. |
| `powder_pattern` | Pics de diffraction sur poudre (polycristal) pour les rayons X (une raie caractéristique comme CuKa1, une énergie ou une longueur d'onde), les neutrons ou les électrons : distance interréticulaire, 2θ, intensité relative, multiplicité et les réflexions de chaque pic, dans un domaine de 2θ ou de d. Intensités cinématiques avec le facteur de Lorentz-polarisation et la diffusion anomale pour les rayons X. Pour les cristaux issus de fichiers de l'utilisateur, seulement positions, indices et multiplicités, sauf si tout est autorisé. Répond immédiatement. |
| `stereonet` | Projection stéréographique (canevas). Projette les pôles des plans (hkl) et les directions [uvw] sur un canevas de Wulff (conforme, par défaut) ou de Schmidt (équivalent), et renvoie la figure et les coordonnées. On choisit le centre (une direction ou une normale de plan ; par défaut [001]) et le haut (par défaut, l'axe c projeté sur la figure, ou l'axe b si le centre est selon c). Il peut ajouter les plans et directions équivalents, tracer tous les plans (ou directions) jusqu'à une limite d'indice en projection standard, tracer des cercles de zone (les plans de la zone s'y trouvent) et des traces de plans, et montrer les pôles de l'hémisphère opposé (symboles creux). Renvoie aussi les angles entre les pôles demandés. Les cristaux hexagonaux acceptent et affichent la notation à quatre indices. Répond immédiatement. |
| `kikuchi_map` | Carte de Kikuchi autour d'un axe de zone. Trace les bandes de Kikuchi (paires de lignes ±g, de largeur 2θ_B) et les axes de zone voisins en vue gnomonique (les traces des plans sont droites, les bords des bandes courbes) jusqu'à 40° du centre au milieu de chaque côté, et renvoie la figure, la géométrie des bandes et des axes de zone, et la matrice de rotation qu'accepte `holder_tilt`. Pour chaque axe de zone, il donne l'angle et la direction depuis le centre et, s'il partage un plan avec le centre, la bande le long de laquelle incliner. Les bandes sont choisies par le facteur de structure cinématique (ou par le seul réseau et groupe d'espace) ; le contraste clair-sombre des bandes réelles (dynamique) n'est pas calculé. Les cristaux hexagonaux utilisent la notation à quatre indices. Répond immédiatement. |
| `electron_trajectory` | Trajectoires d'électrons dans un MEB (Monte Carlo, même modèle que la fenêtre des trajectoires d'électrons). Envoie des électrons (5 000 par défaut) dans un échantillon plan et épais de la composition et de la densité du cristal, à 5–30 kV (20 par défaut) et sous une inclinaison de 0 à 80° (0 par défaut), et renvoie la profondeur de pénétration (point le plus profond de chaque électron), la profondeur et l'étendue latérale de la perte d'énergie (le volume d'interaction) et les électrons rétrodiffusés (coefficient avec intervalle à 95 %, énergies, profondeur atteinte), chacun aux points 50, 90 et 95 %, avec une figure des trajectoires et la portée de Kanaya–Okayama pour comparaison. Tirage aléatoire : les valeurs varient légèrement d'une exécution à l'autre. Répond immédiatement (environ une seconde). |
| `simulate_saed` | Lance un calcul SAED dynamique : axe de zone (trois ou quatre indices, par ex. [0001]), tension d'accélération (200 kV par défaut), nombre de faisceaux (240 par défaut) et une épaisseur ou une série (début, fin, pas ; jusqu'à 1001 points). Avec `model` = `kinematical`, il donne à la place le carré des facteurs de structure des réflexions de la zone de Laue d'ordre zéro (sans dépendance en épaisseur). |
| `simulate_cbed` | Lance un calcul CBED dynamique (méthode des ondes de Bloch, une solution par direction incidente) : axe de zone, tension d'accélération, demi-angle de convergence (6 mrad par défaut), pas angulaire des pixels du disque (0,1 mrad par défaut), nombre de faisceaux (64 par défaut) et une épaisseur ou une série (jusqu'à 41 points). Renvoie le cliché, le disque 000 à chaque épaisseur et tous les disques sous forme numérique. |
| `simulate_stem` | Lance un calcul d'image STEM (méthode des ondes de Bloch, diffusion élastique plus diffusion diffuse thermique) avec un détecteur BF, ABF, LAADF ou HAADF (`detector` : 0–5, 12–24, 26–60, 80–250 mrad) ou des angles quelconques (`detector_mrad`). L'épaisseur et la défocalisation peuvent chacune être une série, si bien qu'une carte épaisseur–défocalisation est un seul calcul ; on peut donner Cs, Cc avec la dispersion en énergie, et la taille de source. Les valeurs par défaut forment un préréglage nommé (stem-261219) : HAADF, convergence 25 mrad, sonde corrigée idéale, 20 nm et un champ de 2 nm à 0,01 nm par pixel. L'intensité est la fraction des électrons incidents qui atteignent le détecteur ; pour BF et ABF, la valeur sans échantillon (vide) est aussi donnée. Les fiches sans paramètres de déplacement sont refusées lorsque tout le détecteur est hors du cône de la sonde (LAADF et HAADF avec la convergence par défaut) ; sinon, elles sont calculées comme un réseau statique, avec une note. `method` choisit la [méthode de calcul](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) : `auto` (par défaut), `shared_matrix` (avec `elastic_limit_mrad`, jusqu'à 250, et `holz_layers`) ou `per_direction` (avec `beams`, 80 par défaut). |
| `simulate_hrtem` | Lance un calcul d'image HRTEM (onde de sortie par la méthode des ondes de Bloch, puis la lentille objectif : aberration sphérique, défocalisation, diaphragme objectif et cohérence partielle ; le même calcul que la fenêtre HRTEM). Les valeurs par défaut forment un préréglage nommé (hrtem-261211, fondé sur les valeurs optiques par défaut de la fenêtre) : Cs 1 mm, Cc 1,4 mm, dispersion en énergie 0,8 eV, diaphragme objectif 12 mrad, défocalisation de Scherzer, 80 faisceaux, 20 nm et un champ de 2 nm à 0,01 nm par pixel. L'épaisseur et la défocalisation sont chacune une valeur ou une série, si bien qu'une carte épaisseur-défocalisation (jusqu'à 64 images) tient en un appel. Renvoie aussi la défocalisation de Scherzer, la résolution ponctuelle et la limite d'information. L'intensité est relative au faisceau incident (1). |
| `job_status` | Indique l'avancement d'un calcul. |
| `job_list` | Énumère les calculs conservés sur cet ordinateur, du plus récent au plus ancien, y compris ceux des sessions précédentes, ou seulement ceux en attente ou en cours. Pour afficher la page suivante, indiquez dans `offset` le nombre de calculs déjà affichés. |
| `job_cancel` | Annule un calcul. |
| `job_result` | Renvoie les figures, le résumé et le tableau d'un calcul terminé. |
| `show_result` | Ouvre un calcul terminé (SAED, CBED, STEM, HRTEM) dans une fenêtre de ReciPro avec son cristal, son orientation et ses conditions, pour que vous puissiez l'examiner et continuer là. Le HRTEM est calculé immédiatement ; le STEM attend que vous cliquiez sur Simulate ; pour le CBED, seuls le cristal et l'orientation sont repris. Les réglages que le calcul ne fixe pas gardent vos dernières valeurs ; si la fenêtre ne peut pas prendre une valeur exactement, elle le signale. |

Conservez le `job_id`. Les calculs en attente et en cours se poursuivent dans un processus distinct après une déconnexion normale. Après reconnexion au même dossier de résultats, utilisez cet identifiant avec `job_status`, `job_cancel` ou `job_result`. La règle `return_policy` en vigueur s’applique à chaque requête. Si le client arrête aussi le processus de calcul ou si l’ordinateur redémarre, relancez le calcul. Si vous n'avez plus l'identifiant, demandez à l'assistant la liste des calculs (`job_list`). SAED et HRTEM passent dans une file et CBED et STEM dans une autre, un seul calcul à la fois dans chacune : un long calcul STEM ne retarde donc pas un cliché SAED. Un calcul en attente indique celui qu'il attend, et vous pouvez annuler ce dernier.

**Cristaux** : les cristaux standard quartz (droit par défaut ; gauche sur demande) et silicium, ainsi que chaque enregistrement de la base AMCSD intégrée. Lorsqu'une phase compte de nombreux enregistrements, ReciPro en recommande un (une structure mesurée proche des conditions ambiantes, ou d'une température ou pression indiquée, avec paramètres de déplacement) et liste les autres ; une formule à plusieurs phases, comme SiO2, donne un candidat par phase parmi lesquels choisir. Chaque réponse indique l'enregistrement (numéro AMCSD), la référence bibliographique et les conditions. Si un enregistrement n'a pas de paramètres de déplacement (facteurs de Debye–Waller), il est signalé que B = 0 est utilisé. Vos propres cristaux se lisent depuis des fichiers CIF avec `import_input` (voir ci-dessous).

Une entrée erronée n'est pas devinée : un axe de zone invalide, un plan « vers le haut » hors de la zone ou une série d'épaisseurs dont le pas ne divise pas l'intervalle revient comme une erreur indiquant le champ et une suggestion, et l'assistant peut la corriger.

---

## Vos propres cristaux (CIF) et confidentialité

Donnez à l'assistant le chemin complet d'un fichier CIF, par exemple :

> Lis C:\Users\me\Desktop\sample.cif et montre son cliché SAED selon [110].

`import_input` lit le fichier et renvoie un `crystal_id` accepté par tous les calculs. Les chemins réseau ne sont pas lus. Si le fichier contient plusieurs blocs de données, celui qui a la maille et les sites atomiques est utilisé, ou vous indiquez lequel. Les charges des types atomiques (comme Fe3+) ne sont pas utilisées : chaque atome est calculé comme neutre.

ReciPro conserve une copie du bloc de données lu dans `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`, de sorte que le `crystal_id` fonctionne aussi lors des sessions suivantes, même si le fichier a été déplacé. Demandez à l'assistant de les lister (`list_imported_crystals`) ou d'en oublier un (`forget_imported_crystal`) ; supprimer le dossier les oublie tous.

Les résultats calculés à partir de vos propres fichiers sont **privés** : ReciPro les enregistre sur votre ordinateur et ne renvoie à l'assistant que ce que le réglage autorise. Le réglage est `return_policy` dans `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (créez le fichier s'il n'existe pas). L'assistant ne peut pas le modifier.

| `return_policy` | Ce que l'assistant reçoit sur vos propres cristaux |
|------|--------------|
| `by_origin` (par défaut) | Formule, groupe d'espace et maille, ainsi que les conditions et tailles des calculs. Ni coordonnées atomiques, ni figures, tableaux ou intensités. La géométrie fixée par la maille et le groupe d'espace (`crystal_geometry` sans facteurs de structure, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` sans figure ni intensités, `powder_pattern` sans intensités) est aussi renvoyée. Les valeurs d'`electron_trajectory`, fixées par la seule composition et la densité, sont aussi renvoyées. |
| `strict` | Seulement le `crystal_id`, le nombre de sites atomiques, la présence ou non de paramètres de déplacement et les codes des notes. |
| `all` | Tout, comme pour les cristaux publics. |

```json
{ "return_policy": "strict" }
```

Quel que soit le réglage, les fichiers de chaque calcul sont enregistrés dans le dossier des résultats ci-dessous ; vous pouvez les ouvrir vous-même.

Si un calcul à partir de votre propre fichier échoue, l'assistant ne reçoit que le code de l'erreur (sauf avec le réglage `all`) ; le message complet se trouve dans `error.json`, dans le dossier de la tâche. Si `settings.json` ne peut pas être lu ou contient une valeur inconnue, `strict` est utilisé.

---

## Où les résultats sont enregistrés

Chaque calcul est enregistré sur votre ordinateur dans

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| Fichier | Contenu |
|---------|---------|
| `pattern.png` | Cliché de diffraction à la dernière épaisseur de la série |
| `thickness_curves.png` | Intensités en fonction de l'épaisseur |
| `reflections.csv` | Chaque réflexion à chaque épaisseur : h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, épaisseur, intensité |
| `bright_field.png` | CBED : le disque 000 (champ clair) à chaque épaisseur |
| `disks.csv`, `disks.npy` | CBED : intensités moyennées sur chaque disque, pour tous les disques et toutes les épaisseurs ; tous les pixels des disques en tableau NumPy |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png` ; `stem.png` pour d'autres angles), `components.png` | STEM : l'image à chaque épaisseur et défocalisation, sur une échelle d'intensité commune ; parts totale, élastique et TDS |
| `haadf.npy` (nommé de même), `series.csv` | STEM : les images en tableau NumPy ; moyenne, minimum, maximum, contraste et part TDS à chaque épaisseur et défocalisation |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM : les images (si l'épaisseur et la défocalisation varient : lignes épaisseurs, colonnes défocalisations) ; les images sous forme de tableau NumPy [épaisseur, défocalisation, ligne, colonne] ; moyenne, minimum, maximum et contraste de chaque image |
| `show_*.cif`, `show_*.mcr` | Écrits par `show_result` : le cristal et la macro qui prépare la fenêtre de ReciPro |
| `manifest.json` | Trace du calcul : version de ReciPro, bibliothèque native, conditions demandées et utilisées, définitions des grandeurs et empreintes (hash) des fichiers |

---

## Remarques

- **Ce qui est envoyé à l'IA** : les figures, résumés et tableaux renvoyés par ReciPro sont transmis au modèle de l'assistant, qui fonctionne généralement dans le cloud. Pour les résultats calculés à partir de vos propres fichiers, ce qui est renvoyé dépend du réglage de confidentialité (voir ci-dessus).
- **Mises à jour** : l'assistant démarre toujours le `ReciPro.exe` du chemin enregistré ; après une mise à jour de ReciPro, la session suivante utilise la nouvelle version. Fermez la session de l'assistant avant la mise à jour, car le fichier peut être en cours d'utilisation. Si vous déplacez le dossier portable, enregistrez le nouveau chemin.
- Les calculs s'exécutent un par un avec une priorité de processus inférieure à la normale, afin que l'ordinateur reste réactif.
- Pour vérifier l'enregistrement, demandez à l'assistant de lister les outils de `recipro`. S'il ne parvient pas à démarrer ReciPro, vérifiez d'abord le chemin ; les messages de ReciPro apparaissent dans le journal MCP du client (stderr).

---

## Voir aussi

- [20. Macro](index.md)
- [20.3. Contrôle externe (ligne de commande et tube nommé)](3-external-control.md)
- [7.1. Simulation SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulation CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. Simulation STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Annexe A3.1. Calcul dynamique](../appendix/a3-bloch-wave/calculation.md)
