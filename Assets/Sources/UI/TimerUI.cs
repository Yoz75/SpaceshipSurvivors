using CSC;
using TMPro;
using UnityEngine;

namespace SpS
{
    public class TimerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text Text;

        private float Timer;
        private bool IsPaused;

        private void Start()
        {
            GameState.Instance.StateChanged += (state) =>
            {
                if(state == State.Pause)
                {
                    IsPaused = true;
                }
                else if(state == State.Defeat)
                {
                    Destroy(gameObject);
                }
                else
                {
                    IsPaused = false;
                }
            };
        }

        private void Update()
        {
            if(IsPaused) return;
            Timer += Time.deltaTime;    
        }

        private void OnGUI()
        {
            Text.text = Timer.ToString("0.00");
        }
    }
}