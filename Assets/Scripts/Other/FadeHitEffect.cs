using UnityEngine;

public class FadeHitEffect : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color originalColor;

    [SerializeField] private float flashIntensity = 1f;
    [SerializeField] private float fadeSpeed = 6f;

    private float currentIntensity = 0f;

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        originalColor = objectRenderer.material.color;
    }

    public void OnHit()
    {
        currentIntensity = flashIntensity;
    }

    private void Update()
    {
        if (currentIntensity > 0)
        {
            currentIntensity -= fadeSpeed * Time.deltaTime;

            Color flashColor = Color.Lerp(originalColor, Color.red, currentIntensity);
            objectRenderer.material.color = flashColor;
        }
    }
}