using UnityEngine;

public class HeartBeatController : MonoBehaviour
{
    public Transform grandma;
    public Transform player;
    public AudioSource heartbeatSource;

    public float maxVolume = 1f;
    public float maxDistance = 20f;

    void Update()
    {
        float distance = Vector3.Distance(grandma.position, player.position);

        if (distance < maxDistance)
        {
            if (!heartbeatSource.isPlaying)
                heartbeatSource.Play();

            float t = 1f - (distance / maxDistance); // closer = stronger
            heartbeatSource.volume = Mathf.Lerp(0f, maxVolume, t);
            heartbeatSource.pitch = Mathf.Lerp(1f, 1.5f, t); // faster heartbeat
        }
        else
        {
            heartbeatSource.volume = 0f;
            if (heartbeatSource.isPlaying) heartbeatSource.Stop();
        }
    }
}
