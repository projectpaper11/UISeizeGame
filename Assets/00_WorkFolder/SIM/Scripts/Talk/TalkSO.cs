using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "talk/text")]
public class TalkSO : ScriptableObject
{
    public string talkName;

    [Serializable]
    public class Speaker
    {
        public string id;
        public string displayName;
    }

    [Serializable]
    public class Line
    {
        public string speakerId;

        [TextArea(2, 5)]
        public string text;
    }

    public List<Speaker> speakers = new List<Speaker>();
    public List<Line> lines = new List<Line>();
}