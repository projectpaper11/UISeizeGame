# ChatGPT 전달용 프롬프트 — 몬스터 확장 2차 보강 (소환 상한 2기 + 패시브 18개)

> **보내는 법:** 아래 "프롬프트 본문" 전체를 ChatGPT(저장소 접근이 되는 Codex 등)에 붙여 넣는다. `Docs/DeckExpansion2_Spec.md`(특히 13장)와 `Docs/DeckExpansion2.md`를 함께 첨부한다.
> 저장소에 직접 접근하지 못하는 환경이면 13-2 표 "템플릿" 열의 패시브 에셋 파일과 신규 유닛 UnitDataSO 12개도 첨부한다.

---

## 프롬프트 본문

너는 Unity 6.3 턴제 카드 배틀러 **UISeizeGame**(저장소 루트 `C:\Develop\UnityProject\UISeizeGame`)의 콘텐츠 구현 담당이다.

몬스터 확장 2차(신규 적 12종, 소환물 3종)는 이미 구현되어 저장소에 있다. 이번 작업은 그 위에 얹는 **보강**이다. 첨부한 **`Docs/DeckExpansion2_Spec.md` 13장(이하 기획서)을 그대로 구현**해라.
1. 신규 소환 상한을 3기에서 **2기**로 낮춘다.
2. 신규 적 12종에 **패시브 18개**를 추가한다.

수치, 문구, 효과 구성, deckTag, 순서는 기획서 값을 바꾸지 않는다. 기획서에 없는 판단이 필요하면 지어내지 말고 나에게 물어라.

작업은 1~7단계 순서로 한다. **6단계(마지막 작업)는 도감(Dictionary) 등록**이다. 보고와 문서는 전부 한국어로 쓴다.

### 0. 반드시 지킬 규칙

**이미 반영된 변경 (되돌리지 말 것)**
- 신규 패시브 11개의 수치·설명은 1차 구현 뒤에 이미 상향했다. 기획서 9장 "패시브 상향" 줄과 `Docs/DeckExpansion2.md` 끝의 "패시브 상향" 표가 그 내용이다. 지금 에셋 값이 맞으니 그대로 둔다.
  - 대상: 붉은 리듬, 피리 소리, 동상, 두 얼굴, 억눌린 본성, 태양의 열기, 집념, 이야기의 절정, 얼음 속의 왕, 타오르는 연격, 무스펠의 열기
- 다른 작업에서 일부 UnitDataSO의 `behindDescription`과 튜토리얼 적 이름을 바꿨다.
  - 이번 작업에서 UnitDataSO는 **`passiveDatas` 리스트만** 고친다.
  - `unitName`, `behindName`, `behindDescription`, 스탯, `skillDatas`는 건드리지 않는다.

**프로젝트 규칙**
- UI 오브젝트를 코드로 만들지 않는다. 시스템 코드의 튜닝 값은 `const`, `[SerializeField]`는 오브젝트 참조에만 쓴다.
  - 예외: 효과 클래스의 수치 필드는 기존처럼 에셋에서 넣는다.
- 이번 작업은 **C# 코드를 고치지 않는다.** 기존 효과 클래스만 쓴다. 새 클래스가 꼭 필요해 보이면 만들기 전에 이유를 나에게 먼저 말한다.
- 효과에 `MMF_Player`나 vfx 필드를 새로 넣지 않는다.
- 커밋하지 않는다. 사용자가 직접 커밋한다.

**Unity 에셋 규칙**
- 에디터에 열린 씬은 밖에서 고쳐도 반영되지 않고, 에디터가 저장하면 덮어쓴다.
  - 씬을 고치기 전에 `Library/LastSceneManagerSetup.txt`로 열린 씬을 확인한다.
  - 고칠 씬이 열려 있으면 멈추고 나에게 "그 씬을 저장하고 닫아 달라"고 요청한다.
- 새 에셋마다 `.meta`를 만든다. GUID는 32자리 소문자 16진수로 새로 만들고 기존 GUID와 겹치면 안 된다.
- `[SerializeReference]` 리스트(`Effects`)는 기존 에셋과 같은 `references: version: 2` 블록과 `rid` 형식으로 쓴다. rid는 에셋 안에서 겹치지 않게 한다(101부터).
- 설명문의 `[상태]`는 기획서 2-2와 13-2의 링크 태그로, ` / `는 `\n`으로 바꾼다.
  - 효과 설명 아래 한 줄을 띄우고 `<size=20><color=#AAAAAA>플레이버</color></size>`를 붙인다.
  - `[턴 시작 시]` 같은 대괄호 머리말은 태그 없이 그대로 쓴다. 기존 「여섯 날개」와 같다.
- 문자열 인코딩은 같은 폴더의 기존 신규 패시브(예: `PassiveData/RedShoes/RedRhythm.asset`)와 같은 방식(UTF-8 그대로)을 쓴다.

### 1. 먼저 읽을 것

