using CSC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    [Serializable]
    public struct WeightedEnemy : IWeighted
    {
        public int Weight => Weight_;
        public int Weight_;
        public GameObject EnemyPrefab;
    }

    [Serializable]
    public struct EnemiesStage
    {
        public List<WeightedEnemy> Enemies;
        public float SpawnCooldown;
        public float StageTime;
    }

    public class EnemiesSpawner : MonoBehaviour
    {
        [SerializeField] private Transform Target;
        [SerializeField] private float SpawnRadius;
        [SerializeField] private List<EnemiesStage> Stages;
        private EnemiesStage SelectedStage;

        private bool IsPaused;

        private void Start()
        {
            GameState.Instance.StateChanged += (state) =>
            {
                if(state == State.Pause)
                {
                    IsPaused = true;
                }
                else if(state == State.Defeat)
                {
                    Destroy(gameObject);
                }
                else
                {
                    IsPaused = false;
                }
            };

            StartCoroutine(StageChangeCoroutine());
            StartCoroutine(SpawnCoroutine());
        }

        private IEnumerator SpawnCoroutine()
        {
            while(true)
            {
                while(IsPaused) yield return null;
                WeightedEnemy enemyPrefab = WeightedSelect<List<WeightedEnemy>, WeightedEnemy>.SelectRandom(SelectedStage.Enemies);

                GameObject enemy = Instantiate(enemyPrefab.EnemyPrefab, Target.position, Target.rotation);
                Vector2 center = transform.position;
                Vector2 position = center + UnityEngine.Random.onUnitCircle * SpawnRadius;

                enemy.transform.position = position;
                yield return new WaitForSeconds(SelectedStage.SpawnCooldown);
            }
        }

        private IEnumerator StageChangeCoroutine()
        {
            int stageIndex = 0;
            while(true)
            {
                while(IsPaused) yield return null;
                if(stageIndex >= Stages.Count) stageIndex = 0;

                SelectedStage = Stages[stageIndex];
                stageIndex++;

                yield return new WaitForSeconds(SelectedStage.StageTime);
            }
        }
    }
}