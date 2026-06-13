using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float FollowSpeed = 2f;
    public Transform target;

    void Update()
    {
        if (target == null) return;
        Vector3 newPost = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPost, FollowSpeed*Time.deltaTime);
    }
}
