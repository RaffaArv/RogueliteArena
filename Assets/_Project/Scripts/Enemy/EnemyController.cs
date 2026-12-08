using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Health))]

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Combat")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("OnDeath")]
    [SerializeField] private GameObject expGemPrefab;

    private CharacterController controller;
    private Health health;
    private Transform playerTarget;
    private IDamageable playerDamageable;
    private float nextAttackTime;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;

            playerDamageable = playerObj.GetComponent<IDamageable>();
        }
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;   
    }

    private void OnDisable()
    {
        health.OnDeath += HandleDeath;
    }

    private void Update()
    {
        if (playerTarget == null) return;

        // menghitung arah dari posisi muduh ke posisi player
        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > 0.01f)
        {
            Vector3 moveDir = direction.normalized;

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

            if (distance > attackRange)
            {
                controller.Move(moveDir * moveSpeed * Time.deltaTime);
            }

            else if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                playerDamageable?.TakeDamage(attackDamage);
            }
        }
    }

    private void HandleDeath()
    {
        if (expGemPrefab != null)
        {
            Vector3 dropPos = new Vector3(transform.position.x, 0.5f, transform.position.z);
            Instantiate(expGemPrefab, dropPos, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
