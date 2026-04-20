using UnityEngine;

public class SavePoint : MonoBehaviour
{
	[SerializeField] private GameObject _cap;
	[SerializeField] private GameObject _popup;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	public bool IsOpened => _isOpened;
	private bool _isOpened;

	private void Start()
	{
		_cap.SetActive(true);
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
	}

	public void Open()
	{
		_isOpened = true;
		_cap.SetActive(false);
	}

	public void Close()
	{
		_isOpened = false;
		_cap.SetActive(true);
	}

	public void ShowPopup()
	{
		_popup.SetActive(true);
	}

	public void HidePopup()
	{
		_popup.SetActive(false);
	}
}
