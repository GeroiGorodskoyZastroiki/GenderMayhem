using UnityEngine;
using VContainer;

public class Concrete1 : MonoBehaviour
{
    [Inject] private IConcrete2DataRead _con2;
    [Inject] private IConcrete2InstanceDataRead _instanceData;

    void Start()
    {
        Debug.Log(_instanceData.Collider);
    }

}
