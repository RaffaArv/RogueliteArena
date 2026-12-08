using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using NUnit.Framework.Interfaces;
using Unity.Hierarchy.Editor;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private Health playerHealth;
    [SerializeField] private UpgradeUI upgradeUI;

    [Header("Upgrade Pool")]
    [SerializeField] private List<UpgradeData> allUpgrades = new List<UpgradeData>();
    [SerializeField] private int choicesCount = 3;

    private void OnEnable()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        if (playerExperience != null)
            playerExperience.OnLevelUp -= HandleLevelUp;
    }
    
    private void HandleLevelUp(int newLevel)
    {
        List<UpgradeData> randomOptions = GetRandomUpgrades(choicesCount);
        if (randomOptions.Count == 0) return;

        Time.timeScale = 0f;
        upgradeUI.Show(randomOptions, ApplyUpgrade);
    }

    private List<UpgradeData> GetRandomUpgrades(int count)
    {
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);
        List<UpgradeData> result = new List<UpgradeData>();

        int pickCount = Mathf.Min(count, pool.Count);
        for (int i = 0; i < pickCount; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, pool.Count);
            result.Add(pool[randomIndex]);
            pool.RemoveAt(randomIndex);
        }

        return result;
    }
    
    private void ApplyUpgrade(UpgradeData chosen)
    {
        switch (chosen.upgradeType)
        {
            case UpgradeType.MoveSpeed:
                playerController.UpgradeMoveSpeed(chosen.value);
                break;
            case UpgradeType.FireRate:
                playerWeapon.UpgradeFireRate(chosen.value);
                break;
            case UpgradeType.ProjectileDamage:
                playerWeapon.UpgradeDamage(chosen.value);
                break;
            case UpgradeType.MaxHealth:
                playerHealth.UpgradeMaxHealth(chosen.value);
                break;
        }

        upgradeUI.Hide();
        Time.timeScale = 1f;
    }
}
