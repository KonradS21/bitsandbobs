using UnityEngine;

public class ItemBehaviour : MonoBehaviour
{
    public GameBehaviour GameManager;
    private bool _collected = false;

    void Start()
    {
        if (GameManager == null)
        {
            GameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!_collected && other.CompareTag("Player"))
        {
            _collected = true;
            GameManager.Health += 20;
            Destroy(gameObject);
        }
    }
}