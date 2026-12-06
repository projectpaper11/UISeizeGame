using System;
using _00_WorkFolder.KJS._00.Scripts.AudioManager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.KJS._00.Scripts.Button_Sound
{
    public class ButtonSound : MonoBehaviour , IPointerEnterHandler, IPointerClickHandler
    {
        
        [Header("HoverSetting")] 
        public bool playOnHover;
        public float hoverPitch = 1.0f;
        public float hoverVolume = 1.0f;
        
        [Header("ClickSetting")]
        public bool playOnClick;
        public float clickPitch = 1.0f;
        public float clickVolume = 1.0f;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (playOnHover)
            {
                SfxData sfx = new SfxData()
                {
                    SfxName = "UI_Hover",
                    Pitch = hoverPitch,
                    Volume = hoverVolume,
                    
                };
                AudioManager.AudioManager.Instance.PlaySFX(sfx);
            }
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (playOnClick)
            {
                SfxData sfx = new SfxData()
                {
                    SfxName = "UI_Click",
                    Pitch = clickPitch,
                    Volume = clickVolume,
                    
                };
                AudioManager.AudioManager.Instance.PlaySFX(sfx);
            }
        }
    }
}
