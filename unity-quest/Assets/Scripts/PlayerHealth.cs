using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Lives on the player's camera. Tracks health and restarts the run on death.</summary>
public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    public float maxHealth = 100f;
    public float Health { get; private set; }
    public bool Dead { get; private set; }

    float regenDelay;

    void Awake()
    {
        Instance = this;
        Health = maxHealth;
    }

    public void Damage(float amount)
    {
        if (Dead) return;
        Health = Mathf.Max(0f, Health - amount);
        regenDelay = 5f;
        if (Health <= 0f)
        {
            Dead = true;
            Invoke(nameof(Restart), 3f);
        }
    }

    void Update()
    {
        if (Dead) return;
        regenDelay -= Time.deltaTime;
        if (regenDelay <= 0f && Health < maxHealth)
            Health = Mathf.Min(maxHealth, Health + 4f * Time.deltaTime);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
