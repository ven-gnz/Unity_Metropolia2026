using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;




public class HealthBar : MonoBehaviour
{

    [SerializeField] PlayerHealthSystem playerHealth;

    [SerializeField] CanvasGroup _normalBar;
    [SerializeField] Image _normalHpBarFill;





    private void Awake()
    {
        playerHealth = FindAnyObjectByType<PlayerHealthSystem>();
    }


    // Update is called once per frame
    void Update()
    {

        UpdateHealthFill();

    }

    private void UpdateHealthFill()
    {
        _normalHpBarFill.fillAmount = 
            playerHealth.CurrentHealth / playerHealth.CurrentMaxHealth;
    }



  


}
