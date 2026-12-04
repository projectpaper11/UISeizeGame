# ChatGPT 전달용 프롬프트 — 몬스터 확장 2차 구현

> **보내는 법:** 아래 "프롬프트 본문" 전체를 ChatGPT(저장소 접근이 되는 Codex 등)에 붙여 넣고, `Docs/DeckExpansion2_Spec.md`를 함께 첨부한다.
> 저장소에 직접 접근하지 못하는 환경이면 `Docs/DeckExpansion.md`와 3장 "참고용 기존 SO"의 템플릿 에셋 파일도 첨부한다.

---

## 프롬프트 본문

너는 Unity 6.3 턴제 카드 배틀러 **UISeizeGame**(저장소 루트 `C:\Develop\UnityProject\UISeizeGame`)의 콘텐츠 구현 담당이다. 첨부한 **`Docs/DeckExpansion2_Spec.md`(이하 기획서)를 그대로 구현**해라. 신규 적 12종과 소환물 3종이다. 수치, 문구, 효과 구성, deckTag는 기획서 값을 바꾸지 않는다. 기획서에 없는 판단이 필요하면 지어내지 말고 나에게 물어라.

작업은 아래 1~8단계 순서로 한다. **7단계는 사운드, 8단계(마지막)는 도감(Dictionary) 등록**이다. 보고와 문서는 전부 한국어로 쓴다.

### 0. 반드시 지킬 규칙

**프로젝트 규칙**
- UI 오브젝트를 코드로 생성하지 않는다. 필요하면 프리팹이나 씬에 직접 만들고 `[SerializeField]`로 참조한다.
- 시스템·MonoBehaviour 코드의 튜닝 값(수치, 색, 시간)은 `const`로 둔다. `[SerializeField]`는 오브젝트 참조에만 쓴다.
  - 예외: 스킬·패시브 효과 클래스의 수치 필드(`addCount`, `percent` 등)는 기존 패턴대로 public 직렬화 필드이고 에셋에서 값을 넣는다.
- 새 효과 클래스를 만들게 되더라도 `MMF_Player`나 vfx 필드를 넣지 않는다. 연출은 기존 `FeedbackTargetEffect` 같은 별도 효과나 HitData의 기존 `vfx` 칸으로 붙인다.
- DOTween을 쓰는 코드를 쓰게 되면 반환 Tween을 `.ToUniTask().Forget()`으로 넘기거나 `await`한다. 버려 두지 않는다.
- 기존 코드는 최소한만 고친다. 이 기획은 **신규 C# 효과 없이 기존 효과 클래스만으로 구성**했다. 새 클래스가 꼭 필요해 보이면 만들기 전에 이유를 나에게 먼저 말한다.
- 커밋하지 않는다. 사용자가 직접 커밋한다.

**Unity 에셋 규칙**
- 에디터에 열려 있는 씬은 밖에서 YAML을 고쳐도 반영되지 않고, 에디터가 저장하면 덮어쓴다. 씬을 고치기 전에 `Library/LastSceneManagerSetup.txt`로 열린 씬을 확인한다. 고칠 씬이 열려 있으면 작업을 멈추고 나에게 "그 씬을 저장하고 닫아 달라"고 요청한다.
- 새 에셋마다 `.meta`를 만들고 GUID는 32자리 소문자 16진수로 새로 만든다. 기존 GUID와 겹치면 안 된다.
- `[SerializeReference]` 리스트(`skillEffects`, `Effects`, HitData `modifiers`)는 `references: version: 2` 블록과 `rid`를 기존 에셋 형식 그대로 쓴다. rid는 에셋 안에서 겹치지 않게 한다.
- 문자열은 기존 에셋처럼 큰따옴표 + `\uXXXX` 이스케이프 또는 UTF-8 그대로 둘 다 가능하다. 한 에셋 안에서는 한 방식만 쓴다.
- 설명문의 `[상태]`는 기획서 2-2의 링크 태그로, ` / `는 `\n`으로 바꾼다. 패시브는 효과 설명 아래 한 줄을 띄우고 `<size=20><color=#AAAAAA>플레이버</color></size>`를 붙인다.

### 1. 먼저 읽을 것

