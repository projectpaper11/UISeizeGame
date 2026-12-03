# 덱 확장 적용 내역

UISeizeGame_DeckExpansion_Spec.md 기준. 신규 적 8개(세 마녀 각각 포함), 소환물 6개. 기본 스탯이며 전투 레벨 배율은 기존 게임에서 적용한다.

## 유닛 에셋 입력표

| UnitDataSO | unitName | health | damage | cost | profile | skillDatas | passiveDatas |
|---|---|---:|---:|---:|---|---|---|
| [WhiteRabbit.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/WhiteRabbit.asset) | 흰 토끼 | 65 | 6 | 3 | [WhiteRabbit.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/WhiteRabbit.prefab) | [Late.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WhiteRabbit/Late.asset), [ClockHands.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WhiteRabbit/ClockHands.asset), [BasicSkill.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Shared/BasicSkill.asset) | [PocketWatch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WhiteRabbit/PocketWatch.asset), [Mana 1.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Public/Mana%201.asset) |
| [Tinderbox.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/Tinderbox.asset) | 부싯깃 통 | 45 | 3 | 3 | [Tinderbox.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/Tinderbox.prefab) | [StrikeFlint.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Tinderbox/StrikeFlint.asset), [FirstDog.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Tinderbox/FirstDog.asset), [BasicSkill.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Shared/BasicSkill.asset) | [UndyingTinder.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Tinderbox/UndyingTinder.asset), [Health 1.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Public/Health%201.asset) |
| [FirstWitch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/FirstWitch.asset) | 첫째 마녀 | 32 | 3 | 2 | [FirstWitch.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/FirstWitch.prefab) | [BoilCauldron.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/BoilCauldron.asset), [BasicSkill.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Shared/BasicSkill.asset) | [BoilingCauldron.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/BoilingCauldron.asset) |
| [SecondWitch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/SecondWitch.asset) | 둘째 마녀 | 32 | 3 | 2 | [SecondWitch.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/SecondWitch.prefab) | [Sleet.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/Sleet.asset), [BasicSkill.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Shared/BasicSkill.asset) | [SleetMist.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/SleetMist.asset) |
| [ThirdWitch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/ThirdWitch.asset) | 셋째 마녀 | 32 | 2 | 2 | [ThirdWitch.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/ThirdWitch.prefab) | [CallApparition.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/CallApparition.asset), [BasicSkill.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Shared/BasicSkill.asset) | [Prophecy.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/Prophecy.asset) |
| [Prometheus.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/Prometheus.asset) | 프로메테우스 | 125 | 6 | 4 | [Prometheus.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/Prometheus.prefab) | [StolenEmber.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/StolenEmber.asset), [GiftOfFire.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/GiftOfFire.asset), [Inferno.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/Inferno.asset) | [UndyingFire.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Prometheus/UndyingFire.asset), [RegrowingLiver.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Prometheus/RegrowingLiver.asset) |
| [SnowQueen.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/SnowQueen.asset) | 눈의 여왕 | 120 | 6 | 4 | [SnowQueen.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/SnowQueen.prefab) | [MirrorShard.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/MirrorShard.asset), [IceKiss.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/IceKiss.asset), [SnowGuards.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/SnowGuards.asset), [Eternity.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/Eternity.asset) | [FrozenHeart.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/SnowQueen/FrozenHeart.asset), [Mana 1.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Public/Mana%201.asset) |
| [BabaYaga.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/BabaYaga.asset) | 바바 야가 | 100 | 6 | 5 | [BabaYaga.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/BabaYaga.prefab) | [SkullLantern.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/SkullLantern.asset), [IntoTheOven.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/IntoTheOven.asset), [MortarFlight.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/MortarFlight.asset) | [ChickenHut.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/BabaYaga/ChickenHut.asset), [BurningEyes.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/BabaYaga/BurningEyes.asset), [Health 2.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Public/Health%202.asset) |
| [Sancho.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/Sancho.asset) | 산초 | 22 | 2 | 2 | [Sancho.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/Sancho.prefab) | [DonkeyHeadbutt.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Sancho/DonkeyHeadbutt.asset), [BreadInSack.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Sancho/BreadInSack.asset) | 없음 |
| [TeacupDog.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/TeacupDog.asset) | 찻잔 눈의 개 | 14 | 3 | 2 | [TeacupDog.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/TeacupDog.prefab) | [EmberBite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/TeacupDog/EmberBite.asset) | 없음 |
| [Apparition.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/Apparition.asset) | 환영 | 12 | 3 | 1 | [Apparition.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/Apparition.prefab) | [PropheticWhisper.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Apparition/PropheticWhisper.asset) | 없음 |
| [WolfPack.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/WolfPack.asset) | 늑대 무리 | 15 | 3 | 2 | [WolfPack.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/WolfPack.prefab) | [PackBite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WolfPack/PackBite.asset) | 없음 |
| [SnowGuard.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/SnowGuard.asset) | 눈송이 근위병 | 10 | 2 | 1 | [SnowGuard.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/SnowGuard.prefab) | [Snowfall.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowGuard/Snowfall.asset) | 없음 |
| [SkullLantern.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion/SkullLantern.asset) | 해골 등불 | 16 | 2 | 1 | [SkullLantern.prefab](../Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion/SkullLantern.prefab) | [SpitEmber.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SkullLantern/SpitEmber.asset) | 없음 |

