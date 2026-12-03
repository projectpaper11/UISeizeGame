using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    private readonly Dictionary<string, AudioClip> bgmDict = new Dictionary<string, AudioClip>();


    private AudioSource bgmSource;
    [SerializeField] private AudioClip[] bgmClipDict;


    public static SoundManager Instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = GetComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.loop = true;
        foreach (AudioClip clip in bgmClipDict)
        {
            if (clip != null)
                bgmDict[clip.name] = clip;
        }
    }

    public void PlayBGM(string bgmName)
    {
        if (string.IsNullOrEmpty(bgmName) ||
            !bgmDict.TryGetValue(bgmName, out AudioClip clip))
        {
            Debug.LogWarning($"등록되지 않은 BGM 이름: '{bgmName}'", this);
            return;
        }

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    private void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            PlayBGM("LobbyBGM");
        }
    }



}
