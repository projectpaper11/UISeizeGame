using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TextController : MonoBehaviour
{
    [SerializeField] private TalkText view;

    private readonly Queue<TalkSO> pending = new Queue<TalkSO>();
    private TalkSO active;
    private int index;
    private int openedFrame;

    private void Awake()
    {
        if (active == null)
        {
            view.Hide();
        }
    }

    private void Update()
    {
        if (active == null || Time.frameCount == openedFrame) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            Advance();
        }
    }

    public void Begin(TalkSO textData)
    {
        if (textData == null || textData.lines.Count == 0) return;

        pending.Enqueue(textData);

        if (active == null)
        {
            PlayNextTalk();
        }
    }

    private void PlayNextTalk()
    {
        if (pending.Count == 0)
        {
            active = null;
            view.Hide();
            return;
        }

        active = pending.Dequeue();
        openedFrame = Time.frameCount;
        index = 0;
        Display();
    }

    private void Advance()
    {
        if (view.Typing)
        {
            view.RevealAll();
            return;
        }

        index++;

        if (index < active.lines.Count)
        {
            Display();
        }
        else
        {
            PlayNextTalk();
        }
    }

    private void Display()
    {
        TalkSO.Line line = active.lines[index];
        TalkSO.Speaker speaker = active.speakers.Find(s => s.id == line.speakerId);

        if (speaker == null)
        {
            Debug.LogError(
                $"대사 {index + 1}번째 줄의 화자 ID '{line.speakerId}'를 확인하세요.",
                active
            );
            PlayNextTalk();
            return;
        }

        view.ShowLine(speaker, line.text);
    }
}