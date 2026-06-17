using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    GameManager gm;

    [SerializeField] private TextMeshProUGUI hpUI;
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI shieldUI;
    [SerializeField] private GameObject startMenuUI;
    [SerializeField] private GameObject GameOverUI;

    private void Start()
    {
        gm = GameManager.Instance;
        gm.onGameOver.AddListener(ActivateGameOverUI);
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

    private void OnGUI()
    {
        scoreUI.text = gm.PrettyCcore().ToString();
        hpUI.text = gm.GetLifePoints().ToString();
        shieldUI.text = gm.GetShieldCount().ToString();
    }
}
