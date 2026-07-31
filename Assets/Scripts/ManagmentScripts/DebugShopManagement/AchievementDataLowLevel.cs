using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Achievement", menuName = "Achievement")]

public class AchievementDataLowLevel : ScriptableObject
{
	// scriptable object
	// currently only has a name
	// objects reference the entire object when sending teh achievement
	public string id; // more compact name of it
	public string titleForButton;
	public Sprite imageToShow;
	public string nameOfAchievement; // real name to display later
	public string requirementText; // display of what the player should do to get it
	public int skinNumber; // number of skin (based on player manager)
	//public bool hasGotten = false; // not sure if i shoudl include it like this or not
	// might have requirements, description,
}
