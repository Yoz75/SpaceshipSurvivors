using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName ="SpS/Artifacts/Actions/Music Replace Action")]
    public class MusicReplaceArtifactAction : ArtifactAction
    {
        [SerializeField] private string MusicPlayerTag;
        [SerializeField] private List<AudioClip> Clips;

        public override void Activate()
        {
            var musicPlayerObject = GameObject.FindGameObjectWithTag(MusicPlayerTag);
            if(musicPlayerObject == null)
            {
                throw new NullReferenceException($"Couldn't find a music player with tag {MusicPlayerTag}!");
            }

            musicPlayerObject.TryGetComponent(out MusicPlayer player);
            if(player == null)
            {
                throw new NullReferenceException($"Object {musicPlayerObject.name} doesn't contain a MusicPlayer component!");
            }

            player.ReplaceClips(Clips);
        }
    }
}