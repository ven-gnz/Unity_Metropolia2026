using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;


public class StaffShotgunController : MonoBehaviour
{
    [SerializeField] Projectile _projectile;
    [SerializeField] ObjectPool _projectilePool;
    [SerializeField] Transform _staff;
    [SerializeField] GameObject player;

    [SerializeField] PlayerHealthSystem _healthSystem;
    [SerializeField] private PlayerController _playerController;
    private float recoilForce = 6f;


    [SerializeField] private float fireCooldown = 0.33f;
    private bool canShoot = true;

    float innerCone = 10.0f;
    float innerConeSpreadIncrease = 2.5f;

    float spawnRadius = 0.15f;
    float pelletSpread = 1f;

    public Camera mainCamera;
    Vector2 _lookDirection;
    [SerializeField] private Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        mainCamera = Camera.main;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (GameManager.Instance.GetState() != GameState.Playing) return;
        SetLookDirection();
        RotateStaff();

        if(Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
      
    }

    void Shoot()
    {

        if (!canShoot)
            return;

        if (!_healthSystem.TryRequestProjectile())
            return;

        FireWave(5);

        AudioManager.Instance.PlayProjectileShoot();
        ApplyRecoil();

        StartCoroutine(FireCooldown());

    }

    IEnumerator FireCooldown()
    {
        canShoot = false;

        yield return new WaitForSeconds(fireCooldown);

        canShoot = true;
    }


    void ApplyRecoil()
    {
        _playerController.ApplyRecoil(-_lookDirection, recoilForce);
    }





    void FireWave(int clustersThisWave)
    {
       
        float[] innerAngles =
        {
        -innerCone,
        -innerCone * 0.5f,
        0f,
        innerCone* 0.5f,
        innerCone
    };

        for (int i = 0; i < clustersThisWave; ++i)
        {
            float clusterAngle = innerAngles[i];

            for (int j = 0; j < 5; ++j)
            {
                float pelletAngle =
                    clusterAngle +
                    Random.Range(-pelletSpread, pelletSpread);

                Vector2 spawnPosition =
                    (Vector2)_staff.position +
                    Random.insideUnitCircle * spawnRadius;

                Vector2 pelletDirection =
                    Quaternion.Euler(
                        0f,
                        0f,
                        pelletAngle
                    ) * _lookDirection;

                GameObject go =
                    _projectilePool.GetPooledObject();

                Projectile projectile =
                    go.GetComponent<Projectile>();

                projectile.transform.position =
                    spawnPosition;

                projectile.transform.rotation =
                    Quaternion.identity;

                projectile.InitializeProjectile(
                    spawnPosition,
                    pelletDirection
                );
            }
        }

        
    }





    private void RotateStaff()
    {
        float angle = Mathf.Atan2(_lookDirection.y, _lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void SetLookDirection()
    {
        Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        _lookDirection = (mousePosition - (Vector2)transform.position).normalized;
    }


}
