using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class BGTeleportWhenInRange : MonoBehaviour
{
    public DialogueInteraction dialogueScript;
    public BGTeleport teleportScript;
    public bool triggerOnce = true;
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
		if (other.gameObject.CompareTag("Player") && triggerOnce && !dialogueScript.hasStartedConversation)
		{
            dialogueScript.KillSelf();

			teleportScript.Teleport();
            triggerOnce = false;
		}



	}
}
