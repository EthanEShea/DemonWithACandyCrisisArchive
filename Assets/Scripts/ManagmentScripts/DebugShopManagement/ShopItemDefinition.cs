using UnityEngine;

[CreateAssetMenu(
	fileName = "NewDebugItem",
	menuName = "Debug Item Definition"
)]
public class ShopItemDefinition : ScriptableObject
{
	public string idOfItem, nameOfItem;
	public int costOfItem;
}