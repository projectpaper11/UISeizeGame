using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public class SeizeButton : MonoBehaviour
    {
        public void Click()
        {
            SeizeMainManager.Instance.InteractSkill().Forget();
        }
    }
}