using UnityEngine;

public class Grave : MonoBehaviour
{
	[SerializeField] private GameObject _target;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	public Vector2Int TargetPos => _targetPos;
	private Vector2Int _targetPos = Vector2Int.zero;

	public bool IsActive => _isActive;
	private bool _isActive;

	private void Start()
	{
		_target.SetActive(false);
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
		_targetPos = new Vector2Int(Mathf.RoundToInt(_target.transform.position.x), Mathf.RoundToInt(_target.transform.position.y));
	}

	public void Activate()
	{
		_isActive = true;
		_target.SetActive(true);
	}

	public void Deactivate()
	{
		_isActive = false;
		_target.SetActive(false);
	}
}
