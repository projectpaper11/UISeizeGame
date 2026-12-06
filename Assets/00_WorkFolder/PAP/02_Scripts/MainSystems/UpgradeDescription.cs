using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using _00_WorkFolder.KJS._00.Scripts.SeungChun;
using Seize.Audio;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class UpgradeDescription : MonoBehaviour
    {
        [SerializeField] private RectTransform descriptionBar;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private UpgradeHover[] nodes;
        [SerializeField, TextArea] private List<string> descriptions;
        [SerializeField] private CurrentGameDataSO gameData;

        [SerializeField] private TextMeshProUGUI chainPointText;
        [SerializeField] private TextMeshProUGUI notifyText;


        private const float Gap = 16f;
        private const float Duration = 0.2f;

        private readonly Vector3[] _cardCorners = new Vector3[4];
        private RectTransform _panel;
        private UpgradeHover _hoveredLevel;
        private Tween _scaleTween;
        private bool _opensToRight;

        private int[] _needCosts =
        {
            10,10,10,
            15,15,15,
            25,25,25,
            30,50,50,
            100
        };

        private void Awake()
        {
            _panel = (RectTransform)descriptionBar.parent;
            descriptionBar.gameObject.SetActive(false);
            if (DataManager.TryLoad(out RogueLiteData data))
                CalculateBonus(data);
        }

        private void CalculateBonus(RogueLiteData data)
        {
            gameData.chainPoint = data.ChainPoint;
            gameData.addHp = 0;
            gameData.addDamage = 0;
            gameData.addCost = 0;
            gameData.addChain = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (data.Nodes == null || i >= data.Nodes.Length || !data.Nodes[i])
                {
                    nodes[i].SetEnable(false);
                    continue;
                }
                if (i == 2 || i == 5 || i == 8)
                    gameData.addHp += 15;
                if (i == 9)
                    gameData.addHp += 20;

                if (i == 1)
                    gameData.addDamage += 2;
                if (i == 4 || i == 7 || i == 10 || i == 11)
                    gameData.addDamage += 1;

                if (i == 0 || i == 3 || i == 6)
                    gameData.addCost += 1;

                if (i == 12)
                    gameData.addChain += 1;

                nodes[i].SetEnable(true);
            }
            chainPointText.SetText($"보유 파편  {data.ChainPoint}");
        }

        public void Show(UpgradeHover level)
        {
            if (!isActiveAndEnabled || level == _hoveredLevel)
                return;

            int index = Array.IndexOf(nodes, level);
            if (index < 0 || index >= descriptions.Count)
                return;

            _scaleTween?.Kill();
            _hoveredLevel = level;
            // 무엇을 얻는지와 함께 비용(또는 이미 얻었는지)을 같이 보여 준다
            DataManager.TryLoad(out RogueLiteData data);
            bool owned = data.Nodes != null && index < data.Nodes.Length && data.Nodes[index];
            ShowNodeText(index, owned);

            Vector3 scale = descriptionBar.localScale;
            scale.x = 0f;
            descriptionBar.localScale = scale;
            PositionBar(chooseSide: true);
            descriptionBar.gameObject.SetActive(true);
            _scaleTween = descriptionBar.DOScaleX(1f, Duration).SetEase(Ease.Linear);
        }

        public void Hide(UpgradeHover level)
        {
            if (_hoveredLevel != level)
                return;

            _hoveredLevel = null;
            _scaleTween?.Kill();
            _scaleTween = descriptionBar.DOScaleX(0f, Duration).SetEase(Ease.Linear)
                .OnComplete(() => descriptionBar.gameObject.SetActive(false));
            descriptionText.SetText("");
        }

        public void TryEnableNode(UpgradeHover hover)
        {
            int index = Array.IndexOf(nodes, hover);
            if (index < 0 || index >= _needCosts.Length) return;
            if (!DataManager.TryLoad(out RogueLiteData data) || data.Nodes == null || index >= data.Nodes.Length)
            {
                RejectNode("승천 정보를 불러올 수 없습니다.");
                return;
            }
            if (data.Nodes[index])
            {
                RejectNode("이미 활성화된 노드입니다.");
                return;
            }

            int cost = _needCosts[index];
            if (data.ChainPoint < cost)
            {
                RejectNode($"파편이 부족합니다. (필요 파편 : {cost - data.ChainPoint})");
                return;
            }

            data.ChainPoint -= cost;
            data.Nodes[index] = true;
            if (!DataManager.TrySave(data))
            {
                RejectNode("승천 정보를 저장할 수 없습니다.");
                return;
            }

            CalculateBonus(data);
            if (_hoveredLevel == hover)
                ShowNodeText(index, true);
            SeizeAudio.Instance?.PlayAscensionUnlock();
        }

        private void ShowNodeText(int index, bool owned)
        {
            descriptionText.text = owned
                ? $"{descriptions[index]}\n<size=80%><color=#AAAAAA>획득함</color></size>"
                : $"{descriptions[index]}\n<size=80%><color=#F55>필요 파편 {_needCosts[index]}</color></size>";
        }

        private void RejectNode(string message)
        {
            SeizeAudio.Instance?.PlayAscensionDenied();
            NotifyTexts(message);
        }

        // 승천 초기화: 얻은 노드를 모두 해제하고 쓴 파편을 돌려준다
        public void ResetAllNodes()
        {
            if (!DataManager.TryLoad(out RogueLiteData data) || data.Nodes == null)
            {
                NotifyTexts("승천 정보를 불러올 수 없습니다.");
                return;
            }
            int refund = 0;
            for (int i = 0; i < data.Nodes.Length && i < _needCosts.Length; i++)
            {
                if (!data.Nodes[i]) continue;
                refund += _needCosts[i];
                data.Nodes[i] = false;
            }

            if (refund == 0)
            {
                NotifyTexts("초기화할 승천 노드가 없습니다.");
                return;
            }

            data.ChainPoint += refund;
            if (!DataManager.TrySave(data))
            {
                NotifyTexts("승천 정보를 저장할 수 없습니다.");
                return;
            }
            CalculateBonus(data);
            NotifyTexts($"승천 초기화 완료. (파편 {refund} 반환)");
        }

        private void LateUpdate()
        {
            if (_hoveredLevel != null)
                PositionBar(chooseSide: false);
        }

        private void OnDisable()
        {
            _scaleTween?.Kill();
            _hoveredLevel = null;
            descriptionBar.gameObject.SetActive(false);
        }

        private void PositionBar(bool chooseSide)
        {
            _hoveredLevel.rect.GetWorldCorners(_cardCorners);
            float cardLeft = float.PositiveInfinity;
            float cardRight = float.NegativeInfinity;
            foreach (Vector3 corner in _cardCorners)
            {
                float x = _panel.InverseTransformPoint(corner).x;
                cardLeft = Mathf.Min(cardLeft, x);
                cardRight = Mathf.Max(cardRight, x);
            }

            Rect panelRect = _panel.rect;
            float width = descriptionBar.rect.width;
            float rightStart = cardRight + Gap;
            float leftStart = cardLeft - Gap;
            float rightSpace = panelRect.xMax - rightStart;
            float leftSpace = leftStart - panelRect.xMin;
            if (chooseSide || (_opensToRight ? rightSpace : leftSpace) < width)
            {
                _opensToRight = rightSpace >= width || rightSpace >= leftSpace;
                descriptionBar.pivot = new Vector2(_opensToRight ? 0f : 1f, 0.5f);
            }

            float xPosition = _opensToRight
                ? Mathf.Min(rightStart, panelRect.xMax - width)
                : Mathf.Max(leftStart, panelRect.xMin + width);
            Vector3 center = _hoveredLevel.rect.TransformPoint(_hoveredLevel.rect.rect.center);
            float yPosition = _panel.InverseTransformPoint(center).y;
            descriptionBar.localPosition = new Vector3(xPosition, yPosition, 0f);
        }

        Sequence notifySeq;
        private void NotifyTexts(string content)
        {
            notifyText.SetText(content);
            notifySeq?.Kill();
            notifyText.transform.localScale = Vector3.zero;
            notifySeq = DOTween.Sequence();
            notifySeq.Append(notifyText.DOFade(1f, 0.25f));
            notifySeq.Join(notifyText.transform.DOScale(Vector3.one, 0.25f));
            notifySeq.AppendInterval(1.5f);
            notifySeq.Append(notifyText.DOFade(0f, 0.5f));
        }
    }
}
