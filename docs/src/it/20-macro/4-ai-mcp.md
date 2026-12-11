---
title: Calcoli da assistenti IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Calcoli da assistenti IA (MCP) — Anteprima

`ReciPro.exe --mcp` avvia ReciPro come **server MCP** (Model Context Protocol, lo standard aperto con cui gli assistenti IA richiamano strumenti esterni). Una volta registrato, un assistente come **Claude Code**, **Claude Desktop** o **Codex** può eseguire i calcoli di ReciPro al posto tuo e mostrare i risultati nella chat.

- Non serve tenere aperta la finestra di ReciPro. L'assistente avvia un proprio processo ReciPro (senza finestra) e lo chiude a fine sessione.
- Questa è un'**anteprima**. La prima versione calcola **figure SAED dinamiche** (metodo delle onde di Bloch) e la loro **dipendenza dallo spessore** per i cristalli del database **AMCSD** incluso (circa 22 000 record). Altri calcoli seguiranno.

---

## Esempio

Chiedi all'assistente con parole normali, per esempio:

> Mostra la figura SAED dinamica del quarzo lungo [0001] a 200 kV e come cambiano le intensità con lo spessore da 10 a 200 nm.

L'assistente trova il cristallo, avvia il calcolo, ne attende la fine e mostra due figure e un riepilogo. Il calcolo in sé dura circa un secondo.

![Figura SAED del quarzo lungo [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensità in funzione dello spessore](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Le riflessioni le cui intensità coincidono a ogni spessore (equivalenti per simmetria) sono disegnate come un'unica curva; l'etichetta indica quante la condividono (ad es. ×6).
- L'intensità è |ψg|² sulla faccia d'uscita per un'onda incidente di ampiezza unitaria. Non è normalizzata per spessore.
- L'assistente riferisce anche le **note (notes)**: quale record e quali condizioni sono stati usati e quali valori predefiniti sono stati completati. Per il quarzo, ad esempio, si usa la forma destrorsa a meno che tu non chieda il quarzo sinistrorso.

---

## Registrare ReciPro presso un assistente

Registra una volta il percorso di `ReciPro.exe` con l'argomento `--mcp`. Con il programma di installazione (MSI) il percorso è

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Con lo ZIP portatile, usa la cartella in cui l'hai estratto.

### Claude Code

In PowerShell:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

In PowerShell:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Apri **Settings → Developer → Edit Config** e aggiungi ReciPro in `mcpServers` di `claude_desktop_config.json` (sostituisci `<you>` con il tuo nome utente; in JSON le barre rovesciate vanno raddoppiate). Riavvia Claude Desktop.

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

Gli altri client MCP funzionano allo stesso modo: il comando è `ReciPro.exe` e l'unico argomento è `--mcp` (trasporto stdio).

---

## Che cosa può richiamare l'assistente

| Strumento | Che cosa fa |
|-----------|-------------|
| `resolve_crystal` | Trova un cristallo e restituisce un `crystal_id`: i cristalli standard per nome (inglese o giapponese, ad es. "quartz", "石英") e l'intero database AMCSD incluso (circa 22 000 record) per nome inglese del minerale ("corundum"), formula chimica ("Mg2SiO4") o numero di record ("amcsd:0000501"). |
| `crystal_structure` | Restituisce la cella elementare, il gruppo spaziale e i siti atomici (coordinate, occupazione, lettera di Wyckoff, simmetria di sito, parametri di spostamento) e salva la struttura in un file CIF. |
| `simulate_saed` | Avvia un calcolo SAED dinamico: asse di zona (tre o quattro indici, ad es. [0001]), tensione di accelerazione (predefinita 200 kV), numero di fasci (predefinito 240) e uno spessore o una serie (inizio, fine, passo; fino a 1001 punti). Con `model` = `kinematical` fornisce invece il quadrato dei fattori di struttura delle riflessioni della zona di Laue di ordine zero (senza dipendenza dallo spessore). |
| `job_status` | Riporta l'avanzamento di un calcolo. |
| `job_cancel` | Annulla un calcolo. |
| `job_result` | Restituisce le figure, il riepilogo e la tabella di un calcolo concluso. |

**Cristalli**: i cristalli standard quarzo (destrorso per impostazione predefinita; sinistrorso su richiesta) e silicio, e ogni record del database AMCSD incluso. Quando una fase ha molti record, ReciPro ne consiglia uno (una struttura misurata vicina alle condizioni ambiente, o alla temperatura o pressione indicate, con parametri di spostamento) ed elenca gli altri; una formula con più fasi, come SiO2, fornisce un candidato per fase tra cui scegliere. Ogni risposta riporta il record (numero AMCSD), il riferimento bibliografico e le condizioni. Se un record non ha parametri di spostamento (fattori di Debye–Waller), viene segnalato che si usa B = 0. Non è ancora possibile usare cristalli propri.

Un input errato non viene indovinato: un asse di zona non valido, un piano «verso l'alto» non appartenente alla zona o una serie di spessori il cui passo non divide l'intervallo tornano come errore con il campo e un suggerimento, e l'assistente può correggerli.

---

## Dove vengono salvati i risultati

Ogni calcolo viene salvato sul tuo computer in

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| File | Contenuto |
|------|-----------|
| `pattern.png` | Figura di diffrazione all'ultimo spessore della serie |
| `thickness_curves.png` | Intensità in funzione dello spessore |
| `reflections.csv` | Ogni riflessione a ogni spessore: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, spessore, intensità |
| `manifest.json` | Registro del calcolo: versione di ReciPro, libreria nativa, condizioni richieste e usate, definizioni delle grandezze e hash dei file |

---

## Note

- **Che cosa viene inviato all'IA**: le figure, i riepiloghi e le tabelle restituiti da ReciPro passano al modello dell'assistente, che di solito funziona nel cloud. In questa versione si possono usare solo i cristalli pubblici inclusi.
- **Aggiornamenti**: l'assistente avvia sempre il `ReciPro.exe` del percorso registrato; dopo aver aggiornato ReciPro, la sessione successiva usa la nuova versione. Chiudi la sessione dell'assistente prima di aggiornare, perché il file potrebbe essere in uso. Se sposti la cartella portatile, registra il nuovo percorso.
- I calcoli vengono eseguiti uno alla volta con priorità di processo inferiore al normale, così il computer resta reattivo.
- Per verificare la registrazione, chiedi all'assistente di elencare gli strumenti di `recipro`. Se non riesce ad avviare ReciPro, controlla prima il percorso; i messaggi di ReciPro compaiono nel log MCP del client (stderr).

---

## Vedi anche

- [20. Macro](index.md)
- [20.3. Controllo esterno (riga di comando e named pipe)](3-external-control.md)
- [7.1. Simulazione SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [Appendice A3.1. Calcolo dinamico](../appendix/a3-bloch-wave/calculation.md)
