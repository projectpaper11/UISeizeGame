using Cysharp.Threading.Tasks;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public abstract class PresentAction
    {
        public abstract UniTask Play(SequenceManager sequence);
        public override string ToString() => GetType().Name;
    }
}