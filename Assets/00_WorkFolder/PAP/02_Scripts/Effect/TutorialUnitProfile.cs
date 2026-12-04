using System;
using System.Collections.Generic;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.SIM.Scripts.Setting;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class TutorialUnitProfile : UnitProfile, ISeizable, ISeizeHighlightTarget, IPointerClickHandler, IMonoSeize
    {
        [SerializeField] private UnitDataSO originalData;   // 훔친 몸이 바뀔 원래 캐릭터
        [SerializeField] private AudioClip revealSound;     // 몸이 내 칸에 박힐 때 '떵'

        private const float BlackoutHold = 0.35f;     // 사슬이 꽂히는 순간 탁 끊기는 암전 길이
        private const float TearDuration = 0.7f;      // 사슬에 걸린 프로필이 버티며 떨리는 시간
        private const float TearShake = 0.2f;         // 버틸 때 떨림 세기
        private const float SlideDuration = 0.5f;     // 상대 창에서 끌려 나가 내 창으로 끌려 들어오는 시간
        private const float SwapPoint = 0.5f;         // 이 지점(창과 창 사이, 안 보이는 곳)에서 시체가 원래 모습으로 바뀐다
        private const float NameTypeInterval = 0.12f; // 이름이 한 글자씩 지워지고 적히는 간격
        private const float EndHold = 1.4f;           // 다 바뀐 뒤 다음 튜토리얼로 넘어가기 전 정적

        private Image _blackout;
        private float _blackoutAt;

        public Transform HighlightRoot => transform;
        private RectTransform rect;
        private Unit.Unit _targetUnit;

        private void Awake()
        {
            GameObject uiObj = new GameObject("NewUI", typeof(RectTransform));
            rect = uiObj.GetComponent<RectTransform>();
            rect.position = transform.position;

            SeizeHighlight.Register(this);
        }

        private void Start()
        {
            _targetUnit = TurnManager.Instance.GetUnits(Team.Enemy,true)[0];
        }

        public void Attach(Unit.Unit unit)
        {
        }

        public bool CanSeizeNow()
        {
            return true;
        }

        public void Detach(Unit.Unit unit)
        {
            StealBodyAsync().Forget();
        }

        // 창(마스크)은 제자리에 두고 그림만 움직인다: 몸이 상대 창 밖으로 끌려 나가 내 창 안으로 끌려 들어온다
        private async UniTaskVoid StealBodyAsync()
        {
            var views = SequenceManager.Instance.UnitViews;
            Unit.UnitView me = views[SeizeMainManager.Instance.mainUnit];
            Unit.UnitView source = views[_targetUnit];
            List<Transform> corpse = BodyParts(this);

            // 1. 꽂히는 순간의 짧은 암전이 탁 걷힌다
            float remain = BlackoutHold - (Time.time - _blackoutAt);
            if (remain > 0f) await UniTask.Delay(TimeSpan.FromSeconds(remain));
            EndBlackout();

            // 2. 사슬이 팽팽하게 당기는 동안 창 안의 몸이 버티며 떨린다
            foreach (Transform part in corpse)
                part.DOShakePosition(TearDuration, TearShake, 30, 90f, false, false).SetLink(gameObject).ToUniTask().Forget();
            await UniTask.Delay(TimeSpan.FromSeconds(TearDuration));

            // 3. 몸이 상대 창 밖으로 끌려 나가고, 창과 창 사이에서 원래 모습이 되어 내 창으로 끌려 들어온다
            TypeName(source.NameText, string.Empty).Forget();
            UnitProfile risen = originalData ? me.ChangeProfile(originalData.profile) : null;
            Vector3 delta = risen ? WindowCenter(risen) - WindowCenter(this) : me.ProfileTrm.position - transform.position;
            List<Transform> body = risen ? BodyParts(risen) : new List<Transform>();
            Vector3[] corpseFrom = new Vector3[corpse.Count];
            for (int i = 0; i < corpse.Count; i++) corpseFrom[i] = corpse[i].position;
            Vector3[] bodyRest = new Vector3[body.Count];
            for (int i = 0; i < body.Count; i++) bodyRest[i] = body[i].position;
            Vector3 chainFrom = rect.position;

            await DOVirtual.Float(0f, 1f, SlideDuration, t =>
            {
                bool swapped = t >= SwapPoint;
                for (int i = 0; i < corpse.Count; i++)
                {
                    corpse[i].position = corpseFrom[i] + delta * t;
                    corpse[i].gameObject.SetActive(!swapped);
                }
                for (int i = 0; i < body.Count; i++)
                {
                    body[i].position = bodyRest[i] - delta * (1f - t);
                    body[i].gameObject.SetActive(swapped);
                }
                rect.position = chainFrom + delta * t;   // 사슬 끝도 몸을 따라와 감긴다
            }).SetEase(Ease.InCubic).SetLink(gameObject).ToUniTask();

            // 4. 내 창에 쿵 들어앉으며 '떵', 사슬이 풀리고 이름이 한 글자씩 적힌다
            gameObject.SetActive(false);
            PlayRevealSound();
            SeizeMainManager.Instance.SeizeMotion = false;   // 반짝임 + 내 프로필 펀치 + 사슬 회수
            if (originalData) await TypeName(me.NameText, originalData.unitName);

            // 5. 잠깐 정적 뒤 페이드로 다음 튜토리얼
            await UniTask.Delay(TimeSpan.FromSeconds(EndHold));
            MainMenu.Instance.FadeLoadScene((int)SceneIndex.Tutorial2);
        }

        // 프로필에서 창(마스크)을 뺀 그림 부분
        private static List<Transform> BodyParts(Component profile)
        {
            var parts = new List<Transform>();
            foreach (Transform child in profile.transform)
                if (!child.GetComponent<SpriteMask>()) parts.Add(child);
            return parts;
        }

        private static Vector3 WindowCenter(Component profile)
        {
            SpriteMask mask = profile.GetComponentInChildren<SpriteMask>();
            return mask ? mask.transform.position : profile.transform.position;
        }

        // 지금 글자를 뒤에서부터 한 글자씩 지우고, 새 이름을 한 글자씩 적는다
        private static async UniTask TypeName(TMP_Text text, string newName)
        {
            string current = text.text;
            for (int i = current.Length - 1; i >= 0; i--)
            {
                text.text = current.Substring(0, i);
                await UniTask.Delay(TimeSpan.FromSeconds(NameTypeInterval));
            }
            for (int i = 1; i <= newName.Length; i++)
            {
                text.text = newName.Substring(0, i);
                await UniTask.Delay(TimeSpan.FromSeconds(NameTypeInterval));
            }
        }

        // 사슬이 대상에 닿는 순간 바로 암전 (MainMenu의 페이드 패널 사용)
        private void Blackout()
        {
            _blackoutAt = Time.time;
            if (!MainMenu.Instance) return;
            GameObject panel = MainMenu.Instance.FadePannel;
            panel.SetActive(true);
            panel.transform.SetAsLastSibling();
            _blackout = panel.GetComponent<Image>();
            _blackout.raycastTarget = true;
            Color c = _blackout.color;
            _blackout.color = new Color(c.r, c.g, c.b, 1f);
        }

        private void EndBlackout()
        {
            if (!_blackout) return;
            Color c = _blackout.color;
            _blackout.color = new Color(c.r, c.g, c.b, 0f);
            _blackout.raycastTarget = false;
            _blackout.gameObject.SetActive(false);
        }

        private void PlayRevealSound()
        {
            if (!revealSound) return;
            if (AudioManager.Instance && AudioManager.Instance.sfx)
                AudioManager.Instance.sfx.PlayOneShot(revealSound);
            else
                AudioSource.PlayClipAtPoint(revealSound, Camera.main.transform.position);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SelectSeize();
        }

        public int MaxCount()
        {
            return 0;
        }

        public void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable)
                SeizeMainManager.Instance.FireChainEffect(rect, 1, this, _targetUnit, this).Forget();
        }

        public void HoverEffect()
        {
        }

        public void UnHoverEffect()
        {
        }

        public void Pull(Unit.Unit target, Unit.Unit sender)
        {
        }

        public void Connect(Unit.Unit target, Unit.Unit sender)
        {
            Blackout();
        }
    }
}
