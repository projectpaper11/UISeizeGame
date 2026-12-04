# Audio integration

BGM uses the existing KJS AudioManager and BgmSO. The menu track plays only in MainMenu. Defeat/victory audio remains in SeizeAudio.

Click playback has been removed: no button listeners, button scanning or click clip registration. SkillSoundAction and the SkillCommand sound hook have also been removed.

Skill audio is stored directly in existing MMF_Player FeedbacksList fields on HitEffects prefab assets. Each has a Skill Audio / MMF_Sound feedback, an AudioClip, OnDemand playback and OurGame/Sfx output. OnDemand keeps the sound tail independent of the short-lived impact object. No new runtime component or per-skill sound dispatcher is attached.

The current audit finds 62 connected prefabs, 2 pending prefabs and one non-audio damage-number prefab without MMF_Player. Audio clip GUIDs, Sfx mixer routing, OnDemand mode and managed-reference IDs pass static validation. Original visual feedback entries were retained. In-game playback has not been tested after these direct asset edits.

Per-impact clips are in KJS/05.Sounds/HitClips. Long leading build-ups were trimmed for impact placement; repeated damage prefabs use one impact per spawn.

Pending prefabs and their actual SkillData users are listed in HitEffectAudioPending.json. Nineteen original files were recovered through Pixabay or Claude artifact attachments. DownloadedGroupAudio.json records the source-to-prefab connections. Shared prefabs were cloned where individual or group audio differs.

Group priority: individual registered clip first; otherwise group representative clip. Missing individual clips remain pending and are not silently replaced by a group clip. Shared impact prefab references for FireAllSlash and WindmillDuel were isolated into IndividualAudio prefab assets so subsequent group changes do not overwrite their own sounds. DownloadedGroupAudio.json and HitEffectAudioPending.json are the current connection and pending reports; GroupAudioPriority.json is the earlier grouping plan.

Latest site update: Confession individual sound and current basic-hit / whiteout / snow-white group assignments applied to 14 prefab assets. See SiteAudioUpdate.json.

PierceHitEffect (창찌르기) and SimpleStabHitEffect (찌르기) use the Shadow Slash audio as requested. Owner and Sfx routing validated; no Play Mode test.

## 덱 확장 2차

신규 스킬 39개 중 39개에 스킬 전용 클립을 연결했다. 나머지 0개는 음원 칸을 비웠다. 분리한 프리팹의 피드백은 OnDemand 방식으로 OurGame/Sfx에 출력된다. 기존 시각 피드백 및 각 타격과 시전의 연결을 정적으로 검증했다. 스킬별 출처와 라이선스, 미연결 목록은 [DeckExpansion2Audio.json](DeckExpansion2Audio.json)에 있다.
