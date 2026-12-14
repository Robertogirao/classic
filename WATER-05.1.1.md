# WATER 05.1.1 · Largada com a pista inundada

**Atualização incremental para quem já instalou a 05.1.** O pacote substitui cinco scripts. A cena, os prefabs e os .meta ficam como estão.

## Instalar

1. Saia do Play, feche o Unity e guarde uma cópia das edições locais que tenha feito nos cinco scripts indicados abaixo.
2. Extraia **Classic-WATER-05.1.1.zip** fora do projeto. Mescle a pasta Assets extraída com a pasta Assets do projeto. Aceite substituir os cinco arquivos .cs. Não crie Assets/Assets.
3. Reabra o Unity. Em **Pistas → WATER → Oficina e quadros**, abra a Flooded Arena e clique em Play. No torneio, use a mesma ficha WATER já cadastrada na 05.1.

## O que observar

- No torneio, a roleta, a apresentação WATER e a espera geral de largada já configurada terminam antes de começar o enchimento. No teste livre, a espera do WATER começa com a formação.
- Enquanto a água sobe, as bolinhas ficam retidas. O relógio de prova, os emissores e as forças do ambiente só começam com a soltura. O nível final fica visível por um quadro antes da saída e não volta a zero com o início da corrida.
- Na configuração original, o atraso é de 0,32 s e a subida dura 1,70 s. A largada acontece logo depois de atingir 78% da altura da arena. Para encher imediatamente, ajuste **Atraso** para zero. O tempo de enchimento é adicional à espera geral configurada no painel do torneio.
- Com inundação desligada ou com nível inicial igual ou superior ao máximo, a pista usa o nível inicial sem acrescentar espera. Para uma pista seca, use nível inicial zero e inundação desligada.

## Ajustar a velocidade

Selecione **Editar ambiente no Inspector → Física subaquática → Freio na descida**. O novo multiplicador da resistência vertical é **1,7** por padrão. Use **1** para recuperar a velocidade de descida anterior e manter a largada com a arena cheia. Aumente para **2** se quiser testar uma descida ainda mais lenta. Salve a cena fora do Play.

O freio adicional atua quando a bolinha está descendo na água. Usa a mesma regra para todas as bolinhas. Não altera a massa, a gravidade do projeto, o empurrão lateral, a subida pelas bolhas nem o ritmo do Classic ou da Second Chance. O alívio de forças para evitar corridas prolongadas continua valendo.

## Conferência no Unity

1. Teste o Play livre com 4, 50 e 100 bolinhas. Confira a formação parada, a subida da superfície, a liberação única e o nível estável. Reinicie durante a subida.
2. Compare **Freio na descida** em 1 e 1,7. Confira uma captura por bolha, a subida até estourar e o retorno à descida.
3. Em torneio com Special Stages, confirme que a apresentação termina antes do enchimento, que o corte continua dobrado e que o quadro seguinte inicia sem água. Confira uma Second Chance e um Classic com eventos desligados.
4. Grave um teste curto para conferir a sequência completa no Recorder.

## Verificações externas

Compilação Roslyn dos 109 scripts com as referências gerenciadas do Unity 6000.4.11f1 e do Recorder 5.1.8. Nenhum erro. O ensaio de largada executou 24 combinações de teste livre e torneio, com 4, 50 e 100 bolinhas, a 15, 30, 60 e 120 quadros por segundo simulados. O teste isolado de queda livre submersa com os ajustes padrão, sem contato ou corrente, mediu 4,48 e 2,63 unidades/s após 10 s, redução de aproximadamente 41%. Esse percentual não se aplica ao tempo total da prova.

As 72 corridas no modelo Box2D externo terminaram. A regressão de lógica do torneio concluiu 5.202 torneios simulados. A verificação específica de largada usa métodos dos scripts com dependências de cena simuladas. O Editor Unity não estava disponível neste ambiente. A importação, a execução real em Play e a gravação precisam de conferência no Unity.

## Arquivos alterados e restauração

- Assets/Pistas/Runtime/TesteDaPista.cs
- Assets/Pistas/Runtime/ArenaWater.cs
- Assets/Pistas/Runtime/AguaDoQuadro.Flooded.cs
- Assets/Pistas/Runtime/FisicaWater.cs
- Assets/Pistas/Editor/InspectorWater.cs

Para voltar à 05.1, feche o Unity e mescle a pasta Assets de **Classic-Restaurar-WATER-05.1.zip** com a do projeto. Ele contém as versões anteriores dos mesmos cinco scripts. A reversão restaura a inundação após a largada e a descida original. Se personalizou algum desses scripts por conta própria, preserve a sua cópia.
