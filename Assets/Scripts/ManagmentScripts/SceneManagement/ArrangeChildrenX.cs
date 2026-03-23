using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrangeChildrenX : MonoBehaviour
{
	public float spacing = 20f;

	[ContextMenu("Arrange Children On X")]
	void Arrange()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);

			Vector3 pos = child.localPosition;
			pos.x = i * spacing;
			child.localPosition = pos;
		}
	}
}
