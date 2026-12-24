# Auditoria de monetização — The Last Vikings 1.4.0

Escopo: **tudo que consome HackSilver (HS), dinheiro real ou anúncio**, com o local
na interface, o custo exato e a recompensa. Valores extraídos do código
decompilado em `src/TinyNiceVikings` (build Android 1.4.0). Nomes de classes e
campos aparecem entre crases para facilitar a busca no código.

> Resumo: a única moeda premium é **HackSilver**. No desktop ela é comprada com
> **ouro**, gasta em 6 lugares e ganha de forma limitada no jogo. O **pacote do
> pet** virou recompensa por 10 batalhas terrestres; o **pacote de suprimentos**
> se repete a cada 10 batalhas a partir da 20. Os **3 anúncios** continuam no-op.

---

## 1. Moedas e o que é “cash”

| Moeda/recurso | Papel | Como se obtém |
| --- | --- | --- |
| **HackSilver (HS)** | moeda premium | compra real, check-in, baú da Maria, evento idle, anúncio (raro) |
| **Ouro** | moeda macia | batalhas, check-in, gacha, comércio |
| **Madeira / Corda / Pano / Pregos** | recursos de construção | batalhas, gacha, check-in, anúncio |
| **Almas de herói** | evolução de herói | gacha, FTB, duplicatas |
| **Stamina** | portão de batalha | regeneração por tempo, 20 HS (no PC não há anúncio) |
| **Dinheiro real** | compra de HS e pacotes FTB | loja (Android) |

**No port Desktop:** `IAPCanBuy()` retorna `false`, `AttemptPurchase` cancela, e
`AdvertManager.ThereAreVideoAdsToShow()` retorna `false`. As compras de HS foram
convertidas para **ouro** (ver §2.1); os packs FTB agora são resgatados por
progresso (ver §2.2); os anúncios continuam desativados.

---

## 2. Dinheiro real (IAP)

### 2.1 Pacotes de HackSilver

Aparecem na **loja de HackSilver**, aberta por qualquer diálogo de “faltam HS”
(e pelo botão de compra da moeda). O SKU vem de `IAPIdentifiers.IAPSKUList` e o
crédito é feito em `Player.Bx` (`Player.cs`, switch de `VikingPType`).

| Pacote | SKU | Preço de tabela | Preço desktop (ouro) | HS normal | HS variante CNY | Bônus CNY |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Pile of HackSilver | `...google.t05_hard` | US$ 4,99 | **12.500** | **495** | **695** | +40% |
| Sack of Hack | `...google.t10_hard` | US$ 9,99 | **25.000** | **1040** | **1495** | +45% |
| Stash of Hacksilver | `...google.t20_hard` | US$ 19,99 | **50.000** | **2215** | **3315** | +50% |
| Chest of HackSilver | `...google.t50_hard` | US$ 49,99 | **125.000** | **5925** | **9185** | +55% |
| GoldChest of HackSilver | `...google.t60_hard` | US$ 99,99 | **250.000** | **12750** | **20400** | +60% |

Observações:

- No desktop, `PurchaseData.HACKSIVER_PURCHASE_OPTIONS` guarda `goldCost`; a UI
  mostra o custo em ouro + ícone. A compra usa `PlayerInventory.SpendGold` e o
  crédito reaproveita o switch do `Player.Bx` (via `IAPManager.Ix`).
- Os packs são **repetíveis**: cada clique desconta o ouro e credita o HS. O
  botão fica cinza (`bActive = false`) quando o ouro é insuficiente.
- A variante CNY só é usada se `GameFlags.IsCNY || GameFlags.IsCNYTwo`; no
  desktop normalmente é `false`, então valem os valores “normal”. Se ativada,
  usa o mesmo preço em ouro do pack normal (o bônus de HS vira lucro).
- No **Stash CNY**, além dos 3315 HS: se o herói 54 nunca foi encontrado, ele é
  desbloqueado; caso contrário, são dadas **1500 almas de herói** (`1503 - 3`).
- **Gold ball rebalanceado:** o Black Hand pagava 4.000–5.000 ouro por 30 HS;
  com packs a ~20–25 ouro/HS isso virava ouro infinito. Agora custa **50 HS** e
  paga **450/500/550** (esperado 500). Previsões antigas salvas no save
  (3.000–5.000) são regeneradas ao abrir o navio, então não pagam mais o valor
  antigo. Ver §11.

### 2.2 Pacotes “First Time Buyer” (FTB)

Entregues pelo **mercador viajante** (não são HS; são pacotes de conteúdo). No
desktop não há compra em dinheiro: os pacotes viraram **recompensas por
progresso**. O primeiro (pet) é resgatável uma única vez; o de suprimentos se
repete a cada 10 batalhas terrestres.

