using MoreMountains.Feedbacks;

namespace _00_WorkFolder.PAP._02_Scripts.Commands
{
    public struct HitInfo
    {
        public Unit.Unit target;
        public float damage;
        public float delay;
        public MMF_Player vfx;

        public HitInfo(Unit.Unit t, float d, float delay, MMF_Player vfx)
        {
            target = t;
            damage = d;
            this.delay = delay;
            this.vfx = vfx;
        }
        
        
    }
}