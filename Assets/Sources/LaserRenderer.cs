using System.Collections;
using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Renders a laser between 2 points
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LaserRenderer : MonoBehaviour
    {
        private LineRenderer LineRenderer;
        [SerializeField] private float Duration;

        private Coroutine RenderCoroutineInstance;

        private void Start()
        {
            LineRenderer = GetComponent<LineRenderer>();
            LineRenderer.positionCount = 2;
        }

        public void Render(Vector3 firstPoint, Vector3 secondPoint)
        {
            if(RenderCoroutineInstance != null)
            {
                StopCoroutine(RenderCoroutineInstance);
            }

            StartCoroutine(RenderCoroutine(firstPoint, secondPoint));
        }

        private IEnumerator RenderCoroutine(Vector3 firstPoint, Vector3 secondPoint)
        {
            LineRenderer.enabled = true;
            LineRenderer.SetPosition(0, firstPoint);
            LineRenderer.SetPosition(1, secondPoint);

            yield return new WaitForSeconds(Duration);

            LineRenderer.enabled = false;
        }
    }
}