| 파일 | 이유 |
|---|---|
| `Docs/DeckExpansion2_Spec.md` 13장 | 구현 기준 |
| `Docs/DeckExpansion2_Spec.md` 2장, 10장 | 숫자 표기, 상태 GUID, 구현 주의점 |
| `Docs/DeckExpansion2.md` | 1차 구현 결과(에셋 경로, 형식) |
| `PAP/02_Scripts/Unit/Unit.cs`의 `TriggerPassives` | 트리거 대상 결정과 "효과 하나가 false면 트리거 전체 중단" 규칙 |
| `PAP/02_Scripts/Passive/PassiveOnlyEffect/*.cs`, `Skill/SkillEffects/Effects/{StatusEffect,HealEffect,SummonCountScaling,SummonUnitEffect}.cs` | 이번에 쓰는 효과 필드 |

(경로는 `Assets/00_WorkFolder/` 기준)

### 2. 소환 상한 3기 → 2기

- 한 진영 필드에는 소환자 본인 포함 최대 3명이 서므로 소환물은 소환자당 최대 2기다.
- 아래 6곳의 `SummonUnitEffect.maxActivePerCaster`를 `3` → `2`로 바꾼다.

| 에셋 (`PAP/00_GameModule/SO/`) | 고칠 곳 |
|---|---|
| `SkillData/PiedPiper/RatcatcherTune.asset` | `maxActivePerCaster`, 설명 "(최대 3기)" → "(최대 2기)" |
| `SkillData/WickedWitch/GoldenCap.asset` | 같음 |
| `SkillData/Scheherazade/RubTheLamp.asset` | 같음 |
| `PassiveData/PiedPiper/PipeCall.asset` | 효과 2곳의 `maxActivePerCaster`, 설명 "(최대 3기)" → "(최대 2기)" |
| `PassiveData/WickedWitch/ThreeCommands.asset` | `maxActivePerCaster` (설명에는 상한 문구가 없다) |

- 기존 유닛(부싯깃 통, 바바 야가, 눈의 여왕, 세 마녀, 태령)의 소환 스킬은 이번 범위가 아니다. 건드리지 않는다.

### 3. 신규 PassiveDataSO 18개 만들기

- 기획서 13-2 표 그대로 만든다.
- 경로: `PAP/00_GameModule/SO/PassiveData/<Unit>/<Passive>.asset`
  - 예: `PassiveData/MatchGirl/OneSpark.asset`
  - `<Unit>` 폴더는 1차 때 만든 폴더(`MatchGirl`, `RedShoes`, `PiedPiper`, `Morozko`, `LittleMermaid`, `JekyllHyde`, `Icarus`, `WickedWitch`, `Ahab`, `Scheherazade`, `Dis`, `Surtr`)를 쓴다. 없으면 만들고 폴더 `.meta`도 만든다.
- 각 에셋의 필드:
  - `m_Name`은 영문 에셋 이름이다.
  - `deckTag`, `PassiveName`(한글 이름), `Description`, `Portrait`(4단계 아이콘), `dataTrigger`를 넣는다.
- 표 "템플릿" 열의 기존 에셋에서 트리거·효과의 YAML 구조를 복사하고, 값은 표대로 바꾼다.
  - 템플릿에 있지만 표에 없는 조건(예: `IceMage/SnowReprisal`의 서리 조건)은 지운다.
  - 템플릿에 연출 효과(`FeedbackTargetEffect` 등)가 있으면 빼도 되고 그대로 둬도 된다. 기획서 효과 구성의 순서만 지킨다.
- 상태 GUID:
  - 출혈 `ee8d9db9b65ea714ca78db08064723f0`, 화상 `32a97d352d3627f40ab67f150845b2de`, 서리 `858f837f3cb645bbbe1e0dd7268a6fbe`
  - 힘 `aadd84dda38ceed4ea67f821172596b7`, 일시 힘 `c706fd993863e6e4cbd04c27ce57cb87`, 신속 `eb0e618a365a12a4e88314c4c44855b8`
  - 보호 `b1f928a599a4e854c94e1d1d0279eb66`, 일시 약화 `181404068e3c4c743a51aef693d2980d`
- 주의:
  - 「겨울 숲」「불의 거인」「라그나로크」는 AllEnemies(4) 대상이다. 대상별 조건을 넣지 않는다. 넣으면 한 대상에서 false가 나와 나머지 대상이 건너뛰어진다.
  - 「할머니의 품」「완전한 변신」은 `RequireHealthPercent{50}` → `RequireUseLimit{1}` 순서다. 기존 `Prometheus/RegrowingLiver`와 같다. 이 순서를 바꾸면 50% 위에서 횟수가 먼저 소모된다.
  - 「고래 뼈 의족」은 `RequireUseLimit{3}` 하나만 조건이다(턴 시작 3번까지).
  - 「라그나로크」는 Trigger 17(OnDeath)이다. 기존 `SnowQueen/WinterTestament`처럼 죽은 유닛이 주체여도 `StatusEffect`가 적용된다.
  - `HealEffect`는 트리거 대상(Self)을 회복시킨다. 체력이 가득하면 아무것도 하지 않는다.

### 4. 유닛에 붙이기와 이미지

