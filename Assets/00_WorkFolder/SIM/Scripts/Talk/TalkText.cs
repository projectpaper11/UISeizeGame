using DG.Tweening;
using TMPro;
using UnityEngine;

public class TalkText : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(1)] private float lettersPerSecond = 24f;
    [SerializeField] private float tweenDuration = 0.25f;

    public bool Typing { get; private set; }

    private int count;
    private float revealed;

    private void Awake()
    {
        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }

    public void Hide()
    {
        Typing = false;
        transform.DOScale(Vector3.zero, tweenDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() => {
                gameObject.SetActive(false);
            });
    }

    public void ShowLine(TalkSO.Speaker speaker, string text)
    {
        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
        transform.DOScale(Vector3.one, tweenDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);

        nameText.text = speaker.displayName;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate();

        count = dialogueText.textInfo.characterCount;
        revealed = Mathf.Min(1, count);
        dialogueText.maxVisibleCharacters = (int)revealed;
        Typing = revealed < count;
    }

    private void Update()
    {
        if (!Typing) return;

        revealed = Mathf.Min(count, revealed + Time.unscaledDeltaTime * lettersPerSecond);
        dialogueText.maxVisibleCharacters = (int)revealed;
        Typing = revealed < count;
    }

    public void RevealAll()
    {
        dialogueText.maxVisibleCharacters = count;
        Typing = false;
    }
}