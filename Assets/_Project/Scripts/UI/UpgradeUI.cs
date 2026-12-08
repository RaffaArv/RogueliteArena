using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private UpgradeCardUI[] cards;

    private void Awake()
    {
        panel.SetActive(false);
    }

    public void Show(List<UpgradeData> options, Action<UpgradeData> onCardSelected)
    {
        panel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < options.Count)
            {
                cards[i].gameObject.SetActive(true);
                cards[i].Setup(options[i], onCardSelected);
            }
            else
            {
                cards[i].gameObject.SetActive(false);
            }
        }
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
