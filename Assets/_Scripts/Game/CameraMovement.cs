using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public PlayerCube Target;
    public List<Agent> Agents;
    [SerializeField] private float _yFollowAffordance;
    [SerializeField] private Vector2 _offset;
    
    private void Update()
    {
        if (transform.position.y < Target.transform.position.y - _yFollowAffordance)
        {
            transform.position = new Vector3(transform.position.x, Target.transform.position.y - _yFollowAffordance, transform.position.z);
        }
        if (transform.position.y > Target.transform.position.y + _yFollowAffordance)
        {
            transform.position = new Vector3(transform.position.x, Target.transform.position.y + _yFollowAffordance, transform.position.z);
        }

        transform.position = new Vector3(Target.transform.position.x + _offset.x, transform.position.y + _offset.y, transform.position.z);
    }
}
