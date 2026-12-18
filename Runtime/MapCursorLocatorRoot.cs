using UnityEngine;

public class MapCursorLocatorRoot : MonoBehaviour
{

	[SerializeField]
	private Transform m_MapCursor1;
	[SerializeField]
	private Transform m_MapCursor2;
	[SerializeField]
	private Transform m_MapCursor3;
	[SerializeField]
	private Transform m_MapCursor4;
	[SerializeField]
	private Transform m_LockRoot1;
	[SerializeField]
	private Transform m_LockRoot2;
	[SerializeField]
	private Transform m_LockRoot3;
	[SerializeField]
	private Transform m_LockRoot4;
	[SerializeField]
	private Transform m_LockCursor1;
	[SerializeField]
	private Transform m_LockCursor2;
	[SerializeField]
	private Transform m_LockCursor3;
	[SerializeField]
	private Transform m_LockCursor4;
	private GameObject[] m_MapCursors;
	private MapCursorColor[] m_Colors;
	private Vector3[] m_OrigPos;
	private int m_SizeX;
	private int m_SizeZ;
	private int m_CursorCount;
	private const int MOVE_CURSOR_FRAME = 12;
	private void Awake()
	{
		GetGameObject();
		GetMapCursorColor();
		GetOrigPos();
		m_SizeX = -1;
		m_SizeZ = -1;
	}

	private void OnDestroy()
	{
		m_MapCursors = null;
		m_OrigPos = null;
	}

	private void GetGameObject()
	{
		m_MapCursors = new GameObject[8];
		m_MapCursors[0] = m_MapCursor1.gameObject;
		m_MapCursors[1] = m_MapCursor2.gameObject;
		m_MapCursors[2] = m_MapCursor3.gameObject;
		m_MapCursors[3] = m_MapCursor4.gameObject;
		m_MapCursors[4] = m_LockRoot1.gameObject;
		m_MapCursors[5] = m_LockRoot2.gameObject;
		m_MapCursors[6] = m_LockRoot3.gameObject;
		m_MapCursors[7] = m_LockRoot4.gameObject;
	}

	private void GetMapCursorColor()
	{
		m_Colors = new MapCursorColor[8];
		m_Colors[0] = m_MapCursor1.GetComponent<MapCursorColor>();
		m_Colors[1] = m_MapCursor2.GetComponent<MapCursorColor>();
		m_Colors[2] = m_MapCursor3.GetComponent<MapCursorColor>();
		m_Colors[3] = m_MapCursor4.GetComponent<MapCursorColor>();
		m_Colors[4] = m_LockCursor1.GetComponent<MapCursorColor>();
		m_Colors[5] = m_LockCursor2.GetComponent<MapCursorColor>();
		m_Colors[6] = m_LockCursor3.GetComponent<MapCursorColor>();
		m_Colors[7] = m_LockCursor4.GetComponent<MapCursorColor>();
	}

	private void GetOrigPos()
	{
		m_OrigPos = new Vector3[8];
		m_OrigPos[0] = m_MapCursors[0].transform.localPosition;
		m_OrigPos[1] = m_MapCursors[1].transform.localPosition;
		m_OrigPos[2] = m_MapCursors[2].transform.localPosition;
		m_OrigPos[3] = m_MapCursors[3].transform.localPosition;
		m_OrigPos[4] = m_MapCursors[4].transform.localPosition;
		m_OrigPos[5] = m_MapCursors[5].transform.localPosition;
		m_OrigPos[6] = m_MapCursors[6].transform.localPosition;
		m_OrigPos[7] = m_MapCursors[7].transform.localPosition;
	}

	public void InitMapCursor()
	{
		m_MapCursors[0].transform.localPosition = m_OrigPos[0];
		m_MapCursors[1].transform.localPosition = m_OrigPos[1];
		m_MapCursors[2].transform.localPosition = m_OrigPos[2];
		m_MapCursors[3].transform.localPosition = m_OrigPos[3];
		m_MapCursors[4].transform.localPosition = m_OrigPos[4];
		m_MapCursors[5].transform.localPosition = m_OrigPos[5];
		m_MapCursors[6].transform.localPosition = m_OrigPos[6];
		m_MapCursors[7].transform.localPosition = m_OrigPos[7];
		m_SizeX = -1;
		m_SizeZ = -1;
	}

