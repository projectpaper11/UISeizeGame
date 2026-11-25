using TMPro;
using UnityEngine;

public class TalkText : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(1)] private float lettersPerSecond = 24f;

    public bool Typing { get; private set; }

    private int count;
    private float revealed;

    public void Hide()
    {
        Typing = false;
        gameObject.SetActive(false);
    }

    public void ShowLine(TalkSO.Speaker speaker, string text)
    {
        gameObject.SetActive(true);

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