| Requisito | Pacote liberado | Repetível? |
| --- | --- | --- |
| **10 batalhas terrestres vencidas** (`LandBattlesWon >= 10`) | `FirstTimeBuyerPack_t05` (pet) | Não, uma vez |
| **20 batalhas terrestres vencidas** (`LandBattlesWon >= 20`), depois do pacote do pet | `SecondTimeBuyerPack_t09` (suprimentos) | **Sim**, a cada 10 batalhas |

| Pacote interno | SKU | Conteúdo |
| --- | --- | --- |
| `FirstTimeBuyerPack_t05` | `...google.ftb.t10_hard` | 500 ouro, 400 almas, 1 pet (lobo/Wolf), **600 HS**; equipa o lobo se não houver pet |
| `SecondTimeBuyerPack_t09` | `...google.ftb.t09_hard` | 25 madeira, 25 pregos, 25 corda, 25 pano, 250 ouro, **250 HS** |

- Valores vêm de `tmcd.GetValues(0)` (pet: 600 HS) e `GetValues(1)`
  (suprimentos: 250 HS).
- O pacote de suprimentos é **repetível**: libera na vitória 20 e depois a cada
  10 vitórias (20, 30, 40…). O próximo marco é
  `SecondPackLevelRequirement + 10 × compras já feitas`; a contagem usa os
  índices `1` em `IAPIndexesPurchased`.
- O ícone do pacote fica **cinza** até o requisito e mostra um progresso
  compacto embaixo do ícone (`7/10 BATTLES`; o de suprimentos mostra
  `PET PACK FIRST` ou `22/30 BATTLES`). O painel mostra o título, o texto
  “N LEVELS CLEARED” e o botão **CLAIM / LEVEL N**.
- O resgate usa o mesmo crédito do `Player.Bx` (`IAPManager.Ix`), sem loja e sem
  chamar o IAP. O pacote do pet só pode ser resgatado uma vez; o de suprimentos
  pode ser resgatado de novo ao atingir o próximo marco.
- Os limites ficam em `TravellingSalesmanScheduler.FirstPackLevelRequirement`,
  `SecondPackLevelRequirement` e `SupplyPackRepeatInterval` (10, 20 e 10);
  mude ali para rebalancear.
- Ao atingir o marco, além do balão do mercador, aparece o atalho
  `SHORTCUT.Nomad_IAP` na barra (`Nomad_HasBuyerPack`), que abre direto o pacote.
- A loja do mercador abre **todo dia** (o NPC aparece depois de 3 raids
  tentados), então dá para conferir o progresso dos pacotes sem esperar o fim
  de semana. Quando não há outra oferta, a fala do mercador informa quantas
  batalhas terrestres faltam para o próximo pacote.
- A caixa de herói (`Mbox`) continua separada: só pode ser comprada de
  **quinta a domingo** e exige **hora do servidor**. No port, o “horário do
  servidor” é `DateTime.UtcNow` (ver §3.3).
- O presente grátis mantém o cooldown de **8 h** e agora pode ser resgatado em
  qualquer dia, não só no fim de semana.
- O mesmo mercador vende uma **caixa de herói por 1150 HS** (ver §3.3).

---

## 3. Onde o HackSilver é gasto

### 3.1 Black Hand / Barry, o navio fantasma / contratação de mercenários

Local: gacha do **Black Hand** na vila (contratar mercenários) e o **navio
fantasma** no mapa. Código: `BlackHandGacha.SetUpANewGacha`,
`EconomyData.GetCostForBlackHand`, `VomitBallManager`.

São **3 bolas por rodada** (recurso, ouro, herói/arma). Cada bola é comprada
individualmente; comprar as três custa **520 HS**.

| Bola | Tipo | Custo HS | Conteúdo |
| --- | --- | ---: | --- |
| Recurso | `GACHATYPE.Resource` | **120** | 80 unidades do recurso escolhido pelo jogador (madeira, pregos, corda ou pano) |
| Ouro | `GACHATYPE.Gold` | **50** | 450, 500 ou 550 de ouro (1/3 cada) |
| Herói ou arma | `GACHATYPE.WeaponOrHero` | **350** | herói ou arma do pool raro |
| **Total (3 bolas)** | | **520** | |

Detalhes:

- `GetCostForBlackHand`: `WeaponOrHero = 175*2 = 350`, `Hero = 350`,
  `Weapon = 350`, `Gold = 25*2 = 50`, `Resource = BlackHandResourceCostHackSilver
  = 120`.
- A bola de ouro **nunca** cai no tier Normal: `GetGoldSeed` sorteia 0–8 e só
  retorna Rare/VeryRare/UltraRare (450/500/550). Os valores foram reduzidos no
  desktop para a bola não virar loop com os packs em ouro (ver §11).
- O painel do Barry (`ResourceGachaDisplay`) usa as mesmas constantes do prêmio,
  então mostra 450/500/550 — e não mais os 4.000–5.000 do build Android.
- O pagamento usa a previsão salva (`bpred_Gold`), não a constante: por isso
  `SetUpANewGacha` regenera qualquer previsão de ouro fora de 400–550 antes de
  exibir as bolas.
