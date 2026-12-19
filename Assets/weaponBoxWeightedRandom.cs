using UnityEngine;

public class weaponBoxWeightedRandom : ShopsScripts
{
    public GameObject[] guns;

    public int[] gunodds;
    public void Start()
    {
        pointsScript = FindAnyObjectByType<pointsScript>();

        //On Start, give the player a free weapon
        giveWeapon();
    }


    public override void Purchase()
    {
        if(pointsScript.points >= requiredPoints)
        {
            pointsScript.ChangePoints(-requiredPoints);
            //roll from the weighted odds

            giveWeapon();
        }



    }

    //Binary Search for selecting the weapon to give to the player
    private GameObject BinaryWeaponChosen(int[] oddArray, int randomNumber)
    {
        //get the index of the item
        int weaponIndex = System.Array.BinarySearch(oddArray, randomNumber);

        //make sure that the index isnt less than 4. will grey screen of death if so
        if(weaponIndex < 0)
        {
            //flip the script and make the index one index higher
            weaponIndex = ~weaponIndex;
        }

        //get and return the correct item
        return guns[weaponIndex];
    }

    void giveWeapon()
    {
        //get the odds
        int totalodds = 0;

        for (int odd = 0; odd < gunodds.Length; odd++)
        {
            totalodds += gunodds[odd];
        }

        //get a random number between 0 and the total
        int randomNum = Random.Range(0, totalodds);

        //Get the odds density
        int[] TotalOddDensity = new int[gunodds.Length];

        int oddsDensity = 0;

        for (int odd = 0; odd < gunodds.Length; odd++)
        {
            oddsDensity += gunodds[odd];

            TotalOddDensity[odd] = oddsDensity;
        }

        //get the weapon to give to the player
        pointsScript.gameObject.GetComponent<PawnHuman>().Equip(BinaryWeaponChosen(TotalOddDensity, randomNum));

        Debug.Log("Granted Weapon");
    }
}
