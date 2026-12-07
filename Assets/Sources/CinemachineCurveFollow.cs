using UnityEngine;
using Unity.Cinemachine;

namespace SpS
{
    [RequireComponent(typeof(CinemachineFollow))]
    public class CinemachineCurveFollow : MonoBehaviour
    {
        [SerializeField] private Transform Target;
        [SerializeField] private float CurveMultiplier;
        [SerializeField] private float MaxCameraDistance;
        [SerializeField] private AnimationCurve FollowCurve;

        private CinemachineFollow Follow;

        private void Start()
        {
            Follow = GetComponent<CinemachineFollow>();
        }

        private void LateUpdate()
        {
            if(Target == null) return;

            float normalizedDistance = Mathf.Clamp01(Vector3.Distance(Target.position, transform.position) / MaxCameraDistance);
            float damping = Mathf.Max(0, FollowCurve.Evaluate(normalizedDistance) * CurveMultiplier);

            Follow.TrackerSettings.PositionDamping = new Vector3(damping, damping, damping);
        }
    }
}