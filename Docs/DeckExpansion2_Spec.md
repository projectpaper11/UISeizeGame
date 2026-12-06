# UISeizeGame 몬스터 확장 2차 기획서 (신규 적 12종 + 소환물 3종)

> 1차 덱 확장(`Docs/DeckExpansion.md`, 원본 명세 `UISeizeGame_DeckExpansion_Spec.md`)과 같은 형식이다.
> 구현 지시는 `Docs/DeckExpansion2_GPTPrompt.md`에 있다. 이 문서는 수치와 구성의 기준이다.
> 모든 수치는 **레벨 배율을 곱하기 전 기본값**이다. 게임이 `Balance data.asset`으로 체력·공격력을 자동으로 키운다.

---

## 0. 요약

- 목표: 지금 있는 덱 6종(출혈·힘·연사·화상·서리·소환)을 **어느 막에서든 강탈로 이어서 완성**할 수 있게, 막마다 적 4종을 더한다.
- 1막 4종, 2막 4종, 3막 4종, 소환물 3종이다. 보스는 건드리지 않는다.
- **신규 C# 효과 클래스는 필요 없다.** 모든 스킬과 패시브를 지금 있는 효과 클래스로 구성했다. (6장 "구현 주의점"의 제약을 지킬 것)
- 소환 스킬과 소환 패시브는 모두 `maxActivePerCaster: 2`다. 한 진영 필드에는 소환자 본인을 포함해 최대 3명까지 설 수 있으므로 소환물은 소환자당 최대 2기다("최대 2기").

| 막 | 유닛 | 에셋 이름 | 체력 / 공격력 / 코스트 | 덱 태그 | 역할 |
|---|---|---|---|---|---|
| 1 | 성냥팔이 소녀 | MatchGirl | 45 / 5 / 3 | 화상·서리 | 화상→서리 다리 |
| 1 | 빨간 구두 | RedShoes | 50 / 5 / 3 | 연사·출혈 | 연사→출혈 다리 |
| 1 | 피리 부는 사나이 | PiedPiper | 45 / 5 / 3 | 소환·연사 | 연사→소환 다리 |
| 1 | 모로즈코 | Morozko | 50 / 5 / 3 | 서리(·출혈) | 서리 시동 + 서리→출혈 다리 |
| 2 | 인어공주 | LittleMermaid | 80 / 6 / 4 | 출혈·서리 | 출혈 결실, 자기 출혈 → 힘 |
| 2 | 지킬과 하이드 | JekyllHyde | 90 / 6 / 4 | 힘·연사 | 다단히트 + 연격 → 영구 힘 |
| 2 | 이카로스 | Icarus | 70 / 7 / 4 | 힘·화상 | 자기 화상을 힘으로 바꾸는 고위험 |
| 2 | 서쪽 마녀 | WickedWitch | 65 / 5 / 4 | 소환·화상 | 소환물 수 → 화상 |
| 3 | 에이해브 선장 | Ahab | 140 / 8 / 5 | 출혈·힘 | 출혈 부여마다 일시 힘, 출혈 6+ 결실 |
| 3 | 셰에라자드 | Scheherazade | 120 / 7 / 6 | 연사·소환 | 연격 3 → 적 전체 표적 |
| 3 | 디스 | Dis | 140 / 7 / 5 | 서리·출혈 | 얼린 적에게 출혈, 서리+출혈 결실 |
| 3 | 수르트 | Surtr | 150 / 9 / 6 | 화상·연사 | 연격 2·4·6마다 적 전체 화상 |
| 소환 | 쥐 떼 | RatSwarm | 12 / 3 / 2 | (연사) | 피리 부는 사나이 |
| 소환 | 날개 달린 원숭이 | WingedMonkey | 16 / 4 / 2 | - | 서쪽 마녀 |
| 소환 | 램프의 정령 | LampJinn | 18 / 5 / 2 | - | 셰에라자드 |

---

## 1. 현재 구조 정리 (분석 결과)

### 1-1. 런 구조 (`CurrentGameDataSO.Stages`)

| 스테이지 | 레벨 | 내용 | 적 풀 (`Level Unit list.asset`) |
|---|---|---|---|
| 0~2 | 1 | 1막 일반전 | `level1Units` (현재 7칸) |
| 3 | 2 | 1보스 | `level2Boss` (메피스토펠레스, 델타) |
| 4~6 | 2 | 2막 일반전 | `level2Units` (현재 8칸) |
| 7 | 3 | 2보스 | `level3Boss` (음양, 인형사) |
| 8~9 | 3 | 3막 일반전 | `level3Units` (현재 7칸) |
| 10 | 4 | 최종보스 | `level4Units` (마리아) |

- 일반전은 `DeckEncounterSelection.Draw`가 해당 레벨 풀에서 3칸을 뽑는다. `CurrentGameDataSO.GetLeadingDeckTag()`(강탈한 조각 계열 최다)를 가진 적 하나를 먼저 보장한다.
- 적의 덱 태그는 `LevelUnitDataSO.DeckTags`가 구성 유닛의 스킬·패시브 `deckTag`를 합쳐 계산한다. 그래서 **스킬·패시브 에셋의 `deckTag`를 정확히 넣는 것이 곧 덱 추적 보장**이다.
- `DeckTag`: `None=0, Bleed=1, Strength=2, Combo=4, Burn=8, Frost=16, Summon=32` (Flags, 합산값 사용)

### 1-2. 실제 적용 배율 (`Balance data.asset`, 일반전)

체력 배율 = 0.8 + (레벨-1)×0.6 + 스테이지×0.03, 공격력 배율 = 0.7 + (레벨-1)×0.3 + 스테이지×0.03

| 막 | 체력 배율 | 공격력 배율 |
|---|---|---|
| 1막 (스테이지 0~2) | 0.80 ~ 0.86 | 0.70 ~ 0.76 |
| 2막 (스테이지 4~6) | 1.52 ~ 1.58 | 1.12 ~ 1.18 |
| 3막 (스테이지 8~9) | 2.24 ~ 2.27 | 1.54 ~ 1.57 |

플레이어 시작값은 체력 50 / 공격력 5 / 코스트 3이다.

### 1-3. 막별 기존 적 수치 범위 (지금 에셋 기준)

**1막 (7칸)**

| 적 | 체력 | 공격력 | 코스트 | 스킬 (비용/쿨/배율) | 덱 태그 |
|---|---:|---:|---:|---|---|
| 응시 | 50 | 5 | 3 | 지목(1/1), 시선(1/-/60%), 기본 타격 | 힘·연사 |
| 서글픈 모습의 기사 | 25 | 5 | 3 | 창 돌격(2/0/120%), 풍차와의 결투(3/3/70%), 로시난테(1/3), 기본 타격 | 힘·출혈·소환 |
| 불탄 금서 | 60 | 5 | 3 | 화인 각인(2/0/80%), 금서 대폭발(4/2/200%), 불붙은 책장(1/0/40%) | 화상 |
| 백설공주 | 56 | 5 | 4 | 자르기(2/0/100%), 눈처럼 흰(2/0/90%) | 출혈·서리 |
| 카론 | 60 | 6 | 3 | 서린 노질(2/1/100%), 삼도천의 물살(3/2/170%), 기본 타격 | 서리 |
| 흰 토끼 | 65 | 5 | 3 | 늦었어!(0/1/40%), 시곗바늘(1/0/30%×2), 기본 타격 | 연사·힘 |
| 부싯깃 통 | 40 | 5 | 3 | 부싯돌 긋기(1/0/50%), 첫 번째 개(2/1), 물어라!(2/1/70%) | 화상·소환·힘 |
| **범위** | **40~65** (기사 25 예외) | **5~6** | **3~4** | 1코 40~60%, 2코 80~120%, 3코 170%, 4코 200% | |

**2막 (8칸, 야수·세 마녀는 묶음)**

| 적 | 체력 | 공격력 | 코스트 | 스킬 (비용/쿨/배율) | 덱 태그 |
|---|---:|---:|---:|---|---|
| 하나비 | 80 | 7 | 4 | 깃털(1/0/50%), 화염참(3/0/180%), 화염난참(4/2/200%) | 화상 |
| 메피 | 110 | 4 | 2 | 별(2/0), 유성우(3/0), 기본 타격 | 힘·연사 |
| 야수 3종 | 48 ×3 | 4~5 | 2 | 할퀴기(2/120%), 연속 할퀴기(1/30%×2), 물어뜯기(2/90%) | 힘·연사·출혈 |
| 서리 | 100 | 6 | 3 | 서리 쐐기(1/1/60%), 얼음꽃(2/2/120%), 백야 폭설(3/2/170%), 기본 타격 | 서리 |
| 충동 | 65 | 5 | 4 | 자해(0/2), 칼 던지기 ×3(2/0/100%) | 출혈 |
| 사신 | 80 | 8 | 5 | 묘지 깨우기(2/2), 낫의 신호(3/1/160%), 뼈의 파열(4/3) | 소환 |
| 세 마녀 | 40 / 40 / 26 | 5 / 5 / 3 | 3 / 3 / 2 | 끓어라 가마솥(2/1/120%), 진눈깨비(2/0/90%), 환영을 부르다(2/1) | 화상·서리·소환 |
| 혈귀 | 50 | 5 | 5 | 피의 박쥐(2/0/60%), 피의 가시(2/0/80%), 흡혈(3/0/130%) | 출혈 |
| **범위** | 단일 **50~110**, 묶음 26~48 | **4~8** | **2~5** | 1코 50~60%, 2코 80~120%, 3코 160~180%, 4코 200% | |

**3막 (7칸)**

| 적 | 체력 | 공격력 | 코스트 | 스킬 (비용/쿨/배율) | 덱 태그 |
|---|---:|---:|---:|---|---|
| 프랑 | 100 | 8 | 6 | 봉합 주먹(3/0/140%), 과부하 방전(3/2/110%×2), 번개의 밤(2/1/120%), 천둥(1/60%) | 서리·힘 |
| 라스콜니코프 | 200 | 5 | 4 | 도끼질(1/0/60%), 심판(2/1), 도끼의 무게(2/0/60%+연격×20%), 자백(2/1/120%) | 출혈·연사·힘 |
| 태령 (+늑대) | 110 (+48) | 8 | 5 | 울음(2/2), 깨물기(2/0/90%), 사냥 신호(2/1/120%), 할퀴기(2/120%) | 소환·출혈·힘 |
| 데미안 | 100 | 7 | 6 | 깃털-백/흑(1/0/60%), 밝은 세계, 어두운 세계(5/0/90%×4), 알을 깨고(2/1/120%) | 힘·연사 |
| 프로메테우스 | 160 | 10 | 7 | 훔친 불씨(2/0/100%), 인간에게 준 불(3/2), 겁화(2/1), 사슬을 끊고(2/1/150%) | 화상 |
| 눈의 여왕 | 200 | 8 | 5 | 거울 조각(1/0/60%), 얼음 입맞춤(2/2), 눈송이 근위대(2/1), 영원이라는 단어(3/2/160%+서리×15%), 눈보라 마차(2/1/120%) | 서리·소환·힘 |
| 바바 야가 | 120 | 7 | 6 | 해골 등불(2/1), 아궁이에 넣어라(3/2/120%), 절구 비행(2/0/110%), 뼈 울타리(2/1/120%) | 화상·소환·힘 |
| **범위** | **100~200** (평균 141) | **5~10** (평균 7.6) | **4~7** | 1코 60%, 2코 90~150%, 3코 120~160%(+보정), 5코 90%×4 | |

