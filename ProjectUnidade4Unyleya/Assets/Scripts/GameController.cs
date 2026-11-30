using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameController : MonoBehaviour
{
    public static GameController instance;

    public int coins;

    public TextMeshProUGUI coinsText;

    [SerializeField]
    private GameObject uiGameOver;

    [SerializeField]
    private int treeQuantity;

    public GameObject uiLevelComplete;

    [SerializeField]
    private bool coinsEnable;

    public Image lifeImage;

    void Start()
    {
        instance = this;
    }

    
    void Update()
    {
        if(coinsEnable)
        {
            UpdateCoinsText();
        }
        
    }

    public void AddCoins(int value)
    {
        this.coins += value;
    }

    public void UpdateCoinsText()
    {
        coinsText.text = "x" + coins.ToString();
    }

    public void StartGame(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void ShowGameOverUI(bool isActive)
    {
        uiGameOver.SetActive(isActive);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void NextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void SetScene(int value)
    {
        SceneManager.LoadScene(value);
    }

    public void AddQuantityTree()
    {
        treeQuantity++;
    }

    public int GetQuantityTree()
    {
        return treeQuantity;
    }

    public void ShowUILevelComplete(bool isActive)
    {
        uiLevelComplete.SetActive(isActive);
        SoundController.instance.PlaySound(SoundController.instance.soundList[0]);
    }

    public void UpdateLife(PlayerHealth playerHealth)
    {
        lifeImage.fillAmount =  playerHealth.Life / 100;
    }
}
