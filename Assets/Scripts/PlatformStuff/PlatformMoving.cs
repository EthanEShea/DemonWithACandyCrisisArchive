using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformMoving : MonoBehaviour
{
	public Transform pointA;
	public Transform pointB;
	public float speed = 2f;

	Rigidbody rb;
	Vector3 target;

	void Awake()
	{
		rb = GetComponent<Rigidbody>();
		rb.isKinematic = true; // important
		rb.interpolation = RigidbodyInterpolation.Interpolate; // smoother visuals
		target = pointB ? pointB.position : pointA.position;
		if (pointA == null || pointB == null)
			Debug.LogWarning("Assign pointA and pointB on " + name);
	}

	void FixedUpdate()
	{
		if (pointA == null || pointB == null) return;

		Vector3 next = Vector3.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
		rb.MovePosition(next);

		if ((rb.position - target).sqrMagnitude < 0.0001f)
			target = (target == pointA.position) ? pointB.position : pointA.position;
	}

	// Optional: expose current frame velocity for the non-parenting alternative
	Vector3 lastPos;
	public Vector3 CurrentVelocity { get; private set; }

	void Start() => lastPos = rb.position;

	void LateFixedUpdate()
	{
		// call this from FixedUpdate end or keep a copy here by updating in FixedUpdate
		Vector3 newPos = rb.position;
		CurrentVelocity = (newPos - lastPos) / Time.fixedDeltaTime;
		lastPos = newPos;
	}
}
