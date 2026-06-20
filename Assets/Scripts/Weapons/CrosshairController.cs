using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    public RectTransform crosshair;

    public float normalSize = 20f;
    public float shootingSize = 40f;
    public float speed = 10f;

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            crosshair.sizeDelta = Vector2.Lerp(
                crosshair.sizeDelta,
                new Vector2(shootingSize, shootingSize),
                Time.deltaTime * speed
            );
        }
        else
        {
            crosshair.sizeDelta = Vector2.Lerp(
                crosshair.sizeDelta,
                new Vector2(normalSize, normalSize),
                Time.deltaTime * speed
            );
        }
    }
}
