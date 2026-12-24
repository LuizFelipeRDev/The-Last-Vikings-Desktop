# Changelog

Todas as mudanças relevantes do port desktop. Formato baseado em
[Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e versionamento
semântico.

## [Não lançado]

## [0.4.0] - 2026-12-24

### Adicionado

- Menu de atalhos da cidade (ícone `+` no canto superior direito): o botão
  `Start` do controle abre e fecha o mesmo menu nas telas em que o `+` aparece.
  Com o menu aberto, as setas e o D-pad movem o lock-in de item em item — os
  mesmos cantos dourados da mira da cidade e dos painéis, com pulso e texto em
  ouro claro — e `E` (ou `RT`) entra no item marcado. `Esc`, `B` ou `Start`
  fecham o menu; enquanto ele está aberto, as setas e o D-pad não arrastam a
  cidade nem movem a mira das lojas atrás dele, e o menu `F1` continua
  consumindo os botões.
- Remapeamento dos 5 botões de ação do controle no menu `F1`: clique numa linha
  (`CLICK AT POINTER`, `INTERACT / CONFIRM (E)`, `FIRE WEAPON (Q)`,
  `SPACE / ROW (NAVIGATION)` ou `OPEN TOWN MENU`) e pressione `A`, `X`, `Y`,
  `LB`, `RB`, `LT`, `RT` ou `Start` para trocar o comando; se o botão já
  estiver em outra ação, as duas trocam de lugar. Padrões: `A` clica, `RT`
  interage/confirma (`E`), `LT` atira (`Q`), `Y` segura `Espaço`/ROW e `Start`
  abre o menu da cidade. `B` continua fixo como voltar/cancelar
  (`Esc`), com o rótulo `BACK / CANCEL`. O mapa fica salvo em `InputConfig.txt`
  fora do save, mantendo compatibilidade com o formato antigo, inclusive
  arquivos sem `fire=`. Enquanto o menu está aberto, teclas e botões do
  controle não acionam o jogo atrás dele.
- Foco por teclado/controle na tela de Opções: a mira dourada aparece ao chegar
  e marca a Loot Cave e as corujas disponíveis. As quatro setas movem a mira na
  direção pressionada e `E` (ou `X` no controle) ativa o alvo marcado, abrindo a
  Loot Cave ou a tela da coruja. Corujas ocultas, desativadas ou offline não
  recebem foco; `←`/`→` só trocam de tela quando não há alvo naquela direção.

### Alterado

- Combate: o disparo foi separado da interação. `Q` (ou `LT` no controle)
  atira nas batalhas naval e terrestre; `E` (ou `RT` no controle) continua
  confirmando, interagindo e entrando na cidade no mar, sem disparar. Isso
  evita entrar numa cidade por engano ao atirar durante a batalha naval.
- Vitória terrestre: o prêmio de HS da primeira vitória em cada cidade passou
  de **10 / 20 / 30 HS** para **40 / 50 / 60 HS** (60% / 30% / 10%). Repetir
  uma batalha já vencida paga **1/5** disso: **8 / 10 / 12 HS**.
- Barreira da cidade: na raid que quebra a barreira de uma cidade **pela primeira
  vez**, o ouro do painel de recompensa da batalha é multiplicado por **3**. O
  valor é multiplicado antes de ser entregue e exibido; como a vida da barreira
  não regenera, o bônus acontece uma única vez por cidade.
- Navio fantasma: a bola de recurso deixou de sortear o tipo na hora da compra.
  Tocar na bola abre um seletor com as quatro opções (madeira, pregos, corda,
  pano) e o preço subiu de **100** para **120 HS** por 80 unidades (**1,5 HS**
  por unidade). O seletor tem cabeçalho `SELECT`; fechar com `BACK` não cobra
  nada e reativa a bola. O painel do ícone `?` continua só informativo e as
  linhas mostram o preço fixo em vez da antiga chance de 25%.

### Corrigido

- Estaleiro: ao comprar um navio novo de capacidade menor, tripulantes que
  ficavam presos ao navio antigo apareciam fora do casco no porto. Agora eles
  voltam a caminhar pela cidade e o cálculo dos assentos usa o tipo real do
  navio.

## [0.3.0] - 2026-12-20

### Adicionado

- Foco por teclado/controle no navio do cais: ao chegar na tela do porto a mira
  dourada aparece em volta do navio e `E` (ou `X` no controle) abre o menu de
  seleção de rota da raid sem precisar mover o mouse ou o ponteiro virtual.
- Navegação por teclado no menu de zarpar (seleção de rota de raid): as setas
  movem a mira dourada entre os ícones disponíveis (Solo Adventure, Dailies,
  Missões, Ghost Merchant, Multiplayer e World Boss) e `E` escolhe o ícone
  marcado. Ícones bloqueados ou ocultos são ignorados e o botão de voltar também
  pode ser focado e confirmado com `E`.
- Botões de lojas e painéis operáveis só pelo teclado: as setas movem uma mira
  dourada de botão em botão e `E` confirma (abre, compra, equipa ou ajusta).
  Funciona no mercador viajante, recrutamento, heróis, atribuição de armas,
  taverna de poções, estaleiro, dicas, troca de ouro, compra de HackSilver,
  alquimista, fusão de armas e painéis de moeda premium. Na atribuição de
  armas, `Delete` desequipa a arma ativa ou equipa uma arma da reserva;
  `Shift`+`↑`/`↓` continua como arrasto vertical fino. A lista de armas da
  reserva rola sozinha para manter o ícone focado inteiro dentro da moldura; na
  seleção de heróis a lista de heróis também rola para acompanhar o herói focado,
  inclusive inteiro na última linha.
- Loot Cave: barra de giros no topo da tela da caverna, no visual da barra de
  estamina: cada segmento é um giro guardado (até **12**); o saldo fica salvo
  até ser gasto e para de encher quando a barra lota.
- Menu `F1` de configuração de entrada com suporte a **controle/gamepad**: a
  primeira opção liga/desliga o controle (salvo em `InputConfig.txt` fora do
  save). Com o controle ativo, o stick esquerdo move um ponteiro na tela, o
  D-pad reproduz as setas do teclado (foco nos painéis e troca de telas na
  cidade), `A` clica no ponteiro, `B` volta (`Esc`), `X` interage/dispara (`E`)
  e `Y` segura `Espaço` no ponteiro. O overlay mostra o mapa de cada botão e o
  ponteiro é desenhado como uma cruz dourada na cidade, nos menus e nas
  batalhas.

### Alterado

- Loot Cave: o prêmio de **250 ouro** caiu de **5%** para **3%**.
- Loot Cave: o bônus do 6º giro deixou de ser **50 HS** fixos e virou um sorteio
  de **20 HS (70%)**, **30 HS (20%)** ou **60 HS (10%)** — média de **26 HS**.
- Loot Cave: os giros normais dão **2 / 4 / 8** recursos (70% / 20% / 10%) no
  lugar de 5 / 10 / 20.
- Loot Cave: a caverna agora guarda **giros**: cada ponto de estamina gasto numa
  batalha marítima ou terrestre rende **1 giro**, com teto de **12** (dois ciclos
  de 6; o 6º e o 12º giro pagam HS). Resgatar a recompensa diária enche a
  caverna até o teto.
- Batalha terrestre repetida: vencer de novo uma cidade já conquistada passou a
  pagar **2 / 4 / 6 HS** (60% / 30% / 10%) na faixa do painel de recompensa, em
  vez de não pagar nada. A primeira vitória continua valendo **10 / 20 / 30 HS**.
- Recarga de estamina: passou de **20 HS** fixos para **2 HS por ponto**
  restaurado (piso de **20 HS**), e o preço exibido no painel já é o valor
  cobrado. Na prática a recarga custa **20–70 HS**.
- Save v65: guarda o saldo de giros da Loot Cave. Saves v64 convertem o sinal
  antigo: caverna liberada vira **12 giros** e caverna recarregando vira **0**.
- Navio fantasma (Black Hand): deixou de estar sempre disponível. Cada
  recompensa diária resgatada dá **+1 aparição** e cada **10 de estamina** gasta
  em batalhas marítimas ou terrestres dá **+1** (o resto acumula). Entrar no
  navio consome **1 aparição** e salva na hora; cada visita permite comprar
  apenas **um dos três baús** (recurso, ouro ou herói/arma) e depois do prêmio
  o jogador volta ao cais, sem uma nova rodada de baús. Sem aparições, o ícone
  fica bloqueado, o atalho rápido some e os botões `GHOST MERCHANT` de recurso
  ficam ocultos. Saves antigos começam com 0; o tutorial da primeira visita
  garante 1 aparição.
- Save v66: guarda as aparições do navio fantasma e o progresso de estamina
  rumo à próxima aparição. Saves anteriores carregam zerados, sem concessão
  retroativa.

### Removido

- Revive de herói por anúncio: o portal de vídeo do Valhalla saiu junto com as
  classes do portal. O herói nunca é perdido neste port (`DiableLosingHerosToOdin`),
  então não há cobrança em HS: o esquilo ainda fecha a cena e a coruja leva de
  volta para a cidade.

### Documentação

- `README.md`, `PESQUISA-MONETIZACAO.md` e `CONTROLES-TECLADO.md` atualizados
  para o balanceamento da Loot Cave, o navio fantasma por aparições, o revive
  removido e o mapeamento de teclado/controle.

## [0.2.0] - 2026-12-14

### Adicionado

- Navegação por teclado na cidade: `←`/`→` movem uma mira dourada entre as
  lojas físicas da tela (casa de recrutamento, taverna, estaleiro e mercador
  viajante) e só trocam de tela na borda; `E` abre a loja marcada. `↑`/`↓` rolam
  painéis verticais (detalhes de herói, mapa, listas e seleção de armas). `A`/`D`
  continuam rolando a tela lateralmente. A lista completa de teclas está em
  `CONTROLES-TECLADO.md`.
- Batalha de navegação: quando um porto entra na área clicável, `E` entra na
  cidade usando o mesmo alvo de um toque.
- Primeira vitória terrestre em cada cidade: o painel de recompensa sorteia
  **10 HS (60%)**, **20 HS (30%)** ou **30 HS (10%)**, mostrados numa faixa
  escura abaixo dos três espaços. Cada cidade paga uma única vez e os três
  espaços continuam recebendo as mesmas recompensas de antes.

### Corrigido

- Portão na batalha terrestre: depois do primeiro acerto, o alvo já atingido
  (invisível, mas ainda ativo) consumia os cliques seguintes. Com isso só um
  viking disparava. Agora cada clique, `Space` ou `E` acerta o próximo alvo e
  **cada membro da tripulação dispara uma vez**.
- Herói da cidade: agora o personagem que anda pela cidade é o **herói
  selecionado**, não mais sempre o Eric. Ao partir para uma expedição o herói da
  cidade é ocultado, então ele não aparece duplicado com o herói que salta no
  navio. Trocar ou evoluir o herói atualiza o personagem ao sair da tela de
  heróis.
- Black Hand: previsões de ouro antigas salvas no save (3.000–5.000) eram
  pagas de verdade; agora são regeneradas ao abrir o navio e a bola paga
  **450/500/550** de ouro.

### Alterado

- Black Hand: a bola de ouro passou de **30 HS** para **50 HS**.
- Loot Cave: a chance de ganhar **250 ouro** caiu de **10%** para **5%**.
- Loot Cave: o bônus de **50 HS** agora sai no **6º giro** (antes era o 11º),
  ou seja, **5 giros normais** e o 6º pagando HS. Depois do bônus a caverna
  **recarrega**: o botão de girar fica desabilitado (`CAVE RECHARGING`) e o NPC
  avisa que é preciso ir a uma aventura. Gastar estamina numa batalha (marítima
  ou terrestre) libera os próximos 6 giros, então o ciclo fica: raid → 6
  giros → raid. Como o sorteio de ouro acontece antes do bônus, a chance efetiva
  do prêmio de 250 ouro passa a ser `(5/6) × 5% ≈ 4,2%`.
- Placa da Loot Cave: a gravação `FREE LOOT!` feita na madeira agora diz
  **LOOT CAVE**, no mesmo estilo. A placa, a tocha e a seta continuam iguais; a
  nova letra acompanha a luz e o veio da madeira originais.
- Mercador viajante: o **pacote do pet (lobo)** virou o primeiro resgate, na
  vitória 10, com **500 ouro**, **400 almas** e **600 HS** (antes eram 5.000
  ouro e 1.200 HS). O pacote de suprimentos (25 madeira/pregos/corda/pano,
  250 ouro e 250 HS) passou a ser **repetível** a cada 10 vitórias a partir da
  vitória 20.
- Save v63: a migração mantém o pet já adquirido e reinicia a contagem do
  pacote de suprimentos no novo formato.
- Save v64: guarda se a Loot Cave está recarregando. Saves antigos abrem com a
  caverna liberada.

### Documentação

- `README.md` reescrito com introdução de uso particular e uma seção
  "How it works" explicando o pipeline de conteúdo, decompilação, controles de
  desktop, stubs de plataforma e formato de save.

## [0.1.0] - 2026-12-10

Primeira versão jogável totalmente offline do port desktop.

### Adicionado

- Port nativo para MonoGame 3.8.6.1 DesktopGL / .NET 8.
- Controles de desktop: `Space` segura o ROW, `E` atira e alvos de gate não
  exigem mira.
- Calendário offline: **50 HS por dia**.
- Compra de pacotes de HackSilver com ouro.
- Loja do mercador viajante aberta **todos os dias** após 3 raids.
- Progresso compacto nos ícones dos pacotes FTB (ex.: `7/10 BATTLES`) e dica
  na fala do mercador com o número de batalhas restantes.
- `AGENTS.md` com regras de commit, tag e release para agentes de IA.

### Alterado

- Loot Cave: giros de **50 ouro** no lugar de anúncios.
- Pacotes FTB: recompensas por progresso, uma vez cada.
  - Pack 1: **10 batalhas terrestres** vencidas.
  - Pack 2: **20 batalhas terrestres** vencidas, depois do Pack 1.
- Black Hand: bola de ouro rebalanceada para **400/450/500/550**; painel do
  Barry sincronizado com os mesmos valores.
- Auto-fire: sem penalidade de XP; **+10% de XP** quando o auto-fire está
  desligado.
- Stamina: refill de **20 HS** em batalhas terrestres e marítimas, sempre
  restaurando pelo menos **10 pontos**.
- Caixa de herói do mercador: **1150 HS**, disponível de quinta a domingo
  (UTC no port).
- Presente grátis do mercador: cooldown de **8 h**, resgatável em qualquer dia.

### Removido

- Dependência de IAP, anúncios, servidor e integrações sociais. No desktop
  esses serviços são stubs em `src/Platform.Desktop`.

### Documentação

- `PESQUISA-MONETIZACAO.md` e `README.md` atualizados com as decisões do port.
