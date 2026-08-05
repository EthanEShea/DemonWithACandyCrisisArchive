using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGTeleportInWhenInRange : MonoBehaviour
{
    // when box girl hit this objects collider turn itself off and turn on boxgirl
    // Start is called before the first frame update
    public BoxGirlFunctions functions;
    public GameObject boxGirlToTeleportIn;
    public bool canTrigger = true;
    void Start()
    {
		functions = GameObject.FindGameObjectWithTag("GameManager").GetComponent<BoxGirlFunctions>();
        boxGirlToTeleportIn.SetActive(false);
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
        functions.SetObjectActive(boxGirlToTeleportIn, true);
		functions.SpawnParticlesBoxGirl(boxGirlToTeleportIn);

	}

}
