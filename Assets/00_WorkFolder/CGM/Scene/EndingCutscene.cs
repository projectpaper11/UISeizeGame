using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(EndingCredits))]
public class EndingCutscene : MonoBehaviour
{
    [Header("엔딩 그림")]
    [FormerlySerializedAs("cutscene1")]
    public Sprite endingImage;

    [Header("연출 시간 (초)")]
    [Tooltip("시작할 때 완전히 검은 화면을 유지하는 시간")]
    [Min(0f)] public float startBlackTime = 0.4f;

    [Tooltip("검은 화면에서 그림이 서서히 나타나는 시간")]
    [Min(0f)] public float fadeInTime = 1.5f;

    [Tooltip("그림이 완전히 보이는 시간")]
    [FormerlySerializedAs("cutscene1Time")]
    [Min(0f)] public float holdTime = 2f;

    [Tooltip("그림이 다시 검게 사라지는 시간")]
    [FormerlySerializedAs("fadeTime")]
    [Min(0f)] public float fadeOutTime = 1f;

    private EndingCredits endingCredits;
    private float elapsed;
    private bool firstFrameDrawn;
    private bool finished;

    private float FadeInEnd => startBlackTime + fadeInTime;
    private float FadeOutStart => FadeInEnd + holdTime;
    private float CutsceneEnd => FadeOutStart + fadeOutTime;

    private void Awake()
    {
        endingCredits = GetComponent<EndingCredits>();
    }

    private void OnEnable()
    {
        elapsed = 0f;
        firstFrameDrawn = false;
        finished = false;
        endingCredits.StopCredits();
    }

    private void Update()
    {
        if (!firstFrameDrawn || finished) return;

        elapsed += Time.unscaledDeltaTime;

        if (elapsed >= CutsceneEnd)
        {
            finished = true;
            endingCredits.PlayCredits();
        }
    }

    private void OnGUI()
    {
        if (finished || Event.current.type != EventType.Repaint) return;

        Rect screen = new Rect(0f, 0f, Screen.width, Screen.height);
        Color previousColor = GUI.color;
        int previousDepth = GUI.depth;
        GUI.depth = -1000;

        // 1. 그림 바깥 여백까지 검은색으로 채운다.
        DrawBlack(screen, 1f);

        // 2. 그림 자체는 처음부터 선명하게 그린다.
        if (endingImage != null)
        {
            GUI.color = Color.white;
            DrawImage(screen);
        }

        // 3. 그림 위의 검은 막만 투명하게 했다가 다시 덮는다.
        float blackAlpha = firstFrameDrawn ? GetBlackAlpha() : 1f;
        DrawBlack(screen, blackAlpha);

        GUI.color = previousColor;
        GUI.depth = previousDepth;
        firstFrameDrawn = true;
    }

    private float GetBlackAlpha()
    {
        if (elapsed < startBlackTime)
            return 1f;

        if (elapsed < FadeInEnd)
        {
            float progress = (elapsed - startBlackTime) / fadeInTime;
            return Mathf.SmoothStep(1f, 0f, progress);
        }

        if (elapsed < FadeOutStart)
            return 0f;

        if (fadeOutTime <= 0f)
            return 1f;

        float fadeOutProgress = (elapsed - FadeOutStart) / fadeOutTime;
        return Mathf.SmoothStep(0f, 1f, fadeOutProgress);
    }

    private static void DrawBlack(Rect screen, float alpha)
    {
        if (alpha <= 0f) return;

        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(screen, Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
    }

    private void DrawImage(Rect screen)
    {
        Rect source = endingImage.rect;
        Texture2D texture = endingImage.texture;

        float scale = Mathf.Min(
            screen.width / source.width,
            screen.height / source.height
        );

        Rect frame = new Rect(0f, 0f, source.width * scale, source.height * scale);
        frame.center = screen.center;

        Rect uv = new Rect(
            source.x / texture.width,
            source.y / texture.height,
            source.width / texture.width,
            source.height / texture.height
        );

        GUI.DrawTextureWithTexCoords(frame, texture, uv, true);
    }
}