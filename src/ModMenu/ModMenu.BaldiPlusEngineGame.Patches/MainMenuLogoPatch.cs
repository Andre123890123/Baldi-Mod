using System.Collections;
using HarmonyLib;
using ModMenu.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

		ApplyDarkTheme(menu.transform);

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

	private static void ApplyDarkTheme(Transform root)
	{
		// Keep the game's logo and decorative icons intact, while darkening
		// actual menu surfaces and button backgrounds.
		foreach (var image in root.GetComponentsInChildren<Image>(true))
		{
			string objectName = image.gameObject.name.ToLowerInvariant();
			if (objectName.Contains("logo") || objectName.Contains("icon") || objectName.Contains("cursor"))
			{
				continue;
			}

			bool isButtonGraphic = image.GetComponentInParent<Button>() != null;
			bool isMenuSurface =
				objectName.Contains("background") ||
				objectName.Contains("panel") ||
				objectName.Contains("window") ||
				objectName.Contains("frame") ||
				objectName.Contains("container");

			if (isButtonGraphic || isMenuSurface)
			{
				image.color = new Color(0.16f, 0.16f, 0.16f, image.color.a);
			}
		}

		foreach (var button in root.GetComponentsInChildren<Button>(true))
		{
			ColorBlock colors = button.colors;
			colors.normalColor = new Color(0.20f, 0.20f, 0.20f, 1f);
			colors.highlightedColor = new Color(0.30f, 0.30f, 0.30f, 1f);
			colors.pressedColor = new Color(0.11f, 0.11f, 0.11f, 1f);
			colors.selectedColor = new Color(0.25f, 0.25f, 0.25f, 1f);
			colors.disabledColor = new Color(0.13f, 0.13f, 0.13f, 0.65f);
			button.colors = colors;
		}

		foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
		{
			string objectName = text.gameObject.name.ToLowerInvariant();
			if (!objectName.Contains("logo"))
			{
				text.color = Color.white;
			}
		}

		foreach (var text in root.GetComponentsInChildren<Text>(true))
		{
			string objectName = text.gameObject.name.ToLowerInvariant();
			if (!objectName.Contains("logo"))
			{
				text.color = Color.white;
			}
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
