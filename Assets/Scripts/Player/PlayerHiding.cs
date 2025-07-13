using UnityEngine;

public class PlayerHiding : MonoBehaviour
{
    private bool isHiding = false;
    private HidingSpot currentSpot;

    public void EnterHidingZone(HidingSpot spot)
    {
        currentSpot = spot;
        HideAt(spot.hidePosition);
    }

    public void ExitHidingZone(HidingSpot spot)
    {
        if (isHiding && currentSpot == spot)
        {
            Unhide();
        }
    }

    void HideAt(Transform pos)
    {
        isHiding = true;
        transform.position = pos.position;
        // Disable movement here if needed
    }

    void Unhide()
    {
        isHiding = false;
        // Re-enable movement here if disabled
    }

    public bool IsHiding() => isHiding;

    public void ForceUnhide()
    {
        if (isHiding)
        {
            Debug.Log("Forced unhide by Grandma");
            isHiding = false;
            // Reactivate player controller or mesh etc.
        }
    }

}
