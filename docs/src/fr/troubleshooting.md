# Dépannage

Problèmes courants et solutions. Beaucoup des entrées proviennent de questions et de rapports de bogues sur le [suivi des problèmes GitHub](https://github.com/seto77/ReciPro/issues).

> **La plupart des problèmes se résolvent simplement en effectuant une mise à jour vers la [dernière version](https://github.com/seto77/ReciPro/releases/latest).**

---

## Démarrage et lancement

### Symptôme : Le processus s'exécute mais aucune fenêtre n'apparaît

**Cause** : La fenêtre s'est ouverte hors de l'écran, généralement après un changement de moniteur ou de mise à l'échelle de l'affichage. (Issues [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Solution** :

1. Ouvrez le **Gestionnaire des tâches**.
2. Trouvez **ReciPro** dans la liste des processus.
3. Cliquez dessus avec le bouton droit et choisissez **Agrandir**.

La fenêtre sera ramenée sur votre écran principal. **Basculer vers**, **Mettre au premier plan** et **Réduire** n'aident *pas*.

### Symptôme : ReciPro ne démarre pas, plante ou se bloque au démarrage

**Cause** : Le plus souvent, l'initialisation d'OpenGL échoue, ou une valeur de réglage est corrompue.

**Solution** (à essayer dans l'ordre) :

1. **Désactiver OpenGL** : maintenez la touche **Ctrl** enfoncée pendant le lancement de ReciPro.
2. **Réinitialiser les paramètres** : si ReciPro démarre, choisissez **Options ▸ Réinitialiser les réglages du registre à la fermeture (effectif après redémarrage)** et redémarrez ; les macros enregistrées sont conservées. S'il ne démarre pas, supprimez la clé `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` dans l'éditeur du Registre. **Cela supprime aussi les macros enregistrées.**
3. **Réinstallation propre** : désinstallez ReciPro, supprimez les dossiers suivants s'ils sont présents (`<user>` est le nom de votre compte), puis réinstallez :
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Mettez à jour** vers la dernière version.

Si rien de tout cela n'aide, veuillez [ouvrir un issue](https://github.com/seto77/ReciPro/issues) avec les détails de votre PC (CPU, GPU, version de Windows).

---

## Problèmes OpenGL

### Symptôme : Écran noir ou plantage au démarrage

**Cause** : GPU incompatible ou environnement de bureau à distance.

**Solution** :

- Pour désactiver OpenGL pour ce lancement seulement, maintenez **Ctrl** enfoncé au démarrage de ReciPro.
- Pour le désactiver durablement, cochez **Options ▸ Désactiver tout le rendu OpenGL (redémarrage requis)** et redémarrez ReciPro.

Tant qu'OpenGL est désactivé, les boutons **Visualiseur de structure** et **Géométrie de rotation** sont indisponibles, et les axes 3D de la fenêtre principale ainsi que les vues 3D des autres fenêtres ne sont pas affichés.

### Symptôme : Un GPU intégré ou ancien (Intel/AMD) ne parvient pas à effectuer le rendu

**Solution** : Mettez à jour ReciPro et les pilotes de votre GPU vers les dernières versions. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### Symptôme : Mauvaise qualité de rendu

**Solution** : Mettez à jour les pilotes de votre GPU. OpenGL 1.3 est le minimum ; un GPU dédié prenant en charge OpenGL 4.3 est recommandé (voir [Configuration requise](index.md)).

---

## .NET Runtime

### Symptôme : L'application ne démarre pas

**Cause** : Le **.NET Desktop Runtime 11.0** requis n'est pas installé (lorsque ReciPro a été installé avec le MSI). (Issues [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Solution** : Téléchargez-le et installez-le depuis <https://dotnet.microsoft.com/download/dotnet/11.0> (choisissez le **Desktop Runtime**, x64 pour la plupart des PC).

---

## Installation

### Symptôme : Installer ou désinstaller sans droits d'administrateur

**Note** : Les droits d'administrateur ne sont pas requis. Les raccourcis et les fichiers propres à l'utilisateur sont placés dans vos propres dossiers utilisateur (par ex. `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` et le Bureau). (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Affichage et mise en page

### Symptôme : Des boutons ou des panneaux sont coupés / masqués, ou la mise en page semble cassée

**Solution** : Mettez à jour vers la dernière version. (Issues [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

Si une fenêtre s'y affiche encore mal, les opérations suivantes peuvent révéler les contrôles masqués. Signalez-le dans les [Issues](https://github.com/seto77/ReciPro/issues) en indiquant le nom de la fenêtre et la mise à l'échelle de votre affichage.

- Réglez la **mise à l'échelle de l'affichage** Windows **sur 100 %**.
- **Redimensionnez la fenêtre** (par ex. réduisez-la verticalement).

---

## Calculs dynamiques

### Symptôme : Très lent ou mémoire insuffisante

**Cause** : Trop d'ondes de Bloch ou une image trop grande.

**Solution** :

- En STEM avec **Matrice commune**, réglez **Résolution angulaire** sur **Auto** et décochez **Calculer les cartes EDX** si vous n'avez pas besoin de ces cartes. Vérifiez aussi que le demi-angle de convergence, l'angle externe du détecteur et l'épaisseur de l'échantillon ne sont pas plus grands que nécessaire.
- En STEM avec **Par direction** ou en HRTEM, réduisez le nombre d'**Ondes**. Commencez par une faible valeur et augmentez-la jusqu'à stabilisation de l'image ou des intensités. Le calcul STEM peut nécessiter plus de 1000 ondes.
- En STEM, réduisez le nombre de pixels de l'image dans **Taille (L×H)**.
- Fermez les autres applications gourmandes en mémoire

### Symptôme : L'image HAADF-STEM est noire

**Cause** : Les facteurs de température atomiques (B) sont réglés à zéro.

**Solution** : L'intensité TDS nécessite des facteurs de température non nuls. Saisissez les valeurs connues (par ex. de la littérature). Si les valeurs sont inconnues, B ≈ 0.5 Å² peut servir pour un calcul d'essai.

---

## Simulateur de diffraction {#diffraction-simulator}

### Symptôme : Le diagramme de diffraction est vide / rien n'est dessiné

**Cause** : Habituellement, la vue est trop zoomée, ou l'énergie de l'onde incidente est hors plage. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**Solution** :

- **Cliquez avec le bouton droit** dans la zone de dessin principale, ou tournez la molette vers vous, pour dézoomer (voir [21. Raccourcis clavier et souris](21-shortcuts.md)).
- Vérifiez l'énergie de l'onde incidente dans le panneau **Source d'onde** à droite : rayons X ≈ 1–100 keV, électrons ≈ 10–1000 keV sont appropriés.

---

## Entrées/sorties de fichiers

### Symptôme : Le fichier CIF ne se charge pas

**Solution** :

- Vérifiez que le fichier CIF est bien formé (certaines extensions CIF non standard peuvent ne pas être prises en charge)
- Essayez de glisser-déposer le fichier sur la zone **Informations sur le cristal**

### Symptôme : Le fichier dm3/dm4 ne se charge pas, ou "unable to cast … 'System.Single' to 'System.Double'"

**Solution** : Mettez à jour vers la dernière version. Si un fichier ne se charge toujours pas, veuillez [l'envoyer](https://github.com/seto77/ReciPro/issues) afin que sa prise en charge puisse être ajoutée. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### Symptôme : Le fichier dm3/dm4 affiche une échelle incorrecte

**Solution** : ReciPro lit la calibration dans les métadonnées intégrées. Vérifiez-la dans Digital Micrograph ; si elle est incorrecte, réglez manuellement la taille de pixel et, si nécessaire, la longueur de caméra dans le panneau Optics.

---

## Foire aux questions

### Existe-t-il une version Mac (ou Linux) ? {#mac-linux}

Il n'existe pas de version officielle Mac ou Linux. ReciPro dépend du **.NET Desktop Runtime**, qui ne fonctionne actuellement que sous Windows. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

Comme voie non officielle, il a été rapporté que le **win-x64 portable ZIP** ([page des releases](https://github.com/seto77/ReciPro/releases/latest)) s'exécute sous macOS (Apple Silicon) en utilisant le wrapper Wine **Sikarugir** combiné au pilote OpenGL **Mesa3D** — sans licence Windows ni machine virtuelle requise. Un guide d'installation publié par un utilisateur est disponible à l'adresse <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. Cette configuration n'est ni officiellement prise en charge ni entièrement vérifiée.

**Corriger les symboles déformés (Å, exposants, flèches) :** Les polices Windows que ReciPro utilise normalement sont absentes de l'environnement Wine. Une fois les polices suivantes installées, ReciPro les utilise automatiquement.

1. Téléchargez **DejaVu Sans** / **DejaVu Serif** et, pour l'interface japonaise, **Noto Sans CJK JP** (ou **Noto Sans JP**).
2. Copiez les fichiers `.ttf`/`.otf` dans le dossier de polices du préfixe Wine (`…/drive_c/windows/Fonts/` à l'intérieur du wrapper Sikarugir), puis relancez ReciPro. (`winetricks` peut aussi en installer certaines.)

**Limitations et perspectives :**

- Le ZIP **win-arm64** ne s'exécute **pas** sur les Mac, même sur Apple Silicon : les builds Wine actuels pour macOS exécutent les binaires Windows x86_64 via Rosetta 2.
- Apple supprime progressivement Rosetta 2. macOS 27 (automne 2026) est annoncé comme la dernière version avec une prise en charge complète de Rosetta 2, de sorte que cette voie devrait cesser de fonctionner à partir de macOS 28 (automne 2027).

### ReciPro fonctionne-t-il sous Windows on ARM (ARM64) ? {#windows-on-arm}

Oui — il existe deux voies :

- **Paquet ARM64 natif (expérimental, recommandé)** : le paquet portable `ReciPro-v.X_arm64.zip` est publié sur la [page des releases](https://github.com/seto77/ReciPro/releases/latest). Extrayez-le dans un dossier accessible en écriture par l'utilisateur et exécutez `ReciPro.exe` (le .NET Runtime est inclus). Si Windows bloque le ZIP téléchargé, cliquez dessus avec le bouton droit → **Propriétés** → cochez **Débloquer** → **OK** *avant* d'extraire (ou exécutez `Unblock-File .\ReciPro-*arm64.zip` dans PowerShell). Les détails se trouvent dans le fichier `README-PORTABLE.txt` fourni.
- **Paquet x64 sous émulation** : le programme d'installation MSI classique (nécessite le .NET Desktop Runtime x64) et le ZIP portable win-x64 (runtime inclus) s'exécutent également. Les calculs intensifs prennent plus de temps qu'avec la version native. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

Remarques sur le paquet ARM64 natif :

- Dans des cas de validation représentatifs, les calculs dynamiques ont correspondu au build x64 dans la tolérance en virgule flottante.
- Les vues 3D sont nettement plus lentes que sur un PC équipé d'un pilote OpenGL natif, car Windows on ARM ne fournit OpenGL que par une couche de traduction vers Direct3D 12. Dans le visualiseur de structure, conservez pour **Mode de transparence** le réglage par défaut **Approximatif (Z depth sorting, OpenGL 4.1+)** ; **Haute qualité (per-pixel linked list, OpenGL 4.3+)** est particulièrement lent.
- Si les vues 3D ne démarrent pas, installez « OpenCL, OpenGL, and Vulkan Compatibility Pack » depuis le Microsoft Store.

---

## Signaler des bogues

Signalez les problèmes sur <https://github.com/seto77/ReciPro/issues> en indiquant le numéro de version de ReciPro, les étapes pour reproduire le problème et les éventuels messages d'erreur ou captures d'écran.
