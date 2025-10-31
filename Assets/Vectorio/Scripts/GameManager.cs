using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //-> UIMenuManager
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI HealthText;

    //-> GameManager
    //->References
    public OrcController Player;

    public static int Score;
    void Start()
    {
        Player.Health = PlayerPrefs.GetInt("PlayerHealth", 10);
        UpdateUI();
    }
    void Update()
    {
        
    }
    public void BtnHealPlayer()
    {
        Player.Health++;
        PlayerPrefs.SetInt("PlayerHealth", Player.Health);
        UpdateUI();
    }
    public void BtnDamagePlayer()
    {
        Player.Health--;
        PlayerPrefs.SetInt("PlayerHealth", Player.Health);
        /*PlayerPrefs. DeleteKey("PlayerHealth");
        PlayerPrefs.DeleteAll();*/
        UpdateUI();
    }
    public void BtnResetPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        //PlayerPrefs. DeleteKey("PlayerHealth");
    }
    public void OnPlayerDead()
    {
        SceneManager.LoadScene(1);
    }

    public void UpdateUI()
    {
        ScoreText.text = "Score: 500";
        HealthText.text = "Health: " + Player.Health;
    }
    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
