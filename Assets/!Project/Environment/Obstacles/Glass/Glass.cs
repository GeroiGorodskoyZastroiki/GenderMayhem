using Sirenix.OdinInspector;
using UnityEngine;
using VContainer;

public class Glass : MonoBehaviour
{
    #region Values
    public bool IsBroken;
    public Sprite Broken;
    public AudioClip Break;
    public AudioClip Walk;
    [MinValue(0)][MaxValue(1)] public float GlassWalkPlayChance;

    //[Inject] private CharacterStateControllerData _characterStateData;
    #endregion

    // public void BreakGlass()
    // {
    //     var spriteRenderer = GetComponent<SpriteRenderer>();
    //     if (spriteRenderer.sprite == Broken) return;
    //     spriteRenderer.sprite = Broken;
    //     spriteRenderer.size = new Vector2(spriteRenderer.size.x, 16);
    //     GetComponent<AudioSource>().PlayOneShot(Break);
    //     GetComponent<BoxCollider2D>().isTrigger = true;
    //     IsBroken = true;
    // }

    // void OnTriggerStay2D(Collider2D collider)
    // {
    //     if (!IsBroken) return;
    //     var characterHealth = collider.GetComponentInParent<CharacterHealth>();
    //     var characterState = collider.GetComponentInParent<CharacterStateController>();
    //     if (Random.value > GlassWalkPlayChance || characterHealth == null || (characterState != null && characterState.DataSO.Data.TorsoCollider != collider)) return;
    //     if (collider.attachedRigidbody.linearVelocity.magnitude == 0) return; // потом если не будет работать для ии, то сделать через is

    //     GetComponent<AudioSource>().PlayOneShot(Walk);
    // }

    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     // Оружие = Item + IWeapon компонент (Gun/Melee)
    //     if (collision.collider.TryGetComponent(out Item item) && item.GetComponent<IWeapon>() != null)
    //         if (item.Rigidbody.linearVelocity.magnitude > 20)
    //             BreakGlass();
    // }

    // void OnTriggerEnter2D(Collider2D collider)
    // {
    //     if (collider.gameObject.GetComponent<Bullet>())
    //         BreakGlass();

    //     var playerScope = collider.GetComponentInParent<PlayerLifetimeScope>();
    //     var characterState = collider.GetComponentInParent<CharacterStateController>();
    //     if (playerScope != null && characterState != null)
    //         if (characterState.DataSO.Data.AttackCollider == collider && _characterStateData.StateId == CharacterStateId.Attack)
    //             BreakGlass();
    // }
}
