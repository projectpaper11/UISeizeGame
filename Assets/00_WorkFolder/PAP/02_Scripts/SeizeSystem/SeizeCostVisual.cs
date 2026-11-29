using MoreMountains.Feedbacks;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public enum SeizeCostState
    {
        Full,
        Half,
        None
    }
    public class SeizeCostVisual : MonoBehaviour
    {
        [SerializeField] private GameObject FullObject;
        [SerializeField] private GameObject HalfObject;
        [SerializeField] private GameObject NoneObject;
        [SerializeField] private MMF_Player effectPrefab;

    

        public void ChangeState(SeizeCostState currentState)
        {
            HalfObject.SetActive(false);
            NoneObject.SetActive(false);
            FullObject.SetActive(false);
            switch (currentState)
            {
                case SeizeCostState.Full:
                    FullObject.SetActive(true);
                    break;
                case SeizeCostState.Half:
                    HalfObject.SetActive(true);
                    break;
                case SeizeCostState.None:
                    NoneObject.SetActive(true);
                    break;
            }

            MMF_Player effect = Instantiate(effectPrefab, transform.position, Quaternion.identity);
            effect.PlayFeedbacks();

        }
    }
}
