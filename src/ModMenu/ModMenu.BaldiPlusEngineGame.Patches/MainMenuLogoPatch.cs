using System.Collections;
using HarmonyLib;
using ModMenu.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace ModMenu.BaldiPlusEngineGame.Patches;

[HarmonyPatch(typeof(MainMenu), "Start")]
internal static class MainMenuLogoPatch
{
	public const string Name = "PlusModMenuVersion";

	public static string Text => $"Mod Menu+ {AssemblyInfo.VERSION}";

	private static void Postfix(MainMenu __instance)
	{
		__instance.StartCoroutine(Add(__instance));
	}

	private static IEnumerator Add(MainMenu menu)
	{
		yield return null;

		ApplyDarkTheme(menu.gameObject.scene);

		var reminder = menu.transform.Find("Reminder");
		var source = reminder != null ? reminder.GetComponent<TMP_Text>() : null;
		if (source == null || menu.transform.Find(Name) != null)
		{
			yield break;
		}
		var shown = source.gameObject.activeSelf && !string.IsNullOrWhiteSpace(source.text);
		var label = Object.Instantiate(source.gameObject, source.transform.parent).GetComponent<TMP_Text>();
		label.name = Name;
		label.gameObject.SetActive(true);
		foreach (var behaviour in label.GetComponents<MonoBehaviour>())
		{
			if (behaviour is not TMP_Text) Object.DestroyImmediate(behaviour);
		}
		label.raycastTarget = false;
		label.enableWordWrapping = false;
		label.text = Text;
		label.color = Color.white;
		var position = source.transform.localPosition;
		if (shown)
		{
			source.ForceMeshUpdate();
			position.y -= source.preferredHeight + 1f;
		}
		label.transform.localPosition = position;
	}

	private static void ApplyDarkTheme(Scene scene)
	{
		Color pitchBlack = Color.black;

		// Only recolour objects explicitly identified as the scene backdrop.
		// Leave buttons, panels, icons, decorative images, and text untouched.
		foreach (GameObject sceneRoot in scene.GetRootGameObjects())
		{
			foreach (var image in sceneRoot.GetComponentsInChildren<Image>(true))
			{
				string objectName = image.gameObject.name.ToLowerInvariant();
				if (objectName.Contains("background") || objectName.Contains("backdrop"))
					image.color = new Color(0f, 0f, 0f, image.color.a);
			}

			foreach (var rawImage in sceneRoot.GetComponentsInChildren<RawImage>(true))
			{
				string objectName = rawImage.gameObject.name.ToLowerInvariant();
				if (objectName.Contains("background") || objectName.Contains("backdrop"))
					rawImage.color = new Color(0f, 0f, 0f, rawImage.color.a);
			}

			foreach (var sprite in sceneRoot.GetComponentsInChildren<SpriteRenderer>(true))
			{
				string objectName = sprite.gameObject.name.ToLowerInvariant();
				if (objectName.Contains("background") || objectName.Contains("backdrop"))
					sprite.color = new Color(0f, 0f, 0f, sprite.color.a);
			}

			foreach (var renderer in sceneRoot.GetComponentsInChildren<Renderer>(true))
			{
				string objectName = renderer.gameObject.name.ToLowerInvariant();
				if ((objectName.Contains("background") || objectName.Contains("backdrop")) &&
					renderer is not SpriteRenderer)
				{
					foreach (var material in renderer.materials)
					{
						if (material != null && material.HasProperty("_Color"))
							material.color = new Color(0f, 0f, 0f, material.color.a);
					}
				}
			}
		}

		// Any uncovered area of the menu viewport should also be pure black.
		foreach (var camera in Resources.FindObjectsOfTypeAll<Camera>())
		{
			if (camera.gameObject.scene == scene && camera.clearFlags == CameraClearFlags.SolidColor)
				camera.backgroundColor = pitchBlack;
		}
	}

	internal static (TMP_Text? label, TMP_Text? above) Find()
	{
		var menu = Object.FindObjectOfType<MainMenu>();
		if (menu == null) return (null, null);
		var label = menu.transform.Find(Name)?.GetComponent<TMP_Text>();
		var reminder = menu.transform.Find("Reminder")?.GetComponent<TMP_Text>();
		return (label, reminder != null && reminder.gameObject.activeSelf ? reminder : null);
	}
}
