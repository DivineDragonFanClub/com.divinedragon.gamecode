using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class MapSituation : SingletonClass<MapSituation>
	{

		public Force.Type CurrentForceType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
{return default;}
			set
{}		}

		public Force.Type GetGroup(Force.Type forceType)
{return default;}
		public bool IsAllide(Force.Type force1, Force.Type force2)
{return default;}
		public bool IsResurrect()
{return default;}	}
}
