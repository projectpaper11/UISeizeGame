using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect.Units
{
    public class FinalBossOpenEvents : MonoBehaviour
    {
        [SerializeField] private MMF_Player burstFeedback;

        public void OnWingBurst()
        {
            if (burstFeedback)
                burstFeedback.PlayFeedbacks();
        }
    }
}
