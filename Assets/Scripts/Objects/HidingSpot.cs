using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    public Transform hidePosition;
    private bool playerInZone = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var hiding = other.GetComponent<PlayerHiding>();
            if (hiding != null)
            {
                hiding.EnterHidingZone(this);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var hiding = other.GetComponent<PlayerHiding>();
            if (hiding != null)
            {
                hiding.ExitHidingZone(this);
            }
        }
    }
}
