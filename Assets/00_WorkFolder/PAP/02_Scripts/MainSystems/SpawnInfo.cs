using System;
using System.Numerics;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.Unit;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    [Serializable]
    public class SpawnInfo
    {
        public UnitDataSO data;
        public UnitView prefab;
        public Team team;
        public Vector3 position;
    }
}