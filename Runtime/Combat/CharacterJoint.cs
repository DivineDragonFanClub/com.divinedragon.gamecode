using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterJoint : MonoBehaviour
	{
		private Character _cp;
		public bool IsLateUpdate { get; private set; }

		private bool usePositionCache;
		public Vector3 c_trans_position { get; private set; }
		public Vector3 c_trans_ride_position { get; private set; }
		public Vector3 c_hip_jnt_position { get; private set; }
		public Vector3 c_head_loc_position { get; private set; }
		public Vector3 c_ride_loc_position { get; private set; }
		public Vector3 c_spine2_jnt_position { get; private set; }
		public Vector3 l_wpn1_loc_position { get; private set; }
		public Vector3 r_wpn1_loc_position { get; private set; }
		public Vector3 hand01_jnt_position { get; private set; }
		public Vector3 l_leg_loc_position { get; private set; }
		public Vector3 r_leg_loc_position { get; private set; }
		public Vector3 l_limbF_loc_position { get; private set; }
		public Vector3 l_limbR_loc_position { get; private set; }
		public Vector3 r_limbF_loc_position { get; private set; }
		public Vector3 r_limbR_loc_position { get; private set; }
		public Vector3 camLookAt_loc_position { get; private set; }
		public Vector3 camFollow_loc_position { get; private set; }
		public Vector3 lookAt_loc_position { get; private set; }

		private Transform _c_trans;
		private bool cached_c_trans;
		private Transform _c_trans_ride;
		private bool cached_c_trans_ride;
		private Transform _c_hip_jnt;
		private bool cached_c_hip_jnt;
		private Transform _c_head_loc;
		private bool cached_c_head_loc;
		private Transform _c_ride_loc;
		private bool cached_c_ride_loc;
		private Transform _l_wpn1_loc;
		private bool cached_l_wpn1_loc;
		private Transform _r_wpn1_loc;
		private bool cached_r_wpn1_loc;
		private Transform _hand01_jnt;
		private bool cached_hand01_jnt;
		private Transform _l_leg_loc;
		private bool cached_l_leg_loc;
		private Transform _r_leg_loc;
		private bool cached_r_leg_loc;
		private Transform _l_limbF_loc;
		private bool cached_l_limbF_loc;
		private Transform _l_limbR_loc;
		private bool cached_l_limbR_loc;
		private Transform _r_limbF_loc;
		private bool cached_r_limbF_loc;
		private Transform _r_limbR_loc;
		private bool cached_r_limbR_loc;
		private Transform _camLookAt_loc;
		private bool cached_camLookAt_loc;
		private Transform _camFollow_loc;
		private bool cached_camFollow_loc;
		private Transform _lookAt_loc;
		private bool cached_lookAt_loc;
		private Transform _lookAt_ride_loc;
		private bool cached_lookAt_ride_loc;
		private Transform _c_neck_jnt;
		private bool cached_c_neck_jnt;
		private Transform _c_head_jnt;
		private bool cached_c_head_jnt;
		private Transform _c_spine1_jnt;
		private bool cached_c_spine1_jnt;
		private Transform _c_spine2_jnt;
		private bool cached_c_spine2_jnt;
		private Transform _l_cla_jnt;
		private bool cached_l_cla_jnt;
		private Transform _r_cla_jnt;
		private bool cached_r_cla_jnt;
		private Transform _l_arm1_jnt;
		private bool cached_l_arm1_jnt;
		private Transform _r_arm1_jnt;
		private bool cached_r_arm1_jnt;
		private Transform _l_arm3_jnt;
		private bool cached_l_arm3_jnt;
		private Transform _r_arm3_jnt;
		private bool cached_r_arm3_jnt;
		private Transform _l_leg1_jnt;
		private bool cached_l_leg1_jnt;
		private Transform _r_leg1_jnt;
		private bool cached_r_leg1_jnt;
		private Transform _l_leg3_jnt;
		private bool cached_l_leg3_jnt;
		private Transform _r_leg3_jnt;
		private bool cached_r_leg3_jnt;
		private Transform _l_shldrArmr_jnt;
		private bool cached_l_shldrArmr_jnt;
		private Transform _r_shldrArmr_jnt;
		private bool cached_r_shldrArmr_jnt;
		private Transform _l_arm1vol_jnt;
		private bool cached_l_arm1vol_jnt;
		private Transform _r_arm1vol_jnt;
		private bool cached_r_arm1vol_jnt;
		private Transform _l_arm2vol_jnt;
		private bool cached_l_arm2vol_jnt;
		private Transform _r_arm2vol_jnt;
		private bool cached_r_arm2vol_jnt;
		private Transform _l_leg1vol_jnt;
		private bool cached_l_leg1vol_jnt;
		private Transform _r_leg1vol_jnt;
		private bool cached_r_leg1vol_jnt;
		private Transform _l_leg2vol_jnt;
		private bool cached_l_leg2vol_jnt;
		private Transform _r_leg2vol_jnt;
		private bool cached_r_leg2vol_jnt;
		private Transform _l_bust_jnt;
		private bool cached_l_bust_jnt;
		private Transform _r_bust_jnt;
		private bool cached_r_bust_jnt;
		private Transform _c_spine1vol_jnt;
		private bool cached_c_spine1vol_jnt;
		private Transform _c_spine2vol_jnt;
		private bool cached_c_spine2vol_jnt;
		public Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		public Transform this[string name]
		{
			get
			{
				CharacterJoint current = this;
				while (true)
				{
					if (Kaneko.IsNull(name))
					{
						return null;
					}

					if (name[0] != '>')
					{
						break;
					}

					if (name == ">camera")
					{
						return Camera.main.transform;
					}

					if (current.CP == null)
					{
						return null;
					}

					Character character = current.CP.Enemy;
					if (!character)
					{
						character = current.CP;
					}

					current = character.Joint;
					if (current == null)
					{
						return null;
					}

					name = name.Substring(1);
				}

				Transform found = current.transform.FindInChildren(name);
				if (found == current.c_trans)
				{
					if (current.c_trans_ride)
					{
						return current.c_trans_ride;
					}

					return found;
				}

				return found;
			}
		}

		public bool IsAvailable
		{
			get
			{
				if (usePositionCache)
				{
					return true;
				}

				return CP == null;
			}
		}

		public Transform c_trans
		{
			get
			{
				if (cached_c_trans)
				{
					return _c_trans;
				}

				_c_trans = transform.FindInChildren("c_trans");
				cached_c_trans = usePositionCache;
				return _c_trans;
			}
		}

		public Transform c_trans_ride
		{
			get
			{
				if (cached_c_trans_ride)
				{
					return _c_trans_ride;
				}

				_c_trans_ride = transform.FindInChildren("c_trans_ride");
				cached_c_trans_ride = usePositionCache;
				return _c_trans_ride;
			}
		}

		public Transform c_hip_jnt
		{
			get
			{
				if (cached_c_hip_jnt)
				{
					return _c_hip_jnt;
				}

				_c_hip_jnt = Kaneko.FindInChildren(transform, "c_hip_jnt");
				cached_c_hip_jnt = usePositionCache;
				return _c_hip_jnt;
			}
		}

		public Transform c_head_loc
		{
			get
			{
				if (cached_c_head_loc)
				{
					return _c_head_loc;
				}

				_c_head_loc = Kaneko.FindInChildren(transform, "c_head_loc");
				cached_c_head_loc = usePositionCache;
				return _c_head_loc;
			}
		}

		public Transform c_ride_loc
		{
			get
			{
				if (cached_c_ride_loc)
				{
					return _c_ride_loc;
				}

				_c_ride_loc = Kaneko.FindInChildren(transform, "c_ride_loc");
				cached_c_ride_loc = usePositionCache;
				return _c_ride_loc;
			}
		}

		public Transform l_wpn1_loc
		{
			get
			{
				if (cached_l_wpn1_loc)
				{
					return _l_wpn1_loc;
				}

				_l_wpn1_loc = Kaneko.FindInChildren(transform, "l_wpn1_loc");
				cached_l_wpn1_loc = usePositionCache;
				return _l_wpn1_loc;
			}
		}

		public Transform r_wpn1_loc
		{
			get
			{
				if (cached_r_wpn1_loc)
				{
					return _r_wpn1_loc;
				}

				_r_wpn1_loc = transform.FindInChildren("r_wpn1_loc");
				cached_r_wpn1_loc = usePositionCache;
				return _r_wpn1_loc;
			}
		}

		public Transform hand01_jnt
		{
			get
			{
				if (cached_hand01_jnt)
				{
					return _hand01_jnt;
				}

				_hand01_jnt = transform.FindInChildren("hand01_jnt");
				cached_hand01_jnt = usePositionCache;
				return _hand01_jnt;
			}
		}

		public Transform l_leg_loc
		{
			get
			{
				if (cached_l_leg_loc)
				{
					return _l_leg_loc;
				}

				_l_leg_loc = transform.FindInChildren("l_leg_loc");
				cached_l_leg_loc = usePositionCache;
				return _l_leg_loc;
			}
		}

		public Transform r_leg_loc
		{
			get
			{
				if (cached_r_leg_loc)
				{
					return _r_leg_loc;
				}

				_r_leg_loc = transform.FindInChildren("r_leg_loc");
				cached_r_leg_loc = usePositionCache;
				return _r_leg_loc;
			}
		}

		public Transform l_limbF_loc
		{
			get
			{
				if (cached_l_limbF_loc)
				{
					return _l_limbF_loc;
				}

				_l_limbF_loc = Kaneko.FindInChildren(transform, "l_limbF_loc");
				cached_l_limbF_loc = usePositionCache;
				return _l_limbF_loc;
			}
		}

		public Transform l_limbR_loc
		{
			get
			{
				if (cached_l_limbR_loc)
				{
					return _l_limbR_loc;
				}

				_l_limbR_loc = Kaneko.FindInChildren(transform, "l_limbR_loc");
				cached_l_limbR_loc = usePositionCache;
				return _l_limbR_loc;
			}
		}

		public Transform r_limbF_loc
		{
			get
			{
				if (cached_r_limbF_loc)
				{
					return _r_limbF_loc;
				}

				_r_limbF_loc = transform.FindInChildren("r_limbF_loc");
				cached_r_limbF_loc = usePositionCache;
				return _r_limbF_loc;
			}
		}

		public Transform r_limbR_loc
		{
			get
			{
				if (cached_r_limbR_loc)
				{
					return _r_limbR_loc;
				}

				_r_limbR_loc = transform.FindInChildren("r_limbR_loc");
				cached_r_limbR_loc = usePositionCache;
				return _r_limbR_loc;
			}
		}

		public Transform camLookAt_loc
		{
			get
			{
				if (cached_camLookAt_loc)
				{
					return _camLookAt_loc;
				}

				_camLookAt_loc = transform.FindInChildren("camLookAt_loc");
				cached_camLookAt_loc = usePositionCache;
				return _camLookAt_loc;
			}
		}

		public Transform camFollow_loc
		{
			get
			{
				if (cached_camFollow_loc)
				{
					return _camFollow_loc;
				}

				_camFollow_loc = transform.FindInChildren("camFollow_loc");
				cached_camFollow_loc = usePositionCache;
				return _camFollow_loc;
			}
		}

		public Transform lookAt_loc
		{
			get
			{
				if (cached_lookAt_loc)
				{
					return _lookAt_loc;
				}

				_lookAt_loc = Kaneko.FindInChildren(transform, "lookAt_loc");
				cached_lookAt_loc = usePositionCache;
				return _lookAt_loc;
			}
		}

		public Transform lookAt_ride_loc
		{
			get
			{
				if (cached_lookAt_ride_loc)
				{
					return _lookAt_ride_loc;
				}

				_lookAt_ride_loc = Kaneko.FindInChildren(transform, "lookAt_ride_loc");
				cached_lookAt_ride_loc = usePositionCache;
				return _lookAt_ride_loc;
			}
		}

		public Transform c_neck_jnt
		{
			get
			{
				if (cached_c_neck_jnt)
				{
					return _c_neck_jnt;
				}

				_c_neck_jnt = Kaneko.FindInChildren(transform, "c_neck_jnt");
				cached_c_neck_jnt = usePositionCache;
				return _c_neck_jnt;
			}
		}

		public Transform c_head_jnt
		{
			get
			{
				if (cached_c_head_jnt)
				{
					return _c_head_jnt;
				}

				_c_head_jnt = Kaneko.FindInChildren(transform, "c_head_jnt");
				cached_c_head_jnt = usePositionCache;
				return _c_head_jnt;
			}
		}

		public Transform c_spine1_jnt
		{
			get
			{
				if (cached_c_spine1_jnt)
				{
					return _c_spine1_jnt;
				}

				_c_spine1_jnt = transform.FindInChildren("c_spine1_jnt");
				cached_c_spine1_jnt = usePositionCache;
				return _c_spine1_jnt;
			}
		}

		public Transform c_spine2_jnt
		{
			get
			{
				if (cached_c_spine2_jnt)
				{
					return _c_spine2_jnt;
				}

				_c_spine2_jnt = transform.FindInChildren("c_spine2_jnt");
				cached_c_spine2_jnt = usePositionCache;
				return _c_spine2_jnt;
			}
		}

		public Transform l_cla_jnt
		{
			get
			{
				if (cached_l_cla_jnt)
				{
					return _l_cla_jnt;
				}

				_l_cla_jnt = transform.FindInChildren("l_cla_jnt");
				cached_l_cla_jnt = usePositionCache;
				return _l_cla_jnt;
			}
		}

		public Transform r_cla_jnt
		{
			get
			{
				if (cached_r_cla_jnt)
				{
					return _r_cla_jnt;
				}

				_r_cla_jnt = transform.FindInChildren("r_cla_jnt");
				cached_r_cla_jnt = usePositionCache;
				return _r_cla_jnt;
			}
		}

		public Transform l_arm1_jnt
		{
			get
			{
				if (cached_l_arm1_jnt)
				{
					return _l_arm1_jnt;
				}

				_l_arm1_jnt = transform.FindInChildren("l_arm1_jnt");
				cached_l_arm1_jnt = usePositionCache;
				return _l_arm1_jnt;
			}
		}

		public Transform r_arm1_jnt
		{
			get
			{
				if (cached_r_arm1_jnt)
				{
					return _r_arm1_jnt;
				}

				_r_arm1_jnt = Kaneko.FindInChildren(transform, "r_arm1_jnt");
				cached_r_arm1_jnt = usePositionCache;
				return _r_arm1_jnt;
			}
		}

		public Transform l_arm3_jnt
		{
			get
			{
				if (cached_l_arm3_jnt)
				{
					return _l_arm3_jnt;
				}

				_l_arm3_jnt = transform.FindInChildren("l_arm3_jnt");
				cached_l_arm3_jnt = usePositionCache;
				return _l_arm3_jnt;
			}
		}

		public Transform r_arm3_jnt
		{
			get
			{
				if (cached_r_arm3_jnt)
				{
					return _r_arm3_jnt;
				}

				_r_arm3_jnt = Kaneko.FindInChildren(transform, "r_arm3_jnt");
				cached_r_arm3_jnt = usePositionCache;
				return _r_arm3_jnt;
			}
		}

		public Transform l_leg1_jnt
		{
			get
			{
				if (cached_l_leg1_jnt)
				{
					return _l_leg1_jnt;
				}

				_l_leg1_jnt = transform.FindInChildren("l_leg1_jnt");
				cached_l_leg1_jnt = usePositionCache;
				return _l_leg1_jnt;
			}
		}

		public Transform r_leg1_jnt
		{
			get
			{
				if (cached_r_leg1_jnt)
				{
					return _r_leg1_jnt;
				}

				_r_leg1_jnt = transform.FindInChildren("r_leg1_jnt");
				cached_r_leg1_jnt = usePositionCache;
				return _r_leg1_jnt;
			}
		}

		public Transform l_leg3_jnt
		{
			get
			{
				if (cached_l_leg3_jnt)
				{
					return _l_leg3_jnt;
				}

				_l_leg3_jnt = transform.FindInChildren("l_leg3_jnt");
				cached_l_leg3_jnt = usePositionCache;
				return _l_leg3_jnt;
			}
		}

		public Transform r_leg3_jnt
		{
			get
			{
				if (cached_r_leg3_jnt)
				{
					return _r_leg3_jnt;
				}

				_r_leg3_jnt = transform.FindInChildren("r_leg3_jnt");
				cached_r_leg3_jnt = usePositionCache;
				return _r_leg3_jnt;
			}
		}

		public Transform l_shldrArmr_jnt
		{
			get
			{
				if (cached_l_shldrArmr_jnt)
				{
					return _l_shldrArmr_jnt;
				}

				_l_shldrArmr_jnt = Kaneko.FindInChildren(transform, "l_shldrArmr_jnt");
				cached_l_shldrArmr_jnt = usePositionCache;
				return _l_shldrArmr_jnt;
			}
		}

		public Transform r_shldrArmr_jnt
		{
			get
			{
				if (cached_r_shldrArmr_jnt)
				{
					return _r_shldrArmr_jnt;
				}

				_r_shldrArmr_jnt = transform.FindInChildren("r_shldrArmr_jnt");
				cached_r_shldrArmr_jnt = usePositionCache;
				return _r_shldrArmr_jnt;
			}
		}

		public Transform l_arm1vol_jnt
		{
			get
			{
				if (cached_l_arm1vol_jnt)
				{
					return _l_arm1vol_jnt;
				}

				_l_arm1vol_jnt = transform.FindInChildren("l_arm1vol_jnt");
				cached_l_arm1vol_jnt = usePositionCache;
				return _l_arm1vol_jnt;
			}
		}

		public Transform r_arm1vol_jnt
		{
			get
			{
				if (cached_r_arm1vol_jnt)
				{
					return _r_arm1vol_jnt;
				}

				_r_arm1vol_jnt = Kaneko.FindInChildren(transform, "r_arm1vol_jnt");
				cached_r_arm1vol_jnt = usePositionCache;
				return _r_arm1vol_jnt;
			}
		}

		public Transform l_arm2vol_jnt
		{
			get
			{
				if (cached_l_arm2vol_jnt)
				{
					return _l_arm2vol_jnt;
				}

				_l_arm2vol_jnt = transform.FindInChildren("l_arm2vol_jnt");
				cached_l_arm2vol_jnt = usePositionCache;
				return _l_arm2vol_jnt;
			}
		}

		public Transform r_arm2vol_jnt
		{
			get
			{
				if (cached_r_arm2vol_jnt)
				{
					return _r_arm2vol_jnt;
				}

				_r_arm2vol_jnt = Kaneko.FindInChildren(transform, "r_arm2vol_jnt");
				cached_r_arm2vol_jnt = usePositionCache;
				return _r_arm2vol_jnt;
			}
		}

		public Transform l_leg1vol_jnt
		{
			get
			{
				if (cached_l_leg1vol_jnt)
				{
					return _l_leg1vol_jnt;
				}

				_l_leg1vol_jnt = transform.FindInChildren("l_leg1vol_jnt");
				cached_l_leg1vol_jnt = usePositionCache;
				return _l_leg1vol_jnt;
			}
		}

		public Transform r_leg1vol_jnt
		{
			get
			{
				if (cached_r_leg1vol_jnt)
				{
					return _r_leg1vol_jnt;
				}

				_r_leg1vol_jnt = transform.FindInChildren("r_leg1vol_jnt");
				cached_r_leg1vol_jnt = usePositionCache;
				return _r_leg1vol_jnt;
			}
		}

		public Transform l_leg2vol_jnt
		{
			get
			{
				if (cached_l_leg2vol_jnt)
				{
					return _l_leg2vol_jnt;
				}

				_l_leg2vol_jnt = transform.FindInChildren("l_leg2vol_jnt");
				cached_l_leg2vol_jnt = usePositionCache;
				return _l_leg2vol_jnt;
			}
		}

		public Transform r_leg2vol_jnt
		{
			get
			{
				if (cached_r_leg2vol_jnt)
				{
					return _r_leg2vol_jnt;
				}

				_r_leg2vol_jnt = transform.FindInChildren("r_leg2vol_jnt");
				cached_r_leg2vol_jnt = usePositionCache;
				return _r_leg2vol_jnt;
			}
		}

		public Transform l_bust_jnt
		{
			get
			{
				if (cached_l_bust_jnt)
				{
					return _l_bust_jnt;
				}

				_l_bust_jnt = transform.FindInChildren("l_bust_jnt");
				cached_l_bust_jnt = usePositionCache;
				return _l_bust_jnt;
			}
		}

		public Transform r_bust_jnt
		{
			get
			{
				if (cached_r_bust_jnt)
				{
					return _r_bust_jnt;
				}

				_r_bust_jnt = transform.FindInChildren("r_bust_jnt");
				cached_r_bust_jnt = usePositionCache;
				return _r_bust_jnt;
			}
		}

		public Transform c_spine1vol_jnt
		{
			get
			{
				if (cached_c_spine1vol_jnt)
				{
					return _c_spine1vol_jnt;
				}

				_c_spine1vol_jnt = transform.FindInChildren("c_spine1vol_jnt");
				cached_c_spine1vol_jnt = usePositionCache;
				return _c_spine1vol_jnt;
			}
		}

		public Transform c_spine2vol_jnt
		{
			get
			{
				if (cached_c_spine2vol_jnt)
				{
					return _c_spine2vol_jnt;
				}

				_c_spine2vol_jnt = transform.FindInChildren("c_spine2vol_jnt");
				cached_c_spine2vol_jnt = usePositionCache;
				return _c_spine2vol_jnt;
			}
		}

		public TR GetTR_AtoB(string s)
		{
			int index = s.IndexOf('&');
			Transform from;
			if (index < 0)
			{
				from = this[s];
				if (!from)
				{
					return TR.identity;
				}
			}
			else
			{
				string nameA = s.Substring(0, index);
				string nameB = s.Substring(index + 1);
				from = this[nameA];
				Transform to = this[nameB];
				if (to == null)
				{
				}
				else
				{
					Vector3 fromPosition = from.position;
					Vector3 toPosition = to.position;
					Vector3 forward = default(Vector3);
					forward.x = fromPosition.x - toPosition.x;
					forward.y = fromPosition.y - toPosition.y;
					forward.z = fromPosition.z - toPosition.z;
					TR aimed = new TR();
					aimed.position = fromPosition;
					aimed.rotation = Quaternion.LookRotation(forward, Vector3.up);
					return aimed;
				}
			}

			TR result = new TR();
			result.position = from.position;
			result.rotation = from.rotation;
			return result;
		}

		public void RunScheduler()
		{
			usePositionCache = true;
		}

		private void Update()
		{
			if (usePositionCache)
			{
				IsLateUpdate = false;
				UpdatePositionCache();
			}
		}

		private void LateUpdate()
		{
			if (usePositionCache)
			{
				IsLateUpdate = true;
				UpdatePositionCache();
			}
		}

		private void UpdatePositionCache()
		{
			if (c_trans)
			{
				c_trans_position = c_trans.position;
			}

			if (c_trans_ride)
			{
				c_trans_ride_position = c_trans_ride.position;
			}

			if (c_hip_jnt)
			{
				c_hip_jnt_position = c_hip_jnt.position;
			}

			if (c_head_loc)
			{
				c_head_loc_position = c_head_loc.position;
			}

			if (c_ride_loc)
			{
				c_ride_loc_position = c_ride_loc.position;
			}

			if (c_spine2_jnt)
			{
				c_spine2_jnt_position = c_spine2_jnt.position;
			}

			if (l_wpn1_loc)
			{
				l_wpn1_loc_position = l_wpn1_loc.position;
			}

			if (r_wpn1_loc)
			{
				r_wpn1_loc_position = r_wpn1_loc.position;
			}

			if (hand01_jnt)
			{
				hand01_jnt_position = hand01_jnt.position;
			}

			if (l_leg_loc)
			{
				l_leg_loc_position = l_leg_loc.position;
			}

			if (r_leg_loc)
			{
				r_leg_loc_position = r_leg_loc.position;
			}

			if (l_limbF_loc)
			{
				l_limbF_loc_position = l_limbF_loc.position;
			}

			if (l_limbR_loc)
			{
				l_limbR_loc_position = l_limbR_loc.position;
			}

			if (r_limbF_loc)
			{
				r_limbF_loc_position = r_limbF_loc.position;
			}

			if (r_limbR_loc)
			{
				r_limbR_loc_position = r_limbR_loc.position;
			}

			if (camLookAt_loc)
			{
				camLookAt_loc_position = camLookAt_loc.position;
			}

			if (camFollow_loc)
			{
				camFollow_loc_position = camFollow_loc.position;
			}

			if (lookAt_loc)
			{
				lookAt_loc_position = lookAt_loc.position;
			}
		}

		public void ImportCacheFromHierarchyCache(HierarchyCache hc)
		{
			Transform t = hc["c_trans"];
			if (t)
			{
				_c_trans = t;
				cached_c_trans = true;
			}

			t = hc["c_trans_ride"];
			if (t)
			{
				_c_trans_ride = t;
				cached_c_trans_ride = true;
			}

			t = hc["c_hip_jnt"];
			if (t)
			{
				_c_hip_jnt = t;
				cached_c_hip_jnt = true;
			}

			t = hc["c_head_loc"];
			if (t)
			{
				_c_head_loc = t;
				cached_c_head_loc = true;
			}

			t = hc["c_ride_loc"];
			if (t)
			{
				_c_ride_loc = t;
				cached_c_ride_loc = true;
			}

			t = hc["l_wpn1_loc"];
			if (t)
			{
				_l_wpn1_loc = t;
				cached_l_wpn1_loc = true;
			}

			t = hc["r_wpn1_loc"];
			if (t)
			{
				_r_wpn1_loc = t;
				cached_r_wpn1_loc = true;
			}

			t = hc["hand01_jnt"];
			if (t)
			{
				_hand01_jnt = t;
				cached_hand01_jnt = true;
			}

			t = hc["l_leg_loc"];
			if (t)
			{
				_l_leg_loc = t;
				cached_l_leg_loc = true;
			}

			t = hc["r_leg_loc"];
			if (t)
			{
				_r_leg_loc = t;
				cached_r_leg_loc = true;
			}

			t = hc["l_limbF_loc"];
			if (t)
			{
				_l_limbF_loc = t;
				cached_l_limbF_loc = true;
			}

			t = hc["l_limbR_loc"];
			if (t)
			{
				_l_limbR_loc = t;
				cached_l_limbR_loc = true;
			}

			t = hc["r_limbF_loc"];
			if (t)
			{
				_r_limbF_loc = t;
				cached_r_limbF_loc = true;
			}

			t = hc["r_limbR_loc"];
			if (t)
			{
				_r_limbR_loc = t;
				cached_r_limbR_loc = true;
			}

			t = hc["camLookAt_loc"];
			if (t)
			{
				_camLookAt_loc = t;
				cached_camLookAt_loc = true;
			}

			t = hc["camFollow_loc"];
			if (t)
			{
				_camFollow_loc = t;
				cached_camFollow_loc = true;
			}

			t = hc["lookAt_loc"];
			if (t)
			{
				_lookAt_loc = t;
				cached_lookAt_loc = true;
			}

			t = hc["lookAt_ride_loc"];
			if (t)
			{
				_lookAt_ride_loc = t;
				cached_lookAt_ride_loc = true;
			}

			t = hc["c_neck_jnt"];
			if (t)
			{
				_c_neck_jnt = t;
				cached_c_neck_jnt = true;
			}

			t = hc["c_head_jnt"];
			if (t)
			{
				_c_head_jnt = t;
				cached_c_head_jnt = true;
			}

			t = hc["c_spine1_jnt"];
			if (t)
			{
				_c_spine1_jnt = t;
				cached_c_spine1_jnt = true;
			}

			t = hc["c_spine2_jnt"];
			if (t)
			{
				_c_spine2_jnt = t;
				cached_c_spine2_jnt = true;
			}

			t = hc["l_cla_jnt"];
			if (t)
			{
				_l_cla_jnt = t;
				cached_l_cla_jnt = true;
			}

			t = hc["r_cla_jnt"];
			if (t)
			{
				_r_cla_jnt = t;
				cached_r_cla_jnt = true;
			}

			t = hc["l_arm1_jnt"];
			if (t)
			{
				_l_arm1_jnt = t;
				cached_l_arm1_jnt = true;
			}

			t = hc["r_arm1_jnt"];
			if (t)
			{
				_r_arm1_jnt = t;
				cached_r_arm1_jnt = true;
			}

			t = hc["l_arm3_jnt"];
			if (t)
			{
				_l_arm3_jnt = t;
				cached_l_arm3_jnt = true;
			}

			t = hc["r_arm3_jnt"];
			if (t)
			{
				_r_arm3_jnt = t;
				cached_r_arm3_jnt = true;
			}

			t = hc["l_leg1_jnt"];
			if (t)
			{
				_l_leg1_jnt = t;
				cached_l_leg1_jnt = true;
			}

			t = hc["r_leg1_jnt"];
			if (t)
			{
				_r_leg1_jnt = t;
				cached_r_leg1_jnt = true;
			}

			t = hc["l_leg3_jnt"];
			if (t)
			{
				_l_leg3_jnt = t;
				cached_l_leg3_jnt = true;
			}

			t = hc["r_leg3_jnt"];
			if (t)
			{
				_r_leg3_jnt = t;
				cached_r_leg3_jnt = true;
			}

			t = hc["l_shldrArmr_jnt"];
			if (t)
			{
				_l_shldrArmr_jnt = t;
				cached_l_shldrArmr_jnt = true;
			}

			t = hc["r_shldrArmr_jnt"];
			if (t)
			{
				_r_shldrArmr_jnt = t;
				cached_r_shldrArmr_jnt = true;
			}

			t = hc["l_arm1vol_jnt"];
			if (t)
			{
				_l_arm1vol_jnt = t;
				cached_l_arm1vol_jnt = true;
			}

			t = hc["r_arm1vol_jnt"];
			if (t)
			{
				_r_arm1vol_jnt = t;
				cached_r_arm1vol_jnt = true;
			}

			t = hc["l_arm2vol_jnt"];
			if (t)
			{
				_l_arm2vol_jnt = t;
				cached_l_arm2vol_jnt = true;
			}

			t = hc["r_arm2vol_jnt"];
			if (t)
			{
				_r_arm2vol_jnt = t;
				cached_r_arm2vol_jnt = true;
			}

			t = hc["l_leg1vol_jnt"];
			if (t)
			{
				_l_leg1vol_jnt = t;
				cached_l_leg1vol_jnt = true;
			}

			t = hc["r_leg1vol_jnt"];
			if (t)
			{
				_r_leg1vol_jnt = t;
				cached_r_leg1vol_jnt = true;
			}

			t = hc["l_leg2vol_jnt"];
			if (t)
			{
				_l_leg2vol_jnt = t;
				cached_l_leg2vol_jnt = true;
			}

			t = hc["r_leg2vol_jnt"];
			if (t)
			{
				_r_leg2vol_jnt = t;
				cached_r_leg2vol_jnt = true;
			}

			t = hc["l_bust_jnt"];
			if (t)
			{
				_l_bust_jnt = t;
				cached_l_bust_jnt = true;
			}

			t = hc["r_bust_jnt"];
			if (t)
			{
				_r_bust_jnt = t;
				cached_r_bust_jnt = true;
			}

			t = hc["c_spine1vol_jnt"];
			if (t)
			{
				_c_spine1vol_jnt = t;
				cached_c_spine1vol_jnt = true;
			}

			t = hc["c_spine2vol_jnt"];
			if (t)
			{
				_c_spine2vol_jnt = t;
				cached_c_spine2vol_jnt = true;
			}
		}

		public void Flush()
		{
			usePositionCache = false;
			cached_c_trans = false;
			_c_trans = null;
			cached_c_trans_ride = false;
			_c_trans_ride = null;
			cached_c_hip_jnt = false;
			_c_hip_jnt = null;
			cached_c_head_loc = false;
			_c_head_loc = null;
			cached_c_ride_loc = false;
			_c_ride_loc = null;
			cached_l_wpn1_loc = false;
			_l_wpn1_loc = null;
			cached_r_wpn1_loc = false;
			_r_wpn1_loc = null;
			cached_hand01_jnt = false;
			_hand01_jnt = null;
			cached_l_leg_loc = false;
			_l_leg_loc = null;
			cached_r_leg_loc = false;
			_r_leg_loc = null;
			cached_l_limbF_loc = false;
			_l_limbF_loc = null;
			cached_l_limbR_loc = false;
			_l_limbR_loc = null;
			cached_r_limbF_loc = false;
			_r_limbF_loc = null;
			cached_r_limbR_loc = false;
			_r_limbR_loc = null;
			cached_camLookAt_loc = false;
			_camLookAt_loc = null;
			cached_camFollow_loc = false;
			_camFollow_loc = null;
			cached_lookAt_loc = false;
			_lookAt_loc = null;
			cached_lookAt_ride_loc = false;
			_lookAt_ride_loc = null;
			cached_c_neck_jnt = false;
			_c_neck_jnt = null;
			cached_c_head_jnt = false;
			_c_head_jnt = null;
			cached_c_spine1_jnt = false;
			_c_spine1_jnt = null;
			cached_c_spine2_jnt = false;
			_c_spine2_jnt = null;
			cached_l_cla_jnt = false;
			_l_cla_jnt = null;
			cached_r_cla_jnt = false;
			_r_cla_jnt = null;
			cached_l_arm1_jnt = false;
			_l_arm1_jnt = null;
			cached_r_arm1_jnt = false;
			_r_arm1_jnt = null;
			cached_l_arm3_jnt = false;
			_l_arm3_jnt = null;
			cached_r_arm3_jnt = false;
			_r_arm3_jnt = null;
			cached_l_leg1_jnt = false;
			_l_leg1_jnt = null;
			cached_r_leg1_jnt = false;
			_r_leg1_jnt = null;
			cached_l_leg3_jnt = false;
			_l_leg3_jnt = null;
			cached_r_leg3_jnt = false;
			_r_leg3_jnt = null;
			cached_l_shldrArmr_jnt = false;
			_l_shldrArmr_jnt = null;
			cached_r_shldrArmr_jnt = false;
			_r_shldrArmr_jnt = null;
			cached_l_arm1vol_jnt = false;
			_l_arm1vol_jnt = null;
			cached_r_arm1vol_jnt = false;
			_r_arm1vol_jnt = null;
			cached_l_arm2vol_jnt = false;
			_l_arm2vol_jnt = null;
			cached_r_arm2vol_jnt = false;
			_r_arm2vol_jnt = null;
			cached_l_leg1vol_jnt = false;
			_l_leg1vol_jnt = null;
			cached_r_leg1vol_jnt = false;
			_r_leg1vol_jnt = null;
			cached_l_leg2vol_jnt = false;
			_l_leg2vol_jnt = null;
			cached_r_leg2vol_jnt = false;
			_r_leg2vol_jnt = null;
			cached_l_bust_jnt = false;
			_l_bust_jnt = null;
			cached_r_bust_jnt = false;
			_r_bust_jnt = null;
			cached_c_spine1vol_jnt = false;
			_c_spine1vol_jnt = null;
			cached_c_spine2vol_jnt = false;
			_c_spine2vol_jnt = null;
		}

		public CharacterJoint()
		{
		}
	}
}
