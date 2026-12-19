using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RagdollManager : MonoBehaviour
{
    //list of colliders, rigid bodys, and animator needed for ragdolling
    private Collider mainCollider;
    private List<Collider> subColliders;
    private Rigidbody mainRB;
    private List<Rigidbody> subRB;
    private Animator animator;

    //activates the ragdoll state
    public bool isRagdolling;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get the main ragdoll elements
        animator = GetComponent<Animator>();
        mainCollider = GetComponent<Collider>();
        mainRB = GetComponent<Rigidbody>();

        //Add all the colliders to the list, remove the main collider
        subColliders = GetComponentsInChildren<Collider>().ToList <Collider>();
        subColliders.Remove(mainCollider);

        //Same thing as before but with Rigidbodys
        subRB = GetComponentsInChildren<Rigidbody>().ToList<Rigidbody>();
        subRB.Remove(mainRB);
    }

    private void Update()
    {
        //Whenever the player toggles the ragdoll with T, it will flip and flop between states
        if (Input.GetKeyDown(KeyCode.T))
        {
            toggleRagdoll();
        }
    }

    //toggles the ragdoll states
    public void toggleRagdoll()
    {
        //flip the bool
        isRagdolling = !isRagdolling;

        //apply le dolling rag
        applyRagdoll();
    }

    public void applyRagdoll()
    {
        if (isRagdolling)
        {
            ActivateRagdoll();
        }
        else
        {
            DeactivateRagdoll();
        }
    }
    public void ActivateRagdoll(Vector3 pushForce)
    {
        ActivateRagdoll();
        subRB[0].AddForce(pushForce, ForceMode.Impulse);
    }
    public void ActivateRagdoll()
    {
        //turn off animators
        animator.enabled = false;
        //turn off the main RB by setting its kinematic to true
        mainRB.isKinematic = true;
        //turn off the main collider
        mainCollider.enabled = false;
        //turn on sub RBs
        foreach(Rigidbody rb in subRB)
        {
            rb.isKinematic = false;
        }
        // and turn on the sub Colliders
        foreach (Collider col in subColliders)
        {
            col.enabled = true;
        }
        if (isRagdolling)
        {

        }
    }



    public void DeactivateRagdoll()
    {
        //turn on animators
        animator.enabled = true;
        //turn ob the main RB by setting its kinematic to true
        mainRB.isKinematic = false;
        //turn on the main collider
        mainCollider.enabled = true;
        //turn off sub RBs
        foreach (Rigidbody rb in subRB)
        {
            rb.isKinematic = true;
        }
        // and turn off the sub Colliders
        foreach (Collider col in subColliders)
        {
            col.enabled = false;
        }
    }
}
