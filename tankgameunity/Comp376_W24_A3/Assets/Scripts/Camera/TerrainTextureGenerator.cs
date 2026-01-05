using UnityEngine;

public class TerrainTextureGenerator : MonoBehaviour
{
    [Header("Texture Settings")]
    public int textureSize = 512; // Size of the generated texture
    public Texture2D baseTexture; // Base texture to be tiled
    public float tilingMultiplier = 100f; // Multiplier for controlling the tiling scale



    void Start()
    {
        // Check if the base texture is assigned
        if (baseTexture != null)
        {
            // Generate a tiled texture
            Texture2D tiledTexture = GenerateTiledTexture();
            // Apply the generated texture to the object's renderer
            ApplyTexture(tiledTexture);
        }
        else return;
    }

    // Generates a tiled texture using the base texture
    Texture2D GenerateTiledTexture()
    {
        Texture2D texture = new Texture2D(textureSize, textureSize); // Create a new texture

        // Loop through each pixel in the texture
        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                // Calculate UV coordinates for tiling
                float u = (x / (float)textureSize) * tilingMultiplier;
                float v = (y / (float)textureSize) * tilingMultiplier;

                // Get the color from the base texture using bilinear interpolation
                Color pixelColor = baseTexture.GetPixelBilinear(u % 1f, v % 1f);

                // Set the pixel color in the generated texture
                texture.SetPixel(x, y, pixelColor);
            }
        }

        texture.Apply(); // Apply changes to the texture
        return texture;
    }

    // Applies the generated texture to the renderer's material
    void ApplyTexture(Texture2D texture)
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.mainTexture = texture; // Set the generated texture as the main texture
            renderer.material.mainTextureScale = new Vector2(tilingMultiplier, tilingMultiplier); // Set the tiling scale
        }
    }
}
