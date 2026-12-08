using UnityEngine;

public class ExpGem : MonoBehaviour
{
    [SerializeField] private int expValue = 20;
    [SerializeField] private float magnetRadius = 4f;
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float pickupDistance = 0.6f;
    
    private PlayerExperience playerExp;
    private bool isMagnetized;

    private void Start()
    {
        playerExp = FindFirstObjectByType<PlayerExperience>();
    }

    private void Update()
    {
        // animasi muter pelan
        transform.Rotate(Vector3.up * 90f * Time.deltaTime, Space.World);

        if (playerExp == null) return;

        Vector3 targetPos = playerExp.transform.position;
        targetPos.y = transform.position.y; 

        float distance = Vector3.Distance(transform.position, targetPos);

        if (!isMagnetized && distance <= magnetRadius)
        {
            isMagnetized = true;
        }

        if (isMagnetized)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (distance <= pickupDistance)
            {
                playerExp.AddExp(expValue);
                Destroy(gameObject);
            }
        }
    }
}