	public void ScaleCursor(int frame = 12)
	{
		if (m_MapCursors == null || m_OrigPos == null)
		{
			return;
		}

		int x = (int)((App.MapCursor.GetPos().x + 1280f) * 0.2f) - 256;
		int z = (int)((App.MapCursor.GetPos().z + 1280f) * 0.2f) - 256;
		App.Unit targetUnit = App.SingletonClass<App.MapImage>.Instance.GetTargetUnit(x, z);
		int sizeX = 1;
		int sizeZ = 1;
		if (IsScaleCursor())
		{
			if (targetUnit == null || targetUnit.Person == null)
			{
				sizeX = 1;
			}
			else
			{
				sizeX = targetUnit.Person.BmapSize;
			}

			sizeZ = sizeX;
			if (App.Map.GetBreakableRect(x, z, out int x1, out int z1, out int x2, out int z2))
			{
				sizeX = x2 - x1 + 1;
				sizeZ = z2 - z1 + 1;
			}

			if (m_SizeX != sizeX || m_SizeZ != sizeZ)
			{
				m_SizeX = sizeX;
				m_SizeZ = sizeZ;
				m_CursorCount = 0;
			}
		}

		UnityEngine.Vector3 zero = UnityEngine.Vector3.zero;
		UnityEngine.Vector3 zero2 = UnityEngine.Vector3.zero;
		m_CursorCount = UnityEngine.Mathf.Min(m_CursorCount + App.GameTime.VsyncFixedCount, frame);
		float t = 1f;
		if (frame >= 1)
		{
			float total = frame;
			float remain = total - m_CursorCount;
			t = 1f - remain * remain * remain / (total * total * total);
		}

		float offsetX = (sizeX - 1) * 2.5f;
		float offsetZ = (sizeZ - 1) * 2.5f;
		UnityEngine.Vector3 current = m_MapCursors[0].transform.localPosition;
		UnityEngine.Vector3 orig = m_OrigPos[0];
		UnityEngine.Vector3 value = default(UnityEngine.Vector3);
		value.x = current.x + t * (orig.x - offsetX - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (orig.z - offsetZ - current.z);
		m_MapCursors[0].transform.localPosition = value;
		current = m_MapCursors[1].transform.localPosition;
		orig = m_OrigPos[1];
		value.x = current.x + t * (orig.x - offsetX - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (offsetZ + orig.z - current.z);
		m_MapCursors[1].transform.localPosition = value;
		current = m_MapCursors[2].transform.localPosition;
		orig = m_OrigPos[2];
		value.x = current.x + t * (offsetX + orig.x - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (offsetZ + orig.z - current.z);
		m_MapCursors[2].transform.localPosition = value;
		current = m_MapCursors[3].transform.localPosition;
		orig = m_OrigPos[3];
		value.x = current.x + t * (offsetX + orig.x - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (orig.z - offsetZ - current.z);
		m_MapCursors[3].transform.localPosition = value;
		current = m_MapCursors[4].transform.localPosition;
		orig = m_OrigPos[4];
		value.x = current.x + t * (orig.x + 0f - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (orig.z - offsetZ - current.z);
		m_MapCursors[4].transform.localPosition = value;
		current = m_MapCursors[5].transform.localPosition;
		orig = m_OrigPos[5];
		value.x = current.x + t * (orig.x - offsetX - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (orig.z + 0f - current.z);
		m_MapCursors[5].transform.localPosition = value;
		current = m_MapCursors[6].transform.localPosition;
		orig = m_OrigPos[6];
		value.x = current.x + t * (orig.x + 0f - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (offsetZ + orig.z - current.z);
		m_MapCursors[6].transform.localPosition = value;
		current = m_MapCursors[7].transform.localPosition;
		orig = m_OrigPos[7];
		value.x = current.x + t * (offsetX + orig.x - current.x);
		value.y = current.y + t * (orig.y + 0f - current.y);
		value.z = current.z + t * (orig.z + 0f - current.z);
		m_MapCursors[7].transform.localPosition = value;
	}

	private bool IsScaleCursor()
	{
		bool flag = true;
		if (App.MapCursor.GetMapCursorMoveType() != App.GameConfig.MapCursorMoveTyep.Unit && App.SingletonProcInst<App.MapSequenceTargetSelect>.Instance == null)
		{
			flag = false;
		}

		if (!App.MapCursor.IsLockMoveType)
		{
			return flag;
		}

		return flag & (App.MapCursor.GetMapCursorMoveType() != App.GameConfig.MapCursorMoveTyep.Cell);
	}

	public MapCursorLocatorRoot()
	{
	}
}
