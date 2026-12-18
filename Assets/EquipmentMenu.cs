
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class EquipmentMenu : MonoBehaviour
{
    [Header("プレイヤー")]
    public Playerstatus player;

    [Header("ステータス表示")]
    public TMP_Text weaponText;
    public TMP_Text armorText;
    public TMP_Text statusText;

    [Header("装備画面")]
    public GameObject equipmentPanel;

    [Header("装備選択")]
    public TMP_Dropdown weaponDropdown;
    public TMP_Dropdown armorDropdown;

    private bool isOpen = false;

    void Start()
    {
        weaponDropdown.onValueChanged.RemoveAllListeners();
        armorDropdown.onValueChanged.RemoveAllListeners();

        weaponDropdown.onValueChanged.AddListener(ChangeWeapon);
        armorDropdown.onValueChanged.AddListener(ChangeArmor);

        equipmentPanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.iKey.wasPressedThisFrame)
        {
            ToggleMenu();
        }

        if (isOpen)
        {
            UpdateMenu();
        }
    }

    public void ToggleMenu()
    {
        isOpen = !isOpen;
        equipmentPanel.SetActive(isOpen);

        if (isOpen)
        {
            RefreshDropdowns();
            UpdateMenu();
        }
    }
    void RefreshDropdowns()
    {
        if (player == null) return;

        weaponDropdown.ClearOptions();
        armorDropdown.ClearOptions();

        weaponDropdown.options.Add(
            new TMP_Dropdown.OptionData("なし"));

        armorDropdown.options.Add(
            new TMP_Dropdown.OptionData("なし"));

        foreach (EquipmentData item in player.ownedWeapons)
        {
            if (item != null)
            {
                weaponDropdown.options.Add(
                    new TMP_Dropdown.OptionData(item.equipmentName));
            }
        }

        foreach (EquipmentData item in player.ownedArmors)
        {
            if (item != null)
            {
                armorDropdown.options.Add(
                    new TMP_Dropdown.OptionData(item.equipmentName));
            }
        }

        int weaponIndex = player.equippedWeapon == null
            ? 0 : player.ownedWeapons.IndexOf(player.equippedWeapon) + 1;

        int armorIndex = player.equippedArmor == null
            ? 0 : player.ownedArmors.IndexOf(player.equippedArmor) + 1;

        weaponDropdown.SetValueWithoutNotify(weaponIndex);
        armorDropdown.SetValueWithoutNotify(armorIndex);

        weaponDropdown.RefreshShownValue();
        armorDropdown.RefreshShownValue();
    }
    public void ChangeWeapon(int index)
    {
        if (player == null) return;

        if (index == 0)
        {
            player.EquipWeapon(null);
        }
        else if (index > 0 && index <= player.ownedWeapons.Count)
        {
            EquipmentData weapon = player.ownedWeapons[index - 1];

            if (weapon != null)
            {
                player.EquipWeapon(weapon);
            }
        }

        Debug.Log("武器変更処理：" + index);

        UpdateMenu();
    }
    public void ChangeArmor(int index)
    {
        if (player == null) return;

        if (index == 0)
        {
            player.EquipArmor(null);
        }
        else if (index > 0 && index <= player.ownedArmors.Count)
        {
            EquipmentData armor = player.ownedArmors[index - 1];

            if (armor != null)
            {
                player.EquipArmor(armor);
            }
        }

        Debug.Log("防具変更処理：" + index);

        UpdateMenu();
    }
    public void UpdateMenu()
    {
        if (player == null) return;

        weaponText.text = "武器：" +
            (player.equippedWeapon != null
            ? player.equippedWeapon.equipmentName : "なし");

        armorText.text = "防具：" +
            (player.equippedArmor != null
            ? player.equippedArmor.equipmentName : "なし");

        statusText.text =
            "HP：" + player.currentHp + " / " + player.MaxHp +
            "\n攻撃：" + player.Attack +
            "\n防御：" + player.Defense;
    }
}
