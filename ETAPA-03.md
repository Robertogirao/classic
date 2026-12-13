# Zappy Marbles · Etapa 03 · Special Stages e Second Chance

O pacote atualiza o **projeto que já tem a Etapa 02**. Os quatro modos usam o mesmo painel. A única cena elemental para execução é **WATER**, provisória, com a física normal. O objetivo deste teste é validar o corte dobrado, o ranking e a integração com as repescagens.

**Validação disponível** — Compilação e simulações externas concluídas. O Unity Editor e o Recorder real ainda precisam de validação em Play. As tabelas abaixo mostram previsões reproduzidas externamente com os cadastros do projeto enviado.

## 1. Instalação

1. Saia do Play, salve as cenas e feche o Unity. Guarde uma cópia da Etapa 02, especialmente se fez ajustes locais nos scripts.
2. Abra a pasta principal do projeto, onde ficam `Assets`, `Packages` e `ProjectSettings`.
3. Extraia `Classic-Atualizacao-Etapa-03.zip` nessa pasta. Mescle `Assets` e substitua os seis arquivos `.cs`. Evite criar `Assets/Assets`.
4. Confira em `Assets/Pistas/Quadros Especiais/` os arquivos `Elementos.asset` e `WATER - Provisorio.unity`, cada um acompanhado do seu `.meta`. Os identificadores desses arquivos preservam a referência do catálogo à cena.
5. Abra a versão do projeto, **Unity 6000.4.11f1**, aguarde a importação e a recompilação e confira o Console. Use **Torneio > Abrir painel**.
6. Para testar sem gerar vídeo, desative **Gravar automaticamente** e escolha **Iniciar sem música**. A rotina usa o painel do torneio para preparar a sessão. Abrir a cena WATER isoladamente e apertar Play executa somente o teste de pista.

## 2. Escolha do modo e do sorteio

| Special Stages | Second Chance | Modo |
|---|---|---|
| Desligado | Desligado | Classic com o sorteio original |
| Desligado | Ligado | Classic com repescagens |
| Ligado | Desligado | Classic com cortes dobrados em etapas elementais |
| Ligado | Ligado | Classic com os dois tipos de evento |

**Uso diário.** Deixe **Semente aleatória** ligada. Clique em **Iniciar torneio** ou **Iniciar sem música**. Cada início sorteia uma nova semente, prepara a sequência inteira e valida o plano antes de entrar no Play. A prévia continua opcional.

**Reprodução de um plano.** Desligue **Semente aleatória**, informe **Semente do sorteio**, clique em **Gerar prévia** e, se desejar, use **Copiar tabela**. Inicie sem mudar elenco, corte, filtros, abertura, acervo, catálogo ou opções de evento. A semente reproduz as etapas e seus números. As chegadas reais determinam as identidades das eliminadas, das retornadas e da campeã. Para reproduzir uma prévia aleatória, copie a semente e passe ao modo manual antes de iniciar.

**Simular catálogo** mantém o estudo lógico dos seis elementos. Essa prévia traz o aviso de simulação e pode mostrar fichas sem cena. Nenhuma simulação é encaminhada ao Play. Use **Gerar prévia** para conferir o plano executável. O botão de início sempre planeja com as fichas disponíveis.

## 3. Como conferir e configurar a WATER

- Em **Elementos (opcional)**, deixe o campo vazio para usar o padrão. Se houver um catálogo antigo selecionado, limpe o campo ou arraste `Assets/Pistas/Quadros Especiais/Elementos.asset` para ele.
- Selecione **Elementos** no Project. No Inspector, expanda **WATER**. Mantenha **Disponível** marcado, **Cena** apontando para `WATER - Provisorio`, **Mínimo** em 2 e **Máximo** em 100. Os nomes dos campos podem aparecer sem acentos no Inspector.
- Mantenha **FIRE, ICE, LIGHTNING, NATURE e EARTH** desmarcados. A referência de configuração da mecânica fica vazia. Ela está reservada a perfis futuros e não altera a física nesta etapa.
- A WATER tem caminho e identificador próprios. Ela reutiliza a montagem de `Cenas/Pista Exemplo.unity` sem alterar a original. O nome WATER identifica o evento. Enchimento, empuxo, bolhas e efeitos elementais ficam inativos. O antigo `Água.asset` permanece na opção manual **Quadro especial** do Classic, com os dois controles desligados.
- A cena provisória fica fora do sorteio normal, inclusive da repescagem. O torneio carrega a cena pelo caminho salvo no plano. Não é necessário incluí-la no Build Settings nem cadastrá-la como quadro normal.
- Para experimentar outras configurações sem editar o padrão, duplique o catálogo ou use **Assets > Create > Pistas > Catálogo de elementos** e selecione a cópia no painel. Salve a cena antes de conferir a prévia. Uma ficha habilitada exige cena exclusiva, limites válidos, um único teste de pista configurado, chegada com gatilho e câmera principal ativa.
- Se apenas uma ficha estiver disponível, ela pode atender a vários especiais mesmo com a repetição normal desligada. Com mais de uma ficha, o planejador prefere cenas distintas e respeita **Permitir repetir quadros**. O filtro **Usar só o pacote de 20** vale para a biblioteca normal. A abertura fixa conserva a prioridade da Etapa 02.