- A bola de recurso força `UltraRare` e sempre dá 80. O recurso não é mais
  sorteado na hora da compra: tocar na bola abre um seletor
  (`ResourceGachaDisplay` em modo escolha, com cabeçalho `SELECT`) com as 4
  opções; o jogador escolhe, `VomitBallManager.SpendResourceChoice` grava o
  `loottype` escolhido no par da previsão e cobra os **120 HS**. Fechar o
  seletor com `BACK` não cobra nada e reativa a bola. O painel do ícone `?`
  continua só informativo. As linhas do painel mostram o preço fixo
  (`80 <RECURSO> - 120 HACKSILVER`) em vez da antiga chance de 25%.
- A primeira bola de herói/arma (`GachaC_GachaWeaponHero_Opened == 0` e índice 0)
  garante o **herói de índice 1, raro**.
- Heróis/armas vêm de `HeroGachaList`/`WeaponGachaListt` no pool `Rare`.
- O modo antigo de mercenários é ignorado: `FlagSettings.UseNewGacha = true`
  faz o jogo ir direto para o Black Hand. `MercenariesLayout` nunca define
  `LayoutSharedData.hacksilverToSpend`.
- **Aparições no desktop:** o navio fantasma não fica sempre disponível.
  `GhostMerchantDesktopRules` controla a contagem (`GhostMerchantAppearances` e
  `GhostMerchantStaminaProgress`, salvos no chunk v66). Resgatar a recompensa
  diária soma **+1 aparição**; cada **10 pontos** de estamina principal gasta em
  batalha marítima ou terrestre somam **+1** (o resto abaixo de 10 acumula). A
  estamina de evento não conta. Entrar no navio consome **1 aparição** e salva
  na hora. Cada visita permite comprar apenas **um dos três baús** (recurso,
  ouro ou herói/arma); depois do prêmio a tela volta ao cais, sem uma nova
  rodada de baús. Sem aparição, o ícone do navio fantasma no mapa fica bloqueado
  (`Locked`), o atalho rápido some e os botões `GHOST MERCHANT` dos painéis de
  falta de recurso ficam ocultos. A primeira visita do tutorial
  (`Town_IntroduceBarry`) garante 1 aparição se o contador estiver zerado.
  Saves antigos carregam com 0 aparições, sem concessão retroativa.

### 3.2 Estamina

Local: painel de estamina no **resumo do mapa** (`SummaryHolder` →
`IAPType.ReclaimStaminaForHackSilver`). Código: `HackSilverForStaminaLayout`.

| Ação | Custo | Resultado |
| --- | ---: | --- |
| Recarregar estamina | **2 HS por ponto** (piso **20 HS**) | enche até `max(cap, 20)`; garante pelo menos +10 pontos |

- No port Desktop o refill é oferecido em **batalha terrestre e marítima**; o
  antigo botão de anúncio marítimo foi removido (não há SDK de anúncios).
- O preço é `max(20, 2 × pontos ganhos)`, calculado no construtor do layout e
  exibido no texto `TO MAXIMUM FOR X HACKSILVER`. A cobrança usa o mesmo valor
  cobrado. Na prática a recarga custa **20–70 HS** (10–35 pontos).
- Se você não tem o valor exibido, o botão vira `"+"` e abre a loja de HS.

### 3.3 Mercador viajante

Local: **mercador viajante**. A loja abre todo dia (o NPC aparece depois de 3
raids tentados); a **caixa de herói** só pode ser comprada de **quinta a
domingo**. Código: `Mbox`, `SpendSomeHackSilverButton`.

> No port, `FlagSettings.UseLocalTime_NotServer = true` faz o “horário do
> servidor” ser `DateTime.UtcNow`. A janela de quinta a domingo é em UTC: no
> fuso de Brasília (UTC−3) ela começa na quarta às 21:00 e termina no domingo
> às 20:59.

| Item | Custo HS | Resultado |
| --- | ---: | --- |
| Caixa de herói da semana | **1150** | 1 herói da lista da semana, nível 2 ou 3 |
| Pacotes FTB | 10 (pet) / 20+ (suprimentos) batalhas terrestres | ver §2.2 |

- `Mbox.Cost = 1150`; o botão chama `inventory.Spc(1150, PcLoc.MerchantHeroBox)`.
- A lista de heróis muda por semana (`mbps`, 6 opções por semana).

### 3.4 Reparo de equipamento

Local: tela de informação da arma/equipamento. Código:
`WeaponData.GetWeaponRepairCost`, `EquipmentLayout`.

| Estado | Custo | Observação |
| --- | ---: | --- |
| Arma **quebrada** | **2 HS** | reparo quebrado usa HS (`isBroken`) |
| Arma **danificada** | **100 de ouro** | reparo normal usa ouro |
| Vender arma | recebe **50 de ouro** | não é custo |

