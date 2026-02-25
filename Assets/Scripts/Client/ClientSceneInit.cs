using UnityEngine;
using Zenject;

public class ClientSceneInit : MonoBehaviour
{
    [Inject] private DiContainer diContainer;
    [SerializeField] private GameObject client;

    private void Awake()
    {
        diContainer.InstantiatePrefab(client);
    }
}
