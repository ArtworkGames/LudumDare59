using System.Collections.Generic;
using UnityEngine;

public class Channel : MonoBehaviour
{
	[SerializeField] private Transform _fromPoint;
	[SerializeField] private Transform _toPoint;
	[Space]
	[SerializeField] private Channel _nextChannel;
	[Space]
	[SerializeField] private SpriteRenderer _line;
	[SerializeField] private GameObject _sourceSoul;
	[Space]
	[SerializeField] private float _widthDelta = 0f;

	public bool IsEnubled => _isEnabled;
	private bool _isEnabled = true;

	public int SoulsCount => _souls.Count;
	private List<GameObject> _souls = new List<GameObject>();

	private void Awake()
	{
		_sourceSoul.SetActive(false);
	}

	public void SetFromPoint(Transform point)
	{
		_fromPoint = point;
		if (_fromPoint == null)
		{
			RemoveSouls();
		}
	}

	public void SetToPoint(Transform point)
	{
		_toPoint = point;
		if (_toPoint == null)
		{
			RemoveSouls();
		}
	}

	public void SetEnabled(bool enabled)
	{
		if (_isEnabled == enabled) return;
		_isEnabled = enabled;

		if (!_isEnabled)
		{
			RemoveSouls();
		}
	}

	private void RemoveSouls()
	{
		for (int i = 0; i < _souls.Count; i++)
		{
			Destroy(_souls[i]);
		}
		_souls.Clear();
	}

	private void Update()
	{
		if (_fromPoint != null && _toPoint != null)
		{
			transform.position = _fromPoint.position;

			_line.enabled = _isEnabled;

			float distance = Vector3.Distance(_fromPoint.position, _toPoint.position);
			_line.size = new Vector2(Mathf.Max(0f, distance + _widthDelta), _line.size.y);

			float angle = Mathf.Atan2(_toPoint.position.y - _fromPoint.position.y, _toPoint.position.x - _fromPoint.position.x);
			transform.eulerAngles = new Vector3(0f, 0f, angle * Mathf.Rad2Deg);

			List<GameObject> soulsToRemove = new List<GameObject>();
			for (int i = 0; i < _souls.Count; i++)
			{
				Vector3 pos = _souls[i].transform.localPosition;
				pos.x += Time.deltaTime * 10f;
				if (pos.x >= distance)
				{
					soulsToRemove.Add(_souls[i]);
				}
				else
				{
					_souls[i].transform.localPosition = pos;
				}
			}
			for (int i = 0; i < soulsToRemove.Count; i++)
			{
				_souls.Remove(soulsToRemove[i]);
				Destroy(soulsToRemove[i]);

				if (_nextChannel != null)
				{
					_nextChannel.AddSoul();
				}
				else
				{
					Game.AddSoul();
				}
			}
		}
		else
		{
			_line.enabled = false;
		}
	}

	public void AddSoul()
	{
		GameObject soulObject = Instantiate(_sourceSoul, _sourceSoul.transform.parent, false);
		soulObject.transform.localPosition = Vector3.zero;
		soulObject.SetActive(true);
		_souls.Add(soulObject);
	}
}
