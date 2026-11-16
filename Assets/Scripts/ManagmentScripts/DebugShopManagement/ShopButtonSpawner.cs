using System.Collections.Generic;
using UnityEngine;

public class ShopButtonSpawner : MonoBehaviour
{
	[Header("References")]
	public GameObject buttonPrefab;
	public Transform buttonParent;
	public DebugStore debugStore;

	[Header("Shop Items")]
	public List<ShopItemDefinition> shopItems;

	private void Start()
	{
		CreateButtons();
	}

	public void CreateButtons()
	{
		debugStore.buttonObjects.Clear();

		foreach (ShopItemDefinition shopItem in shopItems)
		{
			GameObject newButton = Instantiate(
				buttonPrefab,
				buttonParent
			);

			ShopItemData shopItemData =
				newButton.GetComponent<ShopItemData>();

			if (shopItemData == null)
			{
				Debug.LogError(
					"Button prefab is missing ShopItemData!"
				);

				continue;
			}

			shopItemData.Initialize(shopItem);

			debugStore.buttonObjects.Add(newButton);
		}
	}
}