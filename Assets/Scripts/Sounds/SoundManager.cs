using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    public static SoundManager instance;

    [SerializeField] private AudioClip[] musicClips;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] private AudioSource[] sesEfektleri;
    [SerializeField] private AudioSource[] vocalClips;

    private AudioClip rastgeleMusicClip;

    public bool musicCalsinMi=true;
    public bool efektCalsinMi = true;

    public IconAcKapaManager musicIcon;
    public IconAcKapaManager fxIcon;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        rastgeleMusicClip = RastgeleClipSecFNC(musicClips);
        BackgrounMusicCalFNC(rastgeleMusicClip);
    }
    public void VocalSesiCikar()
    {
        AudioSource source = vocalClips[Random.Range(0, vocalClips.Length)];

        source.Stop();
        source.Play();
    }
    public void SesEfektiCikar(int hangiSes)
    {
        if(efektCalsinMi && hangiSes < sesEfektleri.Length)
        {
            sesEfektleri[hangiSes].Stop();
            sesEfektleri[hangiSes].Play();
        }
    }





    AudioClip RastgeleClipSecFNC(AudioClip[] clips)
    {
        AudioClip rasgeleClip = clips[Random.Range(0, clips.Length)];
        return rasgeleClip;
    }

    public void BackgrounMusicCalFNC(AudioClip musicClip) 
    {
        if (!musicClip || !musicSource || !musicCalsinMi) 
        {
          return;
        }

        musicSource.clip=musicClip;
        musicSource.Play();

    }


    void MusicGuncelleFNC()
    {
        if (musicSource.isPlaying != musicCalsinMi)
        {
            if (musicCalsinMi)
            {
                rastgeleMusicClip = RastgeleClipSecFNC(musicClips);
                BackgrounMusicCalFNC(rastgeleMusicClip);
            }

            else
            {
                musicSource.Stop();
            }

        }
    }

    public void MusicAcKapaFNC()
    {
        musicCalsinMi = !musicCalsinMi;
        MusicGuncelleFNC();
        musicIcon.IconAcKapatFNC(musicCalsinMi);
    }

    public void FXAcKapatFNC()
    {
        efektCalsinMi = !efektCalsinMi;
        fxIcon.IconAcKapatFNC(efektCalsinMi);
    }


}














