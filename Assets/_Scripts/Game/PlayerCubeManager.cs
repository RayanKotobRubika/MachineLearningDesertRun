using System;
using UnityEngine;

public class PlayerCubeManager : MonoBehaviour
{
    public static PlayerCubeManager Instance;
    
    [field: SerializeField] public Transform AgentSpawnPosition { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
}
