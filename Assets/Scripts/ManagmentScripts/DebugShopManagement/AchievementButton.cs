using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class AchievementButton : MonoBehaviour
{
    // has the achievement its tied to
    // text for name above the button
    // enable/disable on button
    public AchievementDataLowLevel achievementObject;

    public bool hasAchieved = false; // is it purachable
    public bool isEnabled = false; // does the player have it enabled


    public GameObject enableObject, disableObject;

    public OutfitDataSaver outfitSaver;

	private void Start()
	{
		//outfitSaver = FindObjectOfType<OutfitDataSaver>();
	}


	public bool GetAchievementStatus()
    {
        // called on load by the achievment saver
        // if the achivement saver says it has been achieved, make this enableable

        if(AchievementSaver.instance.GetAchievementState(achievementObject.nameOfAchievement) == true)
        {
            return true;

		}
        else
        {
            return false;
        }
    }

    public void SetOutfit()
    {
        // sets outfit for player, (changes what number the player outfit is)
        // needs to reference debug store?
        // also to the player manager to set the number

        outfitSaver.SetOutfit(this);
	}

    public void SetStartingState(int outfitOn)
    {
        // its currently active
        if(achievementObject.skinNumber == outfitOn)
        {
            print($"starting skin num: {outfitOn}");
            SetEnabled();
		}
        else if (GetAchievementStatus())
        {

            SetDisabled();
		}
        else
        {

            SetLocked();
		}

        ToggleState();


	}
    public void ToggleState()
    {
        if (!hasAchieved)
        {
            // disabled (blacked out)
            SetLocked();

		}
        else if (isEnabled)
        {
            // is picked so show it as enabled green
            SetEnabled();

		}
        else
        {
            // not chosen so red disabled
            SetDisabled();

		}

    }

    public void SetLocked()
    {
		isEnabled = false;
		hasAchieved = false;
	}

    public void SetEnabled()
    {
		// if its already selected then just equip it, it can't be locked

		//outfitSaver.currentButton = this;
		// set outfit to true
		SetOutfit();
		isEnabled = true;
		hasAchieved = true;

	}

    public void SetDisabled()
    {
		// this should just be the button state (shouldn't be pressable)
		isEnabled = false;
		hasAchieved = true;

	}

}
