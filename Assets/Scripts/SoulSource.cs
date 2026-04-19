using UnityEngine;

public class SoulSource : MonoBehaviour
{
	[SerializeField] private int _soulsCapacity = 10;
	[Space]
	[SerializeField] private GameObject _target;
	[SerializeField] private Transform _channelPoint;

	public Transform ChannelPoint => _channelPoint;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	public int SoulsCount => _soulsCount;
	private int _soulsCount;

	private void Start()
	{
		_soulsCount = _soulsCapacity;
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
	}

	public void RemoveSoul()
	{
		_soulsCount--;
		if (_soulsCount == 0)
		{
			_target.SetActive(false);
		}
	}
}
