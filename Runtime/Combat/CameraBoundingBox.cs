using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	internal class CameraBoundingBox
	{
		private Vector3 m_CameraDirection;
		private Matrix4x4 m_MatrixWorldToCamera;
		private Matrix4x4 m_MatrixCameraToWorld;
		private Bounds m_Box;
		private List<(Vector3, float)> m_Objects;
		private readonly float m_ScreenSpaceReprojectionRatio;
		private bool m_IsFinalized;
		public CameraBoundingBox(Vector3 followPos, Vector3 lookAtPos, float screenSpaceReprojectionRatio)
		{
			Matrix4x4 translate = Matrix4x4.Translate(followPos);
			Vector3 direction = lookAtPos - followPos;
			Matrix4x4 rotate = Matrix4x4.Rotate(Quaternion.LookRotation(direction));
			m_MatrixCameraToWorld = translate * rotate;
			m_MatrixWorldToCamera = m_MatrixCameraToWorld.inverse;
			m_Box = new Bounds(new Vector3(0f, 0f, 1000f), Vector3.zero);
			m_Objects = new List<(Vector3, float)>();
			m_ScreenSpaceReprojectionRatio = screenSpaceReprojectionRatio;
			m_IsFinalized = false;
		}

		public void Append(Vector3 pos, float size)
		{
			if (!(pos == Vector3.zero))
			{
				m_Objects.Add((pos, size));
			}
		}

		public void CreateBox()
		{
			float nearest = float.MaxValue;
			foreach (var obj in m_Objects)
			{
				Vector3 local = m_MatrixWorldToCamera.MultiplyPoint3x4(obj.Item1);
				nearest = Mathf.Min(nearest, local.z);
			}

			foreach (var obj in m_Objects)
			{
				Vector3 local = m_MatrixWorldToCamera.MultiplyPoint3x4(obj.Item1);
				float scale = Mathf.Lerp(1f, nearest / local.z, m_ScreenSpaceReprojectionRatio);
				float x = local.x * scale;
				float y = local.y * scale;
				float extent = obj.Item2 * scale;
				m_Box.Encapsulate(new Vector3(x + extent, y + extent, nearest + 0f));
				m_Box.Encapsulate(new Vector3(x - extent, y - extent, nearest));
			}

			m_IsFinalized = true;
		}

		public Vector3 GetBoxCenter()
		{
			Vector3 center = m_Box.center;
			Vector3 min = m_Box.min;
			min.x = center.x;
			min.y = center.y;
			return m_MatrixCameraToWorld.MultiplyPoint3x4(min);
		}

		public float GetNearestDistance(float fov)
		{
			Vector3 sizeX = m_Box.size;
			Vector3 sizeY = m_Box.size;
			float halfFov = fov * 0.017453292f * 0.5f;
			float tanH = Mathf.Tan(halfFov);
			tanH = Mathf.Atan(tanH * 1.7777778f);
			tanH = Mathf.Tan((tanH + tanH) * 0.5f);
			float tanV = Mathf.Tan(halfFov);
			m_MatrixCameraToWorld.MultiplyPoint3x4(new Vector3(m_Box.min.x, m_Box.min.y, 2f));
			m_MatrixCameraToWorld.MultiplyPoint3x4(new Vector3(m_Box.min.x, m_Box.max.y, 2f));
			m_MatrixCameraToWorld.MultiplyPoint3x4(new Vector3(m_Box.max.x, m_Box.min.y, 2f));
			m_MatrixCameraToWorld.MultiplyPoint3x4(new Vector3(m_Box.max.x, m_Box.max.y, 2f));
			return Mathf.Max(sizeX.x * 0.5f / tanH, sizeY.y * 0.5f / tanV);
		}

		public Vector3 PosInCamera(Vector3 pos)
		{
			return m_MatrixWorldToCamera.MultiplyPoint3x4(pos);
		}
	}
}
