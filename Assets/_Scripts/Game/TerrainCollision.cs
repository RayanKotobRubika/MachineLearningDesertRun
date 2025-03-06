using UnityEngine;

public class TerrainCollision : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out PlayerCube cube)) return;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;

            if (!(normal.y > 0.5f)) continue;
            
            cube.Die();
        }
    }
}