## 4. Primeiro teste recomendado

Use estes ajustes em todos os exemplos, salvo a exceção de abertura indicada na tabela.

| Campo | Valor |
|---|---|
| Quadro de abertura | Cadastro **0**, arquivo `Assets/Pistas/Quadros/0.asset`, que referencia `Cenas/42 1.unity` |
| Quadro especial manual | Vazio |
| Elementos | Vazio, para usar o padrão com WATER |
| Permitir repetir quadros | Ligado |
| Usar só o pacote de 20 | Desligado |
| Semente aleatória | Desligada |
| Tema de bolinhas | Vazio para usar números, ou um tema com capacidade suficiente |
| Idioma do torneio | Inglês, para comparar os rótulos |

1. Use **32 bolinhas**, **2 eliminações por rodada**, **semente 3**, **Special Stages ligado** e **Second Chance desligada**.
2. Clique em **Gerar prévia**. Devem aparecer 15 etapas. O STAGE 1 classifica 30. O STAGE 2 usa a WATER com 30 na largada, 26 vagas e 4 eliminações.
3. Inicie pelo painel e confira **SPECIAL STAGE — WATER**, **DOUBLE ELIMINATION** e o contador de **0/26 QUALIFIED**. As primeiras 26 chegadas válidas avançam.
4. As quatro eliminadas passam pelas telas normais. Devem ocupar os lugares 27 a 30. Somadas às duas da primeira etapa, são seis fora. O STAGE 3 começa com 26 ativas.
5. A última etapa é Classic, com uma vaga. Somente a final inicia a celebração da campeã.

### Outros exemplos com Special Stages e sem Second Chance

| Bolinhas | Corte | Semente | STAGE WATER | Largada → vagas | Eliminadas | Final Classic |
|---:|---:|---:|---|---|---|---:|
| 12 | 1 | 6 | 2 | 11 → 9 | 2 | 10 |
| 12 | 1 | 2 | 9 | 4 → 2 | 2 | 10 |
| 12 | 1 | 15 | 1, com abertura sorteada | 12 → 10 | 2 | 10 |
| 32 | 2 | 3 | 2 | 30 → 26 | 4 | 15 |
| 40 | 3 | 1 | 8 | 19 → 13 | 6 | 12 |
| 61 | 5 | 1 | 9 | 21 → 11 | 10 | 11 |
| 100 | 1 | 1 | 53, 77 e 80 | 48 → 46, 23 → 21 e 19 → 17 | 2 em cada | 96 |

Apenas no caso de semente 15, limpe o **Quadro de abertura** para permitir WATER no STAGE 1. Restaure o cadastro **0** depois. No caso de semente 2, as duas sobreviventes seguem diretamente para a final.

## 5. Exemplos com os dois controles ligados

Use corte **1**, abertura **0** e os demais ajustes do primeiro teste. As linhas de cada elenco pertencem ao mesmo torneio. A largada de uma Second Chance inclui somente quem está fora naquele momento.

