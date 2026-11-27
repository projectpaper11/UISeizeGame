using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public sealed partial class MariaBattleVfx
    {
        private FinalBossRig finalBossRig;

        private sealed class FinalBossRig
        {
            internal readonly Transform LanceHand;
            internal readonly Transform Halo;
            internal readonly Transform Sigil;

            internal FinalBossRig(Transform model)
            {
                LanceHand = model.Find("pelvis/torso/rightshoulder/rightarm_1");
                Halo = model.Find("pelvis/torso/head/hair/halo");
                foreach (var sprite in model.GetComponentsInChildren<SpriteRenderer>())
                    if (sprite.name == "MagicCirce")
                    {
                        Sigil = sprite.transform;
                        break;
                    }
            }
        }

        private const float EndOfBirthRelease = 1.10f / 1.55f;

        private void PlayAwakenedBeat(float t)
        {
            if (cue != Cue.EndOfBirth || releaseRumble || t < EndOfBirthRelease) return;
            releaseRumble = true;
            MariaCameraImpact.Trigger(new Vector2(0.37f, -0.98f), 0.52f, 2.4f);
        }

        private void DrawDawnSpear(float t)
        {
            var start = finalBossRig?.LanceHand
                ? (Vector2)transform.InverseTransformPoint(finalBossRig.LanceHand.TransformPoint(Vector3.right * 0.9f))
                : Vector2.zero;
            var aim = target - start;
            var axis = aim.sqrMagnitude > 0.01f ? aim.normalized : Vector2.down;
            float gather = EaseOut(Window(t, 0f, 0.41f));
            float launch = EaseOut(Window(t, 0.38f, 0.80f));
            float glow = gather * Fade(t, 0.57f);
            var origin = start + axis * 0.18f;
            float ring = 0.76f + 1.6f * gather;
            Stamp(origin, Axis(-0.6f + gather * 1.24f), new Vector2(ring, ring * 1.13f),
                Alpha(White, glow), Paint.Art, 1.22f);
            if (launch < 0.01f) return;

            var head = Vector2.Lerp(start, target, launch) + axis * (2.38f * Window(t, 0.80f, 1f));
            float span = Vector2.Distance(start, head);
            float fade = Fade(t, 0.83f);
            var center = (start + head) * 0.5f - axis * 0.40f;
            var shape = new Vector2(span + 0.74f, 1.0f + 0.55f * launch);
            Stamp(center + Perp(axis) * 0.09f, axis, shape * 1.10f, Alpha(Ink, fade * 0.91f), Paint.BrushMask);
            Stamp(center, axis, shape, Alpha(White, fade), Paint.Brush, 1.32f);
            Spray(head, Window(t, 0.60f, 1f), 15, 1.6f, 0.30f, axis, 0.83f);
        }

        private void DrawDawnPierce(float t)
        {
            float kick = EaseOut(Window(t, 0f, 0.71f));
            float fade = Fade(t, 0.33f);
            var center = Vector2.up * (0.25f + 1.35f * kick);
            var length = new Vector2(4.92f + kick * 1.90f, 1.75f - kick * 0.57f);
            Stamp(center + Vector2.left * 0.10f, Vector2.up, length * 1.14f, Alpha(Ink, fade), Paint.BrushMask);
            Stamp(center, Vector2.up, length, Alpha(White, fade), Paint.Brush, 1.35f);
            for (int side = -1; side <= 1; side += 2)
            {
                var shard = center + new Vector2(side * (0.34f + kick * 0.89f), kick * 0.78f);
                Stamp(shard, Rotate(Vector2.up, -side * 0.18f), new Vector2(2.48f, 0.53f),
                    Alpha(Pearl, fade * 0.74f * kick), Paint.Brush, 1.23f);
            }
            Spray(center, t, 25, 2.9f, 0.46f, Vector2.up, 0.94f);
        }

        private void DrawBlackSun(float t)
        {
            float rise = EaseOut(Window(t, 0.02f, 0.52f));
            float draw = Window(t, 0.12f, 0.84f);
            float fade = Fade(t, 0.80f);
            var center = target + Vector2.up * (1.08f - draw * 1.08f);
            float diameter = 1.0f + rise * 3.83f;
            var rotation = Axis(0.12f + draw * 0.92f);
            Stamp(center, rotation, new Vector2(diameter, diameter), Alpha(White, rise * fade), Paint.Art, 1.17f);
            for (int i = 0; i < 3; i++)
            {
                var direction = Axis(draw * 1.72f + i * Mathf.PI * 2f / 3f);
                var point = center + direction * (diameter * (0.85f - 0.55f * draw));
                Stamp(point, -direction, new Vector2(1.85f + draw * 0.72f, 0.62f),
                    Alpha(White, rise * fade * 0.93f), Paint.Brush, 1.19f);
            }
        }

        private void DrawBlackSunMark(float t)
        {
            float stamp = EaseOut(Window(t, 0f, 0.42f));
            float fade = Fade(t, 0.49f);
            float diameter = Mathf.Lerp(4.52f, 2.25f, stamp);
            var oval = new Vector2(diameter, diameter);
            Stamp(Vector2.zero, Axis(1.23f - stamp * 0.69f), oval, Alpha(White, fade), Paint.Art, 1.29f);
            var scratch = new Vector2(2.05f + 1.12f * stamp, 0.71f);
            float scored = Window(t, 0.035f, 0.14f);
            Stamp(Vector2.zero, Axis(0.82f), scratch, Alpha(White, fade * scored), Paint.Brush, 1.24f);
            Stamp(Vector2.zero, Axis(-0.82f), scratch, Alpha(White, fade * scored), Paint.Brush, 1.24f);
            Spray(Vector2.zero, t, 21, 2.25f, -0.42f, Vector2.up, 0.49f);
        }

        private void DrawFallOmen(float t)
        {
            float form = EaseOut(Window(t, 0f, 0.59f));
            float settle = Window(t, 0.36f, 0.85f);
            float fade = form * Fade(t, 0.72f);
            var center = new Vector2(target.x * 0.42f, target.y + 3.5f);
            if (finalBossRig?.Halo)
            {
                float haloHeight = transform.InverseTransformPoint(finalBossRig.Halo.position).y;
                center.y = Mathf.Max(center.y, Mathf.Lerp(target.y, haloHeight, 0.75f));
            }
            for (int i = -3; i <= 3; i++)
            {
                var point = center + new Vector2(i * (0.47f + 1.33f * form),
                    0.25f + Mathf.Abs(i) * 0.34f - settle * 0.72f);
                var down = Rotate(Vector2.down, i * 0.13f);
                Stamp(point, down, new Vector2(1.74f + form * 1.14f, 0.53f),
                    Alpha(White, fade * (1f - Mathf.Abs(i) * 0.075f)), Paint.Brush, 1.31f);
            }
        }

        private void DrawFallingLight(float t)
        {
            float reach = EaseIn(Window(t, 0f, 0.33f), 1.38f);
            float fade = Fade(t, 0.46f);
            float lean = reverse ? -1f : 1f;
            var down = Rotate(Vector2.down, lean * 0.37f);
            for (int i = -1; i <= 1; i++)
            {
                float advance = Mathf.Clamp01(reach - Mathf.Abs(i) * 0.12f);
                var end = new Vector2(i * 1.03f, -0.98f);
                var point = end - down * (5.8f - advance * 6.3f) + new Vector2(i * (1f - advance) * 0.42f, 0f);
                var sliver = new Vector2(i == 0 ? 4.42f : 3.31f, i == 0 ? 1.07f : 0.73f);
                Stamp(point + Vector2.down * 0.11f, down, sliver * 1.10f, Alpha(Ink, fade * 0.92f), Paint.BrushMask);
                Stamp(point, down, sliver, Alpha(White, fade), Paint.Brush, 1.35f);
            }
            Spray(new Vector2(0f, -1.05f), Window(t, 0.23f, 1f), 21, 2.28f, 0.81f, Vector2.up, 0.68f);
        }

        private void DrawEndOfBirth(float t)
        {
            var camera = Camera.main;
            if (!camera || !camera.orthographic) return;
            float depth = transform.position.z - camera.transform.position.z;
            var screenCenter = (Vector2)transform.InverseTransformPoint(camera.ViewportToWorldPoint(new Vector3(0.5f, 0.60f, depth)));
            var start = finalBossRig?.Sigil ? (Vector2)transform.InverseTransformPoint(finalBossRig.Sigil.position) : Vector2.zero;
            var center = Vector2.Lerp(start, screenCenter, EaseOut(Window(t, 0.03f, 0.45f)));
            float halfHeight = camera.orthographicSize;
            float gather = EaseOut(Window(t, 0f, 0.58f));
            float compress = EaseIn(Window(t, 0.51f, EndOfBirthRelease), 1.6f);
            float burst = Window(t, EndOfBirthRelease, 1f);
            float diameter = halfHeight * (0.64f + 1.45f * gather - 1.39f * compress);
            float intact = Window(t, 0.01f, 0.18f) * (1f - Window(burst, 0f, 0.23f));
            var size = new Vector2(diameter, diameter);
            EclipseDisc(center, diameter * 0.37f, intact * 0.82f);
            Stamp(center, Axis(-0.35f + t * 1.80f), size, Alpha(White, intact), Paint.Art, 1.27f);

            for (int i = 0; i < 9 && t < EndOfBirthRelease; i++)
            {
                var radial = Axis(i * Mathf.PI * 2f / 9f + t * 2.84f);
                var point = center + radial * (halfHeight * (1.38f - 0.91f * compress) + (Noise(i, 2) - 0.5f) * 1.47f);
                Stamp(point, -radial, new Vector2(halfHeight * (0.4f + 0.23f * compress), 0.67f),
                    Alpha(White, intact * gather * 0.92f), Paint.Brush, 1.23f);
            }

            if (burst <= 0f) return;
            float spread = EaseOut(burst);
            float after = Fade(burst, 0.31f);
            var echo = new Vector2(halfHeight * (1.25f + spread * 4.31f), halfHeight * (0.92f + spread * 2.32f));
            Stamp(center, Axis(0.06f), echo * 1.08f, Alpha(Ink, after * 0.94f), Paint.ArtMask);
            Stamp(center, Axis(0.06f), echo, Alpha(White, after), Paint.Art, 1.34f);
            Stamp(center + Vector2.down * 1.23f, Axis(-0.16f), echo * 0.75f,
                Alpha(White, after * 0.68f), Paint.ArtMask, 1.15f);
            Spray(center, burst, 62, halfHeight * 1.82f, 0.53f, Vector2.down, 0.29f);
        }

        private void DrawBirthImpact(float t)
        {
            float breakOut = EaseOut(t);
            float fade = Fade(t, 0.40f);
            var center = Vector2.down * (0.84f + 0.42f * breakOut);
            var arc = new Vector2(3.42f + 3.61f * breakOut, 2.38f + 0.74f * breakOut);
            Stamp(center, Axis(0.16f), arc, Alpha(White, fade), Paint.Art, 1.19f);
            for (int side = -1; side <= 1; side += 2)
            {
                var ray = new Vector2(side * 0.90f, 0.44f).normalized;
                var point = center + ray * (0.72f + breakOut * 2.18f);
                Stamp(point, ray, new Vector2(3.2f + 1.95f * breakOut, 1.24f),
                    Alpha(White, fade * 0.96f), Paint.Brush, 1.40f);
            }
            Spray(center, t, 40, 4.13f, 0.91f, Vector2.up, 0.65f);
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
