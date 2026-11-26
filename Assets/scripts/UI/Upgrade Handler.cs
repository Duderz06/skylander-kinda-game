using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeHandler : MonoBehaviour
{

    public List<float> EXPNeededPerLevel = new List<float>();
    public float XPGained = 0f;
    public int Level = 0;

    public bool MainMove = true;
    public bool SecondaryMove = false;
    public bool Passive = false;

    public bool MainUpgrade1 = false;
    public bool MainUpgrade2 = false;
    public bool MainUpgrade3 = false;
    public bool MainUpgrade4 = false;

    public bool SecondaryUpgrade1 = false;
    public bool SecondaryUpgrade2 = false;
    public bool SecondaryUpgrade3 = false;
    public bool SecondaryUpgrade4 = false;

    public bool FinalUpgrade1 = false;
    public bool FinalUpgrade2 = false;
    public bool UltimateUpgrade = false;


    public bool ChoseTopPath1 = false;
    public bool ChoseTopPath2 = false;

    public GameObject UpgradePickerMenu;

    //want to change hp bar changing to use an observer pattern
    private Image XPBar;


    private PlayerStatsTracker TT;

    private void Awake()
    {
        UpgradePickerMenu = GameObject.Find("upgrade thing");
        XPBar = GameObject.Find("xp bar").GetComponent<Image>();
        NotifyXPChanged();

        TT = PlayerStatsTracker.Instance;


        TT.UpdatePlayerUpgrades();
    }


    //if the player levels up twice on the same frame leveling up breaks, which should never happen normally
    public void GainXP(float xp) {
        XPGained += xp;

        if (XPGained >= EXPNeededPerLevel[Level]) {

            Level++;
            ChooseUpgrade();


        }

        PlayerStuffTracker.XPGained = XPGained;
        PlayerStuffTracker.Level = Level;

        NotifyXPChanged();
    }

    public virtual void ChooseUpgrade() { 
    
        UpgradePickerMenu.SetActive(true);


    }


    public void UpdateUpgrades() { 
    
        GameObject obj = FindAnyObjectByType<AttackHandler>().gameObject;

        AttacksChar1ObjPool a = obj.GetComponent<AttacksChar1ObjPool>();

        if (a != null) { 
        
            a.UpdateUpgrades();
        
        }
    
    }



    public event Action<float, float> OnXPChanged;

    public void NotifyXPChanged()
    {

        if (Level >= EXPNeededPerLevel.Count)
        {
            return;
        }



        OnXPChanged?.Invoke(XPGained, EXPNeededPerLevel[Level]);
    }


}
