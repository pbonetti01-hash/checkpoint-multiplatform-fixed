using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuScreen;
    public GameObject gameManager;

    public void Start()
    {
        menuScreen.SetActive(true);
    }

    public void PlayGameButton()
    {
        gameManager.GetComponent<GameManager>().UpdateGameState(GameState.Playing);

        menuScreen.SetActive(false);
    }
}
