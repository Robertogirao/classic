# Zappy Marbles · Etapa 02 · Second Chance

O torneio agora aceita **Classic** e **Classic + Second Chance**. A prévia é opcional. A opção **Special Stages** continua disponível apenas para simulação e bloqueia os dois botões de início, mesmo se o sorteio resultar em zero especiais.

## Instalação

1. Use o projeto com a Etapa 01 já instalada e aprovada. Conserve uma cópia dessa versão para poder voltar a ela.
2. Saia do Play e feche o Editor. Localize a raiz que contém as pastas `Assets`, `Packages` e `ProjectSettings`.
3. Extraia `Classic-Atualizacao-Etapa-02.zip` nessa raiz. Mescle a pasta `Assets` e substitua os três scripts modificados. Evite criar uma segunda pasta `Assets` dentro da primeira.
4. Confira se `Torneio.SecondChance.cs` e seu `.meta` estão ao lado de `Torneio.cs`, em `Assets/Pistas/Runtime`.
5. Abra o projeto no Unity 6000.4.11f1, aguarde a compilação e confira o Console. Abra **Torneio > Abrir painel**.
6. No **Planejador de eventos**, desligue **Special Stages (prévia)**. Ligue **Second Chance** para permitir as repescagens. Para o Classic tradicional, deixe as duas opções desligadas.

## Rotina de produção

Com **Semente aleatória** ligada, use **Iniciar torneio** ou **Iniciar sem música** diretamente. Cada início sorteia uma nova semente. O painel resolve e valida a sequência completa antes do Play. Não é preciso gerar nem aprovar uma prévia a cada vídeo.

Para conferir o mesmo plano, desligue **Semente aleatória**, informe uma semente e use **Gerar prévia**. Depois inicie com os mesmos filtros, biblioteca, abertura, tamanho do elenco e corte por rodada. O número de etapas, os quadros, os momentos das repescagens e os totais devem coincidir. A semente define o planejamento. A chegada efetiva determina as identidades de quem volta e de quem vence.

A janela de prévia não substitui o sorteio automático da competição. Com a opção aleatória ligada, a sequência da prévia pode ser diferente da sequência executada. Para reproduzir uma prévia aleatória, use **Copiar semente** e informe esse valor no campo manual.

A tabela da Etapa 01 continua valendo. Em até cinco etapas de referência do Classic há zero repescagens. Entre seis e dez pode haver zero ou uma. Entre onze e cinquenta há uma. A partir de cinquenta e uma pode haver uma ou duas. O quadro manual de Água continua reservado ao Classic. A opção de Second Chance segue a biblioteca normal da prévia aprovada.

## Testes para fazer no Unity

### Teste curto com uma vaga

- Para o primeiro teste, desmarque **Gravar automaticamente** e escolha **Iniciar sem música**. Restaure suas preferências de gravação ao final.
- Selecione o cadastro **0** como **Quadro de abertura**. Use a biblioteca inteira, **Permitir repetir quadros** ligada, **Usar só o pacote de 20** desligada, **Quadro especial** manual vazio e uma eliminação por rodada.
- Com **Special Stages** desligado e **Second Chance** ligada, escolha **12 bolinhas** e semente manual **75**. Confira na prévia o STAGE 6. A largada dessa corrida deve ter cinco eliminadas e uma vaga.
- Inicie o torneio. Confira o texto **SECOND CHANCE** abaixo do contador. Quando a primeira bolinha válida chegar, o contador deve mostrar 1/1. Não deve começar a celebração da campeã nem aparecer outra tela de eliminação.
- O STAGE 7 deve largar com oito ativas. As quatro eliminadas restantes devem ocupar os lugares 12, 11, 10 e 9, conservando a ordem entre si. A única celebração definitiva ocorre após a etapa 13.

### Casos reproduzíveis do backup

Mantenha as configurações anteriores e varie somente o elenco e a semente. Se o tema limitar o número de bolinhas, use um tema com capacidade suficiente ou deixe **Tema de bolinhas** vazio para testar com números. Os resultados abaixo vêm da execução externa com os cadastros do backup fornecido.

| Elenco | Semente | STAGE | Quadro | Largada | Vagas | Ativas após | Fora após | Total de etapas |
|---:|---:|---:|---|---:|---:|---:|---:|---:|
| 12 | 75 | 6 | 68 | 5 | 1 | 8 | 4 | 13 |
| 40 | 3 | 21 | 75 | 20 | 2 | 22 | 18 | 42 |
| 50 | 1 | 26 | 45 | 25 | 3 | 28 | 22 | 53 |
| 50 | 75 | 28 | 39 | 27 | 3 | 26 | 24 | 53 |
| 64 | 31 | 35 | 64 | 34 | 4 | 34 | 30 | 68 |
| 100 | 34 | 37 | 29 | 36 | 4 | 68 | 32 | 112 |
| 100 | 34 | 68 | 45 | 62 | 7 | 45 | 55 | 112 |

