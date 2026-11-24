using UnityEngine;

public enum GameState
{
    PlayState,
    MenuState,
    IsTalking,
    BossLoading,
    BossFight,
    Shopping,
    Won,
    Lost,
    Paused
}

public class GameManager : MonoBehaviour
{
    public static GameState CurrentState = GameState.PlayState;

    public static bool IsFrozen =>
        CurrentState == GameState.MenuState ||
        CurrentState == GameState.IsTalking ||
        CurrentState == GameState.Shopping ||
        CurrentState == GameState.Won ||
        CurrentState == GameState.Lost ||
        CurrentState == GameState.Paused ||
        CurrentState == GameState.BossLoading;
    [SerializeField] private GameObject menuPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        menuPanel.SetActive(CurrentState == GameState.MenuState);
    }
}
