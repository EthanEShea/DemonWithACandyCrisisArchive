using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OutfitDataSaver : MonoBehaviour
{
    // is going to save/load outfits
    // looks at achievments required for each one

    // saved on scene like debug store, 
    public List<AchievementButton> buttons;

	public PlayerManager playerManager;
	public DebugStore debugStore;

    public AchievementButton currentButton; // disabled this on new one, starts off as default one

	public Color NormalColor = Color.black;                     // Black
	public Color CantAffordColor = new Color(0.3f, 0.3f, 0.3f); // Dark Grey
	public Color CanAffordColor = Color.white;                 // White
	public Color EnabledColor = Color.green;                   // Green
	public Color DisabledColor = Color.red;

    public TextMeshProUGUI titleOfOutfitText, requirementsText;
    public AchievementButton previousOnButton;
    public AchievementButton defaultButtonSkin;
	private void Awake()
	{
        SetSelfCVar();
	}
	// Start is called before the first frame update
	void Start()
    {
      //  SetSelfCVar();
		debugStore = FindObjectOfType<DebugStore>();
		playerManager = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>();
        SetStartingOutfit();

        AchievementSaver.instance.outfitDataSaverScript = this;
		//playerManager = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>();
	}

    // Update is called once per frame
    void Update()
    {

    } // 451



    public void SetSelfCVar()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].SetAchievementObject(AchievementSaver.instance.achievements[i]);
            buttons[i].outfitSaver = this;
        }

    }

    public void SetStartingOutfit()
    {
        // loads the data for the first time
        // loads the button
        SetButtonsState();

	}

    public void ResetToDefaultSkin()
    {
        SetOutfit(defaultButtonSkin);
    }

    public void SetButtonsState()
    {
        // should be called when the player accesses the Outfit store
        // it sets every button's availability state to be worn
        // it calls the function on all of them 

        for (int i = 0; i < buttons.Count; i++)
        {
            // this hsould play the function on all of them to set their states
            // it should go through all of them cause of the whole not unlocked thing
           // print($"{debugStore.debugStatsLocal.skinNumber}");
            buttons[i].SetStartingState(debugStore.debugStatsLocal.skinNumber); 

		}

    }

    public void SetOutfit(AchievementButton scriptObject, bool isTemp = false)
    {
		//print(scriptObject.achievementObject.nameOfAchievement);
		// instad call debug store
		if (!isTemp)
        {
           // print(debugStore);
            //print(scriptObject);
			//debugStore.ChangePlayerSkin(scriptObject.achievementObject.skinNumber);
            previousOnButton = scriptObject;
		}

       //print($"{scriptObject.achievementObject.skinNumber}");

        if (currentButton != null && currentButton != scriptObject)
        {
			//print($"Deenabled: {currentButton.achievementObject.nameOfAchievement}");
			currentButton.SetStartingState();
		}

        currentButton = scriptObject;
        //print($"Enabled: {currentButton.achievementObject.nameOfAchievement}");
        // calls player manager directly
        playerManager.EnableSkin(scriptObject.achievementObject.skinNumber);

        debugStore.ChangePlayerSkin(scriptObject.achievementObject.skinNumber);

        titleOfOutfitText.text = scriptObject.achievementObject.nameOfAchievement;
		requirementsText.text = scriptObject.achievementObject.requirementText;


	}

	public void SetPreviousOutfit()
    {
        // on temp change back to current actual outfit
        SetOutfit(previousOnButton);
    }


#if UNITY_EDITOR
[ContextMenu("Assign Achievements To Buttons")]
public void AssignAchievementsToButtons()
{
    AchievementSaver saver =
        FindObjectOfType<AchievementSaver>(true);

    if (saver == null)
    {
        Debug.LogError("AchievementSaver not found!");
        return;
    }

    int count = Mathf.Min(
        buttons.Count,
        saver.achievements.Count
    );

    for (int i = 0; i < count; i++)
    {
        AchievementButton button = buttons[i];
        AchievementDataLowLevel achievement = saver.achievements[i];

        if (button == null || achievement == null)
            continue;

        // Assign achievement
        UnityEditor.Undo.RecordObject(
            button, "Assign Achievement"
        );

        button.achievementObject = achievement;

        UnityEditor.PrefabUtility
            .RecordPrefabInstancePropertyModifications(button);

        UnityEditor.EditorUtility.SetDirty(button);

        // Update title text
        if (button.titleText != null)
        {
            UnityEditor.Undo.RecordObject(
                button.titleText, "Update Outfit Title"
            );

            button.titleText.text = achievement.titleForButton;

            UnityEditor.PrefabUtility
                .RecordPrefabInstancePropertyModifications(button.titleText);

            UnityEditor.EditorUtility.SetDirty(button.titleText);
        }

        // Update button text
        if (button.buttonText != null)
        {
            UnityEditor.Undo.RecordObject(
                button.buttonText, "Update Outfit Button Text"
            );

            button.buttonText.text = "Locked";

            UnityEditor.PrefabUtility
                .RecordPrefabInstancePropertyModifications(button.buttonText);

            UnityEditor.EditorUtility.SetDirty(button.buttonText);
        }
    }

    UnityEditor.SceneManagement.EditorSceneManager
        .MarkSceneDirty(gameObject.scene);

    Debug.Log($"Assigned and updated {count} outfit buttons!");
}
#endif


}
