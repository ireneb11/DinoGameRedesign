
using UnityEngine;
using UnityEngine.UI;


public class GameOverAnimation : MonoBehaviour
{
    [Header("Frames de la animación")]
    public Sprite[] frames;

    [Header("Velocidad")]
    public float framesPerSecond = 8f;

    private Image image;
    private int frame;
    private float timer;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        frame = 0;
        timer = 0f;

        if (image != null && frames.Length > 0)
        {
            image.sprite = frames[0];
        }
    }

    private void Update()
    {
        if (frames == null || frames.Length <= 1) return;

        timer += Time.deltaTime;

        if (timer >= 1f / framesPerSecond)
        {
            timer = 0f;
            frame++;

            if (frame >= frames.Length)
                frame = 0;

            image.sprite = frames[frame];
        }
    }
}
