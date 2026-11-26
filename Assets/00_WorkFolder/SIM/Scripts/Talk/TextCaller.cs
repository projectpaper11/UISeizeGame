using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TextCaller : MonoBehaviour
{
    [SerializeField] private TextController talk;
    [SerializeField] private List<TalkSO> texts = new List<TalkSO>();

    public void Begin(string talkName)
    {
        if (string.IsNullOrWhiteSpace(talkName)) return;

        TalkSO match = null;

        foreach (TalkSO textData in texts)
        {
            if (textData == null || textData.talkName != talkName) continue;

            if (match != null && match != textData)
            {
                return;
            }

            match = textData;
        }

        if (match == null)
        {
            return;
        }

        talk.Begin(match);
    }
}