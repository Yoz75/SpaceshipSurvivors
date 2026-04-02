using CSC;
using TMPro;
using UnityEngine;

namespace SpS
{
    public class DefeatUI : MonoBehaviour
    {
        [SerializeField] private GameObject UIPanel;
        [SerializeField] private TMP_Text AchievedLevelText;

        private PlayerExperience PlayerXP;
        private const string PlayerTag = "Player";

        private void Start()
        {
            PlayerXP = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerExperience>();
            UIPanel.SetActive(false);

            GameState.Instance.StateChanged += (state) =>
            { 
                if (state == State.Defeat)
                {
                    UIPanel.SetActive(true);
                    AchievedLevelText.text = PlayerXP.CurrentLevel.ToString();
                }
            };
        }
    }
}