| Elenco | Semente | STAGE | Tipo e quadro | Largada | Vagas | Ativas após | Fora após |
|---:|---:|---:|---|---:|---:|---:|---:|
| 12 | 1 | 6 | WATER | 7 | 5 | 5 | 7 |
| 12 | 1 | 7 | Second Chance · 75 | 7 | 1 | 6 | 6 |
| 12 | 1 | 12 | Final Classic · 7 Contrapasso | 2 | 1 | 1 | 11 |
| 50 | 1 | 8 | WATER | 43 | 41 | 41 | 9 |
| 50 | 1 | 23 | Second Chance · 69 | 23 | 3 | 30 | 20 |
| 50 | 1 | 30 | WATER | 24 | 22 | 22 | 28 |
| 50 | 1 | 51 | Final Classic · 54 | 2 | 1 | 1 | 49 |
| 100 | 3 | 15 | WATER | 86 | 84 | 84 | 16 |
| 100 | 3 | 35 | Second Chance · 12 Gangorra | 35 | 4 | 69 | 31 |
| 100 | 3 | 38 | WATER | 67 | 65 | 65 | 35 |
| 100 | 3 | 66 | Second Chance · 54 | 62 | 7 | 45 | 55 |
| 100 | 3 | 100 | WATER | 12 | 10 | 10 | 90 |
| 100 | 3 | 109 | Final Classic · 61 | 2 | 1 | 1 | 99 |

**Teste curto.** Com 12 bolinhas, anote as duas eliminadas no STAGE 6. Ambas devem largar no STAGE 7 junto com as cinco que já estavam fora. Apenas uma entre as sete volta. Confira a remoção da sua colocação anterior e as seis ativas no STAGE 8. A repescagem com uma vaga não encerra o torneio.

**Teste longo.** Com 100 bolinhas, os dois retornos coletivos trazem quatro e sete participantes. A segunda janela considera as 62 eliminadas naquele instante. O total de 109 etapas resulta de 99 etapas de referência, menos três cortes normais absorvidos pelos especiais, mais onze cortes pelas retornadas e duas corridas de repescagem. Confira a ordem WATER → Second Chance → WATER → Second Chance → WATER. O backup contém 77 cadastros e 76 cenas normais distintas. Este exemplo exige **Permitir repetir quadros** ligado.

Os registros `[Torneio]` no Console informam semente, etapas e eventos antes do Play. `[Second Chance]` identifica os números que voltaram. Desative **Clear on Play** se quiser manter o resumo inicial no Console.

## 6. Regras e decisões técnicas

A referência é o arredondamento para cima de `(elenco original − 1) / corte normal`. O planejador consulta a tabela uma vez, antes do Play. Cada opção desligada zera apenas o seu próprio tipo de evento.

| Etapas de referência do Classic | Special Stages | Second Chance |
|---|---|---|
| Até 5 | 0–1 | 0 |
| 6–10 | 1 | 0–1 |
| 11–20 | 1 | 1 |
| 21–35 | 1–2 | 1 |
| 36–50 | 2 | 1 |
| 51 ou mais | 2–3 | 1–2 |

- Os eventos seguem uma distribuição aleatória. Com os dois tipos presentes, o primeiro é um Special Stage e os demais alternam. Podem existir corridas Classic entre eventos. O planejador preserva a abertura fixa quando selecionada.
- Cada combinação permitida pela tabela é testada com a contagem integral. Antes de fixar o plano, a busca pode experimentar outras posições, cenas e combinações válidas da mesma faixa. Os descartes aparecem na prévia ou no Console. A busca tem limite de 8.192 tentativas de distribuição por combinação. Uma busca inconclusiva interrompe o planejamento. Se não houver plano viável, o painel explica o motivo e impede o início.
- O plano fechado guarda número, tipo, elemento, cena, largada, vagas e total ativo previsto. A sessão transporta a sequência completa. O motor confere os valores ao recebê-la e mantém uma cópia até o fim. Não há novo sorteio de eventos ou cenas durante a competição.
- O Special Stage substitui uma rodada normal e usa todas as ativas. Com corte normal `k`, a largada precisa ter pelo menos `2 × k + 2` bolinhas. O número de vagas é exatamente `largada − 2 × k`. Se o corte não couber, o planejador precisa encontrar outra posição válida.
- A ordem de eliminação segue distância à saída, nome e número. O torneio usa a mesma apresentação de eliminadas, a mesma esteira e a reserva de primeiro lugar da final. As eliminadas do Special Stage ficam elegíveis para qualquer repescagem futura enquanto estiverem fora.
- Uma repescagem exige pelo menos duas elegíveis. A janela única ocupa 40–60% do elenco original atualmente fora. Com duas repescagens, as janelas são 30–40% e 60–70%. Cada uma devolve 10% das elegíveis, arredondando para cima. Quem não volta permanece na sua ordem relativa. As posições são recalculadas, sem duplicar registros.
- Uma retornada pode disputar outro especial, cair de novo, voltar e ganhar. Cada transição confere as identidades, os totais e as posições. A última etapa é sempre Classic e tem uma vaga de campeã.
- O áudio de eliminação e eventuais pausas normais da trilha continuam seguindo os ajustes do torneio. A abertura, os créditos e o Recorder pertencem à sessão inteira. A saída do Play descarta a sequência pendente e limpa o estado das participantes.