- `GetWeaponRepairCost` devolve sempre `goldCost = 100` e
  `hacksilverCost = 2`; a UI escolhe um dos dois conforme `isBroken`.

### 3.5 Alquimista (completar recursos com HS)

Local: **estaleiro** (comprar barco ou assento) e **torre de cerco**
(4 melhorias). Código: `AlCs.GetCostInHackSilver`,
`AlchemistTopUpButton`.

O alquimista só cobra pelo **que falta** para pagar o item:

```
HS = ceil(ouro_faltante * 0.1)
   + ceil((madeira + corda + pano + pregos faltantes) * 4)
   no máximo 1000 HS
```

| Local | O que completa | Faixa típica de HS |
| --- | --- | --- |
| Estaleiro — assento | custo do assento | 25 HS (assento básico vazio) até 1000 HS |
| Estaleiro — barco | custo do próximo barco | 51 HS (2º barco vazio) até 1000 HS |
| Torre — mais heróis | ouro + 4 recursos | 170 HS no nível baixo, até 1000 HS |
| Torre — mais recrutas | ouro + 4 recursos | 82 HS no nível baixo, até 1000 HS |
| Torre — velocidade da barra | ouro + 4 recursos | ~37 HS no nível baixo, até 1000 HS |
| Torre — treinar tropas | ouro + 4 recursos | ~37 HS no nível baixo, até 1000 HS |

Exemplos com **zero** de tudo:

- assento básico: ouro 50 → 5 HS; recursos 2+1+1+1 = 5 → 20 HS; **25 HS**.
- 2º barco: ouro 150 → 15 HS; recursos 3+2+2+2 = 9 → 36 HS; **51 HS**.
- 3º barco: ouro 4000 → 400 HS; recursos 20+10+14+35 = 79 → 316 HS; **716 HS**.
- 4º barco: ouro 10000 → 1000 HS; recursos 117 → 468 HS; total 1468 → **1000 HS** (teto).
- 12º assento: ouro 4300 → 430 HS; recursos 45+36+28+30 = 139 → 556 HS; **986 HS**.

> Como o teto é 1000, qualquer barco/assento de alto nível comprado “do zero”
> custa no máximo 1000 HS.

### 3.6 Câmbio HS → ouro (atualmente bloqueado)

Local: tela de ouro/equipamento. Código: `PurchaseData.GetPurchaseOptions(GOLD_PURCHASE)`,
`GoldExchangeLayout`.

| Custo HS | Ouro recebido |
| ---: | ---: |
| 1 | 3500 |
| 10 | 20000 |
| 50 | 100000 |

- **Importante:** `FlagSettings.BlockConvertingCurrenyToGold = true` desativa
  todos os botões desse câmbio no build atual. Os valores acima só valem se a
  flag for mudada para `false`.
- O botão “comprar HS” ao lado do câmbio abre a loja de HS (§2.1).

---

## 4. Anúncios recompensados

O desktop atual retorna `false` em `ThereAreVideoAdsToShow()` e `None` em
`GetAdvertResult()`. No Android eram três locais:

### 4.1 Loot Cave / Túnel do Tempo (giro pago)

Local: **Options → Túnel do Tempo** (`ADVERTLOCATION.LootCave`). Código:
`TunnelOfTimeManager`, `TunnelOfTimeGacha`, `TunnelOfTimeDesktopRules`.

No Android cada giro exigia um anúncio. No desktop o giro custa **50 ouro** e
só acontece se houver saldo; sem ouro, o botão fica desabilitado.

| Resultado | Chance | Recompensa |
| --- | ---: | --- |
| Recurso normal | 70% | 2 unidades de um recurso |
| Recurso raro | 20% | 4 unidades |
| Recurso muito raro | 10% | 8 unidades |
| Recurso sorteado | — | corda/pregos/madeira/pano (25% cada) |
| Ouro | **3%** | **250 de ouro** |
| Bônus de HS | todo 6º giro | **20 / 30 / 60 HS** (70% / 20% / 10%) |

- O contador é `stats.VideoViewer_PremiumStacker`, incrementado a cada giro; ao
  chegar a 6, o prêmio vira o bônus ponderado (`RollHacksilverBonus`, média de
  **26 HS**) e o contador zera. São **5 giros normais** e o 6º pagando HS.
- O sorteio de ouro roda antes do bônus, então no 6º giro a chance de ouro é
  zero. No longo prazo, a chance efetiva de 250 ouro é `(5/6) × 3% ≈ 2,5%`.
- A caverna guarda **giros** (`stats.LootCaveChargedSpins`, save v65). Cada ponto
  de estamina gasto numa batalha (marítima ou terrestre) rende **1 giro**, com
  teto de **12** (dois ciclos; o 6º e o 12º giro pagam HS); o giro só acontece
  com saldo e a legenda mostra `CAVE RECHARGING` quando ele zera. Resgatar a
  recompensa diária enche a caverna até o teto de 12 giros. No topo da tela da
  caverna, uma barra no visual da barra de estamina (`LootCaveSpinBar`) mostra
  um segmento por giro guardado, salvo até ser gasto, e para de encher no teto.
  Saves v64 convertem o sinal antigo (liberada → 12 giros, recarregando → 0).
