using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [SerializeField] bool winCondition;

    
    //Goes to the game scenes on demand
    public void ToGameOver()
    {
        SceneManager.LoadScene(4);
        Debug.Log("AFTER EVERYTHING I DO, IT KEEPS GETTING WORSE");
    }

    public void WinCon()
    {
        SceneManager.LoadScene(3);
        Debug.Log("YAY YOU WON NOW LETS GET GOING TO GAME 2!");
    }

    public void Credits()
    {
        SceneManager.LoadScene(1);
        Debug.Log("Here are the stars to our broadcast!");
    }

    public void GoToGame()
    {
        SceneManager.LoadScene(2);
        Debug.Log("Lets get this show on the road!");
    }

    public void GoToMain()
    {
        SceneManager.LoadScene(0);
        Debug.Log("Here to see the others?");
    }

    public void GoToTut()
    {
        SceneManager.LoadScene(5);
        Debug.Log("Here to see the others?");
    }

    public void GoToSet()
    {
        SceneManager.LoadScene(6);
        Debug.Log("Here to see the others?");
    }

    public void QuitGame()
    {
        Debug.Log("DONT LEAVE ME WE ARE STILL LIVE");
        Application.Quit();
    }
}
