using UnityEngine;

namespace SpS.AttackSystem
{
    public class PlayerSingleAttack : IAttack
    {
        private Transform Origin;
        private readonly GameObject Prefab;
        private float AttackTimer;

        public PlayerSingleAttack(Transform origin, GameObject prefab)
        {
            Origin = origin;
            Prefab = prefab;            
        }

        public void Attack(float deltaTime)
        {
            float waitTime = PlayerCharacteristicsContainer.Instance.PlayerAtackCooldown;

            AttackTimer += deltaTime;
            if(AttackTimer >= waitTime)
            {
                var attacklValue = SelectedInputAssetContainer.Instance.AttackAction.action.ReadValue<float>();
            
                if(attacklValue != 0)
                {
                    AttackTimer = 0;
                    Attack();
                }
            }
        }

        private void Attack()
        {
            var instance = Object.Instantiate(Prefab);
            instance.transform.position = Origin.transform.position;
            instance.transform.rotation = Origin.rotation;
        }

        public void Dispose()
        {

        }
    }
}