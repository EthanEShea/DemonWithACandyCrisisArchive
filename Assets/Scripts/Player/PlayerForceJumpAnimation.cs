using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerForceJumpAnimation : MonoBehaviour
{
    public string triggerToTriggerName = "Jump";
    public Animator animator;
    public PlayerManager playerManager;
    // Start is called before the first frame update
    void Start()
    {
		animator = playerManager.playerAnimator;
        //animator = GetComponent<Animator>();
        print(animator.name);
        animator.SetBool("Jump", true);
		//animator.SetBool("Jump", false);
	}

    // Update is called once per frame
    void Update()
	{
		//animator.SetBool("Jump", true);
		//animator.SetTrigger("Jump");
	}
}
