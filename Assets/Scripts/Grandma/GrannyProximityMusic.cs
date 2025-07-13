using UnityEngine;

public class GrannyProximityMusic : MonoBehaviour
{
    public Transform player;
    public Transform grandma;
    public AudioSource tensionAudio;
    public float maxDistance = 25f; // Distance at which volume is 0

    void Update()
    {
        float distance = Vector3.Distance(player.position, grandma.position);
        float volume = Mathf.Clamp01(1 - (distance / maxDistance)); // Inverse volume
        tensionAudio.volume = volume;
    }
}