## 7. Roteiro de verificação no Unity

| Teste | Como conferir |
|---|---|
| Classic | Desligue os dois controles e deixe o quadro manual vazio. Com 12 bolinhas, corte 1 e semente 75, espere 11 etapas normais. Confira também o comportamento habitual do antigo quadro de água se você o utiliza. |
| Apenas Second Chance | Use as mesmas 12 bolinhas, corte 1 e semente 75. Ligue somente a repescagem. No STAGE 6 largam 5 eliminadas para uma vaga. A final é o STAGE 13. |
| Apenas Special Stages | Faça o teste de 32 bolinhas. Repita os casos com cortes de 1, 3 e 5. Confira 2, 6 e 10 eliminações respectivamente e a quantidade de entradas no ranking. |
| Os dois eventos | Faça os testes de 12, 50 e 100 bolinhas da seção 5. Compare os eventos, as vagas, o quadro carregado e os totais com a tabela da prévia. |
| Identidade e ranking | Siga os números de algumas eliminadas. Confira a remoção de quem voltou, a ordem relativa das demais, as imagens originais e a nova colocação de quem cair outra vez. A esteira mostra uma janela do ranking. |
| Repetição do elemento único | Com 50 bolinhas, corte 1 e ambos os controles ligados, desligue a repetição de quadros. As duas WATER continuam permitidas. Confira que nenhum quadro normal se repete. |
| Plano inviável | Com 100 bolinhas, corte 1 e repetição desligada, o acervo normal do backup é insuficiente. Confira a explicação antes do Play. Depois volte a permitir a repetição. |
| Elemento indisponível | Em uma cópia do catálogo, desative WATER e mantenha as outras fichas desativadas. Com 32 bolinhas e corte 2, confira o bloqueio. Repita com WATER ativa sem cena, depois com mínimo 40. Restaure o catálogo padrão. |
| Simulação isolada | Use **Simular catálogo** e confira o aviso de simulação. Volte a **Gerar prévia**. No padrão, toda etapa especial executável deve ser WATER. |
| Interrupção | Pare o Play durante a WATER. Desligue os eventos e inicie outro torneio. Confira STAGE 1, elenco completo, ranking limpo e uma abertura. Repita com os dois controles ligados. |
| Sessão de vídeo | No exemplo misto de 12 bolinhas, selecione a pasta musical habitual, habilite **Gravar automaticamente** e use **Iniciar torneio**. Confira uma única abertura, uma captura contínua, continuidade da fila, créditos sem duplicação e o encerramento habitual após a campeã. Confira o arquivo de vídeo e o som. |
| Sorteio automático | Ligue novamente **Semente aleatória**. Inicie duas vezes pelo painel sem pedir prévia. Verifique se a última semente sorteada mudou. |

## 8. Resultados externos e limites da validação

Os testes abaixo rodaram **fora do Unity Editor**. Foram usados os cadastros do backup enviado, C# com Roslyn e .NET, além de referências do Unity 6000.4.11f1. O teste de fluxo executou os métodos de planejamento, preparação da sessão, torneio, classificação, eliminação e reintegração com chegadas controladas. Objetos de cena, tempo, renderização, transporte da sessão, áudio e Recorder foram representados por substitutos. As verificações do Inspector e da cena em disco também incluíram leitura dos arquivos YAML e dos identificadores do projeto.

