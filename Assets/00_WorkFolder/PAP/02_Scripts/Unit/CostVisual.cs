using System;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class CostVisual : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer inside;
        [SerializeField] private SpriteRenderer outside;
        private bool isCharge;
        private bool isRot;

        private void Update()
        {
            if (isRot)
            {
                outside.transform.rotation *= Quaternion.Euler(0, 0, -100f * Time.deltaTime);
            }
        }

        public void Charge()
        {
            if (isCharge) return;
            isCharge = true;
            inside.transform.localScale = new Vector3(6,6,6);
            inside.transform.DOScale(Vector3.one,0.5f);
            inside.DOColor(new Color(1f, 1f, 0.5f,1f), 0.2f);
        }

        public void NeedCost()
        {
            if (isRot) return;
            isRot = true;
            inside.DOKill();
            inside.DOColor(new Color(1f, 0.24f, 0.27f), 0.12f);
        }
        
        public void UnNeedCost()
        {
            if (!isRot) return;
            isRot = false;
            inside.DOKill();
            inside.DOColor(new Color(1f, 1f, 0.5f,1f), 0.2f);
            outside.transform.DORotate(Vector2.zero, 0.2f,RotateMode.FastBeyond360);
        }

        public void Use()
        {
            if (!isCharge) return;
            isCharge = false;
            inside.DOKill();
            inside.transform.DOScale(new Vector3(6,6,6),0.5f).OnComplete(()=> inside.transform.localScale = Vector3.one);
           inside.DOFade(0f, 0.5f); 
        }

        public void EnableCost()
        {
            outside.DOFade(1f,0.2f);
            inside.DOColor(new Color(1f, 1f, 0.5f,0f), 0.2f);
        }

        public void DisableCost()
        {
            inside.DOFade(0f,0.2f);
            outside.DOFade(0f,0.2f);
        }
    }
}
