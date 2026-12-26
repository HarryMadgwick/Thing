using UnityEngine;

public partial class EverlingView
{
    AudioSource soundtrack, chime;
    float backgroundLevel;
    const string BackgroundPref="EverlingBackgroundLevel";

    void StartSoundtrack(){
        soundtrack=gameObject.AddComponent<AudioSource>();
        soundtrack.playOnAwake=false;
        soundtrack.loop=true;
        soundtrack.clip=Resources.Load<AudioClip>("New_Project");
        backgroundLevel=Mathf.Clamp01(PlayerPrefs.GetFloat(BackgroundPref,.32f));
        chime=gameObject.AddComponent<AudioSource>();
        // A single non-melodic metallic impact with inharmonic resonances.
        float[] strike=new float[22050];
        for(int i=0;i<strike.Length;i++){
            float t=i/22050f;
            strike[i]=(.23f*Mathf.Sin(6201*t)+.09f*Mathf.Sin(16802*t)+.04f*Mathf.Sin(32820*t))
                *Mathf.Exp(-6*t)*Mathf.Min(1,400*t);
        }
        chime.clip=AudioClip.Create("Porch bell",strike.Length,1,22050,false);
        chime.clip.SetData(strike,0);
        if(soundtrack.clip)soundtrack.Play();
        MixIsland();
    }

    void PlayForeground(AudioSource source){
        soundtrack.volume=0;
        if(breeze.isPlaying)breeze.Stop();
        source.Play();
    }

    void MixIsland(){
        if(!soundtrack)return;
        music.volume=chime.volume=volume;
        bool foreground=music.isPlaying || chime.isPlaying;
        // The continuous wind bed is the alternative ambience when the track is off.
        bool wind=!foreground && (!soundtrack.clip || backgroundLevel==0) && volume>0;
        if(!wind && breeze.isPlaying)breeze.Stop();
        soundtrack.volume=foreground || wind ? 0 : backgroundLevel;
        if(wind && !breeze.isPlaying)breeze.Play();
        breeze.volume=volume*.23f;
    }

    void AudioSettings(GUIStyle text,GUIStyle small){
        GUILayout.Label($"Background music    {backgroundLevel:P0}",text);
        float next=GUILayout.HorizontalSlider(backgroundLevel,0,1);
        if(next!=backgroundLevel){
            backgroundLevel=next;
            PlayerPrefs.SetFloat(BackgroundPref,next);
            MixIsland();
        }
        GUILayout.Label(music.isPlaying || chime.isPlaying ? "Muted during playback" :
            "New Project   /   Looping. Set to zero for shore wind.",small);
        GUILayout.Space(8);
        GUILayout.Label($"Creations, effects and wind    {volume:P0}",text);
        float level=GUILayout.HorizontalSlider(volume,0,1);
        if(level!=volume){
            volume=level;
            PlayerPrefs.SetFloat("EverlingVolume",level);
            MixIsland();
        }
    }
}
