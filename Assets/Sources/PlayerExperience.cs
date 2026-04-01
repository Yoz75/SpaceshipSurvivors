using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

namespace SpS
{
    public class PlayerExperience : MonoBehaviour
    {
        public UnityEvent LevelIncreased;
        [SerializeField] private List<int> ExperiencePerLevel;

        public int CurrentLevelMaxScore => ExperiencePerLevel[CurrentLevel];
        
        public int CurrentLevel
        {
            get; 
            private set; 
        }

        public int Score
        {
            get; 
            private set; 
        }

        public void AddScore(int value)
        {
            Score += value;
            if(CurrentLevel >= ExperiencePerLevel.Count) return;

            if(Score >= ExperiencePerLevel[CurrentLevel])
            {
                Score = 0;
                if(CurrentLevel + 1 < ExperiencePerLevel.Count) CurrentLevel++;
                LevelIncreased.Invoke();
            }
        }
    }
}