| Verificação | Resultado |
|---|---|
| Compilação externa | 51 scripts de execução e 41 do Editor com 155 referências Unity. Zero erros. Os 27 avisos já existiam na Etapa 02. Foi usado um substituto para o adaptador do Recorder. |
| Biblioteca e cena | 77 cadastros normais, 76 cenas distintas e 15 cenas distintas no filtro de pacote. Referências do catálogo, modelo, largada, câmera e gatilho de chegada da nova WATER conferidas. |
| Planejamento dos quatro modos | 19.800 planos, com 2 a 100 bolinhas e todos os cortes possíveis, repetição ligada e abertura 0. A prévia, a sequência preparada e a reprodução pela mesma semente coincidiram. |
| Regressão | 4.950 planos Classic comparados ao sorteio original e 4.950 planos de Second Chance comparados ao planejador da Etapa 02. Nenhuma divergência. |
| Erros e disponibilidade | 213 configurações inviáveis de filtros e repetição recusadas. 18 casos de catálogo ou cena inválidos barrados nos dois botões de início. Catálogos sintéticos de dois e três elementos verificaram a preferência por cenas distintas. |
| Prévia e produção | 50 simulações lógicas cobriram os seis elementos. As execuções correspondentes usaram somente WATER nos especiais. Em 80 inícios automáticos, a semente mudou em relação ao início imediatamente anterior. |
| Torneios completos | 5.201 torneios simulados, 2.164 especiais e 1.628 repescagens. Houve 60 repescagens de uma vaga. Quatro torneios abriram com especial e 207 tiveram um especial imediatamente antes da final. |
| Integração | 50 torneios completos com três especiais e duas repescagens. Em 99 testes dirigidos do modo misto com duas repescagens, a mesma participante caiu em dois especiais, retornou duas vezes e venceu. Os resultados dirigidos demonstram possibilidade, não probabilidade. |
| Ranking e sessão | Conferidas conservação de elenco, identidade, desempate, renumeração, interrupção e próxima sessão. Na biblioteca compilada, a reintegração passou por 97 tamanhos de ranking e a geometria da esteira por 300 combinações de largura e contagem, sem renderização. |
| Áudio, créditos e gravação | As chamadas simuladas respeitaram a sessão, sem novo início ou término antecipado em eventos. Os arquivos de áudio e do Recorder permaneceram intactos. |

**Ainda sem validação dentro do Unity.** Não houve execução em Play nesta entrega. A importação e a inspeção real da cena, a física com muitas bolinhas, a legibilidade da faixa nas paletas, as animações, a continuidade audível da trilha e a captura do vídeo precisam da conferência da seção 7. O teste externo não mede desempenho nem garante que uma cena personalizada esteja fisicamente livre de bloqueios.

## 9. Conteúdo da atualização e reversão

O arquivo `Classic-Atualizacao-Etapa-03.zip` contém dez arquivos. A aplicação do ZIP sobre a cópia da Etapa 02 foi conferida por conteúdo. O resultado bate com os 1.200 arquivos da versão atualizada.

| Arquivo sob `Assets/Pistas/` | Mudança |
|---|---|
| `Editor/CatalogoDeElementos.cs` | Disponibilidade, limites, separação do catálogo e inspeção das cenas |
| `Editor/PlanejadorDeEventos.cs` | Compatibilidade, preferência por elementos distintos e reutilização do único disponível |
| `Editor/JanelaTorneio.cs` | Controles, sorteio executável, prévia e envio da sequência à sessão |
| `Editor/JanelaPreviaDoTorneio.cs` | Identificação da prévia executável e da simulação lógica |
| `Runtime/Torneio.cs` | Classificação pelo corte planejado, identificação textual e proteção da final |
| `Runtime/Torneio.SecondChance.cs` | Validação dos dois tipos de evento, alternância, cena exclusiva e corte exato |
| `Quadros Especiais/Elementos.asset` e `.meta` | Novo catálogo padrão de seis fichas |
| `Quadros Especiais/WATER - Provisorio.unity` e `.meta` | Nova cena exclusiva para a validação |

SHA-256 do ZIP — `4f8d17188d9ce5fa57533241e34b0145a2511f0946d60fca303c684b95c0f354`

Para voltar à Etapa 02, feche o Unity, restaure os seis scripts anteriores e remova somente os quatro arquivos novos indicados nas duas últimas linhas, ou restaure a cópia feita antes da instalação. Preserve `Água.asset` e os demais arquivos originais.

A entrega fica na Etapa 03. O HUD definitivo, a roleta, a identidade DARK, as animações especiais e as físicas elementais continuam fora deste pacote.
