# UISeizeGame 덱 확장 2차 구현

수치 기준은 기본 체력·공격력·코스트이며 전투에서 기존 막별 배율이 적용된다.

## 유닛 에셋 입력표

| 막 | 유닛 | 체력 / 공격력 / 코스트 | 스킬 | 패시브 |
|---|---|---|---|---|
| 1막 | 성냥팔이 소녀 (MatchGirl) | 45 / 5 / 3 | 성냥 한 개비, 꺼져 가는 불빛, 기본 타격 | 난로의 환영, 체력 I |
| 1막 | 빨간 구두 (RedShoes) | 50 / 5 / 3 | 스텝, 멈추지 않는 춤, 기본 타격 | 붉은 리듬, 순환 I |
| 1막 | 피리 부는 사나이 (PiedPiper) | 45 / 5 / 3 | 쥐잡이 선율, 경쾌한 가락, 기본 타격 | 피리 소리, 체력 I |
| 1막 | 모로즈코 (Morozko) | 50 / 5 / 3 | 따뜻하니?, 얼음 지팡이, 기본 타격 | 동상, 체력 I |
| 2막 | 인어공주 (LittleMermaid) | 80 / 6 / 4 | 칼날 위의 걸음, 깊은 바다의 한기, 마녀의 단검 | 칼날의 고통, 물거품이 되어, 체력 II |
| 2막 | 지킬과 하이드 (JekyllHyde) | 90 / 6 / 4 | 변신약, 지팡이 난타, 하이드의 미소 | 두 얼굴, 억눌린 본성, 강력함 I, 체력 I |
| 2막 | 이카로스 (Icarus) | 70 / 7 / 4 | 깃털 세례, 태양을 향해, 추락 | 녹아내리는 밀랍, 태양의 열기, 체력 II |
| 2막 | 서쪽 마녀 (WickedWitch) | 65 / 5 / 4 | 황금 모자, 허수아비에게 불을, 마녀의 저주 | 세 번의 명령, 원숭이의 원한, 체력 I |
| 3막 | 에이해브 선장 (Ahab) | 140 / 8 / 5 | 작살 투척, 핏빛 항적, 작살 세례, 갑판 위의 맹세 | 집념, 작살잡이의 본능, 흰 고래를 향한 증오, 강력함 II, 체력 III |
| 3막 | 셰에라자드 (Scheherazade) | 120 / 7 / 6 | 이야기 한 토막, 램프를 문지르다, 천하룻밤, 다음 이야기는 내일 밤에 | 이야기의 절정, 이야기꾼의 청중, 순환 III, 체력 III, 강력함 I |
| 3막 | 디스 (Dis) | 140 / 7 / 5 | 여섯 날개의 바람, 세 개의 입, 얼어붙은 호수, 배신자의 최후 | 배신자의 호수, 얼음 속의 왕, 여섯 날개, 체력 III, 강력함 II |
| 3막 | 수르트 (Surtr) | 150 / 9 / 6 | 불칼 휘두르기, 무스펠의 불길, 잿더미, 세계를 태우는 불 | 타오르는 연격, 무스펠의 열기, 체력 III, 순환 II, 강력함 I |
| 소환 | 쥐 떼 (RatSwarm) | 12 / 3 / 2 | 갉아먹기 | 없음 |
| 소환 | 날개 달린 원숭이 (WingedMonkey) | 16 / 4 / 2 | 낚아채기 | 없음 |
| 소환 | 램프의 정령 (LampJinn) | 18 / 5 / 2 | 소원 하나 | 없음 |

## SkillDataSO

### 성냥 한 개비 (Matchstick)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/MatchGirl/Matchstick.asset

