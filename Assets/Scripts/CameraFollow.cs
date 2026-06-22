// using UnityEngine;

// public class CameraFollow : MonoBehaviour
// {
//     public float FollowSpeed = 2f;
//     public Transform target;

//     void Update()
//     {
//         if (target == null) return;
//         Vector3 newPost = new Vector3(target.position.x, target.position.y, -10f);
//         transform.position = Vector3.Slerp(transform.position, newPost, FollowSpeed*Time.deltaTime);
//     }
// }

using UnityEngine;
using Unity.Cinemachine;

public class CameraFollow : MonoBehaviour
{
  // Jika v3 gunakan: CinemachineCamera
  // Jika v2 gunakan: CinemachineVirtualCamera
  private CinemachineCamera virtualCamera;

  private void Awake()
  {
    virtualCamera = GetComponent<CinemachineCamera>();
  }

  public void SetNewTarget(Transform target)
  {
    if (virtualCamera == null) return;

    if (target != null)
    {
      virtualCamera.Follow = target;
      virtualCamera.LookAt = target;
    }
    else
    {
      Debug.LogWarning("Target baru yang dimasukkan bernilai null!");
    }
  }
}