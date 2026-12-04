using System;
using System.Collections;
using UnityEngine;




public class PlayerHealthSystem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    float NormalMaxHealth = 200f;

    float _currentHealth;
    float _currentMaxHealth;

    public float CurrentMaxHealth => _currentMaxHealth;
    public float CurrentHealth => _currentHealth;

   
    float damageRadius = 0.5f;
    float contactDPS = 10.0f;

    float ambientBloodLoss = 0.20f;

    bool IsDead;
    public Action OnPlayerDeath;


    private static PlayerHealthSystem _instance;
    public static PlayerHealthSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<PlayerHealthSystem>();
                if (_instance == null)
                {
                    Debug.Log(" Error : no enemy manager instance");
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        _currentHealth = 70f;
        _currentMaxHealth = NormalMaxHealth;
    }


    void Start()
    {
        
    }

  


    // Update is called once per frame
    void Update()
    {


        // check if player is colliding with blood droplets and heal accordingly
        // check for bloodstarved and overdrive and upstream events for subsystems

        if (GameManager.Instance.GetState() != GameState.Playing) return;
        DevInputFunctions();
        HandleAmbientDamage();
        HandleContactDamage();



        if (CurrentHealth <= 0f)
        {
            Die();
        }

       
    }

    public void DevInputFunctions()
    {
        if (Input.GetKey(KeyCode.Alpha0))
        {
            _currentHealth -= 50 * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.Alpha1))
        {
            _currentHealth += 50 * Time.deltaTime;
        }
    }

  
    void HandleAmbientDamage()
    {
        _currentHealth -= ambientBloodLoss * Time.deltaTime;
    }

    void HandleContactDamage()
    {


        int touching = 0;
        float radiusSq = damageRadius * damageRadius;

        foreach (GameObject enemy in EnemyManager.Instance.GetEnemiesInCell(
                    transform.position))
        {
            if (!enemy.activeInHierarchy)
                continue;

            if ((enemy.transform.position - transform.position).sqrMagnitude
                <= radiusSq)
            {
                touching++;
            }
        }

        if (touching > 0)
        {
            _currentHealth -= touching * contactDPS * Time.deltaTime;
        }
    }

    public void Heal(float value)
    {
        _currentHealth += value;
    }


    public bool TryRequestProjectile()
    {

        const float healthCost = 15f;
        const float healthMargin = 5.0f;

        if (_currentHealth < healthCost + healthMargin)
            return false;

        _currentHealth -= healthCost;
        return true;
    }


    private void Die()
    {
        IsDead = true;
        OnPlayerDeath?.Invoke();
        GameManager.Instance.StopGameTimer();
        GameManager.Instance.SetGameEndsNow();
        StartCoroutine(WaitAndExecute());
    }

    IEnumerator WaitAndExecute()
    {
        yield return new WaitForSeconds(3f);
        GameManager.Instance.GameOver();
    }
}
