using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public sealed partial class MariaBattleVfx
    {
        private static readonly Color SigilGold = new(1f, 0.72f, 0.22f);
        private static readonly Color SigilLight = new(1f, 0.94f, 0.77f);
        private FinalBossRig finalBossRig;

        private sealed class FinalBossRig
        {
            internal readonly Transform Backlight;
            internal readonly Transform Halo;
            internal readonly Transform LanceHand;
            internal readonly Transform Sigil;
            internal readonly Transform[] Wings;

            internal FinalBossRig(Transform model)
            {
                Backlight = model.Find("pelvis/backlight");
                Halo = model.Find("pelvis/torso/head/hair/halo");
                LanceHand = model.Find("pelvis/torso/rightshoulder/rightarm_1");
                foreach (var sprite in model.GetComponentsInChildren<SpriteRenderer>())
                    if (sprite.name == "MagicCirce")
                    {
                        Sigil = sprite.transform;
                        break;
                    }

                var torso = model.Find("pelvis/torso");
                Wings = new Transform[6];
                if (!torso) return;

                Wings[0] = torso.Find("leftupperwing1/leftuppewing2");
                Wings[1] = torso.Find("leftmiddlewing1/leftmiddlewing2");
                Wings[2] = torso.Find("leftlowerwing1/leftlowerwing2");
                Wings[3] = torso.Find("rightlowerwing1/rightlowerwing2");
                Wings[4] = torso.Find("rightmiddlewing1/rightmiddlewing2");
                Wings[5] = torso.Find("rightupperwing1/rightupperwing2");
            }
        }

        private Vector2 BossMount(Transform bone, Vector2 fallback) =>
            bone ? (Vector2)transform.InverseTransformPoint(bone.position) : fallback;

        private Vector2 BossWing(int index, Vector2 fallback)
        {
            var wing = finalBossRig.Wings[index];
            return wing ? (Vector2)transform.InverseTransformPoint(wing.TransformPoint(Vector3.right * 0.72f)) : fallback;
        }

        private static readonly Color Ember = new(1f, 0.29f, 0.17f);
        private static readonly Color Amber = new(1f, 0.55f, 0.08f);

        private void BrightProjectile(Vector2 center, Vector2 axis, Vector2 size, float opacity)
        {
            Stamp(center + Perp(axis) * 0.075f, axis, size * 1.16f, Alpha(Ink, opacity * 0.95f), Paint.BrushMask);
            Stamp(center, axis, size * 1.07f, Alpha(Amber, opacity * 0.94f), Paint.BrushMask, 1.20f);
            Stamp(center, axis, size, Alpha(White, opacity), Paint.Brush, 1.17f);
        }

        private const float EndOfBirthRelease = 1.10f / 1.55f;

        private void PlayAwakenedBeat(float t)
        {
            if (cue != Cue.EndOfBirth || releaseRumble || t < EndOfBirthRelease) return;
            releaseRumble = true;
            MariaCameraImpact.Trigger(new Vector2(0.28f, -0.94f), 0.52f, 2.4f);
        }

        private void DrawDawnSpear(float t)
        {
            var palm = finalBossRig?.LanceHand
                ? (Vector2)transform.InverseTransformPoint(finalBossRig.LanceHand.TransformPoint(Vector3.right * 0.9f))
                : Vector2.zero;
            float side = finalBossRig != null || target.x < 0.1f ? 1f : -1f;
            var release = palm + new Vector2(1.52f * side, 0.59f);
            var aim = (target - release).normalized;
            if (aim.sqrMagnitude < 0.01f) aim = Vector2.down;

            float gather = EaseOut(Window(t, 0.015f, 0.34f));
            float flight = EaseIn(Window(t, 0.35f, 0.80f), 1.55f);
            float fade = gather * Fade(t, 0.84f);
            var tip = Vector2.Lerp(release, target, flight) + aim * (1.62f * Window(t, 0.80f, 1f));
            var width = new Vector2(5.55f, 1.88f) * (0.71f + gather * 0.29f);
            var center = tip - aim * (width.x * 0.47f);

            // The spear is a single moving object. A separate trail exposes its travel after it leaves the hand.
            if (flight > 0.005f)
            {
                Vector2 Trail(float u) => Vector2.Lerp(release - aim * 1.22f, tip, u);
                BrushPath(Trail, 0f, 1f, 0.73f, Alpha(Amber, fade * flight * 0.86f), 1.27f);
                BrushPath(Trail, 0.08f, 1f, 0.36f, Alpha(SigilLight, fade * flight), 1.43f);
            }

            float launch = Window(t, 0.24f, 0.35f) * (1f - Window(t, 0.36f, 0.62f));
            var aperture = new Vector2(1.54f, 2.2f) * (0.64f + gather * 0.52f);
            Stamp(release, aim, aperture, Alpha(SigilGold, launch), Paint.ArtMask, 1.24f);
            BrightProjectile(center, aim, width, fade);
            Spray(tip, Window(t, 0.61f, 1f), 23, 2.01f, 0.49f, aim, 0.80f);
        }

        private void DrawDawnPierce(float t)
        {
            float push = EaseOut(t);
            float fade = Fade(t, 0.25f);
            float flash = 1f - Window(t, 0.03f, 0.32f);
            var rise = Vector2.up * (0.16f + push * 0.73f);
            var wave = new Vector2(2.8f + 3.0f * push, 2.2f + 2.26f * push);
            Stamp(rise, Axis(-0.14f + push * 0.35f), wave, Alpha(SigilGold, fade * 0.91f), Paint.ArtMask, 1.23f);
            var edge = Axis(0.14f);
            Streak(rise, edge, 2.11f + push * 0.84f, 0.26f, Alpha(White, flash), 1.43f);
            BrightProjectile(rise + Vector2.up * 0.71f, Vector2.up, new Vector2(3.28f + 1.1f * push, 1.61f), fade);
            Spray(rise, t, 34, 3.12f, 0.65f, Vector2.up, 0.71f);
        }

        private void DrawBlackSun(float t)
        {
            float arrive = EaseIn(Window(t, 0.09f, 0.62f), 1.40f);
            var origin = BossMount(finalBossRig?.Halo, Vector2.up);
            var center = Vector2.Lerp(origin, target, arrive);
            var direction = (target - origin).normalized;
            float appear = Window(t, 0.025f, 0.20f);
            float hold = Fade(t, 0.89f);
            float set = EaseOut(Window(t, 0.49f, 0.84f));
            float diameter = 1.25f + set * 3.51f;
            float cross = appear * hold;

            if (arrive > 0.005f && arrive < 0.995f)
            {
                Vector2 Trace(float u) => Vector2.Lerp(origin, center, u);
                BrushPath(Trace, Mathf.Max(0f, 1f - 0.43f / arrive), 1f, 0.54f, Alpha(Ember, cross), 1.33f);
            }

            EclipseDisc(center, diameter * 0.29f, cross * 0.97f);
            var size = new Vector2(diameter, diameter);
            Stamp(center, Axis(0.49f * (1f - set)), size, Alpha(White, cross), Paint.Art, 1.35f);
            Streak(center, direction.sqrMagnitude > 0.01f ? direction : Vector2.up, diameter * 0.52f, 0.12f,
                Alpha(Ember, cross * (1f - set)), 1.29f);
        }

        private void DrawBlackSunMark(float t)
        {
            float lockOn = EaseOut(Window(t, 0f, 0.28f));
            float fade = Fade(t, 0.65f);
            float stamp = Mathf.Clamp01(1f - Window(t, 0.02f, 0.22f));
            float diameter = Mathf.Lerp(5.27f, 3.14f, lockOn);
            var seal = new Vector2(diameter, diameter);
            var ring = Axis(-0.27f * (1f - lockOn));
            EclipseDisc(Vector2.zero, diameter * 0.33f, fade * 0.93f);
            Stamp(Vector2.zero, ring, seal * (1.08f + stamp * 0.43f), Alpha(Ember, stamp * 0.88f), Paint.ArtMask, 1.33f);
            Stamp(Vector2.zero, ring, seal, Alpha(White, fade), Paint.Art, 1.40f);
            Spray(Vector2.zero, t, 23, 2.82f, -0.44f, Vector2.up, 0.64f);
        }

        private const float FallingLightDuration = 0.79f;
        private static int fallingShakes;
        private bool fallingBeatPlayed;

        // Arrive when DamageEffect presents its first (0.26s) or second (0.16s) damage number.
        private float FallingContact => (reverse ? 0.16f : 0.26f) / FallingLightDuration;

        private void PlayFallingBeat(float t)
        {
            if (fallingBeatPlayed || t < FallingContact) return;
            fallingBeatPlayed = true;

            // The all-enemy damage sequence spawns the same two impacts for each receiver.
            int beat = reverse ? 2 : 1;
            if ((fallingShakes & beat) != 0) return;
            fallingShakes |= beat;
            if (reverse)
                MariaCameraImpact.Trigger(new Vector2(-0.34f, -0.49f), 0.29f, 1.85f);
            else
                MariaCameraImpact.Trigger(new Vector2(0.19f, -0.28f), 0.18f, 1.45f);
        }

        private void DrawFallOmen(float t)
        {
            float flare = EaseOut(Window(t, 0.025f, 0.44f));
            float letGo = EaseIn(Window(t, 0.68f, 0.95f), 1.6f);
            float fade = flare * Fade(t, 0.76f);
            var crown = new Vector2(target.x * 0.42f, target.y + 4.7f);
            for (int i = 0; i < 6; i++)
            {
                float lane = i - 2.5f;
                float side = Mathf.Sign(lane);
                var resting = crown + new Vector2(2.19f * lane + 0.81f * side, 0.28f - Mathf.Abs(lane) * 0.23f);
                var source = finalBossRig != null ? BossWing(i, resting) : resting + Vector2.up * 0.8f;
                float travel = EaseOut(Window(t, 0.075f + Mathf.Abs(lane) * 0.037f, 0.62f));
                var center = Vector2.Lerp(source, resting, travel) + Vector2.down * (1.65f * letGo);
                var aim = Rotate(Vector2.down, lane * 0.17f + (1f - travel) * side * 0.29f);
                var wing = new Vector2(2.88f + travel * 0.85f, 1.28f - Mathf.Abs(lane) * 0.095f);
                BrightProjectile(center, aim, wing, fade);
            }
        }

        private void DrawFallingLight(float t)
        {
            float contact = FallingContact;
            float fall = EaseIn(Window(t, 0f, contact), 1.65f);
            float followThrough = EaseOut(Window(t, contact + 0.059f, contact + 0.255f));
            float opacity = Mathf.Lerp(0.83f, 1f, Window(t, 0f, contact * 0.67f)) * Fade(t, contact + 0.18f);
            var ground = Vector2.down * 1.91f;
            int shards = reverse ? 3 : 2;
            for (int i = 0; i < shards; i++)
            {
                float lane = i - (shards - 1) * 0.5f;
                float edge = Mathf.Abs(lane);
                float progress = Mathf.Clamp01((fall - edge * 0.14f) / (1f - edge * 0.14f));
                float tilt = (reverse ? -0.56f : 0.38f) + lane * (reverse ? 0.23f : 0.18f);
                var axis = Rotate(Vector2.down, tilt);
                var landing = ground + new Vector2(lane * 1.55f, edge * 0.28f);
                var tip = landing - axis * ((1f - progress) * (7.7f - edge * 0.75f) - 0.55f * followThrough);
                var feather = new Vector2((reverse ? 6.42f : 5.61f) - edge * 0.65f, (reverse ? 2.70f : 2.02f) - edge * 0.38f);
                var center = tip - axis * (feather.x * 0.45f);
                var trail = center - axis * (1.13f + 0.46f * progress);
                Stamp(trail, axis, feather * new Vector2(1.25f, 0.70f), Alpha(SigilGold, opacity * progress * 0.59f),
                    Paint.BrushMask, 1.29f);
                BrightProjectile(center, axis, feather, opacity);
            }

            if (t >= contact)
                DrawFallingImpact(t, contact, ground);
        }

        private void DrawFallingImpact(float t, float contact, Vector2 ground)
        {
            float time = Window(t, contact, 1f);
            float spread = EaseOut(time);
            float flare = 1f - Window(t, contact, contact + (reverse ? 0.22f : 0.15f));
            float ripple = Fade(time, 0.39f);
            var disk = new Vector2((reverse ? 9.4f : 5.5f) * (0.44f + 0.67f * spread),
                (reverse ? 2.53f : 1.63f) * (0.61f + 0.43f * spread));
            Stamp(ground, Vector2.right, disk * 1.07f, Alpha(Amber, ripple * 0.96f), Paint.ArtMask, 1.20f);
            Stamp(ground + Vector2.up * 0.08f, Axis(-0.09f), disk, Alpha(SigilLight, ripple * 0.89f), Paint.ArtMask, 1.27f);

            for (int side = -1; side <= 1; side += 2)
            {
                var aim = new Vector2(side * 0.91f, reverse ? 0.49f : 0.27f).normalized;
                var center = ground + aim * (0.83f + spread * 2.12f);
                var size = new Vector2((reverse ? 5.01f : 3.56f) * (0.66f + spread * 0.49f), reverse ? 1.16f : 0.73f);
                Stamp(center, aim, size, Alpha(SigilLight, flare), Paint.BrushMask, 1.40f);
            }

            Spray(ground, time, reverse ? 52 : 31, reverse ? 4.60f : 2.85f,
                reverse ? 1.22f : 0.78f, Vector2.up, 0.78f);
        }

        private void DrawEndOfBirth(float t)
        {
            var camera = Camera.main;
            float halfHeight = camera && camera.orthographic ? camera.orthographicSize : 7f;
            var core = BossMount(finalBossRig?.Sigil, BossMount(finalBossRig?.Backlight, Vector2.zero));
            float gather = EaseOut(Window(t, 0.025f, 0.58f));
            float squeeze = EaseIn(Window(t, 0.53f, EndOfBirthRelease), 1.7f);
            float burst = Window(t, EndOfBirthRelease, 1f);

            if (t < EndOfBirthRelease)
            {
                float glow = Window(t, 0.02f, 0.21f);
                float extent = halfHeight * (1.33f + 0.51f * gather - squeeze * 1.23f);
                var size = new Vector2(extent, extent * 0.96f);
                var direction = Axis(-0.31f + t * 1.49f);
                Stamp(core, direction, size * 1.09f, Alpha(Amber, glow * 0.43f), Paint.ArtMask, 1.10f);
                Stamp(core, direction, size, Alpha(White, glow * (0.67f + 0.25f * squeeze)), Paint.Art, 1.18f);
                for (int i = 0; i < 6; i++)
                {
                    var edge = Axis(i * Mathf.PI / 3f + 0.21f);
                    var wing = finalBossRig != null ? BossWing(i, core + edge * extent * 0.5f) : core + edge * extent * 0.5f;
                    var aim = (core - wing).normalized;
                    var point = Vector2.Lerp(wing, core, 0.11f + squeeze * 0.76f);
                    Streak(point, aim, 0.65f + 2.04f * gather, 0.19f + 0.15f * squeeze, Alpha(SigilLight, gather), 1.38f);
                }
                return;
            }

            float spread = EaseOut(burst);
            float fade = Fade(burst, 0.38f);
            var origin = Vector2.Lerp(core, target, spread * 0.46f);
            var wave = new Vector2(halfHeight * (0.80f + 5.22f * spread), halfHeight * (0.63f + 2.20f * spread));
            Stamp(origin, Axis(0.08f), wave * 1.105f, Alpha(Amber, fade * 0.83f), Paint.ArtMask, 1.17f);
            Stamp(origin, Axis(0.08f), wave, Alpha(White, fade), Paint.Art, 1.38f);
            float echo = EaseOut(Window(burst, 0.15f, 0.98f));
            if (echo > 0f)
            {
                var ring = new Vector2(halfHeight * (0.69f + 3.56f * echo), halfHeight * (0.51f + 1.61f * echo));
                Stamp(origin + Vector2.down * 0.82f, Axis(-0.14f), ring, Alpha(SigilLight, fade * (1f - echo * 0.60f)),
                    Paint.Art, 1.21f);
            }

            float flash = 1f - Window(burst, 0.03f, 0.28f);
            for (int i = 0; i < 7; i++)
            {
                var axis = Axis(i * (Mathf.PI * 2f / 7f) + 0.28f);
                var edge = origin + axis * (0.65f + spread * halfHeight * 1.58f);
                Streak(edge, axis, 3.3f + spread * 2.25f, 0.30f, Alpha(SigilLight, flash), 1.43f);
            }
            Spray(origin, burst, 66, halfHeight * 1.89f, 0.64f, Vector2.down, 0.43f);
        }

        private void DrawBirthImpact(float t)
        {
            float release = EaseOut(t);
            float fade = Fade(t, 0.43f);
            var floor = Vector2.down * (0.82f + release * 0.54f);
            var shape = new Vector2(3.64f + 5.12f * release, 2.08f + 1.22f * release);
            Stamp(floor, Axis(0.11f), shape * 1.10f, Alpha(Amber, fade), Paint.ArtMask);
            Stamp(floor, Axis(0.11f), shape, Alpha(White, fade), Paint.Art, 1.36f);
            for (int side = -1; side <= 1; side += 2)
            {
                var aim = new Vector2(side * 0.89f, 0.45f).normalized;
                var edge = floor + aim * (1.03f + release * 2.61f);
                Streak(edge, aim, 3.71f + release * 2.08f, 0.29f, Alpha(SigilLight, fade), 1.49f);
            }
            Spray(floor, t, 49, 4.80f, 1.04f, Vector2.up, 0.71f);
        }

        private void EclipseDisc(Vector2 center, float radius, float opacity)
        {
            const int segments = 40;
            int first = vertices.Count;
            Vertex(center, Vector2.zero, Alpha(Ink, opacity), Paint.Solid, 1f);
            for (int i = 0; i <= segments; i++)
            {
                var edge = center + Axis(i * (Mathf.PI * 2f / segments)) * radius;
                Vertex(edge, Vector2.zero, Alpha(Ink, opacity * 0.86f), Paint.Solid, 1f);
                if (i == 0) continue;
                triangles.Add(first);
                triangles.Add(first + i);
                triangles.Add(first + i + 1);
            }
        }
    }
}
