using UnityEngine;

public class ItemBehaviour : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Debug.LogFormat("Item collected: {0}", this.name);
            Destroy(this.transform.gameObject);
        }
    }
}