using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public class SeizeButton : MonoBehaviour
    {
        [SerializeField] private List<RectTransform> seizeChains;

        private void Start()
        {
            foreach (RectTransform chain in seizeChains)
            {
                chain.gameObject.SetActive(false);
            }
        }
        public void Click()
        {
            if (!SeizeMainManager.Instance.CanInteract()) return;
            SeizeMainManager.Instance.InteractSkill().Forget();
        }

        public void SeizeChangeMode()
        {

            if (SeizeMainManager.Instance.CurrentEnable)
            {
                foreach (RectTransform chain in seizeChains)
                {
                    float originSize = chain.sizeDelta.y;
                    chain.sizeDelta = new Vector2(chain.sizeDelta.x, 0);
                    chain.gameObject.SetActive(true);
                    chain.DOSizeDelta(new Vector2(chain.sizeDelta.x, originSize), 0.2f).SetEase(Ease.InQuad);
                }
            }
            else
            {
                foreach (RectTransform chain in seizeChains)
                {
                    float originSize = chain.sizeDelta.y;
                    chain.DOSizeDelta(new Vector2(chain.sizeDelta.x, 0), 0.2f).SetEase(Ease.OutSine).OnComplete(() =>
                        {
                            chain.sizeDelta = new Vector2(chain.sizeDelta.x, originSize);
                            chain.gameObject.SetActive(false);
                        });
                }
            }
        }
    }
}