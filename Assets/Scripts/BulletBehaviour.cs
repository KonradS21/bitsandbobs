using UnityEngine;
using static Unity.Collections.AllocatorManager;
using static UnityEngine.GraphicsBuffer;

public class BulletBehaviour : MonoBehaviour
{
    public float OnscreenDelay = 3f;
    private PlayerBehavior myPlayerBehav; 
    void Start()
    {
        myPlayerBehav = GameObject.Find("Player").GetComponent<PlayerBehavior>();
        Invoke(nameof(deleteBullet), OnscreenDelay);
       // Destroy(this.gameObject, OnscreenDelay);
    }

    // Update is called once per frame
    void deleteBullet()
    {
        myPlayerBehav.disableSound();
        Destroy(this.gameObject);
    }
}
