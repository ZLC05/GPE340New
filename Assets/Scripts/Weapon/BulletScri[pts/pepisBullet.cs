using UnityEngine;

public class pepisBullet : MonoBehaviour
{
    public float damageDealt;


    public void firePepis(float bulletSpeed, Vector3 bulletDirection)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        
        rb.AddForce(transform.forward * bulletSpeed, ForceMode.Impulse);
    }

    public void OnCollisionEnter(Collision collision)
    {
        //get the health component
        Health healthcom = collision.collider.GetComponent<Health>();

        if(healthcom != null)
        {
            //check to see if it has one, if so take damage
            healthcom.TakeDamage(damageDealt);
        }

        Destroy(this.gameObject);
    }
}
