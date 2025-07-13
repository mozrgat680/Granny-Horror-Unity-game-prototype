using UnityEngine;

public class ProximitySound : MonoBehaviour
{
    public Transform grandma;
    public AudioSource proximitySource;

    public float minDistance = 3f;
    public float maxDistance = 20f;

    public float maxVolume = 1f;

    void Start()
    {
        if (!proximitySource.isPlaying)
            proximitySource.Play();
    }

    void Update()
    {
        if (grandma == null || proximitySource == null) return;

        float distance = Vector3.Distance(transform.position, grandma.position);

        // Normalize volume between min and max distance
        float t = Mathf.InverseLerp(maxDistance, minDistance, distance);
        proximitySource.volume = Mathf.Lerp(0f, maxVolume, t);
    }
}
