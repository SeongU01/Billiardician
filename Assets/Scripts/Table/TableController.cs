using UnityEngine;

namespace Billiardician
{
    [DisallowMultipleComponent]
    public class TableController : MonoBehaviour
    {
        #region Constants

        private const float MinDimension = 0.01f;

        #endregion

        #region Fields

        [Header("Play Area")]
        [SerializeField, Min(MinDimension)]
        private float playWidth = 15f;

        [SerializeField, Min(MinDimension)]
        private float playHeight = 6f;

        [SerializeField, Min(MinDimension)]
        private float cushionThickness = 0.5f;

        [Header("Appearance")]
        [SerializeField]
        private Sprite squareSprite = null;

        [SerializeField]
        private Color floorColor = new Color32(23, 95, 86, 255);

        [SerializeField]
        private Color cushionColor = new Color32(205, 155, 85, 255);

        #endregion

        #region Unity Methods

        private void Awake()
        {
            if (null == squareSprite)
            {
                Debug.LogError("TableController : Square sprite is not assigned.", this);
                return;
            }

            if (0f >= squareSprite.bounds.size.x || 0f >= squareSprite.bounds.size.y)
            {
                Debug.LogError("TableController : Square sprite must be positive values.", this);
                return;
            }

            static bool IsValidDimension(float value) => value >= MinDimension && !float.IsInfinity(value);

            if (!IsValidDimension(playWidth) || !IsValidDimension(playHeight) || !IsValidDimension(cushionThickness))
            {
                Debug.LogError($"TableController : Play area width, height, and cushion thickness must each be finite and at least {MinDimension}.", this);
                return;
            }

            CreatePart("Floor", Vector2.zero, new Vector2(playWidth, playHeight), floorColor);

            CreateCushions();
        }
        #endregion

        #region private Methods
        private GameObject CreatePart(
             string partName,
             Vector2 center,
             Vector2 size,
             Color color)
        {
            GameObject part = new GameObject(partName);
            part.layer = gameObject.layer;

            part.transform.SetParent(transform, false);

            Bounds bounds = squareSprite.bounds;

            Vector2 scale = new Vector2(size.x / bounds.size.x, size.y / bounds.size.y);

            part.transform.localScale = new Vector3(scale.x, scale.y, 1f);

            part.transform.localPosition = center - Vector2.Scale(bounds.center, scale);

            SpriteRenderer spriteRenderer = part.AddComponent<SpriteRenderer>();

            spriteRenderer.sprite = squareSprite;
            spriteRenderer.color = color;

            return part;
        }

        private void CreateCushions()
        {
            float sideOffset = (playWidth + cushionThickness) * 0.5f;

            Vector2 sideSize = new Vector2(cushionThickness, playHeight);

            CreateCushion("Left Cushion", Vector2.left * sideOffset, sideSize);

            CreateCushion("Right Cushion", Vector2.right * sideOffset, sideSize);
            // 상하 쿠션이 좌우 쿠션의 끝까지 덮어 네 모서리를 닫는다.
            float endOffset = (playHeight + cushionThickness) * 0.5f;

            Vector2 endSize = new Vector2(playWidth + 2f * cushionThickness, cushionThickness);

            CreateCushion("Top Cushion", Vector2.up * endOffset, endSize);

            CreateCushion("Bottom Cushion", Vector2.down * endOffset, endSize);
        }

        private void CreateCushion(
            string partName,
            Vector2 center,
            Vector2 size)
        {
            GameObject cushion = CreatePart(
                partName,
                center,
                size,
                cushionColor);

            BoxCollider2D box =
                cushion.AddComponent<BoxCollider2D>();

            // Transform의 배율이 충돌체에도 적용되므로
            // 원본 스프라이트 크기를 사용한다.
            box.size = squareSprite.bounds.size;
            box.offset = squareSprite.bounds.center;
        }
        #endregion
    }
}
