using UnityEngine;

namespace Assets.Sources.Movement
{
    public class ToTargetRotator : MonoBehaviour
    {
        [SerializeField] private Transform Pivot;
        [SerializeField] private string PivotTag;

        private void Start()
        {
            if(!string.IsNullOrEmpty(PivotTag))
            {
                Pivot = GameObject.FindGameObjectWithTag(PivotTag).GetComponent<Transform>();
            }
        }
        private void Update()
        {
            Vector2 direction = Pivot.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        }
    }
}