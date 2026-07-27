using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ItemLayerChanger : MonoBehaviour
{
    [SerializeField] private ItemLayerChangerDataSO _layerChangerData;
    public ItemLayerChangerDataSO Data => _layerChangerData;

    private void FixedUpdate()
    {
        Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();

        if (rigidbody.linearVelocity.magnitude <= Data.IgnoreVelocity)
        {
            if (rigidbody.linearVelocity.magnitude <= Data.SleepVelocity)
                rigidbody.simulated = false;
            gameObject.layer = Data.IgnoreCollisionsLayer;
        }
        else gameObject.layer = Data.ItemsLayer;
    }
}