**소환물:** 체력 10~22 / 공격력 2~5 / 코스트 2~3 (해골 병사 10/5/2, 늑대 무리 12/4/2, 찻잔 눈의 개 14/3/2, 해골 등불 16/3/2, 산초 22/3/2, 환영 20/2/3, 눈송이 근위병 10/3/2, 인형 14/4/2)

**공용 패시브 (`SO/PassiveData/Public`)**: 체력 I/II/III = `Health 1/2/3`(최대 체력 +15/+30/+40), 강력함 I/II/III = `Power 1/2/3`(공격력 +1/+2/+3), 순환 I/II/III = `Mana 1/2/3`. 기존 적은 1막 1개, 2막 1~2개, 3막 2~3개를 단다.

### 1-4. 막별 덱 담당 수 (스킬·패시브 deckTag 기준)

| 덱 | 1막 현재 → 추가 후 | 2막 현재 → 추가 후 | 3막 현재 → 추가 후 |
|---|---|---|---|
| 출혈 | 2 → **4** | 3 → **4** | 2 → **4** |
| 힘 | 4 → 4 | 2 → **5** | 6 → **8** |
| 연사 | 2 → **4** | 2 → **3** | 2 → **4** |
| 화상 | 2 → **3** | 2 → **4** | 2 → **3** |
| 서리 | 2 → **4** | 2 → **3** | 2 → **3** |
| 소환 | 2 → **3** | 2 → **3** | 3 → **4** |
| 풀 크기 | 7 → 11 | 8 → 12 | 7 → 11 |

화상·서리·연사·소환이 모든 막에서 2명뿐이었다. 추가 후에는 **모든 덱이 모든 막에서 3명 이상**이다.

---

## 2. 공통 규칙

### 2-1. 숫자 표기

- `TargetType`: 0 Self, 1 Opponent(적 하나), 2 AllAllies, 3 Ally, 4 AllEnemies, 5 Everyone, 6 OtherAllies
- `PassiveTrigger`: 0 OnBattleStarted, 1 OnTurnStarted, 2 OnTurnEnd, 3 OnHit(**피격 시**), 4 OnDamaged(**명중 시**), 6 OnInflictStatus(부여할 때), 9 OnBleedingTriggered, 13 OnHealthLost, 14 OnAlliedSummonLost, 15 OnComboChanged, 16 OnAlliedSummonHit
  - 주의: 이름과 달리 `OnDamaged`(4)가 "내가 명중시켰을 때", `OnHit`(3)이 "내가 맞았을 때"다. 기존 「불길아 타올라라」(명중 시 화상)가 Trigger 4다.
- `deckTag`: 합산값. 예) 화상+서리 = 8+16 = 24, 연사+출혈 = 4+1 = 5

### 2-2. 상태 에셋 (GUID)

| 상태 | 에셋 | GUID | 설명문 태그 |
|---|---|---|---|
| 출혈 | `KJS/01.SO/StatusData/Bleeding.asset` | ee8d9db9b65ea714ca78db08064723f0 | `<link="bleeding"><color=#A00>[출혈]</color></link>` |
| 화상 | `PAP/00_GameModule/SO/StatusData/Burn.asset` | 32a97d352d3627f40ab67f150845b2de | `<link="burn"><color=#F82>[화상]</color></link>` |
| 서리 | `.../StatusData/Frost.asset` | 858f837f3cb645bbbe1e0dd7268a6fbe | `<link="frost"><color=#AEC9F5>[서리]</color></link>` |
| 힘 | `.../StatusData/Strength.asset` | aadd84dda38ceed4ea67f821172596b7 | `<link="strength"><color=#F99>[힘]</color></link>` |
| 일시 힘 | `.../StatusData/OneStrength.asset` | c706fd993863e6e4cbd04c27ce57cb87 | `<link="onestrength"><color=#F99>[일시 힘]</color></link>` |
| 보호 | `.../StatusData/Patience.asset` | b1f928a599a4e854c94e1d1d0279eb66 | `<link="patience"><color=#99F>[보호]</color></link>` |
| 신속 | `.../StatusData/Swift.asset` | eb0e618a365a12a4e88314c4c44855b8 | `<link="swift"><color=#FF8>[신속]</color></link>` |
| 표적 | `.../StatusData/Target.asset` | e03935cf14d2e5d4ea09d3db0e6f2d27 | `<link="target"><color=#F66>[표적]</color></link>` |
| 연격 | `.../StatusData/Combo.asset` | dcd2a9010e7a4441bdd1f7d8acb10980 | `<link="combo"><color=#FD5>[연격]</color></link>` |
| 행동 불가 | `KJS/01.SO/StatusData/Stunt.asset` | b342aaadb899c9e40897081c86ed10dc | `<link="stunt"><color=#BBB>[행동 불가]</color></link>` |

설명문의 `[상태]`는 위 태그로 바꾼다. 줄바꿈은 `\n`이며 이 문서의 ` / `가 줄바꿈 자리다. 패시브 설명은 효과 아래 한 줄을 띄우고 플레이버를 `<size=20><color=#AAAAAA>문장</color></size>`로 넣는다.

### 2-3. 이번 기획에서 쓰는 효과 클래스 (전부 기존)

| 클래스 | 필드 | 쓰는 곳 |
|---|---|---|
| `DamageEffect` | `hits[]`: `percent`, `onHitStatus`, `onHitStacks`, `attackPercentPerAlliedSummon`, `modifiers[]` | 모든 공격 |
| `StackScaledDamageModifier` (HitData `modifiers`) | `targetStatus`, `percent`, `checkCaster` | "상태 1당 피해량 +N%" (곱연산) |
| `StatusEffect` | `targetStatus`, `addCount`, `targetType`(0 자신 / 1 현재 대상) | 상태 부여 |
| `AlliedSummonStatusEffect` | StatusEffect 필드 + `onlyOwnedSummons` | 아군 소환물 전체 버프 |
| `SummonUnitEffect` | `unitData`, `maxActivePerCaster` | 소환 (2) |
| `SummonCountScaling` | `targetStatus`, `addCount` | 소환물 1기당 상태 |
| `FrostBuildupEffect` | StatusEffect 필드 | 서리 1~4일 때만 서리 추가 |
| `CleanseDebuffsEffect` | `maxCount`(0 = 전부) | 디버프 제거 |
| `RequireStatusEffect` | `targetEffect`, `amount`, `checkCaster`, `exactAmount` | 패시브 조건 |
| `RequireInflictStatus` | `targetEffect` | 부여한 상태 조건 |
| `RequireHealthPercent` / `RequireUseLimit` | `percent` / `limit` | 체력 50% 이하 1회 |
| `RequireStatusModifierDamage` | `targetEffect`, `percent`, `minStacks` | 상태 있는 적에게 주는 피해 증가 |
| `RequireStatusModifierTakeDamage` | `targetEffect`, `percent` | 공격자가 상태를 가졌을 때 받는 피해 증감 |
| `StatusPlusStatusEffect` | `targetEffect`, `isProportional`, `addCount` | 서리 부여 시 서리 추가 |
| `IntervalEffect`, `LungeEffect`, `KnockbackEffect`, `ReturnMoveEffect`, `FeedbackTargetEffect` | 연출 | 템플릿 스킬에서 복사 |

---

## 3. 1막 신규 적 4종

### 3-1. 성냥팔이 소녀 (MatchGirl) — 화상·서리

- **표시:** unitName `성냥팔이 소녀` / behindName `섣달그믐` / behindDescription `성냥 한 개비를 그을 때마다 따뜻한 난로와 할머니가 보였다. / 새해 아침, 아이는 타다 남은 성냥 다발을 쥔 채 웃고 있었다.`
- **스탯:** 체력 45 / 공격력 5 / 코스트 3
- **외형:** 눈 내리는 골목의 맨발 소녀. 해진 앞치마에 성냥 다발을 가득 넣었고, 한 손에 막 그은 성냥을 들었다. 성냥불 쪽 얼굴은 주황으로 물들고 반대쪽 몸은 서리로 하얗게 얼어 있다. 머리카락 끝에 고드름이 달렸다.
- **스킬**

| 스킬 (에셋) | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 성냥 한 개비 (`Matchstick`) | 1 | 0 | 1 | 24 | `적 하나에게 40% 피해. / 명중 시 [화상] 1, [서리] 1 부여` |
| 꺼져 가는 불빛 (`FadingLight`) | 2 | 2 | 4 | 16 | `모든 적에게 [서리] 2 부여` |
| 기본 타격 (`Shared/BasicSkill`) | 기존 | | | | |

  - 성냥 한 개비: `DamageEffect{percent 40, onHitStatus 화상, onHitStacks 1}` → `StatusEffect{서리, 1, targetType 1}`. 템플릿 `Tinderbox/StrikeFlint.asset`.
  - 꺼져 가는 불빛: `StatusEffect{서리, 2, targetType 1}`. 템플릿 `Prometheus/GiftOfFire.asset`(적 전체 상태 부여).
- **패시브**

| 패시브 (에셋) | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 난로의 환영 (`StoveVision`) | 24 | 4 OnDamaged / 1 Opponent | `RequireStatusEffect{화상, amount 1, checkCaster 0}` → `StatusEffect{서리, 1, targetType 1}` | `[화상]이 있는 적을 명중 시 [서리] 1 부여` / `성냥불 속에서 반짝이는 놋쇠 난로가 보였다. 불이 꺼지자 난로도 사라졌다.` |
| 체력 I (`Public/Health 1`) | 기존 | | | |

  - 템플릿: `Apple/SnowBloodDrops.asset`(눈 위의 핏방울)(출혈 대상 명중 시 서리)과 같은 구성에서 조건 상태만 화상으로 바꾼다.

### 3-2. 빨간 구두 (RedShoes) — 연사·출혈

- **표시:** unitName `빨간 구두` / behindName `카렌` / behindDescription `구두는 멈추지 않았다. 낮에도 밤에도, 비가 와도 해가 떠도. / 아이는 끝내 망나니를 찾아가 발을 잘라 달라고 빌었다.`
- **스탯:** 체력 50 / 공격력 5 / 코스트 3
- **외형:** 사람 없이 저 혼자 춤추는 반짝이는 빨간 에나멜 구두 한 켤레. 구두 위로 피투성이 흰 스타킹을 신은 다리만 무릎까지 있고, 그 위는 리본 달린 검은 치맛자락이 연기처럼 흩어진다. 구두 굽은 칼날처럼 뾰족하다.
- **스킬**

