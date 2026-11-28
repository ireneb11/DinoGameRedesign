using UnityEngine;
using UnityEngine.UI;

public class MarkerAnimation : MonoBehaviour
{
    [Header("Frames de la animación")]
    [SerializeField] private Sprite[] frames;

    [Header("Velocidad")]
    [SerializeField] private float animationSpeed = 8f;

    private Image image;
    private int currentFrame;
    private float timer;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        currentFrame = 0;
        timer = 0f;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0 || image == null)
            return;

        timer += Time.unscaledDeltaTime;

        if (timer >= 1f / animationSpeed)
        {
            timer = 0f;
            currentFrame++;

            if (currentFrame >= frames.Length)
                currentFrame = 0;

            image.sprite = frames[currentFrame];
        }
    }
}