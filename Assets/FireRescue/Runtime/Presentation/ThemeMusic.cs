using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace FireRescue
{
    public sealed class ThemeMusic : MonoBehaviour
    {
        static ThemeMusic current;
        const float DefaultGain = .42f * .2f;
        const float VictoryGain = .085f * .2f;
        // Some desktop players still initialize an audio device during automated replays.
        static readonly bool SilentRun = System.Array.Exists(System.Environment.GetCommandLineArgs(),
            arg => arg == "-noaudio" || arg == "--verify-water");
        internal static void ApplyVolume(float value) => AudioListener.volume = SilentRun ? 0f : Mathf.Clamp01(value);
        AudioClip theme;
        AudioSource music;
        bool pausedForOpening;
        float duckUntil;

        internal static void DuckForVictory()
        {
            if (current) current.duckUntil = Time.unscaledTime + 2.7f;
        }

        void Update()
        {
            if (!music) return;
            bool duck = Time.unscaledTime < duckUntil;
            music.volume = Mathf.MoveTowards(music.volume, duck ? VictoryGain : DefaultGain,
                Time.unscaledDeltaTime * (duck ? .6f : .12f));
        }

        internal static void PauseForOpening()
        {
            if (!current) return;
            current.pausedForOpening = true;
            if (current.music) current.music.Pause();
        }

        internal static void EnsurePlaying()
        {
            if (current)
            {
                if (current.pausedForOpening && current.music) current.music.UnPause();
                current.pausedForOpening = false;
                return;
            }
            ApplyVolume(PlayerPrefs.GetFloat(FireRescueMainMenu.VolumeKey, 1f));
            current = new GameObject("FireRescue • Theme").AddComponent<ThemeMusic>();
            DontDestroyOnLoad(current.gameObject);
        }

        IEnumerator Start()
        {
            var path = System.IO.Path.Combine(Application.streamingAssetsPath, "Theme.wav");
            using var request = UnityWebRequestMultimedia.GetAudioClip(new System.Uri(path).AbsoluteUri, AudioType.WAV);
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("Theme unavailable: " + request.error);
                Destroy(gameObject);
                yield break;
            }
            theme = DownloadHandlerAudioClip.GetContent(request);
            music = gameObject.AddComponent<AudioSource>();
            music.clip = theme;
            music.volume = DefaultGain;
            music.loop = true;
            music.spatialBlend = 0;
            music.Play();
            if (pausedForOpening) music.Pause();
        }

        void OnDestroy()
        {
            if (theme) Destroy(theme);
            if (current == this) current = null;
        }
    }
}
