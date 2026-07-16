using UnityEngine;

public class TileFog : MonoBehaviour
{
    public int textureSize = 256;
    public float revealRadius = 10f;
    public Transform player;
    public Renderer fogRenderer;

    private Texture2D fogTexture;
    private Color32[] pixels;

    void Start()
    {
        fogTexture = new Texture2D(textureSize, textureSize, TextureFormat.R8, false);
        pixels = new Color32[textureSize * textureSize];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(255, 255, 255, 255); // 初始全遮挡

        fogTexture.SetPixels32(pixels);
        fogTexture.Apply();
        fogRenderer.material.SetTexture("_MainTex", fogTexture);
    }

    void Update()
    {
        RevealAtPosition(player.position);
    }

    void RevealAtPosition(Vector3 worldPos)
    {
        // 将世界坐标映射到贴图UV
        Vector3 localPos = transform.InverseTransformPoint(worldPos);
        float u = (localPos.x + 0.5f * transform.localScale.x) / transform.localScale.x;
        float v = (localPos.z + 0.5f * transform.localScale.z) / transform.localScale.z;

        int px = Mathf.RoundToInt(u * textureSize);
        int py = Mathf.RoundToInt(v * textureSize);
        int radius = Mathf.RoundToInt((revealRadius / transform.localScale.x) * textureSize);

        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                int tx = px + x;
                int ty = py + y;
                if (tx >= 0 && ty >= 0 && tx < textureSize && ty < textureSize)
                {
                    float dist = Mathf.Sqrt(x * x + y * y) / radius;
                    if (dist < 1)
                    {
                        byte current = pixels[ty * textureSize + tx].r;
                        byte newVal = (byte)(dist * 255);
                        if (newVal < current) pixels[ty * textureSize + tx] = new Color32(newVal, newVal, newVal, 255);
                    }
                }
            }
        }
        fogTexture.SetPixels32(pixels);
        fogTexture.Apply();
    }
}