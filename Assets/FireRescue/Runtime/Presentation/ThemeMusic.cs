using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace FireRescue
{
    // Owned by the title screen. No music object or loop survives a scene change.
    public sealed class ThemeMusic : MonoBehaviour
    {
        const float DefaultGain = .42f * .2f;
        // Some desktop players still initialize an audio device during automated replays.
        static readonly bool SilentRun = System.Array.Exists(System.Environment.GetCommandLineArgs(),
            arg => arg == "-noaudio" || arg == "--verify-water");
        internal static void ApplyVolume(float value) => AudioListener.volume = SilentRun ? 0f : Mathf.Clamp01(value);

        AudioClip theme;
        AudioSource music;
        bool started;
        bool playing;

        internal void SetOnHome(bool home, bool leaving)
        {
            // Only the current menu state can start playback, even if the WAV loaded late.
            if (!music) return;
            if (home != playing)
            {
                playing = home;
                if (!home) music.Pause();
                else
                {
                    music.volume = 0;
                    if (started) music.UnPause();
                    else music.Play();
                    started = true;
                }
            }
            if (home)
                music.volume = Mathf.MoveTowards(music.volume, leaving ? 0 : DefaultGain,
                    Time.unscaledDeltaTime * DefaultGain / (leaving ? .10f : .20f));
        }

        IEnumerator Start()
        {
            var path = System.IO.Path.Combine(Application.streamingAssetsPath, "Theme.wav");
            using var request = UnityWebRequestMultimedia.GetAudioClip(new System.Uri(path).AbsoluteUri, AudioType.WAV);
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("Theme unavailable: " + request.error);
                yield break;
            }
            theme = DownloadHandlerAudioClip.GetContent(request);
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.clip = theme;
            music.loop = true;
            music.spatialBlend = 0;
        }

        void OnDestroy()
        {
            if (theme) Destroy(theme);
        }
    }
}
