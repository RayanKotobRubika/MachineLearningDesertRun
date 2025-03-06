using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCubeManager : MonoBehaviour
{
    public static PlayerCubeManager Instance;
    
    [field: SerializeField] public Transform AgentSpawnPosition { get; private set; }
    [field:SerializeField] public GameObject UIInputParent { get; private set; }
    [field:SerializeField] public TextMeshProUGUI UIInputTileAdvancement { get; private set; }
    [field:SerializeField] public TextMeshProUGUI UIOutput { get; private set; }
    [field:SerializeField] public Image UIOutputTile { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
}