- O ouro é um **sorvedouro**: o retorno esperado é `0,025 × 250 ≈ 6,25` ouro por
  giro, contra **50** de custo.
- No build Android os valores eram 4/6/8 recursos, 20% de ouro e 5 HS após
  mais de 10 vídeos; o port trocou para os valores acima.

### 4.2 Estamina sem anúncio (Desktop)

Local: **resumo do mapa**, ao tentar iniciar batalha sem estamina. No Android o
botão oferecia um anúncio (`ADVERTLOCATION.Stamina`); no port Desktop não há
anúncios, então **batalha marítima e terrestre** abrem o mesmo painel de recarga
por HS (`IAPType.ReclaimStaminaForHackSilver`).

| Custo | Recompensa |
| --- | --- |
| **20 HS** | enche até `max(cap, 20)`; se isso render menos de 10 pontos, sobe para `atual + 10` |

- O piso de +10 substitui a antiga recompensa de anúncio (`ceil(cap/4)`, mínimo
  10) e evita pagar 20 HS por 1 ponto quando a barra está quase cheia.
- Sem anúncios, a alternativa gratuita é esperar a regeneração (1 ponto a cada
  6 minutos).
- **Por que HS e não ouro:** o jogo já usa 20 HS para encher a barra, então
  manter um preço só evita arbitragem; HS começa em **375** e o calendário
  offline dá 50/dia, enquanto o ouro começa em 2 e é a moeda de progressão
  (níveis de herói custam 500–50.000).

### 4.3 Valhalla (reviver herói) — removido no desktop

Local: tela de **game over** da campanha solo. Código: `VallhallaGameOverManager`,
`VallhllaCharacterManager`, `VideoCheatManager`.

No mobile o caminho era: **1 anúncio** → `heroguy.Revive()`, e o anúncio não
devolvia o troféu perdido (`RelicTaken` continua sendo aplicado ao sair).

No port desktop o anúncio e o portal de revive foram **removidos**:

- o jogo não tem SDK de anúncios (`AdvertManager.ThereAreVideoAdsToShow()` é
  sempre `false`), então o portal já era inalcançável;
- `FlagSettings.DiableLosingHerosToOdin = true` faz o herói **nunca** ser perdido,
  então cobrar HS por um revive seria cobrar por um efeito cosmético.

A sequência de Valhalla continua igual (Odin leva o troféu, o esquilo conversa) e
o jogador volta para a cidade pelo botão da coruja. **Não há custo em HS** e nada
é cobrado pela volta do herói.

### 4.4 Fallback de anúncio interno

`InternalLinksController` só entra se **não** houver vídeo, a sessão Spring
estiver conectada e a estamina estiver `< 10`; ele espera 3 s e libera um
“anúncio interno”. Offline isso não acontece. Se o desktop passar a informar
`ThereAreVideoAdsToShow() == true`, esse fallback deixa de ser usado.

---

## 5. Fontes gratuitas de HackSilver

| Fonte | Local | Quantidade | Condição |
| --- | --- | ---: | --- |
| Início de jogo | `SplashManager` | **375 HS** | só na criação do save |
| Tutorial do Barry | `TownMenuTutorialChecker` | completa até **350 HS** | se estiver abaixo |
| Tutorial do estaleiro | `CostLayout` | completa até **12 HS** | se estiver abaixo e sem compra do alquimista |
| Check-in diário | calendário de 28 dias | 10 / 15 / 25 / 50 HS | dias 7, 14, 21 e 28 |
| Baú da Maria | praia / tracker | **5 HS** por dia | `TotalRaidsAttempted > 4` e hora do servidor |
| Evento idle (baldes Songkran) | evento sazonal | **1 HS** a cada 10 recompensas | `GetLootDrop` |
| Loot Cave | Túnel do Tempo | **20 / 30 / 60 HS** (média 26) | todo 6º giro; 1 giro por ponto de estamina, teto 12 (§4.1) |
| Primeira vitória terrestre | painel de recompensa da cidade | 40 / 50 / 60 HS (60% / 30% / 10%) | `TimesThisLandBattleBeaten == 1` |
| Repetir uma vitória terrestre | painel de recompensa da cidade | 8 / 10 / 12 HS (60% / 30% / 10%) | `TimesThisLandBattleBeaten >= 2` |

Detalhes:

- Check-in (`getdaily`): dia 7 = 10 HS, 14 = 15, 21 = 25, 28 = 50. Os outros
  dias dão ouro ou recursos.
- O baú da Maria exige `Game1.timemanager.IsCurrentlyUsingServerTime`; offline o
  `CheckForNewDay` não roda, então na prática ele não aparece sem servidor.
