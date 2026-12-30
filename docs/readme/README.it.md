# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/it/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | **Italiano** | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**Software gratuito e open source per Windows, dedicato alla cristallografia e alla microscopia elettronica.**

Scegli un cristallo e ruotalo con il mouse: la struttura 3D, lo stereogramma e la figura di diffrazione lo seguono in tempo reale. Per lo stesso cristallo ReciPro simula SAED, CBED, HRTEM, STEM, STEM-EDX ed EBSD con la teoria dinamica (onde di Bloch). Può anche indicizzare i tuoi pattern SAED ed EBSD sperimentali.

### [⬇ Scarica](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Manuale](https://seto77.github.io/ReciPro/it/) &nbsp;·&nbsp; [🆕 Note di rilascio](https://seto77.github.io/ReciPro/it/release-notes/) &nbsp;·&nbsp; [📝 Citazione](#citazione)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="Struttura 3D">](https://seto77.github.io/ReciPro/it/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + bande di Kikuchi">](https://seto77.github.io/ReciPro/it/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/it/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **Struttura 3D**<br>spinello | **SAED + bande di Kikuchi**<br>spinello [111] | **CBED**<br>silicio [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="Mappa STEM-EDX">](https://seto77.github.io/ReciPro/it/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/it/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Diagrammi dei gruppi spaziali">](https://seto77.github.io/ReciPro/it/2-symmetry-information/) |
| **Mappa STEM-EDX**<br>Al-K, spinello [110] | **EBSD**<br>spinello, 20 kV | **Diagrammi dei gruppi spaziali**<br>*P*4₂/*mnm* |

## Novità del 2026

* **Usare ReciPro da un assistente IA** (anteprima). Registra ReciPro in Claude, ChatGPT (Codex) o Google Antigravity e chiedi con parole tue: *«Calcola il pattern SAED dinamico del quarzo lungo [0001] a 200 kV per spessori da 10 a 200 nm».* Il calcolo si svolge sul tuo PC. [Configurazione](https://seto77.github.io/ReciPro/it/20-macro/4-ai-mcp/)
* **Indicizzare i tuoi pattern EBSD.** Carica un pattern sperimentale, cerca l’orientazione, calibra automaticamente la geometria del rivelatore e confrontalo con una simulazione dinamica. [EBSD](https://seto77.github.io/ReciPro/it/12-ebsd-simulation/)
* **Mappe elementali STEM-EDX** per gli strati K, L e M, calcolate insieme all’immagine STEM. Lungo gli assi di zona a bassi indici, un nuovo metodo STEM (*Matrice comune*) evita l’interpolazione tra le direzioni di incidenza. [STEM](https://seto77.github.io/ReciPro/it/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (anteprima). Calcola come varia la resa di raggi X di ciascun sito atomico quando il cristallo viene inclinato, per capire quale sito occupa un drogante. [ALCHEMI](https://seto77.github.io/ReciPro/it/7-diffraction-simulator/4-alchemi-simulation/)
* **Diagrammi dei gruppi spaziali e relazioni gruppo-sottogruppo.** Disegna gli elementi di simmetria come nelle *International Tables* Vol. A o direttamente sulla struttura 3D, e segui sottogruppi e supergruppi negli alberi di Bärnighausen. [Simmetria](https://seto77.github.io/ReciPro/it/2-symmetry-information/)
* **Più facile da usare e per pubblicare.** 11 lingue, tema scuro, pacchetti nativi per Windows on Arm, figure in SVG e PDF, modelli 3D in 3MF, STL e GLB.

Tutte le modifiche sono elencate nelle [note di rilascio](https://seto77.github.io/ReciPro/it/release-notes/).

## Che cosa puoi fare

| Obiettivo | Che cosa offre ReciPro |
|---|---|
| **Trovare un cristallo** | Oltre 21.000 strutture (AMCSD) incluse e consultabili offline; circa 535.000 altre (COD) come download facoltativo; importazione di CIF e AMC. [Database](https://seto77.github.io/ReciPro/it/1-crystal-database/) |
| **Osservare una struttura** | Atomi, legami, poliedri, piani reticolari, abiti cristallini ed elementi di simmetria in 3D; video di rotazione. [Visualizzatore struttura](https://seto77.github.io/ReciPro/it/5-structure-viewer/) |
| **Lavorare con la simmetria** | Tutti i 230 gruppi spaziali in 530 impostazioni: posizioni di Wyckoff, regole di estinzione, conversione tra impostazioni, sottogruppi e supergruppi. [Simmetria](https://seto77.github.io/ReciPro/it/2-symmetry-information/) |
| **Rappresentare direzioni e piani** | Reticoli di Wulff e di Schmidt con cerchi massimi, esportati come grafica vettoriale. [Stereogramma](https://seto77.github.io/ReciPro/it/6-stereonet/) |
| **Simulare la diffrazione** | Elettroni: SAED, precessione (PED), CBED, LACBED e bande di Kikuchi. Raggi X e neutroni: figure di cristallo singolo e anelli di Debye; camera a precessione e Laue in riflessione per i raggi X. [Simulatore di diffrazione](https://seto77.github.io/ReciPro/it/7-diffraction-simulator/) |
| **Simulare immagini TEM e STEM** | HRTEM con formazione dell’immagine lineare o non lineare (TCC); STEM in BF, ABF, LAADF e HAADF; STEM-EDX; serie di spessore e di defocus. [HRTEM](https://seto77.github.io/ReciPro/it/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/it/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Simulare i segnali del SEM** | Pattern EBSD pesati con le distribuzioni Monte Carlo degli elettroni retrodiffusi; traiettorie elettroniche. [EBSD](https://seto77.github.io/ReciPro/it/12-ebsd-simulation/), [Traiettorie](https://seto77.github.io/ReciPro/it/8-electron-trajectory/) |
| **Indicizzare pattern sperimentali** | Immagini SAED (TIFF, DM3/DM4 e altre) con rilevamento e fitting automatici degli spot; pattern EBSD con ricerca Radon o a dizionario. [Spot ID](https://seto77.github.io/ReciPro/it/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/it/12-ebsd-simulation/) |
| **Pianificare un’inclinazione** | Angoli del goniometro o del portacampioni a doppia inclinazione che portano un asse di zona sul fascio. [Geometria di rotazione](https://seto77.github.io/ReciPro/it/4-rotation-geometry/) |
| **Consultare i dati di diffusione** | Fattori di diffusione, assorbimento, fluorescenza e potere frenante per raggi X, elettroni e neutroni. [Interazione del fascio](https://seto77.github.io/ReciPro/it/3-beam-interaction/) |
| **Automatizzare** | Macro in sintassi Python, eseguite dall’editor, dalla riga di comando o da un altro programma. [Macro](https://seto77.github.io/ReciPro/it/20-macro/) |

È la prima volta che usi ReciPro? Comincia dal [manuale](https://seto77.github.io/ReciPro/it/). Le equazioni alla base delle simulazioni sono nell’[appendice sul metodo delle onde di Bloch](https://seto77.github.io/ReciPro/it/appendix/a3-bloch-wave/). ReciPro usa un [sistema di coordinate](https://seto77.github.io/ReciPro/it/appendix/a1-coordinate-system/1-orientation/) destrorso, compatibile con il software EBSD di Thermo Fisher Scientific.

## Installazione

| Pacchetto | Per chi | Requisiti |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | La maggior parte degli utenti | Windows e [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portatile) | PC su cui non puoi installare software: estrai ed esegui | Solo Windows |
| [**arm64**: MSI e ZIP](https://github.com/seto77/ReciPro/releases/latest) (sperimentale) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: solo Windows |

* **Windows mostra un avviso?** SmartScreen o Smart App Control possono segnalare un software scaricato ancora da poche persone. Scarica ReciPro solo dalla [pagina ufficiale delle versioni](https://github.com/seto77/ReciPro/releases/latest). Le versioni x64 sono firmate digitalmente; la [politica di firma del codice](../../CODE_SIGNING.md) spiega come verificare la firma.
* **macOS** non è supportato ufficialmente, ma è stato segnalato che lo ZIP portatile x64 funziona su Apple Silicon tramite Wine. Vedi la [guida](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) di Ryo Fukushima (JAMSTEC) e la pagina [Risoluzione dei problemi](https://seto77.github.io/ReciPro/it/troubleshooting/).

## Politica di firma del codice

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Firma del codice gratuita su Windows fornita da [SignPath.io](https://about.signpath.io/), certificato della [SignPath Foundation](https://signpath.org/).

Dalla v.4.942 gli artefatti di rilascio (il programma di installazione *ReciPro-setup.msi* e l'eseguibile portatile *ReciPro.exe*) vengono firmati con Windows Authenticode nell'ambito della pipeline di rilascio automatizzata, e ogni richiesta di firma viene esaminata e approvata manualmente dal manutentore prima della pubblicazione. Consulta [CODE_SIGNING.md](../../CODE_SIGNING.md) per la politica completa, compresi l'ambito della firma, la verifica di un programma di installazione e la segnalazione di artefatti sospetti.

## Citazione

Se usi ReciPro nella tua ricerca, cita:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Se usi risultati STEM-EDX o ALCHEMI, cita anche il dataset di ionizzazione ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). Il collegamento **Cite this repository** nella barra laterale fornisce il riferimento dell’articolo in BibTeX e APA.

ReciPro è sviluppato dal 2002 ed è su GitHub dal 2020. È stato scaricato oltre 37.000 volte e l’articolo è stato citato oltre 200 volte (Dimensions, dicembre 2026).

## Privacy

ReciPro funziona sul tuo PC. Non contiene telemetria e non invia nessuno dei tuoi dati. Si collega a Internet solo quando cerchi aggiornamenti o carichi il database COD, che viene scaricato se manca o è cambiato.

L’integrazione IA resta inattiva finché non la registri. Quando la usi, ciò che scrivi nella chat e i risultati restituiti da ReciPro vengono di solito inviati al fornitore dell’assistente IA. Per impostazione predefinita, per i tuoi file CIF ReciPro non restituisce le coordinate atomiche né le figure o le intensità calcolate. [Dettagli](https://seto77.github.io/ReciPro/it/20-macro/4-ai-mcp/#own-crystals)

## Autori, licenza e fonti dei dati

* Sviluppato da [Yusuke Seto](https://yseto.net/en/home-e) e [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Domande e segnalazioni di errori sono benvenute nelle [Issues](https://github.com/seto77/ReciPro/issues).
* ReciPro è distribuito con [licenza MIT](../../LICENSE.md).
* Le tabelle di ionizzazione e uno dei set di fattori di diffusione atomica provengono da [Temari](https://github.com/seto77/Temari) e sono distribuiti separatamente con licenza CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro ne contiene copie modificate (riconfezionate e riquantizzate). Vedi le [note sulle terze parti](../../THIRD-PARTY-NOTICES.md).
* Dati cristallografici: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) e COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
