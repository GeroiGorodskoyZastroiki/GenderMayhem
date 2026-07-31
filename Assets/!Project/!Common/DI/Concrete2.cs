using UnityEngine;
using VContainer;

public class Concrete2 : MonoBehaviour
{
    [field: SerializeField] public Concrete2DataSO SO {get; private set;}
    [Inject] public Concrete2Data Data {get; private set;}
    [field: SerializeField] public Concrete2InstanceData InstanceData {get; private set;}

    void Awake()
    {
        Data.Aboba = true;
    }

    void Start()
    {
        Debug.Log(Data.Aboba);
    }
}
