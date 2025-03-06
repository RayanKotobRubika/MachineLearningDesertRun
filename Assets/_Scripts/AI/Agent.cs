using System;
using UnityEngine;

public class Agent : MonoBehaviour
{
    public NeuralNetwork Network;
    public float Fitness { get; set; }
    private PlayerCube _playerCube;
    private SpriteRenderer _spriteRenderer;
    private float[] _inputs;

    private void Awake()
    {
        _playerCube = GetComponent<PlayerCube>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        InputUpdate();
        OutUpdate();
        FitnessUpdate();
    }

    public void ResetAgent()
    {
        _inputs = new float[Network.Layers[0]];

        if (!_playerCube.enabled) _playerCube.enabled = true;
        transform.position = PlayerCubeManager.Instance.AgentSpawnPosition.position;
        
        _playerCube.Reset();

        Fitness = 0f;
    }

    private void InputUpdate()
    {
        Vector2 offsetedPos = transform.position + Vector3.up * 3f;

        _inputs[0] = GetObjectAt(offsetedPos, 0, 1);
        _inputs[1] = GetObjectAt(offsetedPos, 0, 2);
        
        _inputs[2] = GetObjectAt(offsetedPos, 1, 0);
        _inputs[3] = GetObjectAt(offsetedPos, 1, 1);
        _inputs[4] = GetObjectAt(offsetedPos, 1, 2);
        _inputs[5] = GetObjectAt(offsetedPos, 1, 3);
        _inputs[6] = GetObjectAt(offsetedPos, 1, 4);
        _inputs[7] = GetObjectAt(offsetedPos, 1, 5);
        
        _inputs[8] = GetObjectAt(offsetedPos, 2, 0);
        _inputs[9] = GetObjectAt(offsetedPos, 2, 1);
        _inputs[10] = GetObjectAt(offsetedPos, 2, 2);
        _inputs[11] = GetObjectAt(offsetedPos, 2, 3);
        _inputs[12] = GetObjectAt(offsetedPos, 2, 4);
        _inputs[13] = GetObjectAt(offsetedPos, 2, 5);
        _inputs[14] = GetObjectAt(offsetedPos, 2, 6);
        _inputs[15] = GetObjectAt(offsetedPos, 2, 7);
        
        _inputs[16] = GetObjectAt(offsetedPos, 3, 0);
        _inputs[17] = GetObjectAt(offsetedPos, 3, 1);
        _inputs[18] = GetObjectAt(offsetedPos, 3, 2);
        _inputs[19] = GetObjectAt(offsetedPos, 3, 3);
        _inputs[20] = GetObjectAt(offsetedPos, 3, 4);
        _inputs[21] = GetObjectAt(offsetedPos, 3, 5);
        _inputs[22] = GetObjectAt(offsetedPos, 3, 6);
        _inputs[23] = GetObjectAt(offsetedPos, 3, 7);
        
        _inputs[24] = GetObjectAt(offsetedPos, 4, 0);
        _inputs[25] = GetObjectAt(offsetedPos, 4, 1);
        _inputs[26] = GetObjectAt(offsetedPos, 4, 2);
        _inputs[27] = GetObjectAt(offsetedPos, 4, 3);
        _inputs[28] = GetObjectAt(offsetedPos, 4, 4);
        _inputs[29] = GetObjectAt(offsetedPos, 4, 5);
        _inputs[30] = GetObjectAt(offsetedPos, 4, 6);
        _inputs[31] = GetObjectAt(offsetedPos, 4, 7);
        
        _inputs[32] = GetObjectAt(offsetedPos, 5, 1);
        _inputs[33] = GetObjectAt(offsetedPos, 5, 2);
        _inputs[34] = GetObjectAt(offsetedPos, 5, 3);
        _inputs[35] = GetObjectAt(offsetedPos, 5, 4);
        _inputs[36] = GetObjectAt(offsetedPos, 5, 5);
        _inputs[37] = GetObjectAt(offsetedPos, 5, 6);
        _inputs[38] = GetObjectAt(offsetedPos, 5, 7);
        
        
        _inputs[39] = GetObjectAt(offsetedPos, 6, 4);
        _inputs[40] = GetObjectAt(offsetedPos, 6, 5);
        _inputs[41] = GetObjectAt(offsetedPos, 6, 6);
        _inputs[42] = GetObjectAt(offsetedPos, 6, 7);
    }
    
    private float GetObjectAt(Vector2 position, int x, int y)
    {
        Collider2D overlapPoint = Physics2D.OverlapPoint(position - Vector2.up * y + Vector2.right * x);

        if (overlapPoint == null) return 0f;
        
        if (overlapPoint.GetComponent<TerrainCollision>() != null)
            return 0f;
        if (overlapPoint.GetComponent<SpikeCollision>() != null)
            return -1f;

        return 0f;
    }

    private void OutUpdate()
    {
        Network.FeedForward(_inputs);

        _playerCube.PlayerInput = Network.Neurons[^1][0];
    }

    private void FitnessUpdate()
    {
        Fitness = transform.position.x - PlayerCubeManager.Instance.AgentSpawnPosition.position.x;
    }

    public void SetFirstMaterial()
    {
        _spriteRenderer.color = Color.red;
    }

    public void SetDefaultMaterial()
    {
        _spriteRenderer.color = Color.blue;
    }
    
    public void SetMutatedMaterial()
    {
        _spriteRenderer.color = Color.green;
    }
    
}