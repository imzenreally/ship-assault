using UnityEngine;

/// <summary>
/// Main menu UI for loadout selection
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Menu Screens")]
    public GameObject mainMenu;
    public GameObject loadoutScreen;
    public GameObject startButton;

    [Header("Loadout Slots")]
    public LoadoutSlot[] assaultSlots;
    public LoadoutSlot[] defenseSlots;

    private WeaponData selectedAssaultWeapon;
    private WeaponData selectedDefenseWeapon;

    private void Start()
    {
        selectedAssaultWeapon = GetDefaultWeapon();
        selectedDefenseWeapon = GetDefaultWeapon();
        UpdateButtons();
    }

    private WeaponData GetDefaultWeapon()
    {
        return Resources.Load<WeaponData>("Weapons/M14");
    }

    public void OnStartGame()
    {
        Debug.Log("Starting game with selected loadouts");
        // Pass loadouts to game manager and start
        StartGameManager.Instance.SetLoadouts(selectedAssaultWeapon, selectedDefenseWeapon);
        StartGameManager.Instance.StartGame();
    }

    public void OnSelectAssaultWeapon(int index)
    {
        selectedAssaultWeapon = availableWeapons[index];
        UpdateButtons();
    }

    public void OnSelectDefenseWeapon(int index)
    {
        selectedDefenseWeapon = availableWeapons[index];
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        // Update button text with current selections
        if (startButton != null)
        {
            startButton.name = $"Start - Assault: {selectedAssaultWeapon.weaponName}";
        }
    }

    public void ShowLoadoutScreen()
    {
        mainMenu.SetActive(false);
        loadoutScreen.SetActive(true);
    }

    public void BackToMainMenu()
    {
        loadoutScreen.SetActive(false);
        mainMenu.SetActive(true);
    }
}

/// <summary>
/// Loadout slot UI for weapon selection
/// </summary>
public class LoadoutSlot : MonoBehaviour
{
    public WeaponData weaponData;
    public GameObject slotButton;

    public void SelectWeapon()
    {
        Debug.Log($"Selected weapon: {weaponData.weaponName}");
        // Call main menu to update selection
        MainMenuUI menu = FindObjectOfType<MainMenuUI>();
        if (menu != null)
        {
            menu.OnSelectAssaultWeapon(System.Array.IndexOf(menu.availableWeapons, weaponData));
        }
    }
}
