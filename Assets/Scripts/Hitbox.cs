using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public System.Action<Collider2D, float> HitFunc;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        float damage = collision.transform.localScale.z;
        if (damage <= 0) { return; }
        HitFunc?.Invoke(collision, damage);
    }
}
