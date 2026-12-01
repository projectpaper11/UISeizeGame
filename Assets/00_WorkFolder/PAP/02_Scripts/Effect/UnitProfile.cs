using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class UnitProfile : MonoBehaviour
    {
        [SerializeField] private List<SpriteRenderer> sprites;

        internal SpriteRenderer PortraitRenderer => sprites != null && sprites.Count > 0 ? sprites[0] : null;

        public Sprite PortraitSprite => PortraitRenderer ? PortraitRenderer.sprite : null;

        private int _currentIndex = 0;
        private Vector3 localOriginPos;
        private Vector3 localNewPos;

        private void Start()
        {
            localOriginPos = transform.localPosition;
            localNewPos = transform.localPosition + new Vector3(0, 0.1f, 0);
        }

        public void ChangeSprite(int index)
        {
            if (sprites.Count <= 0) return;
            sprites[_currentIndex]?.DOFade(0f, 0.3f);
            _currentIndex = Mathf.Min(index, sprites.Count-1);
            sprites[_currentIndex]?.DOFade(1f, 0.3f);
        }

        public void ShadowSprite()
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                if (sprite != null)
                    sprite.DOColor(new Color(0, 0, 0, 1), 0.1f).SetLink(sprite.gameObject);
            }
        }
        
        public void Initialize(List<SpriteRenderer> targetSprites)
        {
            sprites = targetSprites;
            
            for (int i = 0; i < targetSprites.Count; i++)
            {
                if (i == 0)
                {
                    targetSprites[i].DOFade(1f, 0f);
                }
                else
                {
                    targetSprites[i].DOFade(0f, 0f);
                }
            }
        }
        
        public void KnockbackProfile()
        {
            Sequence seq =  DOTween.Sequence().SetLink(gameObject);
            seq.Append(transform.DOLocalMove(localNewPos, 0.1f));
            seq.Join(transform.DOScale(new Vector3(1.06f, 0.88f,1f), 0.1f));
            seq.Append(transform.DOLocalMove(localOriginPos, 0.1f));
            seq.Join(transform.DOScale(Vector3.one, 0.1f));
        }
    }
}
