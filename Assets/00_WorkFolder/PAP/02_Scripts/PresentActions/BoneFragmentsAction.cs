using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    internal sealed class BoneFragmentsAction : PresentAction
    {
        private readonly Sprite _sprite;
        private readonly Vector3 _origin;
        private readonly Vector3[] _destinations;
        private readonly float _duration;

        public BoneFragmentsAction(Sprite sprite, Vector3 origin, Vector3[] destinations, float duration = 0.27f)
        {
            _sprite = sprite;
            _origin = origin;
            _destinations = destinations;
            _duration = duration;
        }

        public override async UniTask Play(SequenceManager sequence)
        {
            if (!_sprite || _destinations.Length == 0)
                return;

            var root = new GameObject("Bone Fragments");
            try
            {
                var motion = DOTween.Sequence().SetLink(root);
                Vector3 start = _origin + Vector3.up * 0.55f;
                foreach (Vector3 destination in _destinations)
                {
                    for (int index = 0; index < 3; index++)
                    {
                        var shard = new GameObject("Bone Fragment", typeof(SpriteRenderer));
                        shard.transform.SetParent(root.transform, false);
                        shard.transform.position = start;
                        shard.transform.localScale = Vector3.one * (0.62f - 0.12f * index);
                        var renderer = shard.GetComponent<SpriteRenderer>();
                        renderer.sprite = _sprite;
                        renderer.sortingLayerName = "Effect";

                        Vector3 end = destination + Vector3.up * (0.65f + 0.20f * index);
                        Vector3 peak = Vector3.Lerp(start, end, 0.5f) + Vector3.up * (0.6f + 0.38f * index);
                        float delay = 0.028f * index;
                        float duration = _duration - delay;
                        _ = motion.Insert(delay, shard.transform.DOPath(new[] { peak, end }, duration, PathType.CatmullRom)
                            .SetEase(Ease.InQuad));
                        _ = motion.Insert(delay, shard.transform.DORotate(new Vector3(0, 0, 140f + 70f * index), duration));
                        _ = motion.Insert(_duration - 0.055f, renderer.DOFade(0f, 0.055f));
                    }
                }

                await motion.ToUniTask();
            }
            finally
            {
                if (root) Object.Destroy(root);
            }
        }
    }
}
