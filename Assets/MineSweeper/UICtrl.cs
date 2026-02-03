using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICtrl : MonoBehaviour
{
    GridCtrl game;

    public GameObject DifficultyPanel;
    public GameObject ResetButton;
    public GameObject LevelDataPanel;
    public GameObject PassedPanel;
    public GameObject LosePanel;

    public void Init(GridCtrl game)
    {
        this.game = game;
    }

    public void ShowDifPanel()
    {
        DifficultyPanel.SetActive(true);

        ResetButton.SetActive(false);
        LevelDataPanel.SetActive(false);
        PassedPanel.SetActive(false);
        LosePanel.SetActive(false);
    }
    public void GameStarted()
    {
        DifficultyPanel.SetActive(false);

        ResetButton.SetActive(true);
        LevelDataPanel.SetActive(true);
    }
    public void EasyBtn() { game.EasyGame(); }
    public void NormalBtn() { game.NormalGame(); }
    public void HardBtn() { game.HardGame(); }

    public void ResetGame()
    {
        game.RechoseDif();
        ShowDifPanel();
    }
    public void GamePassed()
    {        
        PassedPanel.SetActive(true);
        ResetButton.SetActive(false);
        LevelDataPanel.SetActive(false);
    }
    public void GameLose()
    {
        LosePanel.SetActive(true);
        ResetButton.SetActive(false);
        LevelDataPanel.SetActive(false);
    }
}
