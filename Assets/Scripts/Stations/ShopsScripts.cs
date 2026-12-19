using UnityEngine;

public abstract class ShopsScripts : MonoBehaviour
{
    [Header("Shop Requirements")]
    [Tooltip("Required points to purchase")]
    public float requiredPoints;

    [Tooltip("The points script to connect be able to buy and change values")]
    public pointsScript pointsScript;

    public abstract void Purchase();
}
