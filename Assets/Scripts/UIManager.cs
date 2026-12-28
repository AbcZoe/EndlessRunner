using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject DataUI;
    [SerializeField] private TextMeshProUGUI hpUI;
    [SerializeField] private Image hpBar;
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI shieldUI;

    [SerializeField] private GameObject StartMenuUI;
    [SerializeField] private TextMeshProUGUI highestScoreText;

    [SerializeField] private GameObject PauseUI;

    [SerializeField] private GameObject GameOverUI;

    private void Awake()
    {
        // 初始化單例模式
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        GameManager.Instance.onGameOver.AddListener(ActivateGameOverUI);

        // 取得最高分數並轉成字串顯示在 UI Text 上
        highestScoreText.text = "Highest Score: " + PlayerPrefs.GetInt("HighestScore").ToString();
    }

    private void Update()
    {
        RefreshUI();
    }

    public void PlayButton()
    {
        AudioManager.Instance.PlayPlaySFX();
        GameManager.Instance.StartGame();
        StartMenuUI.SetActive(false);
        PauseUI.SetActive(false);
        GameOverUI.SetActive(false);
        DataUI.SetActive(true);
    }

    public void QuitButton()
    {
        AudioManager.Instance.PlayLoseSFX();
        Application.Quit();
    }

    public void ActivateGameOverUI()
    {
        AudioManager.Instance.PlayLoseSFX();
        GameOverUI.SetActive(true);
        DataUI.SetActive(false);
    }
    
    public void PauseButton()
    {
        AudioManager.Instance.PlayButtonSFX();
        PauseUI.SetActive(true);
        GameManager.Instance.Pause();
    }

    public void BackToGameButton()
    {
        AudioManager.Instance.PlayButtonSFX();
        GameManager.Instance.BackToGame();
        PauseUI.SetActive(false);
    }

    public void BackToMenuButton()
    {
        AudioManager.Instance.PlayButtonSFX();
        GameOverUI.SetActive(false);
        PauseUI.SetActive(false);
        DataUI.SetActive(false);
        StartMenuUI.SetActive(true);

        // 取得最高分數並轉成字串顯示在 UI Text 上
        highestScoreText.text = "Highest Score: " + PlayerPrefs.GetInt("HighestScore").ToString();
    }

    private void RefreshUI()
    {
        scoreUI.text = GameManager.Instance.PrettyCcore().ToString();
        hpUI.text = Mathf.RoundToInt((float)GameManager.Instance.GetLifePoints() / GameManager.Instance.maxLifePoints * 100) + "%"; //要加(float)，不然會被當成整數除法 ex.5 / 10 = 0.5 = 0，永遠是0%
        shieldUI.text = GameManager.Instance.GetShieldCount().ToString();

        float target = (float)GameManager.Instance.GetLifePoints() / GameManager.Instance.maxLifePoints;

        // 平滑過渡血條的填充量
        hpBar.fillAmount =
            Mathf.Lerp(
                hpBar.fillAmount,
                target,
                Time.deltaTime * 8f
            );
    }
}
