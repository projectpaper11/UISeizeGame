using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class CostVisual : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer inside;
        [SerializeField] private SpriteRenderer outside;
        private bool isCharge;

        public void Charge()
        {
            if (isCharge) return;
            isCharge = true;
            inside.transform.localScale = new Vector3(6,6,6);
            inside.transform.DOScale(Vector3.one,0.5f);
            inside.DOFade(1f, 0.5f);
        }

        public void Use()
        {
            if (!isCharge) return;
            isCharge = false;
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