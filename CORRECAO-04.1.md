# Classic · Correção 04.1 da Second Chance

Para o projeto com a **Etapa 04 já instalada**. Esta atualização contém somente os oito scripts modificados. Guarde uma cópia de eventuais edições locais nesses arquivos. Não é necessário abrir o Editor.log para instalar.

## Instalação

1. Saia do Play e feche o Unity. Se o Editor estiver travado, encerrar o processo pode descartar alterações não salvas e a gravação em curso.
2. Extraia **Classic-Correcao-04.1-Second-Chance.zip** fora do projeto.
3. Copie a pasta **Assets** para a raiz do projeto que já contém **Assets**, **Packages** e **ProjectSettings**. Mescle as pastas e substitua os oito scripts. Mantenha os arquivos .meta existentes.
4. Abra o projeto com o Unity 6000.4.11f1 e aguarde a recompilação. Em **Torneio → Abrir painel**, ative **Second Chance** e abra **Apresentação dos eventos**. A opção **Retorno simples (diagnóstico)** confirma a instalação. Por padrão, fica desligada para preservar a animação com os retratos.

## Teste curto

- Desligue **Gravar automaticamente** para o primeiro teste. Selecione o quadro de abertura **0**, permita repetir quadros e desligue **Usar só o pacote de 20**. Deixe vazio o quadro especial manual. Desligue **Semente aleatória**.
- Use **12 bolinhas**, **1 eliminação por rodada**, semente **75**, **Second Chance ligada** e **Special Stages desligados**. Selecione **Iniciar sem música**. A biblioteca da Etapa 04 prevê a repescagem no STAGE 6, com 5 elegíveis e 1 retorno. Deve aparecer **BACK IN THE RACE**, seguido do STAGE 7 com 8 participantes ativos.
- Para verificar três retornos, use **50 bolinhas**, corte **1**, semente **1** e mantenha somente Second Chance. A repescagem acontece no STAGE 26.
- Para conferir a integração, use **12 bolinhas**, corte **1**, semente **1** e os dois tipos de evento. WATER no STAGE 6, Second Chance no STAGE 7 e corrida normal no STAGE 8 com seis participantes ativos.
- Quando o teste passar, repita a configuração original com gravação e música. Restaure suas preferências de produção. A posição dos eventos depende da biblioteca, dos filtros e do quadro de abertura.

## Se ainda travar

1. Confira o arquivo pequeno **Logs/Classic-SC04.log** dentro da pasta do próprio projeto. Ele registra a última repescagem e a entrada na pista seguinte. Envie a última linha ou o arquivo todo, junto do número de bolinhas, corte, semente, tema e se estava gravando. Ele é reiniciado na próxima repescagem. A gravação desse registro é dispensada se a pasta estiver sem permissão de escrita.
2. Para isolar o desenho dos retratos, ative **Retorno simples (diagnóstico)** e repita o mesmo plano. Essa opção substitui apenas a tela animada de retornados por um aviso com seus números. Mantém a corrida, as vagas, o ranking, a entrada e a DARK.
3. Caso o Explorador do Windows também pare de responder, confira o espaço livre na unidade do projeto e na unidade da gravação antes de gravar outra sessão. Não é necessário apagar a pasta Library ou o projeto.

## Mudanças

O encerramento da repescagem não calcula a distância das bolinhas que continuaram eliminadas. Elas já têm ordem no ranking. Classic e Special Stages continuam usando o cálculo original. A validação das chegadas, o cálculo das vagas e a atualização do ranking permanecem iguais.

A última chegada, a preparação dos retratos e a próxima carga de cena ficam separadas. As texturas da apresentação são carregadas antes das corridas. O anúncio usa dados visuais preparados fora do desenho da interface e avança pelo tempo de cada frame, sem aguardar o relógio da física. O descarte da DARK tem um frame para ser processado antes da próxima cena. Em caso de exceção no desenho, o código interrompe a apresentação visual e registra um aviso, sem repetir o erro em todos os frames.

| Arquivos em Assets/Pistas | Mudança |
|---|---|
| Runtime/TesteDaPista.cs e Runtime/Torneio.cs | Chegada da repescagem, atualização da lista de ativos e troca de pista |
| Runtime/ApresentadorDeEventos.cs e Runtime/ApresentadorDeEventos.Interface.cs | Relógio da tela, registro curto e proteção do desenho |
| Runtime/PainelDeEventos.cs e Runtime/PainelDeEventos.Apresentacoes.cs | Texturas, retratos e aviso simplificado |
| Runtime/AgendaVisual.cs e Editor/JanelaVisualDosEventos.cs | Opção de diagnóstico |

## Validação

A compilação externa em C# com as bibliotecas do Unity 6 passou sem erros. O Recorder foi representado por uma interface de teste. Foram simulados 5.201 torneios completos, com 1.628 encerramentos de repescagem e 2.164 Special Stages. O teste comparativo com o relógio da simulação parado durante a captura ainda aguardava no frame 600 na versão anterior. A correção concluiu em 175 frames a 60 fps e passou de duas para zero chamadas síncronas de Resources.Load na tela de retorno.

Houve 60 testes com relógio parado, 28 combinações de apresentação, teste de falha gráfica simulada e teste com o caminho de log indisponível. O ZIP foi extraído sobre o checkpoint da Etapa 04 e os 1.275 arquivos finais foram conferidos. A reversão recuperou os 1.275 originais.

O Unity Editor não está instalado no ambiente de desenvolvimento. Não houve teste em Play, captura da Game View ou gravação real. O teste de relógio parado reproduz uma espera da apresentação. Não permite afirmar a causa do congelamento completo do Editor no computador de origem.

## Reverter apenas a correção

Com o Unity fechado, mescle a pasta Assets de **Classic-Reverter-04.1.zip** na raiz do projeto. Ele restaura os oito scripts da Etapa 04 anterior e, portanto, também pode reintroduzir o problema. O pacote de reversão não é necessário para a instalação normal.

