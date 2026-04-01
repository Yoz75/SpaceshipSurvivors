using UnityEngine;

namespace SpS
{
    public class ExperiencePickUp : MonoBehaviour
    {
        [SerializeField] private int Score;
        private const string PlayerTag = "Player";

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.gameObject.CompareTag(PlayerTag))
            { 
                PlayerExperience experience = collision.gameObject.GetComponent<PlayerExperience>();
                experience.AddScore(Score);
                Destroy(gameObject);
            }
        }
    }
}