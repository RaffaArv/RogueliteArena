using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;

    private float timer;
    private bool isReleased;
    private Action<Projectile> onRelease;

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;
        // kode untuk mengurangi darah musuh

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (isReleased) return;
        isReleased = true;
        onRelease?.Invoke(this);
    }
}
