using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField]private float healthvalue;
    [SerializeField]private AudioClip pickupSound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            SoundManager.instance.PlaySound(pickupSound);
            collision.GetComponent<Health>().AddHealth(healthvalue);
            gameObject.SetActive(false);
        }
    }
}
