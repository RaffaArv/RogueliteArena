using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;
    // update code
    [SerializeField] private float damage = 25f;

    private float timer;
    private bool isReleased;
    private Action<Projectile> onRelease;
    private float bonusDamage = 0f;

    public void Initialize(Action<Projectile> releaseCallback)
    {
        onRelease = releaseCallback;
        timer = lifetime;
        isReleased = false;
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ReturnToPool();
        }
    }

    public void SetBonusDamage(float bonus)
    {
        bonusDamage = bonus;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;
        // update kode untuk mengurangi darah musuh
        if (other.TryGetComponent<IDamageable>(out IDamageable target))
        {
            target.TakeDamage(damage + bonusDamage);
        }

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (isReleased) return;
        isReleased = true;
        onRelease?.Invoke(this);
    }
}
