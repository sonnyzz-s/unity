using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CoinSpin : MonoBehaviour
{
    private void Update() => transform.Rotate(0, 120 * Time.deltaTime, 0, Space.World);
}
