using UnityEngine;

public class VCCollideableObject : MonoBehaviour
{
	protected Camera _colliderCamera;

	protected Collider _collider;

	private Vector3 _tempVec;

	protected void InitCollider(GameObject colliderGo)
	{
		_collider = colliderGo.GetComponent<Collider>();
		_colliderCamera = VCUtils.GetCamera(colliderGo);
	}

	public bool AABBContains(Vector2 pos)
	{
		if (_collider == null)
		{
			return false;
		}
		_tempVec = _colliderCamera.WorldToScreenPoint(_collider.bounds.min);
		if (pos.x < _tempVec.x || pos.y < _tempVec.y)
		{
			return false;
		}
		_tempVec = _colliderCamera.WorldToScreenPoint(_collider.bounds.max);
		if (pos.x > _tempVec.x || pos.y > _tempVec.y)
		{
			return false;
		}
		return true;
	}
}
