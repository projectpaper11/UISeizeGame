
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts
{
    public static class NotifyTexts
    {
        public static string[] MaxSkillNotify =
        {
            "그렇게 할 수 없습니다.",
            "이미 충분합니다.",
            "하나를 가지려면 하나를 부숴야합니다.",
            "가진 스킬중 하나를 없애야합니다.",
            "욕심이 너무 많습니다."
        };
        
        public static string[] MaxUnitNotify =
        {
            "그렇게 할 수 없습니다.",
            "필드에 자리가 없습니다."
        };

        public static string[] MaxSummonNotify =
        {
            "더 부를 수 없습니다.",
            "소환물은 최대 2기까지입니다."
        };

        public static string[] StuntNotify =
        {
            "몸이 움직이지 않습니다.",
            "지금은 행동할 수 없습니다."
        };


        public static string[] NoBigCostNotify =
        {
            "가질 수 없습니다.",
            "사슬이 부족합니다."
        };

        public static string RandomRollStrings(string[] targetString)
        {
            return targetString[Random.Range(0, targetString.Length)];
        }
    }
}