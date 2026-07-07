using UnityEngine;

[CreateAssetMenu(fileName = "NuevaArma", menuName = "JuegoTactico/Arma")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float damage;
    public float attackRange;
    public float fireRate;
    public bool isRanged;
    public GameObject projectilePrefab;
}
