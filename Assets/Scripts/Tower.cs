using UnityEngine;

public class Tower : MonoBehaviour
{
	[SerializeField] private Transform _fill;
	[SerializeField] private Transform _fillCap;
	[Space]
	[SerializeField] private float _fillMinScale;
	[SerializeField] private float _fillMaxScale;
	[SerializeField] private float _fillCapMinY;
	[SerializeField] private float _fillCapMaxY;

	private void Start()
	{
		SetProgress(0f);
	}

	public void SetProgress(float progress)
	{
		_fill.gameObject.SetActive(progress > 0f);
		_fillCap.gameObject.SetActive(progress > 0f);

		float scale = Mathf.Lerp(_fillMinScale, _fillMaxScale, progress);
		_fill.localScale = new Vector3(_fill.localScale.x, scale, _fill.localScale.z);

		float y = Mathf.Lerp(_fillCapMinY, _fillCapMaxY, progress);
		_fillCap.localPosition = new Vector3(_fillCap.localPosition.x, y, _fillCap.localPosition.z);
	}
}
