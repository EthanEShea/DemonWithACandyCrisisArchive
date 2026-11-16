using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectMirrorBox : MonoBehaviour
{
    // 
    public bool isMirrored = false;
    public GameObject isMirroredCheckBox;
    public GameObject regularLevelSelect, mirroredLevelSelect;
    public List<LevelSelectButton> buttons;
    public List<Texture> images;
    public MainMenu mainMenuScript;
    // need access to the saving and needs to load itself whenever it starts
    // it needs refence to just 2 objects of the level selects
    // should on start load them and thats it
    /// <summary>
    ///  need to also save the state whenever the player clicks on the box
    ///  // box should also add its own checkmark
    /// </summary>
    // Start is called before the first frame update
    void Start()
    {
        // call itself using save data
        SetupLevelSelect();

		LoadState();

	}

    // Update is called once per frame
    void Update()
    {



	}

	private void SetupLevelSelect()
	{
		for (int i = 0; i < buttons.Count; i++)
		{


            Button button = buttons[i].levelButton;
            buttons[i].levelPicture.texture = images[i % images.Count];
			int levelNumber = i;
            buttons[i].levelNumText.text = $"Level: {i}";
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(() => mainMenuScript.PlayLevel(levelNumber));
		}
	}


	public void ToggleMirroredState()
    {
		// called by the button
		SetMirroredState(!isMirrored);
	}
    public void SetMirroredState(bool state)
    {
        // called by this object with the save data
        if (!state)
        {
            EnableRegularState();

		}
        else
        {
            EnableMirroredState();

		}
    }

	public void EnableRegularState()
	{
        regularLevelSelect.gameObject.SetActive(true);
        mirroredLevelSelect.gameObject.SetActive(false);
        isMirrored = false;
        SaveState();
		isMirroredCheckBox.SetActive(false);
	}
	public void EnableMirroredState()
    {
		regularLevelSelect.gameObject.SetActive(false);
		mirroredLevelSelect.gameObject.SetActive(true);
        isMirrored = true;
        SaveState();
        isMirroredCheckBox.SetActive(true);
	}

    public void LoadState()
    {
		SetMirroredState(PlayerDebugStatsGlobalManager.Instance.DataGetMirroredState());

	}

    public void SaveState()
    {
        // save isMirrored
        PlayerDebugStatsGlobalManager.Instance.DataSetMirroredState(isMirrored);
	}

}
