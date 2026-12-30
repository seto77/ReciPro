# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/fr/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | **Français** | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**Logiciel Windows libre et gratuit pour la cristallographie et la microscopie électronique.**

Choisissez un cristal et faites-le tourner à la souris : la structure 3D, le stéréonet et le cliché de diffraction suivent en temps réel. Pour ce même cristal, ReciPro simule les images et clichés SAED, CBED, HRTEM, STEM, STEM-EDX et EBSD par la théorie dynamique (ondes de Bloch). Il indexe aussi vos clichés SAED et EBSD expérimentaux.

### [⬇ Télécharger](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Manuel](https://seto77.github.io/ReciPro/fr/) &nbsp;·&nbsp; [🆕 Notes de version](https://seto77.github.io/ReciPro/fr/release-notes/) &nbsp;·&nbsp; [📝 Citation](#citation)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="Structure 3D">](https://seto77.github.io/ReciPro/fr/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + bandes de Kikuchi">](https://seto77.github.io/ReciPro/fr/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/fr/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **Structure 3D**<br>spinelle | **SAED + bandes de Kikuchi**<br>spinelle [111] | **CBED**<br>silicium [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="Carte STEM-EDX">](https://seto77.github.io/ReciPro/fr/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/fr/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Diagrammes de groupes d’espace">](https://seto77.github.io/ReciPro/fr/2-symmetry-information/) |
| **Carte STEM-EDX**<br>Al-K, spinelle [110] | **EBSD**<br>spinelle, 20 kV | **Diagrammes de groupes d’espace**<br>*P*4₂/*mnm* |

## Nouveautés 2026

* **Utiliser ReciPro depuis un assistant IA** (version préliminaire). Enregistrez ReciPro auprès de Claude, ChatGPT (Codex) ou Google Antigravity, puis formulez votre demande en langage courant : *« Calcule le cliché SAED dynamique du quartz selon [0001] à 200 kV pour des épaisseurs de 10 à 200 nm. »* Le calcul s’effectue sur votre PC. [Configuration](https://seto77.github.io/ReciPro/fr/20-macro/4-ai-mcp/)
* **Indexer vos propres clichés EBSD.** Chargez un cliché expérimental, recherchez l’orientation, étalonnez automatiquement la géométrie du détecteur et comparez le cliché à une simulation dynamique. [EBSD](https://seto77.github.io/ReciPro/fr/12-ebsd-simulation/)
* **Cartes élémentaires STEM-EDX** pour les couches K, L et M, calculées en même temps que l’image STEM. Selon les axes de zone de bas indices, une nouvelle méthode STEM (*Matrice commune*) évite l’interpolation entre les directions d’incidence. [STEM](https://seto77.github.io/ReciPro/fr/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (version préliminaire). Calculez comment le rendement de rayons X de chaque site atomique varie avec l’inclinaison du cristal, pour déterminer quel site occupe un dopant. [ALCHEMI](https://seto77.github.io/ReciPro/fr/7-diffraction-simulator/4-alchemi-simulation/)
* **Diagrammes de groupes d’espace et relations groupe–sous-groupe.** Tracez les éléments de symétrie comme dans les *International Tables* Vol. A ou directement sur la structure 3D, et parcourez sous-groupes et supergroupes dans des arbres de Bärnighausen. [Symétrie](https://seto77.github.io/ReciPro/fr/2-symmetry-information/)
* **Plus simple à utiliser, plus facile à publier.** 11 langues, mode sombre, paquets natifs pour Windows on Arm, figures en SVG et PDF, modèles 3D en 3MF, STL et GLB.

Toutes les modifications figurent dans les [notes de version](https://seto77.github.io/ReciPro/fr/release-notes/).

## Ce que vous pouvez faire

| Objectif | Ce que propose ReciPro |
|---|---|
| **Trouver un cristal** | Plus de 21 000 structures (AMCSD) incluses et consultables hors ligne ; environ 535 000 autres (COD) en téléchargement facultatif ; import CIF et AMC. [Base de données](https://seto77.github.io/ReciPro/fr/1-crystal-database/) |
| **Observer une structure** | Atomes, liaisons, polyèdres, plans réticulaires, formes cristallines et éléments de symétrie en 3D ; vidéos de rotation. [Visualiseur de structure](https://seto77.github.io/ReciPro/fr/5-structure-viewer/) |
| **Étudier la symétrie** | Les 230 groupes d’espace dans 530 descriptions : positions de Wyckoff, règles d’extinction, conversion entre descriptions, sous-groupes et supergroupes. [Symétrie](https://seto77.github.io/ReciPro/fr/2-symmetry-information/) |
| **Représenter directions et plans** | Canevas de Wulff et de Schmidt avec grands cercles, export en graphiques vectoriels. [Stéréonet](https://seto77.github.io/ReciPro/fr/6-stereonet/) |
| **Simuler la diffraction** | Électrons : SAED, précession (PED), CBED, LACBED, bandes de Kikuchi. Rayons X et neutrons : clichés de monocristal et anneaux de Debye ; chambre de précession et Laue en retour pour les rayons X. [Simulateur de diffraction](https://seto77.github.io/ReciPro/fr/7-diffraction-simulator/) |
| **Simuler des images TEM et STEM** | HRTEM avec imagerie linéaire ou non linéaire (TCC) ; STEM en BF, ABF, LAADF et HAADF ; STEM-EDX ; séries en épaisseur et en défocalisation. [HRTEM](https://seto77.github.io/ReciPro/fr/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/fr/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Simuler les signaux du MEB** | Clichés EBSD pondérés par les distributions Monte-Carlo des électrons rétrodiffusés ; trajectoires électroniques. [EBSD](https://seto77.github.io/ReciPro/fr/12-ebsd-simulation/), [Trajectoires](https://seto77.github.io/ReciPro/fr/8-electron-trajectory/) |
| **Indexer des clichés expérimentaux** | Images SAED (TIFF, DM3/DM4, etc.) avec détection et ajustement automatiques des taches ; clichés EBSD par recherche Radon ou par dictionnaire. [Spot ID](https://seto77.github.io/ReciPro/fr/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/fr/12-ebsd-simulation/) |
| **Préparer une inclinaison** | Angles du goniomètre ou du porte-objet double inclinaison qui amènent un axe de zone sur le faisceau. [Géométrie de rotation](https://seto77.github.io/ReciPro/fr/4-rotation-geometry/) |
| **Consulter les données de diffusion** | Facteurs de diffusion, absorption, fluorescence et pouvoir d’arrêt pour les rayons X, les électrons et les neutrons. [Interaction du faisceau](https://seto77.github.io/ReciPro/fr/3-beam-interaction/) |
| **Automatiser** | Macros à syntaxe Python, exécutées depuis l’éditeur, la ligne de commande ou un autre programme. [Macro](https://seto77.github.io/ReciPro/fr/20-macro/) |

Vous découvrez ReciPro ? Commencez par le [manuel](https://seto77.github.io/ReciPro/fr/). Les équations utilisées dans les simulations sont présentées dans l’[annexe sur la méthode des ondes de Bloch](https://seto77.github.io/ReciPro/fr/appendix/a3-bloch-wave/). ReciPro utilise un [système de coordonnées](https://seto77.github.io/ReciPro/fr/appendix/a1-coordinate-system/1-orientation/) direct, compatible avec le logiciel EBSD de Thermo Fisher Scientific.

## Installation

| Paquet | Pour | Prérequis |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | La plupart des utilisateurs | Windows et [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portable) | Les PC où l’installation est interdite : décompressez et lancez | Windows uniquement |
| [**arm64** : MSI et ZIP](https://github.com/seto77/ReciPro/releases/latest) (expérimental) | Windows on Arm | MSI : .NET Desktop Runtime 11.0 (Arm64) ; ZIP : Windows uniquement |

* **Windows affiche un avertissement ?** SmartScreen ou Smart App Control peut signaler un logiciel encore peu téléchargé. Téléchargez ReciPro uniquement depuis la [page officielle des versions](https://github.com/seto77/ReciPro/releases/latest). Les versions x64 sont signées numériquement ; la [politique de signature de code](../../CODE_SIGNING.md) explique comment vérifier la signature.
* **macOS** n’est pas officiellement pris en charge, mais le ZIP portable x64 fonctionnerait sur Apple Silicon avec Wine, d’après des utilisateurs. Voir le [guide](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) de Ryo Fukushima (JAMSTEC) et la page [Dépannage](https://seto77.github.io/ReciPro/fr/troubleshooting/).

## Politique de signature de code

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Signature de code gratuite sous Windows fournie par [SignPath.io](https://about.signpath.io/), certificat délivré par la [SignPath Foundation](https://signpath.org/).

Depuis la v.4.942, les artefacts de version (l'installeur *ReciPro-setup.msi* et l'exécutable portable *ReciPro.exe*) sont signés avec Windows Authenticode dans le cadre du pipeline de publication automatisé, et chaque demande de signature est examinée et approuvée manuellement par le mainteneur avant publication. Voir [CODE_SIGNING.md](../../CODE_SIGNING.md) pour la politique complète, y compris la portée de la signature, la façon de vérifier un installeur et la procédure de signalement d'artefacts suspects.

## Citation

Si vous utilisez ReciPro dans vos recherches, veuillez citer :

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Si vous utilisez des résultats STEM-EDX ou ALCHEMI, citez aussi le jeu de données d’ionisation ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). Le lien **Cite this repository**, dans la barre latérale, fournit la référence de l’article aux formats BibTeX et APA.

ReciPro est développé depuis 2002 et disponible sur GitHub depuis 2020. Il a été téléchargé plus de 37 000 fois et l’article a été cité plus de 200 fois (Dimensions, décembre 2026).

## Confidentialité

ReciPro fonctionne sur votre PC. Il ne contient aucune télémétrie et n’envoie aucune de vos données. Il se connecte à Internet uniquement lorsque vous recherchez des mises à jour ou chargez la base COD, qui est téléchargée si elle est absente ou a été modifiée.

L’intégration IA reste inactive tant que vous ne l’avez pas enregistrée. Lorsque vous l’utilisez, vos messages et les résultats renvoyés par ReciPro sont généralement transmis au fournisseur de l’assistant IA. Par défaut, pour vos propres fichiers CIF, ReciPro ne renvoie ni les coordonnées atomiques, ni les figures ou intensités calculées. [Détails](https://seto77.github.io/ReciPro/fr/20-macro/4-ai-mcp/#own-crystals)

## Auteurs, licence et sources des données

* Développé par [Yusuke Seto](https://yseto.net/en/home-e) et [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Vos questions et rapports de bogues sont les bienvenus dans les [Issues](https://github.com/seto77/ReciPro/issues).
* ReciPro est distribué sous [licence MIT](../../LICENSE.md).
* Les tables d’ionisation et l’un des jeux de facteurs de diffusion atomique proviennent de [Temari](https://github.com/seto77/Temari) et sont distribués séparément sous licence CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro en contient des copies modifiées (reconditionnées et requantifiées). Voir les [mentions relatives aux tiers](../../THIRD-PARTY-NOTICES.md).
* Données cristallographiques : AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) et COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
