using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AchievementDataCollection
{
	public List<AchievementSaveEntry> achievements = new List<AchievementSaveEntry>();
}



[Serializable]
public class AchievementSaveEntry
{
	public string id;
	public bool collected;
}