```json
{
  "deckTag": 24,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 40,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "b78baa4bb6a146e3a32c5c3b06a30331",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1,
          "requiresPreviousHit": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 꺼져 가는 불빛 (FadingLight)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/MatchGirl/FadingLight.asset

```json
{
  "deckTag": 16,
  "Cost": 2,
  "skillCooldown": 2,
  "TargetType": 4,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "c265db1b1a834adbac85b1c4d4554e1f",
            "type": 3
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 스텝 (Step)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RedShoes/Step.asset

```json
{
  "deckTag": 5,
  "Cost": 0,
  "skillCooldown": 1,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    },
    {
      "rid": 104
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "LungeEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1.6
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "fb00e0a1a35843f99b339b4a7bf0c4a0",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "ReturnMoveEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1.6,
          "timeTrack": 1
        }
      }
    ]
  }
}
```

### 멈추지 않는 춤 (EndlessDance)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RedShoes/EndlessDance.asset

```json
{
  "deckTag": 5,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    },
    {
      "rid": 104
    },
    {
      "rid": 105
    },
    {
      "rid": 106
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 5366762785407360876,
                "guid": "21020f7c536c4f9db4de2b37e9245db2",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 5366762785407360876,
                "guid": "21020f7c536c4f9db4de2b37e9245db2",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 5366762785407360876,
                "guid": "21020f7c536c4f9db4de2b37e9245db2",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 106,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 쥐잡이 선율 (RatcatcherTune)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/PiedPiper/RatcatcherTune.asset

```json
{
  "deckTag": 32,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [
    {
      "rid": 102
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "2f7b1bad91434edf82d7ba510fc09146",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 0
          },
          "entranceDelay": 0,
          "entranceDuration": 0.35,
          "entranceHeight": -1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "8a2505fc6f514e16a9da703e6d3c9d1d",
            "type": 3
          }
        }
      }
    ]
  }
}
```

### 경쾌한 가락 (LivelyAir)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/PiedPiper/LivelyAir.asset

```json
{
  "deckTag": 36,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "skillEffects": [
    {
      "rid": 103
    },
    {
      "rid": 104
    }
  ],
  "afterSoloEffects": [
    {
      "rid": 105
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackDirectionEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "d904f57c70f44c09981b729d43c1e217",
            "type": 3
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 40,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "296dbf4d4b904d7cb48e329d38df1947",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "AlliedSummonStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1,
          "onlyOwnedSummons": 0
        }
      }
    ]
  }
}
```

### 따뜻하니? (AreYouWarm)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Morozko/AreYouWarm.asset

```json
{
  "deckTag": 16,
  "Cost": 1,
  "skillCooldown": 1,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "96dc4b9405db4ecd84130c741541d279",
            "type": 3
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 얼음 지팡이 (IceStaff)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Morozko/IceStaff.asset

```json
{
  "deckTag": 16,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 80,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "619a32f672624ebd9bd2786971d3fbe4",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "percent": 10,
          "checkCaster": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 칼날 위의 걸음 (KnifeSteps)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/KnifeSteps.asset

```json
{
  "deckTag": 1,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [
    {
      "rid": 102
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "757343a72f0d4ace8c8225afcd8b1710",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 2,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 1,
          "targetType": 0
        }
      }
    ]
  }
}
```

### 깊은 바다의 한기 (DeepSeaChill)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/DeepSeaChill.asset

```json
{
  "deckTag": 16,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 4,
  "beforeSoloEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "skillEffects": [
    {
      "rid": 103
    },
    {
      "rid": 104
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "22875548811c42e5900822ce11f429d8",
            "type": 3
          },
          "playOnCaster": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.13
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 0,
              "vfx": {
                "fileID": 11400000,
                "guid": "1e457e9e4eaf4d8a8b2bf515970dc527",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 마녀의 단검 (SeaWitchDagger)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/SeaWitchDagger.asset

```json
{
  "deckTag": 1,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 130,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 467637533163279729,
                "guid": "05ce24e9a3a84d60bdcf53aa8292b480",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "percent": 10,
          "checkCaster": 0
        }
      }
    ]
  }
}
```

### 변신약 (Transformation)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/Transformation.asset

```json
{
  "deckTag": 6,
  "Cost": 1,
  "skillCooldown": 2,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "1c130844d7b344459370e15eb6f9b596",
            "type": 3
          },
          "playOnCaster": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 1,
          "targetType": 0
        }
      }
    ]
  }
}
```

### 지팡이 난타 (CaneFlurry)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/CaneFlurry.asset

```json
{
  "deckTag": 2,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    },
    {
      "rid": 104
    },
    {
      "rid": 105
    },
    {
      "rid": 106
    },
    {
      "rid": 107
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "95f961c7b53741bfbe4ca257dfb7574b",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "95f961c7b53741bfbe4ca257dfb7574b",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.1
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "95f961c7b53741bfbe4ca257dfb7574b",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 106,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.1
        }
      },
      {
        "rid": 107,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "95f961c7b53741bfbe4ca257dfb7574b",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 하이드의 미소 (HydeGrin)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/HydeGrin.asset

```json
{
  "deckTag": 4,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 5366762785407360876,
                "guid": "78a672d0934849b9af61379f143a040b",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "percent": 15,
          "checkCaster": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 깃털 세례 (FeatherVolley)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/FeatherVolley.asset

```json
{
  "deckTag": 8,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "14007d579fc241448d053a02dec02763",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 30,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "14007d579fc241448d053a02dec02763",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 태양을 향해 (TowardTheSun)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/TowardTheSun.asset

```json
{
  "deckTag": 10,
  "Cost": 2,
  "skillCooldown": 2,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "a8153c5c4711449194d4b709cbeaf431",
            "type": 3
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 2,
          "targetType": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 3,
          "targetType": 0
        }
      }
    ]
  }
}
```

### 추락 (Fall)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/Fall.asset

```json
{
  "deckTag": 8,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 160,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "e403691ff109436e9c0bd76d475c8cb5",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "percent": 10,
          "checkCaster": 1
        }
      }
    ]
  }
}
```

### 황금 모자 (GoldenCap)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/GoldenCap.asset

```json
{
  "deckTag": 32,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "c1615c6ee5954a9daf8c8b6dfa776f29",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 11400000,
            "guid": "db7100bf5e9742b1a5818b14c3576b5b",
            "type": 3
          },
          "entranceDelay": 0,
          "entranceDuration": 0.35,
          "entranceHeight": -1
        }
      }
    ]
  }
}
```

### 허수아비에게 불을 (BurnTheScarecrow)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/BurnTheScarecrow.asset

```json
{
  "deckTag": 40,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 70,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "5f96ad1749cd42f49d1a5750d2fce3c7",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "SummonCountScaling",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 마녀의 저주 (WitchCurse)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/WitchCurse.asset

```json
{
  "deckTag": 8,
  "Cost": 2,
  "skillCooldown": 2,
  "TargetType": 4,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "ecaf284826fb4945b62aaca613aeb92e",
            "type": 3
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 작살 투척 (HarpoonThrow)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/HarpoonThrow.asset

```json
{
  "deckTag": 1,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 100,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "c22cc2eb39694ab1a0a8b84fc5a439b5",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 3,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 핏빛 항적 (BloodyWake)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/BloodyWake.asset

```json
{
  "deckTag": 1,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 120,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "bec7e95e03854032af3a739e81b0acae",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "percent": 12,
          "checkCaster": 0
        }
      }
    ]
  }
}
```

### 작살 세례 (HarpoonVolley)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/HarpoonVolley.asset

```json
{
  "deckTag": 3,
  "Cost": 4,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    },
    {
      "rid": 104
    },
    {
      "rid": 105
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "cb7eb3b9679b44d6bfa63b3f98074f54",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "cb7eb3b9679b44d6bfa63b3f98074f54",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 4687373904486308234,
                "guid": "cb7eb3b9679b44d6bfa63b3f98074f54",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 갑판 위의 맹세 (QuarterdeckOath)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/QuarterdeckOath.asset

```json
{
  "deckTag": 2,
  "Cost": 1,
  "skillCooldown": 2,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "ecf562f826d8447a90ff7703f68d59c6",
            "type": 3
          },
          "playOnCaster": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 1,
          "targetType": 0
        }
      }
    ]
  }
}
```

### 이야기 한 토막 (StoryFragment)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/StoryFragment.asset

```json
{
  "deckTag": 4,
  "Cost": 1,
  "skillCooldown": 1,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [
    {
      "rid": 102
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "a7bf7c56efe8440ea043b1baa463e1d0",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 1,
          "targetType": 0
        }
      }
    ]
  }
}
```

### 램프를 문지르다 (RubTheLamp)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/RubTheLamp.asset

```json
{
  "deckTag": 32,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "8fc1fac5129f4b6d977e49a60166695d",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 11400000,
            "guid": "103d81be7fb04f5b99a9caeb23da75a6",
            "type": 3
          },
          "entranceDelay": 0,
          "entranceDuration": 0.35,
          "entranceHeight": -1
        }
      }
    ]
  }
}
```

### 천하룻밤 (ThousandAndOneNights)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/ThousandAndOneNights.asset

```json
{
  "deckTag": 36,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "skillEffects": [
    {
      "rid": 103
    },
    {
      "rid": 105
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "7364161bdd17458ea574ce4db0372643",
            "type": 3
          },
          "playOnCaster": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.14
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 80,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "ab1f0fcc1cd94ca0b45d62bd0b66ce88",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 104
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 30,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "percent": 15,
          "checkCaster": 1
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "KnockbackEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1
        }
      }
    ]
  }
}
```

### 다음 이야기는 내일 밤에 (UntilTomorrowNight)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/UntilTomorrowNight.asset

```json
{
  "deckTag": 36,
  "Cost": 2,
  "skillCooldown": 2,
  "TargetType": 0,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [
    {
      "rid": 103
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "60ecba82fd454f3292d945ef6b64e535",
            "type": 3
          },
          "playOnCaster": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 2,
          "targetType": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "AlliedSummonStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1,
          "onlyOwnedSummons": 0
        }
      }
    ]
  }
}
```

### 여섯 날개의 바람 (SixWingWind)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/SixWingWind.asset

```json
{
  "deckTag": 16,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 4,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "FeedbackTargetEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "player": {
            "fileID": 11400000,
            "guid": "762c0901170f40b8b20aeeba5c6834da",
            "type": 3
          },
          "playOnCaster": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 세 개의 입 (ThreeMouths)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/ThreeMouths.asset

