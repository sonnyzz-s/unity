using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MovingHazard : MonoBehaviour
{
    [SerializeField] private float distance = 2f, speed = 2f;
    private Vector3 start;

    private void Awake() => start = transform.position;

    private void Update() => transform.position = start + Vector3.right * Mathf.Sin(Time.time * speed) * distance;
}
