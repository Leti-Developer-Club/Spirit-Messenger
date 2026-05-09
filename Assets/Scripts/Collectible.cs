using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int beadValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.instance.AddBead(beadValue);
            AudioManager.instance.PlaySFX(AudioManager.instance.beadCollectSound);
            Destroy(gameObject);
            
        }
    }
}