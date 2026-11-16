using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemData : MonoBehaviour
{
	public string idOfItem, nameOfItem;
	public int costOfItem;

	public bool isPurchased;
	public bool isEnabled;

	public GameObject button;
	public Button buttonAsset;
	public TextMeshProUGUI buttonText, nameText;

	public ShopItemDefinition itemData;

	private void Awake()
	{
		//SetItemData();
		//SetText();

		//buttonAsset.onClick.AddListener(() =>
		//	DebugStore.debugStore.PurchaseSomething(this)
		//);
	}

	public void SetItemData()
	{
		idOfItem = itemData.idOfItem;
		costOfItem = itemData.costOfItem;

	}
	public void Initialize(ShopItemDefinition newItemData)
	{
		itemData = newItemData;

		idOfItem = itemData.idOfItem;
		costOfItem = itemData.costOfItem;
		nameOfItem = itemData.nameOfItem;
		nameText.text = nameOfItem;
		SetText();

		buttonAsset.onClick.RemoveAllListeners();

		buttonAsset.onClick.AddListener(() =>
		{
			DebugStore.debugStore.PurchaseSomething(this);
		});
	}

	public void SetText()
	{
		if (!isPurchased)
		{
			buttonText.text = costOfItem.ToString();
		}
	}

	public void HasBeenPurchased()
	{
		isPurchased = true;
	}

	public void ChangeButtonColor(Color colorToChangeTo)
	{
		buttonAsset.image.color = colorToChangeTo;
	}

	public ShopItemDataLowLevel GetSaveData()
	{
		return new ShopItemDataLowLevel
		{
			idOfItem = idOfItem,
			isPurchased = isPurchased,
			isEnabled = isEnabled
		};
	}

	public ShopItemDataLowLevel GetNewData()
	{
		return new ShopItemDataLowLevel
		{
			idOfItem = idOfItem,
			isPurchased = false,
			isEnabled = false
		};
	}
}