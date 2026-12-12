using System;
using UnityEngine;

namespace SpS.MovementSystem
{
    public enum MovementType
    {
        Straight,
        Sloppy,
        Orbital
    }

#nullable enable
    public class BootstrapMover : Mover
    {
        [SerializeField] MovementType Type;

        [Tooltip(tooltip: "Movement target tag. Ignored if movement type doesn't support this field.")]
        [SerializeField] string TargetTag;


        [Tooltip(tooltip: "Movement radius. Ignored if movement type doesn't support this field.")]
        [SerializeField] float MovementRadius;

        [Tooltip(tooltip: "Movement speed. Ignored if movement type doesn't support this field.")]
        [SerializeField] float MovementSpeed;

        private void Awake()
        {
            GameObject target = null!;
            if(!string.IsNullOrEmpty(TargetTag))
            {
                target = GameObject.FindGameObjectWithTag(TargetTag);
            }

            Rigidbody2D? rigidbody = GetComponent<Rigidbody2D>();
            Movement = Type switch
            {
                MovementType.Straight => new PlayerStraightMovement(rigidbody),
                MovementType.Sloppy => new PlayerSloppyMovement(rigidbody),
                MovementType.Orbital => new OrbitalMovement(transform, target!.transform, MovementRadius, MovementSpeed),
                _ => throw new ArgumentException($"Unknown movement type: {Type}"),
            };
        }
    }
#nullable restore
}
