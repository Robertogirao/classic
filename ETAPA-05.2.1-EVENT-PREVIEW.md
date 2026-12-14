# Etapa 05.2.1 — Event Preview

**Classic / Zappy Marbles • Unity 6000.4.11f1**

A agenda A1 aparece no centro da abertura quando a competição tem eventos programados. Para ajustar o quanto a abertura escurece, abra **Torneio → Abrir painel → Planejador de eventos → Apresentação dos eventos → A1 · Agenda na abertura**. Marque **Event Preview** e use **Opacidade do escurecimento (%)**. O botão **Padrão** restaura só esse valor para 65%.

## Instalação e restauração

A base é a versão 05.2 com a correção de fundos WATER e FIRE, publicada também como 05.2.1. Os dois pacotes têm nomes diferentes. O Event Preview preserva a correção dos fundos. O ZIP de restauração volta ao estado imediatamente anterior ao Event Preview.

1. Feche o Unity e extraia `Classic-05.2.1-Event-Preview.zip` em uma pasta temporária.
2. Mescle a pasta `Assets` extraída com a pasta `Assets` na raiz do projeto, ao lado de `Packages` e `ProjectSettings`. Substitua apenas os seis scripts listados abaixo. Guarde antes qualquer edição local nesses scripts.
3. Mantenha as cenas, as paletas, as imagens, as configurações do projeto e os arquivos `.meta` existentes. O guia, a lista, as imagens e o vídeo ficam fora de Assets.
4. Reabra o Unity, espere a compilação e verifique o Console. Abra **Torneio → Abrir painel** e habilite **Special Stages**, **Second Chance** ou ambos para ver as opções de apresentação.

Para desfazer a atualização, feche o Unity e repita a cópia da pasta `Assets` usando `Classic-Restaurar-antes-Event-Preview.zip`. A restauração repõe os seis scripts da base. As preferências salvas pelo operador ficam no projeto.

## Configuração

| Controle | Padrão | Ajuste |
|---|---:|---|
| Event Preview | Ligado | Apresenta a A1 uma única vez, ao final da abertura. |
| Opacidade do escurecimento (%) | 65% | De 0% a 95%, em passos de 1%. O limite superior mantém parte da grade visível. |
| Entrada da agenda | 0,5 s | De 0,1 a 5 s. O fundo escurece e a agenda e as legendas aparecem. |
| Permanência | 3,5 s | De 0,1 a 15 s para ler os eventos. |
| Transição ao HUD | 0,8 s | De 0,1 a 5 s. Inclui a saída dos textos, a redução e o deslocamento da agenda e a volta da iluminação. |
| Escala máxima | 3,2× | De 1,25× a 5×. O painel respeita o espaço disponível, mesmo quando o teto é maior. |

O tempo padrão acrescentado é de **4,8 segundos**. A abertura de 2,5 segundos, por exemplo, passa a durar cerca de 7,3 segundos antes da sequência normal de largada. A animação de entrada das bolinhas conserva sua duração original. O painel mostra o total extra e salva os ajustes junto com as demais preferências do torneio.

Com **0%** de escurecimento, a agenda aparece sobre a abertura iluminada. Para omitir a agenda ampliada e manter a A1 da corrida, desligue **Event Preview**. Uma abertura com tempo zero ou um plano sem eventos sempre pula a prévia e não acrescenta tempo. Isso inclui sorteios que resultam em zero eventos mesmo com uma modalidade habilitada.

## O que o espectador vê

A composição da abertura permanece na tela com o elenco em suas posições finais. A camada escura cobre a abertura, incluindo o título e a faixa inferior, quando presentes. A agenda e as explicações são desenhadas acima dela. A opacidade do escurecimento é independente da opacidade da faixa A1 e do wallpaper da pista.

O título **SPECIAL EVENTS** aparece acima da faixa. Os números mostram os STAGES do plano congelado em ordem cronológica. A roleta e o símbolo B2 vêm da própria A1. Cada tipo presente ganha uma única legenda.

| Símbolo | Título | Legenda |
|---|---|---|
| Roleta | SPECIAL STAGE | Double elimination |
| B2 | SECOND CHANCE | Eliminated marbles can return |

A prévia não lê o nome dos elementos. A revelação continua na roleta do respectivo STAGE. A faixa mantém as fontes, cores, bordas, estados e proporções do tema. As legendas têm contorno discreto para leitura sobre imagens claras.

Na saída, os textos desaparecem antes do deslocamento. A própria faixa encolhe e segue para a posição que o tema calcula abaixo de QUALIFIED. A animação e o HUD usam o mesmo retângulo do contador, na mesma cena e com a mesma agenda. A preparação da largada só começa quando termina a transição. Se o STAGE 1 for especial, a roleta mantém sua vez depois da abertura.

## Teste rápido no Unity

Use a biblioteca da entrega com 76 quadros normais distintos e FIRE e WATER habilitados de 2 a 100 participantes. Ative **Permitir repetir quadros**. Desative **Usar só o pacote de 20** e **Semente aleatória**, deixe o quadro experimental manual desligado e use **Tempo de abertura** maior que zero. Na coluna de abertura, **0** é o cadastro de nome 0. **Livre** significa sem quadro fixo. Se a biblioteca ou os filtros mudaram, confira a sequência em **Gerar prévia**.

