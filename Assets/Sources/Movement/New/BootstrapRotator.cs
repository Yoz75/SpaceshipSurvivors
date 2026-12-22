using System;
using UnityEngine;

namespace SpS.MovementSystem
{
    public enum RotationType
    {
        Straight,
        Sloppy
    }

#nullable enable
    public class BootstrapRotator : Rotator
    {
        [SerializeField] RotationType Type;

        [Tooltip(tooltip: "Rotation target tag. Ignored if movement type doesn't support this field.")]
        [SerializeField] string TargetTag;

        [Tooltip(tooltip: "Rotation speed. Ignored if movement type doesn't support this field.")]
        [SerializeField] float RotationSpeed;

        [Tooltip(tooltip: "Used camera tag. Ignored if movement type doesn't support this field.")]
        [SerializeField] string CameraTag;

        private void Awake()
        {
            GameObject target = null!;
            if(!string.IsNullOrEmpty(TargetTag))
            {
                target = GameObject.FindGameObjectWithTag(TargetTag);
            }

            Rigidbody2D? rigidbody = GetComponent<Rigidbody2D>();
            Rotation = Type switch
            {
                RotationType.Straight => new PlayerStraightRotation(rigidbody, GameObject.FindGameObjectWithTag(CameraTag).GetComponent<Camera>()),
                RotationType.Sloppy => new PlayerSloppyRotation(rigidbody, GameObject.FindGameObjectWithTag(CameraTag).GetComponent<Camera>()),
                _ => throw new ArgumentException($"Unknown movement type: {Type}"),
            };
        }
    }
#nullable restore
}
