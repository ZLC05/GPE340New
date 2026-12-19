using UnityEngine;

public class weaponBox : ShopsScripts
{
    void Start()
    {
        pointsScript = FindAnyObjectByType<pointsScript>();
    }

    public override void Purchase()
    {
        if(pointsScript != null)
        {
            pointsScript.ChangePoints(-requiredPoints);

            //Roll For Weapon
            Debug.Log("Buying Weapon, points taken");


        }
        else
        {
            Debug.Log("Couldnt find points script");
        }
    }

    void RollForWeapon()
    {

    }
}
