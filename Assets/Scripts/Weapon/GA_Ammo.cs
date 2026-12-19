using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

public class GA_Ammo : MonoBehaviour
{
    [SerializeField] public int ammo;
    [SerializeField] public int ammoPerShot;
    [SerializeField] public int maxAmmo;
    public UnityEvent OnSuccess;
    public UnityEvent OnFail;
    public UnityEvent OnSecondarySuccess;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI ammoText;

    public bool dontUpdateUI;
    private void Start()
    {


        if (dontUpdateUI) ammoText = GameObject.Find("AmmoTextField").GetComponent<TextMeshProUGUI>();
        
        
        ammo = maxAmmo;
        updateAmmoUI();
        
    }

    public void TryToShoot()
    {
        if(ammo >= ammoPerShot)
        {
            SubtractAmmo(ammoPerShot);
            OnSuccess.Invoke();
        }
        else
        {
            OnFail.Invoke();
        }
    }

    public void TryToShootSecondary()
    {
        //There will be no secendary fire
    }


    public void SubtractAmmo(int ammoToLose)
    {
        if (dontUpdateUI) updateAmmoUI();
        ammo -= ammoToLose;
        ammo = Mathf.Clamp(ammo, 0, maxAmmo);
        if (dontUpdateUI) updateAmmoUI();
    }


    public void resetAmmo()
    {
        
        ammo = maxAmmo;
        ammo = Mathf.Clamp(ammo, 0, maxAmmo);

        if (dontUpdateUI) updateAmmoUI();
    }

    void updateAmmoUI()
    {
        if (dontUpdateUI) ammoText.text = "AMMO: " + ammo.ToString() + "/" + maxAmmo.ToString();
    }
}
