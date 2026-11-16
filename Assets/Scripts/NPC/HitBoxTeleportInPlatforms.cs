using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitBoxTeleportInPlatforms : MonoBehaviour
{

	public GameObject platformsToSpawnIn;
	public bool canTrigger = true;
	public Sound spawnInObjectsSFX;
	void Start()
	{
		platformsToSpawnIn.SetActive(false);
	}

	// Update is called once per frame
	void Update()
	{

	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player") && canTrigger)
		{
			canTrigger = false;

			TeleportInBoxGirl();

		}
	}

	public void TeleportInBoxGirl()
	{
		platformsToSpawnIn.SetActive(true);
		FindObjectOfType<AudioManager>().PlaySoundInstantiate(spawnInObjectsSFX);
	}

}
