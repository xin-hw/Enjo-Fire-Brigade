using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace FireRescue
{
    // One scene mixer, even when many floor cells and furniture pieces burn together.
    public sealed class GameplayAudio : MonoBehaviour
    {
        enum Sound { Jet, Powder, Gas, Flames, SteamA, SteamB, Spread, Win, Petals, Blocked, Message, Burst, Door, Latch }
        static GameplayAudio current;
        readonly AudioClip[] clips = new AudioClip[System.Enum.GetNames(typeof(Sound)).Length];
        readonly AudioSource[] loops = new AudioSource[4];
        AudioSource shots;
        const float LevelGain = .084f;
        AudioSource levelMusic;
        AudioClip levelClip;
        FirstReviewMission mission;
        BookRescueSequence story;
        HoseConnection hose;
        SprayEmitter emitter;
        FluidSource previous;
        HoseConnection[] extraHoses;
        SprayEmitter[] extraSprays;
        FluidSource[] extraSources;
        BreakableDoor[] doors;
        int message, burning;
        bool blocked, paused, alternate;
        float nextFireCheck, nextSpread, nextSteam, nextResidual, lastVapor, nextKnock;
        double vapor;

        internal void Bind(FirstReviewMission state, HoseConnection connection)
        {
            mission = state;
            story = state.BookRescue;
            hose = connection;
            previous = hose.Source;
            emitter = hose.GetComponent<SprayEmitter>();
            int extra = Mathf.Max(0,LocalCrew.Players.Length-1);
            extraHoses = new HoseConnection[extra];
            extraSprays = new SprayEmitter[extra];
            extraSources = new FluidSource[extra];
            for(int i=0;i<extra;i++)
            {
                extraHoses[i]=LocalCrew.Players[i+1].GetComponent<HoseConnection>();
                extraSprays[i]=LocalCrew.Players[i+1].GetComponent<SprayEmitter>();
            }
            shots = gameObject.AddComponent<AudioSource>();
            shots.playOnAwake = false;
            for (int i = 0; i < clips.Length; i++)
            {
                string name = ((Sound)i).ToString();
                try
                {
                    var bytes = File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "GameplayAudio", name + ".bytes"));
                    if (bytes.Length < 2 || bytes.Length % 2 != 0) throw new InvalidDataException(name);
                    var samples = new float[bytes.Length / 2];
                    for (int j = 0; j < samples.Length; j++)
                        samples[j] = System.BitConverter.ToInt16(bytes, 2 * j) / 32768f;
                    clips[i] = AudioClip.Create(name, samples.Length, 1, 32000, false);
                    clips[i].SetData(samples, 0);
                }
                catch (System.Exception error)
                {
                    Debug.LogWarning("Level sound unavailable: " + error.Message);
                }
                if (i >= loops.Length) continue;
                var source = loops[i] = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.volume = 0;
                source.clip = clips[i];
            }
            doors = FindObjectsByType<BreakableDoor>();
            foreach (var door in doors) door.HitReceived += Knock;
            current = this;
        }

        // The level track is optional and local. Never fall back to the title music.
        IEnumerator Start()
        {
            foreach (string extension in new[] { ".ogg", ".mp3", ".wav" })
            {
                var path = Path.Combine(Application.streamingAssetsPath, "Level1" + extension);
                if (!File.Exists(path)) continue;
                var type = extension == ".ogg" ? AudioType.OGGVORBIS :
                    extension == ".mp3" ? AudioType.MPEG : AudioType.WAV;
                using var request = UnityWebRequestMultimedia.GetAudioClip(new System.Uri(path).AbsoluteUri, type);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("Level music unavailable: " + request.error);
                    continue;
                }

                levelClip = DownloadHandlerAudioClip.GetContent(request);
                if (!levelClip || levelClip.loadState == AudioDataLoadState.Failed)
                {
                    if (levelClip) Destroy(levelClip);
                    continue;
                }
                levelMusic = gameObject.AddComponent<AudioSource>();
                levelMusic.playOnAwake = false;
                levelMusic.loop = true;
                levelMusic.volume = 0;
                levelMusic.clip = levelClip;
                yield break;
            }
        }

        void Play(Sound sound, float volume)
        {
            if (!mission.IsPaused && clips[(int)sound]) shots.PlayOneShot(clips[(int)sound], volume);
        }

        void Knock(AxeDamageReceiver target, float damage)
        {
            if (Time.time < nextKnock) return;
            nextKnock = Time.time + .12f;
            Play(Sound.Door, .51f);
        }

        internal static void ComputerBurst() { if (current) current.Play(Sound.Burst, .52f); }
        internal static void PetalBurst() { if (current) current.Play(Sound.Petals, .43f); }
        internal static void Victory()
        {
            if (!current) return;
            current.Play(Sound.Win, .67f);
        }

        internal static void Vapor(double amount)
        {
            if (!current || current.mission.IsPaused || current.mission.CurrentStatus != FirstReviewMission.Status.Active) return;
            if (Time.time - current.lastVapor > .2f) current.vapor = 0;
            current.lastVapor = Time.time;
            current.vapor += amount;
        }

        void Fade(Sound sound, float target)
        {
            var source = loops[(int)sound];
            if (!source.clip) return;
            if (target > 0 && source.volume == 0) source.Play();
            float rate = sound == Sound.Flames ? .58f : 3.8f;
            source.volume = Mathf.MoveTowards(source.volume, target, rate * Time.deltaTime);
            if (source.volume == 0 && source.isPlaying) source.Stop();
        }

        void LateUpdate()
        {
            if (!mission || !story) return;
            if (paused != mission.IsPaused)
            {
                paused = mission.IsPaused;
                if (paused) shots.Pause(); else shots.UnPause();
                if (levelMusic && levelMusic.volume > 0)
                {
                    if (paused) levelMusic.Pause(); else levelMusic.UnPause();
                }
                foreach (var source in loops)
                    if (paused) source.Pause(); else source.UnPause();
            }
            if (paused) return;
            if (story.InIntro)
            {
                float age = story.IntroAge;
                var times = ReviewMissionHud.MessageTimes;
                while (message < times.Length && age >= times[message])
                {
                    if (age - times[message] < .35f) Play(Sound.Message, .42f);
                    message++;
                }
                if (!blocked && age > ReviewMissionHud.BlockedAt)
                {
                    blocked = true;
                    if (age < BookRescueSequence.ImpactAt) Play(Sound.Blocked, .43f);
                }
            }

            bool active = mission.CurrentStatus == FirstReviewMission.Status.Active;
            if (levelMusic)
            {
                bool play = active && !story.InIntro;
                if (play && levelMusic.volume == 0) levelMusic.Play();
                levelMusic.volume = Mathf.MoveTowards(levelMusic.volume, play ? LevelGain : 0,
                    Time.unscaledDeltaTime * LevelGain / (play ? .8f : .35f));
                if (!play && levelMusic.volume == 0 && levelMusic.isPlaying) levelMusic.Stop();
            }
            if (previous != hose.Source)
            {
                previous = hose.Source;
                if (active) Play(Sound.Latch, .38f);
            }
            var element = active && emitter && emitter.isActiveAndEnabled ? emitter.SprayingElement : null;
            bool sprayingWater = element == ElementKind.Water;
            bool gas = element == ElementKind.CarbonDioxide;
            bool powder = element == ElementKind.DryPowder;
            bool changed=false;
            for(int i=0;active && i<extraHoses.Length;i++)
            {
                var source=extraHoses[i].Source;
                changed |= source!=extraSources[i];
                extraSources[i]=source;
                var other=extraSprays[i].SprayingElement;
                sprayingWater |= other==ElementKind.Water;
                gas |= other==ElementKind.CarbonDioxide;
                powder |= other==ElementKind.DryPowder;
            }
            if(changed) Play(Sound.Latch,.38f);
            Fade(Sound.Jet, sprayingWater ? .4f : 0);
            Fade(Sound.Gas, gas ? .34f : 0);
            Fade(Sound.Powder, powder ? .28f : 0);
            // Residual puddles can boil for most of the level. Keep them in the background.
            if (active && vapor >= .0045 && Time.time >= nextSteam && Time.time - lastVapor < .16f &&
                (sprayingWater || Time.time >= nextResidual))
            {
                float strength = Mathf.Clamp01((float)vapor * 12);
                Play(alternate ? Sound.SteamB : Sound.SteamA, sprayingWater ? .19f + .11f * strength : .065f);
                alternate = !alternate;
                nextSteam = Time.time + .76f;
                nextResidual = Time.time + 3.2f;
                vapor = 0;
            }
            if (active && Time.time >= nextFireCheck)
            {
                nextFireCheck = Time.time + .18f;
                int count = story.Floor.BurningCount + (story.Furniture?.BurningCount ?? 0);
                if (story.ManFire.IsBurning) count++;
                if (story.SofaFire.IsBurning) count++;
                if (story.FridgeFire && story.FridgeFire.IsBurning) count++;
                if (story.ComputerFire.IsBurning) count++;
                if (story.ComputerSpread)
                    foreach (var fire in story.ComputerSpread.Fires)
                        if (fire && fire.IsBurning) count++;
                if (!story.InIntro && count > burning && Time.time >= nextSpread)
                {
                    Play(Sound.Spread, .23f);
                    nextSpread = Time.time + 2.4f;
                }
                burning = count;
            }
            Fade(Sound.Flames, active && burning > 0 ? .14f + .14f * Mathf.Clamp01(burning / 30f) : 0);
        }

        void OnDestroy()
        {
            if (current == this) current = null;
            if (doors != null)
                foreach (var door in doors) if (door) door.HitReceived -= Knock;
            if (levelClip) Destroy(levelClip);
            foreach (var clip in clips) if (clip) Destroy(clip);
        }
    }
}
