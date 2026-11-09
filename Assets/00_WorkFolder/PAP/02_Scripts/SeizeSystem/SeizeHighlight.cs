using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.SeizeSystem
{
    public interface ISeizeHighlightTarget
    {
        bool CanSeizeNow();
        Transform HighlightRoot { get; }
    }

    public static class SeizeHighlight
    {
        private const float BeatScale = 0.07f;
        private const float BeatPeriod = 1.1f; 

        private class Beat
        {
            public Transform Root;
            public Vector3 Base;
            public Vector3 Applied;
        }

        private static readonly HashSet<ISeizeHighlightTarget> Targets = new HashSet<ISeizeHighlightTarget>();
        private static readonly Dictionary<ISeizeHighlightTarget, Beat> Active = new Dictionary<ISeizeHighlightTarget, Beat>();
        private static readonly List<ISeizeHighlightTarget> Buffer = new List<ISeizeHighlightTarget>();

        public static void Register(ISeizeHighlightTarget target) => Targets.Add(target);

        public static void Unregister(ISeizeHighlightTarget target)
        {
            Targets.Remove(target);
            if (Active.Remove(target, out Beat beat)) Restore(beat);
        }

        public static void Tick()
        {
            float amount = HeartBeat(Time.unscaledTime) * BeatScale;

            Buffer.Clear();
            Buffer.AddRange(Targets);
            foreach (ISeizeHighlightTarget target in Buffer)
            {
                if (target is not Object obj || obj == null || target.HighlightRoot == null)
                {
                    Targets.Remove(target);
                    Active.Remove(target);
                    continue;
                }

                bool on = Active.TryGetValue(target, out Beat beat);
                if (!target.CanSeizeNow())
                {
                    if (on) { Restore(beat); Active.Remove(target); }
                    continue;
                }

                if (!on)
                {
                    Transform root = target.HighlightRoot;
                    Active[target] = beat = new Beat { Root = root, Base = root.localScale, Applied = root.localScale };
                }

                Apply(beat, amount);
            }
        }

        public static void ClearAll()
        {
            if (Active.Count == 0) return;
            foreach (Beat beat in Active.Values) Restore(beat);
            Active.Clear();
        }

        private static float HeartBeat(float time)
        {
            float p = Mathf.Repeat(time / BeatPeriod, 1f);
            return Bump(p, 0f) + 0.55f * Bump(p, 0.2f);
        }

        private static float Bump(float p, float start)
        {
            float x = (p - start) / 0.14f;
            return x is > 0f and < 1f ? Mathf.Sin(x * Mathf.PI) : 0f;
        }

        private static void Apply(Beat beat, float amount)
        {
            if (beat.Root == null) return;
            if (beat.Root.localScale != beat.Applied) beat.Base = beat.Root.localScale;
            beat.Applied = beat.Base * (1f + amount);
            beat.Root.localScale = beat.Applied;
        }

        private static void Restore(Beat beat)
        {
            if (beat.Root != null && beat.Root.localScale == beat.Applied) beat.Root.localScale = beat.Base;
        }
    }
}
