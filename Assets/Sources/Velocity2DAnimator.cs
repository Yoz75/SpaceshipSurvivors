using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace SpS
{
    [Serializable]
    public struct Velocity2DAnimation
    {
        public Vector2 TargetVelocity;
        public Sprite[] AnimationSprites;

        public static bool operator ==(Velocity2DAnimation left, Velocity2DAnimation right)
        {
            return left.TargetVelocity == right.TargetVelocity && left.AnimationSprites == right.AnimationSprites;
        }

        public static bool operator !=(Velocity2DAnimation left, Velocity2DAnimation right)
        {
            return !(left == right);
        }
    }

    [RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D))]
    public class Velocity2DAnimator : MonoBehaviour
    {
        [SerializeField] private bool PlayAtStart, ShouldRepeat;
        [SerializeField] private float FrameTime;
        [SerializeField] private Velocity2DAnimation[] Animations;

        private WaitForSeconds WaitTimeEnumerator;
        private bool IsPlaying;
        private int CurrentFrameIndex;
        Velocity2DAnimation CurrentAnimation;

        private Coroutine Coroutine;

        private Rigidbody2D Rigidbody;
        private SpriteRenderer Renderer;
       
        public void StartAnimation()
        {
            Coroutine = StartCoroutine(AnimationCoroutine());
        }

        public void StopAnimation()
        {
            if(Coroutine == null) return;

            StopCoroutine(Coroutine);
            Coroutine = null;
        }

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Renderer = GetComponent<SpriteRenderer>();

            WaitTimeEnumerator = new WaitForSeconds(FrameTime);
            if(PlayAtStart)
            {
                IsPlaying = true;
                StartAnimation();
            }
        }

        private IEnumerator AnimationCoroutine()
        {
            while(IsPlaying)
            {
                if(Animations.Length <= 0)
                {
                    Debug.Log("There is no any frames in Velocity2D Animator!");
                    yield break;
                }

                Velocity2DAnimation currentAnimation = default;
                float minDistance = float.PositiveInfinity;

                foreach(var animation in Animations)
                {
                    var velocity = transform.InverseTransformDirection(Rigidbody.linearVelocity);
                    var distance = Vector3.Distance(animation.TargetVelocity.normalized, velocity.normalized);
                    if(minDistance > distance)
                    {
                        minDistance = distance;
                        currentAnimation = animation;
                    }
                }

                if(CurrentAnimation == currentAnimation)
                { 
                    CurrentFrameIndex++;
                }
                else
                {
                    CurrentFrameIndex = 0;
                    CurrentAnimation = currentAnimation;
                }
                Debug.Log(CurrentAnimation.AnimationSprites.Length);
                if(CurrentFrameIndex >= CurrentAnimation.AnimationSprites.Length)
                {
                    if(!ShouldRepeat) yield break;
                    CurrentFrameIndex = 0;
                }

                Renderer.sprite = CurrentAnimation.AnimationSprites[CurrentFrameIndex];
                yield return WaitTimeEnumerator;                
            }
        }
    }
}
