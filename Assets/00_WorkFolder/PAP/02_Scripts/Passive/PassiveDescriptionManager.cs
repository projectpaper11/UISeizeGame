using _00_WorkFolder.KJS._00.Scripts;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Passive
{
    public class PassiveDescriptionManager : MonoBehaviour
    {
        [field: SerializeField] public CharacterDetailPanel DetailPanel { get; private set; }
        
        public static PassiveDescriptionManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }
    }
}