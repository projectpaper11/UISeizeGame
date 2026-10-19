using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.Passive
{
    public readonly struct PassiveSelectSpawnRequest
    {
        public readonly Transform trm;
        public readonly List<PassiveInstance> instance;
        public readonly Vector3 position;

        public PassiveSelectSpawnRequest(Transform trm, List<PassiveInstance> inst, Vector3 pos)
        {
            this.trm = trm;
            instance = inst;
            position = pos;
        }
    }
}
