using System.Collections.Generic;
using UnityEngine;

/*
     
    Clone of CSC.MusicPlayer, but changed (i'll add it to new csc version)
 
 */

namespace SpS
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        [Tooltip("Last clips limitation. E.g if this value is 2, last 2 clips can't be selected as next clips." +
            " You cant set this value more or equals of your clips count")]
        [SerializeField] private int LastClipsLimit;
        [SerializeField] private List<AudioClip> MusicClips;

        [Range(0f, 1f)]
        [SerializeField] private float Volume;
        [SerializeField] private bool PlayOnStart;

        private AudioSource MusicSource;
        private Queue<AudioClip> BannedClips = new();


        private bool IsPlaying;

        public void Play()
        {
            IsPlaying = true;
        }

        public void Stop()
        {
            IsPlaying = false;
            MusicSource.Stop();
        }

        public void ReplaceClips(List<AudioClip> clips)
        {
            MusicClips = clips;
            BannedClips.Clear();

            Stop();
            Play();            
        }

        private void Start()
        {
            MusicSource = GetComponent<AudioSource>();

            if(LastClipsLimit >= MusicClips.Count)
            {
                Debug.LogError($"Last clips limit can't be more or equals music clips count!" +
                    $" Limit: {LastClipsLimit}. Clips count: {MusicClips.Count}");
            }

            MusicSource.volume = Volume;

            if(PlayOnStart)
            {
                IsPlaying = true;
                ChangeMusic();
            }
        }

        private void Update()
        {
            if(IsPlaying && !MusicSource.isPlaying)
            {
                ChangeMusic();
            }
        }

        private void ChangeMusic()
        {
            AudioClip nextClip;

            do
            {
                nextClip = MusicClips[Random.Range(0, MusicClips.Count)];
            } while(MusicClips.Count > 1 && BannedClips.Contains(nextClip));


            MusicSource.clip = nextClip;
            MusicSource.Play();
            if(LastClipsLimit < 1) return;

            BannedClips.Enqueue(nextClip);

            if(BannedClips.Count > LastClipsLimit)
            {
                BannedClips.Dequeue();
            }
        }
    }
}