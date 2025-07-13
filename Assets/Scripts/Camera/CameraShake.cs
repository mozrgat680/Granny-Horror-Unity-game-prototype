using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public Transform grandma;
    public Transform player;

    public float maxDistance = 15f;
    public float shakeIntensity = 0.05f;

    private Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    void Update()
    {
        float dist = Vector3.Distance(grandma.position, player.position);
        if (dist < maxDistance)
        {
            float intensity = Mathf.Lerp(0f, shakeIntensity, 1f - dist / maxDistance);
            Vector3 shake = Random.insideUnitSphere * intensity;
            transform.localPosition = originalPos + shake;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }
}
