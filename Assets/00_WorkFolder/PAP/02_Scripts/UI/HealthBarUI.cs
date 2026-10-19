using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class HealthBarUI : MonoBehaviour
    {
        private MaterialPropertyBlock _mpb;
        private static readonly int _fillAmountHash = Shader.PropertyToID("_FillAmount");
        [SerializeField] private SpriteRenderer healthFill;
        [SerializeField] private SpriteRenderer healthFade;
        [SerializeField] private TextMeshPro healthText;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
        }

        public void ChangeFillBar(float value, int health)
        {
            healthText.SetText(health.ToString());
            healthFill.GetPropertyBlock(_mpb);
            float targetValue = _mpb.GetFloat(_fillAmountHash);
            _mpb.SetFloat(_fillAmountHash, value);
            healthFill.SetPropertyBlock(_mpb);
            DOTween.To(() => targetValue, x =>
            {
                targetValue = x;
                healthFade.GetPropertyBlock(_mpb);
                _mpb.SetFloat(_fillAmountHash, targetValue);
                healthFade.SetPropertyBlock(_mpb);
            }, value, 0.5f).SetEase(Ease.InSine);
        }
    }
}