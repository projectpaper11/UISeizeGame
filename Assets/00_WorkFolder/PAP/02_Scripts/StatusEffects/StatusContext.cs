using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Commands;

namespace _00_WorkFolder.PAP._02_Scripts.StatusEffects
{
    public struct StatusContext
    {
        public Unit.Unit Sender;
        public Unit.Unit Owner;
        public StatusInstance Instance;
        public List<HitInfo> Infos;
        public int Damage;
    }
}