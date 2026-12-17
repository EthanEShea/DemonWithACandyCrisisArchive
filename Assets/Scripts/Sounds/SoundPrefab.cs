using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundPrefab : MonoBehaviour
{
    public Sound soundSFX;

    public void PlaySound()
    {
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(soundSFX);
        // maybe kill self so it goes away
	}
}