As duas últimas linhas pertencem ao mesmo torneio. A segunda largada reúne as 62 bolinhas que estão fora naquele instante. As quatro voltas anteriores já foram descontadas. O Console registra a previsão e, depois de cada repescagem, os números das retornadas e os totais. Filtre por `[Second Chance]`. Se o Console estiver configurado para limpar o histórico ao entrar no Play, a linha de previsão emitida antes do Play pode ser apagada.

### Conferências de produção

1. **Ranking e identidades** — compare a esteira antes e depois de uma repescagem. Confira que os números retornados somem dela e participam da corrida seguinte com os retratos originais. A janela mostra até 11 eliminadas. O espaço da campeã permanece reservado. Se uma retornada cair novamente, deve entrar com a colocação correspondente à nova saída.
2. **Segunda oportunidade** — no caso de 100 bolinhas, confira as largadas de 36 e 62. Quem permaneceu fora disputa de novo. Uma retornada que foi eliminada outra vez também pode participar. A ocorrência de um retorno duplo depende das chegadas reais.
3. **Repetição e limites** — com 100 bolinhas, corte de 1 e a opção de repetir quadros desligada, o acervo do backup é insuficiente. O painel deve explicar o motivo antes do Play. Para testar 100 com essa duração, volte a permitir repetição. Ative **Special Stages** e confira o bloqueio dos dois botões, com e sem Second Chance.
4. **Interrupção** — interrompa o Play durante a repescagem. Desative Second Chance e inicie o Classic. Confira STAGE 1, elenco completo, esteira vazia e abertura única. Inicie em seguida outra competição com Second Chance.
5. **Áudio e Recorder** — use o teste curto com a sua pasta de músicas e a gravação automática habilitada. Verifique que a mesma captura acompanha abertura, repescagem, corrida seguinte e final. Confira a fila da trilha, o vídeo gerado, os créditos e o encerramento após a celebração. O som normal de uma eliminação posterior continua permitido.
6. **Aleatoriedade** — volte a ligar **Semente aleatória** e inicie duas competições sem solicitar prévia. Confira se a última semente sorteada mudou.

## Decisões de implementação

- O mesmo planejador abastece a prévia e o início. Na sessão são persistidos o número do STAGE, o nome e o caminho do quadro, o tipo da corrida, a largada, as vagas e o total de ativos esperado ao final. O motor confere esses dados, trabalha sobre uma cópia e não sorteia outros quadros.
- O Classic preserva o sorteio original, inclusive a abertura fixa. A Second Chance respeita os quadros normais disponíveis, seus limites, o filtro de pacote, a reserva de final e a configuração de repetição.
- O ranking já contém todas as eliminadas em ordem. Para a repescagem, apenas uma cópia dessa lista é embaralhada para a largada. As ativas aguardam. O processo de formação, os pontos de chegada, a prioridade de retorno da pista e a física permanecem iguais aos do Classic.
- Os primeiros 10% das eliminadas, arredondados para cima, retornam. A regra de elegibilidade considera a quantidade atualmente fora, com pelo menos duas elegíveis. A janela única vai de 40% a 60% do elenco inicial. As janelas duplas vão de 30% a 40% e de 60% a 70%.
- Os classificados são validados pelas próprias referências dos participantes. A reintegração preserva número, nome, imagem e áudio mesmo com nomes repetidos. Permanecem no ranking apenas os que não voltaram. A numeração é refeita do último lugar em direção ao primeiro sem reordenar os restantes.
- A cada transição são conferidos os IDs, o total original, o total ativo previsto e as posições. Uma divergência interrompe o avanço e mostra um erro. Nenhum resultado é inventado para fechar a etapa.
- A repescagem exibe uma identificação textual temporária e mantém a pista e o ranking atualizado por **0,75 segundo** após o preenchimento das vagas. Segue para o próximo quadro sem abrir telas de eliminação ou vitória. A campeã só é apresentada após a última corrida Classic.
- O início da apresentação, a fila musical e os comandos do Recorder continuam vinculados à mesma sessão. A configuração pendente é consumida uma vez e limpa na saída. O resultado fica disponível para a tela da campeã até a destruição do torneio.

## Arquivos da atualização

