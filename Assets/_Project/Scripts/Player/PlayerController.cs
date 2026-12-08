using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent (typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("input")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float rotationSpeed =15f;

    private CharacterController controller;
    private Camera mainCamera;
    private Health health;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        health = GetComponent<Health>();
    }

    // Update is called once per frame
    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();

        if (health != null) health.OnDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();

        if (health != null) health.OnDeath -= HandlePlayerDeath;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        HandleMovement();
        HandleAiming();
    }

    private void HandleMovement()
    {
        if (moveAction == null) return;

        Vector2 input = moveAction.action.ReadValue<Vector2>();

        Vector3 moveDir = new Vector3(input.x, 0f, input.y);

        moveDir = Vector3.ClampMagnitude(moveDir, 1f);

        controller.Move(moveDir * moveSpeed * Time.deltaTime);

        if (transform.position.y != 0f)
        {
            Vector3 pos = transform.position;
            pos.y = 0f;
            transform.position = pos;
        }
    }

    private void HandleAiming()
    {
        if (mainCamera == null || Mouse.current == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);

            Vector3 lookDir = targetPoint - transform.position;
            lookDir.y = 0f;
        

            if (lookDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }
    }

    private void HandlePlayerDeath()
    {
        Debug.Log("Game Over!!!!");
        enabled = false;

        if (TryGetComponent<PlayerWeapon>(out PlayerWeapon weapon))
        {
            weapon.enabled = false;
        }
    }

    public void UpgradeMoveSpeed(float bonusSpeed)
    {
        moveSpeed += bonusSpeed;
    }
}

