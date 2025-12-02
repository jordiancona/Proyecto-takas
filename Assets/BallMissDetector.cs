using UnityEngine;

public class BallMissDetector : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            Debug.Log("Tiro fallado (bola tocó el piso)");

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.RegisterShot(false); // tiro fallado
            }
        }
    }
}