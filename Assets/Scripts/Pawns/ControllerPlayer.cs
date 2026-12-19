
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
public class ControllerPlayer : Controller
{
    public Camera playerCam;


    [Header("Interaction Stuff")]

    public GameObject interactOrigin;
    public float interactRadius;
    public LayerMask interactionLayer;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        //nothing yet
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
    }

    public override void MakeDecisions()
    {
        Vector3 moveVector = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        pawn.Move(moveVector);


        Plane footplane;
        footplane = new Plane(Vector3.up, pawn.transform.position);

        Vector2 mouspos = Mouse.current.position.value;

        Vector3 raySPRT = new Vector3(mouspos.x, mouspos.y, pawn.transform.position.z);

        Ray mouseRay;
        mouseRay = playerCam.ScreenPointToRay(raySPRT);

        float hitDistance;
        if (footplane.Raycast(mouseRay, out hitDistance))
        {
            //if we hit the plane
            Vector3 raycastHitPoint = mouseRay.GetPoint(hitDistance);

            //rotate to look at the point
            //go to pawn
            pawn.LookAtPoint(raycastHitPoint);
        }
        else
        {
            //do nothing
        }

        //Shooting!

        if (Input.GetKeyDown(KeyCode.Space))
        {
            pawn.weapon.OnPrimaryFireStart.Invoke();
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            pawn.weapon.OnPrimaryFireEnd.Invoke();
            
        }
        //Add a Reload function

        //Adding a Interaction button
        if ((Input.GetKeyDown(KeyCode.E)))
        {

            Interact();

        }
    }

    void Interact()
    {
        //grabs all objects in the radius and finds the closest one that it can interact with
        Collider[] collidedObj = Physics.OverlapSphere(interactOrigin.transform.position, interactRadius, interactionLayer);

        if (collidedObj.Length > 0)
        {
            foreach (Collider col in collidedObj)
            {
                col.gameObject.GetComponent<ShopsScripts>().Purchase();
            }
        }
        else
        {
            //Do Nothing
        }

    }

    //Posseses and Unposseses.
    public override void Posess(Pawn pawnToPosses)
    {
        base.Posess(pawnToPosses);
    }
    public override void UnPosess()
    {
        base.UnPosess();
    }

    //gizmos show the interaction box
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(interactOrigin.transform.position, interactRadius);
    }
}