- No evento idle, a conta `NumberOfRewardsCollectedEvar % 10 == 0` sempre cai em
  `num2 = 1`, então o prêmio é **1 HS** (o código permite 1–10, mas o caminho
  usado dá 1).
- A primeira vitória terrestre em cada cidade (por onda) sorteia HS ponderado:
  **40 HS em 60%**, **50 HS em 30%** e **60 HS em 10%** (média **43 HS**). Vale
  só quando `TimesThisLandBattleBeaten` chega a **1**, então recapturar uma
  cidade perdida não paga de novo. O valor aparece numa faixa escura abaixo dos
  três espaços de recompensa (`CaptureHackSilverBanner`), sem ocupar nem alterar
  os três slots. Os três slots do painel já vêm sempre preenchidos (ouro,
  recurso e herói/pet/recrutas), então não há espaço livre para recursos extras.
- Repetir uma batalha terrestre já vencida paga um sorteio menor, também na faixa
  escura: **8 HS em 60%**, **10 HS em 30%** e **12 HS em 10%** (média **9,2 HS**),
  ou seja, **1/5** do prêmio da primeira vitória. A regra vale para
  `TimesThisLandBattleBeaten >= 2`; como exige vencer a batalha e gastar
  estamina, continua sendo uma fonte limitada de HS.
- **PvP não dá HS.** Recompensas de PvP são só recursos/ouro.
- **Achievements não dão HS** (só ouro/recursos).
- **World boss** não foi encontrado dando HS.

> **Atenção (offline):** `CheckInSystem.CheckForNewDay` retorna cedo quando
> `!Game1.timemanager.IsCurrentlyUsingServerTime`. Como o port não tem servidor,
> o reset diário tende a não acontecer: `HasClaimedDailyToday` fica travado, o
> baú da Maria não renova e o mercador (que também exige `WasServerTime`) não
> abre. Para o standalone, o ideal é marcar o tempo local como “hora do servidor”
> no `DateTimeManager` (ou relaxar esse early return) e ligar
> `FlagSettings.UseLocalTime_NotServer = true`.

---

## 6. Assinatura (vestigial)

`CheckInSystem.SubscriptionActive` começa `false`, `DoSub()` é vazio e não há
caminho de compra. Efeitos que existiriam se fosse `true`:

- party de pets vai de 3 para 5 (`PetInventory`);
- pets de evento/premium deixam de ser removidos (`PetData.TrimThisList`):
  Wolf, Ev_FlyingFox, Ev_Gullinkambi, Ev_Jellyfish, Ev_HuginMinion, EV_Chicken,
  EV_HeartBeater, EV_Dog;
- textos de tokens de pet no Potion Tavern mudam.

Como não há como ativar, isso não é um custo de cash no port.

---

## 7. Custos em ouro/recursos que o alquimista converte em HS

Estes não são “cash” por si só, mas **podem ser pagos com HS** via §3.5.

### 7.1 Barcos (ouro / madeira / corda / pano / pregos)

| Barco | Ouro | Madeira | Corda | Pano | Pregos |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1º (inicial) | 0 | 0 | 0 | 0 | 0 |
| 2º | 150 | 3 | 2 | 2 | 2 |
| 3º | 4000 | 20 | 10 | 14 | 35 |
| 4º | 10000 | 30 | 15 | 22 | 50 |
| 5º | 18000 | 40 | 20 | 30 | 65 |
| 6º | 32000 | 50 | 25 | 40 | 80 |
| 7º | 50000 | 60 | 35 | 52 | 95 |
| 8º | 70000 | 70 | 45 | 65 | 110 |
| 9º | 95000 | 90 | 60 | 70 | 125 |
| 10º | 120000 | 110 | 75 | 85 | 140 |
| 11º | 145000 | 130 | 90 | 100 | 160 |
| 12º | 175000 | 150 | 110 | 120 | 180 |
| 13º Hydra | 210000 | 180 | 130 | 150 | 210 |
| 14º Griffin | 250000 | 210 | 150 | 180 | 240 |
| BlackHand | 100 | 100 | 50 | 60 | 35 |

### 7.2 Assentos (ouro / madeira / corda / pano / pregos)

| Assento | Ouro | Madeira | Corda | Pano | Pregos |
| --- | ---: | ---: | ---: | ---: | ---: |
| Básico | 50 | 2 | 1 | 1 | 1 |
| 2º | 200 | 2 | 2 | 2 | 2 |
| 3º | 450 | 6 | 5 | 5 | 5 |
| 4º | 800 | 10 | 9 | 7 | 7 |
| 5º | 1200 | 15 | 12 | 9 | 9 |
| 6º | 1500 | 20 | 15 | 12 | 12 |
| 7º | 1850 | 25 | 20 | 15 | 16 |
| 8º | 2500 | 30 | 24 | 18 | 20 |
| 9º | 3000 | 34 | 27 | 21 | 23 |
| 10º | 3400 | 37 | 30 | 24 | 26 |
| 11º | 3800 | 41 | 33 | 26 | 28 |
| 12º | 4300 | 45 | 36 | 28 | 30 |
| 13º Hydra | 4900 | 48 | 38 | 29 | 33 |
| 14º Griffin | 5500 | 50 | 40 | 30 | 35 |

