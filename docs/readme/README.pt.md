# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/pt/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | **Português**

**Software gratuito e de código aberto para Windows, voltado à cristalografia e à microscopia eletrônica.**

Escolha um cristal e gire-o com o mouse: a estrutura 3D, o estereonete e o padrão de difração acompanham em tempo real. Para o mesmo cristal, o ReciPro simula SAED, CBED, HRTEM, STEM, STEM-EDX e EBSD pela teoria dinâmica (ondas de Bloch). Ele também indexa seus padrões SAED e EBSD experimentais.

### [⬇ Baixar](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Manual](https://seto77.github.io/ReciPro/pt/) &nbsp;·&nbsp; [🆕 Notas de versão](https://seto77.github.io/ReciPro/pt/release-notes/) &nbsp;·&nbsp; [📝 Citação](#citação)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="Estrutura 3D">](https://seto77.github.io/ReciPro/pt/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + bandas de Kikuchi">](https://seto77.github.io/ReciPro/pt/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/pt/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **Estrutura 3D**<br>espinélio | **SAED + bandas de Kikuchi**<br>espinélio [111] | **CBED**<br>silício [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="Mapa STEM-EDX">](https://seto77.github.io/ReciPro/pt/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/pt/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Diagramas de grupos espaciais">](https://seto77.github.io/ReciPro/pt/2-symmetry-information/) |
| **Mapa STEM-EDX**<br>Al-K, espinélio [110] | **EBSD**<br>espinélio, 20 kV | **Diagramas de grupos espaciais**<br>*P*4₂/*mnm* |

## Novidades de 2026

* **Usar o ReciPro por um assistente de IA** (prévia). Registre o ReciPro no Claude, no ChatGPT (Codex) ou no Google Antigravity e peça com suas próprias palavras: *“Calcule o padrão SAED dinâmico do quartzo ao longo de [0001] a 200 kV para espessuras de 10 a 200 nm.”* O cálculo é feito no seu computador. [Configuração](https://seto77.github.io/ReciPro/pt/20-macro/4-ai-mcp/)
* **Indexar seus próprios padrões EBSD.** Carregue um padrão experimental, busque a orientação, calibre automaticamente a geometria do detector e compare-o com uma simulação dinâmica. [EBSD](https://seto77.github.io/ReciPro/pt/12-ebsd-simulation/)
* **Mapas elementares STEM-EDX** das camadas K, L e M, calculados junto com a imagem STEM. Ao longo de eixos de zona de baixos índices, um novo método STEM (*Matriz comum*) dispensa a interpolação entre as direções de incidência. [STEM](https://seto77.github.io/ReciPro/pt/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (prévia). Calcule como o rendimento de raios X de cada sítio atômico muda com a inclinação do cristal, para descobrir qual sítio um dopante ocupa. [ALCHEMI](https://seto77.github.io/ReciPro/pt/7-diffraction-simulator/4-alchemi-simulation/)
* **Diagramas de grupos espaciais e relações grupo-subgrupo.** Desenhe os elementos de simetria como nas *International Tables* Vol. A ou diretamente na estrutura 3D, e percorra subgrupos e supergrupos em árvores de Bärnighausen. [Simetria](https://seto77.github.io/ReciPro/pt/2-symmetry-information/)
* **Mais fácil de usar e de publicar.** 11 idiomas, modo escuro, pacotes nativos para Windows on Arm, figuras em SVG e PDF, e modelos 3D em 3MF, STL e GLB.

Todas as alterações estão nas [notas de versão](https://seto77.github.io/ReciPro/pt/release-notes/).

## O que você pode fazer

| Objetivo | O que o ReciPro oferece |
|---|---|
| **Encontrar um cristal** | Mais de 21.000 estruturas (AMCSD) incluídas e pesquisáveis offline; cerca de 535.000 outras (COD) como download opcional; importação de CIF e AMC. [Banco de dados](https://seto77.github.io/ReciPro/pt/1-crystal-database/) |
| **Ver uma estrutura** | Átomos, ligações, poliedros, planos reticulares, hábitos cristalinos e elementos de simetria em 3D; vídeos de rotação. [Visualizador de estrutura](https://seto77.github.io/ReciPro/pt/5-structure-viewer/) |
| **Trabalhar com simetria** | Todos os 230 grupos espaciais em 530 configurações: posições de Wyckoff, regras de extinção, conversão entre configurações, subgrupos e supergrupos. [Simetria](https://seto77.github.io/ReciPro/pt/2-symmetry-information/) |
| **Representar direções e planos** | Redes de Wulff e de Schmidt com círculos máximos, exportadas como gráficos vetoriais. [Estereonete](https://seto77.github.io/ReciPro/pt/6-stereonet/) |
| **Simular difração** | Elétrons: SAED, precessão (PED), CBED, LACBED e bandas de Kikuchi. Raios X e nêutrons: padrões de monocristal e anéis de Debye; câmera de precessão e Laue por retrorreflexão com raios X. [Simulador de difração](https://seto77.github.io/ReciPro/pt/7-diffraction-simulator/) |
| **Simular imagens TEM e STEM** | HRTEM com formação de imagem linear ou não linear (TCC); STEM em BF, ABF, LAADF e HAADF; STEM-EDX; séries de espessura e de desfoque. [HRTEM](https://seto77.github.io/ReciPro/pt/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/pt/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Simular sinais de MEV** | Padrões EBSD ponderados pelas distribuições de Monte Carlo dos elétrons retroespalhados; trajetórias eletrônicas. [EBSD](https://seto77.github.io/ReciPro/pt/12-ebsd-simulation/), [Trajetórias](https://seto77.github.io/ReciPro/pt/8-electron-trajectory/) |
| **Indexar padrões experimentais** | Imagens SAED (TIFF, DM3/DM4 e outras) com detecção e ajuste automáticos das reflexões; padrões EBSD por busca Radon ou por dicionário. [Spot ID](https://seto77.github.io/ReciPro/pt/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/pt/12-ebsd-simulation/) |
| **Planejar uma inclinação** | Ângulos do goniômetro ou do porta-amostras de dupla inclinação que alinham um eixo de zona ao feixe. [Geometria de rotação](https://seto77.github.io/ReciPro/pt/4-rotation-geometry/) |
| **Consultar dados de espalhamento** | Fatores de espalhamento, absorção, fluorescência e poder de freamento para raios X, elétrons e nêutrons. [Interação do feixe](https://seto77.github.io/ReciPro/pt/3-beam-interaction/) |
| **Automatizar** | Macros com sintaxe Python, executadas pelo editor, pela linha de comando ou por outro programa. [Macro](https://seto77.github.io/ReciPro/pt/20-macro/) |

É novo no ReciPro? Comece pelo [manual](https://seto77.github.io/ReciPro/pt/). As equações das simulações estão no [apêndice sobre o método de ondas de Bloch](https://seto77.github.io/ReciPro/pt/appendix/a3-bloch-wave/). O ReciPro usa um [sistema de coordenadas](https://seto77.github.io/ReciPro/pt/appendix/a1-coordinate-system/1-orientation/) dextrogiro, compatível com o software EBSD da Thermo Fisher Scientific.

## Instalação

| Pacote | Para | Requisitos |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | A maioria dos usuários | Windows e [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portátil) | Computadores em que não é possível instalar software: descompacte e execute | Somente Windows |
| [**arm64**: MSI e ZIP](https://github.com/seto77/ReciPro/releases/latest) (experimental) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: somente Windows |

* **O Windows mostra um aviso?** O SmartScreen ou o Smart App Control pode alertar sobre programas que ainda foram baixados por poucas pessoas. Baixe o ReciPro somente na [página oficial de versões](https://github.com/seto77/ReciPro/releases/latest). As versões x64 são assinadas digitalmente; a [política de assinatura de código](../../CODE_SIGNING.md) explica como verificar a assinatura.
* **macOS** não tem suporte oficial, mas há relatos de que o ZIP portátil x64 funciona no Apple Silicon por meio do Wine. Veja o [guia](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) de Ryo Fukushima (JAMSTEC) e a página [Solução de problemas](https://seto77.github.io/ReciPro/pt/troubleshooting/).

## Política de assinatura de código

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Assinatura de código gratuita no Windows fornecida pela [SignPath.io](https://about.signpath.io/), com certificado da [SignPath Foundation](https://signpath.org/).

Desde a v.4.942, os artefatos de lançamento (o instalador *ReciPro-setup.msi* e o *ReciPro.exe* portátil) são assinados com o Windows Authenticode como parte do pipeline automatizado de publicação, e cada solicitação de assinatura é revisada e aprovada manualmente pelo mantenedor antes da publicação. Consulte o [CODE_SIGNING.md](../../CODE_SIGNING.md) para a política completa, incluindo o escopo da assinatura, como verificar um instalador e como relatar artefatos suspeitos.

## Citação

Se você usa o ReciPro em sua pesquisa, cite:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Se você usa resultados de STEM-EDX ou ALCHEMI, cite também o conjunto de dados de ionização ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). O link **Cite this repository**, na barra lateral, fornece a referência do artigo em BibTeX e APA.

O ReciPro é desenvolvido desde 2002 e está no GitHub desde 2020. Já foi baixado mais de 37.000 vezes, e o artigo foi citado mais de 200 vezes (Dimensions, dezembro de 2026).

## Privacidade

O ReciPro é executado no seu computador. Ele não tem telemetria e não envia nenhum dos seus dados. Só se conecta à internet quando você verifica atualizações ou carrega o banco de dados COD, que é baixado se estiver ausente ou tiver mudado.

A integração com IA fica inativa até que você a registre. Ao usá-la, o que você escreve no chat e os resultados devolvidos pelo ReciPro são, em geral, enviados ao provedor do assistente de IA. Por padrão, no caso dos seus próprios arquivos CIF, o ReciPro não devolve as coordenadas atômicas nem as figuras ou intensidades calculadas. [Detalhes](https://seto77.github.io/ReciPro/pt/20-macro/4-ai-mcp/#own-crystals)

## Autores, licença e fontes de dados

* Desenvolvido por [Yusuke Seto](https://yseto.net/en/home-e) e [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Perguntas e relatos de erros são bem-vindos em [Issues](https://github.com/seto77/ReciPro/issues).
* O ReciPro é distribuído sob a [licença MIT](../../LICENSE.md).
* As tabelas de ionização e um dos conjuntos de fatores de espalhamento atômico vêm do [Temari](https://github.com/seto77/Temari) e são licenciados separadamente sob CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). O ReciPro contém cópias modificadas (reempacotadas e requantizadas). Consulte os [avisos de terceiros](../../THIRD-PARTY-NOTICES.md).
* Dados cristalográficos: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) e COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