| Arquivo | Alteração |
|---|---|
| `Assets/Pistas/Editor/JanelaTorneio.cs` | Integra planejamento, validação, botões, semente e configuração enviada ao Play. |
| `Assets/Pistas/Editor/JanelaPreviaDoTorneio.cs` | Distingue a Second Chance disponível dos especiais somente simulados. |
| `Assets/Pistas/Runtime/Torneio.cs` | Executa a sequência, conduz as largadas, integra a transição simples e preserva a final. |
| `Assets/Pistas/Runtime/Torneio.SecondChance.cs` | Novo arquivo com verificação do plano, elegibilidade, reintegração e conferência do ranking. |
| `Assets/Pistas/Runtime/Torneio.SecondChance.cs.meta` | Novo identificador do script no Unity. |

Não houve alteração em cenas, cadastros, física, câmera, temas, scripts de áudio, Recorder ou regras de chegada. Os elementos, a roleta, o HUD definitivo, o ícone B2, a identidade DARK e as animações especiais continuam fora desta etapa.

## Testes executados externamente

A compilação com Roslyn e as bibliotecas do Unity **6000.4.11f1** não apresentou erros. O adaptador de gravação foi representado por suas assinaturas. Os avisos CS0649 vieram de arquivos preexistentes, sem avisos nos scripts alterados.

As verificações usaram os 77 cadastros normais do backup, referentes a 76 cenas distintas. O teste em .NET executou os métodos de planejamento, preparação da sessão, condução do torneio, registro de chegadas, eliminação e vitória com cenas, relógio, chegadas e serviços de áudio e gravação controlados. O transporte de dados foi simulado com serialização .NET. As chegadas forçadas pertencem exclusivamente ao ambiente de testes.

| Verificação | Resultado |
|---|---|
| Prévia e sequência preparada | 9.900 configurações com 2 a 100 participantes, todos os cortes válidos nos dois modos e repetição ligada. Todas coincidiram. |
| Classic | 4.950 comparações com o sorteio original. Mesmas cenas na mesma ordem. |
| Restrições | 114 casos inviáveis recusados antes do Play simulado. 16 bloqueios com Special Stages ligado, inclusive sorteios sem especial. |
| Semente automática | 80 inícios sem prévia obrigatória. Cada semente foi diferente da imediatamente anterior. |
| Torneios completos | 2.324 competições com uma única campeã. Foram 1.685 sem repescagem, 545 com uma e 94 com duas. |
| Vagas | 733 repescagens concluídas. 31 com uma vaga e 702 com várias, incluindo os quatro exemplos solicitados. |
| Retornos sucessivos | Nos 94 torneios com duas repescagens, as perdedoras da primeira estavam elegíveis na segunda. Em 79 casos controlados, a mesma bolinha voltou, caiu novamente, voltou pela segunda vez e foi campeã. |
| Vitória após retorno | 538 cenários dirigidos terminaram com uma retornada campeã. Esses valores verificam possibilidades e não estimam probabilidades. |
| Integridade | Foram conferidos identidade, ausência de duplicatas, preservação das ativas, somas, ordem relativa e colocação de cada eliminada. Chegadas duplicadas, inválidas ou incompletas foram recusadas. |
| Interrupções | O teste interrompeu uma repescagem, cancelou uma entrada no Play e verificou a limpeza para a sessão seguinte. Nove planos alterados e uma configuração de sessão inválida foram recusados. |
| Continuidade | Os comandos simulados de abertura, trilha, créditos e Recorder foram conferidos. Não houve reinício nem celebração por preencher uma vaga de retorno. |

Uma verificação adicional chamou os métodos da DLL compilada, fora do Editor, com 97 tamanhos de ranking. A geometria da esteira e o espaço reservado ao primeiro lugar foram conferidos em 300 combinações de largura e contagem sem renderização.

## Testes dentro do Unity e limites

**Nenhum teste da Etapa 02 foi executado dentro do Unity nesta entrega.** O Editor não está instalado neste ambiente. A aprovação em Unity informada pelo usuário é da Etapa 01. Ainda devem ser conferidos os carregamentos reais de cena, a serialização do Unity, a disposição do texto em cada tema, a física em Play, a reprodução musical, os créditos e o vídeo do Recorder. Os testes externos não substituem essa validação.

Para voltar à Etapa 01, feche o Unity, restaure os três scripts modificados a partir do backup e remova apenas os dois arquivos novos da lista. A cópia de segurança feita antes desta implementação contém os 1.194 arquivos do projeto com a Etapa 01. A Etapa 03 não foi iniciada.
