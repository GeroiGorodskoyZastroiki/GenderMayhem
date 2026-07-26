using UnityEngine;

[RequireComponent(typeof(AudioSourceEmitter))]
[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Item : MonoBehaviour
{
    # region Data
    [SerializeField] private ItemDataSO _itemData;
    public ItemDataSO Data => _itemData;
    public EventsGroup EventsGroup;
    #endregion

    #region References
    [HideInInspector] public Rigidbody2D Rigidbody;
    [HideInInspector] public PolygonCollider2D Collider;
    [HideInInspector] public AudioSource AudioSource;
    [HideInInspector] public AudioSourceEmitter AudioSourceEmitter;
    [HideInInspector] public SpriteRenderer SpriteRenderer;
    #endregion

    public virtual void Start()
    {
        AudioSource = GetComponent<AudioSource>();
        Rigidbody = GetComponent<Rigidbody2D>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Collider = GetComponent<PolygonCollider2D>();
        AudioSourceEmitter = GetComponent<AudioSourceEmitter>();
    }
}
