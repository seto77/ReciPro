# Manual do ReciPro

<!-- 260623Ch: Shared demo movie for all localized top pages. -->
<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## Breve introdução
* O ReciPro é um software livre licenciado sob a MIT que fornece uma variedade de cálculos cristalográficos e simulações de microscopia eletrônica.
* O ReciPro foi baixado mais de 37.000 vezes no total desde seu lançamento no GitHub (março de 2020) e é usado por muitos cristalógrafos e microscopistas eletrônicos.

## Encontrar por objetivo

| Objetivo | Comece aqui | Próximos passos principais |
|------|------------|-----------------|
| Carregar um cristal e definir sua orientação | [Janela principal](0-main-window.md) | [Geometria de rotação](4-rotation-geometry.md), [Apêndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/1-orientation.md) |
| Inspecionar uma estrutura cristalina em 3D | [Visualizador de estrutura](5-structure-viewer.md) | [Informação de simetria](2-symmetry-information.md) |
| Calcular padrões SAED / XRD / PED / CBED | [Simulador de difração](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md), [Difração de raios X](7-diffraction-simulator/5-x-ray-neutron-diffraction.md), [PED](7-diffraction-simulator/2-ped-simulation.md), [CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| Calcular imagens HRTEM / STEM | [Simulador HRTEM/STEM](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md), [STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| Simular padrões EBSD | [Simulação EBSD](12-ebsd-simulation.md) | [Trajetórias eletrônicas](8-electron-trajectory.md), [Apêndice A3. Cálculo EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Indexar reflexões de difração experimentais | [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md) | [Simulador de difração](7-diffraction-simulator/index.md) |
| Compreender as equações da difração dinâmica | [Apêndice A3. Método de ondas de Bloch](appendix/a3-bloch-wave/index.md) | [Cálculo dinâmico](appendix/a3-bloch-wave/calculation.md), [CBED](appendix/a3-bloch-wave/cbed.md), [STEM](appendix/a3-bloch-wave/stem.md), [EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Compreender os símbolos de grupos espaciais e as relações grupo–subgrupo | [2. Informação de simetria](2-symmetry-information.md) | [Apêndice A4. Simetria e grupos espaciais](appendix/a4-symmetry-space-groups/index.md), [Símbolos de grupos espaciais e diagramas](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md), [Relações grupo–subgrupo](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## Recursos
* **Interface gráfica** — use os menus e controles do ReciPro. Você também pode carregar arquivos de cristais arrastando-os e soltando-os na janela, executar macros e controlar o ReciPro a partir de outros programas.
* **Lista de cristais** : Gerencie vários cristais ao mesmo tempo; não é necessário abrir uma janela separada para cada cristal.
* **Banco de dados de grupos espaciais** : Banco de dados integrado abrangendo 230 grupos espaciais das International Tables Volume A, além de 530 símbolos de Hall, com elementos de simetria, posições de Wyckoff e regras de extinção. Elementos de simetria e posições gerais podem ser desenhados como diagramas esquemáticos no estilo das *International Tables* Vol. A (veja [2. Informação de simetria](2-symmetry-information.md)).
* **Informação atômica** : Fatores de espalhamento (raios X, elétron, nêutron), energias de raios X característicos, razões isotópicas, etc. para os elementos H (1) – Cf (98).
* **Rotação flexível do cristal** : Defina a orientação por índices de eixo de zona/plano cristalino ou arrastando o mouse. A notação de Miller-Bravais (4 índices *hkil*) está disponível para cristais hexagonais e cristais trigonais descritos em eixos hexagonais. O estado de rotação é sincronizado entre todas as janelas de simulação.
* **Simulação de difração** : Difração eletrônica cinemática e dinâmica (método de ondas de Bloch), difração de raios X (incluindo câmeras de precessão e back-Laue), difração eletrônica de precessão (PED) e difração eletrônica de feixe convergente (CBED). Uma simulação de suporte TEM vincula o padrão de difração aos ângulos de inclinação do suporte.
* **Simulação HRTEM / STEM** : Simulação de imagens TEM de alta resolução com modelos de coerência parcial; STEM com espalhamento térmico difuso.
* **Simulação EBSD** : Padrões EBSD dinâmicos (ondas de Bloch) projetados a partir de um master pattern de toda a esfera e ponderados pelas distribuições de Monte Carlo dos elétrons retroespalhados; os master patterns podem ser salvos e recarregados. Padrões experimentais podem ser indexados por busca Radon ou por dicionário, com calibração automática da geometria do detector (veja [12. Simulação EBSD](12-ebsd-simulation.md)).
* **Trajetórias eletrônicas** : Simulação de Monte Carlo das trajetórias eletrônicas na amostra (veja [8. Trajetórias eletrônicas](8-electron-trajectory.md)).
* **Indexação de reflexões** : O [Spot ID v2](11-spot-id-v2.md) detecta, ajusta e indexa as reflexões de difração em uma imagem experimental. O [Spot ID v1](10-spot-id.md) busca eixos de zona a partir das distâncias e dos ângulos entre reflexões que você digita.
* **Macro** : Macro com sintaxe Python para automatizar operações (veja [20. Macro](20-macro/index.md)).
* **Tema claro / escuro** : A interface segue um modo de cor claro ou escuro selecionável.

## Requisitos do sistema

Estes requisitos aplicam-se à v.4.952 e às versões posteriores. As versões mais antigas precisam de um .NET Desktop Runtime mais antigo: 10.0 para v.4.910–v.4.951 e 9.0 para v.4.895–v.4.909.

| Item | Mínimo | Recomendado |
|------|---------|-------------|
| SO | Windows com [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) (Windows on ARM64 suportado) | Windows 11 |
| GPU | OpenGL 1.3 | GPU externa com OpenGL 4.3 |
| Memória | – | 16 GB ou mais |
| CPU | – | 8+ núcleos (para cálculos dinâmicos) |

**Windows on ARM (nativo, experimental)** : Um pacote portável ARM64 nativo experimental (`ReciPro-v.X_arm64.zip`, self-contained — sem necessidade de instalar o .NET Runtime) está disponível na [página de releases](https://github.com/seto77/ReciPro/releases/latest). Os pacotes x64 regulares também são executados no Windows ARM64 sob a emulação integrada. Veja [Solução de problemas](troubleshooting.md#windows-on-arm) para notas de configuração e limitações.

**macOS (não oficial)** : O ReciPro oferece suporte oficial apenas ao Windows, mas há relatos de que o pacote ZIP portável **win-x64** é executado no macOS (Apple Silicon) usando o wrapper Wine Sikarugir combinado com o driver OpenGL Mesa3D. Um guia de configuração publicado por um usuário está disponível em <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. Observe que esse caminho não é oficialmente suportado e que alguns símbolos (Å, sobrescritos, setas) podem ser exibidos incorretamente. O ZIP ARM64 **não** é executado em macOS + Wine, e o caminho atual via x64 + Rosetta 2 deve deixar de funcionar a partir do macOS 28 (outono de 2027) — veja [Solução de problemas](troubleshooting.md#mac-linux) para detalhes.

## Como usar este manual

Este manual no GitHub Pages é atualmente a fonte de verdade. Use a navegação à esquerda para navegar por capítulo ou use a busca no cabeçalho para encontrar o nome de uma função ou um rótulo da interface. Os antigos manuais em PDF são mantidos para referência de arquivo.

* **PDF arquivado (inglês):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **PDF arquivado (japonês):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## Início rápido
1. Baixe e instale a partir de [Releases](https://github.com/seto77/ReciPro/releases/latest).
2. Selecione um cristal da lista integrada (66 cristais). Você também pode importar arquivos CIF ou usar o [CSManager](https://github.com/seto77/CSManager).
3. Acesse as funções pelo painel à direita: Visualizador de estrutura, Estereonete, Simulador de difração, Simulador HRTEM/STEM, etc.
4. Gire o cristal arrastando o mouse ou inserindo índices de eixo de zona/plano.

## Referência
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## Licença
O ReciPro é distribuído sob a [Licença MIT](https://github.com/seto77/ReciPro/blob/master/LICENSE.md).

As tabelas de ionização de camada interna incluídas **não** são cobertas por essa licença: são uma forma reempacotada de um conjunto de dados publicado separadamente sob CC BY 4.0 ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). As tabelas de fatores de espalhamento atômico incluídas, usadas pela fonte Temari da janela Interação do feixe, também **não** são cobertas por essa licença: são uma forma reempacotada de outro conjunto de dados publicado separadamente sob CC BY 4.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). A atribuição completa e os demais componentes incluídos estão em [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md).