| 파일 | 이유 |
|---|---|
| `Docs/DeckExpansion2_Spec.md` | 구현 기준 (수치, 효과 구성, 문구) |
| `Docs/DeckExpansion.md` | 1차 확장 결과. 에셋 입력표와 효과 JSON 형식 예시 |
| `Assets/00_WorkFolder/PAP/02_Scripts/StatusEffects/SO/UnitDataSO.cs`, `SkillDataSO.cs`, `PassiveDataSO.cs`, `LevelUnitDataSO.cs`, `LevelUnitListData.cs`, `DeckTag.cs` | 데이터 필드 |
| `PAP/02_Scripts/Skill/SkillEffects/HitData.cs`, `Effects/*.cs`, `DamageModifiers/StackScaledDamageModifier.cs` | 스킬 효과 필드 |
| `PAP/02_Scripts/Passive/PassiveTrigger.cs`, `PassiveOnlyEffect/*.cs`, `Unit/Unit.cs`의 `TriggerPassives` | 패시브 트리거·조건 동작 |
| `PAP/02_Scripts/Commands/SkillCommand.cs` | 대상 반복, afterSoloEffects, 연격 적립(`UsesCombo`) |

기획서 10장 "구현 주의점"을 반드시 지킨다. 특히 AllEnemies 대상 패시브에 대상별 조건을 넣지 않는다.

### 2. 에셋 경로와 명명 규칙

(경로는 `Assets/00_WorkFolder/` 기준, 에셋 이름은 기획서의 영문 이름)

| 종류 | 경로 | 예 |
|---|---|---|
| UnitDataSO (적·소환물) | `PAP/00_GameModule/SO/UnitData/DeckExpansion2/<Unit>.asset` | `DeckExpansion2/MatchGirl.asset`, `DeckExpansion2/RatSwarm.asset` |
| SkillDataSO | `PAP/00_GameModule/SO/SkillData/<Unit>/<Skill>.asset` | `SkillData/MatchGirl/Matchstick.asset`, `SkillData/RatSwarm/Gnaw.asset` |
| PassiveDataSO | `PAP/00_GameModule/SO/PassiveData/<Unit>/<Passive>.asset` | `PassiveData/MatchGirl/StoveVision.asset` |
| LevelUnitDataSO | `PAP/00_GameModule/SO/LevelUnitData/DeckExpansion2/<Unit>.asset` | `units`에 해당 UnitDataSO 하나 |
| 프로필 프리팹 | `PAP/04_Prefabs/Profiles/DeckExpansion2/<Unit>.prefab` | `DeckExpansion/WhiteRabbit.prefab` 복제 후 스프라이트 교체 |
| 프로필 이미지 | `PAP/03_Sprites/Profile/DeckExpansion2/<Unit>.png` | 1차의 `Profile/DeckExpansion/WhiteRabbit.png`와 같은 importer 설정 |
| 패시브 이미지 | `PAP/03_Sprites/Passives/DeckExpansion2/<Passive>.png` | 1차의 `Passives/DeckExpansion/PocketWatch.png`와 같은 importer 설정 |
| 히트 이펙트 프리팹 | `PAP/04_Prefabs/HitEffects/<Unit>/<Skill>Impact.prefab` | 7단계에서 사운드를 넣을 때 만든다 |
| 사운드 클립 | `KJS/05.Sounds/HitClips/DeckExpansion2/<Skill>.wav` (또는 .ogg) | 7단계 |

- 공용 스킬·패시브는 새로 만들지 않고 기존 것을 참조한다: `SkillData/Shared/BasicSkill.asset`, `PassiveData/Public/Health 1~3.asset`, `Power 1~3.asset`, `Mana 1~3.asset`.
- 기획서에 "기존"이라고 적힌 공용 패시브는 `passiveDatas` 맨 뒤에 둔다. 스킬은 표 순서대로 넣고 기본 타격은 맨 뒤다.
- `deckTag`는 스킬·패시브 에셋 모두에 기획서 값을 넣는다. 이 값이 덱 추적 보장(`DeckEncounterSelection`)에 쓰인다.

### 3. 데이터 만들기

