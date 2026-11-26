using System.Collections.Generic;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public sealed partial class MariaBattleVfx : MonoBehaviour
    {
        public enum Cue
        {
            ChainLash, ChainImpact, FeatherFlight, FeatherImpact,
            CurseSeal, CurseImpact, WhitewingRelease, WhitewingImpact,
            DawnSpear = 8, DawnPierce, BlackSun, BlackSunMark,
            FallingOmen, FallingLight, EndOfBirth, BirthImpact
        }

        [SerializeField] private Cue cue;
        [SerializeField] private Material material;
        [SerializeField] private Texture2D artwork;
        [SerializeField] private Texture2D brushBurst;

        private enum Paint { Solid, Art, Brush, BrushMask, ArtMask, Ribbon }

        private static readonly Color Ink = new(0.035f, 0.033f, 0.033f);
        private static readonly Color Pearl = new(0.91f, 0.91f, 0.88f);
        private static readonly Color White = new(1f, 1f, 0.98f);
        private static readonly Color Gold = new(0.96f, 0.78f, 0.44f);
        private static readonly int ArtId = Shader.PropertyToID("_ArtTex");
        private static readonly int BrushId = Shader.PropertyToID("_BrushTex");
        private static float lastCurseShake;
        private static float lastReleaseShake;

        private readonly List<Vector3> vertices = new(1536);
        private readonly List<Color32> colors = new(1536);
        private readonly List<Vector2> uvs = new(1536);
        private readonly List<Vector2> paint = new(1536);
        private readonly List<int> triangles = new(2304);
        private Mesh mesh;
        private Vector2 target;
        [SerializeField] private bool reverse;
        private bool positioned;
        private bool firstReleaseImpact;
        private bool releaseRumble;
        private bool curseSnapPlayed;
        private float elapsed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetShakeWindows()
        {
            lastCurseShake = float.NegativeInfinity;
            lastReleaseShake = float.NegativeInfinity;
            fallingShakes = 0;
        }

        public static void Spawn(Cue cue, Material material, Texture2D artwork, Texture2D brushBurst,
            Vector3 from, Vector3 to, bool reverse, Transform finalBossModel = null)
        {
            if (!material || !artwork || !brushBurst) return;

            var root = new GameObject("Maria " + cue);
            root.transform.position = from;
            var effect = root.AddComponent<MariaBattleVfx>();
            effect.cue = cue;
            effect.material = material;
            effect.artwork = artwork;
            effect.brushBurst = brushBurst;
            effect.target = to - from;
            effect.reverse = reverse;
            effect.positioned = true;
            if (finalBossModel)
                effect.finalBossRig = new FinalBossRig(finalBossModel);
        }

        private void Start()
        {
            if (!material || !artwork || !brushBurst)
            {
                Destroy(gameObject);
                return;
            }

            if (!positioned)
                transform.position += Vector3.up * 0.90f;

            mesh = new Mesh { name = "Maria Brushwork" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            bool behindPortraits = cue is Cue.WhitewingRelease or Cue.CurseSeal;
            renderer.sortingLayerName = behindPortraits ? "Unit" : "Effect";
            renderer.sortingOrder = behindPortraits ? 2 : 9;
            var properties = new MaterialPropertyBlock();
            properties.SetTexture(ArtId, artwork);
            properties.SetTexture(BrushId, brushBurst);
            renderer.SetPropertyBlock(properties);

            PlayFirstBeat();
            DrawFrame(0f);
        }

        private void Update()
        {
            if (!mesh) return;

            elapsed += Time.deltaTime;
            var t = elapsed / Lifetime(cue);
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            if (cue == Cue.WhitewingRelease && !releaseRumble && t >= 0.48f)
            {
                releaseRumble = true;
                MariaCameraImpact.Trigger(new Vector2(-0.11f, 0.26f), 0.20f, 1.65f);
            }

            if (cue == Cue.CurseImpact)
                PlayCurseSnap(t);

            if (cue == Cue.FallingLight)
                PlayFallingBeat(t);

            if (cue == Cue.EndOfBirth)
                PlayAwakenedBeat(t);

            DrawFrame(t);
        }

        private void OnDestroy()
        {
            if (mesh) Destroy(mesh);
        }

        private void PlayFirstBeat()
        {
            float now = Time.unscaledTime;
            float side = transform.up.x < 0f ? -1f : 1f;
            switch (cue)
            {
                case Cue.ChainImpact:
                    MariaCameraImpact.Trigger(new Vector2(0.56f * side, -0.24f), 0.32f, 2.1f);
                    break;
                case Cue.FeatherImpact:
                    MariaCameraImpact.Trigger(new Vector2(0.28f * side, reverse ? 0.19f : -0.16f), 0.19f, 1.4f);
                    break;
                case Cue.DawnPierce:
                    MariaCameraImpact.Trigger((Vector2)transform.up * 0.42f, 0.24f, 1.75f);
                    break;
                case Cue.BlackSunMark:
                    MariaCameraImpact.Trigger(new Vector2(-0.13f, -0.25f), 0.23f, 1.55f);
                    break;
                case Cue.FallingOmen:
                    fallingShakes = 0;
                    break;
                case Cue.WhitewingRelease:
                    lastReleaseShake = float.NegativeInfinity;
                    break;
                case Cue.WhitewingImpact when now - lastReleaseShake > 0.75f:
                    lastReleaseShake = now;
                    firstReleaseImpact = true;
                    MariaCameraImpact.Trigger(new Vector2(0.30f, -0.90f), 0.51f, 2.85f);
                    break;
            }
        }

        private void PlayCurseSnap(float t)
        {
            if (curseSnapPlayed || t < CurseSnap) return;
            curseSnapPlayed = true;
            float now = Time.unscaledTime;
            if (now - lastCurseShake <= 0.24f) return;

            lastCurseShake = now;
            MariaCameraImpact.Trigger(new Vector2(0.17f, -0.44f), 0.35f, 2.4f);
        }

        private static float Lifetime(Cue value) => value switch
        {
            Cue.ChainLash => ChainLashDuration,
            Cue.ChainImpact => 0.63f,
            Cue.FeatherFlight => 0.42f,
            Cue.FeatherImpact => 0.54f,
            Cue.CurseSeal => 1.02f,
            Cue.CurseImpact => 0.89f,
            Cue.WhitewingRelease => 1.59f,
            Cue.DawnSpear => 0.60f,
            Cue.DawnPierce => 0.62f,
            Cue.BlackSun => 0.78f,
            Cue.BlackSunMark => 0.78f,
            Cue.FallingOmen => 0.81f,
            Cue.FallingLight => FallingLightDuration,
            Cue.EndOfBirth => 1.55f,
            Cue.BirthImpact => 0.93f,
            _ => 1.12f
        };

        private void DrawFrame(float t)
        {
            vertices.Clear();
            colors.Clear();
            uvs.Clear();
            paint.Clear();
            triangles.Clear();

            switch (cue)
            {
                case Cue.ChainLash: DrawChainLash(t); break;
                case Cue.ChainImpact: DrawChainImpact(t); break;
                case Cue.FeatherFlight: DrawFeatherFlight(t); break;
                case Cue.FeatherImpact: DrawFeatherImpact(t); break;
                case Cue.CurseSeal: DrawCurseSeal(t); break;
                case Cue.CurseImpact: DrawCurseImpact(t); break;
                case Cue.WhitewingRelease: DrawWhitewingRelease(t); break;
                case Cue.WhitewingImpact: DrawWhitewingImpact(t); break;
                case Cue.DawnSpear: DrawDawnSpear(t); break;
                case Cue.DawnPierce: DrawDawnPierce(t); break;
                case Cue.BlackSun: DrawBlackSun(t); break;
                case Cue.BlackSunMark: DrawBlackSunMark(t); break;
                case Cue.FallingOmen: DrawFallOmen(t); break;
                case Cue.FallingLight: DrawFallingLight(t); break;
                case Cue.EndOfBirth: DrawEndOfBirth(t); break;
                case Cue.BirthImpact: DrawBirthImpact(t); break;
            }

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uvs);
            mesh.SetUVs(1, paint);
            mesh.SetTriangles(triangles, 0);
        }

        private const float ChainLashDuration = 0.95f;
        private const float ChainContact = 0.60f / ChainLashDuration;

        private static float WhipAngle(float time, float windBack)
        {
            if (time < 0.28f)
                return Mathf.Lerp(windBack * 0.66f, windBack, EaseOut(Window(time, 0f, 0.28f)));
            if (time < ChainContact)
                return windBack * (1f - EaseIn(Window(time, 0.28f, ChainContact), 1.74f));

            return -1.48f * EaseOut(Window(time, ChainContact, 0.93f));
        }

        private void DrawChainLash(float t)
        {
            var forward = target.sqrMagnitude > 0.002f ? target.normalized : Vector2.right;
            var above = Perp(forward) * (forward.x < 0f ? -1f : 1f);
            float reach = Mathf.Max(0.02f, target.magnitude);
            float acrossScreen = Mathf.Abs(forward.x);
            float windBack = Mathf.Lerp(1.91f, 2.71f, acrossScreen);
            float coiledLength = Mathf.Lerp(0.37f, 0.66f, acrossScreen);
            float loose = Window(t, 0.69f, 1f);
            float opacity = Mathf.Lerp(0.65f, 1f, Window(t, 0f, 0.20f)) * Fade(t, 0.82f);

            Vector2 Link(float time, float along)
            {
                // The links close to the hand lead the furl and the tip catches up at contact.
                float angle = WhipAngle(time + (1f - along) * 0.15f, windBack);
                var curve = Mathf.Sin(along * Mathf.PI);
                float length = reach * Mathf.Lerp(coiledLength, 1f, EaseOut(Window(time, 0.30f, ChainContact)));
                length *= 1f - 0.35f * EaseOut(Window(time, 0.76f, 1f));
                float bend = 0.31f * (1f - Window(time, 0.22f, ChainContact)) + loose * 0.72f;
                angle -= curve * bend;
                return (forward * Mathf.Cos(angle) + above * Mathf.Sin(angle)) * (along * length);
            }

            float follow = Window(t, 0.34f, ChainContact) * Fade(t, 0.77f);
            if (follow > 0.005f)
            {
                // Wrap the painted scythe-shaped stroke around the path that the chain tip just swept.
                Vector2 TipTrace(float sample) => Link(sample, 0.91f);
                float trailStart = Mathf.Max(0.29f, t - 0.23f);
                BrushPath(TipTrace, trailStart, t, 1.39f, Alpha(Ink, follow * 0.92f), 1f, Paint.BrushMask);
                BrushPath(TipTrace, trailStart, t, 1.27f, Alpha(White, follow), 1.25f, Paint.Brush);
                BrushPath(TipTrace, Mathf.Max(0.36f, t - 0.10f), t, 0.34f, Alpha(Pearl, follow * 0.83f));
            }

            int links = Mathf.Clamp(Mathf.CeilToInt(reach / 0.32f), 8, 43);
            for (int i = 0; i <= links; i++)
            {
                float along = i / (float)links;
                var center = Link(t, along);
                var next = Link(t, along + 0.008f);
                var axis = (next - center).normalized;
                float width = i % 2 == 0 ? 0.44f : 0.27f;
                Stamp(center, axis, new Vector2(0.62f, width + 0.12f), Alpha(Ink, opacity * 0.92f), Paint.ArtMask);
                Stamp(center, axis, new Vector2(0.56f, width), Alpha(White, opacity), Paint.Art, 1.30f);
            }

            float sparks = Window(t, ChainContact, 1f);
            Spray(forward * reach, sparks, 23, 2.40f, 1.2f, -above, 0.70f);
        }

        private void DrawChainImpact(float t)
        {
            float opacity = Fade(t, 0.31f);
            float travel = EaseOut(Window(t, 0f, 0.64f));
            var direction = Vector2.up; // DamageEffect rotates the impact so local up points away from the attacker.
            float side = transform.up.x < 0f ? -1f : 1f;
            var swing = Rotate(direction, -side * (1.09f + travel * 0.42f));
            var center = swing * (travel * 1.04f - 0.20f);
            var size = new Vector2(6.5f, 2.74f) * (0.80f + travel * 0.25f);
            Stamp(center + direction * 0.15f, swing, size * 1.13f, Alpha(Ink, opacity), Paint.BrushMask);
            Stamp(center, swing, size, Alpha(White, opacity), Paint.Brush, 1.28f);

            for (int i = 0; i < 8; i++)
            {
                var ray = (Axis(i * 2.399f) + swing * 1.26f).normalized;
                var position = ray * (0.35f + travel * (0.65f + Noise(i, 11) * 2.28f));
                var spin = Rotate(ray, t * (5.1f + Noise(i, 4) * 7.0f));
                Stamp(position, spin, new Vector2(0.48f, 0.30f), Alpha(White, opacity), Paint.Art, 1.19f);
            }

            Spray(center, t, 30, 3.15f, 1.10f, swing, 0.83f);
        }

        private void DrawFeatherFlight(float t)
        {
            var forward = target.sqrMagnitude > 0.01f ? target.normalized : Vector2.right;
            var above = Perp(forward) * (forward.x < 0f ? -1f : 1f);
            float side = reverse ? -1f : 1f;
            float sweep = EaseIn(Window(t, 0.09f, 0.86f), 1.62f);
            float opacity = Fade(t, 0.85f);
            Vector2 Path(float u) => Cubic(above * (0.37f * side) - forward * 0.37f,
                forward * 1.22f + above * (3.35f * side),
                target - forward * 1.59f + above * (2.02f * side),
                target + forward * 0.17f - above * (0.11f * side), u);
            var feather = Path(sweep);
            var tangent = (Path(sweep + 0.012f) - feather).normalized;
            float drift = Window(t, 0.86f, 1f);
            feather += tangent * (1.82f * drift);
            float wakeHead = Mathf.Clamp01(sweep);
            float wakeTail = Mathf.Max(0f, wakeHead - 0.46f);
            BrushPath(Path, wakeTail, wakeHead, 1.04f, Alpha(Ink, opacity * 0.97f));
            BrushPath(Path, wakeTail, wakeHead, 0.92f, Alpha(White, opacity), 1.35f, Paint.Brush);
            BrushPath(Path, wakeTail + (wakeHead - wakeTail) * 0.30f, wakeHead, 0.27f, Alpha(Pearl, opacity * 0.88f));
            Stamp(feather - tangent * 0.47f, tangent, new Vector2(3.81f, 1.54f) * (1f - 0.28f * drift),
                Alpha(White, opacity), Paint.Art, 1.25f);
            Spray(feather, drift, 12, 1.9f, 0.50f, tangent, 0.48f);
        }

        private void DrawFeatherImpact(float t)
        {
            float cut = EaseOut(Window(t, 0f, 0.51f));
            float opacity = Fade(t, 0.36f);
            float side = reverse ? -1f : 1f;
            var path = Rotate(Vector2.up, side * 0.84f);
            var paintedAngle = Rotate(path, -0.26f);
            var center = path * (-0.57f + 1.78f * cut);
            var length = new Vector2(5.9f + cut * 1.32f, 2.25f - cut * 0.36f);
            Stamp(center + Perp(path) * 0.12f, paintedAngle, length * 1.13f, Alpha(Ink, opacity), Paint.BrushMask);
            Stamp(center, paintedAngle, length, Alpha(White, opacity), Paint.Brush, 1.39f);
            for (int i = 0; i < 6; i++)
            {
                float lift = (Noise(i, 4) - 0.46f) * 2.7f;
                var tip = Rotate(path, lift * 0.36f);
                var point = center + tip * (0.48f + cut * (1.2f + Noise(i, 3))) + Perp(path) * lift * cut;
                Stamp(point, Rotate(tip, cut * lift), new Vector2(0.92f, 0.49f) * (1f + Noise(i, 5) * 0.50f),
                    Alpha(White, opacity * 0.91f * Window(t, 0.015f, 0.14f)), Paint.Art, 1.19f);
            }
            Spray(center, t, 28, 2.8f, 0.46f, path, 0.86f);
        }

        private void DrawCurseSeal(float t)
        {
            float gather = EaseOut(Window(t, 0f, 0.24f));
            float depart = Window(t, 0.17f, 0.77f);
            float fade = Fade(t, 0.72f);
            var toward = target.sqrMagnitude > 0.01f ? target.normalized : Vector2.down;
            var across = Perp(toward);

            // One mark stays at Maria's feet while its reflection opens across the enemy line.
            var seedSize = new Vector2(1.4f + gather * 3.0f, 0.62f + gather * 0.97f);
            var seedAxis = Axis(0.19f - gather * 0.39f);
            float seed = gather * Fade(t, 0.34f);
            Stamp(Vector2.zero, seedAxis, seedSize, Alpha(White, seed), Paint.Art, 1.13f);

            if (depart <= 0f) return;
            DrawCurseWave(depart, toward, across, fade * Window(t, 0.17f, 0.31f), 1f);
            DrawCurseWave(Mathf.Max(0f, depart - 0.21f), toward, across, fade * 0.47f * Window(t, 0.29f, 0.48f), 0.55f);
        }

        private void DrawCurseWave(float travel, Vector2 toward, Vector2 across, float opacity, float weight)
        {
            if (travel <= 0f || opacity < 0.008f) return;

            var center = target * EaseIn(travel, 1.14f);
            float spread = 1.4f + EaseOut(travel) * 6.1f;
            Vector2 Edge(float u)
            {
                float span = u * 2f - 1f;
                return center + across * (spread * span) - toward * (span * span * (0.66f + 1.6f * travel));
            }

            BrushPath(Edge, 0f, 1f, (1.18f + travel * 0.55f) * weight, Alpha(Ink, opacity * 0.96f), 1f, Paint.ArtMask);
            BrushPath(Edge, 0.012f, 0.976f, 0.84f * weight, Alpha(White, opacity), 1.16f, Paint.Art);
        }

        private const float CurseSnap = 0.21f;

        private void DrawCurseImpact(float t)
        {
            float arrival = EaseOut(Window(t, 0f, 0.065f));
            float close = EaseIn(Window(t, 0f, CurseSnap), 1.73f);
            float open = arrival * (1f - Window(t, CurseSnap - 0.04f, CurseSnap + 0.065f));
            for (int side = -1; side <= 1; side += 2)
            {
                var arc = Axis(side < 0 ? 0.27f - close * 0.42f : Mathf.PI + 0.27f - close * 0.42f);
                var point = new Vector2(side * (1.44f - close * 1.16f), side * (0.69f - close * 0.57f));
                var size = new Vector2(2.50f - close * 0.41f, 3.55f - close * 0.73f);
                Stamp(point, arc, size, Alpha(White, open), Paint.Art, 1.18f);
            }

            float sealTime = Window(t, CurseSnap - 0.028f, 1f);
            float imprint = Window(t, CurseSnap - 0.028f, CurseSnap + 0.03f) * Fade(sealTime, 0.36f);
            var axis = Axis(0.16f);
            var knot = new Vector2(3.53f, 2.98f) * (0.84f + EaseOut(sealTime) * 0.17f);
            Stamp(Vector2.down * 0.10f, axis, knot * 1.06f, Alpha(Pearl, imprint * 0.57f), Paint.BrushMask);
            Stamp(Vector2.zero, axis, knot, Alpha(White, imprint), Paint.Brush, 1.20f);

            float echo = Window(t, CurseSnap + 0.095f, 1f);
            if (echo <= 0f) return;
            for (int side = -1; side <= 1; side += 2)
            {
                var trace = new Vector2(side * echo * 0.72f, side * (0.07f + echo * 0.41f));
                var tilt = Rotate(axis, side * echo * 0.35f);
                float stain = Mathf.Sin(Mathf.PI * echo) * (1f - 0.45f * echo);
                Stamp(trace, tilt, knot * (0.92f + echo * 0.58f), Alpha(Ink, stain * 0.38f), Paint.BrushMask);
            }
            Spray(Vector2.zero, echo, 18, 1.79f, -0.57f, Vector2.up, 0.48f);
        }

        private void DrawWhitewingRelease(float t)
        {
            float dawn = Mathf.Lerp(0.32f, 1f, Window(t, 0f, 0.25f));
            float open = EaseOut(Window(t, 0.16f, 0.53f));
            float flap = EaseIn(Window(t, 0.51f, 0.75f), 1.62f);
            float opacity = dawn * Fade(t, 0.74f);
            var hinge = new Vector2(0f, 0.47f);
            for (int side = -1; side <= 1; side += 2)
            {
                float fold = -side * (Mathf.Lerp(1.37f, 0.04f, open) - flap * 0.64f);
                var wingDirection = Axis(fold);
                float halfWingspan = 2.58f + open * 4.39f - flap * 0.80f;
                var root = hinge + Vector2.right * (side * 0.49f);
                var size = new Vector2(halfWingspan, 5.05f + open * 0.94f);
                var center = root + wingDirection * (halfWingspan * 0.50f * side);
                float u = side < 0 ? 0f : 0.5f;
                Stamp(center + Vector2.down * 0.15f, wingDirection, size * 1.06f,
                    Alpha(Ink, opacity * 0.83f), Paint.ArtMask, 1f, u, u + 0.5f);
                Stamp(center, wingDirection, size, Alpha(White, opacity), Paint.Art, 1.19f, u, u + 0.5f);

                if (flap > 0.002f)
                {
                    // The wing silhouette breaks into two brushstrokes that leave the caster together.
                    var off = side * Vector2.right;
                    var takeoff = center + off * (flap * 3.92f) + Vector2.up * (flap * 4.82f);
                    var turn = Axis(-side * (0.38f + flap * 0.46f));
                    var takeoffSize = new Vector2(2.71f + flap * 0.44f, 4.92f + flap * 2.22f);
                    Stamp(takeoff, turn, takeoffSize, Alpha(White, flap * opacity * 0.85f), Paint.Brush, 1.31f);
                }
            }

            float gust = Window(t, 0.40f, 1f);
            Spray(hinge, gust, 44, 6.20f, -0.89f, Vector2.up, 0.75f);
        }

        private void DrawWhitewingImpact(float t)
        {
            float plunge = EaseOut(Window(t, 0f, 0.18f));
            float opacity = Fade(t, 0.46f);
            float reveal = Mathf.Lerp(0.59f, 1f, plunge);
            const float height = 10.75f;
            var top = new Vector2(0f, 7.40f);
            for (int side = -1; side <= 1; side += 2)
            {
                var tilt = Axis(-side * (0.34f - plunge * 0.12f));
                var upper = top + Vector2.right * (side * (2.45f - plunge * 1.02f));
                var center = upper - Perp(tilt) * (height * reveal * 0.5f);
                var opacitySide = opacity * (0.82f + plunge * 0.18f);
                var size = new Vector2(3.47f, height * reveal);
                Stamp(center + tilt * (side * 0.18f), tilt, size * 1.08f, Alpha(Ink, opacitySide), Paint.BrushMask,
                    1f, 0f, 1f, 1f - reveal, 1f);
                Stamp(center, tilt, size, Alpha(White, opacitySide), Paint.Brush, 1.43f, 0f, 1f, 1f - reveal, 1f);
            }

            float recoil = Window(t, 0.09f, 1f);
            if (recoil > 0.0f)
            {
                float spread = EaseOut(recoil);
                var ground = new Vector2(0f, -2.32f);
                var shock = new Vector2(5.17f + spread * 7.70f, 1.57f + spread * 1.80f);
                float aftershock = Fade(recoil, 0.22f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var tilt = Axis(side * 1.69f);
                    var center = ground + Vector2.right * (side * (0.68f + spread * 2.8f));
                    Stamp(center, tilt, new Vector2(shock.y, shock.x), Alpha(Ink, aftershock * 0.84f), Paint.BrushMask);
                    Stamp(center, tilt, new Vector2(shock.y * 0.66f, shock.x), Alpha(White, aftershock), Paint.Brush, 1.36f);
                }
                Spray(ground, recoil, 63, 5.50f, 1.6f, Vector2.up, 0.64f);
            }

            if (firstReleaseImpact && t < 0.27f)
                DrawEdgeCut(t);
        }

        private void DrawEdgeCut(float t)
        {
            var camera = Camera.main;
            if (!camera || !camera.orthographic) return;
            float depth = transform.position.z - camera.transform.position.z;
            float fade = 0.76f * (1f - Window(t, 0.04f, 0.24f));

            for (int i = 0; i < 2; i++)
            {
                var view = new Vector3(i == 0 ? 0.01f : 0.99f, i == 0 ? 0.19f : 0.82f, depth);
                Vector2 point = transform.InverseTransformPoint(camera.ViewportToWorldPoint(view));
                var tilt = Axis(i == 0 ? 0.62f : -0.66f);
                var size = new Vector2(camera.orthographicSize * 0.68f, camera.orthographicSize * 1.02f);
                Stamp(point, tilt, size, Alpha(Ink, fade), Paint.BrushMask);
            }
        }

        private void Spray(Vector2 center, float time, int count, float radius, float gravity, Vector2 aim, float bias)
        {
            if (time <= 0f || time >= 1f) return;

            for (int i = 0; i < count; i++)
            {
                float local = Window(time, Noise(i, 2) * 0.12f, 0.57f + Noise(i, 13) * 0.43f);
                if (local is <= 0f or >= 1f) continue;

                var ray = (Axis(i * 2.399963f) + aim * bias).normalized;
                float speed = Mathf.Lerp(0.38f, 1.12f, Noise(i, 5));
                float span = EaseOut(local);
                var point = center + ray * (0.17f + span * radius * speed) -
                    Vector2.up * (local * local * gravity);
                float opacity = Fade(local, 0.32f);
                float size = (0.079f + 0.15f * Noise(i, 6)) * (0.40f + 0.60f * opacity);
                var pigment = i % 5 < 2 ? Ink : i % 9 == 0 ? Gold : Pearl;
                if (i % 4 == 0)
                    Streak(point, ray, size * (2.70f + 2.31f * Noise(i, 8)), size * 0.10f,
                        Alpha(pigment, opacity), 1.30f);
                else
                    Stamp(point, Rotate(ray, local * (Noise(i, 17) - 0.35f) * 3.42f),
                        new Vector2(size * 1.86f, size * 0.74f), Alpha(pigment, opacity), Paint.BrushMask, 1.17f);
            }
        }

        private void BrushPath(System.Func<float, Vector2> position, float start, float end, float width,
            Color color, float gain = 1f, Paint texture = Paint.Ribbon)
        {
            if (color.a <= 0.003f || end - start < 0.001f || width < 0.003f) return;
            const int steps = 22;
            int first = vertices.Count;
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                float p = Mathf.Lerp(start, end, u);
                Vector2 center = position(p);
                var tangent = (position(p + 0.002f) - center).normalized;
                float profile = Mathf.Lerp(0.24f, 0.92f, Mathf.Sin(u * Mathf.PI)) *
                    Mathf.Lerp(0.82f, 1.14f, Noise(i, 3));
                var normal = Perp(tangent) * (width * profile);
                Vertex(center - normal, new Vector2(u, 0f), color, texture, gain);
                Vertex(center + normal, new Vector2(u, 1f), color, texture, gain);
                if (i == 0) continue;
                int offset = first + i * 2 - 2;
                triangles.Add(offset);
                triangles.Add(offset + 2);
                triangles.Add(offset + 3);
                triangles.Add(offset);
                triangles.Add(offset + 3);
                triangles.Add(offset + 1);
            }
        }

        private static Vector2 Cubic(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
        {
            float back = 1f - t;
            return a * (back * back * back) + b * (3f * back * back * t) +
                c * (3f * back * t * t) + d * (t * t * t);
        }

        private static float EaseIn(float t, float exponent) => Mathf.Pow(Mathf.Clamp01(t), exponent);

        private void Stamp(Vector2 center, Vector2 direction, Vector2 size, Color color, Paint mode, float gain = 1f,
            float u0 = 0f, float u1 = 1f, float v0 = 0f, float v1 = 1f)
        {
            if (color.a <= 0.003f || size.x < 0.002f || size.y < 0.002f) return;
            var axis = direction * (size.x * 0.5f);
            var normal = Perp(direction) * (size.y * 0.5f);
            int offset = vertices.Count;
            Vertex(center - axis - normal, new Vector2(u0, v0), color, mode, gain);
            Vertex(center + axis - normal, new Vector2(u1, v0), color, mode, gain);
            Vertex(center + axis + normal, new Vector2(u1, v1), color, mode, gain);
            Vertex(center - axis + normal, new Vector2(u0, v1), color, mode, gain);
            triangles.Add(offset);
            triangles.Add(offset + 1);
            triangles.Add(offset + 2);
            triangles.Add(offset);
            triangles.Add(offset + 2);
            triangles.Add(offset + 3);
        }

        private void Streak(Vector2 point, Vector2 axis, float length, float halfWidth, Color color, float gain)
        {
            if (color.a <= 0.003f) return;
            int index = vertices.Count;
            var normal = Perp(axis) * halfWidth;
            Vertex(point - axis * length, Vector2.zero, Alpha(color, color.a * 0.15f), Paint.Solid, gain);
            Vertex(point + normal, Vector2.zero, color, Paint.Solid, gain);
            Vertex(point + axis * (length * 0.23f), Vector2.zero, color, Paint.Solid, gain);
            Vertex(point - normal, Vector2.zero, color, Paint.Solid, gain);
            triangles.Add(index);
            triangles.Add(index + 1);
            triangles.Add(index + 2);
            triangles.Add(index);
            triangles.Add(index + 2);
            triangles.Add(index + 3);
        }

        private void Vertex(Vector2 point, Vector2 uv, Color color, Paint mode, float gain)
        {
            vertices.Add(point);
            uvs.Add(uv);
            colors.Add(color);
            paint.Add(new Vector2((float)mode, gain));
        }

        private static Vector2 Axis(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));
        private static Vector2 Perp(Vector2 axis) => new(-axis.y, axis.x);
        private static Vector2 Rotate(Vector2 point, float radians)
        {
            var axis = Axis(radians);
            return axis * point.x + Perp(axis) * point.y;
        }

        private static Color Alpha(Color color, float opacity)
        {
            color.a = Mathf.Clamp01(opacity);
            return color;
        }

        private static float Noise(int index, int salt) =>
            Mathf.Repeat(Mathf.Sin(index * 19.213f + salt * 7.781f) * 2811.43f, 1f);

        private static float Window(float t, float start, float end) => Mathf.InverseLerp(start, end, t);
        private static float Fade(float t, float start) => 1f - Window(t, start, 1f);
        private static float EaseOut(float t)
        {
            float left = 1f - Mathf.Clamp01(t);
            return 1f - left * left * left;
        }
    }
}