## SkillDataSO

### 늦었어!

- 에셋: [Late.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WhiteRabbit/Late.asset)
- Cost: 0 / skillCooldown: 1 / TargetType: 1 / deckTag: 4
- skillDescription:

```text
적 하나에게 40% 피해.
<link="swift"><color=#FF8>[신속]</color></link> 1 얻음
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "LungeEffect",
      "data": {
        "speed": 1.6
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 40,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 4687373904486308234, guid: c51b51faaf61e634dbc5bf6643eadd26, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: eb0e618a365a12a4e88314c4c44855b8, type: 2}",
        "addCount": 1,
        "targetType": 0
      }
    },
    {
      "$effect": "ReturnMoveEffect",
      "data": {
        "speed": 1.6,
        "timeTrack": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 시곗바늘

- 에셋: [ClockHands.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WhiteRabbit/ClockHands.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 4
- skillDescription:

```text
적 하나에게 30% 피해를 2회 입힙니다.
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 30,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 5366762785407360876, guid: 198bc914dbf768d418d21a06ad443efd, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.12
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 30,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 5366762785407360876, guid: 198bc914dbf768d418d21a06ad443efd, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 부싯돌 긋기

- 에셋: [StrikeFlint.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Tinderbox/StrikeFlint.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 8
- skillDescription:

```text
적 하나에게 50% 피해.
<link="burn"><color=#F82>[화상]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 50,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 2,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 첫 번째 개

- 에셋: [FirstDog.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Tinderbox/FirstDog.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 0 / deckTag: 40
- skillDescription:

```text
필드의 빈 아군 자리에 [찻잔 눈의 개] 1기 소환 (최대 2기)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "SummonUnitEffect",
      "data": {
        "unitData": "{fileID: 11400000, guid: f0ca92c874ae4fbeac2a4f302a6e8431, type: 2}",
        "maxActivePerCaster": 2,
        "player": "{fileID: 0}",
        "entranceDelay": 0,
        "entranceDuration": 0.35,
        "entranceHeight": -1
      }
    }
  ],
  "afterSoloEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
      }
    }
  ]
}
```

### 끓어라 가마솥

- 에셋: [BoilCauldron.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/BoilCauldron.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 4 / deckTag: 8
- skillDescription:

```text
모든 적에게 40% 피해.
<link="burn"><color=#F82>[화상]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 40,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 2,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 진눈깨비

