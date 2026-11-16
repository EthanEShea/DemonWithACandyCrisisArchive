using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementPopupScript : MonoBehaviour
{
    public GameObject childToTurnOn;
    public AchievementDataLowLevel achievementToShow;

    public Animator popupAnimation;
    public Image achievementImage;
    public TextMeshProUGUI achievementTitleText, achievementDescriptionText;
    public Sound soundOnPop;

    public bool isShowingPopup;

    public Queue<AchievementDataLowLevel> achievementListToShow = new Queue<AchievementDataLowLevel>();
	// Start is called before the first frame update
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    // 
    public void StartPopUp(AchievementDataLowLevel achievementToShowArg)
    {
        childToTurnOn.SetActive(true);
		achievementListToShow.Enqueue(achievementToShowArg);

        ShowNextPopup();
	}

    public void ShowNextPopup()
    {
		if (isShowingPopup)
		{
			return;
		}

        if(achievementListToShow.Count <= 0)
        {
            return;
        }
        // called by 
        isShowingPopup = true;
		achievementToShow = achievementListToShow.Dequeue();

		achievementTitleText.text = $"{achievementToShow.nameOfAchievement}";

		achievementDescriptionText.text = $"{achievementToShow.requirementText}";
		achievementImage.sprite = achievementToShow.imageToShow;

		popupAnimation.SetTrigger("Got");
		

	}

    public void PopUpEnd()
    {
        //called by animator
        isShowingPopup = false;

		ShowNextPopup();

	}

}
