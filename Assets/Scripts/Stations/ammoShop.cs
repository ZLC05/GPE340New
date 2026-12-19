using UnityEngine;

public class ammoShop : ShopsScripts
{
    public GA_Ammo ammo;
    public Weapon weaponScript;
    public void Start()
    {
        pointsScript = FindAnyObjectByType<pointsScript>();
    }
    public void getWeaponScript()
    {
        PawnHuman playerPawn = GameObject.FindGameObjectWithTag("Player").GetComponent<PawnHuman>();
        weaponScript = playerPawn.weapon;
        ammo = weaponScript.gameObject.GetComponent<GA_Ammo>();
    }

    public override void Purchase()
    {
        getWeaponScript();
        if(pointsScript.points >= requiredPoints)
        {
            pointsScript.ChangePoints(-requiredPoints);
            ammo.resetAmmo();
        }
        else
        {
            //Nothing
        }
        
        
    }
}
