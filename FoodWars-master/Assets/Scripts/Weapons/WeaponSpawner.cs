using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    [Header("Timing")]
    public float initialDelay   = 2f;
    public float weaponLifetime = 12f;

    [Header("Límite global")]
    public int maxWeaponsInMap = 2;

    [Header("Área de spawn")]
    public float areaPadding   = 2f;
    public float spawnHeight    = 6f;
    public float spawnInterval  = 1f;

    [Header("Pool de armas (opcional — se auto-carga desde Resources si está vacío)")]
    public GameObject[] weaponPrefabs;

    private static GameObject[] _cachedPrefabs;
    private static readonly List<WeaponSpawner> _allSpawners = new List<WeaponSpawner>();
    private static readonly List<GameObject>    _activeWeapons = new List<GameObject>();

    void OnEnable()  { _allSpawners.Add(this); }
    void OnDisable()
    {
        _allSpawners.Remove(this);
        if (_allSpawners.Count == 0) _activeWeapons.Clear();
    }

    bool IsMaster => _allSpawners.Count > 0 && _allSpawners[0] == this;

    static int ActiveWeaponCount()
    {
        _activeWeapons.RemoveAll(w => w == null || w.transform.parent != null);
        return _activeWeapons.Count;
    }

    void Start()
    {
        if (IsMaster) StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            if (ActiveWeaponCount() < maxWeaponsInMap)
                SpawnWeapon();

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    Vector3 GetRandomSpawnPos()
    {
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        float baseY = transform.position.y;

        foreach (var s in _allSpawners)
        {
            Vector3 p = s.transform.position;
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.z < minZ) minZ = p.z;
            if (p.z > maxZ) maxZ = p.z;
        }

        float x = Random.Range(minX - areaPadding, maxX + areaPadding);
        float z = Random.Range(minZ - areaPadding, maxZ + areaPadding);

        Vector3 origin = new Vector3(x, baseY + spawnHeight, z);
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, spawnHeight * 4f,
                            ~0, QueryTriggerInteraction.Ignore))
            return hit.point + Vector3.up * 0.6f;

        return new Vector3(x, baseY + 0.6f, z);
    }

    void SpawnWeapon()
    {
        GameObject prefab = PickRandomPrefab();
        Vector3    pos    = GetRandomSpawnPos();
        GameObject weapon;

        if (prefab != null)
        {
            weapon = Instantiate(prefab, pos, Quaternion.Euler(0, Random.Range(0, 360), 0));
        }
        else
        {
            bool isSword = (Random.value > 0.5f);
            weapon = isSword ? CreateSword() : CreateGun();
            weapon.transform.position = pos;
        }

        _activeWeapons.Add(weapon);

#if UNITY_EDITOR
        UnityEditor.Selection.activeGameObject = null;
#endif

        StartCoroutine(WatchWeapon(weapon));
    }

    GameObject PickRandomPrefab()
    {
        if (weaponPrefabs != null && weaponPrefabs.Length > 0)
            return weaponPrefabs[Random.Range(0, weaponPrefabs.Length)];

        if (_cachedPrefabs == null || _cachedPrefabs.Length == 0)
            _cachedPrefabs = Resources.LoadAll<GameObject>("Prefabs/Weapons");

        if (_cachedPrefabs != null && _cachedPrefabs.Length > 0)
            return _cachedPrefabs[Random.Range(0, _cachedPrefabs.Length)];

        return null;
    }

    IEnumerator WatchWeapon(GameObject weapon)
    {
        float elapsed = 0f;
        while (weapon != null && weapon.transform.parent == null)
        {
            elapsed += 0.3f;
            if (elapsed >= weaponLifetime)
            {
                _activeWeapons.Remove(weapon);
                if (weapon != null) Destroy(weapon);
                yield break;
            }
            yield return new WaitForSeconds(0.3f);
        }

        _activeWeapons.Remove(weapon);
    }

    static GameObject CreateSword()
    {
        var root = new GameObject("Espada");
        root.tag = "Weapon";

        var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blade.name = "Hoja";
        blade.transform.parent        = root.transform;
        blade.transform.localPosition = new Vector3(0, 1.4f, 0);
        blade.transform.localScale    = new Vector3(0.45f, 2.8f, 0.15f);
        SetColor(blade, new Color(0.8f, 0.85f, 1f));

        var handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        handle.name = "Mango";
        handle.transform.parent        = root.transform;
        handle.transform.localPosition = new Vector3(0, -0.25f, 0);
        handle.transform.localScale    = new Vector3(0.35f, 0.9f, 0.3f);
        SetColor(handle, new Color(1f, 0.4f, 0.1f));

        var guard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        guard.name = "Guardia";
        guard.transform.parent        = root.transform;
        guard.transform.localPosition = new Vector3(0, 0.2f, 0);
        guard.transform.localScale    = new Vector3(1.4f, 0.25f, 0.35f);
        SetColor(guard, new Color(1f, 0.8f, 0.1f));

        foreach (var col in root.GetComponentsInChildren<Collider>())
            Object.Destroy(col);

        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0, 0.65f, 0);
        box.size   = new Vector3(1.4f, 3.8f, 0.5f);

        var rb = root.AddComponent<Rigidbody>();
        rb.mass        = 0.8f;
        rb.isKinematic = true;

        root.AddComponent<SwordWeapon>();
        root.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        return root;
    }

    public static GameObject CreateGunPublic() => CreateGun();

    static GameObject CreateGun()
    {
        var root = new GameObject("Pistola");
        root.tag = "Weapon";

        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Cuerpo";
        body.transform.parent        = root.transform;
        body.transform.localPosition = new Vector3(0, 0.12f, 0.25f);
        body.transform.localScale    = new Vector3(0.55f, 0.8f, 1.4f);
        SetColor(body, new Color(0.25f, 0.55f, 0.95f));

        var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = "Canon";
        barrel.transform.parent        = root.transform;
        barrel.transform.localPosition = new Vector3(0, 0.2f, 1.4f);
        barrel.transform.localRotation = Quaternion.Euler(90, 0, 0);
        barrel.transform.localScale    = new Vector3(0.25f, 0.65f, 0.25f);
        SetColor(barrel, new Color(0.2f, 0.45f, 0.85f));

        var grip = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grip.name = "Mango";
        grip.transform.parent        = root.transform;
        grip.transform.localPosition = new Vector3(0, -0.55f, 0);
        grip.transform.localScale    = new Vector3(0.45f, 0.9f, 0.45f);
        SetColor(grip, new Color(0.15f, 0.4f, 0.8f));

        var muzzleGo = new GameObject("Muzzle");
        muzzleGo.transform.parent        = root.transform;
        muzzleGo.transform.localPosition = new Vector3(0, 0.2f, 2.1f);

        foreach (var col in root.GetComponentsInChildren<Collider>())
            Object.Destroy(col);

        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0, 0f, 0.25f);
        box.size   = new Vector3(0.7f, 1.1f, 2.0f);

        var rb = root.AddComponent<Rigidbody>();
        rb.mass        = 0.6f;
        rb.isKinematic = true;

        var gun = root.AddComponent<GunWeapon>();
        gun.muzzle = muzzleGo.transform;

        root.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        return root;
    }

    static void SetColor(GameObject go, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader == null) return;
        go.GetComponent<Renderer>().material = new Material(shader) { color = color };
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, 0.4f);
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.2f);
        Gizmos.DrawSphere(transform.position, 0.4f);
    }
}
