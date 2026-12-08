using System;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [SerializeField] private int startingExpToLevel = 50;
    [SerializeField] private float expGrowthMultiplier = 1.4f;

    private int currentLevel = 1;
    private int currentExp = 0;
    private int expToNextLevel;

    public int CurrentLevel => currentLevel;
    public int CurrentExp => currentExp;
    public int ExpToNextLevel => expToNextLevel;

    // Event observer pattern
    public event Action<int, int> OnExpChanged;
    public event Action<int> OnLevelUp;

    private void Awake()
    {
        expToNextLevel = startingExpToLevel;
    }

    public void AddExp(int amount)
    {
        currentExp += amount;

        // pakai while untuk berjaga jaga kalo 1 kristal exp naikin 2 level
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            currentLevel++;
            expToNextLevel = Mathf.RoundToInt(expToNextLevel * expGrowthMultiplier);

            Debug.Log($"Level Up!! sekarang level: {currentLevel}. Target Exp berikutnya: {expToNextLevel}");
            OnLevelUp?.Invoke(currentLevel);
        }

        OnExpChanged?.Invoke(currentExp, expToNextLevel);
    }
}
