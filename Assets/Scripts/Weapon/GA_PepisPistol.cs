using UnityEngine;

public class GA_PepisPistol : MonoBehaviour
{
    [Tooltip("Whats teh bullet lifetime")]
    public float lifetime;
    [Tooltip("Where the Pepis Apears")]
    public Transform firePoint;
    [Tooltip("The Pepis Object Themselfs")]
    public GameObject pepisBullet;
    [Tooltip("Cooldown TIme before next fire")]
    public float fireRate;
    [Tooltip("Force applied to the pepis")]
    public float appliedForce;

    private bool AutoFire;

    //Pepis gun is supposed to be a basic pistol. Get the job done type of gun

    public void Shoot()
    {
        GameObject thePepis = Instantiate<GameObject>(pepisBullet, firePoint.transform.position, firePoint.rotation);
        //get the gameobject of the pepis and add force from the script here

        //Get the pepis script from the bullet and apply a force going from the firepoints forward force
        thePepis.GetComponent<pepisBullet>().firePepis(appliedForce, firePoint.transform.forward);

        Destroy(thePepis, lifetime);
    }
}
