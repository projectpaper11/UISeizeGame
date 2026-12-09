using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Paper : DeskItem, IFlipable
{
    private readonly List<string> sides = new List<string>
    {
        "이쪽이 앞면입니다.",
        "이쪽이 앞면입니다."
    };

    private int currentSide;
    private string savePath;
    
    private Action<IFlipable> onFlip;

    private void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "paper.txt");
        currentSide = LoadSide();

        onFlip = item =>
        {
            item.Flip();
            SaveSide();
        };
    }

    public void Flip()
    {
        currentSide = 1 - currentSide;
    }

    public override string Read()
    {
        return sides[currentSide];
    }

    private void OnGUI()
    {
        float x = (Screen.width - 240f) / 2f;
        float y = (Screen.height - 100f) / 2f;

        GUI.Box(new Rect(x, y, 240f, 45f), Read());

        if (GUI.Button(new Rect(x, y + 55f, 240f, 45f), "종이 뒤집기"))
        {
            onFlip(this);
        }
    }

    private int LoadSide()
    {
        try
        {
            string saved = File.ReadAllText(savePath).Trim();
            return saved == "1" ? 1 : 0;
        }
        catch (FileNotFoundException)
        {
            return 0;
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("저장 기록을 읽을 수 없습니다. " + e.Message);
            return 0;
        }
    }

    private void SaveSide()
    {
        try
        {
            File.WriteAllText(savePath, currentSide.ToString());
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning("면 번호를 저장할 수 없습니다. " + e.Message);
        }
    }
}