using UnityEngine;

public class BossAnimationEvents : MonoBehaviour
{
    [SerializeField] private BossAI bossAI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void AttackFinished()
    {
        bossAI.AttackFinished();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