| 스킬 (에셋) | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 스텝 (`Step`) | 0 | 1 | 1 | 5 | `적 하나에게 30% 피해. / 명중 시 [출혈] 1 부여` |
| 멈추지 않는 춤 (`EndlessDance`) | 2 | 1 | 1 | 5 | `적 하나에게 30% 피해를 3회 입힙니다. / 명중할 때마다 [출혈] 1 부여` |
| 기본 타격 | 기존 | | | | |

  - 스텝: `LungeEffect` → `DamageEffect{30, 출혈 1}` → `KnockbackEffect` → `ReturnMoveEffect`. 템플릿 `WhiteRabbit/Late.asset`(신속 부여는 빼고 onHit 출혈).
  - 멈추지 않는 춤: `DamageEffect{30, 출혈 1}` → `IntervalEffect{interval 0.12}` → `DamageEffect{30, 출혈 1}` → `IntervalEffect` → `DamageEffect{30, 출혈 1}` → `KnockbackEffect`. 템플릿 `WhiteRabbit/ClockHands.asset`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 붉은 리듬 (`RedRhythm`) | 5 | 트리거 3개. 각각 15 OnComboChanged / 4 AllEnemies | ① `RequireStatusEffect{연격, amount 2, checkCaster 1, exactAmount 1}` → `StatusEffect{출혈, 2, targetType 1}` ② 같은 구성, amount 4 ③ amount 6 | `[연격]이 2, 4, 6이 될 때마다 모든 적에게 [출혈] 2 부여` / `구두는 저 혼자 춤추며 아이를 들판과 가시덤불 너머로 끌고 갔다.` |
| 순환 I (`Public/Mana 1`) | 기존 | | | |

  - 템플릿: `WhiteRabbit/PocketWatch.asset`(OnComboChanged + exactAmount 조건). OnComboChanged 패시브가 있으면 `SkillCommand.UsesCombo`가 참이 되어 연격이 쌓인다.

### 3-3. 피리 부는 사나이 (PiedPiper) — 소환·연사

- **표시:** unitName `피리 부는 사나이` / behindName `하멜른` / behindDescription `약속한 금화를 받지 못한 사나이는 다시 피리를 불었다. / 이번에 따라나선 것은 쥐가 아니라 아이들이었다.`
- **스탯:** 체력 45 / 공격력 5 / 코스트 3
- **외형:** 노랑과 빨강이 반씩 나뉜 광대풍 외투에 깃털 모자를 쓴 키 크고 마른 사내. 긴 피리를 입에 대고 눈을 감았다. 외투 자락 아래로 붉은 눈의 쥐들이 줄지어 기어 나온다. 얼굴은 미형이지만 웃는 입꼬리가 지나치게 길다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 쥐잡이 선율 (`RatcatcherTune`) | 2 | 1 | 0 | 32 | `필드의 빈 아군 자리에 [쥐 떼] 1기 소환 (최대 2기)` |
| 경쾌한 가락 (`LivelyAir`) | 1 | 0 | 1 | 36 | `적 하나에게 40% 피해. / 아군 소환물 전체에 [일시 힘] 1 부여` |
| 기본 타격 | 기존 | | | | |

  - 쥐잡이 선율: `SummonUnitEffect{unitData RatSwarm, maxActivePerCaster 2}`. 템플릿 `Tinderbox/FirstDog.asset`.
  - 경쾌한 가락: skillEffects `DamageEffect{40}`, afterSoloEffects `AlliedSummonStatusEffect{일시 힘, 1, onlyOwnedSummons 0}`. 템플릿 `Tinderbox/SicEm.asset`(물어라!).
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 피리 소리 (`PipeCall`) | 36 | 트리거 2개. 15 OnComboChanged / 0 Self | ① `RequireStatusEffect{연격, 2, checkCaster 1, exactAmount 1}` → `SummonUnitEffect{RatSwarm, 2}` ② amount 4 | `[연격]이 2, 4가 될 때마다 [쥐 떼] 1기 소환 (최대 2기)` / `피리 소리가 울리자 집집마다 쥐들이 쏟아져 나와 사나이의 뒤를 따랐다.` |
| 체력 I | 기존 | | | |

### 3-4. 모로즈코 (Morozko) — 서리 (출혈 다리)

- **표시:** unitName `모로즈코` / behindName `서리 할아버지` / behindDescription `"따뜻하니, 아가씨? 따뜻하니, 귀여운 아가씨?" / 착한 아이는 따뜻하다고 대답했고, 못된 아이는 그대로 얼어붙었다.`
- **스탯:** 체력 50 / 공격력 5 / 코스트 3
- **외형:** 전나무 꼭대기에 쪼그려 앉은 늙은 겨울 정령. 바닥까지 끌리는 흰 수염은 고드름 다발이고, 푸른 털 외투에 얼음 지팡이를 쥐었다. 눈동자가 없는 하얀 눈으로 아래를 내려다보며 손가락을 튕길 때마다 나무가 쩍쩍 갈라진다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 따뜻하니? (`AreYouWarm`) | 1 | 1 | 1 | 16 | `적 하나에게 [서리] 3 부여` |
| 얼음 지팡이 (`IceStaff`) | 2 | 0 | 1 | 16 | `적 하나에게 80% 피해. / 대상의 [서리] 1당 피해량 + 10%` |
| 기본 타격 | 기존 | | | | |

  - 따뜻하니?: `StatusEffect{서리, 3, targetType 1}`. 템플릿 `SnowQueen/IceKiss.asset`.
  - 얼음 지팡이: `DamageEffect{80, modifiers: [StackScaledDamageModifier{서리, 10, checkCaster 0}]}`. 템플릿 `SnowQueen/Eternity.asset`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 동상 (`Frostbite`) | 17 | 4 OnDamaged / 1 Opponent | `RequireStatusEffect{서리, 1, checkCaster 0}` → `StatusEffect{출혈, 2, targetType 1}` | `[서리]가 있는 적을 명중 시 [출혈] 2 부여` / `손끝부터 하얗게 얼더니, 이내 살갗이 갈라져 붉은 것이 배어 나왔다.` |
| 체력 I | 기존 | | | |

---

## 4. 2막 신규 적 4종

### 4-1. 인어공주 (LittleMermaid) — 출혈·서리

- **표시:** unitName `인어공주` / behindName `물거품` / behindDescription `왕자를 찌르면 다시 바다로 돌아갈 수 있었다. / 아이는 단검을 바다에 던지고, 스스로 물거품이 되었다.`
- **스탯:** 체력 80 / 공격력 6 / 코스트 4
- **외형:** 비늘이 반쯤 벗겨져 사람 다리가 된 하반신으로 칼날이 솟은 바닥 위에 선 소녀. 발밑이 피로 물들었다. 긴 청록 머리카락에서 바닷물이 흘러 얼어붙고, 목에는 목소리 대신 빛나는 조개가 걸려 있다. 등 뒤로 은빛 단검을 거꾸로 쥐었다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 칼날 위의 걸음 (`KnifeSteps`) | 1 | 0 | 1 | 1 | `적 하나에게 60% 피해. / 명중 시 [출혈] 2 부여 / 자신도 [출혈] 1 얻음` |
| 깊은 바다의 한기 (`DeepSeaChill`) | 2 | 1 | 4 | 16 | `모든 적에게 60% 피해. / 명중 시 [서리] 1 부여` |
| 마녀의 단검 (`SeaWitchDagger`) | 3 | 2 | 1 | 1 | `적 하나에게 130% 피해. / 대상의 [출혈] 1당 피해량 + 10%` |

  - 칼날 위의 걸음: skillEffects `DamageEffect{60, 출혈 2}`, afterSoloEffects `StatusEffect{출혈, 1, targetType 0}`.
  - 깊은 바다의 한기: `DamageEffect{60, onHitStatus 서리, onHitStacks 1}`. 템플릿 `SnowQueen/BlizzardSleigh.asset`.
  - 마녀의 단검: `DamageEffect{130, modifiers: [StackScaledDamageModifier{출혈, 10, checkCaster 0}]}`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 칼날의 고통 (`BladePain`) | 3 | 9 OnBleedingTriggered / 0 Self | `StatusEffect{일시 힘, 2, targetType 1}` | `자신의 [출혈]이 발동할 때마다 [일시 힘] 2 얻음` / `한 걸음 디딜 때마다 날카로운 칼날 위를 걷는 것 같았다.` |
| 물거품이 되어 (`SeaFoam`) | 0 | 13 OnHealthLost / 0 Self | `RequireHealthPercent{50}` → `RequireUseLimit{1}` → `CleanseDebuffsEffect{maxCount 0}` → `StatusEffect{보호, 2, targetType 1}` | `[체력 50% 이하가 되면 전투 중 한 번] 디버프를 모두 제거하고 [보호] 2 얻음` / `해가 떠오르자 아이의 몸은 바다 위의 물거품이 되었다.` |
| 체력 II (`Public/Health 2`) | 기존 | | | |

  - 물거품이 되어 템플릿: `Prometheus/RegrowingLiver.asset`(조건 순서 그대로).
  - 칼날 위의 걸음으로 자신에게 쌓인 출혈이 다음 스킬 때 터지며 칼날의 고통이 발동한다. 플레이어가 뺏으면 "자기 출혈을 힘으로 바꾸는" 출혈→힘 다리가 된다.

### 4-2. 지킬과 하이드 (JekyllHyde) — 힘·연사

- **표시:** unitName `지킬과 하이드` / behindName `하이드` / behindDescription `약을 마실 때마다 돌아오기가 조금씩 어려워졌다. / 어느 날 아침, 그는 약을 마시지 않았는데도 하이드였다.`
- **스탯:** 체력 90 / 공격력 6 / 코스트 4
- **외형:** 몸 왼쪽은 단정한 신사 지킬(실크해트, 연미복, 단안경), 오른쪽은 구부정하고 털이 덥수룩한 하이드로 세로로 갈라진 한 사람. 하이드 쪽 손에 부러진 무거운 지팡이를, 지킬 쪽 손에 거품이 이는 초록 약병을 들었다. 가운데 이음매는 꿰맨 자국처럼 지그재그다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 변신약 (`Transformation`) | 1 | 2 | 0 | 6 | `[일시 힘] 1, [신속] 1 얻음` |
| 지팡이 난타 (`CaneFlurry`) | 2 | 0 | 1 | 2 | `적 하나에게 30% 피해를 4회 입힙니다.` |
| 하이드의 미소 (`HydeGrin`) | 1 | 0 | 1 | 4 | `적 하나에게 50% 피해. / [연격] 1당 피해량 + 15%` |

  - 변신약: `StatusEffect{일시 힘, 1, targetType 0}` → `StatusEffect{신속, 1, targetType 0}`.
  - 지팡이 난타: `DamageEffect{30}` ×4, 사이마다 `IntervalEffect{0.1}`. 템플릿 `Demian/WorldCrash.asset`(밝은 세계, 어두운 세계).
  - 하이드의 미소: `DamageEffect{50, modifiers: [StackScaledDamageModifier{연격, 15, checkCaster 1}]}`. 템플릿 `AxeKiller/AxeWeight.asset`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 두 얼굴 (`TwoFaces`) | 6 | 트리거 2개. 15 OnComboChanged / 0 Self | ① `RequireStatusEffect{연격, 2, checkCaster 1, exactAmount 1}` → `StatusEffect{힘, 1, targetType 1}` ② amount 4 | `[연격]이 2, 4가 될 때마다 [힘] 1 얻음` / `"나는 두 사람이 아니라, 처음부터 둘로 갈라진 한 사람이었다."` |
