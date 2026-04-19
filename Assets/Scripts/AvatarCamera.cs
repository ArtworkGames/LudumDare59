using DG.Tweening;
using UnityEngine;

public class AvatarCamera : MonoBehaviour
{
	public enum Mode
	{
		Off,
		On
	}

	[SerializeField] private Camera _camera;

	private Mode _mode = Mode.Off;

	private Tween rectTween;

	private void Start()
	{
		_camera.rect = new Rect(1f, 0f, 0f, 1f);
	}

	private void OnDestroy()
	{
		rectTween?.Kill();
	}

	public void SetToAvatarPosition()
	{
		Vector3 pos = new Vector3(
					Game.Avatar.transform.position.x,
					Game.Avatar.transform.position.y,
					transform.position.z); 
		transform.position = pos;
	}

	public void SetMode(Mode mode)
	{
		if (_mode == mode) return;
		_mode = mode;
		UpdateMode();
	}

	private void UpdateMode()
	{
		if (_mode == Mode.Off)
		{
			ChangeRect(new Rect(0.99f, 0f, 0.01f, 1f));
		}
		else
		{
			_camera.enabled = true;
			ChangeRect(new Rect(0.5f, 0f, 0.5f, 1f));
		}
	}

	private void ChangeRect(Rect rect)
	{
		rectTween?.Kill();
		rectTween = _camera.DORect(rect, 0.5f)
			.SetEase(Ease.Linear)
			.OnComplete(() =>
			{
				if (_mode == Mode.Off)
				{
					_camera.enabled = false;
				}
			});
	}

	private void Update()
	{
		if (Game.Avatar == null) return;

        Vector3 destPos = new Vector3(
			Game.Avatar.transform.position.x,
			Game.Avatar.transform.position.y,
			transform.position.z);

		transform.position = Vector3.Lerp(transform.position, destPos, Time.deltaTime * 5f);
	}
}
