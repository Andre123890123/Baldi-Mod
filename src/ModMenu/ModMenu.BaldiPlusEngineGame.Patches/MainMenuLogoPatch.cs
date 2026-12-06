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
		Color panel = new Color(0.14f, 0.14f, 0.14f, 1f);
		Color buttonNormal = new Color(0.20f, 0.20f, 0.20f, 1f);

		// Main-menu submenus can live on separate canvases, outside MainMenu's
		// transform. Process every root object in the active menu scene.
		foreach (GameObject sceneRoot in scene.GetRootGameObjects())
		{
			foreach (var image in sceneRoot.GetComponentsInChildren<Image>(true))
			{
				string objectName = image.gameObject.name.ToLowerInvariant();
				if (IsArtwork(objectName))
					continue;

				// Tint all UI surfaces, not just objects with "Panel" in
				// their names. Several game menus use generic Image objects.
				image.color = new Color(panel.r, panel.g, panel.b, image.color.a);
			}

			foreach (var rawImage in sceneRoot.GetComponentsInChildren<RawImage>(true))
			{
				string objectName = rawImage.gameObject.name.ToLowerInvariant();
				if (!IsArtwork(objectName))
					rawImage.color = new Color(panel.r, panel.g, panel.b, rawImage.color.a);
			}

			foreach (var button in sceneRoot.GetComponentsInChildren<Button>(true))
			{
				ColorBlock colors = button.colors;
				colors.normalColor = buttonNormal;
				colors.highlightedColor = new Color(0.31f, 0.31f, 0.31f, 1f);
				colors.pressedColor = new Color(0.10f, 0.10f, 0.10f, 1f);
				colors.selectedColor = new Color(0.25f, 0.25f, 0.25f, 1f);
				colors.disabledColor = new Color(0.13f, 0.13f, 0.13f, 0.65f);
				button.colors = colors;
			}

			foreach (var text in sceneRoot.GetComponentsInChildren<TMP_Text>(true))
			{
				string objectName = text.gameObject.name.ToLowerInvariant();
				if (!objectName.Contains("logo"))
					text.color = Color.white;
			}

			foreach (var text in sceneRoot.GetComponentsInChildren<Text>(true))
			{
				string objectName = text.gameObject.name.ToLowerInvariant();
				if (!objectName.Contains("logo"))
					text.color = Color.white;
			}

			// The title-screen backdrop may be a SpriteRenderer rather than
			// a Canvas Image. Only tint objects explicitly named as backdrops.
			foreach (var sprite in sceneRoot.GetComponentsInChildren<SpriteRenderer>(true))
			{
				string objectName = sprite.gameObject.name.ToLowerInvariant();
				if (objectName.Contains("background") || objectName.Contains("backdrop"))
					sprite.color = new Color(0.14f, 0.14f, 0.14f, sprite.color.a);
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
							material.color = new Color(0.14f, 0.14f, 0.14f, material.color.a);
					}
				}
			}
		}

		// Also set the scene camera's clear colour, which is visible wherever
		// the title-screen backdrop does not cover the full viewport.
		foreach (var camera in Resources.FindObjectsOfTypeAll<Camera>())
		{
			if (camera.gameObject.scene == scene && camera.clearFlags == CameraClearFlags.SolidColor)
				camera.backgroundColor = new Color(0.08f, 0.08f, 0.08f, 1f);
		}
	}

	private static bool IsArtwork(string objectName)
	{
		return objectName.Contains("logo") ||
			objectName.Contains("icon") ||
			objectName.Contains("cursor") ||
			objectName.Contains("portrait") ||
			objectName.Contains("character");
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
