using UnityEngine;
using UnityEngine.UI;

namespace SpS.UI
{
    [RequireComponent(typeof(Image))]
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Health Health;
        private Image Image;

        private void Start()
        {
            Image = GetComponent<Image>();
        }

        private void OnGUI()
        {
            Image.fillAmount = Health.Value / Health.MaxValue;
        }
    }
}