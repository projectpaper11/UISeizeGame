# 불 참격 — 월드 전용

Prefabs/FireSlash_World.prefab을 씬에 배치하세요. 활성화 시 한 번 재생됩니다.
UI 프리팹과 Coffee UIParticle 의존성은 제거했습니다. URP용 전용 가산 셰이더를 사용합니다.

칼날 세 겹은 각각 약 140도 회전합니다. 시작은 빠르고 끝은 느려집니다.
기본 시작 각도: -85도 / -65도 / -105도. 각 Particle System의 Start Rotation으로 조절하세요.
Rotation over Lifetime의 Z 곡선은 각속도이며, 곡선 면적이 총 회전량을 결정합니다.
전체 방향은 루트 Transform의 Z 회전, 크기는 Scale로 조절합니다.

재생: GetComponent<UISeize.FireVfx.FireSlashPlayer>().Play();
풀링: SetActive(true)로 재활성화. 자동 삭제하지 않습니다.
Demo/FireSlashDemo.unity는 반복 시연용입니다.

Tools > Fire Slash > Rebuild Prefabs는 생성 에셋을 덮어씁니다. 수동 조정본은 복사해서 보관하세요.