```json
{
  "deckTag": 1,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    },
    {
      "rid": 104
    },
    {
      "rid": 105
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "1f802c7bf32e479597a1eb16568ea736",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 2,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "1f802c7bf32e479597a1eb16568ea736",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 2,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "1f802c7bf32e479597a1eb16568ea736",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "ee8d9db9b65ea714ca78db08064723f0",
                "type": 2
              },
              "onHitStacks": 2,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 얼어붙은 호수 (FrozenLake)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/FrozenLake.asset

```json
{
  "deckTag": 16,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 100,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "a08f060c78584ff88d16f658e30eed7a",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "FrostBuildupEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 배신자의 최후 (TraitorsEnd)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/TraitorsEnd.asset

```json
{
  "deckTag": 17,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 120,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "b6169c0ec9cb4755a3ea0f38a9e86a86",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                },
                {
                  "rid": 103
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "percent": 10,
          "checkCaster": 0
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "percent": 10,
          "checkCaster": 0
        }
      }
    ]
  }
}
```

### 불칼 휘두르기 (FlameSword)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/FlameSword.asset

```json
{
  "deckTag": 12,
  "Cost": 1,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "254a913374944f289d8bff70cccbb252",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 1,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 무스펠의 불길 (MuspelFlame)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/MuspelFlame.asset

```json
{
  "deckTag": 8,
  "Cost": 2,
  "skillCooldown": 1,
  "TargetType": 4,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 50,
              "delay": 0,
              "isDirection": 0,
              "vfx": {
                "fileID": 11400000,
                "guid": "a7938022f8f142b5b7ac9a3050c1035f",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 2,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 잿더미 (Ashes)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/Ashes.asset

```json
{
  "deckTag": 8,
  "Cost": 3,
  "skillCooldown": 2,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 100,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "69373c572e0b43b3bf1857ef110be6f5",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "percent": 8,
          "checkCaster": 0
        }
      }
    ]
  }
}
```

### 세계를 태우는 불 (WorldFire)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/WorldFire.asset

```json
{
  "deckTag": 12,
  "Cost": 4,
  "skillCooldown": 3,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 60,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "6412ace9076f40af961df1b8bb27049c",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 11400000,
                "guid": "32a97d352d3627f40ab67f150845b2de",
                "type": 2
              },
              "onHitStacks": 3,
              "modifiers": [
                {
                  "rid": 102
                }
              ],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StackScaledDamageModifier",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.DamageModifiers",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "percent": 25,
          "checkCaster": 1
        }
      }
    ]
  }
}
```

### 갉아먹기 (Gnaw)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RatSwarm/Gnaw.asset

```json
{
  "deckTag": 4,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    },
    {
      "rid": 102
    },
    {
      "rid": 103
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 40,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "cb595de0e3a24c1b86d56c7d0694fa2a",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "IntervalEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "speed": 1,
          "interval": 0.12
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 40,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "cb595de0e3a24c1b86d56c7d0694fa2a",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 낚아채기 (Snatch)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WingedMonkey/Snatch.asset

```json
{
  "deckTag": 0,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 90,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 5366762785407360876,
                "guid": "3d4402a51c674d9fa5a9c08499acc42a",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

### 소원 하나 (OneWish)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LampJinn/OneWish.asset

```json
{
  "deckTag": 0,
  "Cost": 2,
  "skillCooldown": 0,
  "TargetType": 1,
  "beforeSoloEffects": [],
  "skillEffects": [
    {
      "rid": 101
    }
  ],
  "afterSoloEffects": [],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "DamageEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "hits": [
            {
              "fixedDamage": 0,
              "percent": 90,
              "delay": 0,
              "isDirection": 1,
              "vfx": {
                "fileID": 11400000,
                "guid": "ac44901a52344612887426834d8ea94f",
                "type": 3
              },
              "missVfx": {
                "fileID": 0
              },
              "freeNextUseOnMiss": 0,
              "onHitStatus": {
                "fileID": 0
              },
              "onHitStacks": 0,
              "modifiers": [],
              "lastModifiers": [],
              "attackPercentPerAlliedSummon": 0,
              "countedSummonType": {
                "fileID": 0
              },
              "requiredAllyForOnHitStatus": {
                "fileID": 0
              }
            }
          ],
          "suppressHitPassives": 0
        }
      }
    ]
  }
}
```

## PassiveDataSO

### 난로의 환영 (StoveVision)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/StoveVision.asset

```json
{
  "deckTag": 24,
  "Portrait": {
    "fileID": 21300000,
    "guid": "c4e2fc34e6dd405496271bc09ac9c384",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "amount": 1,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 붉은 리듬 (RedRhythm)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/RedRhythm.asset

```json
{
  "deckTag": 5,
  "Portrait": {
    "fileID": 21300000,
    "guid": "62d70f424a804228b13a88ad8ea4ea79",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    },
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 103
        },
        {
          "rid": 104
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 3,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 6,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 피리 소리 (PipeCall)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/PipeCall.asset

```json
{
  "deckTag": 36,
  "Portrait": {
    "fileID": 21300000,
    "guid": "3acda39b3cca4d68b0a57b6079f4df10",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 15,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    },
    {
      "Trigger": 15,
      "targetType": 0,
      "Effects": [
        {
          "rid": 103
        },
        {
          "rid": 104
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 3,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "2f7b1bad91434edf82d7ba510fc09146",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 11400000,
            "guid": "8a3cb9f05fe0f74bb557ba4c790b2051",
            "type": 3
          },
          "entranceDelay": 0.1,
          "entranceDuration": 0.44,
          "entranceHeight": -1.3
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 6,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "2f7b1bad91434edf82d7ba510fc09146",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 11400000,
            "guid": "8a3cb9f05fe0f74bb557ba4c790b2051",
            "type": 3
          },
          "entranceDelay": 0.1,
          "entranceDuration": 0.44,
          "entranceHeight": -1.3
        }
      }
    ]
  }
}
```

### 동상 (Frostbite)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/Frostbite.asset

```json
{
  "deckTag": 17,
  "Portrait": {
    "fileID": 21300000,
    "guid": "6904db2020d24d89a77ae1c68a5fd5ec",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "amount": 3,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 칼날의 고통 (BladePain)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/BladePain.asset

```json
{
  "deckTag": 3,
  "Portrait": {
    "fileID": 21300000,
    "guid": "cfb9e23f87654416b1234e254a004ea7",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 9,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 물거품이 되어 (SeaFoam)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/SeaFoam.asset

```json
{
  "deckTag": 0,
  "Portrait": {
    "fileID": 21300000,
    "guid": "50feadbdf03540b28e3ef6092e244130",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 13,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        },
        {
          "rid": 103
        },
        {
          "rid": 104
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireHealthPercent",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "percent": 50
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "RequireUseLimit",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "limit": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "CleanseDebuffsEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "maxCount": 0
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "b1f928a599a4e854c94e1d1d0279eb66",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 두 얼굴 (TwoFaces)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/TwoFaces.asset

```json
{
  "deckTag": 6,
  "Portrait": {
    "fileID": 21300000,
    "guid": "3dc934a712e944f2a47a2861181fb216",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 15,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 3,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 억눌린 본성 (RepressedNature)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/RepressedNature.asset

```json
{
  "deckTag": 2,
  "Portrait": {
    "fileID": 21300000,
    "guid": "140d9544a2ef4cc8918199dd933172aa",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 3,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 녹아내리는 밀랍 (MeltingWax)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/MeltingWax.asset

```json
{
  "deckTag": 10,
  "Portrait": {
    "fileID": 21300000,
    "guid": "40f020b8fb9d4fc69a5b947820ca2559",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "amount": 1,
          "checkCaster": 1,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 태양의 열기 (SunHeat)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/SunHeat.asset

```json
{
  "deckTag": 8,
  "Portrait": {
    "fileID": 21300000,
    "guid": "258333185fc84e3c871ac91926df5826",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "percent": 25,
          "minStacks": 1
        }
      }
    ]
  }
}
```

### 세 번의 명령 (ThreeCommands)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/ThreeCommands.asset

```json
{
  "deckTag": 32,
  "Portrait": {
    "fileID": 21300000,
    "guid": "9127d303a97f49d38d440bba8ab81194",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 0,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonUnitEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "unitData": {
            "fileID": 11400000,
            "guid": "c1615c6ee5954a9daf8c8b6dfa776f29",
            "type": 2
          },
          "maxActivePerCaster": 3,
          "player": {
            "fileID": 11400000,
            "guid": "8a3cb9f05fe0f74bb557ba4c790b2051",
            "type": 3
          },
          "entranceDelay": 0.1,
          "entranceDuration": 0.44,
          "entranceHeight": -1.3
        }
      }
    ]
  }
}
```

### 원숭이의 원한 (MonkeyGrudge)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/MonkeyGrudge.asset

```json
{
  "deckTag": 40,
  "Portrait": {
    "fileID": 21300000,
    "guid": "646db4a28f7a42969fafba05649520ec",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 14,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 집념 (Obsession)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/Obsession.asset

```json
{
  "deckTag": 1,
  "Portrait": {
    "fileID": 21300000,
    "guid": "8786349279ef400b84d8536eb5d7f1e1",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "percent": 40,
          "minStacks": 6
        }
      }
    ]
  }
}
```

### 작살잡이의 본능 (HarpoonerInstinct)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/HarpoonerInstinct.asset

```json
{
  "deckTag": 3,
  "Portrait": {
    "fileID": 21300000,
    "guid": "4db81572557f477da909efb0b9096912",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 6,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireInflictStatus",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          }
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 흰 고래를 향한 증오 (WhaleHatred)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/WhaleHatred.asset

```json
{
  "deckTag": 2,
  "Portrait": {
    "fileID": 21300000,
    "guid": "b3c970f5d77a42edad28e19a9fc3eba0",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 13,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        },
        {
          "rid": 103
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireHealthPercent",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "percent": 50
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "RequireUseLimit",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "limit": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 이야기의 절정 (Climax)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/Climax.asset

```json
{
  "deckTag": 4,
  "Portrait": {
    "fileID": 21300000,
    "guid": "fdd0aa1849c24ef7ab8dd7ccbc473acd",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 5,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "e03935cf14d2e5d4ea09d3db0e6f2d27",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 이야기꾼의 청중 (Audience)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/Audience.asset

```json
{
  "deckTag": 34,
  "Portrait": {
    "fileID": 21300000,
    "guid": "cb04b2a416fa409d87dc3d2f825380e4",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonCountScaling",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1
        }
      }
    ]
  }
}
```

### 배신자의 호수 (TraitorsLake)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/TraitorsLake.asset

```json
{
  "deckTag": 17,
  "Portrait": {
    "fileID": 21300000,
    "guid": "bc861bfec76c4b919c4eb366c5b2a169",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 6,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "amount": 1,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusPlusStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "isProportional": 0,
          "addCount": 1
        }
      }
    ]
  }
}
```

### 얼음 속의 왕 (KingInIce)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/KingInIce.asset

```json
{
  "deckTag": 17,
  "Portrait": {
    "fileID": 21300000,
    "guid": "93b312bf87c94605837350071c585f16",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "b342aaadb899c9e40897081c86ed10dc",
            "type": 2
          },
          "amount": 1,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 여섯 날개 (SixWings)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/SixWings.asset

```json
{
  "deckTag": 16,
  "Portrait": {
    "fileID": 21300000,
    "guid": "94c9dbb73de74ac6a6c57dfc12ac3b9f",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 2,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 타오르는 연격 (BlazingCombo)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/BlazingCombo.asset

```json
{
  "deckTag": 12,
  "Portrait": {
    "fileID": 21300000,
    "guid": "4b87d0fa7ca54d739195132042b557dc",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    },
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 103
        },
        {
          "rid": 104
        }
      ]
    },
    {
      "Trigger": 15,
      "targetType": 4,
      "Effects": [
        {
          "rid": 105
        },
        {
          "rid": 106
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 3,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 6,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      },
      {
        "rid": 105,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "dcd2a9010e7a4441bdd1f7d8acb10980",
            "type": 2
          },
          "amount": 9,
          "checkCaster": 1,
          "exactAmount": 1
        }
      },
      {
        "rid": 106,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 무스펠의 열기 (MuspelHeat)

경로 Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/MuspelHeat.asset

```json
{
  "deckTag": 8,
  "Portrait": {
    "fileID": 21300000,
    "guid": "4dbe51e713a84af8bfaf4bcf1df97df7",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 3,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierTakeDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "percent": -25
        }
      }
    ]
  }
}
```

## 시스템 변경

- 기존 StatusEffect에 직전 명중이 필요한 경우를 표시하는 옵션을 추가했다. 「성냥 한 개비」의 화상과 서리는 둘 다 명중 시 부여된다.
- 1막, 2막, 3막 일반 풀에 각각 4개를 이어 붙였다. 기존 항목의 순서와 보스 풀을 보존했다.
- 유닛 프로필은 WhiteRabbit 프리팹에서 스프라이트를 교체하고 기존 컴포넌트 fileID를 유지했다.

## 검증 결과

- Unity C# 응답 파일을 사용한 Assembly-CSharp 전체 컴파일 통과.
- 신규 데이터와 기획 표 대조 통과. GUID 참조 701건, 관리 참조 효과 152개, 소환 효과 6개, 일반 풀 11/12/11칸.
- 프로필과 아이콘의 실제 이미지, 스프라이트 GUID 및 외부 프리팹 컴포넌트 fileID를 검사했다.
- 격리된 Unity 6.3 배치 검증에서 신규 스프라이트 37개의 임포트·PPU·fileID와 「성냥 한 개비」의 강제 빗나감·명중 시 두 상태 부여를 확인했다.
- Unity 플레이 모드 재생 검증은 아래 체크리스트에 남겼다.

## 사운드와 도감

- 사운드 39/39개 연결. 나머지 0개 목록과 이유는 DeckExpansion2Audio.json 참조.
- 도감 MonsterDictionaryCatalog 15개, 도감 씬 4곳에 각각 스킬 39개·패시브 22개. 기존 순서와 항목 보존.

## 파일 위치

- 유닛 및 레벨 SO는 Assets/00_WorkFolder/PAP/00_GameModule/SO의 UnitData와 LevelUnitData 아래 DeckExpansion2 폴더에 있다.
- 스킬 및 패시브 SO의 전체 경로는 위 각 항목에 있다.
- 프로필·아이콘 및 프롬프트는 Docs/DeckExpansion2-ImagePrompts.json에 기록했다.
- 라이선스·소리·프리팹 경로는 Docs/DeckExpansion2Audio.json에 기록한다.

## 플레이 검증 체크리스트

- [ ] 새 런에서 1막 풀 11칸, 2막 12칸, 3막 11칸이 되고 신규 적이 선택지에 나온다.
- [ ] 각 신규 적을 가진 계열 조각을 2개 이상 뺏은 뒤, 다음 일반전 선택지에 그 계열 적이 1명 이상 나온다.
- [ ] 소환 스킬·패시브가 소환자별 3기를 넘지 않는다(피리 부는 사나이는 스킬+패시브 합쳐 3기).
- [ ] 붉은 리듬·피리 소리·두 얼굴·이야기의 절정·타오르는 연격이 지정한 연격 값에서 한 번씩만 발동한다.
- [ ] 칼날 위의 걸음의 자기 출혈이 다음 스킬 때 터지고, 칼날의 고통이 그때 일시 힘 2를 준다.
- [ ] 작살잡이의 본능이 작살 세례 3회 명중에서 일시 힘 3을 주고 무한 반복하지 않는다.
- [ ] 배신자의 호수가 출혈 있는 적에게만 서리를 1 더 붙이고, 서리 면역 중에는 붙지 않는다.
- [ ] 얼어붙은 호수가 서리 1~4인 적에게만 서리 2를 더한다.
- [ ] 무스펠의 열기가 화상 있는 공격자에게서 받는 피해만 25% 줄인다.
- [ ] 노드를 찍지 않은 플레이어가 각 막 신규 적을 이길 수 있다.
- [ ] 도감에서 신규 적 15종, 스킬 39개, 패시브 22개가 보인다.

## 생성·수정 파일 전체 경로

신규 Unity 에셋과 신규 폴더의 짝이 되는 .meta도 함께 만들었다.

- `Assets/00_WorkFolder/KJS/03.Scenes/Dictionary Scene.unity`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/AreYouWarm.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Ashes.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/BloodyWake.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/BurnTheScarecrow.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/CaneFlurry.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/DeepSeaChill.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/EndlessDance.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/FadingLight.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Fall.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/FeatherVolley.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/FlameSword.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/FrozenLake.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Gnaw.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/GoldenCap.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/HarpoonThrow.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/HarpoonVolley.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/HydeGrin.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/IceStaff.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/KnifeSteps.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/LivelyAir.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Matchstick.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/MuspelFlame.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/OneWish.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/QuarterdeckOath.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/RatcatcherTune.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/RubTheLamp.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/SeaWitchDagger.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/SixWingWind.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Snatch.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Step.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/StoryFragment.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/ThousandAndOneNights.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/ThreeMouths.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/TowardTheSun.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/TraitorsEnd.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/Transformation.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/UntilTomorrowNight.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/WitchCurse.wav`
- `Assets/00_WorkFolder/KJS/05.Sounds/HitClips/DeckExpansion2/WorldFire.wav`
- `Assets/00_WorkFolder/PAP/00_GameModule/Level Unit list.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Ahab.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Dis.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Icarus.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/JekyllHyde.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/LittleMermaid.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/MatchGirl.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Morozko.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/PiedPiper.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/RedShoes.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Scheherazade.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/Surtr.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/WickedWitch.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/HarpoonerInstinct.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/Obsession.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/WhaleHatred.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/KingInIce.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/SixWings.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/TraitorsLake.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/MeltingWax.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/SunHeat.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/RepressedNature.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/TwoFaces.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/BladePain.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/SeaFoam.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/StoveVision.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/Frostbite.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/PipeCall.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/RedRhythm.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/Audience.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/Climax.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/BlazingCombo.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/MuspelHeat.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/MonkeyGrudge.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/ThreeCommands.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/BloodyWake.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/HarpoonThrow.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/HarpoonVolley.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Ahab/QuarterdeckOath.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/FrozenLake.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/SixWingWind.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/ThreeMouths.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Dis/TraitorsEnd.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/Fall.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/FeatherVolley.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Icarus/TowardTheSun.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/CaneFlurry.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/HydeGrin.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/JekyllHyde/Transformation.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LampJinn/OneWish.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/DeepSeaChill.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/KnifeSteps.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/LittleMermaid/SeaWitchDagger.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/MatchGirl/FadingLight.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/MatchGirl/Matchstick.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Morozko/AreYouWarm.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Morozko/IceStaff.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/PiedPiper/LivelyAir.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/PiedPiper/RatcatcherTune.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RatSwarm/Gnaw.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RedShoes/EndlessDance.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/RedShoes/Step.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/RubTheLamp.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/StoryFragment.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/ThousandAndOneNights.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/UntilTomorrowNight.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/Ashes.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/FlameSword.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/MuspelFlame.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Surtr/WorldFire.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/BurnTheScarecrow.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/GoldenCap.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/WitchCurse.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WingedMonkey/Snatch.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Ahab.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Dis.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Icarus.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/JekyllHyde.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/LampJinn.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/LittleMermaid.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/MatchGirl.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Morozko.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/PiedPiper.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/RatSwarm.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/RedShoes.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Scheherazade.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Surtr.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/WickedWitch.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/WingedMonkey.asset`
- `Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity`
- `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene.unity`
- `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene2.unity`
- `Assets/00_WorkFolder/PAP/02_Scripts/Commands/SkillCommand.cs`
- `Assets/00_WorkFolder/PAP/02_Scripts/Skill/SkillEffects/Effects/StatusEffect.cs`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Audience.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BladePain.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BlazingCombo.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Climax.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Frostbite.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/HarpoonerInstinct.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/KingInIce.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/MeltingWax.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/MonkeyGrudge.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/MuspelHeat.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Obsession.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/PipeCall.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/RedRhythm.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/RepressedNature.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/SeaFoam.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/SixWings.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/StoveVision.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/SunHeat.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/ThreeCommands.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/TraitorsLake.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/TwoFaces.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/WhaleHatred.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Ahab.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Dis.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Icarus.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/JekyllHyde.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/LampJinn.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/LittleMermaid.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/MatchGirl.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Morozko.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/PiedPiper.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/RatSwarm.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/RedShoes.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Scheherazade.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/Surtr.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/WickedWitch.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Profile/DeckExpansion2/WingedMonkey.png`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Ahab/BloodyWakeImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Ahab/HarpoonThrowImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Ahab/HarpoonVolleyImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Ahab/QuarterdeckOathImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Dis/FrozenLakeImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Dis/SixWingWindImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Dis/ThreeMouthsImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Dis/TraitorsEndImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Icarus/FallImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Icarus/FeatherVolleyImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Icarus/TowardTheSunImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/JekyllHyde/CaneFlurryImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/JekyllHyde/HydeGrinImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/JekyllHyde/TransformationImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/LampJinn/OneWishImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/LittleMermaid/DeepSeaChillImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/LittleMermaid/KnifeStepsImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/LittleMermaid/SeaWitchDaggerImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/MatchGirl/FadingLightImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/MatchGirl/MatchstickImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Morozko/AreYouWarmImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Morozko/IceStaffImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/PiedPiper/LivelyAirImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/PiedPiper/RatcatcherTuneImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/RatSwarm/GnawImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/RedShoes/EndlessDanceImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/RedShoes/StepImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Scheherazade/RubTheLampImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Scheherazade/StoryFragmentImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Scheherazade/ThousandAndOneNightsImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Scheherazade/UntilTomorrowNightImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Surtr/AshesImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Surtr/FlameSwordImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Surtr/MuspelFlameImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/Surtr/WorldFireImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/WickedWitch/BurnTheScarecrowImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/WickedWitch/GoldenCapImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/WickedWitch/WitchCurseImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/HitEffects/WingedMonkey/SnatchImpact.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Ahab.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Dis.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Icarus.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/JekyllHyde.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/LampJinn.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/LittleMermaid.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/MatchGirl.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Morozko.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/PiedPiper.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/RatSwarm.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/RedShoes.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Scheherazade.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/Surtr.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/WickedWitch.prefab`
- `Assets/00_WorkFolder/PAP/04_Prefabs/Profiles/DeckExpansion2/WingedMonkey.prefab`
- `Assets/Resources/MonsterDictionaryCatalog.asset`
- `Docs/AudioIntegration.md`
- `Docs/DeckExpansion2-ImagePrompts.json`
- `Docs/DeckExpansion2.md`
- `Docs/DeckExpansion2Audio.json`

## 패시브 상향 (2026-12-04)

적 AI가 첫 턴에 스킬 2~3개밖에 못 써서 연격 문턱 3·5·9 패시브가 거의 발동하지 않았다. 그래서 아래 11개 PassiveDataSO의 수치와 설명을 고쳤다. 기획서 `Docs/DeckExpansion2_Spec.md`도 같이 고쳤다.

| 패시브 | 이전 | 이후 |
|---|---|---|
| 붉은 리듬 (`RedShoes/RedRhythm`) | 연격 3, 6 → 모든 적 출혈 1 | 연격 2, 4, 6 → 모든 적 출혈 2 (트리거 3개, rid 105·106 추가) |
| 피리 소리 (`PiedPiper/PipeCall`) | 연격 3, 6 → 쥐 떼 소환 | 연격 2, 4 → 쥐 떼 소환 |
| 동상 (`Morozko/Frostbite`) | 서리 3 이상 적 명중 → 출혈 1 | 서리 있는 적 명중 → 출혈 2 |
| 두 얼굴 (`JekyllHyde/TwoFaces`) | 연격 3 → 힘 1 | 연격 2, 4 → 힘 1 (트리거 2개, rid 103·104 추가) |
| 억눌린 본성 (`JekyllHyde/RepressedNature`) | 피격 시 일시 힘 1 | 피격 시 일시 힘 2 |
| 태양의 열기 (`Icarus/SunHeat`) | 화상 대상 피해 +25% | +40% |
| 집념 (`Ahab/Obsession`) | 출혈 6 이상 대상 피해 +40% | +50% |
| 이야기의 절정 (`Scheherazade/Climax`) | 연격 5 → 모든 적 표적 | 연격 3 → 모든 적 표적 |
| 얼음 속의 왕 (`Dis/KingInIce`) | 행동 불가 대상 명중 → 출혈 3 | 서리 5 이상 대상 명중 → 출혈 2 (조건 상태를 서리로 교체) |
| 타오르는 연격 (`Surtr/BlazingCombo`) | 연격 3, 6, 9 → 모든 적 화상 2 | 연격 2, 4, 6 → 모든 적 화상 2 |
| 무스펠의 열기 (`Surtr/MuspelHeat`) | 화상 있는 적에게 받는 피해 -25% | -35% |

## 2차 보강 (2026-12-05)

### 소환 상한

신규 소환 효과 6곳에서 소환자당 같은 종류의 살아 있는 소환물 상한을 3기에서 2기로 낮췄다.

| 에셋 | 효과 수 | 상한 | 설명문 |
|---|---|---|---|
| `SkillData/PiedPiper/RatcatcherTune.asset` | 1 | 3 → 2 | `(최대 3기)` → `(최대 2기)` |
| `SkillData/WickedWitch/GoldenCap.asset` | 1 | 3 → 2 | `(최대 3기)` → `(최대 2기)` |
| `SkillData/Scheherazade/RubTheLamp.asset` | 1 | 3 → 2 | `(최대 3기)` → `(최대 2기)` |
| `PassiveData/PiedPiper/PipeCall.asset` | 2 | 3 → 2 | `(최대 3기)` → `(최대 2기)` |
| `PassiveData/WickedWitch/ThreeCommands.asset` | 1 | 3 → 2 | 기존 설명 유지 |

### 신규 패시브 명세 대조

기획서 13-2와 저장한 에셋을 트리거 번호, 대상, 효과 순서와 필드, 덱 태그, 설명문 및 플레이버까지 대조했다. 아래 표는 확인된 값이다. 상태 링크와 줄바꿈을 포함한 실제 문자열은 각 JSON에 기록했다.

| 유닛 | 패시브 | Trigger | 대상 | deckTag | 효과 순서 및 필드 | 표시 설명 |
|---|---|---|---|---|---|---|
| 성냥팔이 소녀 | 불씨 하나 | 4 | 1 | 24 | `RequireStatusEffect{targetEffect=서리, amount=1, checkCaster=0, exactAmount=0}` → `StatusEffect{targetStatus=화상, addCount=1, targetType=1}` | [서리]가 있는 적을 명중 시 [화상] 1 부여 |
| 성냥팔이 소녀 | 할머니의 품 | 13 | 0 | 0 | `RequireHealthPercent{percent=50}` → `RequireUseLimit{limit=1}` → `HealEffect{amount=15}` | [체력 50% 이하가 되면 전투 중 한 번] 체력 15 회복 |
| 빨간 구두 | 핏빛 무대 | 4 | 1 | 1 | `RequireStatusModifierDamage{targetEffect=출혈, percent=25, minStacks=1}` | [출혈]이 있는 적을 명중 시 피해량 + 25% |
| 빨간 구두 | 칼날 굽 | 3 | 1 | 1 | `StatusEffect{targetStatus=출혈, addCount=1, targetType=1}` | 피격 시 공격자에게 [출혈] 1 부여 |
| 피리 부는 사나이 | 역병 | 16 | 1 | 32 | `SummonHitApplyStatus{targetStatus=일시 약화, addCount=1}` | 아군 소환물이 명중하면 대상에게 [일시 약화] 1 부여 |
| 피리 부는 사나이 | 행진 | 1 | 0 | 36 | `SummonCountScaling{targetStatus=신속, addCount=1}` | [턴 시작 시] 아군 소환물 1기당 [신속] 1 얻음 |
| 모로즈코 | 얼음 수염 | 3 | 0 | 16 | `RequireStatusModifierTakeDamage{targetEffect=서리, percent=-25}` | [서리]가 있는 적에게 받는 피해량 - 25% |
| 모로즈코 | 겨울 숲 | 0 | 4 | 16 | `StatusEffect{targetStatus=서리, addCount=2, targetType=1}` | [전투 시작 시] 모든 적에게 [서리] 2 부여 |
| 인어공주 | 바다 마녀의 거래 | 0 | 0 | 3 | `StatusEffect{targetStatus=힘, addCount=2, targetType=1}` → `StatusEffect{targetStatus=출혈, addCount=2, targetType=1}` | [전투 시작 시] [힘] 2와 [출혈] 2 얻음 |
| 지킬과 하이드 | 완전한 변신 | 13 | 0 | 2 | `RequireHealthPercent{percent=50}` → `RequireUseLimit{limit=1}` → `StatusEffect{targetStatus=힘, addCount=2, targetType=1}` → `StatusEffect{targetStatus=신속, addCount=2, targetType=1}` | [체력 50% 이하가 되면 전투 중 한 번] [힘] 2, [신속] 2 얻음 |
| 이카로스 | 높이, 더 높이 | 1 | 0 | 10 | `StatusEffect{targetStatus=화상, addCount=1, targetType=1}` → `StatusEffect{targetStatus=일시 힘, addCount=1, targetType=1}` | [턴 시작 시] 자신에게 [화상] 1, [일시 힘] 1 얻음 |
| 서쪽 마녀 | 불붙은 발톱 | 16 | 1 | 40 | `SummonHitApplyStatus{targetStatus=화상, addCount=1}` | 아군 소환물이 명중하면 대상에게 [화상] 1 부여 |
| 에이해브 선장 | 고래 뼈 의족 | 1 | 0 | 2 | `RequireUseLimit{limit=3}` → `StatusEffect{targetStatus=보호, addCount=1, targetType=1}` | [턴 시작 시] [보호] 1 얻음 (전투 중 3회) |
| 셰에라자드 | 하룻밤 더 | 2 | 0 | 0 | `HealEffect{amount=8}` | [턴 종료 시] 체력 8 회복 |
| 셰에라자드 | 다음 장 | 1 | 0 | 4 | `StatusEffect{targetStatus=신속, addCount=1, targetType=1}` | [턴 시작 시] [신속] 1 얻음 |
| 디스 | 코키토스의 얼음 | 3 | 0 | 16 | `RequireStatusModifierTakeDamage{targetEffect=서리, percent=-30}` | [서리]가 있는 적에게 받는 피해량 - 30% |
| 수르트 | 불의 거인 | 0 | 4 | 8 | `StatusEffect{targetStatus=화상, addCount=3, targetType=1}` | [전투 시작 시] 모든 적에게 [화상] 3 부여 |
| 수르트 | 라그나로크 | 17 | 4 | 8 | `StatusEffect{targetStatus=화상, addCount=5, targetType=1}` | [사망 시] 모든 적에게 [화상] 5 부여 |

### 신규 PassiveDataSO 트리거 JSON

#### 불씨 하나 (OneSpark)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/OneSpark.asset`

```json
{
  "deckTag": 24,
  "PassiveName": "불씨 하나",
  "Description": "<link=\"frost\"><color=#AEC9F5>[서리]</color></link>가 있는 적을 명중 시 <link=\"burn\"><color=#F82>[화상]</color></link> 1 부여\n\n<size=20><color=#AAAAAA>언 손끝에 성냥을 대자 작은 불씨가 옮겨 붙었다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "74fb177f386e4aa4a0f4b7d36c9cbc6a",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "amount": 1,
          "checkCaster": 0,
          "exactAmount": 0
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 할머니의 품 (GrandmasEmbrace)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/GrandmasEmbrace.asset`

```json
{
  "deckTag": 0,
  "PassiveName": "할머니의 품",
  "Description": "[체력 50% 이하가 되면 전투 중 한 번] 체력 15 회복\n\n<size=20><color=#AAAAAA>마지막 성냥불 속에서 할머니가 두 팔을 벌렸다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "aafdc00cc6f5405f879a864ac7147bac",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 13,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        },
        {
          "rid": 103
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireHealthPercent",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "percent": 50
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "RequireUseLimit",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "limit": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "HealEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "amount": 15
        }
      }
    ]
  }
}
```

#### 핏빛 무대 (BloodStage)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BloodStage.asset`

```json
{
  "deckTag": 1,
  "PassiveName": "핏빛 무대",
  "Description": "<link=\"bleeding\"><color=#A00>[출혈]</color></link>이 있는 적을 명중 시 피해량 + 25%\n\n<size=20><color=#AAAAAA>구두가 지나간 자리마다 붉은 발자국이 찍혔다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "b8ebe37f74114992b0c6e19523853dcb",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 4,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "percent": 25,
          "minStacks": 1
        }
      }
    ]
  }
}
```

#### 칼날 굽 (BladedHeels)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BladedHeels.asset`

```json
{
  "deckTag": 1,
  "PassiveName": "칼날 굽",
  "Description": "피격 시 공격자에게 <link=\"bleeding\"><color=#A00>[출혈]</color></link> 1 부여\n\n<size=20><color=#AAAAAA>가까이 다가온 자는 뾰족한 굽에 발등을 찍혔다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "ba9b11742e114796b499d480502323aa",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 3,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 역병 (Plague)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/Plague.asset`

```json
{
  "deckTag": 32,
  "PassiveName": "역병",
  "Description": "아군 소환물이 명중하면 대상에게 <link=\"oneweakness\"><color=#C9F>[일시 약화]</color></link> 1 부여\n\n<size=20><color=#AAAAAA>쥐 떼가 지나간 마을에는 병이 돌았다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "70c95b788a7d4f1f80f82f0dfc7185e1",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 16,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonHitApplyStatus",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "181404068e3c4c743a51aef693d2980d",
            "type": 2
          },
          "addCount": 1
        }
      }
    ]
  }
}
```

#### 행진 (March)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/March.asset`

```json
{
  "deckTag": 36,
  "PassiveName": "행진",
  "Description": "[턴 시작 시] 아군 소환물 1기당 <link=\"swift\"><color=#FF8>[신속]</color></link> 1 얻음\n\n<size=20><color=#AAAAAA>쥐들은 피리 장단에 맞춰 발을 맞췄다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "0d36b4200be64ddf83f0ebd13ff4380b",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonCountScaling",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 1
        }
      }
    ]
  }
}
```

#### 얼음 수염 (IcicleBeard)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/IcicleBeard.asset`

```json
{
  "deckTag": 16,
  "PassiveName": "얼음 수염",
  "Description": "<link=\"frost\"><color=#AEC9F5>[서리]</color></link>가 있는 적에게 받는 피해량 - 25%\n\n<size=20><color=#AAAAAA>고드름 수염에 닿은 주먹은 그대로 얼어붙었다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "3f1a1f8c437a4fe4a326390e30916cb8",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 3,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierTakeDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "percent": -25
        }
      }
    ]
  }
}
```

#### 겨울 숲 (WinterForest)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/WinterForest.asset`

```json
{
  "deckTag": 16,
  "PassiveName": "겨울 숲",
  "Description": "[전투 시작 시] 모든 적에게 <link=\"frost\"><color=#AEC9F5>[서리]</color></link> 2 부여\n\n<size=20><color=#AAAAAA>숲에 들어선 순간, 입김마저 하얗게 얼었다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "6996bc67a3fd4c96a19e3259bb4b2495",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 0,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 바다 마녀의 거래 (SeaWitchBargain)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/SeaWitchBargain.asset`

```json
{
  "deckTag": 3,
  "PassiveName": "바다 마녀의 거래",
  "Description": "[전투 시작 시] <link=\"strength\"><color=#F99>[힘]</color></link> 2와 <link=\"bleeding\"><color=#A00>[출혈]</color></link> 2 얻음\n\n<size=20><color=#AAAAAA>목소리를 내어 주고 다리를 얻었다. 걸음마다 칼날이 박혔다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "cc94eb06bea042b0a1b6547373e0c089",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 0,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "ee8d9db9b65ea714ca78db08064723f0",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 완전한 변신 (FullTransformation)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/FullTransformation.asset`

```json
{
  "deckTag": 2,
  "PassiveName": "완전한 변신",
  "Description": "[체력 50% 이하가 되면 전투 중 한 번] <link=\"strength\"><color=#F99>[힘]</color></link> 2, <link=\"swift\"><color=#FF8>[신속]</color></link> 2 얻음\n\n<size=20><color=#AAAAAA>그날 이후 지킬은 다시 돌아오지 못했다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "db21ebb3a8404329baf81654f434aaf5",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 13,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        },
        {
          "rid": 103
        },
        {
          "rid": 104
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireHealthPercent",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "percent": 50
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "RequireUseLimit",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "limit": 1
        }
      },
      {
        "rid": 103,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "aadd84dda38ceed4ea67f821172596b7",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      },
      {
        "rid": 104,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 2,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 높이, 더 높이 (HigherAndHigher)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/HigherAndHigher.asset`

```json
{
  "deckTag": 10,
  "PassiveName": "높이, 더 높이",
  "Description": "[턴 시작 시] 자신에게 <link=\"burn\"><color=#F82>[화상]</color></link> 1, <link=\"onestrength\"><color=#F99>[일시 힘]</color></link> 1 얻음\n\n<size=20><color=#AAAAAA>아버지의 목소리는 바람 소리에 묻혀 들리지 않았다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "8e90feadceb84a88b3ebd32c1d1d7aaf",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "c706fd993863e6e4cbd04c27ce57cb87",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 불붙은 발톱 (BurningClaws)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/BurningClaws.asset`

```json
{
  "deckTag": 40,
  "PassiveName": "불붙은 발톱",
  "Description": "아군 소환물이 명중하면 대상에게 <link=\"burn\"><color=#F82>[화상]</color></link> 1 부여\n\n<size=20><color=#AAAAAA>원숭이들의 발톱에는 마녀의 불씨가 묻어 있었다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "ee65e7547ee34ca89563257f11ab6086",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 16,
      "targetType": 1,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "SummonHitApplyStatus",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 1
        }
      }
    ]
  }
}
```

#### 고래 뼈 의족 (WhalebonePeg)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/WhalebonePeg.asset`

```json
{
  "deckTag": 2,
  "PassiveName": "고래 뼈 의족",
  "Description": "[턴 시작 시] <link=\"patience\"><color=#99F>[보호]</color></link> 1 얻음 (전투 중 3회)\n\n<size=20><color=#AAAAAA>고래가 앗아 간 다리 대신, 그는 고래의 뼈로 섰다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "c7f79d42de5542d19a74e5ae9953926e",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        },
        {
          "rid": 102
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireUseLimit",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "limit": 3
        }
      },
      {
        "rid": 102,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "b1f928a599a4e854c94e1d1d0279eb66",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 하룻밤 더 (OneMoreNight)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/OneMoreNight.asset`

```json
{
  "deckTag": 0,
  "PassiveName": "하룻밤 더",
  "Description": "[턴 종료 시] 체력 8 회복\n\n<size=20><color=#AAAAAA>이야기가 끝나지 않는 한, 그녀에게는 내일이 있었다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "496653c43f6a4433b56ea4ea680aa512",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 2,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "HealEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "amount": 8
        }
      }
    ]
  }
}
```

#### 다음 장 (NextChapter)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/NextChapter.asset`

```json
{
  "deckTag": 4,
  "PassiveName": "다음 장",
  "Description": "[턴 시작 시] <link=\"swift\"><color=#FF8>[신속]</color></link> 1 얻음\n\n<size=20><color=#AAAAAA>\"그런데 그 다음에 무슨 일이 있었는지 아시나요?\"</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "172e875e5a5a408c80ee231dcb4a2512",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 1,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "eb0e618a365a12a4e88314c4c44855b8",
            "type": 2
          },
          "addCount": 1,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 코키토스의 얼음 (CocytusIce)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/CocytusIce.asset`

```json
{
  "deckTag": 16,
  "PassiveName": "코키토스의 얼음",
  "Description": "<link=\"frost\"><color=#AEC9F5>[서리]</color></link>가 있는 적에게 받는 피해량 - 30%\n\n<size=20><color=#AAAAAA>호수의 얼음은 그 무엇도 지옥의 밑바닥에 닿지 못하게 했다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "40daea84410941b7a21abac6f93095c2",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 3,
      "targetType": 0,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "RequireStatusModifierTakeDamage",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Passive.PassiveOnlyEffect",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetEffect": {
            "fileID": 11400000,
            "guid": "858f837f3cb645bbbe1e0dd7268a6fbe",
            "type": 2
          },
          "percent": -30
        }
      }
    ]
  }
}
```

#### 불의 거인 (FireGiant)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/FireGiant.asset`

```json
{
  "deckTag": 8,
  "PassiveName": "불의 거인",
  "Description": "[전투 시작 시] 모든 적에게 <link=\"burn\"><color=#F82>[화상]</color></link> 3 부여\n\n<size=20><color=#AAAAAA>그가 일어서자 하늘 끝까지 불티가 날렸다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "11ca6a2e102e452296b2c3b77ca9eb73",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 0,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 3,
          "targetType": 1
        }
      }
    ]
  }
}
```

#### 라그나로크 (Ragnarok)

경로 `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/Ragnarok.asset`

```json
{
  "deckTag": 8,
  "PassiveName": "라그나로크",
  "Description": "[사망 시] 모든 적에게 <link=\"burn\"><color=#F82>[화상]</color></link> 5 부여\n\n<size=20><color=#AAAAAA>거인이 쓰러진 뒤에도 세계는 계속 불탔다.</color></size>",
  "Portrait": {
    "fileID": 21300000,
    "guid": "0b71dab1b5984359b8990c6d62e15830",
    "type": 3
  },
  "dataTrigger": [
    {
      "Trigger": 17,
      "targetType": 4,
      "Effects": [
        {
          "rid": 101
        }
      ]
    }
  ],
  "references": {
    "version": 2,
    "RefIds": [
      {
        "rid": 101,
        "type": {
          "class": "StatusEffect",
          "ns": "_00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects",
          "asm": "Assembly-CSharp"
        },
        "data": {
          "targetStatus": {
            "fileID": 11400000,
            "guid": "32a97d352d3627f40ab67f150845b2de",
            "type": 2
          },
          "addCount": 5,
          "targetType": 1
        }
      }
    ]
  }
}
```

### 유닛별 최종 패시브 순서

| 유닛 | `passiveDatas` 순서 |
|---|---|
| 성냥팔이 소녀 | 난로의 환영 → 불씨 하나 → 할머니의 품 → 체력 I |
| 빨간 구두 | 붉은 리듬 → 핏빛 무대 → 칼날 굽 → 순환 I |
| 피리 부는 사나이 | 피리 소리 → 역병 → 행진 → 체력 I |
| 모로즈코 | 동상 → 얼음 수염 → 겨울 숲 → 체력 I |
| 인어공주 | 칼날의 고통 → 물거품이 되어 → 바다 마녀의 거래 → 체력 II |
| 지킬과 하이드 | 두 얼굴 → 억눌린 본성 → 완전한 변신 → 강력함 I → 체력 I |
| 이카로스 | 높이, 더 높이 → 녹아내리는 밀랍 → 태양의 열기 → 체력 II |
| 서쪽 마녀 | 세 번의 명령 → 원숭이의 원한 → 불붙은 발톱 → 체력 I |
| 에이해브 선장 | 집념 → 작살잡이의 본능 → 흰 고래를 향한 증오 → 고래 뼈 의족 → 강력함 II → 체력 III |
| 셰에라자드 | 이야기의 절정 → 이야기꾼의 청중 → 하룻밤 더 → 다음 장 → 순환 III → 체력 III → 강력함 I |
| 디스 | 배신자의 호수 → 얼음 속의 왕 → 여섯 날개 → 코키토스의 얼음 → 체력 III → 강력함 II |
| 수르트 | 타오르는 연격 → 무스펠의 열기 → 불의 거인 → 라그나로크 → 체력 III → 순환 II → 강력함 I |

### 정적 검증 및 도감

- 새 패시브 18개에서 효과 클래스·네임스페이스, 상태·스크립트·초상화 GUID, rid 참조 및 .meta를 확인했다. 새 패시브 이름은 각각 프로젝트 전체에서 한 번만 발견됐다.
- 유닛 12종의 passiveDatas 외 데이터가 작업 전과 같은지 바이트 단위로 비교했다. 기존 패시브 참조 및 상대 순서도 확인했다.
- 소환 효과 6곳 모두 상한 2를 확인했다. 피리 소리는 상한 2곳과 상한 설명만 바꿨고, 그 외 기존 상향 패시브 10개는 작업 전 내용과 일치했다.
- 기획서, C#, 몬스터 카탈로그의 작업 전 파일과 현재 파일이 일치했다. 변경된 씬에는 패시브 도감 리스트 항목만 추가했다.
- 신규 아이콘 18장은 동일한 가져오기 설정의 Sprite Single이다. 기획서의 상징을 살리고 검은 배경에 각 패시브의 소재와 색, 구도를 다르게 그렸다. 배경을 가르는 직선 장식은 사용하지 않았다. 영문 이미지 생성 프롬프트와 해시는 이미지 매니페스트에 추가했다.

| 씬 | 기존 항목 | 신규 등록 | 등록 후 |
|---|---|---|---|
| `Assets/00_WorkFolder/KJS/03.Scenes/Dictionary Scene.unity` | 143 | 18 | 161 |
| `Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity` | 143 | 18 | 161 |
| `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene.unity` | 143 | 18 | 161 |
| `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene2.unity` | 143 | 18 | 161 |

4개 씬의 기존 도감 항목은 앞부분 순서까지 그대로이며, 마지막 18개가 기획서 13-2 순서와 일치하고 각 신규 GUID는 파일마다 정확히 한 번씩 나온다.

### 플레이 확인 체크리스트

- [ ] 할머니의 품과 완전한 변신이 생존 상태에서 체력 50% 이하가 됐을 때 전투당 한 번만 발동하는지 확인한다.
- [ ] 수르트 사망 직후 라그나로크가 모든 적에게 화상 5를 부여하는지 확인한다.
- [ ] 행진이 생존한 아군 소환물 수에 맞춰 신속을 얻는지 확인한다.
- [ ] 높이, 더 높이가 첫 턴에 먼저 실행돼 같은 턴에 녹아내리는 밀랍을 발동시키는지 확인한다.
- [ ] 필드 공간이 충분한 상태에서 신규 소환이 소환자당 두 번째까지 가능하고 세 번째는 막히는지 확인한다.

플레이 모드의 발동 장면은 이 구현에서 직접 확인하지 않았다.

### 생성·수정 파일 전체 경로

#### 신규 패시브 및 아이콘

- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/OneSpark.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/OneSpark.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/OneSpark.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/OneSpark.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/GrandmasEmbrace.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/MatchGirl/GrandmasEmbrace.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/GrandmasEmbrace.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/GrandmasEmbrace.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BloodStage.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BloodStage.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BloodStage.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BloodStage.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BladedHeels.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/RedShoes/BladedHeels.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BladedHeels.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BladedHeels.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/Plague.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/Plague.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Plague.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Plague.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/March.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/March.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/March.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/March.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/IcicleBeard.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/IcicleBeard.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/IcicleBeard.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/IcicleBeard.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/WinterForest.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Morozko/WinterForest.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/WinterForest.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/WinterForest.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/SeaWitchBargain.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/LittleMermaid/SeaWitchBargain.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/SeaWitchBargain.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/SeaWitchBargain.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/FullTransformation.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/JekyllHyde/FullTransformation.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/FullTransformation.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/FullTransformation.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/HigherAndHigher.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Icarus/HigherAndHigher.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/HigherAndHigher.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/HigherAndHigher.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/BurningClaws.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/BurningClaws.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BurningClaws.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/BurningClaws.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/WhalebonePeg.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Ahab/WhalebonePeg.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/WhalebonePeg.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/WhalebonePeg.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/OneMoreNight.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/OneMoreNight.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/OneMoreNight.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/OneMoreNight.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/NextChapter.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Scheherazade/NextChapter.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/NextChapter.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/NextChapter.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/CocytusIce.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Dis/CocytusIce.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/CocytusIce.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/CocytusIce.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/FireGiant.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/FireGiant.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/FireGiant.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/FireGiant.png.meta`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/Ragnarok.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/Surtr/Ragnarok.asset.meta`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Ragnarok.png`
- `Assets/00_WorkFolder/PAP/03_Sprites/Passives/DeckExpansion2/Ragnarok.png.meta`

#### 기존 파일 수정

- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/PiedPiper/RatcatcherTune.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/WickedWitch/GoldenCap.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/SkillData/Scheherazade/RubTheLamp.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/PiedPiper/PipeCall.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/PassiveData/WickedWitch/ThreeCommands.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/MatchGirl.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/RedShoes.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/PiedPiper.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Morozko.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/LittleMermaid.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/JekyllHyde.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Icarus.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/WickedWitch.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Ahab.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Scheherazade.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Dis.asset`
- `Assets/00_WorkFolder/PAP/00_GameModule/SO/UnitData/DeckExpansion2/Surtr.asset`
- `Docs/DeckExpansion2-ImagePrompts.json`
- `Assets/00_WorkFolder/KJS/03.Scenes/Dictionary Scene.unity`
- `Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity`
- `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene.unity`
- `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene2.unity`
- `Docs/DeckExpansion2.md`