1. 소환물 3종(`RatSwarm`, `WingedMonkey`, `LampJinn`)과 그 스킬을 먼저 만든다. 템플릿: `UnitData/DeckExpansion/TeacupDog.asset`, `WolfPack.asset`.
2. 신규 적 12종의 SkillDataSO와 PassiveDataSO를 만든다. 기획서 각 표의 "효과 구성"을 그대로 넣고, 연출 효과(`LungeEffect`, `IntervalEffect`, `KnockbackEffect`, `ReturnMoveEffect`, `FeedbackTargetEffect`)는 기획서가 적은 템플릿 에셋에서 같은 순서로 복사한다.
3. HitData `vfx`는 새 프리팹을 만들지 말고 비슷한 기존 `PAP/04_Prefabs/HitEffects/**` 프리팹을 우선 연결한다(불: Prometheus·FireBook, 얼음: IceMage·SnowQueen, 베기·찌르기: Shared·TheKnight·AxeKiller, 물기: WolfGirl, 마법: DollKing·YinYang). 7단계에서 사운드 때문에 복제가 필요하면 그때 복제한다.
4. UnitDataSO 15개를 만든다. `health`/`damage`/`cost`/`unitName`/`behindName`/`behindDescription`/`skillDatas`/`passiveDatas`/`profile`을 기획서대로 넣는다. `bgmClip`은 비운다. `isMain`은 0이다.
5. LevelUnitDataSO 12개를 만들고 `PAP/00_GameModule/Level Unit list.asset`의 `level1Units`/`level2Units`/`level3Units` 끝에 기획서 7장대로 추가한다. 기존 항목은 지우거나 순서를 바꾸지 않는다. 결과는 11/12/11칸이다.

**참고용 기존 SO (복제 템플릿)**

| 만들 것 | 템플릿 |
|---|---|
| 피해 + 명중 시 상태 | `SkillData/Tinderbox/StrikeFlint.asset` |
| 상태만 부여 (단일 / 전체) | `SkillData/SnowQueen/IceKiss.asset` / `SkillData/Prometheus/GiftOfFire.asset` |
| 돌진형 0코 스킬 | `SkillData/WhiteRabbit/Late.asset` |
| 다단 히트 | `SkillData/WhiteRabbit/ClockHands.asset`, `SkillData/Demian/WorldCrash.asset`(밝은 세계, 어두운 세계) |
| 소환 스킬 | `SkillData/Tinderbox/FirstDog.asset` (`maxActivePerCaster: 3`) |
| 소환물 버프 스킬 | `SkillData/Tinderbox/SicEm.asset` |
| 소환물 수 비례 | `SkillData/BabaYaga/IntoTheOven.asset`(상태), `BoneFence.asset`(피해) |
| 스택 비례 피해 | `SkillData/SnowQueen/Eternity.asset`(대상 서리), `SkillData/AxeKiller/AxeWeight.asset`(자신 연격) |
| 전체 공격 + 명중 시 상태 | `SkillData/SnowQueen/BlizzardSleigh.asset` |
| 연격 정확히 N 패시브 | `PassiveData/WhiteRabbit/PocketWatch.asset` |
| 명중 시 조건부 상태 | `PassiveData/Apple/SnowBloodDrops.asset`(눈 위의 핏방울) |
| 상태 대상 피해 증가 | `PassiveData/Beasts/Hunger.asset`, `PassiveData/MonsterGirl/IcePursuit.asset`(minStacks) |
| 체력 50% 이하 1회 | `PassiveData/Prometheus/RegrowingLiver.asset` |
| 전투 시작 소환 | `PassiveData/Reaper/FirstWake.asset` |
| 턴 종료 적 전체 상태 | `PassiveData/ThreeWitches/SleetMist.asset` |
| 상태 부여 시 트리거 | `PassiveData/Vampire/NeedBleed.asset` |

### 4. 이미지

- 기획서 11장의 공통 프롬프트와 캐릭터별 프롬프트로 프로필 15장(투명 배경, 세로 약 1000×1300), 패시브 아이콘 22장(가로 2:1, 약 1774×887)을 만든다.
- 1차와 같은 Sprite importer 설정을 쓰고, 프롬프트는 `Docs/DeckExpansion2-ImagePrompts.json`에 기록한다.
- 프로필 프리팹은 `DeckExpansion/WhiteRabbit.prefab`을 복제해 스프라이트만 바꾼다. 컴포넌트 fileID는 복제본 안에서 일관되게 유지한다.

### 5. 정적 검증

- 전체 C# 컴파일 통과(코드를 고치지 않았다면 기존 상태 유지 확인).
- 모든 신규 에셋의 GUID 참조가 실제 파일을 가리키는지, rid 중복이 없는지, `.meta`가 다 있는지.
- 유닛 스탯, 스킬 Cost/skillCooldown/TargetType/deckTag, 패시브 Trigger/targetType이 기획서 표와 일치하는지 표로 대조한다.
- 소환 효과 6곳(스킬 3, 패시브 3)이 모두 `maxActivePerCaster: 3`인지.
- 풀 크기 11/12/11, 보스 풀 무변경.

