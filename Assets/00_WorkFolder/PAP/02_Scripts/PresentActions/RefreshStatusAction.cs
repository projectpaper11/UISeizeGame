using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using Cysharp.Threading.Tasks;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    public class RefreshStatusAction : PresentAction
    {
        private StatusFrameView _view;
        private List<StatusInstance> _instances;
        public RefreshStatusAction(StatusFrameView view, List<StatusInstance> instances)
        {
            _view = view;
            _instances = instances.Select(item =>
            {
                StatusInstance inst = new StatusInstance(item.Data, item.owner)
                {
                    Stacks = item.Stacks
                };
                return inst;
            }).ToList();
        }
        public override UniTask Play(SequenceManager sequence)
        {
            _view.Refresh(_instances);
            return UniTask.CompletedTask;
        }
    }
}