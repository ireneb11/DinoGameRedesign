using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PixelFadeIn : MonoBehaviour
{
    [Header("Fundido pixelado")]
    [SerializeField] private int columns = 32;
    [SerializeField] private int rows = 18;
    [SerializeField] private float revealDuration = 2f;
    [SerializeField] private string pixelColorHex = "#0F2D6E";

    private List<Image> pixels = new List<Image>();
    private GameObject pixelCanvas;


    private void Start()
    {
        CreatePixelScreen();
        StartCoroutine(RevealGame());
    }

    private void CreatePixelScreen()
    {
        pixelCanvas = new GameObject("PixelFadeCanvas");

        Canvas canvas = pixelCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = pixelCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        pixelCanvas.AddComponent<GraphicRaycaster>();

        float cellWidth = 1920f / columns;
        float cellHeight = 1080f / rows;

        ColorUtility.TryParseHtmlString(pixelColorHex, out Color pixelColor);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject pixel = new GameObject("Pixel");
                pixel.transform.SetParent(pixelCanvas.transform, false);

                RectTransform rect = pixel.AddComponent<RectTransform>();

                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(cellWidth + 1, cellHeight + 1);

                float posX = -960f + cellWidth * (x + 0.5f);
                float posY = -540f + cellHeight * (y + 0.5f);

                rect.anchoredPosition = new Vector2(posX, posY);

                Image image = pixel.AddComponent<Image>();
                image.color = pixelColor;
                image.raycastTarget = false;

                pixels.Add(image);
            }
        }
    }

    private IEnumerator RevealGame()
    {
        List<Image> shuffledPixels = new List<Image>(pixels);

        // Mezclar los píxeles aleatoriamente
        for (int i = 0; i < shuffledPixels.Count; i++)
        {
            int randomIndex = Random.Range(i, shuffledPixels.Count);

            Image temp = shuffledPixels[i];
            shuffledPixels[i] = shuffledPixels[randomIndex];
            shuffledPixels[randomIndex] = temp;
        }

        float elapsed = 0f;
        int revealed = 0;

        while (elapsed < revealDuration)
        {
            elapsed += Time.deltaTime;

            int target = Mathf.RoundToInt(
                (elapsed / revealDuration) * shuffledPixels.Count
        );

            while (revealed < target && revealed < shuffledPixels.Count)
            {
                shuffledPixels[revealed].enabled = false;
                revealed++;
            }

            yield return null;
        }

        // Asegurar que todos desaparezcan
        foreach (Image pixel in shuffledPixels)
        {
            pixel.enabled = false;
        }

        Destroy(pixelCanvas);
    }
}