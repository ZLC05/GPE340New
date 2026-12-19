using UnityEngine;

public class explosionpepis : MonoBehaviour
{
    public float contactdamageDealt;
    public float explosiondamagedelt;

    public float radius;
    public LayerMask enemys;
    public LayerMask dontDestroy;


    public void firePepis(float bulletSpeed, Vector3 bulletDirection)
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * bulletSpeed, ForceMode.Impulse);
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag != "bullet" && collision.gameObject.tag != "Player")
        {
            //get the health component
            Health healthcom = collision.collider.GetComponent<Health>();

            if (healthcom != null)
            {
                //check to see if it has one, if so take damage
                healthcom.TakeDamage(contactdamageDealt);
            }

            Destroy(this.gameObject);
        }
        else
        {
            //Ignore
        }

    }

    private void OnDestroy()
    {
        //particles maybe
        Collider[] targets = Physics.OverlapSphere(transform.position, radius, enemys);

        foreach(Collider enemy in targets)
        {
            Health healthcom = enemy.GetComponent<Collider>().GetComponent<Health>();

            if (healthcom != null)
            {
                //check to see if it has one, if so take damage
                healthcom.TakeDamage(explosiondamagedelt);
            }
        }
    }
}
