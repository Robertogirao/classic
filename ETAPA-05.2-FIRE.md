# Etapa 05.2 — FIRE | Volcanic Chaos

Atualização para o Classic com WATER 05.1.1. Base do projeto em Unity **6000.4.11f1**. A pasta Assets do pacote leva as mudanças da etapa, incluindo a cena e as artes. Os arquivos de outras etapas que já estão instalados permanecem no projeto.

## Como ver o FIRE rapidamente

**Para jogar a pista isolada**, abra **Pistas → FIRE → Oficina e quadros → Abrir Volcanic Chaos**. Aperte Play. O teste livre traz 50 bolinhas e aguarda todas chegarem, com o botão *Restart test*. Para testar o fechamento antecipado, mude *Eliminações por quadro* no componente *Teste da pista*. Esse campo do teste livre é o número efetivo de eliminações.

**Para ver a roleta, o HUD e a eliminação dobrada**, abra **Torneio → Abrir painel**. Use 32 participantes, corte normal 2, semente manual 22, sem quadro de abertura fixo, com Special Stages ligado e Second Chance desligado. Confira os demais controles na tabela de sementes. No plano testado, FIRE ocupa o STAGE 1 e o placar começa em **0/28 QUALIFIED**.

As imagens [Biblioteca FIRE](FIRE-Obstaculos.jpg) e [Volcanic Chaos](FIRE-Volcanic-Chaos.jpg) são prévias externas. A segunda usa os sprites da cena com posições de uma simulação externa. A composição omite a interface do torneio.

## Instalação

