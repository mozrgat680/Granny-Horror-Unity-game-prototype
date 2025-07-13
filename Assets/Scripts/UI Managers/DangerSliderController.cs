using UnityEngine;
using UnityEngine.UI;

public class DangerSliderController : MonoBehaviour
{
    public Transform player;
    public Transform grandma;
    public Slider dangerSlider;

    public float maxDangerDistance = 25f; // closer than this = danger

    void Update()
    {
        float dist = Vector3.Distance(player.position, grandma.position);

        float dangerLevel = Mathf.Clamp01(1f - (dist / maxDangerDistance)); // 0 (safe) → 1 (danger)
        dangerSlider.value = dangerLevel;

        // Optional color change
        Color dangerColor = Color.Lerp(Color.green, Color.red, dangerLevel);
        dangerSlider.fillRect.GetComponent<Image>().color = dangerColor;
    }
}
