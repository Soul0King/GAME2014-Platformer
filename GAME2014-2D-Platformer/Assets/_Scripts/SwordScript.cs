using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(PolygonCollider2D))]
public class SwordScript : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private PolygonCollider2D polygonCollider;
    private Sprite lastSprite;
    private readonly List<Vector2> physicsShape = new List<Vector2>();

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    // LateUpdate ensures the Animator has already updated the sprite for the current frame
    private void LateUpdate()
    {
        Sprite currentSprite = spriteRenderer.sprite;

        // Only recalculate when the sprite actually changes
        if (currentSprite != lastSprite)
        {
            lastSprite = currentSprite;
            UpdateColliderShape(currentSprite);
        }
    }

    private void UpdateColliderShape(Sprite sprite)
    {
        if (sprite == null)
        {
            polygonCollider.pathCount = 0;
            return;
        }

        int shapeCount = sprite.GetPhysicsShapeCount();
        polygonCollider.pathCount = shapeCount;

        for (int i = 0; i < shapeCount; i++)
        {
            physicsShape.Clear();
            sprite.GetPhysicsShape(i, physicsShape);

            if (spriteRenderer.flipX)
            {
                for (int p = 0; p < physicsShape.Count; p++)
                {
                    Vector2 point = physicsShape[p];
                    point.x = -point.x;
                    physicsShape[p] = point;
                }
            }

            polygonCollider.SetPath(i, physicsShape);
        }
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void SetFacing(bool spawnedOnLeft)
    {
        spriteRenderer.flipX = spawnedOnLeft;
        lastSprite = null; // forces collider rebuild on next LateUpdate
    }

}
