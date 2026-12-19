using UnityEngine;

public class healthShop : ShopsScripts
{
    Health playerHealthScript;
    public float healAmount;

    void Start()
    {
        pointsScript = FindAnyObjectByType<pointsScript>();
        playerHealthScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
    }

    public override void Purchase()
    {
        if (pointsScript != null)
        {
            if(pointsScript.points >= requiredPoints)
            {
                pointsScript.ChangePoints(-requiredPoints);
                playerHealthScript.heal(healAmount);
            }
            else
            {
                
                Debug.Log("Dont Buy");
            }
        }
        else
        {
            Debug.Log("Couldnt find points script");
        }
    }
}
