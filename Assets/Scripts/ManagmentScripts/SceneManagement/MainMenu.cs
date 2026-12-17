using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public LevelTransitionManager levelTransition;
    public PlayerDebugStatsGlobalManager playerStatManager;

    public GameObject confirmationPopup, debugStoreObject, levelSelectObject, controlsObject, outfitSelectorObject;
    public CanvasGroup mainMenuCG, pauseMenuCG, outfitCG, controlsCG, levelSelectCG;

    public SettingsManager settingManagerScript;
    public Settings settingsScript;
    public DebugStore debugStoreScript;
    public OutfitDataSaver outfitScript;
    public bool isInOptions, isInDebugStore, isInLevelSelect, isInControls, isInOutfitSelector;

    public InputManager _input;
    public ConfirmationPopUP areYouSureScript;
    public ConfirmationPopUpManager popUpManager;

    public ReselectDefaultButton reselectButtonScript;

    public Sound summonSound, deSummonSound;

    public Button levelSelectDefaultButton, mainMenuDefaultButton, controlsDefaultButton, outfitSelectorDefaultButton;

    public List<GameObject> playerUI;

    public Animator levelSelectAnimator, outfitSelectorAnimator, controlsAnimator;

    private void Awake()
    {
        levelTransition = GameObject.FindGameObjectWithTag("Transition").GetComponent<LevelTransitionManager>();
        playerStatManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<PlayerDebugStatsGlobalManager>();

        settingManagerScript = GetComponent<SettingsManager>();

	}
	public void Start()
	{
		reselectButtonScript = ReselectDefaultButton.instance;
		//print($"{reselectButtonScript.gameObject.name}");
        if(mainMenuDefaultButton == null)
        {
            return;
        }
		reselectButtonScript.SetButton(mainMenuDefaultButton);
	}
	public void TurnOffPausing()
    {
        if (settingManagerScript)
        {
            print("Turnning off pausing");
            settingManagerScript.TurnOffAllowedToPause();
        }

    }

    public void PlayGame () // new game
    {
        ReselectDefaultButton.instance.ClosedMenuGoToGamePlay();
        // done by nomal button
        // reset and start timer
        PlayerDebugStatsTimer.Instance.PauseTimer();
        PlayerDebugStatsTimer.Instance.ResetTimer();
        PlayerDebugStatsTimer.Instance.StartTimer();

        PlayerDebugStatsGlobalManager.Instance.DataSetInMainGame(true);

        PlayerDebugStatsGlobalManager.Instance.DataResetLevelCount();

        PlayerDebugStatsTimer.Instance.SetTimer(0);
        TurnOffPausing();
        // change this to be 
        levelTransition.MoveToDifferentLevel(PlayerDebugStatsGlobalManager.Instance.DataGetLevelCount());
    }

    public void PlayGameContinue()
    {
        ReselectDefaultButton.instance.ClosedMenuGoToGamePlay();
        // done by nomal button
        // reset and start timer
        PlayerDebugStatsTimer.Instance.PauseTimer();
        PlayerDebugStatsTimer.Instance.ResetTimer();
        PlayerDebugStatsTimer.Instance.StartTimer();

        PlayerDebugStatsGlobalManager.Instance.DataSetInMainGame(true);

        // reset if we were past the final leve (end screen)
        if (PlayerDebugStatsGlobalManager.Instance.dataLocal.levelCurrentlyOnMainRun >= SceneManager.sceneCountInBuildSettings - 1)
        {
            print(SceneManager.sceneCountInBuildSettings - 1);
            // go back to level 1
            PlayerDebugStatsGlobalManager.Instance.DataResetLevelCount();

        }

        float totalTimeBeforeCurrentLevel = 0;

        for (int i = 0; i < PlayerDebugStatsGlobalManager.Instance.dataLocal.levelCurrentlyOnMainRun - 1; i++)
        {
            totalTimeBeforeCurrentLevel += PlayerDebugStatsGlobalManager.Instance.dataLocal.currentLevelTimes[i];
        }
        PlayerDebugStatsTimer.Instance.SetTimer(totalTimeBeforeCurrentLevel);
        TurnOffPausing();
        // change this to be 
        levelTransition.MoveToDifferentLevel(PlayerDebugStatsGlobalManager.Instance.DataGetLevelCount());
    }

    public void ResetLevel(Button button)
    {
        // called by pause button
        // called by the button, should only reset time if not in main game
        if (!PlayerDebugStatsGlobalManager.Instance.dataLocal.isInMainRun)
        {
            PlayerDebugStatsTimer.Instance.PauseTimer();
            PlayerDebugStatsTimer.Instance.ResetTimer();
            PlayerDebugStatsTimer.Instance.StartTimer();
        }
        ReselectDefaultButton.instance.ClosedMenuGoToGamePlay();
        // if in main run do nothing
        SpawnConfirmationPopup(ResetLevelLogic, pauseMenuCG, button);
    }

    public void ResetLevelLogic()
    {
        TurnOffPausing();
        levelTransition.MoveToDifferentLevel(SceneManager.GetActiveScene().buildIndex);
    }
    public void BackToMainMenu(Button button)
    {
        // called by pause menu button
        // called by the button
        SpawnConfirmationPopup(BackToMainMenuLogic, pauseMenuCG, button);
    }

    public void BackToMainMenuLogic()
    {
        // if in main run then save everything in timer, else stop
        // called by main menu button, end game button should call something else

        if (PlayerDebugStatsGlobalManager.Instance.dataLocal.isInMainRun)
        {
            PlayerDebugStatsGlobalManager.Instance.DataSetTimeCurrentToCompleteGame(PlayerDebugStatsTimer.Instance.GetTime());
        }
        TurnOffPausing();
        PlayerDebugStatsTimer.Instance.PauseTimer();
        PlayerDebugStatsTimer.Instance.ResetTimer();
        
        levelTransition.MoveToDifferentLevel(0);
    }

    public void PlayLevel(int levelToPlay)
    {
        ReselectDefaultButton.instance.ClosedMenuGoToGamePlay();
        // called by level select buttons

        if (PlayerDebugStatsGlobalManager.Instance == null)
        {
            print("Instant null");
        }
        // set main game to false and reset and start the timer
        PlayerDebugStatsGlobalManager.Instance.DataSetInMainGame(false);
        PlayerDebugStatsTimer.Instance.PauseTimer();
        PlayerDebugStatsTimer.Instance.ResetTimer();
        PlayerDebugStatsTimer.Instance.StartTimer();

        TurnOffPausing();
        // called by pause menu button
        levelTransition.MoveToDifferentLevel(levelToPlay);

    }



    public void QuitGame (Button button)
    {
        // called by the button
        SpawnConfirmationPopup(QuitGameLogic, mainMenuCG, button);
    }

    public void QuitGameLogic()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }


    public void SpawnConfirmationPopup(Action onYes, CanvasGroup canvasGroup, Button button)
    {
        // action is the function itself
        print($"Spawned pop up {onYes}");
        GameObject popUp = Instantiate(confirmationPopup, confirmationPopup.transform.position, confirmationPopup.transform.rotation);
        ConfirmationPopUP popUpScript = popUp.GetComponent<ConfirmationPopUP>();
        popUpScript.Show(onYes, canvasGroup,reselectButtonScript);
        ReselectDefaultButton.instance.SetPreviousButton(button);
        areYouSureScript = popUpScript;


	}


	// Update is called once per frame
	void Update()
    {
        if(_input == null)
        {
            return;
        }
        if (_input.pause || _input.goBack)
        {
            _input.pause = false;
            _input.goBack = false;

            if(DestroyAreYouSure())
            {
               
            }
            else if (settingsScript != null && settingsScript.isInOptions)
            {
                settingsScript.DesummonOptionsMenu();
            }
            // else if in the debugStore then remove it
            else if (debugStoreScript != null && debugStoreScript.isInDebugStore)
            {
                debugStoreScript.DesummonDebugMenu();
            }
            else if (isInLevelSelect)
            {
                TurnOffLevelSelect();
            }
            else if (isInControls)
            {
                TurnOffControls();
            }
            else if (isInOutfitSelector)
            {
                TurnOffOutfitSelector();

			}

        }
    }

   public void TurnOffLevelSelect()
    {
		levelSelectAnimator.SetTrigger("MoveOut");
		levelSelectCG.interactable = false;
		mainMenuCG.interactable = true;
        
        isInLevelSelect = false;

		TurnOffObject(levelSelectObject);
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(deSummonSound);

        ReselectDefaultButton.instance.GoBackToPreviousButton();
    }

    public void TurnOnLevelSelect(Button button)
    {
        levelSelectAnimator.SetTrigger("Move");
        levelSelectCG.interactable = true;
		mainMenuCG.interactable = false;
        print("main menu not interactable");
        isInLevelSelect = true;
        levelSelectObject.gameObject.SetActive(true);
       // reselectButtonScript.SelectRandomButton();
        FindObjectOfType<AudioManager>().PlaySoundInstantiate(summonSound);

        ReselectDefaultButton.instance.SetPreviousButton(button);
        ReselectDefaultButton.instance.SetButton(levelSelectDefaultButton);

    }   
    
    public void TurnOffControls()
	{
		controlsAnimator.SetTrigger("MoveOut");

		mainMenuCG.interactable = true;
        controlsCG.interactable = false;
        isInControls = false;

		TurnOffObject(controlsObject);
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(deSummonSound);

        ReselectDefaultButton.instance.GoBackToPreviousButton();
    }

    public void TurnOnControls(Button button)
	{
		controlsAnimator.SetTrigger("Move");

        controlsCG.interactable = true;
		mainMenuCG.interactable = false;
        print("main menu not interactable");
        isInControls = true;
        controlsObject.gameObject.SetActive(true);
       // reselectButtonScript.SelectRandomButton();
        FindObjectOfType<AudioManager>().PlaySoundInstantiate(summonSound);

        ReselectDefaultButton.instance.SetPreviousButton(button);
        ReselectDefaultButton.instance.SetButton(controlsDefaultButton);

    }

	public void TurnOffOutfitSelector()
	{
        outfitSelectorAnimator.SetTrigger("MoveOut");
		mainMenuCG.interactable = true;
        outfitCG.interactable = false;
		isInOutfitSelector = false;
		TurnOffObject(outfitSelectorObject);
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(deSummonSound);


        // this is to prevent locked outfits from staying on
        outfitScript.SetPreviousOutfit();

		ReselectDefaultButton.instance.GoBackToPreviousButton();
	}

	public void TurnOnOutfitSelector(Button button)
	{
		outfitSelectorAnimator.SetTrigger("Move");
		mainMenuCG.interactable = false;
		outfitCG.interactable = true;
		print("main menu not interactable");
		isInOutfitSelector = true;
		outfitSelectorObject.gameObject.SetActive(true);
		outfitScript.SetButtonsState();
		// reselectButtonScript.SelectRandomButton();
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(summonSound);

		ReselectDefaultButton.instance.SetPreviousButton(button);
		ReselectDefaultButton.instance.SetButton(outfitSelectorDefaultButton);

	}




	public bool DestroyAreYouSure()
    {
        if (areYouSureScript != null)
        {
            areYouSureScript.CloseOnNo();
            return true;
        }
        return false;
    }

    public void TogglePlayerUI(bool state)
    {
        //print("turn on ui from pause menu");
        //for(int i = 0; i < playerUI.Count; i++)
        //{
        //    playerUI[i].SetActive(state);
        //}

        if(settingManagerScript == null || settingManagerScript.gm == null)
        {
            return;
        }
        if (state){
			settingManagerScript.gm.TurnOnPlayerUI();


		}
        else
        {
			settingManagerScript.gm.TurnOffPlayerUI();
		}
    }

    public void TurnOffObject(GameObject objectArg)
    {
        StartCoroutine(DelayTurnOff(objectArg));
    }

    public IEnumerator DelayTurnOff(GameObject objectArg)
    {
        print("start delay");
        print(objectArg.name);
		objectArg.SetActive(true);
		yield return new WaitForSeconds(1);
        print("After delay");
		//objectArg.SetActive(false);
	}
}
