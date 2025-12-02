using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Canasta válida");

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.RegisterShot(true); // tiro acertado
            }
            else
            {
                Debug.LogWarning("ScoreManager.Instance es null");
            }
        }
    }
}