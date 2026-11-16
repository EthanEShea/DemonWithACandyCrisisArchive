using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementColliderInLevel : MonoBehaviour
{
    public int achievementNum = 0;
    public bool canTrigger = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter(Collider other)
	{
        if (other.CompareTag("Player"))
        {
            if (canTrigger)
            {
                canTrigger = false;
				AchievementSaver.instance.GetAchievement(achievementNum);
			}

        }
	}

    public void AchievementsTiedToThis()
    {
		AchievementSaver.instance.GetAchievement(2); // find tan boxgirl
		AchievementSaver.instance.GetAchievement(6); // stand on boxgirl
		AchievementSaver.instance.GetAchievement(11); // hit by door
		AchievementSaver.instance.GetAchievement(16); // fall into pipe
	}


}
