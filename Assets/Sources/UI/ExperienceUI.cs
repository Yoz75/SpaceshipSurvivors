using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpS.UI
{
    [RequireComponent(typeof(Image))]
    public class ExperienceUI : MonoBehaviour
    {
        [SerializeField] private PlayerExperience Experience;
        [SerializeField] private TMP_Text CurrentLevelText;
        private Image Image;

        private void Start()
        {
            Image = GetComponent<Image>();
        }

        private void OnGUI()
        {
            Image.fillAmount = (float)Experience.Score / Experience.CurrentLevelMaxScore;
            CurrentLevelText.text = Experience.CurrentLevel.ToString();
        }
    }
}