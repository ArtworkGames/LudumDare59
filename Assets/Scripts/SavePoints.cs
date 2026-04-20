using System.Collections.Generic;
using UnityEngine;

public class SavePoints : MonoBehaviour
{
	[SerializeField] private List<SavePoint> _points;

	public void CheckSavePoints()
	{
		SavePoint lastPoint = null;
		for (int i = 0; i < _points.Count; i++)
		{
			if (_points[i].IsOpened)
			{
				lastPoint = _points[i];
			}
		}

		for (int i = 0; i < _points.Count; i++)
		{
			if (_points[i].MapPos == Game.Avatar.MapPos)
			{
				if (!_points[i].IsOpened)
				{
					_points[i].Open();
				}
				if (lastPoint != null && _points.IndexOf(lastPoint) > _points.IndexOf(_points[i]))
				{
					Game.Avatar.WarpTo(lastPoint.MapPos);
					Game.AvatarCamera.SetToAvatarPosition();
					Game.Player.UpdateCamera();
				}
				break;
			}
			if (_points[i] != lastPoint)
			{
				_points[i].HidePopup();
			}
		}

		CheckPopup();
	}

	private void CheckPopup()
	{
		SavePoint lastPoint = null;
		for (int i = 0; i < _points.Count; i++)
		{
			if (_points[i].IsOpened)
			{
				lastPoint = _points[i];
			}
		}

		if (lastPoint != null)
		{
			lastPoint.ShowPopup();
		}
		for (int i = 0; i < _points.Count; i++)
		{
			if (_points[i] != lastPoint)
			{
				_points[i].HidePopup();
			}
		}
	}
}
