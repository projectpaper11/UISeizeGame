using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class UnitProfile : MonoBehaviour
    {
        [SerializeField] private List<SpriteRenderer> sprites;

        private int _currentIndex = 0;
        public void ChangeSprite(int index)
        {
            sprites[_currentIndex]?.DOFade(0f, 0.3f);
            _currentIndex = index;
            sprites[_currentIndex]?.DOFade(1f, 0.3f);
        }

        public void ShadowSprite()
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                sprite.DOColor(new Color(0, 0, 0, 1), 0.1f);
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
    }
}