using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSFXOnHover : MonoBehaviour,
	IPointerEnterHandler,
	IPointerExitHandler,
	IPointerDownHandler,
	IPointerUpHandler,
	ISelectHandler,
	IDeselectHandler,
	IMoveHandler
{
	private static float lastPlayTime;
	private static float minDelayBetweenPlays = 0.05f;

	[Header("Audio")]
	public AudioManager audioManager;

	[Header("Arrows")]
	public RectTransform leftArrow;
	public RectTransform rightArrow;

	public float arrowBounceDistance = 8f;
	public float arrowBounceSpeed = 5f;

	[Header("Glow")]
	public GameObject glow;

	[Header("Scale")]
	public float normalScale = 1f;
	public float selectedScale = 1.03f;
	public float pressedScale = 0.97f;
	public float scaleSpeed = 12f;

	private Vector2 leftArrowStart;
	private Vector2 rightArrowStart;

	public bool isHovered;
	public bool isSelected;
	public bool isPressed;

	public Vector3 targetScale;

	private void Awake()
	{
		audioManager = GameObject
			.FindGameObjectWithTag("AudioManager")
			.GetComponent<AudioManager>();

		if(leftArrow == null ||leftArrow.gameObject.activeSelf == false)
		{
			leftArrow = null;
		}

		if (rightArrow == null || rightArrow.gameObject.activeSelf == false)
		{
			rightArrow = null;
		}
		if (leftArrow != null)
			leftArrowStart = leftArrow.anchoredPosition;

		if (rightArrow != null)
			rightArrowStart = rightArrow.anchoredPosition;

		targetScale = Vector3.one * normalScale;

		UpdateVisualState();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.L))
		{
			ResetButtonVisual();
		}

		// Smooth squash/stretch
		transform.localScale = Vector3.Lerp(
			transform.localScale,
			targetScale,
			Time.unscaledDeltaTime * scaleSpeed
		);

		// Bounce arrows while selected/hovered
		if (IsFocused() && !isPressed)
		{
			float bounce =
				(Mathf.Sin(Time.unscaledTime * arrowBounceSpeed) + 1f)
				* 0.5f
				* arrowBounceDistance;

			if (leftArrow != null)
			{
				leftArrow.anchoredPosition =
					leftArrowStart + Vector2.left * bounce;
			}

			if (rightArrow != null)
			{
				rightArrow.anchoredPosition =
					rightArrowStart + Vector2.right * bounce;
			}
		}
	}

	private bool IsFocused()
	{
		return isHovered || isSelected;
	}

	public void ResetButtonVisual()
	{
		print($"reset {name}");
		transform.localScale = Vector3.one * normalScale;
		ResetArrows();
		isPressed = false;
		isHovered = false;
		isSelected = false;
		targetScale = Vector3.one * normalScale;
		if (leftArrow != null)
			leftArrow.gameObject.SetActive(false);
		if (glow != null)
			glow.SetActive(false);
		if (rightArrow != null)
			rightArrow.gameObject.SetActive(false);

		EventSystem.current.SetSelectedGameObject(null);
	}

	private void UpdateVisualState()
	{
		bool focused = IsFocused();

		if (glow != null)
			glow.SetActive(focused);

		if (leftArrow != null)
			leftArrow.gameObject.SetActive(focused);

		if (rightArrow != null)
			rightArrow.gameObject.SetActive(focused);

		if (isPressed)
		{
			targetScale = Vector3.one * pressedScale;
		}
		else if (focused)
		{
			targetScale = Vector3.one * selectedScale;
		}
		else
		{
			targetScale = Vector3.one * normalScale;

			ResetArrows();
		}
	}

	private void ResetArrows()
	{
		if (leftArrow != null)
			leftArrow.anchoredPosition = leftArrowStart;

		if (rightArrow != null)
			rightArrow.anchoredPosition = rightArrowStart;
	}

	private void PlayHoverSound()
	{
		if (Time.unscaledTime - lastPlayTime > minDelayBetweenPlays)
		{
			audioManager.PlaySoundInstantiate(
				audioManager.buttonHoverSFX,
				true
			);

			lastPlayTime = Time.unscaledTime;
		}
	}

	// MOUSE HOVER
	public void OnPointerEnter(PointerEventData eventData)
	{
		isHovered = true;

		PlayHoverSound();
		UpdateVisualState();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isHovered = false;

		UpdateVisualState();
	}

	// MOUSE CLICK
	public void OnPointerDown(PointerEventData eventData)
	{
		isPressed = true;

		UpdateVisualState();
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		isPressed = false;

		UpdateVisualState();
	}

	// KEYBOARD / CONTROLLER SELECTION
	public void OnSelect(BaseEventData eventData)
	{
		isSelected = true;
		//print("select On");
		PlayHoverSound();
		UpdateVisualState();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		isSelected = false;
		//print("select Off");
		UpdateVisualState();
	}

	// CONTROLLER / KEYBOARD NAVIGATION SOUND
	public void OnMove(AxisEventData eventData)
	{
		PlayHoverSound();
	}
}