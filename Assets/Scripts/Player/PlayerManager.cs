using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    // This package contains the third person player using the cinemachine player
    // Should just be able to drag and drop the PlayerHolder ThirdPerson prefab onto the scene
    // you do have to download the Input System under the package Manager
    // This was package was made 3/12/24 using Unity 2022.3.17f1

    public bool isInMainMenu = false;
    // this is now being used to alter the player's stats i guess
    public PlayerController playerController;
    public Animator playerAnimator;
    public GameObject trialRunner; // players line runner trail

    public GameObject skinCurrent, crownObject;
    public List<GameObject> skinObjects;

    public float playerSprintSpeedBoost, playerWalkSpeedBoost;

    public int skinNumber = 0;

    public Animator demonGirlAnimator, demonGirlSecond, humanManAnimator, angelicaAnimator;

    public void Awake()
    {
        if (isInMainMenu)
        {
            return;
        }
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerAnimator = playerController._animator;
        print(playerAnimator.name);

	}
    public void EnableTrailRunner(bool state)
    {
        trialRunner.SetActive(state);
    }

    public void IncreasePlayerSpeed(bool state)
    {
        if (state)
        {
            playerController.SprintSpeed = playerController.speedSprintHolder * 2f;
            playerController.WalkSpeed = playerController.speedWalkHolder * 2f;

        }
        else
        {
            playerController.SprintSpeed = playerController.speedSprintHolder;
            playerController.WalkSpeed = playerController.speedWalkHolder;

        }
    }

    public void DecreasePlayerSpeed(bool state)
    {
        if (state)
        {
            playerController.SprintSpeed = playerController.speedSprintHolder / 4;
            playerController.WalkSpeed = playerController.speedWalkHolder / 4;
        }
        else
        {
            playerController.SprintSpeed = playerController.speedSprintHolder;
            playerController.WalkSpeed = playerController.speedWalkHolder;
        }
    }

    public void IncreaseDashDistance(bool state)
    {
        if (state)
        {
            playerController.dashSpeed = playerController.dashSpeedHolder * 2f;
        }
        else
        {
            playerController.dashSpeed = playerController.dashSpeedHolder;
        }
    }

    public void DecreaseDashDistance(bool state)
    {
        if (state)
        {
            playerController.dashSpeed = playerController.dashSpeedHolder / 4;
        }
        else
        {
            playerController.dashSpeed = playerController.dashSpeedHolder;
        }
    }


    public void EnableSkin(int skinToGoTo)
    {
        // remove the old skin
       //  print($"skin set: {skinToGoTo}");
        skinObjects[skinNumber].SetActive(false);

        // assign number
        skinNumber = skinToGoTo;

        // set another one active
        skinObjects[skinNumber].SetActive(true);

        // demon girl is 1_, human man is 2_
        // could do a modulo thing
        if (skinToGoTo >= 11)
        {
			SetAnimator(angelicaAnimator);

		}
        else if (skinToGoTo >= 10)
        {
			SetAnimator(humanManAnimator);
		}
        else if (skinToGoTo >= 6)
        {
			SetAnimator(demonGirlSecond);
		}
        else
        {
            SetAnimator(demonGirlAnimator);
        }
        //print($"skin set: {skinNumber}");
        // need to code in the changing of animators
    }

    public void SetAnimator(Animator animator)
    {
		playerAnimator = animator;

        if(playerController != null)
        {
			playerController._animator = playerAnimator;
		}


	}


    public void EnableCrown(bool state)
    {
        if (state)
        {
            crownObject.SetActive(true);
        }
        else
        {
            crownObject.SetActive(false);
        }
    }

    public void SetCameraDistance(int value)
    {
        if(playerController == null)
        {
            return;
        }
        playerController.SetCameraDistance(value);

	}


}
