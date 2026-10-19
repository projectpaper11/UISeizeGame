using FancyScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class FocusCell : FancyCell<ItemData, Context>
    {
        [SerializeField] TMP_Text message;
        [SerializeField] Image image;
        [SerializeField] Button button;

        [Header("Layout")]
        [Tooltip("position 0~1 이 차지하는 세로 픽셀. 보통 ScrollView 높이와 같게")]
        [SerializeField] float spacing = 360f;
        [Tooltip("중앙(포커스) 셀이 오른쪽으로 튀어나오는 양")]
        [SerializeField] float focusOffsetX = 30f;

        [Header("Color")]
        [SerializeField] Color normalColor = new Color32(0x8C, 0x8C, 0x8C, 0xFF);
        [SerializeField] Color selectedColor = new Color32(0x2E, 0x96, 0x92, 0xFF);

        RectTransform rect;

        public override void Initialize()
        {
            rect = (RectTransform)transform;
            button.onClick.AddListener(() => Context.OnCellClicked?.Invoke(Index));
        }

        public override void UpdateContent(ItemData data)
        {
            message.text = data.Message;
            image.color = Context.SelectedIndex == Index ? selectedColor : normalColor;
        }

        public override void UpdatePosition(float position)
        {
            float d = Mathf.Clamp01(Mathf.Abs(position - 0.5f) * 2f); // 중앙 0 ~ 끝 1
            float t = 1f - d;

            float x = focusOffsetX * t * t;           // 중앙일수록 오른쪽으로
            float y = (0.5f - position) * spacing;    // 세로 배치

            rect.anchoredPosition = new Vector2(x, y);
        }
    }
}