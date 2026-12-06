using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    // 스킬 도감 Skill Panel 가운데의 스킬 사용 영상
    public sealed class SkillVideoPreview : MonoBehaviour
    {
        [SerializeField] private VideoPlayer player;
        [SerializeField] private RawImage screen;

        private RenderTexture texture;

        private void Awake()
        {
            texture = new RenderTexture(960, 540, 0) { name = "SkillVideoPreview" };
            player.targetTexture = texture;
            screen.texture = texture;
            screen.enabled = false;
            player.prepareCompleted += OnPrepared;
        }

        public void Play(VideoClip clip)
        {
            gameObject.SetActive(clip != null);
            if (clip == null)
                return;

            screen.enabled = false;
            player.clip = clip;
            player.Prepare();
        }

        private void OnPrepared(VideoPlayer source)
        {
            if (!isActiveAndEnabled)
                return;

            screen.enabled = true;
            source.Play();
        }

        private void OnDisable()
        {
            player.Stop();
            player.clip = null;
            screen.enabled = false;
        }

        private void OnDestroy()
        {
            if (texture != null)
                texture.Release();
        }
    }
}
