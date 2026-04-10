using UnityEngine;
using System.Collections;

/// <summary>
/// Setup the initial game scene with all required managers and objects
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject assaultUnitPrefab;
    public GameObject defenseUnitPrefab;
    public GameObject bulletPrefab;

    [Header("Spawn Points")]
    public Transform assaultSpawnPoint;
    public Transform defenseSpawnPoint;

    [Header("Zones")]
    public Transform bridgeZoneTransform;
    public Transform engineZoneTransform;

    private void Start()
    {
        SetupAudioSystem();
        SetupBulletPrefab();
        SetupZones();
        SetupManagers();

        // Spawn units after a brief delay
        StartCoroutine(SpawnUnitsWithDelay());
    }

    private void SetupAudioSystem()
    {
        // Create AudioSystem if it doesn't exist
        if (AudioSystem.Instance == null)
        {
            GameObject audioObj = new GameObject("AudioSystem");
            audioObj.AddComponent<AudioSystem>();
            Debug.Log("Created AudioSystem");
        }
    }

    private void SetupBulletPrefab()
    {
        if (bulletPrefab == null)
        {
            bulletPrefab = BulletFactory.CreateBulletPrefab();
            Debug.Log("Created Bullet Prefab");
        }
    }

    private void SetupZones()
    {
        // Check if zones exist, if not create them
        if (bridgeZoneTransform == null)
        {
            GameObject bridge = new GameObject("BridgeZone");
            bridge.transform.position = new Vector3(0, 5, 0);
            bridge.AddComponent<ObjectiveZone>().zoneName = "Bridge";
            bridgeZoneTransform = bridge.transform;
            Debug.Log("Created Bridge Zone");
        }

        if (engineZoneTransform == null)
        {
            GameObject engine = new GameObject("EngineRoom");
            engine.transform.position = new Vector3(0, -5, 0);
            engine.AddComponent<ObjectiveZone>().zoneName = "Engine Room";
            engineZoneTransform = engine.transform;
            Debug.Log("Created Engine Zone");
        }
    }

    private void SetupManagers()
    {
        // Create GameManager if it doesn't exist
        if (GameManager.Instance == null)
        {
            GameObject gmObj = new GameObject("GameManager");
            GameManager gm = gmObj.AddComponent<GameManager>();

            // Assign spawn points if available
            if (assaultSpawnPoint != null) gm.assaultSpawnPoint = assaultSpawnPoint;
            if (defenseSpawnPoint != null) gm.defenseSpawnPoint = defenseSpawnPoint;
            Debug.Log("Created GameManager");
        }

        // Create ObjectiveManager if it doesn't exist
        if (ObjectiveManager.Instance == null)
        {
            GameObject omObj = new GameObject("ObjectiveManager");
            ObjectiveManager om = omObj.AddComponent<ObjectiveManager>();
            om.bridgeZone = bridgeZoneTransform.GetComponent<ObjectiveZone>();
            om.engineZone = engineZoneTransform.GetComponent<ObjectiveZone>();
            Debug.Log("Created ObjectiveManager");
        }
    }

    private IEnumerator SpawnUnitsWithDelay()
    {
        yield return new WaitForSeconds(1f);

        if (assaultUnitPrefab == null)
        {
            assaultUnitPrefab = UnitFactory.CreateAssaultUnitPrefab();
        }

        if (defenseUnitPrefab == null)
        {
            defenseUnitPrefab = UnitFactory.CreateDefenseUnitPrefab();
        }

        Debug.Log("Units are ready to spawn from Unity UI or GameManager");
    }
}
