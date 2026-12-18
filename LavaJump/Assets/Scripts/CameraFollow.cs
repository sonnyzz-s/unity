using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 4, -8);

    private void LateUpdate() => transform.position = target.position + offset;
}
