using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           GameManager.instance.GameOver();
           AudioManager.instance.PlaySFX(AudioManager.instance.gameOverSound);
        }
    }
}