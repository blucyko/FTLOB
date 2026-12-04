using System.Collections.Generic;
using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WeaponsManager : MonoBehaviour
{
    [SerializeField] private Dictionary<WeaponCharge, bool> weaponsList;
    private int maxWeaponsEnabled;
    private List<WeaponCharge> enabledWeapons;

    public UnityEvent OnLeftClick;
    public UnityEvent OnRighClick;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    // public void ToggleWeaponEnabled(WeaponCharge weaponToToggle)
    // {
    //     if(enabledWeapons.Count >= maxWeaponsEnabled)
    //     {
    //         Debug.Log("Too many weapons enabled!");
    //         return;
    //     }

    //     weaponsList[weaponToToggle] = !weaponsList[weaponToToggle];
    //     if(enabledWeapons.Contains(weaponToToggle) && !weaponsList[weaponToToggle])
    //     {
    //        enabledWeapons.Remove(weaponToToggle); 
    //        // tell the weapon to disable the weapon charging
    //        weaponToToggle.SetState(WeaponCharge.WeaponState.Off);
    //     }
    //     else if(!enabledWeapons.Contains(weaponToToggle) && weaponsList[weaponToToggle])
    //     {
    //         enabledWeapons.Add(weaponToToggle);
    //         // tell the waepon to enable weapon charging
    //         weaponToToggle.SetState(WeaponCharge.WeaponState.On);
    //     }
    //     return;
    // }
}
