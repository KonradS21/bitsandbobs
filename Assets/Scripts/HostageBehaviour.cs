using UnityEngine;

public class HostageBehaviour : MonoBehaviour
{
    public GameBehaviour GameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager != null)
        {
            GameManager.Hostage++;
        }

        gameObject.SetActive(false);
    }
}