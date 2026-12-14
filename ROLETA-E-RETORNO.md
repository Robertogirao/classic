# Zappy Classic · Roleta e retorno em grupo

## Instalação no Windows

1. Feche o Unity. Guarde uma cópia de `Assets/Pistas` caso tenha edições próprias.
2. Extraia `Classic-Roleta-e-Retorno.zip` em uma pasta fora do projeto. Dispensa o comando **Import Package**.
3. Copie apenas **Editor** e **Runtime** para dentro de `Assets/Pistas` no projeto que você abre pelo Hub. Mescle as pastas e substitua os 11 scripts. Preserve os outros arquivos, inclusive os `.meta`.
4. Para confirmar a pasta, abra `Conferir-Roleta-e-Retorno.html` no Chrome ou Edge e escolha a pasta **Assets/Pistas** instalada. Procure **11 de 11 scripts atualizados**. A conferência é local, com acesso de leitura.
5. Abra o Unity e espere a compilação. Se faltar o novo controle, confira `Assets/Pistas/Editor/JanelaVisualDosEventos.cs`, se há pastas duplicadas e o primeiro erro vermelho do Console.

A atualização é cumulativa para o projeto com FIRE, WATER e a correção dos fundos. Inclui a agenda A1 e o controle de velocidade da corrida. Para desfazer esta atualização, feche o Unity e copie **Editor** e **Runtime** de `Restaurar-Antes-da-Roleta-e-Retorno.zip` da mesma forma. A restauração recupera os scripts imediatamente anteriores, com A1 e velocidade da corrida. Use sua cópia para restaurar edições particulares.

## B1 · Second Chance

Em **Torneio → Abrir painel**, marque **Second Chance** e expanda **Apresentação dos eventos**. Em **B1 · Second Chance**, deixe **Retorno simples (diagnóstico)** desmarcado para usar a animação.

| Controle | O que muda | Padrão |
|---|---|---|
| Entrada (s) | Apresentação antes da largada da repescagem | 2,19 s |
| Duração da animação de retorno em grupo (s) | Tempo total da saída da esteira até o centro, incluindo a recuperação das cores | 6 s |
| Retornados (s) | Tempo adicional para ler os nomes no centro, incluindo o desaparecimento | 2,91 s |

O novo controle fica logo abaixo de **Retornados (s)** e aceita de 0,7 a 15 s. Com os padrões, o retorno inteiro dura cerca de 8,91 s. Duas bolinhas sobem juntas nos mesmos 6 s que uma. Para testar uma sequência de 6 s com leitura incluída, experimente 4 s de subida e 2 s de leitura. O controle usa o tempo da gravação quando disponível e independe da velocidade de corrida, do tempo da entrada e da animação das eliminações.

A esteira mostra até 11 posições, além da reserva da campeã. Quem está visível sai de sua própria posição. Quem já passou pela janela reaparece brevemente na faixa, à direita quando houver lugar, com a colocação que tinha. O grupo começa em cinza e recupera a cor enquanto sobe. A faixa fecha as lacunas ao fim da subida. A ordem da corrida continua valendo. Uma cópia visual das posições anteriores permite concluir a animação sem atrasar a atualização lógica do ranking.

## C1 · Special Stages

Durante o giro, a imagem do torneio aparece com **90% de opacidade**. Uma base opaca impede que a parte transparente revele a pista. A prioridade é o wallpaper da paleta, seguido da imagem do torneio e, na ausência dos dois, do degradê da arena. O cenário elemental aparece suavemente depois de a roda parar, dentro do tempo de revelação já configurado. O resultado continua vindo do planejamento.

Use **Torneio → Prévia visual dos eventos** para conferir a roleta. Essa janela mostra a apresentação sem carregar a cena da pista. Teste a transição para o quadro real durante um torneio.

## Arquivos distribuídos

Sete scripts mudaram nesta atualização. Os caminhos são relativos a `Assets/Pistas`.

- `Editor/JanelaVisualDosEventos.cs`
- `Runtime/AgendaVisual.cs`
- `Runtime/ApresentadorDeEventos.cs`
- `Runtime/ApresentadorDeEventos.Interface.cs`
- `Runtime/PainelDeEventos.cs`
- `Runtime/PainelDeEventos.Apresentacoes.cs`
- `Runtime/Torneio.cs`

Os quatro arquivos complementares mantêm as versões entregues com o controle de velocidade.

- `Editor/JanelaTorneio.cs`
- `Runtime/TesteDaPista.cs`
- `Runtime/AguaDoQuadro.BolhasDeAr.cs`
- `Runtime/AguaDoQuadro.Visual.cs`

O ZIP inclui também `LEIA-ME.txt` e o verificador HTML. Ambos ficam fora do projeto. Nenhuma cena, paleta ou imagem precisa ser substituída.

## Validação externa

- Compilação externa com Roslyn, referências do Unity 6000.4.11f1 e Recorder 5.1.8. Passaram os 68 scripts de execução e 48 do Editor, inclusive a cópia instalada pelo ZIP. Os 27 avisos também existiam antes.
- Foram verificadas 18 sequências de roleta e 312 casos de retorno com uma a sete bolinhas. A simulação abrangeu posições visíveis e fora da faixa, tempos, escala, colocação e progressão das cores.
- Os testes de regressão incluíram 840 transições com o relógio da física parado, 19.800 planejamentos, 5.209 torneios lógicos completos, 768 simulações de controle de velocidade e 128 de abertura. Não houve falhas nos testes executados.
- Instalação em duas bases locais, restauração e comparação dos 1.406 arquivos. Conferência do verificador HTML em nove situações e seis leituras simuladas.
- A prévia MP4 reproduz externamente as posições e os tempos de uma roleta e de um retorno com três números de exemplo. Ela omite a corrida e partes do HUD. Não houve execução do Editor ou gravação pelo Unity Recorder neste ambiente.

## Teste no Unity

1. Com **Special Stages** ativo, confira FIRE e WATER. Verifique o instante anterior ao giro, a parada e a transição para a pista. O fundo original deve ocultar os obstáculos e o elemento durante todo o giro.
2. Ative **Second Chance**. Em **B1**, selecione 6 s de subida e 2 s para os nomes. Com uma ou várias bolinhas, confira a subida simultânea, a cor, o espaço da campeã e a continuidade da corrida.
3. Repita com um elenco grande, com fotos e bolinhas numeradas. Confira uma retornada fora da faixa e a reorganização das posições. Verifique o efeito em cinza nas fotos com o shader do projeto ativo.
4. Altere a velocidade de corrida e compare a duração da subida na gravação. Experimente também interromper o Play no meio do retorno e iniciar outro torneio.
5. Confira uma corrida Classic sem eventos. Verifique a gravação, o áudio e o encerramento com a campeã.

## Integridade dos downloads

| Arquivo | SHA-256 |
|---|---|
| `Restaurar-Antes-da-Roleta-e-Retorno.zip` | `eae9b0d1257ea53a2f815f5dd1fc81f94ca80f7438f76fe40c1d8570aaae14b9` |
| `Classic-Roleta-e-Retorno.zip` | `d7e2d13b7ea2418ec143d06806b270fd56272a4dffe8c9ff7c5af2bfc892fb8d` |
| `Previa-Roleta-e-Retorno.mp4` | `9c99512c68d0cf774d56721a3cb3c94870a17a5b8cada50603f31c91ea361507` |