### 7.3 Torre de cerco (`SiegeTowerCosts`)

| Melhoria | Máx. | Custo (ouro + 4 recursos iguais) |
| --- | ---: | --- |
| Mais heróis | 20 | 100→10000 ouro; recursos 10→250 |
| Mais recrutas | 30 | 20→500 ouro; recursos 5→100 |
| Velocidade da barra | 99 | começa em 5 ouro + 2 de cada; cresce por faixas |
| Treinar tropas | 49 | começa em 5 ouro + 2 de cada; cresce por faixas |

- “Mais heróis”: 100/10, 1000/30, 2000/50, 2500/75, depois 2800/80, 3000/100,
  4000/120, 6000/150, 10000/250.
- “Mais recrutas”: 20/5, 50/10, 75/20, 100/30, 150/50, 200/75, 500/100.
- As duas últimas usam `(nível+1)*2` de recurso e `*2.5` de ouro até o nível 10;
  depois `ceil(nível*0.1)*10` (barra) ou `*20` (tropas).

---

## 8. O que um build standalone precisa substituir

Três caminhos possíveis (o modelo ainda não foi escolhido):

### Modelo A — Loja grátis + anúncios simulados (recomendado)

Mantém o ritmo e todos os textos originais; só remove o dinheiro e o servidor.

- `IAPHandlerAndroid.IAPCanBuy()` → `true`.
- `AttemptPurchase(...)` → chamar
  `OnFinishPurchaseFlow(ServerPurchaseResult.SUCCED, iapIdentifier, "desktop", "")`.
  Isso dispara `Player.Bx` e concede os pacotes de HS; os FTB já têm fluxo
  próprio por progresso (§2.2).
- `GetAllProductsFromStore(...)` → devolver `IAPObject` com preço `"FREE"` (opcional).
- `AdvertManager.ThereAreVideoAdsToShow()` → `true`.
- `AdvertManager.PlayVideoAd()` → iniciar um timer curto (2–3 s).
- `AdvertManager.GetAdvertResult()` → `None` enquanto o timer roda;
  `CompletedSuccessfully` no fim. `HasUserEarnedReward()` → `true`.
- Restaurar o relógio diário offline: em `DateTimeManager`, tratar o tempo local
  como “server time” (ou remover o early return de `CheckForNewDay`) e ligar
  `FlagSettings.UseLocalTime_NotServer = true`. Sem isso, check-in, baú da Maria
  e mercador não renovam.
- Opcional: tecla de debug para +HS/+recursos, para testes.

### Modelo B — Loja grátis + anúncio instantâneo

Igual ao A, mas `GetAdvertResult()` devolve `CompletedSuccessfully` na hora e o
`PlayVideoAd()` não espera. Mais rápido, porém o fade preto fica quase invisível.

### Modelo C — Só gameplay (sem loja)

Remove os custos de HS: gacha grátis, estamina grátis, mercador grátis, reparo
grátis. Mais invasivo e mexe em vários pontos; não preserva o balanceamento
original.

### Modelo D — Sandbox

Mantém tudo como está e adiciona teclas de cheat para dar HS/recursos. Menos
trabalho, mas o jogador precisa conhecer as teclas.

**Hooks exatos para A/B:**

- `src/Platform.Desktop/IAPAndroid/IAPHandlerAndroid.cs` — `IAPCanBuy`,
  `AttemptPurchase`, `GetAllProductsFromStore`.
- `src/Platform.Desktop/InAppPurchasing/IAPHandlerBase.cs` —
  `OnFinishPurchaseFlow`.
- `src/Platform.Desktop/SpringAdvert/AdvertManager.cs` —
  `ThereAreVideoAdsToShow`, `PlayVideoAd`, `GetAdvertResult`,
  `HasUserEarnedReward`.

---

## 9. Flags que mudam o comportamento

| Flag | Valor atual | Efeito |
| --- | --- | --- |
| `BlockConvertingCurrenyToGold` | `true` | esconde o câmbio HS→ouro |
| `UseNewGacha` | `true` | mercenários vão direto ao Black Hand |
| `UseStamina` | `true` | stamina bloqueia batalhas |
| `DiableLosingHerosToOdin` | `true` | herói não é perdido no game over |
| `GivePlayerStuffAtStartOfGame` | `false` | não dá herói/recurso extra |
| `SimulatePremiumGacha` | `false` | não simula gacha premium |
| `CanBuyAnything` | `false` | (sem uso no código atual) |
| `BlockEventParties` | `true` | bloqueia festas de evento |
| `UnlockEventsAtGameStart` | `false` | eventos sazonais não liberados |

---

## 10. Mapa de arquivos