| 억눌린 본성 (`RepressedNature`) | 2 | 3 OnHit / 0 Self | `StatusEffect{일시 힘, 2, targetType 1}` | `피격 시 [일시 힘] 2 얻음` / `얻어맞을수록 하이드는 더 크게 웃었다.` |
| 강력함 I (`Public/Power 1`) | 기존 | | | |
| 체력 I (`Public/Health 1`) | 기존 | | | |

### 4-3. 이카로스 (Icarus) — 힘·화상

- **표시:** unitName `이카로스` / behindName `밀랍 날개` / behindDescription `"너무 높이 날지 마라. 태양이 밀랍을 녹일 것이다." / 소년은 아버지의 말을 잊을 만큼 높이 날았다.`
- **스탯:** 체력 70 / 공격력 7 / 코스트 4
- **외형:** 깃털과 밀랍으로 엮은 거대한 날개를 단 미소년. 날개 끝이 불타며 녹은 밀랍이 촛농처럼 흘러내린다. 머리 뒤로 검은 태양 원반이 떠 있고, 두 팔에는 밀랍 화상 자국이 번졌다. 눈은 위만 바라본다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 깃털 세례 (`FeatherVolley`) | 1 | 0 | 1 | 8 | `적 하나에게 30% 피해를 2회 입힙니다. / 명중할 때마다 [화상] 1 부여` |
| 태양을 향해 (`TowardTheSun`) | 2 | 2 | 0 | 10 | `[힘] 2 얻음. / 자신도 [화상] 3 얻음` |
| 추락 (`Fall`) | 3 | 2 | 1 | 8 | `적 하나에게 160% 피해. / 자신의 [화상] 1당 피해량 + 10%` |

  - 깃털 세례: `DamageEffect{30, 화상 1}` → `IntervalEffect` → `DamageEffect{30, 화상 1}`.
  - 태양을 향해: `StatusEffect{힘, 2, targetType 0}` → `StatusEffect{화상, 3, targetType 0}`.
  - 추락: `DamageEffect{160, modifiers: [StackScaledDamageModifier{화상, 10, checkCaster 1}]}`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 녹아내리는 밀랍 (`MeltingWax`) | 10 | 1 OnTurnStarted / 0 Self | `RequireStatusEffect{화상, 1, checkCaster 1}` → `StatusEffect{일시 힘, 2, targetType 1}` | `[턴 시작 시] 자신에게 [화상]이 있으면 [일시 힘] 2 얻음` / `태양에 가까워질수록 밀랍은 녹았고, 소년은 더 높이 날았다.` |
| 태양의 열기 (`SunHeat`) | 8 | 4 OnDamaged / 1 Opponent | `RequireStatusModifierDamage{화상, percent 40, minStacks 1}` | `[화상]이 있는 적을 명중 시 피해량 + 40%` / `하늘 높은 곳에서 태양은 날개보다 먼저 살갗을 태웠다.` |
| 체력 II | 기존 | | | |

  - 태양의 열기 템플릿: `Beasts`의 「굶주림」(`Hunger.asset`, 출혈 대상 +40%)에서 상태만 화상으로 바꾼다.

### 4-4. 서쪽 마녀 (WickedWitch) — 소환·화상

- **표시:** unitName `서쪽 마녀` / behindName `황금 모자` / behindDescription `황금 모자를 쓰고 주문을 외면 날개 달린 원숭이들이 세 번 명령을 들어주었다. / 마녀는 이미 두 번을 써 버렸다.`
- **스탯:** 체력 65 / 공격력 5 / 코스트 4
- **외형:** 외눈에 망원경 같은 눈알이 달린 깡마른 노파. 뾰족한 금빛 모자를 썼고, 검은 망토 안쪽이 불씨처럼 빛난다. 손에 쥔 우산 모양 지팡이 끝에서 불꽃이 튄다. 어깨 위에 박쥐 날개 원숭이 한 마리가 웅크렸다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 황금 모자 (`GoldenCap`) | 2 | 1 | 0 | 32 | `필드의 빈 아군 자리에 [날개 달린 원숭이] 1기 소환 (최대 2기)` |
| 허수아비에게 불을 (`BurnTheScarecrow`) | 2 | 0 | 1 | 40 | `적 하나에게 70% 피해. / 아군 소환물 1기당 [화상] 1 부여` |
| 마녀의 저주 (`WitchCurse`) | 2 | 2 | 4 | 8 | `모든 적에게 [화상] 3 부여` |

  - 황금 모자: `SummonUnitEffect{WingedMonkey, 2}`.
  - 허수아비에게 불을: `DamageEffect{70}` → `SummonCountScaling{화상, addCount 1}`. 템플릿 `BabaYaga/IntoTheOven.asset`.
  - 마녀의 저주: `StatusEffect{화상, 3, targetType 1}`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 세 번의 명령 (`ThreeCommands`) | 32 | 0 OnBattleStarted / 0 Self | `SummonUnitEffect{WingedMonkey, 2}` | `[전투 시작 시] [날개 달린 원숭이] 1기 소환` / `황금 모자의 주인이 부르면 원숭이들은 거역할 수 없었다.` |
| 원숭이의 원한 (`MonkeyGrudge`) | 40 | 14 OnAlliedSummonLost / 4 AllEnemies | `StatusEffect{화상, 2, targetType 1}` | `아군 소환물이 죽을 때마다 모든 적에게 [화상] 2 부여` / `마지막 원숭이가 쓰러지자 성 안에 불길이 번졌다.` |
| 체력 I | 기존 | | | |

  - 세 번의 명령 템플릿: `Reaper/FirstWake.asset`.

---

## 5. 3막 신규 적 4종

### 5-1. 에이해브 선장 (Ahab) — 출혈·힘

- **표시:** unitName `에이해브 선장` / behindName `흰 고래` / behindDescription `흰 고래는 그의 다리를 가져갔고, 그는 남은 생을 걸고 고래를 쫓았다. / 마지막 작살과 함께 그는 바다 밑으로 끌려 들어갔다.`
- **스탯:** 체력 140 / 공격력 8 / 코스트 5
- **외형:** 고래 뼈 의족을 단 거구의 선장. 낡은 선장 코트가 바람에 찢겨 펄럭이고, 얼굴을 세로로 가르는 흰 흉터가 있다. 피 묻은 작살 다발을 등에 메고 한 손에 밧줄 달린 작살을 겨눈다. 등 뒤 파도 속에 하얀 고래의 거대한 눈이 보인다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 작살 투척 (`HarpoonThrow`) | 2 | 0 | 1 | 1 | `적 하나에게 100% 피해. / 명중 시 [출혈] 3 부여` |
| 핏빛 항적 (`BloodyWake`) | 3 | 2 | 1 | 1 | `적 하나에게 120% 피해. / 대상의 [출혈] 1당 피해량 + 12%` |
| 작살 세례 (`HarpoonVolley`) | 4 | 2 | 1 | 3 | `적 하나에게 50% 피해를 3회 입힙니다. / 명중할 때마다 [출혈] 1 부여` |
| 갑판 위의 맹세 (`QuarterdeckOath`) | 1 | 2 | 0 | 2 | `[힘] 1 얻음` |

  - 작살 세례: `DamageEffect{50, 출혈 1}` ×3, 사이 `IntervalEffect`. 템플릿 `Prometheus/StolenEmber.asset` 또는 `ProjectileEffect`를 쓰는 기존 투척 스킬.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 집념 (`Obsession`) | 1 | 4 OnDamaged / 1 Opponent | `RequireStatusModifierDamage{출혈, percent 50, minStacks 6}` | `[출혈]이 6 이상인 적을 명중 시 피해량 + 50%` / `"흰 고래를 쫓아라! 놈이 피를 쏟을 때까지!"` |
| 작살잡이의 본능 (`HarpoonerInstinct`) | 3 | 6 OnInflictStatus / 0 Self | `RequireInflictStatus{출혈}` → `StatusEffect{일시 힘, 1, targetType 1}` | `[출혈]을 부여할 때마다 [일시 힘] 1 얻음` / `작살이 꽂힐 때마다 그의 눈은 더 사납게 빛났다.` |
| 흰 고래를 향한 증오 (`WhaleHatred`) | 2 | 13 OnHealthLost / 0 Self | `RequireHealthPercent{50}` → `RequireUseLimit{1}` → `StatusEffect{힘, 3, targetType 1}` | `[체력 50% 이하가 되면 전투 중 한 번] [힘] 3 얻음` / `"지옥의 한복판에서 너를 찌르리라."` |
| 강력함 II (`Public/Power 2`) | 기존 | | | |
| 체력 III (`Public/Health 3`) | 기존 | | | |

  - 집념 템플릿: `MonsterGirl/IcePursuit.asset`(서리 5 이상 +40%)과 같은 구성.
  - 작살잡이의 본능: 일시 힘을 자신에게 부여할 때 다시 OnInflictStatus가 불리지만 `RequireInflictStatus{출혈}`에서 멈추므로 무한 반복이 없다. 템플릿 `Vampire/NeedBleed.asset`(출혈 부여 시 트리거).

### 5-2. 셰에라자드 (Scheherazade) — 연사·소환

