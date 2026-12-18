using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Text coinTxt;
    [SerializeField] private RectTransform healthBar;
    [SerializeField] private string nextScene;
    private int totalCoins, collectedCoins, health = 3;
    private AudioSource source;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        totalCoins = GetComponentsInChildren<Coin>().Length;
        UpdateCoinText();
    }

    public void AddCoin()
    {
        collectedCoins++;
        UpdateCoinText();
        Beep(880);
    }

    public void Damage(PlayerMovement player)
    {
        Beep(150);
        health--;
        if (health <= 0) { SceneManager.LoadScene(SceneManager.GetActiveScene().name); return; }
        healthBar.localScale = new Vector3(health / 3f, 1, 1);
        player.Respawn();
    }

    public void ReachFinish()
    {
        if (collectedCoins >= totalCoins) SceneManager.LoadScene(nextScene);
    }

    private void UpdateCoinText() => coinTxt.text = $"Coins: {collectedCoins} / {totalCoins}";

    private void Beep(float frequency)
    {
        var data = new float[4410];
        for (int i = 0; i < data.Length; i++)
            data[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / 44100f) * 0.3f;
        var clip = AudioClip.Create("beep", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        source.PlayOneShot(clip);
    }
}
