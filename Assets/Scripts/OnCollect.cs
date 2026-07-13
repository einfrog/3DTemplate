using UnityEngine;

public class OnCollect : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float healthGainAmount = 25f;
  
    public float _currentHealth = 10f;

    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger hit: " + other.gameObject.name);
        if (other.CompareTag("Collect"))
        {
            GainHealth(healthGainAmount);
            Destroy(other.gameObject);
        }
    }

    private void GainHealth(float amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
        Debug.Log($"Health: {_currentHealth}/{maxHealth}");
    }

    public float GetCurrentHealth() => _currentHealth;
}