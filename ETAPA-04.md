# Classic · Etapa 04

**Apresentação dos eventos** para o projeto com a Etapa 03 aprovada. Versão indicada em `ProjectSettings/ProjectVersion.txt` — Unity 6000.4.11f1.

[Baixar atualização](./Classic-Atualizacao-Etapa-04.zip) · [Baixar reversão para a Etapa 03](./Classic-Restauracao-Etapa-03.zip) · [Ver alterações do código](https://github.com/Robertogirao/classic/commit/368833b4e073590ae958e7c6d971c5a03699d280)

## Instalar

1. Saia do Play e feche o Editor. Faça uma cópia local do projeto se tiver alterado a Etapa 03 desde o último envio.
2. Extraia `Classic-Atualizacao-Etapa-04.zip` em uma pasta temporária. Copie a pasta **Assets** para a raiz onde ficam **Assets**, **Packages** e **ProjectSettings**. Mescle as pastas e confirme a substituição dos quatro scripts. Mantenha os arquivos `.meta`. Evite criar uma segunda pasta `Assets/Assets`.
3. Abra o projeto. Aguarde a importação das texturas e a compilação. Confira a janela **Console**. Se usou o código da atualização no GitHub, já tem o mesmo conteúdo.
4. Abra **Torneio → Abrir painel**. Os controles **Special Stages** e **Second Chance** continuam independentes. Ao ativar qualquer um deles, expanda **Apresentação dos eventos** para ajustar as durações. O uso diário pode continuar com a semente aleatória e sem gerar a prévia.
5. Para ver a roleta sem entrar em Play, abra **Torneio → Prévia visual dos eventos**. Escolha o elemento, pause, arraste o tempo e reinicie. A janela mostra os seis elementos para estudo e não habilita nenhum deles no torneio.

**Primeiro teste recomendado** — selecione a paleta Jellyfish Fields e use 12 bolinhas, corte 1, abertura 0 e semente 1 com os dois eventos ligados. A sequência inclui WATER no STAGE 6 e Second Chance no STAGE 7. As opções de reprodução estão na tabela abaixo.

## O que observar

- **A1 · Faixa contínua.** Abaixo do contador aparecem só os eventos do plano, até cinco. O ícone da roda oculta o elemento. A bolinha verde com asas, halo e seta é o B2 oficial. A marca seguinte pulsa um estágio antes, a atual fica iluminada e as concluídas recebem uma confirmação. Depois da última, a faixa desaparece suavemente na próxima exibição da pista. O Classic sem eventos não cria a faixa.
- **B1 · Asas de luz.** Antes da largada, a entrada mostra o B2, o número de competidoras e as vagas de retorno. Após a chegada, **BACK IN THE RACE** usa os retratos, nomes ou números das retornadas. As demais continuam fora. A contagem usa as vagas reais e a comemoração da campeã continua reservada à final Classic.
- **D1 · Pulso Esmeralda.** Depois da entrada e antes da soltura, a pista recebe penumbra, B2 de fundo, luz nas bordas dos obstáculos, energia lateral e partículas. A placa **SECOND CHANCE** permanece durante a corrida independentemente da intensidade da moldura. A saída dos retratos encerra a camada DARK. Os materiais, a câmera, os colisores e as cores originais ficam intactos. O descarte também é chamado na desativação e na destruição do controlador.
- **C1 · Roda central.** O plano guarda o elemento e os candidatos executáveis compatíveis com o tamanho da largada. A roda termina no resultado previamente definido. Com o catálogo atual, os seis setores mostram WATER. Depois da parada, a apresentação exibe a bolinha envolvida por água, o nome, **×2** e **DOUBLE ELIMINATION**. A largada só é liberada ao terminar a apresentação e a espera normal configurada.

## Personalizar por paleta

Abra **Pistas → Paletas de cores**, selecione a paleta em uso e entre na aba **Eventos**. É possível duplicar a paleta antes de ajustar. Para que as alterações sejam usadas, confirme a mesma **Paleta de cores** no painel do torneio. O perfil visual pertence à paleta. Se dois torneios compartilham a mesma paleta, os dois herdam os ajustes.

**Personalizar Faixa** permite escolher fonte, fundo, moldura, texto, destaques do próximo evento e do evento atual, opacidade, borda, arredondamento e brilho. Desligado, a faixa usa as cores e a fonte do tema. A estrutura funciona também nas novas paletas sem um cadastro extra.

**Personalizar Dark** libera o tom de luz dos contornos, partículas e energia móvel, além de cinco intensidades independentes. A referência é **1**. Use **0** para retirar um efeito. Desative a personalização para recuperar o padrão esmeralda automático, que adapta a penumbra à luminosidade do tema. O B2 original conserva suas cores.

| Ajuste | O que muda | Faixa |
|---|---|---|
| Escurecimento | Penumbra sobre o fundo e o wallpaper | 0 a 1,25 |
| Contornos | Luz ao redor das peças visíveis | 0 a 1,5 |
| Marca D Agua | Presença do B2 atrás das peças e bolinhas | 0 a 1,5 |
| Moldura Dark | Moldura, luz ambiente e energia nas laterais | 0 a 1,5 |
| Partículas | Quantidade de pontos luminosos | 0 a 1,5 |

A intensidade da marca-d'água padrão é 26% de opacidade máxima. Em temas com wallpaper detalhado, experimente reduzir primeiro a marca-d'água. A placa superior continua visível mesmo com moldura e partículas em zero.

## Ritmo e cadastro de apresentações

Em **Apresentação dos eventos**, o padrão de entrada é 2,19 s e o dos retornados é 2,91 s. O giro usa 2,50 s, uma parada de 0,32 s e uma revelação de 2,28 s. Os quatro tempos editáveis aceitam de 0,7 a 15 s. A prévia aberta pelo botão do painel usa as durações do torneio.

A entrada B1 ocupa a ficha 1. Em **Seleção**, escolha **Automática** ou uma ficha ativa para testar. Apenas fichas prontas e habilitadas participam do sorteio visual. Ele usa um gerador isolado derivado da semente e do STAGE. Se todas forem desativadas, fica um aviso estático com B2 e vagas. As cinco fichas restantes estão reservadas.

Para cadastrar uma futura variação, crie uma classe concreta derivada de `PistasModulares.ArteDeEvento` fora de uma pasta Editor, com `CreateAssetMenu`. Implemente `Pronta` e `Desenhar(Rect area, float progresso, int participantes, int vagas)`. Crie o asset apenas quando seus recursos estiverem reunidos. O progresso vai de 0 a 1. Restaure as alterações temporárias em GUI.matrix e GUI.color ao terminar de desenhar.

- Para uma entrada, salve o asset em `Assets/Pistas/Resources/Zappy/Eventos/Entradas/2.asset`, usando um número de 2 a 6. O nome apresentado no painel vem do asset. Uma ficha só aparece como disponível quando `Pronta` retorna verdadeiro.
- Para o elemento, use `Assets/Pistas/Resources/Zappy/Eventos/Elementos/WATER.asset` ou o nome em maiúsculas FIRE, ICE, LIGHTNING, NATURE ou EARTH. A arte ocupa a região central da revelação. A estrutura comum mantém o texto, o multiplicador e a roleta. Sem uma ficha adicional, WATER utiliza a animação provisória e os outros elementos usam símbolos de prévia. Cadastrar arte não altera o catálogo de pistas executáveis.
- O ponto opcional `Torneio.Apresentacao.aoEfeitoDeEvento` aceita um callback configurado em código antes da inicialização. Recebe SECOND_CHANCE, BACK_IN_THE_RACE, WHEEL ou o nome do elemento revelado. Nenhum áudio externo foi adicionado.

## Roteiro de testes no Unity

Use a biblioteca recebida, **Quadro de abertura** igual ao cadastro **0** (`Assets/Pistas/Quadros/0.asset`), **Permitir repetir quadros** ligado, **Usar só o pacote de 20** desligado, **Quadro especial** manual vazio e **Elementos (opcional)** vazio para usar o catálogo padrão. Desligue **Semente aleatória** e informe **Semente do sorteio**. Escolha um tema de bolinhas com elenco suficiente ou use o elenco numerado. **Gerar prévia** é opcional. A semente reproduz o plano com a mesma biblioteca e os mesmos filtros. As chegadas dependem da corrida.

| Modo | Bolinhas | Corte | Semente | Resultado esperado |
|---|---:|---:|---:|---|
| Classic | 12 | 1 | 75 | 11 etapas, nenhum indicador de evento |
| Só Second Chance | 12 | 1 | 75 | STAGE 6 com 5 eliminadas e 1 vaga |
| Só Second Chance | 50 | 1 | 1 | STAGE 26 com 25 eliminadas e 3 vagas |
| Só Special Stages | 32 | 2 | 3 | WATER no STAGE 2, 30 na largada e 26 vagas |
| Ambos | 12 | 1 | 1 | WATER 6, repescagem 7 com 1 retorno, final 12 |
| Ambos | 50 | 1 | 1 | WATER 8, repescagem 23 com 3 retornos, WATER 30 e final 51 |
| Ambos | 100 | 1 | 3 | WATER 15, repescagem 35 com 4 retornos, WATER 38, repescagem 66 com 7 retornos, WATER 100 e final 109 |

1. Use **Iniciar sem música** para o primeiro ensaio. Verifique a faixa no STAGE 5 do cenário misto curto. Observe WATER e a repescagem consecutiva. Confirme que as bolinhas ficam retidas até a saída de cada apresentação e que o placar da repescagem começa em **0/1 QUALIFIED**.
2. Confira no STAGE 8 o visual normal, o ranking recalculado e as seis participantes ativas. A faixa deve terminar o desaparecimento. Verifique a vitória apenas na final.
3. Repita com **Hardwood Classic** e **Great Hall**. Em uma cópia de uma das paletas, altere individualmente as cinco intensidades. Confira o tema automático nas outras. Use a Game View em 1280 × 720, 1920 × 1080 e na resolução de produção. Observe a largada, linha de chegada, esteira e nomes longos.
4. Execute a amostra de 100 participantes. Verifique cinco marcações cronológicas, a identificação dos quatro e depois dos sete retornados, o ranking sem duplicatas e a remoção da DARK após cada repescagem.
5. Interrompa o Play durante a entrada, a corrida DARK, o retorno e o giro em execuções distintas. Comece um Classic depois de cada interrupção. Procure por objetos **D1 · Pulso Esmeralda** na hierarquia e confirme que nenhum efeito ficou ativo.
6. Faça uma gravação curta com música e Recorder, desde a abertura até a campeã. Confira se as apresentações entram no mesmo vídeo, se a fila continua, se os créditos são únicos e se não há cortes de gravação. Ao terminar, recoloque a semente aleatória para a produção.

## Validação desta entrega

**Testes externos concluídos**

- Compilação C# via Roslyn de 58 arquivos de execução e 42 de Editor contra bibliotecas do Unity 6. Zero erros. Os 27 avisos já existiam na base. A classe de integração com o Recorder, inalterada, foi substituída na compilação por uma interface simulada.
- 19.800 planejamentos nos quatro modos, 4.950 comparações com o sorteio Classic anterior, 213 configurações inviáveis rejeitadas e 80 inícios automáticos sem prévia.
- 5.201 torneios simulados até a campeã, 2.164 Special Stages e 1.628 repescagens concluídas. Cinquenta torneios tiveram três especiais e duas repescagens. O teste executou a lógica de planejamento, corrotinas, largadas, chegadas e ranking com cenas, relógio, chegadas físicas e serviços do Unity simulados. Incluiu retorno duplo, campeã retornada, interrupções e chamadas à sessão de áudio, créditos e gravação.
- A DLL compilada passou por 4.709 verificações de reintegração em 97 tamanhos de ranking e 300 combinações de contagem e largura da esteira.
- A1 com zero a cinco eventos, os quatro estados e a saída. A roleta ficou alinhada em 192 combinações de resultado e conjunto de elementos disponíveis. Foram testadas todas as 63 combinações não vazias de elementos.
- 6.705 verificações externas das chamadas gráficas. Incluem 700 posições da faixa em 20 paletas, sete resoluções e cinco tamanhos, o Classic sem barra, nome e quantidade para um a sete retornados, os seis elementos de prévia, contornos em cinco tipos de collider, movimento, ocultação e descarte. As chamadas gráficas foram interceptadas. A medição não comprova a qualidade visual em pixels.
- ZIP, CRC, SHA-256 e referências de recursos conferidos. Aplicar o pacote sobre o checkpoint reproduziu o conjunto esperado com 1.275 arquivos. Retirar os arquivos novos e restaurar os quatro originais recuperou os hashes dos 1.200 arquivos anteriores.

**Validação dentro do Unity pendente**

O Unity Editor e o Recorder não estavam disponíveis neste ambiente. Não houve Play, importação pelo Editor, teste de GPU, medição de desempenho, gravação real ou captura da Game View. As prévias anteriores servem apenas como referência visual. Confirme as cores, posição dos efeitos nos quadros densos, leitura em movimento, áudio e vídeo no roteiro acima.

Os contornos leem caminhos locais de formas Box, Circle, Capsule, Polygon e Edge 2D e acompanham posição, escala, rotação e visibilidade por quadro. Uma forma criada depois do início da DARK ou que troque seus vértices durante a corrida pode exigir suporte específico. O desenho utiliza o shader **Sprites/Default** e as camadas de ordenação do projeto atual. Não são modificados os materiais das peças. As outras cinco animações de entrada e as apresentações definitivas dos elementos continuam fora desta etapa.

## Arquivos e checkpoint

Todos os caminhos abaixo ficam em `Assets/Pistas/`.

| Situação | Arquivos | Função |
|---|---|---|
| Alterados | `Editor/JanelaTorneio.cs`, `Runtime/Torneio.cs` | Configuração, dados congelados da roda, transições, espera e limpeza |
| Alterados | `Editor/JanelaPaletas.cs`, `Runtime/PaletaDeCores.cs` | Aba Eventos e dados visuais por paleta |
| Novos | `Runtime/AgendaVisual.cs`, `Runtime/ApresentadorDeEventos.cs`, `Runtime/ApresentadorDeEventos.Interface.cs` | Cronologia, estados, relógio, integração e apresentação |
| Novos | `Runtime/PainelDeEventos.cs`, `Runtime/PainelDeEventos.Apresentacoes.cs`, `Runtime/PulsoEsmeralda.cs` | Faixa, animações, revelação, camada de luz e contornos |
| Novos | `Runtime/ArteDeEvento.cs`, `Editor/JanelaVisualDosEventos.cs` | Cadastro, ajustes e prévia independente |
| Novos | `Resources/Zappy/Eventos/` | 28 texturas PNG, B2.jpg original e metadados do Unity |

São **79 arquivos** no ZIP, com quatro scripts substituídos, oito scripts novos, 29 imagens e 38 arquivos `.meta`. Cenas, prefabs, catálogos, paletas salvas, física, câmera, áudio, Recorder e regras de competição permanecem nos arquivos anteriores.

**Reversão** — o checkpoint integral foi criado antes da implementação. A [versão anterior do código](https://github.com/Robertogirao/classic/commit/61754f77ea0cd30976d188508f5e1e3dc3331e29) permanece registrada. O ZIP de reversão é incremental. Com o Unity fechado, siga `RESTAURAR-ETAPA-03.txt` para mover os 75 arquivos novos para fora do projeto e recolocar os quatro scripts originais. O pacote não substitui uma cópia de alterações pessoais posteriores.

SHA-256 da atualização

`d02962c10d6e7afc5cc5ee226a75bf4623e33cf63eec5430ba6d033408fa6de9`

