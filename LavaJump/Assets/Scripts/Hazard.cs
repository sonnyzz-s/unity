using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Hazard : MonoBehaviour
{
    [SerializeField] private GameManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerMovement>(out var player)) manager.Damage(player);
    }
}
