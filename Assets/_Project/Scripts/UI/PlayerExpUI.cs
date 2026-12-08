using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExpUI : MonoBehaviour
{
    [SerializeField] private PlayerExperience playerExp;
    [SerializeField] private Slider expSlider;
    [SerializeField] private TMP_Text levelText;
    
    private void OnEnable()
    {
        if (playerExp != null)
        {
            playerExp.OnExpChanged += UpdateExpBar;
            playerExp.OnLevelUp += UpdateLevelText;
        }
    }

    private void OnDisable()
    {
        if (playerExp != null)
        {
            playerExp.OnExpChanged -= UpdateExpBar;
            playerExp.OnLevelUp -= UpdateLevelText;
        }
    }

    private void Start()
    {
        if (playerExp != null)
        {
            UpdateExpBar(playerExp.CurrentExp, playerExp.ExpToNextLevel);
            UpdateLevelText(playerExp.CurrentLevel);
        }
    }

    private void UpdateExpBar(int current, int max)
    {
        if (expSlider == null) return;

        expSlider.maxValue = max;
        expSlider.value = current;
    }

    private void UpdateLevelText(int level)
    {
        if (levelText != null)
        {
            levelText.text = $"LVL {level}";
        }
    }
}
