using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform Target;
    [SerializeField] private float _yFollowAffordance;
    [SerializeField] private Vector2 _offset;
    
    private void Update()
    {
        if (transform.position.y < Target.position.y - _yFollowAffordance)
        {
            transform.position = new Vector3(transform.position.x, Target.position.y - _yFollowAffordance, transform.position.z);
        }
        if (transform.position.y > Target.position.y + _yFollowAffordance)
        {
            transform.position = new Vector3(transform.position.x, Target.position.y + _yFollowAffordance, transform.position.z);
        }

        transform.position = new Vector3(Target.transform.position.x + _offset.x, transform.position.y + _offset.y, transform.position.z);
    }
}