| Assunto | Arquivo |
| --- | --- |
| Pacotes de HS, preço, câmbio | `TinyNiceVikings.PremiumCurrency.Purchase/PurchaseData.cs` |
| Variante CNY | `.../PurchaseObject.cs` |
| Crédito das compras | `TinyNiceVikings/Player.cs` (`Bx`) |
| Gate de billing | `TinyNiceVikings.Iap/IAPManager.cs` |
| SKUs | `Spring.IAPHandling/IAPIdentifiers.cs`, `IAPHandling.cs` |
| Custos do Black Hand | `TinyNiceVikings.Economy/EconomyData.cs` |
| 3 bolas / conteúdo | `.../BlackHandGachaGenerator/BlackHandGacha.cs` |
| Compra por bola | `.../NewBlackHand.VomitBalls/VomitBallManager.cs` |
| Estamina HS | `TinyNiceVikings.PremiumCurrency.Layout/HackSilverForStaminaLayout.cs` |
| Estamina por anúncio | `TinyNiceVikings/Stam.cs` |
| Mercador / caixa 1150 | `.../TravellingMerchent.TravelCalculator/Mbox.cs` |
| Reparo | `TinyNiceVikings.Weapons/WeaponData.cs` |
| Alquimista | `TinyNiceVikings.TownMenu.Alchemist/AlCs.cs`, `GenericUI.AlchemistTopUp/AlchemistTopUpButton.cs` |
| Barcos/assentos | `TinyNiceVikings.Economy/BoatCosts.cs` |
| Torre de cerco | `TinyNiceVikings.Economy/SiegeTowerCosts.cs` |
| Check-in / assinatura | `TinyNiceVikings/CheckInSystem.cs` |
| Baú da Maria | `.../TreasureTrackerGirl.gs/gst.cs` |
| Evento idle | `TinyNiceVikings/IdleGameState.cs` |
| Anúncio (Túnel) | `TinyNiceVikings.Adverrtising/TunnelOfTimeManager.cs`, `.../TunnelOfTimeCalculator/TunnelOfTimeGacha.cs` |
| Revive de herói (removido) | `TinyNiceVikings.Vallhalla/VallhallaGameOverManager.cs`, `.../VallhalaCharcters/VideoCheat/VideoCheatManager.cs` |
| Stub desktop IAP | `Platform.Desktop/IAPAndroid/IAPHandlerAndroid.cs` |
| Stub desktop ads | `Platform.Desktop/SpringAdvert/AdvertManager.cs` |

---

## 11. Referência de balanceamento: 1 HS em ouro

Preços implementados no desktop (packs repetíveis, §2.1):

| Pacote | HS | Ouro | Ouro por HS |
| --- | ---: | ---: | ---: |
| Pile | 495 | 12.500 | 25,25 |
| Sack | 1.040 | 25.000 | 24,04 |
| Stash | 2.215 | 50.000 | 22,57 |
| Chest | 5.925 | 125.000 | 21,10 |
| GoldChest | 12.750 | 250.000 | 19,61 |

**Valor canônico para balancear:** **1 HS ≈ 22 ouro** (faixa 20–25).
Use 20 como piso conservador e 25 como teto para packs pequenos.

Custo de 30 HS em ouro: **588** (pack maior) a **758** (pack menor).
O gold ball do Black Hand paga **450/500/550** (esperado 500), então é sink em
todos os packs e não permite ouro infinito.

Regras práticas:

- **Primeira quebra de barreira (Desktop):** a raid que quebra a barreira de uma
  cidade pela primeira vez paga **3× o ouro** do painel de recompensa da batalha
  (`FirstBarricadeBreakGoldReward.GoldMultiplier`, aplicado em
  `GashaponPanelManager` antes de pagar e de exibir). A vida da barreira não
  regenera, então o bônus é uma vez por cidade/onda — fonte de ouro única, não
  repetível em loop.
- **Gold ball do Black Hand:** custa 30 HS. Para não dar lucro, o prêmio
  máximo deve ficar abaixo de `30 × 19,61 ≈ 588` ouro. Valores atuais:
  **450/500/550** (esperado 500).
- **Alquimista (§3.5):** usa **10 ouro/HS**, mas é um topping limitado a
  1.000 HS e só para compras específicas; não é câmbio geral.
- **Câmbio HS→ouro escondido:** 1 HS → 3.500 ouro (≈ 150× o valor dos packs).
  Manter `BlockConvertingCurrenyToGold = true`.
- **Se os packs mudarem:** recalcular o teto do gold ball com
  `prêmio_max < 30 × (ouro_do_maior_pack / HS_do_maior_pack)`.

Tabela rápida (referência 22 ouro/HS):

| HS | Ouro |
| ---: | ---: |
| 1 | 22 |
| 10 | 220 |
| 30 | 660 |
| 100 | 2.200 |
| 495 | 10.890 |
| 1.000 | 22.000 |
| 12.750 | 280.500 |
