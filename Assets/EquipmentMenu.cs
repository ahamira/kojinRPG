
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class EquipmentMenu : MonoBehaviour
{
    public Playerstatus player;

    public TMP_Text weaponText;
    public TMP_Text armorText;
    public TMP_Text statusText;

    public GameObject equipmentPanel;

    public TMP_Dropdown weaponDropdown;
    public TMP_Dropdown armorDropdown;

    private bool isOpen = false;

    void Start()
    {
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
        weaponDropdown.ClearOptions();
        armorDropdown.ClearOptions();

        List<string> weapons = new List<string>();
        List<string> armors = new List<string>();

        weapons.Add("‚È‚µ");
        armors.Add("‚È‚µ");

        foreach (EquipmentData item in player.ownedWeapons)
        {
            weapons.Add(item.equipmentName);
        }

        foreach (EquipmentData item in player.ownedArmors)
        {
            armors.Add(item.equipmentName);
        }

        weaponDropdown.AddOptions(weapons);
        armorDropdown.AddOptions(armors);

        int weaponIndex = player.equippedWeapon == null
            ? 0 : player.ownedWeapons.IndexOf(player.equippedWeapon) + 1;

        int armorIndex = player.equippedArmor == null
            ? 0 : player.ownedArmors.IndexOf(player.equippedArmor) + 1;

        weaponDropdown.SetValueWithoutNotify(weaponIndex);
        armorDropdown.SetValueWithoutNotify(armorIndex);
    }

    public void ChangeWeapon(int index)
    {
        if (index == 0)
        {
            player.equippedWeapon = null;
        }
        else if (index > 0 && index <= player.ownedWeapons.Count)
        {
            player.EquipWeapon(player.ownedWeapons[index - 1]);
        }

        UpdateMenu();
    }

    public void ChangeArmor(int index)
    {
        if (index == 0)
        {
            player.equippedArmor = null;
        }
        else if (index > 0 && index <= player.ownedArmors.Count)
        {
            player.EquipArmor(player.ownedArmors[index - 1]);
        }

        UpdateMenu();
    }

    public void UpdateMenu()
    {
        if (player == null) return;

        weaponText.text = "•ŠíF" +
            (player.equippedWeapon != null
            ? player.equippedWeapon.equipmentName : "‚È‚µ");

        armorText.text = "–h‹ïF" +
            (player.equippedArmor != null
            ? player.equippedArmor.equipmentName : "‚È‚µ");

        statusText.text =
            "HPF" + player.currentHp + " / " + player.MaxHp +
            "\nUŒ‚F" + player.Attack +
            "\n–hŒäF" + player.Defense;
    }
}
