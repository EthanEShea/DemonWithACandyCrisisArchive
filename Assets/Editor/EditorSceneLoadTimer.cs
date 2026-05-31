using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class EditorSceneLoadTimer
{
	private static double startTime;
	private static string loadingScenePath;

	static EditorSceneLoadTimer()
	{
		EditorSceneManager.sceneOpening += OnSceneOpening;
		EditorSceneManager.sceneOpened += OnSceneOpened;
	}

	private static void OnSceneOpening(string path, OpenSceneMode mode)
	{
		loadingScenePath = path;
		startTime = EditorApplication.timeSinceStartup;
	}

	private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
	{
		double loadTime = EditorApplication.timeSinceStartup - startTime;

		Debug.Log($"Editor loaded scene '{scene.name}' in {loadTime:F3} seconds. Path: {loadingScenePath}");
	}
}