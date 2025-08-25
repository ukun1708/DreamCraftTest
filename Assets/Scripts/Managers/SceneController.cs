using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitUntil(() => GameManager.instance.IsInitialized);

        GameManager.instance.OnGameStateChanged += GameStateChanged;
    }

    private void OnDisable()
    {
        GameManager.instance.OnGameStateChanged -= GameStateChanged;
    }

    private void GameStateChanged(GameState state)
    {
        if (state == GameState.Lose)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
