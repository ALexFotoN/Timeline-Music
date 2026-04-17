using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Health playerHealth;
    public Health enemyHealth;
    public GameObject resultPanel;
    public Text resultText;
    public Text playerHpText;
    public Text enemyHpText;

    void Start()
    {
        if (resultPanel) resultPanel.SetActive(false);
        if (playerHealth) playerHealth.onDeath.AddListener(OnPlayerDeath);
        if (enemyHealth) enemyHealth.onDeath.AddListener(OnEnemyDeath);
    }

    void Update()
    {
        if (playerHpText) playerHpText.text = $"Player HP: {(playerHealth ? playerHealth.CurrentHP() : 0)}";
        if (enemyHpText) enemyHpText.text = $"Enemy HP: {(enemyHealth ? enemyHealth.CurrentHP() : 0)}";
    }

    void OnPlayerDeath()
    {
        ShowResult("Enemy wins!");
    }

    void OnEnemyDeath()
    {
        ShowResult("Player wins!");
    }

    public void OnSongEnd()
    {
        int p = playerHealth ? playerHealth.CurrentHP() : 0;
        int e = enemyHealth ? enemyHealth.CurrentHP() : 0;
        string msg = p > e ? "Player wins!" : (e > p ? "Enemy wins!" : "Draw");
        ShowResult(msg);
    }

    void ShowResult(string msg)
    {
        if (resultPanel) resultPanel.SetActive(true);
        if (resultText) resultText.text = msg;
    }
}