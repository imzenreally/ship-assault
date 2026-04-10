using UnityEngine;

/// <summary>
/// Input manager for player controls
/// </summary>
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [Header("Controls")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f;

    private Vector2 moveInput;
    private Vector2 aimInput;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentState == GameManager.GameState.Playing)
        {
            HandleInput();
        }
    }

    private void HandleInput()
    {
        // Movement input
        moveInput.x = Input.GetAxis("Horizontal");
        moveInput.y = Input.GetAxis("Vertical");

        // Normalize if needed
        if (moveInput.magnitude > 1)
        {
            moveInput = moveInput.normalized;
        }

        // Aiming input
        aimInput.x = Input.GetAxis("Mouse X");
        aimInput.y = Input.GetAxis("Mouse Y");

        // Action input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FireWeapon();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadWeapon();
        }
    }

    private void FireWeapon()
    {
        // Find player unit and fire
        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            if (unit.team == Team.Assault)
            {
                Shooter shooter = unit.GetComponent<Shooter>();
                if (shooter != null)
                {
                    shooter.Shoot();
                }
            }
        }
    }

    private void ReloadWeapon()
    {
        foreach (Unit unit in FindObjectsOfType<Unit>())
        {
            if (unit.currentWeapon != null)
            {
                unit.currentWeapon.Reload();
                AudioSystem.Instance.PlaySound(AudioSystem.RELOAD);
            }
        }
    }

    public Vector2 GetMoveInput()
    {
        return moveInput;
    }

    public Vector2 GetAimInput()
    {
        return aimInput;
    }
}
