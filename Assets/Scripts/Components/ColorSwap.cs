using UnityEngine;

public class ColorSwap : MonoBehaviour
{
  [SerializeField] private SpriteRenderer spriteRenderer;
  [SerializeField] private Color32[] targetColor;
  [SerializeField] private Color32[] replacementColor;

  public void SetReplacementColor(Color32[] colors, Rect spriteRect)
  {
    replacementColor = colors;
    SwapTextureColors(targetColor, replacementColor, spriteRect);
  }

  public void SwapTextureColors(Color32[] targetColor, Color32[] replacementColor, Rect spriteRect)
  {
    int targetColorLength = targetColor.Length;
    Texture2D originalTex = spriteRenderer.sprite.texture;

    Texture2D modifiedTex = new Texture2D(originalTex.width, originalTex.height);
    modifiedTex.filterMode = FilterMode.Point;

    Color32[] pixels = originalTex.GetPixels32();

    for (int i = 0; i < pixels.Length; i++)
    {
      for (int j = 0; j < targetColorLength; j++)
      {
        if (pixels[i].r == targetColor[j].r &&
            pixels[i].g == targetColor[j].g &&
            pixels[i].b == targetColor[j].b &&
            pixels[i].a == targetColor[j].a)
        {
          pixels[i] = replacementColor[j];
        }
      }
    }

    modifiedTex.SetPixels32(pixels);
    modifiedTex.Apply();

    Rect rect = spriteRect;
    Vector2 pivot = new Vector2(0.5f, 0.5f);
    spriteRenderer.sprite = Sprite.Create(modifiedTex, rect, pivot, spriteRenderer.sprite.pixelsPerUnit);
  }
}