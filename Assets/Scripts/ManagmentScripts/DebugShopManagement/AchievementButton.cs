using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class AchievementButton : MonoBehaviour
{
    // has the achievement its tied to
    // text for name above the button
    // enable/disable on button
    public AchievementDataLowLevel achievementObject;

    public bool hasAchieved = false; // is it purachable
    public bool isEnabled = false; // does the player have it enabled


	public GameObject button;
	public Button buttonAsset;
	public TextMeshProUGUI buttonText, titleText;

	public GameObject enableObject, disableObject;

    public OutfitDataSaver outfitSaver;

	private void Start()
	{
        //outfitSaver = FindObjectOfType<OutfitDataSaver>();
        titleText.text = achievementObject.titleForButton;
	}

	public void ChangeButtonColor(Color colorToChangeTo)
	{

		buttonAsset.image.color = colorToChangeTo;
	}

	public bool GetAchievementStatus()
    {
        // called on load by the achievment saver
        // if the achivement saver says it has been achieved, make this enableable

        if(AchievementSaver.instance.GetAchievementState(achievementObject.id) == true)
        {
            return true;

		}
        else
        {
            return false;
        }
    }
	public void SetAchievementObject(AchievementDataLowLevel button)
	{
		achievementObject = button;
	}
	public void SetOutfit()
    {
        // sets outfit for player, (changes what number the player outfit is)
        // needs to reference debug store?
        // also to the player manager to set the number

        outfitSaver.SetOutfit(this);
	}

    public void SetOutfitTemp()
    {
		// this should only show it off temporaryliy (maybe also when on hover?)
		// should only called if it is locked
		// should reset back to previous outfit (store that number somewhere on call)

		outfitSaver.SetOutfit(this, true);

	}


    public void SetStartingState(int outfitOn = -1)
    {
        // its currently active
        if(achievementObject.skinNumber == outfitOn)
        {
            //print($"starting skin num: {achievementObject.id}");
            SetEnabled();

		}
        else if (GetAchievementStatus())
        {
			//print($"Disabled skin num: {achievementObject.id}");
			SetDisabled();

		}
        else
        {
			//print($"Locked skin num: {achievementObject.id}");
			SetLocked();

		}

       // ToggleState();


	}
    public void ToggleState()
    {
		// on button press

		// its currently active
		print($"{GetAchievementStatus()}");
		// has unlocked outfit pressed to equip
		if (GetAchievementStatus())
		{
			print($"starting skin num: {achievementObject.id}");
			SetEnabled();

		}
		//else if (GetAchievementStatus())
		//{

		//	print($"Disabled skin num: {achievementObject.id}");
		//	SetDisabled();

		//}
		else
		{
			print($"Locked skin num: {achievementObject.id}");
			SetLocked();
			SetOutfitTemp();
		}

	}

    public void SetLocked()
    {
		isEnabled = false;
		hasAchieved = false;
		ChangeButtonColor(outfitSaver.CantAffordColor);
		buttonText.text = "Locked";
	}

    public void SetEnabled()
    {
		// if its already selected then just equip it, it can't be locked

		//outfitSaver.currentButton = this;
		// set outfit to true
		SetOutfit();
		isEnabled = true;
		hasAchieved = true;
		ChangeButtonColor(outfitSaver.EnabledColor);
		buttonText.text = "Enabled";
	}

    public void SetDisabled()
    {
		// this should just be the button state (shouldn't be pressable)
		isEnabled = false;
		hasAchieved = true;
		ChangeButtonColor(outfitSaver.DisabledColor);
		buttonText.text = "Disabled";
		//print("Got disabled button");
	}

}
