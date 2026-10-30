using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class PassiveDescriptionClick : MonoBehaviour, IPointerClickHandler
    {
        public event Action<string, string> OnLinkClicked;
        
        TextMeshProUGUI _tmp;

        private void Awake() => _tmp = GetComponent<TextMeshProUGUI>();


        public void OnPointerClick(PointerEventData eventData)
        {
            Camera cam = _tmp.canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null : eventData.pressEventCamera;
            
            int idx = TMP_TextUtilities.FindIntersectingLink(_tmp, eventData.position, cam);
            if (idx == -1)
            {
                OnLinkClicked?.Invoke(null,null);
                return;
            }
            
            TMP_LinkInfo info = _tmp.textInfo.linkInfo[idx];
            OnLinkClicked?.Invoke(info.GetLinkID(), info.GetLinkText());
        }
    }
}