- **표시:** unitName `셰에라자드` / behindName `천일야화` / behindDescription `날이 밝으면 죽을 운명이었다. 그래서 그녀는 이야기를 멈추지 않았다. / 천하룻밤이 지나도록.`
- **스탯:** 체력 120 / 공격력 7 / 코스트 6
- **외형:** 겹겹의 비단 베일을 두른 미형의 이야기꾼. 무릎 위에 펼친 거대한 책의 책장이 저절로 넘어가며, 책장 사이로 램프·양탄자·칼 같은 그림자가 튀어나온다. 한 손에 연기가 피어오르는 놋쇠 램프를 들었다. 목에 초승달 모양 칼날이 겨눠져 있지만 표정은 담담하다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 이야기 한 토막 (`StoryFragment`) | 1 | 1 | 1 | 4 | `적 하나에게 50% 피해. / [신속] 1 얻음` |
| 램프를 문지르다 (`RubTheLamp`) | 2 | 1 | 0 | 32 | `필드의 빈 아군 자리에 [램프의 정령] 1기 소환 (최대 2기)` |
| 천하룻밤 (`ThousandAndOneNights`) | 3 | 2 | 1 | 36 | `적 하나에게 80% 피해. / 살아 있는 아군 소환물 1기당 공격력의 30%만큼 피해 증가. / [연격] 1당 피해량 + 15%` |
| 다음 이야기는 내일 밤에 (`UntilTomorrowNight`) | 2 | 2 | 0 | 36 | `[신속] 2 얻음. / 아군 소환물 전체에 [일시 힘] 1 부여` |

  - 이야기 한 토막: skillEffects `DamageEffect{50}`, afterSoloEffects `StatusEffect{신속, 1, targetType 0}`.
  - 천하룻밤: `DamageEffect{percent 80, attackPercentPerAlliedSummon 30, modifiers: [StackScaledDamageModifier{연격, 15, checkCaster 1}]}`. 템플릿 `BabaYaga/BoneFence.asset` + `AxeKiller/AxeWeight.asset`.
  - 다음 이야기는 내일 밤에: `StatusEffect{신속, 2, targetType 0}` → `AlliedSummonStatusEffect{일시 힘, 1}`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 이야기의 절정 (`Climax`) | 4 | 15 OnComboChanged / 4 AllEnemies | `RequireStatusEffect{연격, 3, checkCaster 1, exactAmount 1}` → `StatusEffect{표적, 1, targetType 1}` | `[연격]이 3이 될 때마다 모든 적에게 [표적] 부여` / `"하지만 가장 놀라운 이야기는 아직 시작도 하지 않았답니다."` |
| 이야기꾼의 청중 (`Audience`) | 34 | 1 OnTurnStarted / 0 Self | `SummonCountScaling{일시 힘, addCount 1}` | `[턴 시작 시] 아군 소환물 1기당 [일시 힘] 1 얻음` / `왕은 다음 이야기가 궁금해 오늘도 칼을 거두었다.` |
| 순환 III (`Public/Mana 3`) | 기존 | | | |
| 체력 III | 기존 | | | |
| 강력함 I | 기존 | | | |

### 5-3. 디스 (Dis) — 서리·출혈

- **표시:** unitName `디스` / behindName `코키토스` / behindDescription `지옥의 가장 밑바닥, 얼어붙은 호수 한가운데에 그가 있었다. / 세 개의 입은 저마다 배신자 하나씩을 씹고 있었다.`
- **스탯:** 체력 140 / 공격력 7 / 코스트 5
- **외형:** 가슴까지 얼음 호수에 갇힌 거인. 얼굴이 셋(붉은색·누런색·검은색)이고 각 입에 사람 다리가 비죽 나와 있다. 어깨 뒤로 박쥐 같은 날개 여섯 장이 펼쳐져 눈보라를 일으킨다. 여섯 눈에서 흘러내린 눈물과 피가 턱 아래에서 얼어붙었다. 단테의 카론, 세 짐승과 같은 계열의 마지막 주자다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 여섯 날개의 바람 (`SixWingWind`) | 2 | 1 | 4 | 16 | `모든 적에게 [서리] 3 부여` |
| 세 개의 입 (`ThreeMouths`) | 3 | 2 | 1 | 1 | `적 하나에게 60% 피해를 3회 입힙니다. / 명중할 때마다 [출혈] 2 부여` |
| 얼어붙은 호수 (`FrozenLake`) | 2 | 0 | 1 | 16 | `적 하나에게 100% 피해. / 대상의 [서리]가 1~4이면 [서리] 2 추가 부여` |
| 배신자의 최후 (`TraitorsEnd`) | 3 | 2 | 1 | 17 | `적 하나에게 120% 피해. / 대상의 [서리] 1당 피해량 + 10%. / 대상의 [출혈] 1당 피해량 + 10%` |

  - 얼어붙은 호수: `DamageEffect{100}` → `FrostBuildupEffect{서리, 2, targetType 1}`(서리 1~4일 때만 부여, 상한은 클래스 const 5).
  - 배신자의 최후: `DamageEffect{120, modifiers: [StackScaledDamageModifier{서리, 10, 0}, StackScaledDamageModifier{출혈, 10, 0}]}` (두 보정은 곱연산이다).
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 배신자의 호수 (`TraitorsLake`) | 17 | 6 OnInflictStatus / 1 Opponent | `RequireStatusEffect{출혈, 1, checkCaster 0}` → `StatusPlusStatusEffect{서리, isProportional 0, addCount 1}` | `[출혈]이 있는 적에게 [서리]를 부여할 때마다 [서리] 1 추가 부여` / `배신한 자들은 피눈물마저 얼어붙은 호수 속에 갇혀 있었다.` |
| 얼음 속의 왕 (`KingInIce`) | 17 | 4 OnDamaged / 1 Opponent | `RequireStatusEffect{서리, 5, checkCaster 0}` → `StatusEffect{출혈, 2, targetType 1}` | `[서리]가 5 이상인 적을 명중 시 [출혈] 2 부여` / `얼어붙은 자는 도망칠 수 없었고, 입은 쉬지 않았다.` |
| 여섯 날개 (`SixWings`) | 16 | 2 OnTurnEnd / 4 AllEnemies | `StatusEffect{서리, 1, targetType 1}` | `[턴 종료 시] 모든 적에게 [서리] 1 부여` / `날갯짓이 일으킨 바람은 눈물조차 얼려 버렸다.` |
| 체력 III | 기존 | | | |
| 강력함 II | 기존 | | | |

  - 여섯 날개 템플릿: `ThreeWitches/SleetMist.asset`. 얼음 속의 왕 템플릿: `Apple/SnowBloodDrops.asset`(눈 위의 핏방울)(조건 상태만 서리 5).

### 5-4. 수르트 (Surtr) — 화상·연사

- **표시:** unitName `수르트` / behindName `라그나로크` / behindDescription `남쪽 불의 땅에서 불칼을 든 거인이 일어섰다. / 그가 지나간 자리에서 세계는 불길 속에 가라앉았다.`
- **스탯:** 체력 150 / 공격력 9 / 코스트 6
- **외형:** 용암이 굳은 검은 갑주에 몸 곳곳의 균열에서 주황 불빛이 새는 거인. 머리 대신 타오르는 불꽃 왕관이 있고 얼굴은 그림자다. 자기 키만 한 불칼을 어깨에 걸쳤고, 칼날에서 떨어진 불씨가 바닥의 세계수 뿌리를 태운다.
- **스킬**

| 스킬 | Cost | 쿨 | TargetType | deckTag | 설명 |
|---|---:|---:|---:|---:|---|
| 불칼 휘두르기 (`FlameSword`) | 1 | 0 | 1 | 12 | `적 하나에게 60% 피해. / 명중 시 [화상] 1 부여` |
| 무스펠의 불길 (`MuspelFlame`) | 2 | 1 | 4 | 8 | `모든 적에게 50% 피해. / 명중 시 [화상] 2 부여` |
| 잿더미 (`Ashes`) | 3 | 2 | 1 | 8 | `적 하나에게 100% 피해. / 대상의 [화상] 1당 피해량 + 8%` |
| 세계를 태우는 불 (`WorldFire`) | 4 | 3 | 1 | 12 | `적 하나에게 60% 피해. / [연격] 1당 피해량 + 25%. / 명중 시 [화상] 3 부여` |

  - 세계를 태우는 불: `DamageEffect{60, onHitStatus 화상, onHitStacks 3, modifiers: [StackScaledDamageModifier{연격, 25, checkCaster 1}]}`.
- **패시브**

| 패시브 | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 |
|---|---:|---|---|---|
| 타오르는 연격 (`BlazingCombo`) | 12 | 트리거 3개. 15 OnComboChanged / 4 AllEnemies | `RequireStatusEffect{연격, 2·4·6, checkCaster 1, exactAmount 1}` → `StatusEffect{화상, 2, targetType 1}` | `[연격]이 2, 4, 6이 될 때마다 모든 적에게 [화상] 2 부여` / `불칼이 한 번 휘둘릴 때마다 세계수의 가지가 하나씩 불탔다.` |
| 무스펠의 열기 (`MuspelHeat`) | 8 | 3 OnHit / 0 Self | `RequireStatusModifierTakeDamage{화상, percent -35}` | `[화상]이 있는 적에게 받는 피해량 - 35%` / `불의 땅에서 온 자에게 불은 상처가 되지 못했다.` |
| 체력 III | 기존 | | | |
| 순환 II (`Public/Mana 2`) | 기존 | | | |
| 강력함 I | 기존 | | | |

---

## 6. 신규 소환물 3종

| 소환물 (에셋) | 소환하는 쪽 | 체력 / 공격력 / 코스트 | 스킬 | behindName / behindDescription | 외형 |
|---|---|---|---|---|---|
| 쥐 떼 (`RatSwarm`) | 피리 부는 사나이 | 12 / 3 / 2 | 「갉아먹기」(`Gnaw`) 비용 2, 쿨 0, TargetType 1, deckTag 4: `적 하나에게 40% 피해를 2회 입힙니다.` | `쥐 떼` / `피리 소리를 따라 몰려나온 하멜른의 쥐 떼. 무엇이든 갉아먹습니다.` | 서로 꼬리가 엉킨 붉은 눈의 회색 쥐 대여섯 마리 덩어리. 가운데 쥐가 작은 피리를 물고 있다. |
| 날개 달린 원숭이 (`WingedMonkey`) | 서쪽 마녀 | 16 / 4 / 2 | 「낚아채기」(`Snatch`) 비용 2, 쿨 0, TargetType 1, deckTag 0: `적 하나에게 90% 피해.` | `날개 달린 원숭이` / `황금 모자의 주문에 묶인 원숭이. 하늘에서 낚아챕니다.` | 박쥐 날개를 단 작은 원숭이. 빨간 조끼와 작은 모자를 쓰고 갈고리 같은 발톱을 벌렸다. |
| 램프의 정령 (`LampJinn`) | 셰에라자드 | 18 / 5 / 2 | 「소원 하나」(`OneWish`) 비용 2, 쿨 0, TargetType 1, deckTag 0: `적 하나에게 90% 피해.` | `램프의 정령` / `낡은 램프에서 피어난 정령. 문지른 자의 소원을 들어줍니다.` | 하반신이 램프 연기로 이어진 푸른 거인 상반신. 팔에 금 팔찌, 팔짱을 끼고 비웃는다. |

- 소환물은 `passiveDatas`가 없다. `skillDatas`는 위 스킬 하나만 넣는다(기존 소환물과 같은 구성).
- 기존 소환물 에셋(`DeckExpansion/TeacupDog.asset`, `WolfPack.asset`)을 템플릿으로 복제한다.

---

## 7. 레벨 풀 배치

