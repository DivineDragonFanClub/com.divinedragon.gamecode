using System.Runtime.CompilerServices;

namespace App
{
	public class BattleParam
	{
		protected enum Kinds
		{
			Value,
			Ratio,
			Num
		}

		public static float INVALID = -123456789f;
		private static float[] Mins = new float[2]
		{
			0f,
			0f
		};
		private static float[] Maxs = new float[2]
		{
			999f,
			100f
		};
		private static float[] Clamps = new float[2]
		{
			1f,
			0f
		};
		public float Add;
		public float Scale;
		public float Value;
		protected virtual Kinds Kind
		{
			get
			{
				return Kinds.Value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public float GetResult(BattleInfoSide side)
		{
			float value = Value;
			if (value == INVALID)
			{
				value = Calculate(side);
			}

			int kind = (int)Kind;
			return UnityEngine.Mathf.Clamp((value + Add) * Scale, Mins[kind], Maxs[kind]);
		}

		public virtual float Calculate(BattleInfoSide side)
		{
			return Value;
		}

		public BattleParam()
		{
			Add = 0f;
			Scale = 1f;
			Value = INVALID;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			Add = 0f;
			Scale = 1f;
			Value = INVALID;
		}
	}
}
