using UnityEngine;

namespace MonsterRunner.Weapons
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "Monster Runner/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Basic Info")]
        public string weaponName = "Weapon";
        [TextArea(3, 5)]
        public string description = "A basic weapon";
        public Sprite weaponIcon;
        
        [Header("Combat Stats")]
        public int damage = 1;
        public float fireRate = 1f; // shots per second
        public float range = 10f; // for hitscan weapons
        public int maxAmmo = 30; // -1 for infinite ammo
        public float reloadTime = 2f;
        public bool isAutomatic = false;
        
        [Header("Projectile Settings")]
        public GameObject projectilePrefab; // null for hitscan
        public float projectileSpeed = 15f;
        public bool piercing = false; // does projectile go through enemies?
        public int maxPierceTargets = 1;
        
        [Header("Special Effects")]
        public float screenShakeIntensity = 0.1f;
        public bool hasSpreadShot = false;
        public int spreadBulletCount = 3;
        public float spreadAngle = 15f; // degrees
        
        [Header("Audio")]
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public AudioClip emptySound;
        
        [Header("Visual Effects")]
        public GameObject muzzleFlashPrefab;
        public Color bulletTrailColor = Color.yellow;
        public float bulletTrailDuration = 0.1f;
        
        [Header("Upgrades")]
        public int upgradeLevel = 1;
        public int maxUpgradeLevel = 10;
        public bool isUpgradeable = true;
        
        [Header("Unlock Requirements")]
        public bool isUnlocked = true;
        public int unlockCost = 0; // cost in coins
        public int requiredPlayerLevel = 1;
        
        [Header("Weapon Type")]
        public WeaponType weaponType = WeaponType.Pistol;
        public WeaponRarity rarity = WeaponRarity.Common;
        
        // Calculated properties
        public float DPS => damage * fireRate;
        public float ReloadTimeEffective => maxAmmo > 0 ? reloadTime : 0f;
        public bool IsInfiniteAmmo => maxAmmo <= 0;
        
        // Upgrade methods
        public WeaponData GetUpgradedVersion()
        {
            if (!CanUpgrade()) return this;
            
            var upgraded = Instantiate(this);
            upgraded.upgradeLevel++;
            
            // Increase stats based on upgrade
            float multiplier = 1f + (upgradeLevel * 0.1f); // 10% per level
            upgraded.damage = Mathf.RoundToInt(damage * multiplier);
            upgraded.fireRate = fireRate * (1f + upgradeLevel * 0.05f); // 5% fire rate increase
            
            if (maxAmmo > 0)
            {
                upgraded.maxAmmo = Mathf.RoundToInt(maxAmmo * (1f + upgradeLevel * 0.1f));
            }
            
            return upgraded;
        }
        
        public bool CanUpgrade()
        {
            return isUpgradeable && upgradeLevel < maxUpgradeLevel;
        }
        
        public int GetUpgradeCost()
        {
            // Cost increases exponentially
            return Mathf.RoundToInt(unlockCost * Mathf.Pow(2f, upgradeLevel - 1));
        }
        
        // Validation
        private void OnValidate()
        {
            // Clamp values
            damage = Mathf.Max(1, damage);
            fireRate = Mathf.Max(0.1f, fireRate);
            range = Mathf.Max(0.1f, range);
            upgradeLevel = Mathf.Clamp(upgradeLevel, 1, maxUpgradeLevel);
            
            if (hasSpreadShot)
            {
                spreadBulletCount = Mathf.Max(2, spreadBulletCount);
                spreadAngle = Mathf.Clamp(spreadAngle, 5f, 90f);
            }
        }
        
        // Helper methods for UI
        public string GetStatsText()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine($"Damage: {damage}");
            sb.AppendLine($"Fire Rate: {fireRate:F1}/sec");
            sb.AppendLine($"Range: {range}m");
            
            if (maxAmmo > 0)
            {
                sb.AppendLine($"Ammo: {maxAmmo}");
                sb.AppendLine($"Reload: {reloadTime:F1}s");
            }
            else
            {
                sb.AppendLine("Ammo: Infinite");
            }
            
            sb.AppendLine($"DPS: {DPS:F1}");
            sb.AppendLine($"Type: {(isAutomatic ? "Auto" : "Semi-Auto")}");
            
            return sb.ToString();
        }
        
        public Color GetRarityColor()
        {
            switch (rarity)
            {
                case WeaponRarity.Common: return Color.white;
                case WeaponRarity.Uncommon: return Color.green;
                case WeaponRarity.Rare: return Color.blue;
                case WeaponRarity.Epic: return Color.magenta;
                case WeaponRarity.Legendary: return Color.yellow;
                default: return Color.white;
            }
        }
        
        // Create default weapon instances
        public static WeaponData CreateDefaultPistol()
        {
            var weapon = CreateInstance<WeaponData>();
            weapon.weaponName = "Default Pistol";
            weapon.description = "A reliable sidearm with infinite ammo";
            weapon.damage = 1;
            weapon.fireRate = 2f;
            weapon.range = 10f;
            weapon.maxAmmo = -1; // Infinite ammo
            weapon.reloadTime = 0f;
            weapon.isAutomatic = false;
            weapon.projectileSpeed = 15f;
            weapon.screenShakeIntensity = 0.1f;
            weapon.weaponType = WeaponType.Pistol;
            weapon.rarity = WeaponRarity.Common;
            weapon.isUnlocked = true;
            weapon.unlockCost = 0;
            return weapon;
        }
        
        public static WeaponData CreateShotgun()
        {
            var weapon = CreateInstance<WeaponData>();
            weapon.weaponName = "Shotgun";
            weapon.description = "Powerful close-range weapon with spread shot";
            weapon.damage = 3;
            weapon.fireRate = 0.8f;
            weapon.range = 5f;
            weapon.maxAmmo = 6;
            weapon.reloadTime = 2f;
            weapon.isAutomatic = false;
            weapon.hasSpreadShot = true;
            weapon.spreadBulletCount = 5;
            weapon.spreadAngle = 30f;
            weapon.projectileSpeed = 12f;
            weapon.screenShakeIntensity = 0.3f;
            weapon.weaponType = WeaponType.Shotgun;
            weapon.rarity = WeaponRarity.Uncommon;
            weapon.isUnlocked = false;
            weapon.unlockCost = 100;
            return weapon;
        }
        
        public static WeaponData CreateSMG()
        {
            var weapon = CreateInstance<WeaponData>();
            weapon.weaponName = "SMG";
            weapon.description = "Rapid-fire automatic weapon";
            weapon.damage = 1;
            weapon.fireRate = 8f;
            weapon.range = 8f;
            weapon.maxAmmo = 30;
            weapon.reloadTime = 1.5f;
            weapon.isAutomatic = true;
            weapon.projectileSpeed = 18f;
            weapon.screenShakeIntensity = 0.05f;
            weapon.weaponType = WeaponType.SMG;
            weapon.rarity = WeaponRarity.Common;
            weapon.isUnlocked = false;
            weapon.unlockCost = 200;
            return weapon;
        }
    }
    
    [System.Serializable]
    public enum WeaponType
    {
        Pistol,
        Shotgun,
        SMG,
        RocketLauncher,
        LightningGun,
        Crossbow,
        Flamethrower,
        Sword,
        Special
    }
    
    [System.Serializable]
    public enum WeaponRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}