| Eventos | Elenco | Corte | Semente | Abertura | Special Stages | Second Chance | Agenda esperada |
|---:|---:|---:|---:|---|---|---|---|
| 0 | 50 | 1 | 5 | 0 | OFF | OFF | Classic sem tempo extra |
| 1 | 32 | 2 | 22 | Livre | ON | OFF | Roleta 1 |
| 1 | 12 | 1 | 13 | 0 | OFF | ON | B2 6 |
| 2 | 50 | 1 | 11 | 0 | ON | OFF | Roleta 2 e 3 |
| 2 | 100 | 1 | 1 | 0 | OFF | ON | B2 38 e 73 |
| 3 | 50 | 1 | 5 | 0 | ON | ON | Roleta 20, B2 30, roleta 31 |
| 4 | 100 | 1 | 1 | 0 | ON | ON | Roleta 13, B2 34, roleta 60, B2 70 |
| 5 | 100 | 1 | 14 | 0 | ON | ON | Roleta 28, B2 30, roleta 66, B2 71, roleta 90 |

Para 100 participantes, use bolinhas comuns ou um tema que tenha o elenco necessário.

1. Comece pelo caso com três eventos, em 1920 × 1080. Compare o plano da prévia com a abertura e o canto superior direito da corrida. Observe a transição quadro a quadro, especialmente se houver uma roleta já no STAGE 1.
2. Experimente 0%, 35%, 65% e 85% e clique em **Padrão**. O brilho da agenda deve ser o mesmo durante a permanência. Altere também os tempos e reabra o painel para conferir a persistência.
3. Teste uma paleta clara, uma escura e uma com A1 personalizada. Alterne entre **Completa**, **Logo e nome** e **Só bolinhas**. Verifique que a grade já terminou de entrar e não recomeça durante a prévia.
4. Desligue Event Preview e confira a abertura original com a A1 presente na corrida. Teste também Classic e abertura em zero.
5. Interrompa o Play durante a apresentação e reinicie com outra semente, depois com Classic. Confira que nenhum fundo escuro ou símbolo anterior ficou na tela.
6. Grave um torneio com o Recorder. Verifique a prévia no arquivo final, uma única abertura, música contínua, contador correto e a largada após a animação. Restaure a semente aleatória se ela for o seu padrão.

## Arquivos do projeto

| Script modificado | Responsabilidade |
|---|---|
| `Assets/Pistas/Editor/JanelaVisualDosEventos.cs` | Controles, tempo acrescentado e restauração da opacidade padrão. |
| `Assets/Pistas/Runtime/AgendaVisual.cs` | Configuração serializada, limites e tipos presentes na agenda. |
| `Assets/Pistas/Runtime/ApresentadorDeEventos.cs` | Fase de prévia e avanço por quadro, com o intervalo do Recorder quando disponível. |
| `Assets/Pistas/Runtime/ApresentadorDeEventos.Interface.cs` | Desenho da prévia somente durante essa fase e no evento Repaint. |
| `Assets/Pistas/Runtime/PainelDeEventos.cs` | Geometria e símbolos compartilhados da A1, escurecimento, legendas e transição uniforme. |
| `Assets/Pistas/Runtime/Torneio.cs` | Ordem entre abertura e primeira largada, sobreposição após a composição original e posição compartilhada do contador. |

Nenhum novo arquivo é necessário dentro de Assets. O projeto mantém o planejador, os quadros, as regras, os recursos da A1, B2 e DARK, a câmera, o áudio e o Recorder. A atualização não adiciona elementos novos.

## Verificações realizadas fora do Unity

| Verificação | Resultado |
|---|---|
| Compilação externa com Roslyn e referências do Unity 6000.4.11f1 | 68 scripts de execução e 48 do Editor, sem erros. Os mesmos 27 avisos da versão anterior. |
| Controle do escurecimento | Os 96 valores foram simulados. A única mudança no desenho durante a permanência foi a opacidade do fundo. O botão Padrão preservou os demais parâmetros. |
| Geometria e desenho da A1 | 20 paletas, 7 resoluções, 9 agendas de 1 a 5 eventos, incluindo STAGE 1 e números de três dígitos. As 1.260 combinações passaram nas verificações de centralização, proporção, ordem, legendas e destino. |
| HUD em corrida | Os comandos de desenho gerados em 10.800 chamadas simuladas antes e depois da atualização tiveram o mesmo resultado. |
| Abertura | 108 combinações de 3 modos, 6 padrões de entrada e elencos de 2, 12, 32, 50, 71 e 100. As posições finais permaneceram estáveis. |
| Integração | 128 torneios dirigidos, 48 com prévia e 80 com a prévia omitida. Três interrupções durante a animação e seis reinícios adicionais. Foram simuladas as chamadas da gravação e da fila musical. |
| Regressão | 19.800 planejamentos e 5.209 torneios simulados, com 2.176 Special Stages e 1.631 repescagens. |
| Pacotes | Extração e verificação de integridade do ZIP de atualização e do ZIP de restauração em cópia dos 1.406 arquivos da base. |

### Limites da validação

O Editor do Unity e o Recorder real não foram executados neste ambiente. Os testes de comportamento usaram código C# do projeto com objetos de cena, interface, relógio e gravação simulados. A renderização nativa das fontes, o vídeo gravado, o áudio, a persistência real das preferências e a fluidez no seu computador precisam de conferência em Play.

As prévias externas reproduzem as instruções de desenho do C# com os recursos de Jellyfish Fields. O vídeo inclui meio segundo da abertura completa antes dos 4,8 segundos de animação e termina quando a agenda chega ao canto. A corrida não faz parte da amostra.

- [Animação em 1920 × 1080, 60 fps](Event-Preview-05.2.1.mp4)
- [Comparação de opacidade](Opacidade-Event-Preview.jpg)
- [50 participantes e três eventos](Event-Preview-50.jpg)
- [100 participantes e cinco eventos](Event-Preview-100.jpg)
