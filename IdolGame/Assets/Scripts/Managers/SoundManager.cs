using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager
{
    AudioSource[] _audioSources = new AudioSource[(int)Define.Sound.Max]; //소리 재생기 배열 => 재생기 종류 별(브금, 이펙트)로 set
    Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>(); //효과음 사운드 (사전 로드)


    public void Init()
    {
        GameObject root = GameObject.Find("@Sound");
        if (root == null)
        {
            root = new GameObject { name = "@Sound" };
            UnityEngine.Object.DontDestroyOnLoad(root);
        }

        // AudioSource 배열이 초기화되지 않았거나 null인 경우 재초기화
        if (_audioSources == null || _audioSources[(int)Define.Sound.Bgm] == null)
        {
            Debug.Log("[SoundManager] AudioSource 배열 재초기화");
            string[] soundNames = System.Enum.GetNames(typeof(Define.Sound)); // "Bgm", "Effect"
            
            for (int i = 0; i < soundNames.Length - 1; ++i)
            {
                GameObject go = new GameObject { name = soundNames[i] };
                _audioSources[i] = go.AddComponent<AudioSource>();
                go.transform.parent = root.transform;
            }

            _audioSources[(int)Define.Sound.Bgm].loop = true; // bgm 재생기 무한 재생
        }
    }

    public void Clear()
    {
        // 재생기 전부 재생 스탑, 음반 빼기
        foreach (AudioSource audioSource in _audioSources)
        {
            audioSource.clip = null;
            audioSource.Stop();
        }

        // 효과음 Dictionary 비우기
        _audioClips.Clear();
    }

    //사운드 재생 메서드 2-1: 오디오 클립이 매개변수
    public void Play(AudioClip audioClip, Define.Sound type = Define.Sound.Bgm, 
        float pitch = 1.0f)
    {
        if (audioClip == null)
            return;

        AudioSource audioSource = _audioSources[(int)type]; //재생기

        if (type == Define.Sound.Bgm)
        {
            //재생 시, 세팅 변경
            if (audioSource.isPlaying == true )
            {
                //같은 오디오 재생 요청 시 취소 (단, 볼륨이 0이면 재생)
                if (audioSource.clip == audioClip && audioSource.volume > 0)
                {
                    Debug.Log($"[SoundManager] 같은 BGM 재생 요청 - 취소: {audioClip.name}");
                    return;
                }

                audioSource.Stop();

                //입력 받은 브금 설정 세팅
                audioSource.pitch = pitch; //속도
                audioSource.clip = audioClip; //음반
                audioSource.volume = Managers.Game.BgmVolume; // 볼륨 설정
                audioSource.loop = true; // 루프 설정 명시적 추가
                audioSource.Play(); //재생

            }
            //초기 재생
            else
            {
                //Debug.Log($"[SoundManager] 오디오 초기재생 - AudioSource: {(audioSource != null ? "OK" : "NULL")}");

                //입력 받은 브금 설정 세팅
                audioSource.pitch = pitch; //속도
                audioSource.clip = audioClip; //음반
                audioSource.volume = Managers.Game.BgmVolume; // 볼륨 설정
                audioSource.loop = true; // 루프 설정 명시적 추가
                audioSource.Play(); //재생
            }


        }
        else
        {
            //효과음 재생
            audioSource.pitch = pitch; //속도
            audioSource.volume = Managers.Game.EffectVolume; // 볼륨 설정
            audioSource.PlayOneShot(audioClip); //효과음 1회 
        }
    }

    //사운드 재생 메서드 2-2 : 경로가 매개변수
    public bool Play(string path, Define.Sound type = Define.Sound.Effect, float pitch = 1.0f)
    {
        //1. 오디오 클립 추출
        AudioClip audioClip = GetOrAddAudioClip(path, type);
        if (audioClip == null)
        {
            Debug.LogWarning($"[SoundManager] 오디오클립 없음: {path}");
            return false;
        }

        //2. 오디오 재생
        Play(audioClip, type, pitch);
        return true;
    }


    AudioClip GetOrAddAudioClip(string path, Define.Sound type = Define.Sound.Effect)
    {
        if (path.Contains("3Sounds/") == false)
            path = $"3Sounds/{path}"; // Sound 폴더 안에 저장될 수 있도록

        AudioClip audioClip = null;

        if (type == Define.Sound.Bgm) // BGM 배경음악 클립 붙이기
        {
            audioClip = Managers.Resource.Load<AudioClip>(path);
        }
        else // Effect 효과음 클립 붙이기
        {
            if (_audioClips.TryGetValue(path, out audioClip) == false)
            {
                audioClip = Managers.Resource.Load<AudioClip>(path);
                _audioClips.Add(path, audioClip);
            }
        }

        if (audioClip == null)
            Debug.Log($"AudioClip Missing ! {path}");

        return audioClip;
    }

    // BGM을 부드럽게 Fade Out 시키며 정지
    public void StopBGM(float fadeDuration = 1.0f, bool immediate = false)
    {
        Debug.Log($"BGM Stop");
        AudioSource bgmSource = _audioSources[(int)Define.Sound.Bgm];
        if (immediate || fadeDuration <= 0f)
        {
            bgmSource.Stop();
            bgmSource.volume = Managers.Game.BgmVolume;
            return;
        }
        // Fade Out 코루틴 실행
        Managers.Instance.StartCoroutine(FadeOutBGM(bgmSource, fadeDuration));
    }

    private IEnumerator FadeOutBGM(AudioSource bgmSource, float duration)
    {
        float startVolume = bgmSource.volume;
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, time / duration);
            yield return null;
        }
        bgmSource.Stop();
        bgmSource.volume = Managers.Game.BgmVolume;
    }

    public void SetVolume(float num, Define.Sound type = Define.Sound.Bgm)
    {
        _audioSources[(int)type].volume = Math.Clamp(num, 0, 1);
        //Debug.Log($"{num}");
    }

}


