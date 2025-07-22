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
            Object.DontDestroyOnLoad(root);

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
    public void Play(AudioClip audioClip, Define.Sound type = Define.Sound.Bgm, float pitch = 1.0f)
    {
        if (audioClip == null)
            return;

        AudioSource audioSource = _audioSources[(int)type]; //재생기

        if (type == Define.Sound.Bgm)
        {
            //브금 재생

            //재생 중이던 브금 정지
            if (audioSource.isPlaying == true)
                audioSource.Stop(); 

            //입력 받은 브금 설정 세팅
            audioSource.pitch = pitch; //속도
            audioSource.clip = audioClip; //음반
            audioSource.Play(); //재생
        }
        else
        {
            //효과음 재생
            audioSource.pitch = pitch; //속도
            audioSource.PlayOneShot(audioClip); //효과음 1회 
        }
    }

    //사운드 재생 메서드 2-2 : 경로가 매개변수
    public void Play(string path, Define.Sound type = Define.Sound.Effect, float pitch = 1.0f)
    {
        AudioClip audioClip = GetOrAddAudioClip(path, type);
        Play(audioClip, type, pitch);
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
}


