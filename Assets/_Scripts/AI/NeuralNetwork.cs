using System;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class NeuralNetwork
{   
    [JsonProperty] public int[] Layers = {44, 40, 25, 1};
    [JsonProperty] public float[][] Neurons;
    [JsonProperty] public float[][][] Axons;
    
    public NeuralNetwork() 
    {}

    public NeuralNetwork(int[] layersModel)
    {
        Layers = new int[layersModel.Length];

        for (int x = 0; x < layersModel.Length; x++)
        {
            Layers[x] = layersModel[x];
        }

        InitNeurons();
        InitAxones();
    }

    private void InitNeurons()
    {
        Neurons = new float[Layers.Length][];

        for (int x = 0; x < Layers.Length; x++)
        {
            Neurons[x] = new float[Layers[x]];
        }
    }

    private void InitAxones()
    {
        Axons = new float[Neurons.Length - 1][][];
        
        for (int x = 0; x < Neurons.Length - 1; x++)
        {
            Axons[x] = new float[Neurons[x].Length][];

            for (int y = 0; y < Neurons[x].Length; y++)
            {
                Axons[x][y] = new float[Neurons[x + 1].Length];

                for (int z = 0; z < Neurons[x + 1].Length; z++)
                {
                    Axons[x][y][z] = Random.Range(-1f, 1f);
                }
            }
        }
    }

    public void FeedForward(float[] inputs)
    {
        for (int x = 0; x < inputs.Length; x++)
        {
            Neurons[0][x] = inputs[x];
        }

        for (int x = 1; x < Neurons.Length; x++)
        {
            for (int y = 0; y < Neurons[x].Length; y++)
            {
                float sum = 0;
                
                for (int z = 0; z < Neurons[x - 1].Length; z++)
                {
                    sum += Neurons[x - 1][z] * Axons[x - 1][z][y];
                }

                Neurons[x][y] = MathF.Tanh(sum);
            }
        }
    }

    public void CopyNet(NeuralNetwork netCopy)
    {
        for (int x = 1; x < netCopy.Axons.Length; x++)
        {
            for (int y = 0; y < netCopy.Axons[x].Length; y++)
            {
                for (int z = 0; z < netCopy.Axons[x][y].Length; z++)
                {
                    Axons[x][y][z] = netCopy.Axons[x][y][z];
                }
            }
        }
    }
    
    public void Mutate(float probability, float power) 
    {
        for (int x = 0; x < Axons.Length; x++) 
        {
            for (int y = 0; y < Axons[x].Length; y++) 
            {
                for (int z = 0; z < Axons[x][y].Length; z++) 
                {
                    if (Random.Range(0.0f, 1.0f) >= probability) continue;

                    Axons[x][y][z] += Random.Range(-power, power);
                }
            }
        }
    }

}
