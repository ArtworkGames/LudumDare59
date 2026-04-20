using DG.Tweening;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	public enum Mode
	{
		Full,
		Half
	}

	[SerializeField] private Camera _camera;
	[SerializeField] private RectTransform _separationLine;

	private Mode _mode = Mode.Full;

	private Tween rectTween;
	private Tween lineTween;

	private float lineSidePos = 1920f;

	private void Start()
	{
		_camera.rect = new Rect(0f, 0f, 1f, 1f);
		_separationLine.gameObject.SetActive(false);
		_separationLine.anchoredPosition = new Vector2(lineSidePos, _separationLine.anchoredPosition.y);
	}

	private void OnDestroy()
	{
		rectTween?.Kill();
	}

	public void SetMode(Mode mode)
	{
		if (_mode == mode) return;
		_mode = mode;
		UpdateMode();
	}

	private void UpdateMode()
	{
		if (_mode == Mode.Full)
		{
			ChangeRect(new Rect(0f, 0f, 1f, 1f), lineSidePos);

			Game.AvatarCamera.SetMode(AvatarCamera.Mode.Off);
		}
		else
		{
			ChangeRect(new Rect(0f, 0f, 0.5f, 1f), 0f);
			_separationLine.gameObject.SetActive(true);

			Game.AvatarCamera.SetMode(AvatarCamera.Mode.On);
		}
	}

	private void ChangeRect(Rect rect, float linePos)
	{
		rectTween?.Kill();
		rectTween = _camera.DORect(rect, 0.5f)
			.SetEase(Ease.Linear);

		lineTween?.Kill();
		lineTween = _separationLine.DOAnchorPosX(linePos, 0.5f)
			.SetEase(Ease.Linear)
			.OnComplete(() =>
			{
				if (_mode == Mode.Full)
				{
					_separationLine.gameObject.SetActive(false);
				}
			});
	}

	private void Update()
	{
		Vector3 destPos = new Vector3(
			Game.Player.transform.position.x,
			Game.Player.transform.position.y,
			transform.position.z);

		transform.position = Vector3.Lerp(transform.position, destPos, Time.deltaTime * 5f);
	}
}
