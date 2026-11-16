using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Fits the level scene to the screen: sizes the camera to a fixed world width, places the
    /// board in the space under the HUD, and sizes the frame, mask and background around it.
    /// </summary>
    public class BoardLayout : MonoBehaviour
    {
        /// <summary>World units visible across the screen. Matches the 1125 px wide UI at 100 px per unit.</summary>
        public const float ReferenceWidth = 11.25f;

        /// <summary>World units visible down the screen at the 9:16 design aspect.</summary>
        public const float ReferenceHeight = 20f;

        [SerializeField] private Camera worldCamera;
        [SerializeField] private SpriteRenderer background;
        [SerializeField] private SpriteRenderer frame;
        [SerializeField] private SpriteMask itemMask;
        [SerializeField] private float topReserved = 5.3f;
        [SerializeField] private float bottomMargin = 0.9f;
        [SerializeField] private float framePadding = 0.2f;

        // Cube sprites rise a little above their cell, so the frame and mask leave room for the top row.
        private const float TopLip = 0.16f;

        public void Apply(Board board)
        {
            // Portrait screens fit the reference width. Screens wider than 9:16 fit the reference
            // height instead, so the board is never cut off and extra space appears at the sides.
            float screenHeight = Mathf.Max(ReferenceWidth / worldCamera.aspect, ReferenceHeight);
            worldCamera.orthographicSize = screenHeight * 0.5f;
            Vector3 cameraPosition = worldCamera.transform.position;

            float areaBottom = cameraPosition.y - screenHeight * 0.5f + bottomMargin;
            float areaTop = cameraPosition.y + screenHeight * 0.5f - topReserved;
            board.transform.position = new Vector3(cameraPosition.x, (areaBottom + areaTop) * 0.5f, 0f);

            Vector2 gridSize = board.WorldSize;
            var center = new Vector3(0f, TopLip * 0.5f, 0f);

            frame.transform.localPosition = center;
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.size = new Vector2(gridSize.x + framePadding * 2f, gridSize.y + TopLip + framePadding * 2f);

            itemMask.sprite = CreateUnitSprite();
            itemMask.transform.localPosition = center;
            itemMask.transform.localScale = new Vector3(gridSize.x, gridSize.y + TopLip, 1f);

            FitBackground(screenHeight * worldCamera.aspect, screenHeight, cameraPosition);
        }

        /// <summary>Scales the background so it covers the whole screen without distortion.</summary>
        private void FitBackground(float screenWidth, float screenHeight, Vector3 cameraPosition)
        {
            if (background == null || background.sprite == null) return;

            Vector2 spriteSize = background.sprite.bounds.size;
            float scale = Mathf.Max(screenWidth / spriteSize.x, screenHeight / spriteSize.y);
            background.transform.localScale = new Vector3(scale, scale, 1f);
            background.transform.position = new Vector3(cameraPosition.x, cameraPosition.y, 0f);
        }

        /// <summary>A plain white 1x1 unit square, used as the shape of the sprite mask.</summary>
        private static Sprite CreateUnitSprite()
        {
            var texture = new Texture2D(4, 4);
            var pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }
    }
}
