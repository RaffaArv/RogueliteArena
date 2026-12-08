using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class PlayerWeapon : MonoBehaviour
{
   
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Weapon Settings")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 5f;

    //penyimpanan peluru
    private ObjectPool<Projectile> projectilePool;
    private float nextFireTime;
    private float bonusDamage = 0f;

    private void Awake()
    {
        projectilePool = new ObjectPool<Projectile>(
            // kalo kosong mag nya
            createFunc: () => Instantiate(projectilePrefab),

            // peluru di ambil dari mag nyalain gameobjectnya
            actionOnGet: proj => proj.gameObject.SetActive(true),

            // kalo peluru di balikin ke mag sembunyiin gameobjectnya
            actionOnRelease: proj => proj.gameObject.SetActive(false),

            // kalo peluru melebihi maxsize nya dihancurkan
            actionOnDestroy: proj => Destroy(proj.gameObject),

            collectionCheck: false,
            defaultCapacity: 20, // kapasitas mag awal
            maxSize: 100 // batas maksimal peluru yang disimpan di mag
        );
    }

    private void OnEnable()
    {
        if (attackAction != null)
            attackAction.action.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null)
            attackAction.action.Disable();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (attackAction == null) return;

        if (attackAction.action.IsPressed() && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + (1f / fireRate);
            Shoot();
        }
    }

    private void Shoot()
    {
        Projectile proj = projectilePool.Get();

        proj.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);
        proj.Initialize(p => projectilePool.Release(p));

        proj.SetBonusDamage(bonusDamage);
    }

    public void UpgradeFireRate(float bonusFireRate)
    {
        fireRate += bonusFireRate;
    }

    public void UpgradeDamage(float amount)
    {
        bonusDamage += amount;
    }
}
