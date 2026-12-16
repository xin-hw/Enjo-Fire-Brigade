using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace FireRescue
{
    public sealed class ThemeMusic : MonoBehaviour
    {
        static ThemeMusic current;
        AudioClip theme;

        internal static void EnsurePlaying()
        {
            if (current) return;
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(FireRescueMainMenu.VolumeKey, 1f));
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
            var music = gameObject.AddComponent<AudioSource>();
            music.clip = theme;
            music.volume = .42f;
            music.loop = true;
            music.spatialBlend = 0;
            music.Play();
        }

        void OnDestroy()
        {
            if (theme) Destroy(theme);
            if (current == this) current = null;
        }
    }
}