### 6. 결과 문서

- `Docs/DeckExpansion2.md`를 `Docs/DeckExpansion.md`와 같은 형식(유닛 에셋 입력표, SkillDataSO별 효과 JSON, PassiveDataSO별 트리거 JSON, 시스템 변경, 검증 결과, 플레이 검증 체크리스트)으로 쓴다.
- Unity 플레이 모드를 직접 돌리지 못했다면 그렇다고 분명히 쓴다.

### 7. 사운드 — 각 몬스터와 스킬에 어울리는 소리를 직접 찾아서 넣기

데이터와 검증이 끝나면, **신규 스킬 39개 전부에 어울리는 효과음을 네가 직접 찾아서** 넣어라.

**찾는 곳과 라이선스**
- Pixabay Sound Effects처럼 상업적 사용이 허용되고 출처 표기가 필요 없는 무료 음원을 쓴다(CC0 또는 Pixabay Content License). 라이선스가 불분명한 음원은 쓰지 않는다.
- 클립마다 원본 URL, 제목, 라이선스, 내려받은 날짜를 `Docs/DeckExpansion2Audio.json`에 남긴다.

**연결 방식 (기존 방식 그대로, `Docs/AudioIntegration.md` 참고)**
- 스킬 사운드는 런타임 컴포넌트를 새로 만들지 않는다. 히트 이펙트 프리팹의 기존 `MMF_Player` FeedbacksList에 `MMF_Sound` 피드백을 넣는다.
- 템플릿: `PAP/04_Prefabs/HitEffects/Prometheus/BreakTheChainsImpact.prefab`의 `Skill Audio` 피드백. 값은 `Label: Skill Audio`, `Sfx: <클립>`, `PlayMethod: 2`(OnDemand), `SfxAudioMixerGroup: {fileID: -7867424038866107404, guid: 8b9bdd83fc3cfe44cbef6f013e0672d9, type: 2}`(OurGame/Sfx)다.
- 다른 스킬과 함께 쓰는 공용 히트 프리팹에는 소리를 넣지 않는다. 그 프리팹을 `HitEffects/<Unit>/<Skill>Impact.prefab`으로 복제해 소리를 넣고, 신규 스킬의 HitData `vfx`를 복제본으로 바꾼다(1차의 `IndividualAudio` 분리와 같은 이유).
- 다단 히트 스킬은 히트마다 한 번 울린다. 그래서 클립 앞의 긴 빌드업은 잘라 타격 순간에 맞춘다(1초 안팎).
- 소환 스킬은 `SummonUnitEffect`의 기존 `player` 칸에 기존 소환 연출과 같은 방식으로 소리를 붙이거나, 소환 연출 프리팹에 `MMF_Sound`를 넣는다.
- 상태만 거는 스킬(피해 없음)은 그 스킬의 `FeedbackTargetEffect`가 쓰는 프리팹에 소리를 넣는다.
- 일반 적이므로 `bgmClip`(BGM)은 넣지 않는다.

**검색어 가이드 (참고용, 더 잘 맞는 소리가 있으면 바꿔도 된다)**

