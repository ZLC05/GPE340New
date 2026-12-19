using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Default Data")]
    public float currentHealth;
    public float maxHealth;

    [Header("UI (Optional)")]
    public TextMeshProUGUI healthtext;

    [Header("Events")]

    [Tooltip("When Taking Damage, Play this")] 
    public UnityEvent OnTakeDamage;

    [Tooltip("When dying, play this")]
    public UnityEvent OnDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateHealthText();

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void heal(float healingDone)
    {
        currentHealth += healingDone;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        updateHealthText();

        //make unity event with particle effects maybe
    }

    public void TakeDamage(float damageDone)
    {


        // Debug 
        Debug.Log("Damage has been dealt! " + damageDone);

        // Subtract damage from health
        currentHealth -= damageDone;

        //  Clamp health
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        //  Check for death
        if (currentHealth <= 0)
        {
            Die();
        }

        //When taking damage, invoke the function attached to the unity event
        OnTakeDamage.Invoke();

        updateHealthText();
    }

    void updateHealthText()
    {
        if (healthtext != null)
        {
            healthtext.text = "HEALTH:" + currentHealth + "/" + maxHealth;
        }
    }
    public void Die()
    {
        //Die lol
        Debug.Log(gameObject.name + " has died. ");
        //When dead, invoke the function(s) attached to the unity event
        OnDeath.Invoke();
    }
}