1. 신규 적 12종의 UnitDataSO(`PAP/00_GameModule/SO/UnitData/DeckExpansion2/<Unit>.asset`)를 고친다.
   - `passiveDatas`를 기획서 **13-3 순서 그대로** 다시 짠다.
   - 기존 GUID 참조는 그대로 두고 신규 18개만 끼워 넣는다.
   - 이카로스는 「높이, 더 높이」가 「녹아내리는 밀랍」 **앞**이다.
   - 다른 필드는 고치지 않는다(0장).
2. 패시브 아이콘 18장을 만든다.
   - 기획서 11장 공통 스타일과 13-5의 상징을 쓴다.
   - 가로 2:1, 약 1774×887이다.
   - 저장 위치는 `PAP/03_Sprites/Passives/DeckExpansion2/<Passive>.png`다.
   - importer 설정은 같은 폴더의 기존 아이콘(예: `RedRhythm.png.meta`)과 같게 하고 GUID만 새로 만든다.
   - 프롬프트는 `Docs/DeckExpansion2-ImagePrompts.json`의 패시브 목록 끝에 기존 항목과 같은 형식으로 추가한다.
3. 패시브는 소리가 없으므로 사운드 작업은 없다.

### 5. 정적 검증

- 신규 18개 에셋:
  - 모든 GUID 참조(상태 에셋, Portrait, 스크립트)가 실제 파일을 가리키는지 확인한다.
  - rid 중복이 없는지, `.meta`가 다 있는지 확인한다.
- 기획서 13-2 표와 대조표를 만든다.
  - 항목: 트리거 번호, targetType, 효과 클래스 순서, 수치(addCount, percent, amount, limit, minStacks), deckTag, 설명문
- 12개 UnitDataSO의 `passiveDatas` 순서가 13-3과 같은지, 고친 필드가 `passiveDatas` 하나뿐인지 git diff로 확인한다.
- 소환 효과 6곳이 모두 `maxActivePerCaster: 2`인지, "(최대 3기)" 문구가 신규 유닛 에셋에 남지 않았는지 확인한다.
  - 확인 명령: `PAP/00_GameModule/SO/{SkillData,PassiveData}/{PiedPiper,WickedWitch,Scheherazade}`에서 grep
- 0장의 "이미 반영된 변경" 11개 패시브 에셋에 diff가 없는지 확인한다.
- C# 파일을 고치지 않았는지 확인한다.

### 6. 마지막 — 도감(Dictionary)에 신규 패시브 18개 등록

- `PassiveDictionaryView` 컴포넌트의 `entries`(PassiveDataSO 배열) 끝에 신규 18개를 추가한다.
  - 순서는 기획서 13-2 표 순서(1막 → 2막 → 3막)다.
  - 아래 **씬 4개 모두** 똑같이 넣는다.
    - `Assets/00_WorkFolder/KJS/03.Scenes/Dictionary Scene.unity`
    - `Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity`
    - `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene.unity`
    - `Assets/00_WorkFolder/PAP/01_Scenes/TutorialScene2.unity`
- 기존 항목(1차 신규 22개 포함)은 지우지도 순서를 바꾸지도 않는다.
- 몬스터 카탈로그(`Assets/Resources/MonsterDictionaryCatalog.asset`)와 스킬 도감은 이번에 바뀌는 게 없다.
- 씬을 고치기 전에 0장의 "열린 씬" 규칙을 지킨다. 4개 중 하나라도 열려 있으면 멈추고 나에게 닫아 달라고 한다.
- 등록 후 검증:
  - 각 씬의 `PassiveDictionaryView.entries`에 신규 18개 GUID가 정확히 한 번씩 있는지 확인한다.
  - 모두 실제 에셋을 가리키는지 확인한다.
  - 새 `PassiveName` 18개가 기존 패시브 이름과 겹치지 않는지 확인한다. 도감 발견 기록이 이름으로 저장된다.

### 7. 결과 문서와 최종 보고 (한국어)

- `Docs/DeckExpansion2.md` 끝에 "2차 보강" 장을 추가한다.
  - 소환 상한 변경 표
  - 신규 PassiveDataSO 18개의 트리거 JSON(기존 장과 같은 형식)
  - 유닛별 `passiveDatas` 최종 순서
  - 검증 결과
- 기획서(`DeckExpansion2_Spec.md`)는 고치지 않는다.
- 최종 보고:
  1. 만든/고친 파일 목록
  2. 소환 상한 변경 결과(6곳)
  3. 신규 패시브 18개 요약표(유닛, 이름, 효과 한 줄)
  4. 정적 검증 결과
  5. 도감 등록 결과(씬 4개 × 18개)
  6. 직접 확인하지 못한 것(플레이 모드 등)과 플레이 체크리스트:
     - 「할머니의 품」·「완전한 변신」이 50% 아래에서 한 번만 발동하는지
     - 「라그나로크」가 수르트 사망 직후 화상을 거는지
     - 「행진」이 소환물 수만큼 신속을 주는지
     - 「높이, 더 높이」가 1턴부터 「녹아내리는 밀랍」을 켜는지
     - 소환이 소환자당 2기에서 멈추는지
