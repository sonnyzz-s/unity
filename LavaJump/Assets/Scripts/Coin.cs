using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    private bool taken;

    private void OnTriggerEnter(Collider other)
    {
        if (taken || !other.TryGetComponent<PlayerMovement>(out _)) return;
        taken = true;
        GetComponentInParent<GameManager>().AddCoin();
        gameObject.SetActive(false);
    }
}
