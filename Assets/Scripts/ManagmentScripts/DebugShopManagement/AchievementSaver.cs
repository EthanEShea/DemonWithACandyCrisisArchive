using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
public class AchievementSaver : MonoBehaviour
{
	// this one will save achievements when called
	// it only upadtes achievments as being gotten
	// needs to call steam api to send it out

	// this should be a singleton to always be able to access player data
	// Start is called before the first frame update
	public static AchievementSaver instance;

    // default list of them, its how they will be saved. don't edit these
    public List<AchievementDataLowLevel> achievements;

    // this is the one we save to as the public data
    public AchievementDataCollection achievementCollection; // has all achievment objects

	public string achievementSaveDataName = "/achievementSaveData.txt";

	public void Awake()
	{
		// create self if not already in
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			Destroy(gameObject);
			return;
		}

	}

	void Start()
    {
		achievementSaveDataName = HTMLPlatformUtil.GetSavePath() + achievementSaveDataName;
		LoadData();
	}

    // Update is called once per frame
    void Update()
    {
		if (Input.GetKeyDown(KeyCode.Keypad0))
		{
			LoadData();
		}
		if (Input.GetKeyDown(KeyCode.KeypadPeriod))
		{
			LoadData();
		}
		if (Input.GetKeyDown(KeyCode.Keypad1))
		{
			GetAchievement("start_game");
		}
		if (Input.GetKeyDown(KeyCode.Keypad2))
		{
			GetAchievement("collect_candy");
		}

	}


    public void GetAchievement(string name)
    {
		// this should be called by somewhere else
		// given a name, set it to true
		// this should also save the data

		// finds the achievement id within the collectoin
		// sets it to true
		for(int i = 0; i < achievementCollection.achievements.Count; i++)
		{
			// we found the right achievement name
			if (achievementCollection.achievements[i].id == name)
			{
				print("found achievement with that name");
				achievementCollection.achievements[i].collected = true;
			}

		}


		SaveData();
		LoadData();
	}

    public void SaveData()
    {
		// if achievement collection isn't set yet (no save file)
		if (achievementCollection == null)
		{
			print("no saved achievements");
			achievementCollection = new AchievementDataCollection();

			for (int i = 0; i < achievements.Count; i++)
			{
				print("adding achievement");
				achievementCollection.achievements.Add(new AchievementSaveEntry
				{
					// only copy the things needed to save. everything else is a constant
					id = achievements[i].id,
					collected = false
				});
			}
		}
		else
		{
			// already exists 
			print("achievmeents already exist");
		}

		// this saves it in a file
		string json = JsonUtility.ToJson(achievementCollection);

		// if html build
		if (HTMLPlatformUtil.IsWebGLBuild())
		{
			PlayerPrefs.SetString("AchievementData", json);
			PlayerPrefs.Save();
		}
		else // is a pc build
		{
			File.WriteAllText(achievementSaveDataName, json);
		}
	}

	public void LoadData()
	{
		// this should load on start, its not dependant on other scripts
		// it fills out the achievementCOllection object that other's can reference
		string saveString = "";
		print("loading data in achievment saver");

		if (HTMLPlatformUtil.IsWebGLBuild())
		{
			if (!PlayerPrefs.HasKey("AchievementData"))
			{
				Debug.Log("AchievementData not found in PlayerPrefs, creating default.");
				SaveData();
			}

			saveString = PlayerPrefs.GetString("AchievementData");
		}
		else
		{

			if (!File.Exists(achievementSaveDataName))
			{
				Debug.Log("AchievementData file not found, creating default.");
				SaveData();
			}

			saveString = File.ReadAllText(achievementSaveDataName);
		}

		// deloads it
		achievementCollection = JsonUtility.FromJson<AchievementDataCollection>(saveString);

	}

	public void DeleteData()
	{
		if (HTMLPlatformUtil.IsWebGLBuild())
		{
			if (PlayerPrefs.HasKey("AchievementData"))
			{
				PlayerPrefs.DeleteKey("AchievementData");
				achievementCollection = null;
				print("Deleted CandyData from PlayerPrefs");
			}

			PlayerPrefs.Save();
		}
		else
		{
			if (File.Exists(achievementSaveDataName))
			{
				File.Delete(achievementSaveDataName);
				achievementCollection = null;
				print("Deleted save candyData");
			}

		}

		LoadData();
	}


	public bool GetAchievementState(string name)
	{
		// used by the buttons on the outfit store
		// finds teh echivement based on name and returns if gotten or not
		for (int i = 0; i < achievementCollection.achievements.Count; i++)
		{
			// we found the right achievement name
			if (achievementCollection.achievements[i].id == name)
			{
				return achievementCollection.achievements[i].collected ;
			}

		}
		return false;
	}

}
