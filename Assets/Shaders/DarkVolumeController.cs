using UnityEngine;

[ExecuteAlways]
public class DarkVolumeController : MonoBehaviour
{
	[Header("Darkening")]
	[Range(0f, 1f)] public float strength = 0.7f;

	[Header("Fade along local Z inside the box")]
	// These are in the box's LOCAL space where the cube spans -0.5..+0.5 on each axis.
	// Example: start=-0.2, end=0.5 means it fades as you go toward +Z face.
	public float start = -0.2f;
	public float end = 0.5f;

	public int VolW2L = Shader.PropertyToID("_VolumeWorldToLocal");
	public int Strength = Shader.PropertyToID("_Strength");
	public int Start = Shader.PropertyToID("_Start");
	public int End = Shader.PropertyToID("_End");

	void Update()
	{
		Shader.SetGlobalMatrix(VolW2L, transform.worldToLocalMatrix);
		Shader.SetGlobalFloat(Strength, strength);
		Shader.SetGlobalFloat(Start, start);
		Shader.SetGlobalFloat(End, end);
	}
}//
