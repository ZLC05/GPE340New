using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pointsScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float points;
    public float pointsToWin;
    public TextMeshProUGUI pointsText;

    private void Start()
    {
        updatePointsUI();
    }


    // Update is called once per frame
    void Update()
    {
        //checks points;
        if(points < 0)
        {
            pointsText.color = Color.red;
        }
        else
        {
            pointsText.color = Color.white;
        }

        if(points >= pointsToWin)
        {
            SceneManager.LoadScene(3);
        }
    }

    
    public void ChangePoints(float value)
    {
        points += value;
        updatePointsUI();
    }




    void updatePointsUI()
    {
        pointsText.text = points.ToString() + "P/ " + pointsToWin.ToString() + "P";
    }
}
