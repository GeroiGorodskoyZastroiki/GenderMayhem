using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int Force;

    void Awake()
    {
        var rb = gameObject.GetComponent<Rigidbody2D>();
        var characterRb = GetComponentInParent<Rigidbody2D>();
        if (characterRb != null)
            rb.IgnoreCollisions(characterRb, true);
        transform.parent = null;

        rb.AddForce(new Vector2(gameObject.transform.right.x, gameObject.transform.right.y) * Force, ForceMode2D.Force);
        Destroy(gameObject, 2);
    }

    // private void OnTriggerEnter2D(Collider2D collider)
    // {
    //     if (collider.isTrigger) return;
    //     if (collider.GetComponent<Shell>() || collider.GetComponent<Bullet>() || collider.GetComponent<IWeapon>() != null) return; //летит дальше

    //     var characterHealth = collider.GetComponentInParent<CharacterHealth>();
    //     var characterState = collider.GetComponentInParent<CharacterStateController>();
    //     if (characterHealth != null && characterState != null && collider == characterState.DataSO.Data.TorsoCollider)
    //         characterHealth.Die(transform.position);

    //     Destroy(gameObject);
    // }
}