| 풀 | 추가할 LevelUnitDataSO | units |
|---|---|---|
| `level1Units` | MatchGirl, RedShoes, PiedPiper, Morozko | 각 유닛 1개 |
| `level2Units` | LittleMermaid, JekyllHyde, Icarus, WickedWitch | 각 유닛 1개 |
| `level3Units` | Ahab, Scheherazade, Dis, Surtr | 각 유닛 1개 |

소환물은 풀에 넣지 않는다. 보스 풀은 바꾸지 않는다.

---

## 8. 덱별 루트 (신규 조각 굵게)

| 덱 | 1막 | 2막 | 3막 |
|---|---|---|---|
| 출혈 | 백설공주 「날카로운 칼날」, **빨간 구두 「멈추지 않는 춤」**, **모로즈코 「동상」** | 늑대 「굶주림」, **인어공주 「마녀의 단검」** | 라스콜니코프 「심판」, **에이해브 「집념」·「핏빛 항적」**, **디스 「세 개의 입」** |
| 힘 | 기사 「망상」, 응시 「텔레스크린」 | 사자 「포효」, **지킬과 하이드 「지팡이 난타」·「두 얼굴」**, **이카로스 「태양을 향해」** | 데미안 「어두운 세계」, **에이해브 「작살잡이의 본능」** |
| 연사 | 흰 토끼 「회중시계」, **빨간 구두 「스텝」·「붉은 리듬」**, **피리 「경쾌한 가락」** | 표범 「날렵함」, **지킬과 하이드 「하이드의 미소」** | 라스콜니코프 「도끼의 무게」, **셰에라자드 「이야기의 절정」**, **수르트 「세계를 태우는 불」** |
| 화상 | 불탄 금서, 부싯깃 통, **성냥팔이 「성냥 한 개비」** | 하나비, 첫째 마녀, **이카로스 「태양의 열기」**, **서쪽 마녀 「마녀의 저주」** | 프로메테우스, 바바 야가, **수르트 「잿더미」·「타오르는 연격」** |
| 서리 | 카론, 백설공주, **모로즈코 「따뜻하니?」·「얼음 지팡이」**, **성냥팔이 「꺼져 가는 불빛」** | 서리, 둘째 마녀, **인어공주 「깊은 바다의 한기」** | 눈의 여왕, 프랑, **디스 「여섯 날개의 바람」·「배신자의 최후」** |
| 소환 | 기사, 부싯깃 통, **피리 「쥐잡이 선율」** | 사신, 셋째 마녀, **서쪽 마녀 「황금 모자」·「세 번의 명령」** | 태령, 눈의 여왕, 바바 야가, **셰에라자드 「램프를 문지르다」·「이야기꾼의 청중」** |

**새 덱 사이 다리**
- 화상 → 서리: 난로의 환영 / 서리 → 출혈: 동상, 얼음 속의 왕 / 출혈 → 서리: 배신자의 호수
- 연사 → 출혈: 붉은 리듬 / 연사 → 소환: 피리 소리 / 연사 → 화상: 타오르는 연격 / 연사 → 힘: 두 얼굴
- 출혈 → 힘: 칼날의 고통, 작살잡이의 본능 / 화상 → 힘: 녹아내리는 밀랍 / 소환 → 화상: 원숭이의 원한, 허수아비에게 불을

---

## 9. 밸런스 근거

### 9-1. 체력 (공용 패시브 포함, 배율 전)

| 막 | 기존 범위 | 신규 |
|---|---|---|
| 1막 | 40~75 (기사 40, 카론 75) | 성냥팔이 60, 빨간 구두 50, 피리 60(+쥐), 모로즈코 65 |
| 2막 | 80~110 (묶음 제외) | 인어공주 110, 지킬 105, 이카로스 100, 서쪽 마녀 80(+원숭이) |
| 3막 | 140~200 (태령 110+늑대) | 에이해브 180, 셰에라자드 160(+정령), 디스 180, 수르트 190 |

### 9-2. 대표 한 턴 피해 (기본 공격력 × 배율%, 상태 피해 제외, 레벨 배율 전)

| 막 | 기존 적 범위 | 신규 |
|---|---|---|
| 1막 | 6~10 (금서 6, 카론 6, 부싯깃 6, 흰 토끼 10) | 성냥팔이 7 + 화상1·서리1, 빨간 구두 6 + 출혈4, 피리 7 + 쥐(2.4/기), 모로즈코 5 + 서리3 |
| 2막 | 7~16 (메피 7, 충동 10, 서리 11, 사신 13, 하나비 16) | 인어공주 14 + 출혈2, 지킬 11~17(힘 포함), 이카로스 15 + 화상2, 서쪽 마녀 4 + 원숭이(3.6/기) + 화상 |
| 3막 | 14~32 (라스콜 14, 태령 19, 바바 22, 여왕 23, 데미안 24, 프로메테우스 32) | 에이해브 26 + 출혈3, 셰에라자드 15 + 정령(4.5/기), 디스 16 + 출혈6·서리3 또는 27, 수르트 26 + 화상 |

- 모든 신규 적은 같은 막 기존 범위의 중앙~상단에 놓았다. 상태 위주인 적(빨간 구두, 모로즈코, 서쪽 마녀, 디스)은 직접 피해를 낮추고 상태량으로 보상했다.
- 1막 적은 패시브를 둘(고유 1 + 공용 1)만 둬서 처음 만나는 플레이어도 읽기 쉽다.
- 결실 패시브는 전부 조건부다(연격 정확히 N, 출혈 6 이상, 서리 5 이상, 체력 50% 이하 1회). 한 장만으로는 평범하고 같은 계열이 모여야 세진다.
- 연격은 유닛별로 "이번 턴에 쓴 스킬 수"이고 턴 종료 시 사라진다. 같은 스킬을 다시 쓰면 비용이 1씩 오르므로, 적은 첫 턴에 스킬 2~3개가 한계다(이후 턴은 팀 공용 마나가 턴 수만큼 쌓여 3~4개). 그래서 연격 패시브의 첫 문턱은 2(셰에라자드만 3)로 잡아 적도 1턴부터 발동하게 했다.
- 위험 지점: 지킬 「두 얼굴」(턴마다 영구 힘 +1~2), 셰에라자드 「이야기의 절정」(표적 = 받는 피해 +50%, 거의 매 턴), 에이해브 「작살잡이의 본능」+「작살 세례」(한 스킬에 일시 힘 +3), 빨간 구두 「붉은 리듬」(1막인데 턴마다 적 전체 출혈 2~4). 플레이 후 과하면 각각 문턱 2·4→3·6, 연격 3→4, 작살 세례 3회→2회, 출혈 2→1로 낮춘다.
- **패시브 상향 (1차 구현 후 조정):** 붉은 리듬 연격 3·6/출혈 1 → 2·4·6/출혈 2, 피리 소리 연격 3·6 → 2·4, 동상 서리 3 이상/출혈 1 → 서리 있음/출혈 2, 두 얼굴 연격 3 → 2·4, 억눌린 본성 일시 힘 1 → 2, 태양의 열기 +25% → +40%(굶주림과 같게), 집념 +40% → +50%, 이야기의 절정 연격 5 → 3, 얼음 속의 왕 행동 불가 대상/출혈 3 → 서리 5 이상 대상/출혈 2(서리 빙결 문턱이 10이라 행동 불가 조건은 거의 안 걸림), 타오르는 연격 연격 3·6·9 → 2·4·6, 무스펠의 열기 -25% → -35%(서리 갑주와 비슷하게).

---

## 10. 구현 주의점 (코드 분석 결과)

1. **AllEnemies 대상 패시브에 대상별 조건을 넣지 않는다.** `Unit.TriggerPassives`는 효과 하나를 모든 대상에 돌리고, 한 대상이라도 false면 트리거 전체를 멈춘다. 그래서 AllEnemies + `RequireStatusEffect{checkCaster 0}`은 "첫 적이 조건을 못 맞추면 아무에게도 안 됨"이 된다. 이 기획의 AllEnemies 패시브는 조건이 없거나 `checkCaster 1`(자기 연격)만 본다.
2. 스킬의 `skillEffects`는 대상마다 반복된다. 자기 버프나 소환물 버프는 `afterSoloEffects`에 넣는다(한 번만 실행).
3. 스킬 효과의 반환값 false는 스킬을 멈추지 않는다. 스킬 안의 조건부 부여는 `FrostBuildupEffect`, `StackScaledDamageModifier`, HitData `onHitStatus`처럼 클래스 자체가 조건을 처리하는 것만 쓴다.
4. 연격은 `OnComboChanged` 패시브나 연격 `StackScaledDamageModifier` 스킬이 있는 유닛만 쌓는다(`SkillCommand.UsesCombo`). 이 기획의 연사 조각은 전부 둘 중 하나를 가진다.
5. `RequireStatusModifierDamage`/`RequireStatusModifierTakeDamage`는 트리거 종류와 상관없이 피해 계산 때 읽힌다. 기존 에셋과 같은 트리거 값을 쓴다.
6. `StackScaledDamageModifier`는 `현재 피해 × (1 + 스택 × percent/100)`이다. 한 히트에 두 개를 넣으면 곱연산이다.
7. 소환 스킬·패시브는 `maxActivePerCaster: 2`(필드 최대 3명 = 소환자 + 소환물 2). 화면 자리가 없으면 `BattleSetup.CanSummon`이 막는다.
8. 일반 적은 `bgmClip`을 비워 둔다(BGM은 보스만 쓴다).

---

## 11. 이미지 지시 (1차와 같은 스타일)

- 공통 프롬프트(영문, 각 캐릭터 앞에 붙인다):

```
Game character portrait for a dark literary card battler. Bold uniform thick black outlines, flat cel shading with one hard shadow tone, sharp angular jagged shapes, high contrast, limited palette of white, black and gray plus 1-2 accent colors. Anime-style sharp features for humans; surreal monstrous reinterpretation for fairy-tale motifs. Full body, front or 3/4 view, centered, transparent background, no ground shadow, no text.
```

