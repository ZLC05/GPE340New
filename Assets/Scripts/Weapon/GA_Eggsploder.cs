using UnityEngine;

public class GA_Eggsploder : MonoBehaviour
{
    [Tooltip("Whats teh bullet lifetime")]
    public float lifetime;
    [Tooltip("Where the Pepis Apears")]
    public Transform firePoint;
    [Tooltip("The Pepis Object Themselfs")]
    public GameObject eggSplodebullet;
    [Tooltip("Cooldown TIme before next fire")]
    public float fireRate;
    [Tooltip("Force applied to the pepis")]
    public float appliedForce;


    [Header("Big Shot Stuff")]
    [Tooltip("How much can the weapon spread")]
    public float accuracy;
    public float maxAccuracyRotation;

    private bool AutoFire;

    public bool isItBig;
    //eggsploder gun is supposed to be a grenade launcher type of gun. supposedly easy to use and clearer weapon

    public void Shoot()
    {
        Vector3 direction = firePoint.transform.forward;

        //if it is big, randomize the direction


        GameObject thePepis = Instantiate<GameObject>(eggSplodebullet, firePoint.transform.position, firePoint.rotation);
        //get the gameobject of the pepis and add force from the script here

        if (isItBig)
        {

            thePepis.transform.Rotate(0, GetAccuracyRotationDegrees(), 0);
        }

        //Get the pepis script from the bullet and apply a force going from the firepoints forward force
        thePepis.GetComponent<explosionpepis>().firePepis(appliedForce, direction);



        Destroy(thePepis, lifetime);
    }



    //this is for the big one
    public virtual float GetAccuracyRotationDegrees(float accuracyModifier = 1)
    {
        //return a random number between min and max accuracy rotation via a percentage
        float accuracyDeltaPercent = Random.value;

        //find the accuracy between a negitive (left) and positive (right)
        float accuracyDeltaDegrees = Mathf.Lerp(-maxAccuracyRotation, maxAccuracyRotation, accuracyDeltaPercent);

        accuracyDeltaDegrees *= accuracyModifier;

        return accuracyDeltaDegrees;
    }
}
