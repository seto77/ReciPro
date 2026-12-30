# Manuale di ReciPro

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## Breve introduzione
* ReciPro è un software gratuito, distribuito sotto licenza MIT, che fornisce una grande varietà di calcoli cristallografici e di simulazioni di microscopia elettronica.
* Dalla sua pubblicazione su GitHub (marzo 2020) ReciPro è stato scaricato complessivamente più di 37.000 volte ed è utilizzato da numerosi cristallografi e microscopisti elettronici.

## Trova per obiettivo

| Obiettivo | Inizia qui | Passi successivi principali |
|------|------------|-----------------|
| Caricare un cristallo e impostarne l'orientazione | [Finestra principale](0-main-window.md) | [Geometria di rotazione](4-rotation-geometry.md), [Appendice A1. Sistemi di coordinate](appendix/a1-coordinate-system/1-orientation.md) |
| Esaminare una struttura cristallina in 3D | [Visualizzatore struttura](5-structure-viewer.md) | [Informazioni di simmetria](2-symmetry-information.md) |
| Calcolare pattern SAED / XRD / PED / CBED | [Simulatore di diffrazione](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md), [Diffrazione di raggi X](7-diffraction-simulator/5-x-ray-neutron-diffraction.md), [PED](7-diffraction-simulator/2-ped-simulation.md), [CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| Calcolare immagini HRTEM / STEM | [Simulatore HRTEM/STEM](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md), [STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| Simulare pattern EBSD | [Simulazione EBSD](12-ebsd-simulation.md) | [Traiettorie elettroniche](8-electron-trajectory.md), [Appendice A3. Calcolo EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Indicizzare spot di diffrazione sperimentali | [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md) | [Simulatore di diffrazione](7-diffraction-simulator/index.md) |
| Comprendere le equazioni della diffrazione dinamica | [Appendice A3. Metodo delle onde di Bloch](appendix/a3-bloch-wave/index.md) | [Calcolo dinamico](appendix/a3-bloch-wave/calculation.md), [CBED](appendix/a3-bloch-wave/cbed.md), [STEM](appendix/a3-bloch-wave/stem.md), [EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Comprendere i simboli dei gruppi spaziali e le relazioni gruppo-sottogruppo | [2. Informazioni di simmetria](2-symmetry-information.md) | [Appendice A4. Simmetria e gruppi spaziali](appendix/a4-symmetry-space-groups/index.md), [Simboli dei gruppi spaziali e diagrammi](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md), [Relazioni gruppo-sottogruppo](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## Funzionalità
* **Interfaccia grafica** : Si opera con menu e controlli. I file di cristalli si possono anche caricare trascinandoli sulla finestra.
* **Elenco cristalli** : Gestire più cristalli contemporaneamente.
* **Database dei gruppi spaziali** : I 230 gruppi spaziali delle International Tables Volume A e 530 simboli di Hall, con elementi di simmetria, posizioni di Wyckoff e regole di estinzione. Si possono disegnare i diagrammi schematici degli elementi di simmetria e delle posizioni generali (vedi [2. Informazioni di simmetria](2-symmetry-information.md)).
* **Informazioni atomiche** : Fattori di diffusione (raggi X, elettroni, neutroni), energie dei raggi X caratteristici, rapporti isotopici, ecc. per gli elementi da H (1) a Cf (98).
* **Rotazione flessibile del cristallo** : Impostare l'orientazione tramite indici di asse di zona/piano cristallino oppure trascinando con il mouse; tutte le finestre di simulazione la seguono. La notazione di Miller-Bravais (4 indici *hkil*) è supportata per i cristalli esagonali e quelli trigonali descritti in assi esagonali.
* **Simulazione di diffrazione** : Diffrazione elettronica cinematica e dinamica (metodo delle onde di Bloch), diffrazione di raggi X (incluse le camere a precessione e back-Laue), diffrazione elettronica a precessione (PED) e diffrazione elettronica a fascio convergente (CBED). Il pattern può essere collegato agli angoli di inclinazione del portacampioni TEM.
* **Simulazione HRTEM / STEM** : Immagini TEM ad alta risoluzione con modelli di coerenza parziale; immagini STEM con diffusione termica diffusa.
* **Simulazione EBSD** : Un master pattern sull'intera sfera (onde di Bloch) viene pesato con le distribuzioni Monte Carlo degli elettroni retrodiffusi e proiettato sul rivelatore. I pattern sperimentali possono essere indicizzati con ricerca Radon o a dizionario, con calibrazione automatica della geometria del rivelatore (vedi [12. Simulazione EBSD](12-ebsd-simulation.md)).
* **Traiettorie elettroniche** : Simulazione Monte Carlo delle traiettorie elettroniche nel campione (vedi [8. Traiettorie elettroniche](8-electron-trajectory.md)).
* **Indicizzazione degli spot** : Rilevamento e indicizzazione degli spot in un'immagine sperimentale ([Spot ID v2](11-spot-id-v2.md)) e ricerca degli assi di zona a partire da distanze e angoli tra gli spot, inseriti a mano ([Spot ID v1](10-spot-id.md)).
* **Macro** : Macro in sintassi Python per automatizzare le operazioni (vedi [20. Macro](20-macro/index.md)).
* **Tema chiaro / scuro**

## Requisiti di sistema

| Voce | Minimo | Consigliato |
|------|---------|-------------|
| OS | Windows con [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) (Windows on ARM64 supportato) | Windows 11 |
| GPU | OpenGL 1.3 | GPU dedicata con OpenGL 4.3 |
| Memoria | - | 16 GB o più |
| CPU | - | 8+ core (per i calcoli dinamici) |

**Windows on ARM** : Un pacchetto portable ARM64 nativo sperimentale (`ReciPro-v.X_arm64.zip`) è disponibile nella [pagina dei rilasci](https://github.com/seto77/ReciPro/releases/latest). Anche i normali pacchetti x64 funzionano grazie all'emulazione. Per note sulla configurazione e limitazioni vedi [Risoluzione dei problemi](troubleshooting.md#windows-on-arm).

**macOS (non ufficiale)** : ReciPro supporta ufficialmente solo Windows, ma è stato segnalato che lo ZIP portable **win-x64** funziona su macOS (Apple Silicon) con un wrapper Wine. Per la procedura e le limitazioni vedi [Risoluzione dei problemi](troubleshooting.md#mac-linux).

## Come usare questo manuale

Questo manuale su GitHub Pages è quello attuale. Usa la navigazione a sinistra per sfogliare i capitoli, oppure la ricerca nell'intestazione per trovare il nome di una funzione o un'etichetta dell'interfaccia. I vecchi manuali in PDF sono conservati come riferimento.

* **PDF archiviato (inglese):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **PDF archiviato (giapponese):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## Avvio rapido
1. Scarica e installa da [Releases](https://github.com/seto77/ReciPro/releases/latest).
2. Seleziona un cristallo dall'elenco integrato (66 cristalli). Puoi anche importare file CIF o usare [CSManager](https://github.com/seto77/CSManager).
3. Richiama le funzioni dal pannello di destra: Visualizzatore struttura, Stereogramma, Simulatore di diffrazione, Simulatore HRTEM/STEM, ecc.
4. Ruota il cristallo trascinando con il mouse o inserendo gli indici di asse di zona/piano.

## Riferimento
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## Licenza
ReciPro è distribuito sotto la [Licenza MIT](https://github.com/seto77/ReciPro/blob/master/LICENSE.md).

Le tabelle di ionizzazione di guscio interno incluse ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) e le tabelle dei fattori di diffusione atomici usate dalla sorgente Temari nella finestra Interazione del fascio ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) **non** rientrano in questa licenza: sono forme riconfezionate di dataset pubblicati con licenza CC BY 4.0. L'attribuzione completa e gli altri componenti inclusi sono in [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md).
