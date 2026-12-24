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
        private float StageTimer;
        private int CurrentStageIndex;

        private void Start()
        {
            SelectedStage = Stages[0];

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

            StartCoroutine(SpawnCoroutine());
        }

        private void Update()
        {
            if(IsPaused)
            {
                return;
            }

            if(CurrentStageIndex >= Stages.Count - 1)
            {
                return;
            }

            StageTimer += Time.deltaTime;
            if(StageTimer >= Stages[CurrentStageIndex].StageTime)
            {
                CurrentStageIndex++;
                SelectedStage = Stages[CurrentStageIndex];

                StageTimer = 0;
                Debug.Log("New stage!");
            }
        }

        private IEnumerator SpawnCoroutine()
        {
            while(true)
            {
                yield return new WaitForSeconds(SelectedStage.SpawnCooldown);
                while(IsPaused) yield return null;

                WeightedEnemy enemyPrefab = WeightedSelect<List<WeightedEnemy>, WeightedEnemy>.SelectRandom(SelectedStage.Enemies);

                GameObject enemy = Instantiate(enemyPrefab.EnemyPrefab, Target.position, Target.rotation);
                Vector2 center = Target.position;
                Vector2 position = center + UnityEngine.Random.onUnitCircle * SpawnRadius;

                enemy.transform.position = position;
            }
        }
    }
}