- 에셋: [Sleet.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/Sleet.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
적 하나에게 90% 피해.
명중 시 <link="frost"><color=#AEC9F5>[서리]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 1f7d29669b8043f3ad3c58b508bcda27, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
            "onHitStacks": 2,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 환영을 부르다

- 에셋: [CallApparition.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/ThreeWitches/CallApparition.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 0 / deckTag: 32
- skillDescription:

```text
필드의 빈 아군 자리에 [환영] 1기 소환 (최대 2기)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "SummonUnitEffect",
      "data": {
        "unitData": "{fileID: 11400000, guid: e390db4386f44c6caa6f55a864dfc9a3, type: 2}",
        "maxActivePerCaster": 2,
        "player": "{fileID: 0}",
        "entranceDelay": 0,
        "entranceDuration": 0.35,
        "entranceHeight": -1
      }
    }
  ],
  "afterSoloEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
      }
    }
  ]
}
```

### 훔친 불씨

- 에셋: [StolenEmber.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/StolenEmber.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 8
- skillDescription:

```text
적 하나에게 80% 피해.
<link="burn"><color=#F82>[화상]</color></link> 3 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 80,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 3,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 인간에게 준 불

- 에셋: [GiftOfFire.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/GiftOfFire.asset)
- Cost: 3 / skillCooldown: 2 / TargetType: 4 / deckTag: 8
- skillDescription:

```text
모든 적에게 <link="burn"><color=#F82>[화상]</color></link> 4 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 5a1bf95422d3baff2e84b76b5ff03a2b, type: 3}"
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 4,
        "targetType": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 겁화

- 에셋: [Inferno.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Prometheus/Inferno.asset)
- Cost: 3 / skillCooldown: 2 / TargetType: 1 / deckTag: 8
- skillDescription:

```text
적 하나의 <link="burn"><color=#F82>[화상]</color></link>을 발동시킵니다. (<link="burn"><color=#F82>[화상]</color></link>만큼 피해, 절반 소모)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 5a1bf95422d3baff2e84b76b5ff03a2b, type: 3}"
      }
    },
    {
      "$effect": "ExplosionStackEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "vfx": "{fileID: 0}"
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 거울 조각

- 에셋: [MirrorShard.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/MirrorShard.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
적 하나에게 70% 피해.
명중 시 <link="frost"><color=#AEC9F5>[서리]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 70,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 1f7d29669b8043f3ad3c58b508bcda27, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
            "onHitStacks": 2,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 얼음 입맞춤

- 에셋: [IceKiss.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/IceKiss.asset)
- Cost: 2 / skillCooldown: 2 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
적 하나에게 <link="frost"><color=#AEC9F5>[서리]</color></link> 5 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: f828d0ae843f449eb68c83ab1cb3b045, type: 3}"
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
        "addCount": 5,
        "targetType": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 눈송이 근위대

- 에셋: [SnowGuards.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/SnowGuards.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 0 / deckTag: 48
- skillDescription:

```text
필드의 빈 아군 자리에 [눈송이 근위병] 1기 소환 (최대 2기)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "SummonUnitEffect",
      "data": {
        "unitData": "{fileID: 11400000, guid: eeb702a67d4a4823a36718674df5d37f, type: 2}",
        "maxActivePerCaster": 2,
        "player": "{fileID: 0}",
        "entranceDelay": 0,
        "entranceDuration": 0.35,
        "entranceHeight": -1
      }
    }
  ],
  "afterSoloEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
      }
    }
  ]
}
```

### 영원이라는 단어

- 에셋: [Eternity.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowQueen/Eternity.asset)
- Cost: 3 / skillCooldown: 2 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
적 하나에게 200% 피해.
대상의 <link="frost"><color=#AEC9F5>[서리]</color></link> 1당 피해량 + 15%
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 200,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: f828d0ae843f449eb68c83ab1cb3b045, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [
              {
                "$effect": "StackScaledDamageModifier",
                "data": {
                  "targetStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
                  "percent": 15,
                  "checkCaster": 0
                }
              }
            ],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 해골 등불

- 에셋: [SkullLantern.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/SkullLantern.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 0 / deckTag: 40
- skillDescription:

```text
필드의 빈 아군 자리에 [해골 등불] 1기 소환 (최대 2기)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "SummonUnitEffect",
      "data": {
        "unitData": "{fileID: 11400000, guid: 73b2c6ce4d7649e99b7c78070a956415, type: 2}",
        "maxActivePerCaster": 2,
        "player": "{fileID: 0}",
        "entranceDelay": 0,
        "entranceDuration": 0.35,
        "entranceHeight": -1
      }
    }
  ],
  "afterSoloEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
      }
    }
  ]
}
```

### 아궁이에 넣어라

- 에셋: [IntoTheOven.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/IntoTheOven.asset)
- Cost: 3 / skillCooldown: 2 / TargetType: 1 / deckTag: 40
- skillDescription:

```text
적 하나에게 120% 피해.
아군 소환물 1기당 <link="burn"><color=#F82>[화상]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 120,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 5a1bf95422d3baff2e84b76b5ff03a2b, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "SummonCountScaling",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 2
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 절구 비행

