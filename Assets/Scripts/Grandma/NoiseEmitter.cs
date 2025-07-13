using UnityEngine;

public class NoiseEmitter : MonoBehaviour
{
    public float noiseRange = 6f;

    public void MakeNoise()
    {
        Collider[] listeners = Physics.OverlapSphere(transform.position, noiseRange);
        foreach (Collider col in listeners)
        {
            GrandmaAI ai = col.GetComponent<GrandmaAI>();
            if (ai != null)
            {
                ai.HearSound(transform.position);
            }
        }
    }
}