| 캐릭터 | 강조색 | 프롬프트 |
|---|---|---|
| 성냥팔이 소녀 | 주황 불빛, 하늘색 서리 | A barefoot little girl in a snowy alley, apron pockets stuffed with matches, holding one freshly struck match; the lit side of her face glows orange while the other half of her body is frosted white, icicles hanging from her hair tips. |
| 빨간 구두 | 빨강 | A pair of glossy red enamel shoes dancing by themselves with knife-sharp heels, blood-stained white stockinged legs up to the knees, above which a black ribboned skirt dissolves into smoke. |
| 피리 부는 사나이 | 노랑, 빨강 | A tall gaunt handsome piper in a half-yellow half-red jester coat and feathered hat, eyes closed playing a long pipe, an unnaturally long smile, a line of red-eyed rats crawling out from under his coat. |
| 모로즈코 | 하늘색 | An old winter spirit crouching atop a fir tree, a floor-length beard made of icicle bundles, blue fur coat, ice staff, pupil-less white eyes, trees cracking where he snaps his fingers. |
| 인어공주 | 청록, 피 빨강 | A girl whose fish scales are half peeled into human legs, standing on a floor of upright blades with blood pooling at her feet, long teal hair dripping and freezing, a glowing shell at her throat instead of a voice, a silver dagger held behind her back. |
| 지킬과 하이드 | 초록 약병 | One man split vertically: the left half a neat gentleman with top hat, tailcoat and monocle holding a bubbling green potion, the right half a hunched hairy brute gripping a broken heavy cane, the seam between them a zigzag stitched line. |
| 이카로스 | 주황, 밀랍 노랑 | A beautiful youth with huge wings of feathers and wax, wing tips burning with melted wax dripping like candle tallow, a black sun disc behind his head, wax burn marks on his arms, eyes fixed upward. |
| 서쪽 마녀 | 금색, 주황 | A gaunt one-eyed witch whose single eye is like a telescope, a pointed golden cap, black cloak glowing like embers inside, an umbrella-shaped staff sparking flames, a bat-winged monkey crouching on her shoulder. |
| 에이해브 선장 | 피 빨강, 흰 고래 | A huge sea captain with a whalebone peg leg, torn captain's coat flapping, a white scar splitting his face vertically, a bundle of bloody harpoons on his back aiming a roped harpoon, the giant eye of a white whale in the waves behind him. |
| 셰에라자드 | 금색, 청록 | A beautiful storyteller wrapped in layered silk veils, a giant book open on her lap whose pages turn by themselves releasing shadows of lamps, carpets and swords, holding a smoking brass lamp, a crescent blade pointed at her neck yet her expression calm. |
| 디스 | 하늘색, 피 빨강 | A giant frozen chest-deep in an icy lake with three faces (red, yellow, black), human legs sticking out of each mouth, six bat-like wings spread behind raising a blizzard, tears and blood frozen under his chins. |
| 수르트 | 주황 용암 | A giant in black armor of hardened lava with orange light leaking from cracks, a crown of flame instead of a head and a shadowed face, a flaming sword as tall as himself on his shoulder, embers burning world-tree roots below. |
| 쥐 떼 | 빨강 눈 | A clump of five or six gray rats with tangled tails and red eyes, the center rat holding a tiny pipe in its mouth. |
| 날개 달린 원숭이 | 빨강 | A small monkey with bat wings, red vest and tiny hat, hooked claws spread. |
| 램프의 정령 | 파랑, 금색 | A blue giant upper body whose lower half is lamp smoke, gold bracelets on its arms, arms crossed, sneering. |

- 패시브 아이콘(가로 2:1, 짙은 자주~검정 배경, 상징 하나):

```
Passive skill icon, 2:1 wide, dark purple-black flat background with one diagonal accent light, a single bold symbol in thick black outline flat cel-shaded style, no text.
```

| 패시브 | 상징 |
|---|---|
| 난로의 환영 | 성냥불 속 놋쇠 난로 |
| 붉은 리듬 | 춤추는 빨간 구두 한 짝과 음표 |
| 피리 소리 | 피리와 줄지은 쥐 꼬리 |
| 동상 | 갈라진 얼음 손가락과 핏방울 |
| 칼날의 고통 | 칼날 위의 맨발 |
| 물거품이 되어 | 물거품으로 흩어지는 비늘 |
| 두 얼굴 | 반으로 갈라진 가면 |
| 억눌린 본성 | 부러진 지팡이를 쥔 털 난 손 |
| 녹아내리는 밀랍 | 녹아내리는 깃털 |
| 태양의 열기 | 검은 태양 원반 |
| 세 번의 명령 | 황금 모자 |
| 원숭이의 원한 | 불타는 박쥐 날개 |
| 집념 | 피 묻은 작살 |
| 작살잡이의 본능 | 밧줄 감긴 작살촉과 붉은 눈 |
| 흰 고래를 향한 증오 | 흰 고래의 눈 |
| 이야기의 절정 | 펼쳐진 책과 초승달 칼 |
| 이야기꾼의 청중 | 램프 연기 속 세 개의 눈 |
| 배신자의 호수 | 얼음 속에 갇힌 핏방울 |
| 얼음 속의 왕 | 얼음 위 세 개의 입 |
| 여섯 날개 | 여섯 장의 박쥐 날개와 눈보라 |
| 타오르는 연격 | 세 번 그어진 불칼 자국 |
| 무스펠의 열기 | 용암 갑주 조각 |

---

## 12. 플레이 검증 체크리스트

- [ ] 새 런에서 1막 풀 11칸, 2막 12칸, 3막 11칸이 되고 신규 적이 선택지에 나온다.
- [ ] 각 신규 적을 가진 계열 조각을 2개 이상 뺏은 뒤, 다음 일반전 선택지에 그 계열 적이 1명 이상 나온다.
- [ ] 소환 스킬·패시브가 소환자별 2기를 넘지 않는다(피리 부는 사나이는 스킬+패시브 합쳐 2기).
- [ ] 붉은 리듬·피리 소리·두 얼굴·이야기의 절정·타오르는 연격이 지정한 연격 값에서 한 번씩만 발동한다.
- [ ] 칼날 위의 걸음의 자기 출혈이 다음 스킬 때 터지고, 칼날의 고통이 그때 일시 힘 2를 준다.
- [ ] 작살잡이의 본능이 작살 세례 3회 명중에서 일시 힘 3을 주고 무한 반복하지 않는다.
- [ ] 배신자의 호수가 출혈 있는 적에게만 서리를 1 더 붙이고, 서리 면역 중에는 붙지 않는다.
- [ ] 얼어붙은 호수가 서리 1~4인 적에게만 서리 2를 더한다.
- [ ] 무스펠의 열기가 화상 있는 공격자에게서 받는 피해만 25% 줄인다.
- [ ] 노드를 찍지 않은 플레이어가 각 막 신규 적을 이길 수 있다.
- [ ] 도감에서 신규 적 15종, 스킬 39개, 패시브 22개가 보인다.

---

## 13. 2차 보강 (2026-12-05): 소환 상한 2기 + 패시브 18개 추가

### 13-1. 소환 상한

- 한 진영 필드에는 소환자 본인을 포함해 최대 3명이 선다. 그래서 신규 소환은 소환자당 **최대 2기**다.
- 대상 6곳의 `maxActivePerCaster`를 3에서 2로 바꾸고, 설명문 "(최대 3기)"를 "(최대 2기)"로 바꾼다.
  - 스킬: `PiedPiper/RatcatcherTune`, `WickedWitch/GoldenCap`, `Scheherazade/RubTheLamp`
  - 패시브: `PiedPiper/PipeCall`(효과 2곳), `WickedWitch/ThreeCommands`
- 일반 전투는 적이 2~3명 함께 나오는 경우가 많아 실제로는 빈칸이 0~1개다. 그래서 이번 추가 패시브는 소환물 수에 크게 기대지 않게 잡았다.
- 범위 밖: 기존 유닛(부싯깃 통, 바바 야가, 눈의 여왕, 세 마녀, 태령)의 소환 스킬에도 "(최대 3기)"가 남아 있다. 이번 작업에서는 건드리지 않는다.

### 13-2. 추가 패시브 18개

- 막별 추가 수:
  - 1막: 유닛마다 2개 (원래 고유 패시브가 1개뿐이었다)
  - 2막: 유닛마다 1개
  - 3막: 에이해브와 디스는 1개, 셰에라자드와 수르트는 2개
- 추가 후 고유 패시브 수는 1·2막 유닛이 모두 3개, 3막 유닛이 모두 4개다.
- 신규 C# 효과는 없다. AllEnemies 대상 트리거에는 대상별 조건을 넣지 않았다.
- 표기 규칙은 2장과 같다.
  - 트리거 번호에 이번에 새로 쓰는 것이 있다: 16 OnAlliedSummonHit, 17 OnDeath.
  - 추가 상태 GUID:
    - 일시 약화 (`OneWeakness.asset`) `181404068e3c4c743a51aef693d2980d`, 태그 `<link="oneweakness"><color=#C9F>[일시 약화]</color></link>`
    - 보호 (`Patience.asset`) `b1f928a599a4e854c94e1d1d0279eb66`
- `StatusEffect`의 targetType은 0 = 패시브 주인, 1 = 트리거 대상이다.

