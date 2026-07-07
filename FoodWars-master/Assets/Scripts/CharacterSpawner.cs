using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Base de Datos")]
    public GameObject[] characterPrefabs;

    [Header("Puntos de Aparición")]
    public Transform p1StartPoint;
    public Transform p2StartPoint;

    [Header("Editor Testing")]
    public bool forceVSAI = false;

    void Awake()
    {
        SpawnPlayers();
    }

    void SpawnPlayers()
    {
        int p1ID = PlayerPrefs.GetInt("P1_AssetIndex", 0);
        int p2ID = PlayerPrefs.GetInt("P2_AssetIndex", 1);
        bool vsAI = PlayerPrefs.GetInt("VSAIMode", 0) == 1;

        if (p1ID < characterPrefabs.Length)
        {
            GameObject p1 = Instantiate(characterPrefabs[p1ID], p1StartPoint.position, p1StartPoint.rotation);
            p1.transform.localScale = Vector3.one;
            SetupControls(p1, true, false);
        }

        if (p2ID < characterPrefabs.Length)
        {
            GameObject p2 = Instantiate(characterPrefabs[p2ID], p2StartPoint.position, p2StartPoint.rotation);
            p2.transform.localScale = Vector3.one;
            SetupControls(p2, false, vsAI);
            if (vsAI) p2.AddComponent<AIController>();
        }
    }

    static bool IsGamepadConnected(int slot)
    {
        string[] names = Input.GetJoystickNames();
        return slot < names.Length && !string.IsNullOrEmpty(names[slot]);
    }

    void SetupControls(GameObject playerObj, bool isP1, bool isAI)
    {
        if (playerObj.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        var pm = new PhysicsMaterial("PlayerMat")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            bounciness = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Minimum
        };

        foreach (var col in playerObj.GetComponentsInChildren<Collider>())
            if (!col.isTrigger) Object.Destroy(col);

        CapsuleCollider cap = playerObj.AddComponent<CapsuleCollider>();
        cap.height = 1.8f;
        cap.radius = 0.35f;
        cap.center = new Vector3(0f, 0.9f, 0f);
        cap.material = pm;

        playerObj.tag = "Player";

        if (!playerObj.TryGetComponent<Health>(out _))
            playerObj.AddComponent<Health>();

        PlayerController controller = playerObj.GetComponent<PlayerController>();
        if (controller != null)
        {
            if (controller.hand == null)
            {
                var handGo = new GameObject("Hand");
                handGo.transform.SetParent(playerObj.transform);
                handGo.transform.localPosition = new Vector3(0.4f, 0.5f, 0.6f);
                handGo.transform.localRotation = Quaternion.identity;
                controller.hand = handGo.transform;
            }

            controller.isPlayer1 = isP1;
            controller.IsAIControlled = isAI;

            bool singleGamepadToP2 = PlayerPrefs.GetInt("SingleGamepadToP2", 0) == 1;

            if (isP1)
            {
                controller.horizontalAxis = "Horizontal1";
                controller.verticalAxis = "Vertical1";
                controller.jumpKey = KeyCode.Space;
                controller.attackKey = KeyCode.LeftShift;

                if (IsGamepadConnected(0) && !singleGamepadToP2)
                {
                    controller.joyHorizontalAxis = "Joy1Horizontal";
                    controller.joyVerticalAxis = "Joy1Vertical";
                    controller.joyJumpKey = KeyCode.Joystick1Button0;
                    controller.joyAttackKey = KeyCode.Joystick1Button2;
                    controller.joyDropKey = KeyCode.Joystick1Button1;
                }
                else
                {
                    controller.joyHorizontalAxis = "";
                    controller.joyVerticalAxis = "";
                    controller.joyJumpKey = KeyCode.None;
                    controller.joyAttackKey = KeyCode.None;
                    controller.joyDropKey = KeyCode.None;
                }
            }
            else
            {
                controller.horizontalAxis = "Horizontal2";
                controller.verticalAxis = "Vertical2";
                controller.jumpKey = KeyCode.Keypad0;
                controller.attackKey = KeyCode.KeypadPeriod;

                if (IsGamepadConnected(1))
                {
                    controller.joyHorizontalAxis = "Joy2Horizontal";
                    controller.joyVerticalAxis = "Joy2Vertical";
                    controller.joyJumpKey = KeyCode.Joystick2Button0;
                    controller.joyAttackKey = KeyCode.Joystick2Button2;
                    controller.joyDropKey = KeyCode.Joystick2Button1;
                }
                else if (IsGamepadConnected(0) && singleGamepadToP2)
                {
                    controller.joyHorizontalAxis = "Joy1Horizontal";
                    controller.joyVerticalAxis = "Joy1Vertical";
                    controller.joyJumpKey = KeyCode.Joystick1Button0;
                    controller.joyAttackKey = KeyCode.Joystick1Button2;
                    controller.joyDropKey = KeyCode.Joystick1Button1;
                }
                else
                {
                    controller.joyHorizontalAxis = "";
                    controller.joyVerticalAxis = "";
                    controller.joyJumpKey = KeyCode.None;
                    controller.joyAttackKey = KeyCode.None;
                    controller.joyDropKey = KeyCode.None;
                }
            }
        }
    }
}
