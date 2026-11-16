using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using UnityEngine.InputSystem;

public class ReselectDefaultButton : MonoBehaviour
{
    public static ReselectDefaultButton instance;

    public GameObject  currentButton; // Assign your default/fallback button in Inspector
    public Button previousButton;

    public List<GameObject> defaultButtons;
    public List<Button> validButtonsStore;
    public Button[] allButtonsStore;

    public bool shouldReselectButton = true;
	public PlayerInput playerInput; // 		playerInput = FindObjectOfType<PlayerInput>();

	private void Awake()
	{
        // doenst need ot kill self since part of parent
		if (instance != null)
		{
			instance.OnSceneChange();
		}
	}
	void Start()
	{
		print($"PLAYER INPUT SHOUDL BE SET HERE: {gameObject.name}");
		playerInput = FindObjectOfType<PlayerInput>();
		if (instance == null)
        {
            OnSceneChange();

			print($"set instance: {gameObject.name}");
            instance = this;
        }
        else
		{
			instance.OnSceneChange();
			print($"set instance: {gameObject.name}");
			Destroy(gameObject);
            return;
        }
       // DontDestroyOnLoad(gameObject);


    }
    void Update()
	{

		if (!shouldReselectButton)
        {
            return;
        }
        if ((EventSystem.current.currentSelectedGameObject == null || !EventSystem.current.currentSelectedGameObject.activeInHierarchy) && Gamepad.current != null)
        {
            return;
            print("setting random button");
            // Check if the user is trying to navigate with controller
            Vector2 nav = Gamepad.current.leftStick.ReadValue();
            bool dpadPressed = Gamepad.current.dpad.ReadValue() != Vector2.zero;
            bool submitPressed = Gamepad.current.buttonSouth.wasPressedThisFrame; // A / Cross

            if (nav != Vector2.zero || dpadPressed || submitPressed)
            {

            }
            else
            {
              //  print($"{nav} {dpadPressed} {submitPressed}");
            }
           // print($"{EventSystem.current.currentSelectedGameObject == null} {!EventSystem.current.currentSelectedGameObject.activeInHierarchy} {Gamepad.current != null}");
            SelectRandomButton();
        }
        else
        {
            if (EventSystem.current.currentSelectedGameObject != null)
            {
                GameObject selectedObj = EventSystem.current.currentSelectedGameObject;

                Selectable selectable = selectedObj.GetComponent<Selectable>();
                if (selectable != null && selectable.interactable)
                {

                   // Debug.Log($"{selectedObj.name} is interactable!");
                }
                else
                {
                    SelectRandomButton();
                    Debug.Log($"{selectedObj.name} is NOT interactable.");
                }

                //print(EventSystem.current.currentSelectedGameObject.name);
            }

        }
    }

    public void OnSceneChange()
	{
		print($"PLAYER INPUT SHOUDL BE SET HERE: {gameObject.name}");
		playerInput = FindObjectOfType<PlayerInput>();
	}
    public bool CheckButton(GameObject defaultButton)
    {
        if (defaultButton == null || !defaultButton.activeInHierarchy)
        {
          //  print("Null or not active");
            return false;
        }

        // Check if it has a Selectable component (e.g., Button, Toggle, etc.)
        Selectable selectable = defaultButton.GetComponent<Selectable>();
        if (selectable == null || !selectable.interactable)
        {
           // print("Not null or not interactiable");
            return false;
        }

        // Check parent CanvasGroups for interactable = false
        Transform current = defaultButton.transform;
        while (current != null)
        {
            CanvasGroup cg = current.GetComponent<CanvasGroup>();
            if (cg != null && !cg.interactable)
            {
               // print("Null or parent is not interactable");
                return false;
            }


            current = current.parent;
        }

        // this means this button works
        return true;
    }

