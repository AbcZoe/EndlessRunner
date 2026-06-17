using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameManager gm;

    [SerializeField] private TextMeshProUGUI hpUI;
    [SerializeField] private Image hpBar;
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI shieldUI;
    [SerializeField] private GameObject startMenuUI;
    [SerializeField] private GameObject GameOverUI;

    private void Start()
    {
        gm = GameManager.Instance;
        gm.onGameOver.AddListener(ActivateGameOverUI);
    }

    private void Update()
    {
        RefreshUI();
    }

    public void PlayButton()
    {
        gm.StartGame();
        startMenuUI.SetActive(false);
        GameOverUI.SetActive(false);
    }

    public void ActivateGameOverUI()
    {
        GameOverUI.SetActive(true);
    }

    public void ToManuButton()
    {
        GameOverUI.SetActive(false);
        startMenuUI.SetActive(true);
    }

    private void RefreshUI()
    {
        scoreUI.text = gm.PrettyCcore().ToString();
        hpUI.text = Mathf.RoundToInt((float)gm.GetLifePoints() / gm.maxLifePoints * 100) + "%"; //要加(float)，不然會被當成整數除法 ex.5 / 10 = 0.5 = 0，永遠是0%
        shieldUI.text = gm.GetShieldCount().ToString();

        float target = (float)gm.GetLifePoints() / gm.maxLifePoints;

        // 平滑過渡血條的填充量
        hpBar.fillAmount =
            Mathf.Lerp(
                hpBar.fillAmount,
                target,
                Time.deltaTime * 8f
            );
    }
}
