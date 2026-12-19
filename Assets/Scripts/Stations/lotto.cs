using UnityEngine;

public class lotto : ShopsScripts
{
    public override void Purchase()
    {
        if(pointsScript.points >= requiredPoints)
        {
            pointsScript.ChangePoints(-50);

            //buy gamling

            float number1;
            float number2;
            float number3;

            number1 = Random.Range(1, 8);
            number2 = Random.Range(1, 8);
            number3 = Random.Range(1, 8);

            if (number1 == 7 && number2 == 7 && number3 == 7)
            {
                //grant 1k points
                pointsScript.ChangePoints(1000);
                return;
            }
            else if (number1 == number2 && number2 == number3 && number3 == number1)
            {
                //grant 150
                pointsScript.ChangePoints(250);
            }
        }
    }

    public void Start()
    {
        pointsScript = FindAnyObjectByType<pointsScript>();
    }




    // Update is called once per frame
    void Update()
    {
        
    }
}
