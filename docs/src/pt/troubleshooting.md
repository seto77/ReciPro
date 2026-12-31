# Solução de problemas

Problemas comuns e soluções. Muitas das entradas provêm de perguntas e relatos de bugs no [rastreador de issues do GitHub](https://github.com/seto77/ReciPro/issues).

> **A maioria dos problemas é resolvida simplesmente atualizando para a [versão mais recente](https://github.com/seto77/ReciPro/releases/latest).**

---

## Inicialização e abertura

### Sintoma: O processo está em execução, mas nenhuma janela aparece

**Causa**: A janela abriu fora da tela, normalmente após trocar de monitor ou alterar a escala de exibição. (Issues [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Solução**:

1. Abra o **Gerenciador de Tarefas**.
2. Encontre o **ReciPro** na lista de processos.
3. Clique nele com o botão direito e escolha **Maximizar**.

A janela será trazida para a sua tela principal. **Alternar para**, **Trazer para a frente** e **Minimizar** *não* ajudam.

### Sintoma: O ReciPro não inicia, trava ou congela na inicialização

**Causa**: Na maioria das vezes a inicialização do OpenGL falha, ou um valor de configuração está corrompido.

**Solução** (tente nesta ordem):

1. **Desabilitar o OpenGL**: mantenha a tecla **Ctrl** pressionada ao iniciar o ReciPro.
2. **Redefinir as configurações**: se o ReciPro iniciar, escolha **Opções ▸ Redefinir configurações do registro ao sair (efetivo após reiniciar)** e reinicie; as macros registradas são mantidas. Se ele não iniciar, exclua a chave `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` no editor de registro. **Isso também exclui as macros registradas.**
3. **Reinstalação limpa**: desinstale o ReciPro, exclua as seguintes pastas se existirem (`<user>` é o nome da sua conta) e reinstale:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Atualize** para a versão mais recente.

Se nada disso ajudar, por favor [abra um issue](https://github.com/seto77/ReciPro/issues) com os detalhes do seu PC (CPU, GPU, versão do Windows).

---

## Problemas de OpenGL

### Sintoma: Tela preta ou travamento na inicialização

**Causa**: GPU incompatível ou ambiente de área de trabalho remota.

**Solução**:

- Para desativar o OpenGL apenas nesta inicialização, mantenha **Ctrl** pressionada ao iniciar o ReciPro.
- Para desativá-lo permanentemente, marque **Opções ▸ Desativar toda a renderização OpenGL (requer reinício)** e reinicie o ReciPro.

Enquanto o OpenGL estiver desativado, os botões **Visualizador de Estrutura** e **Geometria de Rotação** ficam indisponíveis, e os eixos 3D da janela principal e as vistas 3D das outras janelas não são exibidos.

### Sintoma: GPU integrada ou antiga (Intel/AMD) não renderiza

**Solução**: Atualize o ReciPro e os drivers da sua GPU para as versões mais recentes. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### Sintoma: Qualidade de renderização ruim

**Solução**: Atualize os drivers da sua GPU. O mínimo é OpenGL 1.3; recomenda-se uma GPU dedicada com suporte a OpenGL 4.3 (consulte [Requisitos do sistema](index.md)).

---

## .NET Runtime

### Sintoma: O aplicativo não inicia

**Causa**: O **.NET Desktop Runtime 11.0** necessário não está instalado (quando o ReciPro foi instalado com o MSI). (Issues [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Solução**: Baixe e instale a partir de <https://dotnet.microsoft.com/download/dotnet/11.0> (escolha o **Desktop Runtime**, x64 para a maioria dos PCs).

---

## Instalação

### Sintoma: Instalar ou desinstalar sem direitos de administrador

**Observação**: Direitos de administrador não são necessários. Atalhos e arquivos por usuário são colocados nas suas próprias pastas de usuário (por exemplo, `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` e a Área de Trabalho). (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Exibição e layout

### Sintoma: Botões ou painéis estão cortados / ocultos, ou o layout parece quebrado

**Solução**: Atualize para a versão mais recente. (Issues [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

Se alguma janela ainda aparecer quebrada, as medidas a seguir podem revelar os controles ocultos. Relate o problema em [Issues](https://github.com/seto77/ReciPro/issues), informando o nome da janela e a escala de exibição.

- Defina a **escala de exibição do Windows para 100%**.
- **Redimensione a janela** (por exemplo, reduza-a verticalmente).

---

## Cálculos dinâmicos

### Sintoma: Muito lento ou sem memória

**Causa**: Ondas de Bloch em excesso ou imagem grande demais.

**Solução**:

- Para STEM com **Matriz comum**, coloque **Resolução angular** em **Auto** e desmarque **Calcular mapas EDX** se não precisar dos mapas. Verifique também se o semiângulo de convergência, o ângulo externo do detector e a espessura da amostra não são maiores que o necessário
- Para STEM com **Por direção** ou para HRTEM, reduza **Ondas** (comece com poucos feixes e use o número a partir do qual a imagem ou as intensidades não mudam mais; em STEM, podem ser necessários mais de 1000)
- Para simulações STEM, reduza o número de pixels em **Tamanho (L×A)**.
- Feche outros aplicativos que consomem muita memória

### Sintoma: A imagem HAADF-STEM está preta

**Causa**: Os fatores de temperatura atômicos (B) estão definidos como zero.

**Solução**: A intensidade TDS requer fatores de temperatura diferentes de zero. Insira valores conhecidos (por exemplo, da literatura). Se os valores forem desconhecidos, B ≈ 0.5 Å² pode ser usado para um cálculo de teste.

---

## Simulador de difração {#diffraction-simulator}

### Sintoma: O padrão de difração está em branco / nada é desenhado

**Causa**: Geralmente a visualização está com zoom excessivo, ou a energia da onda incidente está fora do intervalo. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**Solução**:

- **Clique com o botão direito** na área de desenho principal, ou gire a roda do mouse em sua direção, para reduzir o zoom (consulte [21. Atalhos de teclado e mouse](21-shortcuts.md)).
- Verifique a energia da onda incidente no painel **Fonte de ondas** à direita: raios X ≈ 1–100 keV, elétrons ≈ 10–1000 keV são adequados.

---

## Entrada/saída de arquivos

### Sintoma: O arquivo CIF não carrega

**Solução**:

- Verifique se o arquivo CIF está bem formado (algumas extensões CIF não padronizadas podem não ser suportadas)
- Tente arrastar e soltar o arquivo na área **Informação do cristal**

### Sintoma: O arquivo dm3/dm4 não carrega, ou "unable to cast … 'System.Single' to 'System.Double'"

**Solução**: Atualize para a versão mais recente. Se um arquivo ainda não carregar, por favor [envie-o](https://github.com/seto77/ReciPro/issues) para que o suporte possa ser adicionado. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### Sintoma: O arquivo dm3/dm4 mostra escala incorreta

**Solução**: O ReciPro lê a calibração dos metadados incorporados. Verifique-a no Digital Micrograph; se estiver incorreta, defina manualmente o tamanho do pixel e, se necessário, o comprimento de câmera no painel Óptica.

---

## Perguntas frequentes

### Existe uma versão para Mac (ou Linux)? {#mac-linux}

Não há versão oficial para Mac ou Linux. O ReciPro depende do **.NET Desktop Runtime**, que atualmente roda apenas no Windows. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

Como caminho não oficial, há relatos de que o **win-x64 portable ZIP** ([página de releases](https://github.com/seto77/ReciPro/releases/latest)) roda no macOS (Apple Silicon) usando o wrapper Wine **Sikarugir** combinado com o driver OpenGL **Mesa3D** — sem necessidade de licença do Windows ou máquina virtual. Um guia de configuração publicado por um usuário está disponível em <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. Essa configuração não é oficialmente suportada nem totalmente verificada.

**Corrigindo os símbolos corrompidos (Å, sobrescritos, setas):** As fontes do Windows que o ReciPro normalmente usa estão ausentes no ambiente Wine. Depois que as fontes a seguir são instaladas, o ReciPro as usa automaticamente.

1. Baixe **DejaVu Sans** / **DejaVu Serif** e, para a interface em japonês, **Noto Sans CJK JP** (ou **Noto Sans JP**).
2. Copie os arquivos `.ttf`/`.otf` para a pasta de fontes do prefix do Wine (`…/drive_c/windows/Fonts/` dentro do wrapper Sikarugir) e reinicie o ReciPro. (O `winetricks` também pode instalar algumas dessas.)

**Limitações e perspectivas:**

- O ZIP **win-arm64** **não** roda em Macs, nem mesmo no Apple Silicon: os builds de Wine para macOS de hoje executam binários do Windows x86_64 através do Rosetta 2.
- A Apple está descontinuando o Rosetta 2 gradualmente. O macOS 27 (outono de 2026) foi anunciado como a última versão com suporte completo ao Rosetta 2, então esse caminho deve parar de funcionar a partir do macOS 28 (outono de 2027).

### O ReciPro roda no Windows on ARM (ARM64)? {#windows-on-arm}

Sim — há dois caminhos:

- **Pacote ARM64 nativo (experimental, recomendado)**: o pacote portátil `ReciPro-v.X_arm64.zip` é publicado na [página de releases](https://github.com/seto77/ReciPro/releases/latest). Extraia-o para uma pasta gravável pelo usuário e execute `ReciPro.exe` (o .NET Runtime está incluído). Se o Windows bloquear o ZIP baixado, clique com o botão direito nele → **Propriedades** → marque **Desbloquear** → **OK** *antes* de extrair (ou execute `Unblock-File .\ReciPro-*arm64.zip` no PowerShell). Os detalhes estão no `README-PORTABLE.txt` incluído.
- **Pacote x64 sob emulação**: o instalador MSI padrão (requer o .NET Desktop Runtime x64) e o ZIP portátil win-x64 (runtime incluído) também funcionam. Cálculos pesados demoram mais que na versão nativa. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

Observações sobre o pacote ARM64 nativo:

- Em casos de validação representativos, os cálculos dinâmicos coincidiram com o build x64 dentro da tolerância de ponto flutuante.
- As visualizações 3D são perceptivelmente mais lentas do que em um PC com um driver OpenGL nativo, porque o Windows on ARM fornece OpenGL apenas através de uma camada de tradução Direct3D 12. No Visualizador de Estrutura, mantenha **Modo de transparência** no padrão **Aproximado (Z depth sorting, OpenGL 4.1+)**; **Alta qualidade (per-pixel linked list, OpenGL 4.3+)** é particularmente lento.
- Se as visualizações 3D não iniciarem, instale o "OpenCL, OpenGL, and Vulkan Compatibility Pack" da Microsoft Store.

---

## Relatar bugs

Relate problemas em <https://github.com/seto77/ReciPro/issues>, informando o número da versão do ReciPro, os passos para reproduzir o problema e eventuais mensagens de erro ou capturas de tela.
