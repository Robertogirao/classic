# Classic 05.2.1 — Fundos de WATER e FIRE

## Instalação sobre a versão 05.2

1. Feche o Unity. Extraia `Classic-Fundos-05.2.1.zip` em uma pasta temporária.
2. Copie a pasta `Assets` extraída para a raiz do projeto, no mesmo nível de `Packages` e `ProjectSettings`. Mescle as pastas e substitua apenas os dois arquivos .cs indicados abaixo. Se editou esses scripts localmente, guarde uma cópia antes.
3. Reabra o projeto e aguarde a compilação. Mantenha a paleta e o wallpaper que já utiliza. A seleção do fundo é automática.

Para voltar à versão 05.2, feche o Unity e repita o procedimento com `Classic-Restaurar-05.2.zip`. O arquivo restaura os dois scripts da versão 05.2 original.

## Resultado esperado

| Etapa | Fundo durante a corrida |
|---|---|
| WATER — Flooded Arena | Imagem aquática da cena, `Estuario.png` |
| FIRE — Volcanic Chaos | Imagem vulcânica da cena, `Caldeira.png` |
| Classic | Fundo definido pelo tema e pelas opções do torneio |
| Second Chance | Tema do torneio com o tratamento DARK / Pulso Esmeralda |

A mudança vale para a corrida e para a prévia que aplica a paleta. A cada cena o jogo procura o componente ativo ArenaWater ou ArenaFire junto ao Teste da pista e preserva a imagem do fundo da arena. Por isso uma cópia renomeada na Oficina também pode usar sua própria arte. Se você personalizou uma cena, confira o **Sprite Renderer** de **Arena → Fundo → Visual**. O objeto e o componente precisam estar ativos, com a imagem atribuída. A atualização mantém as imagens e as cenas da 05.2. Se faltar a imagem, o jogo continua usando o tratamento normal do tema.

## Arquivos modificados

- `Assets/Pistas/Runtime/PaletaNaPista.cs` preserva a imagem, a cor e a escala do fundo elemental ao aplicar a paleta. As demais partes da pista continuam recebendo as cores do tema.
- `Assets/Pistas/Runtime/WallpaperDoTorneio.cs` limpa o wallpaper anterior e evita sobrepor outro à arte do quadro especial. A regra também vale quando o enquadramento de gravação usa uma cópia do fundo.

Nenhuma cena, paleta, arquivo .meta ou referência de imagem foi alterada. O ajuste também preserva a câmera, a física, o HUD, o ranking e as regras do torneio.

## Conferência no Unity

Abra **Torneio → Abrir painel** e escolha um tema cujo fundo seja fácil de reconhecer. Para o teste mais exigente, use um wallpaper com opacidade de 100%. Ative **Special Stages** e **Permitir repetir quadros**. Desative **Semente aleatória** e **Usar só o pacote de 20**. Deixe o quadro experimental de água manual desativado. Use a biblioteca da 05.2 com FIRE e WATER disponíveis para 2 a 100 participantes.

| Participantes | Corte | Semente | Quadro de abertura | Second Chance | Sequência para comparar |
|---|---|---|---|---|---|
| 50 | 1 | 11 | Cadastro de nome **0** | OFF | Classic 1 → WATER 2 → FIRE 3 → Classic 4 |
| 32 | 2 | 22 | Nenhum fixo | OFF | FIRE 1 → Classic 2 |
| 12 | 1 | 13 | Cadastro de nome **0** | ON | FIRE 5 → Second Chance 6 → Classic 7 |

Confira a sequência em **Gerar prévia** se tiver alterado o catálogo ou os filtros. Durante o Play, observe a pista depois da roleta. Verifique a volta do tema na etapa seguinte. Repita com o wallpaper desligado e uma paleta com degradê, depois com o enquadramento usado para gravar. Ao terminar, restaure a opção de semente aleatória se for seu padrão.

## Validação externa

- Compilação de 68 scripts de execução e 48 do Editor com as bibliotecas do Unity 6000.4.11f1. Zero erros e os mesmos 27 avisos da versão 05.2.
- 586 casos simulados em C# em cada versão, incluindo diferentes opacidades, paletas, cópia do fundo de gravação, prévias, transições e ausência de imagem. Na versão anterior houve 108 substituições pelo degradê e 96 sobreposições por wallpaper, com casos em comum. Na versão corrigida, zero ocorrências dos dois problemas.
- Conferência das imagens, GUIDs, componentes e hierarquia nas duas cenas oficiais. As outras 105 cenas examinadas não incluem os componentes elementais.
- Regressão externa com 19.800 planejamentos, 5.209 torneios simulados e testes da interface de eventos.

Os testes de seleção de fundo executaram os scripts com objetos de cena simulados. Esta validação cobre a escolha das imagens. A aparência final na janela Game e no vídeo do Recorder ainda precisa ser conferida no Unity.