1. Encerre o Play e feche o Editor. Faça uma cópia do projeto local, principalmente se personalizou o catálogo, scripts ou cenas. A atualização parte de WATER **05.1.1**, que já tem o enchimento antes da largada e o freio na descida. Se ainda estiver na 05.1, aplique primeiro a [correção 05.1.1](https://raw.githubusercontent.com/Robertogirao/classic/f65d8863147530b081135afa8cfd5535a22b7477/Classic-WATER-05.1.1.zip).
2. Extraia **Classic-Etapa-05.2-FIRE.zip** em uma pasta temporária. A raiz do projeto é a pasta que contém Assets, Packages e ProjectSettings.
3. Mescle a pasta **Assets** extraída com a pasta **Assets** do projeto. Mantenha os arquivos que já estão lá e substitua apenas os oito listados em [ARQUIVOS-05.2.txt](ARQUIVOS-05.2.txt). Copie todos os novos arquivos .meta junto com seus recursos. Evite criar Assets/Assets.
4. Se você alterou **Quadros Especiais/Elementos.asset** na máquina local, preserve a sua cópia desse arquivo e seu .meta. Após compilar, abra o exemplo na Oficina FIRE, escolha seu catálogo e clique em **Salvar e usar como FIRE neste catálogo**. Assim você mantém sua pista WATER e suas outras configurações. O catálogo entregue usa 2 a 100 participantes para FIRE e WATER.
5. Reabra o projeto. Aguarde a importação, confira o Console e abra a Oficina. Use **Verificar estrutura da cena** antes de começar.
6. Teste sem gravação primeiro. Para verificar o Recorder, faça uma segunda execução com sua configuração de produção. O pacote não instala dependências ou trilhas.

## Corrida e prioridades

O catálogo padrão oferece **FIRE** e **WATER** para sorteio real. Os outros quatro elementos continuam como antes. Uma única cena por elemento pode estar ativa em cada catálogo. É possível manter várias cenas salvas e alternar a escolhida pela Oficina. O plano é congelado antes da competição. A roleta anuncia esse resultado e os tempos das erupções usam um gerador local separado.

A Volcanic Chaos tem 14 peças de nove modelos, dois pontos de retorno amarelos e a chegada original. As duas rochas frias do alto oferecem desvios sem fogo. A roda, as rampas das extremidades e os blocos incandescentes criam trechos de risco. O vulcão e o jato alteram trajetórias em tempos diferentes. O vórtice central é atravessável. A corrente pendular fica disponível na biblioteca para outras composições.

1. As forças e os temporizadores começam após a liberação da largada. Velocidade e massa normais permanecem durante a combustão. O aro laranja e a chama indicam perigo, sem substituir foto ou número.
2. O processamento da pista conserva a prioridade do sensor amarelo sobre o verde quando ambos são tocados no mesmo passo. As chegadas **válidas** do passo recém-simulado são confirmadas antes de processar expirações. Se a entrada válida coincidir com o fim do tempo de fogo, a classificação prevalece. Um corpo já suspenso não pode se classificar.
3. Cada contato válido pode iniciar uma única combustão. Um novo toque durante a queima não renova o prazo. O fogo vem de peças configuradas. Nem contato entre bolinhas nem onda de explosão transmite fogo.
4. Ao vencer o prazo sem vaga, a mesma bolinha sai da simulação física e fica oculta. A explosão gera uma onda única quando habilitada. Terminada a animação e a espera, a bolinha entra uma vez na fila de retorno existente. A busca evita lugares ocupados e tenta novamente se a largada estiver bloqueada. A proteção, indicada pelo aro claro, começa apenas após a recolocação física. A rotação e a velocidade são restauradas pela rotina de largada. O contador de vagas, o elenco e o ranking permanecem intactos nesse processo.
5. A proteção impede nova combustão. Impulsos continuam possíveis. A bolinha pode queimar e renascer novamente após o prazo, sem limite individual fixo.
6. Ao confirmar a última vaga, a pista cancela os efeitos e pedidos pendentes antes de medir as eliminações. Quem ainda esperava continua fora das vagas. A imagem fica congelada no último local para o zoom, sem reativar o colisor. A regra já usada pelo motor para corpos fora da simulação permanece válida. Eles ficam depois de quem tem distância física mensurável, com desempate por nome e número. Não há retorno extra ou colocação duplicada.
7. O torneio preserva a regra de duas vezes o corte normal, o mínimo de dois sobreviventes e a final Classic. Uma eliminação no FIRE continua elegível para uma Second Chance futura. A cena é limpa ao encerrar, reiniciar ou desativar o ambiente.

## Criar e editar pistas

Entre em **Pistas → FIRE → Oficina e quadros** ou clique em **FIRE** na barra da Oficina de obstáculos.

- **Novo vazio** copia a base do exemplo e limpa o grupo Obstaculos da cópia, inclusive os pontos amarelos ali colocados. Largada, paredes, fundo, câmera, chegada e ambiente permanecem. Escolha um nome novo em `Assets/Pistas/Quadros Especiais/`.
- **Salvar cópia e abrir** mantém a composição atual. Para não editar o exemplo, faça a cópia antes das alterações. Use as opções **Abrir** para reabrir quadros salvos.
- **Editar ambiente no Inspector** seleciona o objeto *Teste da pista*. O componente *Arena Fire* salva os ajustes na própria cena. O atlas Brasa deve permanecer atribuído.
- Clique na miniatura para inserir uma instância ligada ao prefab. Na Scene, use W para mover, E para girar, R para redimensionar, Ctrl+D para duplicar e Delete para remover. Prefira ajustes de instância e evite aplicar mudanças ao prefab se só quiser alterar uma peça.
- Em *Peça Fire*, configure o perigo, o tempo próprio e o comportamento. Em *Movimento de Obstáculo*, habilite ou desabilite o componente para escolher entre peça fixa e móvel. A configuração de movimentos anterior, incluindo Personalizado, continua disponível.
- Com a peça selecionada, veja os desenhos na Scene. O círculo do vórtice e o cone ou círculo da erupção acompanham a escala. A linha do emissor indica o alcance teórico sem colisões. O círculo tracejado é uma referência do raio de BLAST. O centro real da onda é a posição da bolinha no momento da explosão.
- **Verificar estrutura da cena** confere ambiente e pista ativos, câmera ortográfica principal, paredes, gatilho de chegada, sprites, corpos cinemáticos, colisores, atlas e mistura indevida com WATER. Não certifica que todos os caminhos são transitáveis. Deixe livres o espaço de largada e a chegada.
- **Salvar este quadro** conserva as edições. **Salvar e usar como FIRE neste catálogo** habilita apenas a ficha FIRE e aponta para a cena atual. Confira mínimo e máximo na ficha do catálogo se reduzir o espaço da largada. Se utilizar outro catálogo, escolha o mesmo no painel do torneio.
- Para criar uma variante reutilizável, salve outro prefab na pasta `Assets/Pistas/Elementos/FIRE/Obstaculos` com os componentes existentes. Os prefabs dessa pasta aparecem na categoria. O WATER mantém sua própria pasta, seus controles e os botões de corrente e saída de ar.

## Controles ambientais

As distâncias usam unidades da cena 2D. O diâmetro de referência da bolinha é 0,50. Os intervalos usam segundos do relógio da corrida.

| Controle | Inicial | Como afeta a prova |
|---|---|---|
| Combustão | Ligada | Permite ignição apenas nas fontes marcadas como incendiárias. |
| Tempo em chamas | 3 s | Prazo para chegar antes da explosão. Uma peça pode substituir esse valor. |
| Explosão e espera | 0,5 s + 0,5 s | Animação seguida do intervalo até o pedido de retorno. Pode haver espera adicional por espaço. |
| Proteção | 2 s | Começa no retorno efetivo. |
| Brilho | 1 | Intensidade dos efeitos de evento, de 0,2 a 1,5. |
| Ondas, raio e intensidade | Ligadas, 1,72 e 4,3 | A força cai com a distância e zera no limite. Desligar as ondas mantém a explosão visual e o retorno. |
| Atenuação | 1,28 | 1 é linear. Valores maiores concentram o efeito no centro. |
| Impulso máximo | 6 | Teto da variação de velocidade de todas as fontes somadas por passo. |
| Velocidade máxima | 13 | Teto para acelerar via FIRE. Preserva a queda natural que já esteja acima dele. |
| Erupções | Ligadas | As peças herdam o padrão ou usam Erupção Própria. |
| Intervalo, aviso e duração | 2,35 s, 0,54 s, 0,26 s | Aviso crescente antes de cada pulso. Cada bolinha recebe no máximo um impulso por pulso. |
| Raio e intensidade da erupção | 2,3 e 5,7 | A influência acompanha o maior eixo de escala, limitada a 6 unidades. |
| Radial e direção | Radial no vulcão, jato no geyser | Para mudar o modo em uma peça, ative Erupção Própria. Direção local 0 aponta acima, −90 à direita e 90 à esquerda. |
| Atraso e aleatoriedade | Atraso por peça, periodicidade fixa | O atraso desloca o primeiro aviso. O modo aleatório varia os intervalos com a semente da rodada. |
| Disparos | Ligados, até 16 no quadro | Limite geral e por emissor. Cada disparo termina no primeiro sólido, no participante atingido ou por tempo. Sensores de chegada não bloqueiam tiros. |
| Vórtices | Ligados | A influência é temporária. Regiões sobrepostas compartilham o tempo de exposição. |
| Aliviar após e duração do alívio | 12 s e 5 s | Diminui forças, espaça ativações e reduz as janelas comuns de ignição. Aos 17 s cessam os perigos ambientais novos. Queimas já iniciadas terminam. |
| Retorno sem progresso | 7 s | Solicita o retorno normal se a bolinha não avançar para baixo. O teste da pista também mantém o retorno por imobilidade de 3,5 s. |

O alívio é coletivo. Continuam valendo os colisores e movimentos normais das peças. Nenhum mecanismo concede classificação automática. Uma pista personalizada fisicamente fechada ainda pode impedir o término.

## Biblioteca de peças

| Peça | Incendeia por padrão | Impulso especial por padrão | Ajuste principal |
|---|---|---|---|
| Volcanic Rock | Não | Não | Rocha sólida. Rachaduras opcionais mudam somente a arte. |
| Mini Volcano | Não | Sim | Pulso radial. Ative Incendiária para contato e Incendiar na Erupção para alcançar a área. |
| Fire Geyser | Não | Sim | Jato direcional. No exemplo tem ajuste próprio e aviso defasado. |
| Lava Boulder | Sim | Não | Rocha giratória com combustão de contato. |
| Fire Wheel | Sim | Não | Roda giratória. Desmarque Incendiária na cópia para comparar duas versões na mesma pista. |
| Obsidian Spikes | Não | Não | Cristais sólidos com desvio nas faces. |
| Magma Platform | Sim | Não | Rampa ou barreira com ângulo editável. |
| Burning Chain | Sim | Não | Balanço pelo elo superior, com colisor acompanhando a corrente. |
| Fire Cannon | Sim | Sim | Atinge pelo disparo. Intervalo 2,6 s, velocidade 5,5, vida 1,65 s, até três simultâneos por peça no prefab. |
| Fire Vortex | Não | Sim | Região atravessável. Raio 1,9, atração 5,7 e duração 0,64 s antes da liberação. Requer saída e pausa para nova captura. |

A propriedade **Incendiária** é independente do impulso. No canhão vale para o disparo e no vórtice para a região. Em peças sólidas comuns, ativar **Impulso Especial** acrescenta um empurrão no contato. **Tempo Próprio** substitui apenas o prazo de combustão iniciado por aquela peça. O limite geral, os períodos de segurança e as condições de chegada valem para todas.

## Sementes reproduzíveis no painel

Use o catálogo padrão com FIRE e WATER ativos e limites de 2 a 100. Ative **Special Stages** e **Permitir repetir quadros**. Desative **Semente aleatória** e **Usar só o pacote de 20**. Remova o quadro experimental de água manual. Mantenha a biblioteca da entrega com 76 cenas normais distintas. Em *Quadro de abertura*, **0** é o cadastro de nome 0 e **vazio** significa nenhum quadro fixo. Os números abaixo pertencem à prévia executável do painel.

| Participantes | Corte | Semente | Abertura | Second Chance | Sequência a observar |
|---|---|---|---|---|---|
| 32 | 2 | 22 | vazio | OFF | FIRE 1, 32 na largada e 28 vagas. Classic 2. |
| 32 | 2 | 3 | 0 | OFF | FIRE 2, 30 na largada e 26 vagas. |
| 12 | 1 | 13 | 0 | ON | FIRE 5, Second Chance 6 com uma vaga. |
| 50 | 1 | 11 | 0 | OFF | WATER 2, FIRE 3. |
| 50 | 1 | 34 | 0 | OFF | FIRE 34, WATER 35. |
| 50 | 1 | 5 | 0 | ON | WATER 20, Second Chance 30, FIRE 31. |
| 100 | 1 | 14 | 0 | ON | FIRE 28, Second Chance 30, WATER 66, Second Chance 71, FIRE 90, final Classic 108. |

A semente fixa o planejamento com esses mesmos dados. O resultado físico e a ordem de chegada podem variar. Um catálogo alterado ou um filtro diferente pode mudar a sequência. Se o plano exigir três especiais distintos com a repetição desativada e só houver dois elementos compatíveis, o planejador mantém a rejeição prevista pelas regras.

## Verificações executadas fora do Unity

| Verificação | Resultado |
|---|---|
| Compilação Roslyn com bibliotecas gerenciadas da versão do projeto e referências dos pacotes | 68 scripts de runtime e 48 de Editor. Zero erros. Os mesmos 27 avisos anteriores, sem avisos novos. |
| C# do FIRE e rotinas reais de chegada, procura de espaço e retorno, com objetos e relógio simulados | 13.286 verificações aprovadas, incluindo contato repetido, proteção, nova queima, ausência de propagação, limite de impulsos, prioridade dos sensores, interrupção, reinício, liberação do vórtice, disparos, 100 explosões e retornos simultâneos. |
| Simulação acoplada do código C# com Box2D externo | 72 de 72 corridas encerradas. Elencos de 2, 4, 8, 12, 32, 50, 71 e 100. Três sementes. 24 corridas com padrão, 24 com fogo curto de 0,65 s e 24 com perigos desativados. |
| Padrão FIRE | 97 explosões, 97 renascimentos e 487 chegadas em combustão nas 24 simulações. No estresse, 645 explosões e 643 renascimentos, com dois retornos cancelados pelo fechamento da última vaga. |
| Planejamento e fluxo do torneio com dependências do Editor simuladas | 19.800 planos nos quatro modos e 5.209 torneios encerrados. 4.950 comparações do Classic com o sorteio anterior. 2.176 especiais concluídos e 1.631 repescagens. Inclui as transições indicadas na tabela. |
| Ranking e apresentação | 4.709 verificações de reintegração na DLL, 300 combinações da esteira e 18.937 verificações externas da apresentação com desenho simulado. |
| Regressão WATER | 55.942 verificações externas e 72 corridas aproximadas no Box2D, incluindo o enchimento antes da largada. |
| Recursos | GUIDs novos sem conflitos, referências da cena e dos dez prefabs, nove contornos sólidos e um campo sem colisor. Leitura de duas cópias YAML com ajustes independentes. Câmera, paredes, largada e gatilho de chegada comparados à base. |
| Instalação e reversão | Validação de CRC dos ZIPs, aplicação sobre a cópia e comparação por SHA-256. Reversão manual e por script até os 1.341 arquivos anteriores. O script também foi testado com edição divergente. |

## Limites e roteiro de validação real

**Não houve execução do Unity Editor neste ambiente.** A compilação usa as bibliotecas do Unity, sem iniciar o Editor. Os testes de fluxo usam substitutos para cena, interface, áudio e Recorder. As simulações externas aproximam colisões, sensores e movimentos. Não certificam a física nativa, a importação dos assets, a renderização, a velocidade na sua máquina ou a gravação final.

1. Abra o exemplo, confira a ausência de *Missing Script*, selecione as peças e verifique os guias de edição. Teste o botão de verificação. Crie uma cena vazia e outra por cópia, edite tempos diferentes, salve, feche e reabra as duas.
2. Na cópia, adicione a Burning Chain, gire e redimensione uma rampa. Duplique a roda. Deixe uma incendiária e outra fria. Confira colisores com os Gizmos e o balanço pelo elo superior.
3. Faça uma execução no padrão e outra com tempo em chamas de 0,65 s. Observe ignição, prazo sem reinício, onda sem contágio, desaparecimento completo, retorno sem sobreposição e proteção. Teste com retratos e números.
4. Para testar a chegada em chamas, coloque uma peça incendiária perto da saída com prazo de 3 s. Para forçar expiração, reduza o prazo e coloque outra peça na parte superior. Confira se a última vaga cancela as explosões e os retornos. Verifique o zoom, a lista de eliminados e a presença de uma só colocação por pessoa.
5. Teste o aviso do vulcão e do jato, o alcance do canhão, os limites por emissor e a liberação do vórtice. Faça uma prova com 100 participantes e alívio antecipado para verificar a redução dos perigos.
6. Interrompa o Play durante a queima e durante a espera. Reinicie a cena e depois rode Classic sem eventos, Second Chance isolada e os casos da tabela. Confira que o FIRE não deixa efeitos no WATER, no Classic ou na DARK.
7. Na sequência de 100 participantes, acompanhe roleta, agenda, contador, alternância, eliminação dobrada, classificação, ranking e final única. Grave uma execução e confira continuidade da música, créditos, arquivo gravado, consumo de memória e fluidez no Profiler.

Para reverter, use **Classic-Restaurar-05.1.1-antes-FIRE.zip** separado e leia **RESTAURAR.md**. A reversão inclui os oito arquivos originais e uma lista exata das adições a remover. Preserve suas criações locais antes de reverter.