    public void SelectRandomButton()
    {
        bool foundButton = false;
        int i = 0;
        for(i = 0; i < defaultButtons.Count; i++)
        {
            if (CheckButton(defaultButtons[i]))
            {
                foundButton = true;
            //    print("found button");
                break;
            }
        }

        if (foundButton)
        {
            SetButton(defaultButtons[i].GetComponent<Button>());
        }
        else
        {
            SetRandomButton();
        }
      //  print("Setting default button");

    }

    public void SetRandomButton()
    {
       // print("setting random button function");
        Button[] allButtons = FindObjectsOfType<Button>(true);
        List<Button> validButtons = allButtons
            .Where(b => b.gameObject.activeInHierarchy && b.enabled && b.interactable)
            .ToList();
        validButtonsStore = validButtons;
        allButtonsStore = allButtons;
        if (validButtons.Count == 0)
        {
            Debug.LogWarning("No valid buttons found to select.");
            return;
        }
        int i = 0;
        for (i = 0; i < validButtons.Count; i++)
        {
            bool failed = false;
            // Check parent CanvasGroups for interactable = false
            Transform current = validButtons[i].transform;
            while (current != null)
            {
                CanvasGroup cg = current.GetComponent<CanvasGroup>();
                if (cg != null && !cg.interactable)
                {
                  //  print("Null or parent is not interactable");

                    break; // go further in for
                }

                current = current.parent;
            }

            if (failed)
            {
                continue;
            }
            else
            {
                break;
            }
        }



        Button randomButton = validButtons[i];

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(randomButton.gameObject);
        currentButton = randomButton.gameObject;
    }



    public void SetDefaultButton()
    {
       // print("In default button function");
        currentButton = defaultButtons[0];
        EventSystem.current.SetSelectedGameObject(defaultButtons[0]);
    }    

    public void SetAndGoToButton(Button buttonToSet)
    {
        // call for hte main menu buttons
        SetPreviousButton(buttonToSet);
        SetButton(buttonToSet);
    }

    public void SetPreviousButton(Button buttonToSet)
    {
        previousButton = buttonToSet;
    }
    
    public void GoBackToPreviousButton()
    {
        if(previousButton == null)
        {

            return;
		}        
        // do this for every button other than the starting buttons
		if (EventSystem.current.currentSelectedGameObject != null)
		{
			EventSystem.current.currentSelectedGameObject.gameObject.GetComponent<ButtonSFXOnHover>().ResetButtonVisual();

		}
		// if not on controller dont need it to be set
		//if (!CheckIfOnController())
		//{
		//	return;
		//}



		print("set button from previous");
		SetButton(previousButton);
    }
    public void SetButton(Button buttonToSet)
    {
		if (EventSystem.current.currentSelectedGameObject != null)
		{
			EventSystem.current.currentSelectedGameObject.gameObject.GetComponent<ButtonSFXOnHover>().ResetButtonVisual();

		}

		currentButton = buttonToSet.gameObject;
		if (!CheckIfOnController())
		{
			return;
		}
		EventSystem.current.SetSelectedGameObject(buttonToSet.gameObject);
        print(currentButton.name);
    }

    public void ClosedMenuGoToGamePlay()
	{
		shouldReselectButton = false;
		currentButton.GetComponent<ButtonSFXOnHover>().ResetButtonVisual();
		if (EventSystem.current.currentSelectedGameObject == null)
		{
            print("button is null");
			return;
		}
		print($"{EventSystem.current.currentSelectedGameObject.gameObject.name}");
        EventSystem.current.currentSelectedGameObject.gameObject.GetComponent<ButtonSFXOnHover>().ResetButtonVisual();


		EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenedMenuPausedButtons()
    {
        shouldReselectButton = true;
    }

	public bool CheckIfOnController()
	{
        //print($"{playerInput.currentControlScheme}");
		if (playerInput.currentControlScheme == "KeyboardMouse")
		{
			//print("is keyabord");
			return false;
		}
        else
        {
            //print("on controolller");
        }
            return true;
	}

}
