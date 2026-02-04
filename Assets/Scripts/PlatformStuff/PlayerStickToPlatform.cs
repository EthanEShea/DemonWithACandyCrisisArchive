using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStickToPlatform : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			print("Parent set");
			other.transform.parent.SetParent(transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			print("Parent removed");
			other.transform.parent.SetParent(null);
		}
	}
}