- 에셋: [MortarFlight.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/BabaYaga/MortarFlight.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 0
- skillDescription:

```text
적 하나에게 110% 피해.
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "LungeEffect",
      "data": {
        "speed": 1.4
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 110,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 4c85e9a09bdc15b46595571e9649cf87, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "ReturnMoveEffect",
      "data": {
        "speed": 1.4,
        "timeTrack": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 당나귀 박치기

- 에셋: [DonkeyHeadbutt.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Sancho/DonkeyHeadbutt.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 0
- skillDescription:

```text
90% 피해
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "LungeEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 4687373904486308234, guid: c51b51faaf61e634dbc5bf6643eadd26, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "ReturnMoveEffect",
      "data": {
        "speed": 1,
        "timeTrack": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 봇짐 속 빵

- 에셋: [BreadInSack.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Sancho/BreadInSack.asset)
- Cost: 2 / skillCooldown: 2 / TargetType: 2 / deckTag: 32
- skillDescription:

```text
자신을 포함한 모든 아군 체력 8 회복.
디버프 1개 제거
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 926a2c25df1d55bddbe4b1db95aaa256, type: 3}"
      }
    },
    {
      "$effect": "HealEffect",
      "data": {
        "amount": 8
      }
    },
    {
      "$effect": "CleanseDebuffsEffect",
      "data": {
        "maxCount": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 불똥 물기

- 에셋: [EmberBite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/TeacupDog/EmberBite.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 8
- skillDescription:

```text
80% 피해.
<link="burn"><color=#F82>[화상]</color></link> 1 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 80,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 3d4a5a8ca38c36ebfe6fc7660c1d1f8d, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 1,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 예언의 속삭임

- 에셋: [PropheticWhisper.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Apparition/PropheticWhisper.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 0
- skillDescription:

```text
60% 피해.
<link="oneweakness"><color=#F11>[일시 약화]</color></link> 1 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 60,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 181404068e3c4c743a51aef693d2980d, type: 2}",
        "addCount": 1,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 물어뜯기

- 에셋: [PackBite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WolfPack/PackBite.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 1
- skillDescription:

```text
90% 피해.
<link="bleeding"><color=#A00>[출혈]</color></link> 1 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 3d4a5a8ca38c36ebfe6fc7660c1d1f8d, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
        "addCount": 1,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 눈발

- 에셋: [Snowfall.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SnowGuard/Snowfall.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
40% 피해.
명중 시 <link="frost"><color=#AEC9F5>[서리]</color></link> 1 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 40,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 1f7d29669b8043f3ad3c58b508bcda27, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
            "onHitStacks": 1,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 불씨 뱉기

- 에셋: [SpitEmber.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/SkullLantern/SpitEmber.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 8
- skillDescription:

```text
50% 피해.
<link="burn"><color=#F82>[화상]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 50,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
        "addCount": 2,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 눈처럼 흰

- 에셋: [SnowWhite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Apple/SnowWhite.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 16
- skillDescription:

```text
적 하나에게 90% 피해.
명중 시 <link="frost"><color=#AEC9F5>[서리]</color></link> 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 1f7d29669b8043f3ad3c58b508bcda27, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
            "onHitStacks": 2,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 연속 할퀴기

- 에셋: [DoubleScratch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Beasts/DoubleScratch.asset)
- Cost: 1 / skillCooldown: 0 / TargetType: 1 / deckTag: 4
- skillDescription:

```text
40% 피해를 2회 입힙니다.
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 40,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 5366762785407360876, guid: 198bc914dbf768d418d21a06ad443efd, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.12
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 40,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 5366762785407360876, guid: 198bc914dbf768d418d21a06ad443efd, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 물어뜯기

- 에셋: [BeastBite.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Beasts/BeastBite.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 1
- skillDescription:

```text
90% 피해.
출혈 2 부여
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 3d4a5a8ca38c36ebfe6fc7660c1d1f8d, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "StatusEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
        "addCount": 2,
        "targetType": 1
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 울음

- 에셋: [Howl.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WolfGirl/Howl.asset)
- Cost: 2 / skillCooldown: 2 / TargetType: 0 / deckTag: 33
- skillDescription:

```text
필드의 빈 아군 자리에 [늑대 무리] 1기 소환 (최대 2기)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "SummonUnitEffect",
      "data": {
        "unitData": "{fileID: 11400000, guid: a214e96953fa42b3b12d9801a6b2d98f, type: 2}",
        "maxActivePerCaster": 2,
        "player": "{fileID: 0}",
        "entranceDelay": 0,
        "entranceDuration": 0.35,
        "entranceHeight": -1
      }
    }
  ],
  "afterSoloEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
      }
    }
  ]
}
```

### 밝은 세계, 어두운 세계

- 에셋: [WorldCrash.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Demian/WorldCrash.asset)
- Cost: 5 / skillCooldown: 0 / TargetType: 1 / deckTag: 6
- skillDescription:

```text
90%의 피해를 4회 입힙니다.
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 1d1f8b8a93394cedac8a6343ccf6543c, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.2
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 8a3cb9f05fe0f74bb557ba4c790b2051, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.2
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 532ad4eef33f13c837fd21f4448baa29, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.2
      }
    },
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 90,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 11400000, guid: 532ad4eef33f13c837fd21f4448baa29, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    },
    {
      "$effect": "IntervalEffect",
      "data": {
        "speed": 1,
        "interval": 0.2
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 심판

- 에셋: [Judgment.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/AxeKiller/Judgment.asset)
- Cost: 2 / skillCooldown: 1 / TargetType: 1 / deckTag: 1
- skillDescription:

```text
적 하나의 <link="bleeding"><color=#A00>[출혈]</color></link>을 발동시킵니다. (<link="bleeding"><color=#A00>[출혈]</color></link>만큼 피해, 절반 소모)
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "FeedbackTargetEffect",
      "data": {
        "speed": 1,
        "player": "{fileID: 11400000, guid: 9a1bf6f766f240e097e3eff9c9669956, type: 3}"
      }
    },
    {
      "$effect": "ExplosionStackEffect",
      "data": {
        "targetStatus": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
        "vfx": "{fileID: 0}"
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

### 도끼의 무게

- 에셋: [AxeWeight.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/AxeKiller/AxeWeight.asset)
- Cost: 2 / skillCooldown: 0 / TargetType: 1 / deckTag: 4
- skillDescription:

```text
적 하나에게 60% 피해.
<link="combo"><color=#FD5>[연격]</color></link> 1당 피해량 + 20%
```

효과 구성(beforeSoloEffects / skillEffects / afterSoloEffects):

```json
{
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "$effect": "DamageEffect",
      "data": {
        "hits": [
          {
            "fixedDamage": 0,
            "percent": 60,
            "delay": 0,
            "isDirection": 1,
            "vfx": "{fileID: 5366762785407360876, guid: 198bc914dbf768d418d21a06ad443efd, type: 3}",
            "missVfx": "{fileID: 0}",
            "freeNextUseOnMiss": 0,
            "onHitStatus": "{fileID: 0}",
            "onHitStacks": 0,
            "modifiers": [
              {
                "$effect": "StackScaledDamageModifier",
                "data": {
                  "targetStatus": "{fileID: 11400000, guid: dcd2a9010e7a4441bdd1f7d8acb10980, type: 2}",
                  "percent": 20,
                  "checkCaster": 1
                }
              }
            ],
            "lastModifiers": []
          }
        ],
        "suppressHitPassives": 0
      }
    },
    {
      "$effect": "KnockbackEffect",
      "data": {
        "speed": 1
      }
    }
  ],
  "afterSoloEffects": []
}
```

## PassiveDataSO

### 회중시계

- 에셋: [PocketWatch.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WhiteRabbit/PocketWatch.asset)
- deckTag: 6
- Description:

```text
<link="combo"><color=#FD5>[연격]</color></link>이 3, 6, 9가 될 때마다 <link="onestrength"><color=#F99>[일시 힘]</color></link> 2 얻음

<size=20><color=#AAAAAA>큰일 났다, 큰일 났어! 이러다 늦겠어!</color></size>
```

```json
[
  {
    "Trigger": 15,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "RequireStatusEffect",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: dcd2a9010e7a4441bdd1f7d8acb10980, type: 2}",
          "amount": 3,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: c706fd993863e6e4cbd04c27ce57cb87, type: 2}",
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  },
  {
    "Trigger": 15,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "RequireStatusEffect",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: dcd2a9010e7a4441bdd1f7d8acb10980, type: 2}",
          "amount": 6,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: c706fd993863e6e4cbd04c27ce57cb87, type: 2}",
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  },
  {
    "Trigger": 15,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "RequireStatusEffect",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: dcd2a9010e7a4441bdd1f7d8acb10980, type: 2}",
          "amount": 9,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: c706fd993863e6e4cbd04c27ce57cb87, type: 2}",
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 꺼지지 않는 부싯깃

- 에셋: [UndyingTinder.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Tinderbox/UndyingTinder.asset)
- deckTag: 40
- Description:

```text
[턴 시작 시] 아군 소환물 1기당 모든 적에게 <link="burn"><color=#F82>[화상]</color></link> 1 부여

<size=20><color=#AAAAAA>불씨는 통 안에서 꺼지지 않고 기다렸다.</color></size>
```

```json
[
  {
    "Trigger": 14,
    "targetType": 4,
    "Effects": [
      {
        "$effect": "FeedbackTargetEffect",
        "data": {
          "speed": 1,
          "player": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}"
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 불길아 타올라라

- 에셋: [BoilingCauldron.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/BoilingCauldron.asset)
- deckTag: 8
- Description:

```text
명중 시 <link="burn"><color=#F82>[화상]</color></link> 1 부여

<size=20><color=#AAAAAA>곱절로, 곱절로, 수고와 고생을. 불길아 타올라라, 가마솥아 끓어라.</color></size>
```

```json
[
  {
    "Trigger": 4,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 안개와 탁한 공기

- 에셋: [SleetMist.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/SleetMist.asset)
- deckTag: 16
- Description:

```text
[턴 종료 시] 모든 적에게 <link="frost"><color=#AEC9F5>[서리]</color></link> 1 부여

<size=20><color=#AAAAAA>천둥이 칠 때, 번개가 칠 때, 아니면 비가 올 때 다시 만나자.</color></size>
```

```json
[
  {
    "Trigger": 2,
    "targetType": 4,
    "Effects": [
      {
        "$effect": "FeedbackTargetEffect",
        "data": {
          "speed": 1,
          "player": "{fileID: 11400000, guid: 1f7d29669b8043f3ad3c58b508bcda27, type: 3}"
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 예언

- 에셋: [Prophecy.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/ThreeWitches/Prophecy.asset)
- deckTag: 32
- Description:

```text
[턴 시작 시] 아군 소환물 전체에게 <link="onestrength"><color=#F99>[일시 힘]</color></link> 2 부여

<size=20><color=#AAAAAA>여자가 낳은 자는 결코 너를 해치지 못하리라.</color></size>
```

```json
[
  {
    "Trigger": 14,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "DamageOther",
        "data": {
          "damage": 4,
          "lostHealthPercent": 0,
          "vfx": "{fileID: 11400000, guid: 7360c7b14bb13c2f7a16c72513c7ac6d, type: 3}"
        }
      }
    ]
  }
]
```

### 꺼지지 않는 불

- 에셋: [UndyingFire.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Prometheus/UndyingFire.asset)
- deckTag: 8
- Description:

```text
적의 <link="burn"><color=#F82>[화상]</color></link>이 턴 종료 시 절반이 아닌 1/4만 소모

<size=20><color=#AAAAAA>신들에게서 훔친 불은 다시는 꺼지지 않았다.</color></size>
```

```json
[
  {
    "Trigger": 1,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "BurnDecayModifier",
        "data": {}
      }
    ]
  }
]
```

### 다시 돋는 간

- 에셋: [RegrowingLiver.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Prometheus/RegrowingLiver.asset)
- deckTag: 0
- Description:

```text
[턴 시작 시] 체력 10 회복

<size=20><color=#AAAAAA>독수리는 매일 찾아왔고, 간은 매일 다시 돋아났다.</color></size>
```

```json
[
  {
    "Trigger": 1,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "FeedbackTargetEffect",
        "data": {
          "speed": 1,
          "player": "{fileID: 11400000, guid: 926a2c25df1d55bddbe4b1db95aaa256, type: 3}"
        }
      },
      {
        "$effect": "HealEffect",
        "data": {
          "amount": 10
        }
      }
    ]
  }
]
```

### 얼어붙은 심장

- 에셋: [FrozenHeart.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/SnowQueen/FrozenHeart.asset)
- deckTag: 16
- Description:

```text
[행동 불가] 상태인 적을 명중 시 피해량 + 50%

<size=20><color=#AAAAAA>그 아이의 심장은 이미 얼음덩어리가 되어 있었다.</color></size>
```

```json
[
  {
    "Trigger": 4,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "RequireStatusModifierDamage",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: b342aaadb899c9e40897081c86ed10dc, type: 2}",
          "percent": 50,
          "minStacks": 1
        }
      }
    ]
  }
]
```

### 닭다리 오두막

- 에셋: [ChickenHut.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/BabaYaga/ChickenHut.asset)
- deckTag: 32
- Description:

```text
[턴 종료 시] 아군 소환물 1기당 <link="onepatience"><color=#99F>[일시 보호]</color></link> 1 얻음

<size=20><color=#AAAAAA>오두막은 닭다리로 일어나 숲을 등지고 돌아섰다.</color></size>
```

```json
[
  {
    "Trigger": 14,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 459b1d8ef96ad614283355f477d9d70f, type: 2}",
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 불타는 눈구멍

- 에셋: [BurningEyes.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/BabaYaga/BurningEyes.asset)
- deckTag: 40
- Description:

```text
아군 소환물이 명중하면 대상에게 <link="burn"><color=#F82>[화상]</color></link> 1 부여

<size=20><color=#AAAAAA>해골들은 밤새 눈을 밝혔다.</color></size>
```

```json
[
  {
    "Trigger": 16,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "SummonHitApplyStatus",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
          "addCount": 1
        }
      }
    ]
  }
]
```

### 산초

- 에셋: [Sancho.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/TheKnight/Sancho.asset)
- deckTag: 32
- Description:

```text
[전투 시작 시] [산초] 1기 소환

<size=20><color=#AAAAAA>"나리, 저건 거인이 아니라 풍차라니까요!"</color></size>
```

```json
[
  {
    "Trigger": 0,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "SummonUnitEffect",
        "data": {
          "unitData": "{fileID: 11400000, guid: d58c4c7580284552889c3dfccd19d775, type: 2}",
          "maxActivePerCaster": 1,
          "player": "{fileID: 0}",
          "entranceDelay": 0,
          "entranceDuration": 0.35,
          "entranceHeight": -1
        }
      }
    ]
  }
]
```

### 눈 위의 핏방울

- 에셋: [SnowBloodDrops.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Apple/SnowBloodDrops.asset)
- deckTag: 17
- Description:

```text
<link="bleeding"><color=#A00>[출혈]</color></link>이 있는 적을 명중 시 <link="frost"><color=#AEC9F5>[서리]</color></link> 1 부여

<size=20><color=#AAAAAA>눈처럼 희고, 피처럼 붉고, 흑단처럼 검은 아이를 갖고 싶어라.</color></size>
```

```json
[
  {
    "Trigger": 4,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "RequireStatusEffect",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
          "amount": 1,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 포효

- 에셋: [Roar.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Beasts/Roar.asset)
- deckTag: 2
- Description:

```text
[턴 시작 시] <link="onestrength"><color=#F99>[일시 힘]</color></link> 1 얻음

<size=20><color=#AAAAAA>머리를 쳐들고, 굶주림에 미친 듯 다가오는 사자</color></size>
```

```json
[
  {
    "Trigger": 1,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: c706fd993863e6e4cbd04c27ce57cb87, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 날렵함

- 에셋: [Agility.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Beasts/Agility.asset)
- deckTag: 4
- Description:

```text
[턴 시작 시] <link="swift"><color=#FF8>[신속]</color></link> 1 얻음

<size=20><color=#AAAAAA>날렵하고 몹시 재빠른, 얼룩 가죽의 표범</color></size>
```

```json
[
  {
    "Trigger": 1,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: eb0e618a365a12a4e88314c4c44855b8, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 굶주림

- 에셋: [Hunger.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Beasts/Hunger.asset)
- deckTag: 1
- Description:

```text
<link="bleeding"><color=#A00>[출혈]</color></link>이 있는 적을 명중 시 피해량 + 25%

<size=20><color=#AAAAAA>온갖 탐욕을 품은 듯 야윈 암늑대</color></size>
```

```json
[
  {
    "Trigger": 4,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "RequireStatusModifierDamage",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
          "percent": 25,
          "minStacks": 1
        }
      }
    ]
  }
]
```

### 요원불침

- 에셋: [FlameDefense.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Phoenix/FlameDefense.asset)
- deckTag: 8
- Description:

```text
피격 시 공격자에게 <link="burn"><color=#F82>[화상]</color></link> 1 부여

<size=20><color=#AAAAAA>불길에 손을 댄 자는 그 불을 옮겨 간다.</color></size>
```

```json
[
  {
    "Trigger": 3,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "FeedbackTargetEffect",
        "data": {
          "speed": 1,
          "player": "{fileID: 11400000, guid: fdfe3b6b9925cd87205aca81247d65ea, type: 3}"
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: 32a97d352d3627f40ab67f150845b2de, type: 2}",
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 무리의 우두머리

- 에셋: [PackLeader.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WolfGirl/PackLeader.asset)
- deckTag: 34
- Description:

```text
[턴 시작 시] 아군 소환물 전체 <link="onestrength"><color=#F99>[일시 힘]</color></link> 2 부여

<size=20><color=#AAAAAA>달이 차오르면, 숲의 모든 늑대가 그녀를 따랐다.</color></size>
```

```json
[
  {
    "Trigger": 1,
    "targetType": 2,
    "Effects": [
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: c706fd993863e6e4cbd04c27ce57cb87, type: 2}",
          "addCount": 2,
          "targetType": 1,
          "onlySummons": 1
        }
      }
    ]
  }
]
```

### 피 냄새

- 에셋: [BloodScent.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WolfGirl/BloodScent.asset)
- deckTag: 33
- Description:

```text
아군 소환물이 명중하면 대상에게 <link="bleeding"><color=#A00>[출혈]</color></link> 1 부여

<size=20><color=#AAAAAA>상처 난 짐승은 멀리서도 냄새로 알 수 있다.</color></size>
```

```json
[
  {
    "Trigger": 16,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "SummonHitApplyStatus",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: ee8d9db9b65ea714ca78db08064723f0, type: 2}",
          "addCount": 1
        }
      }
    ]
  }
]
```

### 버림받은 자

- 에셋: [The Forsaken.asset](../Assets/00_WorkFolder/KJS/01.SO/PassiveData/08.Frankenstein/The%20Forsaken.asset)
- deckTag: 2
- Description:

```text
[체력 50% 이하가 되면 전투 중 한 번] <link="strength"><color=#F99>[힘]</color></link> 4 얻음

<size=20><color=#AAAAAA>버려진 것은 그 무엇보다 오래 버틴다.</color></size>
```

```json
[
  {
    "Trigger": 13,
    "targetType": 0,
    "Effects": [
      {
        "$effect": "RequireHealthPercent",
        "data": {
          "percent": 50
        }
      },
      {
        "$effect": "RequireUseLimit",
        "data": {
          "limit": 1
        }
      },
      {
        "$effect": "StatusEffect",
        "data": {
          "targetStatus": "{fileID: 11400000, guid: aadd84dda38ceed4ea67f821172596b7, type: 2}",
          "addCount": 4,
          "targetType": 1
        }
      }
    ]
  }
]
```

### 얼음 위의 추격

- 에셋: [IcePursuit.asset](../Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MonsterGirl/IcePursuit.asset)
- deckTag: 16
- Description:

```text
<link="frost"><color=#AEC9F5>[서리]</color></link>가 5 이상인 적을 명중 시 피해량 + 40%

<size=20><color=#AAAAAA>"나를 따라 북쪽의 영원한 얼음으로 오라."</color></size>
```

```json
[
  {
    "Trigger": 4,
    "targetType": 1,
    "Effects": [
      {
        "$effect": "RequireStatusModifierDamage",
        "data": {
          "targetEffect": "{fileID: 11400000, guid: 858f837f3cb645bbbe1e0dd7268a6fbe, type: 2}",
          "percent": 40,
          "minStacks": 5
        }
      }
    ]
  }
]
```

## 시스템 변경

- SkillDataSO와 PassiveDataSO에 DeckTag를 지정하고 LevelUnitDataSO에서 구성 유닛의 태그 합집합을 계산한다.
- 런 중 강탈한 조각의 계열 횟수를 기록한다. 새 런에서 초기화하고 동률은 무작위다. 일반전 선택지는 최다 계열을 하나 보장하며 중복 없이 나머지를 뽑는다. 풀이 적어도 무한 반복하지 않는다.
- 보스 전투의 적 패시브 강탈을 막는다. 보스 선택 풀과 스킬 강탈은 기존 흐름이다.
- 모든 실제 스킬 실행 및 재사용마다 효과 적용 후 연격 1을 얻고, 소유자의 턴 종료 시 사라진다. 최대 10. 회중시계는 3·6·9에서 일시 힘을 얻는다.
- 아군 소환물의 실제 명중을 피 냄새와 불타는 눈구멍에 전달한다.
- 살아 있는 상대의 꺼지지 않는 불이 있으면 화상 소모량은 내림한 1/4, 없으면 내림한 1/2이다.
- ExplosionStackEffect는 소모 전 스택으로 피해를 계산한다. 상태가 없는 대상도 안전하게 처리한다.
- 새 게임 효과에 연출 필드를 추가하지 않았으며 기존 HitData VFX와 FeedbackTargetEffect를 사용했다.

## 검증 결과

- 전체 Assembly-CSharp C# 컴파일 통과.
- 실제 소스의 계산·선택 로직을 Unity 의존 부분만 대체한 독립 테스트에서 268개 assertion 통과.
- YAML, GUID와 프리팹 component fileID, managed-reference RID, 유닛 스탯·스킬 비용·쿨다운·소환 제한 검사 통과.
- 레벨 1/2/3 일반전 풀 7/7/7, 기존 보스 풀 보존 확인.
- 14개 프로필 + 17개 패시브 일러스트 + 연격 아이콘, 총 32개 생성 이미지 및 Sprite importer 연결. 내장 image_gen으로 생성했으며 프롬프트는 DeckExpansion-ImagePrompts.json에 기록했다.
- Unity 화면을 조작하거나 플레이 모드를 실행하지 않았다. 실제 플레이 밸런스와 연출 타이밍은 아래 항목으로 확인해야 한다.

## 플레이 검증 체크리스트

- [ ] 새 런에서 각 레벨 신규 적이 선택지에 등장하고, 세 마녀는 한 칸에서 세 유닛으로 등장한다.
- [ ] 같은 계열 조각을 강탈한 뒤 다음 일반전 선택지에 해당 계열 적이 나온다.
- [ ] 보스와 보스 소환물의 패시브 강탈은 막히고 스킬 강탈은 정상이다.
- [ ] 실제 스킬 및 재사용 시 연격이 오르고, 회중시계는 3·6·9에서 한 번씩 발동한다. 연격은 자신의 턴 끝에 사라진다.
- [ ] 각 소환물은 소환자별 2기 제한(산초는 1기)을 지키며 빈 아군 슬롯에 배치된다.
- [ ] 아군 소환물의 명중과 죽음 패시브가 지정한 대상에게만 한 번씩 적용된다.
- [ ] 프로메테우스 생존 시 상대 화상 소모량이 1/4이고 사망하거나 패시브를 빼앗으면 원래대로 돌아온다.
- [ ] 산초의 빵은 모든 아군을 8 회복하고 디버프를 각 1개만 제거한다.
- [ ] 겁화/심판은 소모 전 화상/출혈 스택만큼 피해를 주고 절반 소모한다.
- [ ] 노드가 없는 플레이어의 신규 전투 난이도와 서리덱의 보스 행동 봉쇄 시간을 점검한다.