| 막 | 유닛 | 패시브 (에셋) | deckTag | 트리거 / 대상 | 효과 구성 | 설명 / 플레이버 | 템플릿 |
|---|---|---|---:|---|---|---|---|
| 1 | 성냥팔이 소녀 | 불씨 하나 (`OneSpark`) | 24 | 4 OnDamaged / 1 Opponent | `RequireStatusEffect{서리, 1, checkCaster 0}` → `StatusEffect{화상, 1, targetType 1}` | `[서리]가 있는 적을 명중 시 [화상] 1 부여` / `언 손끝에 성냥을 대자 작은 불씨가 옮겨 붙었다.` | `Apple/SnowBloodDrops` |
| 1 | 성냥팔이 소녀 | 할머니의 품 (`GrandmasEmbrace`) | 0 | 13 OnHealthLost / 0 Self | `RequireHealthPercent{50}` → `RequireUseLimit{1}` → `HealEffect{amount 15}` | `[체력 50% 이하가 되면 전투 중 한 번] 체력 15 회복` / `마지막 성냥불 속에서 할머니가 두 팔을 벌렸다.` | 조건 `Prometheus/RegrowingLiver`, 회복 `DollKing/FixString` |
| 1 | 빨간 구두 | 핏빛 무대 (`BloodStage`) | 1 | 4 OnDamaged / 1 Opponent | `RequireStatusModifierDamage{출혈, percent 25, minStacks 1}` | `[출혈]이 있는 적을 명중 시 피해량 + 25%` / `구두가 지나간 자리마다 붉은 발자국이 찍혔다.` | `Beasts/Hunger` |
| 1 | 빨간 구두 | 칼날 굽 (`BladedHeels`) | 1 | 3 OnHit / 1 Opponent | `StatusEffect{출혈, 1, targetType 1}` | `피격 시 공격자에게 [출혈] 1 부여` / `가까이 다가온 자는 뾰족한 굽에 발등을 찍혔다.` | `IceMage/SnowReprisal`(조건 제거) |
| 1 | 피리 부는 사나이 | 역병 (`Plague`) | 32 | 16 OnAlliedSummonHit / 1 Opponent | `SummonHitApplyStatus{일시 약화, addCount 1}` | `아군 소환물이 명중하면 대상에게 [일시 약화] 1 부여` / `쥐 떼가 지나간 마을에는 병이 돌았다.` | `WolfGirl/BloodScent` |
| 1 | 피리 부는 사나이 | 행진 (`March`) | 36 | 1 OnTurnStarted / 0 Self | `SummonCountScaling{신속, addCount 1}` | `[턴 시작 시] 아군 소환물 1기당 [신속] 1 얻음` / `쥐들은 피리 장단에 맞춰 발을 맞췄다.` | `Scheherazade/Audience` |
| 1 | 모로즈코 | 얼음 수염 (`IcicleBeard`) | 16 | 3 OnHit / 0 Self | `RequireStatusModifierTakeDamage{서리, percent -25}` | `[서리]가 있는 적에게 받는 피해량 - 25%` / `고드름 수염에 닿은 주먹은 그대로 얼어붙었다.` | `IceMage/RimeMail` |
| 1 | 모로즈코 | 겨울 숲 (`WinterForest`) | 16 | 0 OnBattleStarted / 4 AllEnemies | `StatusEffect{서리, 2, targetType 1}` | `[전투 시작 시] 모든 적에게 [서리] 2 부여` / `숲에 들어선 순간, 입김마저 하얗게 얼었다.` | `IceMage/FirstFrost` |
| 2 | 인어공주 | 바다 마녀의 거래 (`SeaWitchBargain`) | 3 | 0 OnBattleStarted / 0 Self | `StatusEffect{힘, 2, targetType 1}` → `StatusEffect{출혈, 2, targetType 1}` | `[전투 시작 시] [힘] 2와 [출혈] 2 얻음` / `목소리를 내어 주고 다리를 얻었다. 걸음마다 칼날이 박혔다.` | `Reaper/FirstWake`(트리거만) |
| 2 | 지킬과 하이드 | 완전한 변신 (`FullTransformation`) | 2 | 13 OnHealthLost / 0 Self | `RequireHealthPercent{50}` → `RequireUseLimit{1}` → `StatusEffect{힘, 2, targetType 1}` → `StatusEffect{신속, 2, targetType 1}` | `[체력 50% 이하가 되면 전투 중 한 번] [힘] 2, [신속] 2 얻음` / `그날 이후 지킬은 다시 돌아오지 못했다.` | `Ahab/WhaleHatred` |
| 2 | 이카로스 | 높이, 더 높이 (`HigherAndHigher`) | 10 | 1 OnTurnStarted / 0 Self | `StatusEffect{화상, 1, targetType 1}` → `StatusEffect{일시 힘, 1, targetType 1}` | `[턴 시작 시] 자신에게 [화상] 1, [일시 힘] 1 얻음` / `아버지의 목소리는 바람 소리에 묻혀 들리지 않았다.` | `Beasts/Roar` |
| 2 | 서쪽 마녀 | 불붙은 발톱 (`BurningClaws`) | 40 | 16 OnAlliedSummonHit / 1 Opponent | `SummonHitApplyStatus{화상, addCount 1}` | `아군 소환물이 명중하면 대상에게 [화상] 1 부여` / `원숭이들의 발톱에는 마녀의 불씨가 묻어 있었다.` | `WolfGirl/BloodScent` |
| 3 | 에이해브 선장 | 고래 뼈 의족 (`WhalebonePeg`) | 2 | 1 OnTurnStarted / 0 Self | `RequireUseLimit{3}` → `StatusEffect{보호, 1, targetType 1}` | `[턴 시작 시] [보호] 1 얻음 (전투 중 3회)` / `고래가 앗아 간 다리 대신, 그는 고래의 뼈로 섰다.` | `BlueWizzard/StarPower` |
| 3 | 셰에라자드 | 하룻밤 더 (`OneMoreNight`) | 0 | 2 OnTurnEnd / 0 Self | `HealEffect{amount 8}` | `[턴 종료 시] 체력 8 회복` / `이야기가 끝나지 않는 한, 그녀에게는 내일이 있었다.` | `DollKing/FixString` |
| 3 | 셰에라자드 | 다음 장 (`NextChapter`) | 4 | 1 OnTurnStarted / 0 Self | `StatusEffect{신속, 1, targetType 1}` | `[턴 시작 시] [신속] 1 얻음` / `"그런데 그 다음에 무슨 일이 있었는지 아시나요?"` | `Beasts/Agility` |
| 3 | 디스 | 코키토스의 얼음 (`CocytusIce`) | 16 | 3 OnHit / 0 Self | `RequireStatusModifierTakeDamage{서리, percent -30}` | `[서리]가 있는 적에게 받는 피해량 - 30%` / `호수의 얼음은 그 무엇도 지옥의 밑바닥에 닿지 못하게 했다.` | `IceMage/RimeMail` |
| 3 | 수르트 | 불의 거인 (`FireGiant`) | 8 | 0 OnBattleStarted / 4 AllEnemies | `StatusEffect{화상, 3, targetType 1}` | `[전투 시작 시] 모든 적에게 [화상] 3 부여` / `그가 일어서자 하늘 끝까지 불티가 날렸다.` | `IceMage/FirstFrost`(상태만 화상) |
| 3 | 수르트 | 라그나로크 (`Ragnarok`) | 8 | 17 OnDeath / 4 AllEnemies | `StatusEffect{화상, 5, targetType 1}` | `[사망 시] 모든 적에게 [화상] 5 부여` / `거인이 쓰러진 뒤에도 세계는 계속 불탔다.` | `SnowQueen/WinterTestament`(트리거만) |

- 템플릿 열의 에셋은 `PAP/00_GameModule/SO/PassiveData/` 아래 경로다. 구조(트리거·rid·참조 형식)만 복사하고, 값은 이 표대로 넣는다.
- 「바다 마녀의 거래」는 인어공주의 「칼날 위의 걸음」(자기 출혈 1)과 「칼날의 고통」(자기 출혈 발동 시 일시 힘 2)에 처음부터 불을 붙이는 시동 패시브다.
- 「높이, 더 높이」는 같은 턴 시작에 「녹아내리는 밀랍」(화상이 있으면 일시 힘 2)보다 먼저 돌아야 1턴부터 이어진다. 그래서 `passiveDatas`에서 「녹아내리는 밀랍」 앞에 둔다.
- 「행진」은 소환물이 있을 때만 의미가 있다. 소환물이 2기면 신속 2가 되어 「피리 소리」(연격 2·4) 발동을 돕는 소환→연사 다리 역할을 한다.

### 13-3. 유닛별 최종 `passiveDatas` 순서

| 유닛 | 순서 (공용 패시브는 맨 뒤) |
|---|---|
| 성냥팔이 소녀 | 난로의 환영, 불씨 하나, 할머니의 품, 체력 I |
| 빨간 구두 | 붉은 리듬, 핏빛 무대, 칼날 굽, 순환 I |
| 피리 부는 사나이 | 피리 소리, 역병, 행진, 체력 I |
| 모로즈코 | 동상, 얼음 수염, 겨울 숲, 체력 I |
| 인어공주 | 칼날의 고통, 물거품이 되어, 바다 마녀의 거래, 체력 II |
| 지킬과 하이드 | 두 얼굴, 억눌린 본성, 완전한 변신, 강력함 I, 체력 I |
| 이카로스 | 높이, 더 높이, 녹아내리는 밀랍, 태양의 열기, 체력 II |
| 서쪽 마녀 | 세 번의 명령, 원숭이의 원한, 불붙은 발톱, 체력 I |
| 에이해브 선장 | 집념, 작살잡이의 본능, 흰 고래를 향한 증오, 고래 뼈 의족, 강력함 II, 체력 III |
| 셰에라자드 | 이야기의 절정, 이야기꾼의 청중, 하룻밤 더, 다음 장, 순환 III, 체력 III, 강력함 I |
| 디스 | 배신자의 호수, 얼음 속의 왕, 여섯 날개, 코키토스의 얼음, 체력 III, 강력함 II |
| 수르트 | 타오르는 연격, 무스펠의 열기, 불의 거인, 라그나로크, 체력 III, 순환 II, 강력함 I |

### 13-4. 밸런스 근거

- 1막은 기존 1막 패시브와 같은 크기로 맞췄다.
  - 비교 대상: 응시 「시선」(피격 시 일시 보호 1), 백설공주 「날카로운 칼날」(명중 시 출혈 2)
  - 그래서 출혈 보정 +25%(2막 「굶주림」은 +40%), 받는 피해 -25%(2막 「서리 갑주」는 -35%), 전투 시작 서리 2(2막 「첫서리」와 같음. 빙결 문턱이 10이라 여유가 있다)로 잡았다.
- 2막은 유닛의 기존 덱 축을 1턴부터 돌게 하는 시동 패시브 위주로 넣었다(인어공주, 이카로스, 서쪽 마녀). 지킬은 50% 이하 한 번짜리 역전 패시브다.
- 3막은 방어·지속 패시브(보호 3회, 회복 8/턴, 받는 피해 -30%)와 전투 시작·사망 시 화상 같은 한 번짜리 큰 효과로 체력이 많은 3막 적이 오래 버티게 했다.
- 위험 지점과 낮출 값:
  - 수르트 「불의 거인」+「라그나로크」(전투 시작 화상 3 + 사망 시 화상 5): 과하면 사망 시 화상을 3으로 낮춘다.
  - 셰에라자드 「다음 장」(매 턴 신속 1, 「이야기의 절정」 연격 3을 더 쉽게 만든다): 과하면 다음 장을 「[전투 시작 시] [신속] 2」로 바꾼다.

### 13-5. 이미지 (패시브 아이콘 18장, 11장 공통 스타일)

| 패시브 | 상징 |
|---|---|
| 불씨 하나 | 서리 낀 손끝 위에서 피어나는 작은 성냥 불씨 |
| 할머니의 품 | 성냥불 빛 속에서 두 팔을 벌린 노부인의 실루엣 |
| 핏빛 무대 | 붉은 발자국이 이어진 나무 무대 바닥 |
| 칼날 굽 | 칼날처럼 뾰족한 빨간 구두 굽 클로즈업 |
| 역병 | 붉은 눈의 쥐 떼와 퍼지는 녹색 독기 |
| 행진 | 피리 소리를 따라 줄지어 걷는 쥐들의 그림자 |
| 얼음 수염 | 고드름 다발로 된 흰 수염 |
| 겨울 숲 | 눈 덮인 전나무 숲과 얼어붙은 입김 |
| 바다 마녀의 거래 | 조개 목걸이와 맞바꾼 칼날 박힌 두 다리 |
| 완전한 변신 | 깨진 초록 약병에서 솟는 털 덮인 손 |
| 높이, 더 높이 | 태양을 향해 치솟는 불붙은 밀랍 날개 |
| 불붙은 발톱 | 불씨가 묻은 원숭이 발톱 |
| 고래 뼈 의족 | 갑판을 디딘 고래 뼈 의족 |
| 하룻밤 더 | 새벽빛 아래 아직 펼쳐진 책 |
| 다음 장 | 저절로 넘어가는 책장과 빛나는 글자 |
| 코키토스의 얼음 | 얼어붙은 호수 위로 갈라지는 두꺼운 얼음 |
| 불의 거인 | 지평선 위로 일어서는 불꽃 왕관의 그림자 |
| 라그나로크 | 불타며 무너지는 세계수 |
