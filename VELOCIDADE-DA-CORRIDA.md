# Zappy Classic | Velocidade da corrida

## Onde ajustar

No Unity, abra **Torneio → Abrir painel** e role até o alto da janela. O controle **Velocidade da corrida (%)** fica entre **Eliminações por rodada** e **Semente aleatória**, inclusive no Classic. Arraste ou digite de 50 a 100. Use o botão **100%** para voltar ao ritmo padrão. A preferência fica salva entre sessões. Escolha antes de iniciar o torneio.

| Velocidade | Duração aproximada de um trecho de 10 s |
|---|---|
| 100% | 10 s |
| 90% | 11,1 s |
| 80% | 12,5 s |
| 75% | 13,3 s |
| 50% | 20 s |

Comece em 80% para acompanhar melhor as ultrapassagens. A tabela considera a mesma quantidade de tempo simulado. Resultados e trajetórias podem variar entre torneios.

## Instalar

1. Salve e feche o Unity. Extraia **Classic-Velocidade-da-Corrida.zip** em Downloads. Use o projeto com WATER, FIRE e a correção dos fundos. O ZIP inclui as dependências da agenda A1, mesmo que a última instalação tenha ficado incompleta.
2. Guarde uma cópia de `Assets/Pistas/Editor` e `Assets/Pistas/Runtime` fora do projeto.
3. Copie as duas pastas **Editor** e **Runtime** do ZIP para dentro de **Assets/Pistas** do projeto. Mescle com as pastas existentes e aceite substituir os dez scripts. Preserve os .meta e os demais arquivos. Deixe o HTML e o texto de instruções em Downloads. Dispense o Import Unity Package.
4. Abra **Conferir-Velocidade.html** em Downloads com o Chrome ou Edge. Arraste a pasta **Pistas** do projeto para a página. O resultado esperado é **10 de 10 scripts atualizados**. O verificador lê apenas os arquivos locais necessários. O verificador antigo de A1 espera a versão anterior de Torneio.cs.
5. Reabra o projeto e aguarde a compilação. Se o controle faltar, confira o primeiro erro vermelho no Console e o caminho `Assets/Pistas/Editor/JanelaTorneio.cs`. Com os dez scripts certos e sem erros, use Reimport em Runtime, aguarde e repita em Editor. Reabra o painel.

**Restauração** — para voltar à 05.2.1 com A1, instale **Restaurar-Antes-da-Velocidade.zip** pelo mesmo processo. Para recuperar edições próprias ou uma base anterior à A1, use a cópia local feita antes da instalação.

## Como funciona

O valor é relativo à velocidade original da simulação. O controle vale para todas as rodadas iniciadas pelo painel, incluindo Classic, Second Chance, WATER e FIRE. O Play isolado de uma cena e os ensaios da Oficina seguem como antes.

O ajuste entra na liberação das bolinhas, depois da abertura, das apresentações e do enchimento da água. Bolinhas, obstáculos e mecânicas ambientais seguem o tempo da simulação. As ondas e a altura usada para estourar as bolhas seguem o mesmo relógio. O passo da física, a massa, a gravidade e os parâmetros dos quadros permanecem iguais. A 100% o controle não escreve na escala do tempo.

Após a última vaga, a velocidade anterior volta antes dos retornados, zoom, eliminações, ranking e vitória. Há limpeza também ao interromper ou desativar o torneio. Uma pausa externa tem prioridade. Durante a corrida, scripts adicionais que dependam do relógio de jogo do Unity também acompanharão a redução.

A música continua em velocidade normal. O vídeo dura mais nos trechos de corrida e pode usar mais faixas. Mantenha a taxa de quadros **Constant** do Recorder, como na configuração enviada. O modo Variable do Recorder 5.1.8 usa o tempo acumulado dividido pela escala atual e pode gerar saltos de tempo quando a velocidade muda. A atualização preserva as configurações do Recorder.

## Arquivos

Os caminhos abaixo são relativos a `Assets/Pistas`.

| Scripts modificados | Função |
|---|---|
| Editor/JanelaTorneio.cs | Seletor, valor numérico, explicação de duração e botão 100% |
| Runtime/Torneio.cs | Preferência, aplicação e restauração da velocidade |
| Runtime/TesteDaPista.cs | Sinal de largada efetiva e relógio do ambiente |
| Runtime/AguaDoQuadro.Visual.cs | Tempo da superfície e das ondas |
| Runtime/AguaDoQuadro.BolhasDeAr.cs | Contato das bolhas com a superfície |

O ZIP inclui ainda cinco arquivos da versão A1, sem alterações nesta entrega. São `Editor/JanelaVisualDosEventos.cs`, `Runtime/AgendaVisual.cs`, `Runtime/ApresentadorDeEventos.cs`, `Runtime/ApresentadorDeEventos.Interface.cs` e `Runtime/PainelDeEventos.cs`. Não há cenas, .meta ou DLLs no pacote.

## Verificações externas

- Compilação dos 68 scripts de execução e 48 do Editor com Roslyn e referências do Unity 6000.4.11f1 e Recorder 5.1.8. Zero erros. Os 27 avisos já estavam na versão anterior.
- Teste do método do controle com interface simulada, 15 entradas, limites, reset, preferências antigas e transporte por JSON simulado.
- 768 torneios simulados com 12, 32, 50 e 100 participantes, totalizando 34.848 rodadas. Foram 33.696 Classic, 480 Second Chance, 240 WATER e 432 FIRE. Foram verificadas velocidades entre 50% e 100%, entradas fora dos limites, escala anterior, largada imediata e adiada, espera de enchimento, restauração e manutenção do plano.
- Oito interrupções e oito reinícios simulados. Nos testes de regressão, 19.800 planejamentos, 5.209 torneios e 128 cenários de abertura com e sem agenda. Os testes usaram lógica extraída dos scripts, com cenas, relógios, áudio, Recorder e chegadas controlados pelo teste.

O Editor Unity não estava instalado no ambiente de validação. A compilação e os testes externos não medem fluidez real, colisões, áudio gravado nem renderização.

## Teste rápido no Unity

1. Com eventos desligados, escolha uma semente manual, 50 bolinhas e uma eliminação. Compare a largada em 100% e em 80%. O controle deve continuar em 80% ao fechar e reabrir o painel.
2. Experimente 50%. Confira se a música e o zoom de eliminação mantêm o ritmo. A duração de vídeo das corridas deve aumentar.
3. Com 100 bolinhas, uma eliminação, repetição permitida e os dois eventos ligados, verifique a prévia. Observe a roleta, o enchimento WATER, a liberação das bolinhas, o FIRE e o retorno da Second Chance. As apresentações devem manter a duração configurada.
4. Interrompa o Play durante uma corrida lenta. Use **100%** e inicie outro torneio. Confira também o Play isolado da cena.
5. Grave um trecho curto com o Recorder em **Constant**. Confira fluidez, sincronismo de áudio, retorno ao ritmo original nas transições e a taxa de quadros do arquivo final.
