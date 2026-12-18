using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FinishPlane : MonoBehaviour
{
    [SerializeField] private GameManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerMovement>(out _)) manager.ReachFinish();
    }
}
