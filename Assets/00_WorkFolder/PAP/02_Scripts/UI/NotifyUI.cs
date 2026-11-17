using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class NotifyUI : MonoBehaviour
    {
        public static NotifyUI Instance;
        
        [SerializeField] private TextMeshProUGUI notifyText;
        private Sequence _notifySeq;

        private void Awake()
        {
            Instance = this;
        }

        public void ShowNotify(string notify, Vector3 worldPosition)
        {
            notifyText.DOFade(0f, 0f);
            notifyText.text = notify;
            notifyText.transform.rotation = Quaternion.identity;
            notifyText.transform.position = Camera.main!.WorldToScreenPoint(worldPosition);
            if (_notifySeq != null)
            {
                _notifySeq.Kill();
            }
            _notifySeq = DOTween.Sequence();
            _notifySeq.Append(notifyText.transform.DOShakeRotation(0.5f,new Vector3(10,10,10)));
            _notifySeq.Join(notifyText.DOFade(1, 0.2f));
            _notifySeq.AppendInterval(1.5f);
            _notifySeq.Append(notifyText.DOFade(0, 0.5f));
            _notifySeq.Play();
        }

        private void OnDestroy()
        {
            _notifySeq?.Kill();
        }
    }
}