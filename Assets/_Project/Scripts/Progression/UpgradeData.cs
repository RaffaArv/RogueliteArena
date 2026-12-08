using UnityEngine;

public enum UpgradeType
{
    MoveSpeed,
    FireRate,
    ProjectileDamage,
    MaxHealth
}

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Roguelite/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;
    public UpgradeType upgradeType;
    public float value;
}