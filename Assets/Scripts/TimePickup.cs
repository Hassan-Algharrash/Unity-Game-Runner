using UnityEngine;

public class TimePickup : MonoBehaviour

{
    public float bonusTime = 10f;

    public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TimerSystem timer = FindFirstObjectByType<TimerSystem>();

            if (timer != null)
            {
                timer.timeRemaining += bonusTime;
            }

            PickupManager manager = FindFirstObjectByType<PickupManager>();

                if (manager != null)
                {
                    manager.PickupCollected();
                }
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                Destroy(gameObject);
        }
    }

    void Update()
{
    transform.Rotate(0, 90 * Time.deltaTime, 0);
}

}
