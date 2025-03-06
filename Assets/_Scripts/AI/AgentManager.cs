using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AgentManager : MonoBehaviour
{
	[SerializeField] private int _populationSize   = 100;
	[SerializeField] private float _trainingDuration = 15;
	
	[SerializeField] private Agent _agentPrefab;
	[SerializeField] private Transform _agentGroup;
	[SerializeField] private float _mutationRate     = 0.25f;
	[SerializeField] private float _mutationPower    = 1f;

	[SerializeField] private CameraMovement _cameraController;

	private Agent _agent;
	private List<Agent> _agents = new List<Agent>();

	private int _generationCount;

	[SerializeField] private TextMeshProUGUI _generationCountText;

	private void Start()
	{
		StartCoroutine(Loop());
	}

	private void Update()
	{
		if (_cameraController.Target.GetComponent<PlayerCube>().enabled) return;
		
		bool foundEnabled = false;

		foreach (PlayerCube playerCube in _agents.Select(agent => agent.GetComponent<PlayerCube>()).Where(playerCube => playerCube.enabled))
		{
			_cameraController.Target.GetComponent<Agent>().IsCurrentTarget = false;
			_cameraController.Target = playerCube;
			playerCube.GetComponent<Agent>().IsCurrentTarget = true;
			foundEnabled = true;
			break;
		}

		if (!foundEnabled)
		{
			ResetLoop();
		}
	}

	private IEnumerator Loop()
	{
		StartNewGeneration();
		Focus();

		yield return new WaitForSeconds(_trainingDuration);
		
		StartCoroutine(Loop());
	}

	private void StartNewGeneration()
	{
		AddOrRemoveAgents();
		
		_agents.Sort((a, b) => b.Fitness.CompareTo(a.Fitness));

		Mutate();
		ResetAgents();
		SetMaterials();

		RefreshGenerationCount();
	}

	private void AddOrRemoveAgents()
	{
		if (_agents.Count == _populationSize) return;
		
		int halfPopulationSize = Mathf.FloorToInt(_populationSize - _agents.Count);

		if (halfPopulationSize > 0)
		{
			for (int i = 0; i < halfPopulationSize; i++)
			{
				AddAgent();
			}
		}
		else
		{
			for (int i = 0; i < -halfPopulationSize; i++)
			{
				RemoveAgent();
			}
		}
	}

	private void AddAgent()
	{
		_agent = Instantiate(_agentPrefab, PlayerCubeManager.Instance.AgentSpawnPosition.position, Quaternion.identity, _agentGroup);
		_agent.Network = new NeuralNetwork(_agentPrefab.Network.Layers);
		_agents.Add(_agent);
	}

	private void RemoveAgent()
	{
		Destroy(_agents[^1].gameObject);
		_agents.RemoveAt(_agents.Count - 1);
	}

	private void Mutate()
	{
		for (int i = _agents.Count / 2; i < _agents.Count; i++)
		{
			_agents[i].Network.CopyNet(_agents[i - _agents.Count / 2].Network);
			_agents[i].Network.Mutate(_mutationRate, _mutationPower);
			_agents[i].IsCurrentTarget = false;
			_agents[i].SetMutatedMaterial();
		}
	}

	private void ResetAgents()
	{
		for (int i = 0; i < _agents.Count; i++)
		{
			_agents[i].ResetAgent();
		}
	}

	private void SetMaterials()
	{
		for (int i = 1; i < _agents.Count / 2; i++)
		{
			_agents[i].SetDefaultMaterial();
			_agents[i].IsCurrentTarget = false;
		}

		_agents[0].SetFirstMaterial();
		_agents[0].IsCurrentTarget = true;
	}

	public void ResetLoop()
	{
		StopAllCoroutines();
		StartCoroutine(Loop());
	}

	public void Save()
	{
		List<NeuralNetwork> networks = new List<NeuralNetwork>();

		for (int i = 0; i < _agents.Count; i++)
		{
			networks.Add(_agents[i].Network);
		}

		Data data = new()
		{
			Networks = networks,
			Generation = _generationCount
		};
			
		DataManager.Instance.Save(data);
	}

	public void Load()
	{
		Data data = DataManager.Instance.Load();
		_generationCount = data.Generation;

		if (data != null)
		{
			_generationCount = data.Generation;
			
			for (int i = 0; i < _agents.Count; i++)
			{
				_agents[i].Network = data.Networks[i];
			}
		}
		
		ResetLoop();
	}

	private void RefreshGenerationCount()
	{
		_generationCount++;
		_generationCountText.text = _generationCount.ToString();
	}

	private void Focus()
	{
		_cameraController.Agents = _agents;
		_cameraController.Target = _agents[0].GetComponent<PlayerCube>();
	}
}