| 유닛 | 스킬 → 검색어 |
|---|---|
| 성냥팔이 소녀 | 성냥 한 개비 → match strike ignite / 꺼져 가는 불빛 → cold wind candle blow out |
| 빨간 구두 | 스텝 → heel tap click / 멈추지 않는 춤 → fast tap dance steps |
| 피리 부는 사나이 | 쥐잡이 선율 → flute short melody / 경쾌한 가락 → pipe trill / (쥐 떼) 갉아먹기 → rat squeak bite |
| 모로즈코 | 따뜻하니? → icy breath freeze / 얼음 지팡이 → ice hit crack |
| 인어공주 | 칼날 위의 걸음 → blade slice / 깊은 바다의 한기 → water wave splash cold / 마녀의 단검 → dagger stab |
| 지킬과 하이드 | 변신약 → potion drink bubble / 지팡이 난타 → wooden cane hit / 하이드의 미소 → sinister punch |
| 이카로스 | 깃털 세례 → feather whoosh / 태양을 향해 → wings flap fire / 추락 → falling whistle impact |
| 서쪽 마녀 | 황금 모자 → magic chime monkey screech / 허수아비에게 불을 → fireball whoosh / 마녀의 저주 → witch cackle fire / (원숭이) 낚아채기 → wing swoop |
| 에이해브 선장 | 작살 투척 → harpoon throw / 핏빛 항적 → heavy wave splash / 작살 세례 → spear throws / 갑판 위의 맹세 → wooden stomp ship bell |
| 셰에라자드 | 이야기 한 토막 → page turn whoosh / 램프를 문지르다 → genie magic shimmer / 천하룻밤 → magic swell impact / 다음 이야기는 내일 밤에 → soft chime / (정령) 소원 하나 → magic blast |
| 디스 | 여섯 날개의 바람 → icy wind gust / 세 개의 입 → monster bite crunch / 얼어붙은 호수 → ice crack / 배신자의 최후 → ice shatter heavy |
| 수르트 | 불칼 휘두르기 → fire sword swing / 무스펠의 불길 → fire burst roar / 잿더미 → ember crackle explosion / 세계를 태우는 불 → massive fire explosion |

**사운드 검증**
- 클립 GUID, Sfx 믹서 라우팅, OnDemand, managed-reference ID를 정적으로 검증한다.
- 기존 시각 피드백 항목은 지우지 않는다.
- 연결 결과를 `Docs/DeckExpansion2Audio.json`(스킬 → 프리팹 → 클립 → 출처)과 `Docs/AudioIntegration.md` 끝의 한 단락으로 남긴다. 못 찾은 스킬은 비워 두고 목록으로 보고한다(다른 소리로 몰래 채우지 않는다).

### 8. 마지막 — 도감(Dictionary)에 전부 등록

모든 작업이 끝나면 **신규 유닛·스킬·패시브를 도감에 빠짐없이 등록**해라. 도감은 세 군데에 나뉘어 있다.

| 무엇 | 어디 | 넣을 것 |
|---|---|---|
| 몬스터 | `Assets/Resources/MonsterDictionaryCatalog.asset`의 `monsters` (UnitDataSO 배열) | 신규 UnitDataSO **15개**(적 12 + 소환물 3). 1차 때도 소환물까지 넣었다. |
| 스킬 | `SkillDictionaryView` 컴포넌트의 `entries` (SkillDataSO 배열) | 신규 SkillDataSO **39개**. `BasicSkill` 같은 공용 스킬은 다시 넣지 않는다. |
| 패시브 | `PassiveDictionaryView` 컴포넌트의 `entries` (PassiveDataSO 배열) | 신규 PassiveDataSO **22개**. `Public/` 공용 패시브는 다시 넣지 않는다. |

- 스킬·패시브 목록은 아래 **씬 4개에 각각** 들어 있다. 네 곳 모두 똑같이 추가한다(커밋 `d8876553 Added new Datas into Dictionaries`가 이 네 씬과 카탈로그를 함께 고친 선례다).
  - `Assets/00_WorkFolder/KJS/03.Scenes/Dictionary Scene.unity`
  - `Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity`
  - `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene.unity`
  - `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene2.unity`
- 기존 항목은 지우지도 순서를 바꾸지도 않고, 배열 끝에 막 순서(1막 → 2막 → 3막 → 소환물)로 붙인다.
- 씬을 고치기 전에 0장의 "열린 씬" 규칙을 지킨다. 4개 씬 중 하나라도 에디터에 열려 있으면 멈추고 나에게 닫아 달라고 한다.
- 등록 후 검증: 카탈로그 15개, 각 씬의 스킬 39개·패시브 22개 GUID가 모두 실제 에셋을 가리키고 중복이 없는지 확인한다. `MonsterDictionaryCatalog.FindByName`이 `unitName`으로 찾으므로 신규 `unitName`이 기존 유닛과 겹치지 않는지도 확인한다.

### 9. 최종 보고 (한국어)

1. 만든/고친 파일 목록 (경로)
2. 신규 적 12종 + 소환물 3종 요약표 (체력/공격력/코스트/스킬/패시브)
3. 정적 검증 결과
4. 사운드 연결 결과와 못 찾은 항목
5. 도감 등록 결과 (카탈로그 15 / 씬별 스킬 39·패시브 22)
6. 직접 확인하지 못한 것(플레이 모드 등)과 기획서 12장 체크리스트
