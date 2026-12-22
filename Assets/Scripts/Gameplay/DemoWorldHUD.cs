using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Simple world controls overlay, intended only for the educational demo.</summary>
public class DemoWorldHUD : MonoBehaviour
{
    public Health playerHealth;
    public Health enemyHealth;

    private void OnGUI()
    {
        GUI.Box(new Rect(16, 16, 350, 118), "UNITY 6 • CELESTIAL STUDY");
        string hp = playerHealth == null ? "N/A" : playerHealth.currentHealth + " / " + playerHealth.maxHealth;
        string enemy = enemyHealth == null ? "N/A" : enemyHealth.IsDead ? "Defeated" : enemyHealth.currentHealth.ToString();
        GUI.Label(new Rect(30, 44, 320, 22), "Player HP: " + hp + "   |   Enemy: " + enemy);
        GUI.Label(new Rect(30, 66, 320, 22), "WASD move • Shift sprint • Space jump");
        GUI.Label(new Rect(30, 88, 320, 22), "Mouse orbit • LMB attack • Esc cursor");
        if (GUI.Button(new Rect(16, 146, 200, 30), "Back to Bridge"))
            SceneManager.LoadScene("01_BridgeMenu");
    }
}
