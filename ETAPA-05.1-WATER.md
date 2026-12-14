# Classic · Etapa 05.1 · WATER — Flooded Arena

**Base do pacote** — Etapa 04.1, Unity 6000.4.11f1. [Código publicado](https://github.com/Robertogirao/classic/commit/47bec21dde96ff475b618ec5018bcd52f360e27b) · [Lista de arquivos](ARQUIVOS-05.1.txt)

A primeira corrida WATER começa com a pista seca. A partir de 0,32 s de prova, a água sobe por 1,70 s até 78% da altura útil. As bolinhas atravessam rampas, estrelas em rotação, hélices e uma água-viva. Embaixo, as duas saídas de ar e o redemoinho central criam oportunidades de ultrapassagem. A chegada é a faixa verde. Os dois pontos amarelos nas extremidades usam o retorno normal da pista.

**Estado da validação** — O código foi compilado externamente, incluindo a integração com o Recorder. Os testes de lógica e as simulações físicas estão descritos no fim. O Editor Unity não estava instalado neste ambiente. Importação, Play Mode e captura de vídeo precisam de validação local.

![Composição externa com os sprites do projeto e bolinhas de um ensaio Box2D](WATER-Flooded-Arena.jpg)

## 1. Instalação sobre a 04.1

1. Feche o Unity e guarde uma cópia de segurança. Se personalizou scripts ou o catálogo, confira a lista de cinco arquivos substituídos ao final deste guia.
2. Extraia **Classic-Etapa-05.1-WATER.zip** fora do projeto. O ZIP contém a atualização incremental e o guia. Mantenha o ZIP de restauração separado.
3. Copie a pasta **Assets** extraída para a raiz que contém **Assets**, **Packages** e **ProjectSettings**. Mescle as pastas e aceite a substituição dos cinco arquivos da lista. Evite criar Assets/Assets. Copie os novos .meta e mantenha os antigos. Não há mudanças de pacotes ou configurações globais.
4. Abra no Unity 6000.4.11f1, espere a importação terminar e confira o Console. Abra **Pistas → WATER → Oficina e quadros → Abrir Flooded Arena**. Clique em **Verificar estrutura da cena**. A cena fornecida tem 14 peças WATER e 2 fontes de ar incluídas nessas 14 peças. Os dois pontos amarelos são do motor normal.
5. Use o Play da cena para testar livremente com 50 bolinhas por padrão. O teste livre usa a configuração local da pista. A roleta e o corte dobrado pertencem ao modo torneio.
6. Para a competição, abra **Torneio → Abrir painel**, ative **Special Stages** e confira a prévia opcional. O catálogo padrão já aponta para a nova cena. Caso use um catálogo personalizado, selecione-o na Oficina e use **Salvar e usar como WATER neste catálogo**. Confira os limites antes de iniciar.

**Se já usa o GitHub** — A alteração em main contém os mesmos 71 arquivos do projeto que estão no ZIP. Use uma forma de atualização por vez. O guia e as prévias ficam junto dos downloads.

## 2. Criar e editar outros quadros

A entrada **WATER** fica na barra da **Oficina de obstáculos**. Outra opção é **Pistas → WATER → Oficina e quadros**. Os prefabs ficam em `Assets/Pistas/Elementos/WATER/Obstaculos`. A biblioteca Classic continua separada.

| Quero | Como fazer |
|---|---|
| Começar sem as peças do exemplo | **Novo vazio** cria uma cópia da base fornecida, limpa os filhos de Obstaculos na cópia e conserva câmera, largada, paredes, fundo, chegada e ajustes. Adicione saídas de ar se quiser bolhas. |
| Variar uma pista pronta | **Salvar cópia e abrir** grava outra cena com outro nome. Escolha um nome inédito em **Assets/Pistas/Quadros Especiais**. Os controles ambientais pertencem à cena. |
| Inserir ou organizar peças | Clique no nome ou miniatura. Use W, E e R para mover, girar e redimensionar. Ctrl+D duplica, Delete remove e Ctrl+Z desfaz. No macOS use Command para os atalhos equivalentes. |
| Usar um movimento | Selecione a peça no Inspector. Ative ou desative **Movimento de Obstáculo**. Configure giro, velocidade, balanço ou o modo Personalizado já existente. A malha e o colisor acompanham o mesmo Transform. |
| Criar corrente ou emissão sem obstáculo físico | Use **+ Corrente local** ou **+ Saída de ar** e mova o objeto na Scene. Esses volumes não são sólidos. |
| Conferir a área de influência | Ative **Gizmos**. O ciano indica a região de corrente, violeta indica o redemoinho e círculos pequenos marcam as saídas de ar. Selecione **Editar ambiente no Inspector** para conferir as linhas de nível. A visualização de edição é aproximada. |
| Guardar e reabrir | Use **Salvar este quadro** ou Ctrl+S e abra a cena pela Oficina. Para manter alterações só nesta pista, edite as instâncias e não aplique as alterações ao prefab de origem. |
| Selecionar a pista usada no torneio | Confira **Catálogo de destino**. Clique em **Verificar estrutura da cena** e depois em **Salvar e usar como WATER neste catálogo**. A Oficina atualiza a referência da cena e ativa a ficha WATER. Os limites cadastrados permanecem. |
| Ajustar a capacidade | No Inspector de **Quadros Especiais/Elementos.asset**, abra WATER e atualize mínimo e máximo depois de testar a formação e os corredores. O padrão fornecido é 2 a 100. O planejador ainda exige duas sobreviventes após o corte dobrado. |

O catálogo aprovado mantém **uma cena ativa por elemento por catálogo**. É possível guardar várias cenas e escolher qual usar. O sorteio de várias pistas para o mesmo elemento não foi acrescentado. A Oficina lista as cenas da pasta especial, inclusive o protótipo para consulta. A inserção de peças fica reservada às cenas com **ArenaWater** ativo. O cadastro na biblioteca normal rejeita peças ou ambientes WATER.

A lista de peças é descoberta pela pasta de prefabs. Para uma variação, duplique um prefab WATER, dê outro nome e ajuste o sprite, o colisor e os componentes. Reuse os comportamentos existentes. Uma mecânica inédita ainda exigirá programação. As demais categorias elementais não foram desenvolvidas.

## 3. Controles do ambiente

Em **Editar ambiente no Inspector**, abra o componente Arena Water no objeto **Teste da pista**. Faça alterações fora do Play para persistir na cena.

| Grupo | Valores do quadro fornecido | Efeito |
|---|---|---|
| Inundação | Ligada, inicial 0, atraso 0,32 s, subida 1,70 s, máximo 0,78 | O relógio começa com a largada. A água sobe com entrada e saída suaves. Desligar a inundação mantém o nível inicial constante. Para pista seca, deixe o inicial em zero. |
| Resistência e gravidade | 1,15/s e compensação 0,39 | Resistência proporcional à velocidade e redução gradual da aceleração da gravidade. O mesmo cálculo vale para todo o elenco. |
| Flutuação | 0,085 | Empuxo adicional que cresce com a imersão. Compensação e flutuação têm teto combinado de 80% da gravidade. |
| Transição e velocidade | 0,12 s e 7,4 unidades/s | A fração submersa varia com a altura sobre o diâmetro. Ao passar do limite, aumenta a resistência. O limite é suave. |
| Corrente geral | Direita, intensidade 1,1, alternada a cada 1,55 s | Desmarque Alternada para direção fixa. Intensidade geral zero preserva as regiões locais. O interruptor Correntes desliga ambas. As setas mostram direção e intensidade relativa com tamanho, pulsação e quantidade. |
| Bolhas | Ligadas, até 8 no conjunto, intervalo padrão 0,58 s, até 3 por fonte | O intervalo é o tempo entre emissões em uma saída livre. As fontes dividem o limite total por rodízio. Limite global ajustável de 1 a 16. |
| Tamanho e subida | Raio de 0,18 a 0,34, subida de 2,55 unidades/s | Raio em unidades da pista. O transporte expande a bolha para envolver a participante. Para gerar bolhas maiores, mantenha a boca afastada do colisor. |
| Duração e proteção | Até 2,55 s desde a emissão, proteção por 2,15 s e até 2 capturas por bolinha no quadro | A bolha estoura ao encontrar a superfície, um novo contato sólido, bloqueio, expiração ou reposicionamento. A mesma bolinha não entra em duas bolhas simultaneamente. |
| Segurança | Alívio a partir de 15 s, retorno sem progresso em 8 s | As forças diminuem ao longo de 3 s e as novas capturas cessam. Uma bolinha sem progresso vertical pode usar o retorno normal. O teste da pista também tem retorno por imobilidade em 3,5 s. |

A água usa a altura entre a base das paredes e o teto de contenção. A onda visual discreta varia ao redor do nível médio usado para imersão. A água e as setas são desenhadas atrás dos sensores e das participantes. A paleta e o wallpaper do torneio ainda podem substituir o fundo do exemplo.

**Saídas e correntes** — A corrente local perde força com a distância e acompanha o centro da peça. Direita e esquerda são relativas à tela. A rotação da hélice não gira a direção da corrente. Regiões sobrepostas têm aceleração horizontal combinada limitada. A força lateral é reduzida perto dos sensores. O raio acompanha a maior escala do objeto. A boca da fonte usa coordenadas locais e as bolhas sobem em relação à tela. Se a abertura estiver seca ou obstruída, a fonte aguarda outra oportunidade.

**Segurança de física** — A força é proporcional à massa para gerar a mesma aceleração ambiental. Não há vantagem por identidade, imagem ou nome. O motor não muda a massa, o gravityScale, o amortecimento, as camadas ou os colisores das bolinhas. Durante o transporte, a bolinha continua dinâmica. A entrada amortece a velocidade de queda e a saída normal freia a subida. Não há teletransporte para conceder vaga. O retorno de segurança reutiliza a fila do motor. Uma pista personalizada totalmente bloqueada pode continuar impossível de concluir.

## 4. As dez peças

![Renderizações dos dez sprites](WATER-Obstaculos.jpg)

| Prefab | Função e ajuste |
|---|---|
| Coral Reef | Colisor ramificado. Evite colocar uma bifurcação estreita voltada para cima em rotas obrigatórias. |
| Anchor | Âncora sólida. Fixa por padrão. Pode receber os movimentos já cadastrados. |
| Giant Shell | Arco externo convexo que desvia sem formar uma cavidade de retenção. |
| Shipwreck | Rampa contínua. As lascas de madeira são visuais. Ajuste o ângulo no Transform. |
| Seaweed | Barreira com balanço leve. Desative o movimento para mantê-la fixa. |
| Starfish | Cinco braços e giro ajustável. O sinal da velocidade escolhe o sentido. |
| Jellyfish | Campânula translúcida e movimento vertical. **Rebatedor** escolhe o material elástico Pelagia ou o material normal ao habilitar a peça. |
| Propeller | Hélice sólida em rotação. **Gerar corrente** ativa o campo. Ajuste raio, direção, intensidade, alternância e intervalo. |
| Bubble Vent | Base rochosa. Ajuste **Boca** e **Largura da saída**. **Emissão própria** substitui intervalo, limite local e raios da configuração geral. |
| Whirlpool | Campo sem barreira sólida. Ajuste raio, atração e influência de 0,15 a 1,4 s. Atingido o limite, solta a bolinha, exige saída e aplica uma pausa. Regiões sobrepostas compartilham esse controle. O giro visual usa Movimento de Obstáculo. |

O primeiro quadro usa 4 Shipwreck, 2 Starfish, 1 Jellyfish, 2 Propeller, 2 Giant Shell, 2 Bubble Vent e 1 Whirlpool. Coral Reef, Anchor e Seaweed estão na biblioteca para novos desenhos. Foram usados sprites renderizados ortograficamente a partir de modelos originais 3D, com colisão 2D simplificada. O pacote contém os assets de jogo, sem dependência de Blender.

## 5. Integração e arquivos

- **Runtime/ArenaWater.cs** acompanha largada, reinício e fim da rodada. **Torneio.Water.cs** consulta a pista e a etapa atuais. No torneio, só habilita o ambiente na cena WATER autorizada e recusa a água experimental e a repescagem.
- **FisicaWater.cs**, **PecaWater.cs**, **SetasWater.cs** e **AguaDoQuadro.Flooded.cs** concentram ajustes, cálculo, regiões, sinais e simulação. Cada rodada tem dados próprios. As setas compartilham uma malha e o sistema reaproveita as bolhas.
- **Editor/OficinaWater.cs** e **Editor/InspectorWater.cs** permitem criar, editar, conferir e registrar o quadro.
- **Elementos/WATER** contém os 10 prefabs, 10 sprites, o fundo Estuario e o material Pelagia. **Quadros Especiais/WATER - Flooded Arena.unity** é a cena nova. **WATER - Provisorio.unity** foi preservada sem edição.
- Foram modificados somente **Editor/BibliotecaDeQuadros.cs**, **Editor/OficinaDeObstaculos.cs**, **Runtime/AguaDoQuadro.BolhasDeAr.cs**, **Runtime/AguaDoQuadro.Visual.cs** e **Quadros Especiais/Elementos.asset**. No catálogo, mudou apenas o GUID referenciado pela cena WATER.
- A água manual continua com o pré-enchimento original. A nova cena reaproveita a superfície, os limites, a textura de ar, a varredura de colisões e o transporte. Os recursos novos não usam busca síncrona de arquivos na transição de retorno. O HUD, a roleta, a DARK, o ranking, o áudio, a câmera, o Recorder e as regras de torneio mantêm seus scripts originais.

O inventário em **ARQUIVOS-05.1.txt** registra 66 adições, das quais 35 são arquivos .meta, e 5 substituições. Os 1.270 arquivos restantes da base foram preservados. O checkpoint integral da base foi utilizado para gerar e testar o ZIP de restauração.

## 6. Testes executados fora do Unity

| Verificação | Resultado |
|---|---|
| Compilação C# pelo Roslyn com referências gerenciadas do Unity 6000.4.11f1 | 64 scripts de execução e 45 do Editor, incluindo GravacaoDoTorneio e o Recorder 5.1.8 compilado dos pacotes oficiais. Zero erros. Os mesmos 27 avisos da referência anterior, sem aviso novo. |
| Cena, catálogo e prefabs | Referências locais e GUIDs resolvidos, 10 prefabs com os scripts esperados, 9 polígonos válidos e 1 campo livre. A câmera, os limites da arena e o gatilho de chegada foram comparados com o protótipo. Duas cópias do YAML foram gravadas e relidas com ajustes diferentes, sem alterar a original. |
| Lógica WATER | 19.690 verificações com métodos reais do motor e objetos de cena e colisões simulados. Níveis, transição, corrente, empuxo, redemoinho, limite de bolhas, captura exclusiva, proteção, liberação, reinício e interrupção. Os sete casos dirigidos incluíram superfície, obstáculo, tempo, reposicionamento, bloqueio, outra bolinha e fonte desativada. |
| Ensaio físico aproximado com Box2D | 72 de 72 corridas encerradas com 2, 4, 8, 16, 32, 50, 71 e 100 bolinhas, três sementes e três condições (seca, água sem bolhas e conjunto completo). Tempo simulado até a última chegada entre 2,88 e 15,10 s. O primeiro ensaio seco expôs uma parada. As fontes foram inclinadas e o simulador passou a reproduzir a reativação do corpo já feita pelo projeto. |
| Planejamento e fluxo | 19.800 planejamentos nos quatro modos, 4.950 comparações de Classic e 213 configurações inviáveis recusadas. 5.202 torneios simulados, 2.166 Special Stages e 1.629 repescagens concluídas. A bateria incluiu as duas ordens de transição direta e campeã única. |
| Regressão de apresentação e ranking | 18.937 verificações externas dos eventos, 4.709 verificações de reintegração e 300 combinações geométricas da esteira. Sem renderização do Unity. |
| Pacotes | Integridade ZIP, aplicação em cópia do checkpoint e comparação SHA-256 de cada arquivo após a reversão. |

**Limites** — Os testes de torneio substituem o motor da cena, os acionamentos de áudio e a gravação por objetos de ensaio. O Box2D externo aproxima colisões, movimentos, fontes e condições de largada. Os tempos e trajetórias não são previsões garantidas no Unity. A conferência de YAML não exercita o importador, Undo ou o salvamento do Editor. Nenhuma prévia foi capturada no Unity. Ainda não há medição de FPS, memória ou vídeo gravado pelo Recorder.

## 7. Roteiro de validação no Unity

1. **Cena e Oficina.** Confira o Console e clique em **Verificar estrutura da cena**. Em uma cópia, adicione os dez tipos, duplique, gire, redimensione, remova e desfaça. Teste o batedor e o movimento personalizado. Salve, feche e reabra. Faça outra cópia com nível inicial 0,5 e inundação desligada. Confira se a primeira manteve os ajustes.
2. **Mecânicas isoladas.** Na cópia, rode primeiro com nível zero e inundação desligada. Depois teste água fixa, subida progressiva, corrente geral, uma região fixa no sentido oposto e alternância. Observe entrada e saída da água e a direção das setas.
3. **Bolhas e redemoinho.** Mova uma saída para uma região livre e submersa. Acompanhe captura, subida, colisão, superfície e tempo de proteção. Experimente duas saídas sobrepostas e um limite global baixo. Passe pelo redemoinho e confira se a liberação ocorre mesmo na presença de duas regiões sobrepostas.
4. **Capacidade.** Teste a cena livre com 4, 12, 50 e 100 em Quantidade. Observe espaço de largada, desvio, passagem pelas hélices e comportamento das faixas amarelas e verde. No torneio, confira as vagas e a eliminação dupla.
5. **Continuidade.** Teste Classic sem eventos, somente Second Chance, somente Special Stages e ambos. Confira a agenda, a apresentação WATER antes da soltura, a classificação, a DARK na repescagem, a esteira e a final normal. Observe se a Hierarchy perde a água, as bolhas e as setas na troca de cena. Interrompa o Play durante uma captura, reinicie com Classic e confira se o ambiente sumiu.
6. **Vídeo.** Grave uma execução curta com música e outra sem. Confira um único início e encerramento, créditos, ausência de reinício da fila, quadros perdidos e áudio sincronizado. Compare o Profiler entre Classic e WATER com 100 participantes. Teste temas claros e escuros e confira a chegada em resolução de produção.

### Sementes de conferência

Use a biblioteca da 04.1 com o catálogo padrão da entrega, **Permitir repetir quadros** ligado, **Usar só o pacote de 20** desligado, abertura fixa no quadro **0**, sem Água manual, **Semente aleatória** desligada e **Special Stages** ligado. Confira **Gerar prévia** antes de iniciar. Alterações de filtros, elenco, disponibilidade ou quadros podem mudar o plano. A semente reproduz o planejamento, não determina o resultado físico.

| Elenco | Corte | Second Chance | Semente | Plano observado externamente |
|---|---|---|---|---|
| 32 | 2 | Não | 3 | WATER no STAGE 2, 30 na largada, 26 vagas, 4 eliminações. Classic no 3. |
| 12 | 1 | Sim | 1 | WATER no 6, Second Chance no 7 com 7 elegíveis e 1 retorno. Final no 12. |
| 50 | 1 | Sim | 2 | WATER no 25, Second Chance no 29 e WATER no 30 com 24 na largada e 22 vagas. |
| 100 | 1 | Sim | 3 | WATER nos 15, 38 e 100. Repescagens nos 35 e 66. Final normal no 109. |

## 8. Recuperação

Para voltar apenas ao protótipo, abra o catálogo e arraste **WATER - Provisorio.unity** para a ficha WATER. Para desfazer toda a etapa, use **Classic-Restaurar-04.1-antes-WATER.zip**. Extraia fora do projeto e siga **RESTAURAR.md**. A reversão completa exige retirar os arquivos novos e recolocar os cinco originais. O pacote oferece uma lista manual e um utilitário opcional em Python com verificação de integridade. Guarde antes suas novas cenas e personalizações.
