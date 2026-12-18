using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class UnitActors : SingletonMonoBehaviour<UnitActors>
	{
		private List<UnitActor> m_Actors;
		private List<MapInfoRoot> m_ChangeEnableInfoList;
		private List<MapInfoRoot> m_ChangeDisableInfoList;
		private Vector4[] m_UnitPositionScales;
		private const int CanvasVisibilityChangeCountParFrame = 1;
		private void Update()
		{
			foreach (UnitActor actor in m_Actors)
			{
				actor.PreTick();
			}
		}

		private void LateUpdate()
		{
			float modeThreshold = ViewMode.ModeThreshold;
			float modeThresholdMax = ViewMode.ModeThreshold;
			if (ViewMode.GetMode() != ViewMode.Mode.Gmap)
			{
				float start = modeThreshold * 0.4f;
				float transition = ViewMode.GetTransition();
				if (start <= transition)
				{
					if (modeThresholdMax * 0.8f < transition)
					{
						return;
					}

					if (1f - (transition - start) / (modeThresholdMax * 0.8f - start) == 0f)
					{
						return;
					}
				}
			}

			if (BackgroundManager.IsCaptured())
			{
				return;
			}

			Camera camera = MapUI.GetCamera();
			m_ChangeEnableInfoList.Clear();
			m_ChangeDisableInfoList.Clear();
			if (camera != null)
			{
				int pixelWidth = camera.pixelWidth;
				int pixelHeight = camera.pixelHeight;
				foreach (UnitActor actor in m_Actors)
				{
					actor.PostTick();
					Unit unit = actor.Unit;
					if (unit != null)
					{
						unit.TickActor();
						MapInfoRoot info = unit.Info;
						if (info != null && info.isActiveAndEnabled)
						{
							int index = unit.Index;
							if (index != 0 && index <= m_UnitPositionScales.Length)
							{
								Vector3 actorPosition = actor.Position;
								float x = actorPosition.x;
								float y = actorPosition.y;
								float z = actorPosition.z;
								int size = unit.BmapSize;
								if (size > 1)
								{
									float offset = (float)(size - 1) * 2.5f;
									x += offset;
									z += offset;
									y = (SingletonClass<MapHeight>.Instance == null) ? 0f : SingletonClass<MapHeight>.Instance.Get(new Vector3(x, y, z), MapHeight.Layers.Over);
								}

								Vector3 screenPoint = camera.WorldToScreenPoint(new Vector3(x, y, z));
								int width = camera.pixelWidth;
								int height = camera.pixelHeight;
								float distance = Vector3.Distance(unit.Actor.Position, MapCamera.GetCamera().transform.position);
								float scale = SingletonMonoBehaviour<MapUI>.Instance.ScaleCurve.Evaluate(distance);
								Vector3 v = new Vector3(screenPoint.x - (float)pixelWidth * 0.5f, screenPoint.y - (float)pixelHeight * 0.5f, screenPoint.z);
								m_UnitPositionScales[index - 1] = v;
								m_UnitPositionScales[index - 1].x = 1920f / (float)width * m_UnitPositionScales[index - 1].x;
								m_UnitPositionScales[index - 1].y = 1080f / (float)height * m_UnitPositionScales[index - 1].y;
								m_UnitPositionScales[index - 1].w = scale;
								info.SetUnitScreenPosLocalScale(new Vector3(screenPoint.x, screenPoint.y, scale));
								info.SetScreenHalfSize(new Vector2((float)pixelWidth * 0.5f, (float)pixelHeight * 0.5f));
							}

							info.Tick(unit);
						}

						if (info.IsNextCanvasVisibilityEnable())
						{
							m_ChangeEnableInfoList.Add(info);
						}
						else if (info.IsNextCanvasVisibilityDisable())
						{
							m_ChangeDisableInfoList.Add(info);
						}
					}
				}

				bool changed = false;
				foreach (MapInfoRoot info in m_ChangeEnableInfoList)
				{
					if (changed)
					{
						break;
					}

					info.CanvasVisibilityChange();
					changed = true;
				}

				foreach (MapInfoRoot info in m_ChangeDisableInfoList)
				{
					if (changed)
					{
						break;
					}

					info.CanvasVisibilityChange();
					changed = true;
				}

				Shader.SetGlobalVectorArray("_UnitPositionScales", m_UnitPositionScales);
			}
		}

		public void DeleteActorImpl(Unit unit)
		{
			if (unit == null)
			{
				return;
			}

			if (unit.Actor)
			{
				m_Actors.Remove(unit.Actor);
				Object.Destroy(unit.Actor.gameObject);
			}

			unit.Actor = null;
			unit.Info = null;
		}

		public static void DeleteActor(Unit unit)
		{
			SingletonMonoBehaviour<UnitActors>.Instance?.DeleteActorImpl(unit);
		}

		public UnitActors()
		{
			m_Actors = new List<UnitActor>();
			m_ChangeEnableInfoList = new List<MapInfoRoot>();
			m_ChangeDisableInfoList = new List<MapInfoRoot>();
			m_UnitPositionScales = new Vector4[256];
		}
	}
}
