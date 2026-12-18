using System;
using UniRx;
using UnityEngine;

// Signal receivers: each event X fires SubjectX (checked in main_200, e.g. ジャンプ 0x25E92E0 -> +0x68, パーティクル 0x25EBA40 -> +0x158).
// The decomp wired 21 receivers to the wrong subject (jump, particles, camera, voice, afterimages...).
namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterSignal : MonoBehaviour
	{
		private bool cp_cached;
		private Character _cp;
		private bool hitPassed;
		public Subject<Character> Subject命中 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject命中直後 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject命中最後 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject前キャンセル { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject後キャン始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject相手回避 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject相手動作 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectジャンプ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject発射 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左前足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左前足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右前足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右前足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左後足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左後足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右後足接地 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject右後足上昇 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject羽ばたき { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectカメラ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectカメラ戻す { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject重い動作始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject重い動作終 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject素早い動作始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject素早い動作終 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectワールド時間 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject武器軌跡始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject武器軌跡終 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左手軌跡始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject左手軌跡終 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject残像始 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject残像終 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject武器アニメ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject武器放り投げる { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectパーティクル { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject命中パーティクル { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectパーティクル削除 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject地面パーティクル { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject表情 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject注目率 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject画面揺れ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectアーマー振動 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject音汎用 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject音ボイス { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject音攻撃ボイス { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject音必殺ボイス { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject魔法動作1 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject魔法動作2 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject魔法動作3 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject手綱 { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectフェード { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject姿を隠す { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject再生ジャンプ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subjectラジアルブラー { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject背景暗さ { get; private set; } = new Subject<Character>();
		public Subject<Character> Subject体格標準化 { get; private set; } = new Subject<Character>();
		public Subject<Character> SubjectFootIK { get; private set; } = new Subject<Character>();

		private Character CP
		{
			get
			{
				if (cp_cached)
				{
					return _cp;
				}

				cp_cached = true;
				_cp = GetComponentInParent<Character>();
				return _cp;
			}
		}

		public void InitOnAttackState()
		{
			hitPassed = false;
		}

		public void 命中先行呼び出し(AnimationEvent ev)
		{
			Call命中Common(ev);
			hitPassed = true;
		}

		public void 命中(AnimationEvent ev)
		{
			Call命中Common(ev);
			hitPassed = false;
		}

		private void Call命中Common(AnimationEvent ev)
		{
			if (!hitPassed)
			{
				Character cp = CP;
				if (cp)
				{
					cp.PlayingEvent = ev;
				}

				Subject命中.OnNext(cp);
				if (ev == null || !ev.HitIsDummy())
				{
					Subject命中直後.OnNext(cp);
					Subject命中最後.OnNext(cp);
					return;
				}
			}
		}

		private void ノード移動(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp == null)
			{
				return;
			}

			CharacterJoint joint = cp.Joint;
			UnityEngine.Transform node = joint[ev.stringParameter];
			if (node == null)
			{
				return;
			}

			UnityEngine.Vector3 v = Quantizer.FItoVec3(ev.floatParameter, ev.intParameter);
			UnityEngine.Vector3 offset = new UnityEngine.Vector3(v.x, v.z, v.y);
			CharacterNodeConstraint constraint = node.GetComponentInParent<CharacterNodeConstraint>();
			if (constraint)
			{
				constraint.SetNodeOffset(node, offset);
			}
		}

		public IDisposable Subscribeジャンプ(bool chase = true)
		{
			if (CP != null && CP.Enemy != null && CP.Move != null)
			{
				return Subjectジャンプ.Subscribe(character => // Ghidra: Combat.CharacterSignal$$Subscribeジャンプ reads CharacterSignal+0x68 (Subjectジャンプ)
				{
					if (character != null)
					{
						Character enemy = character.Enemy;
						if (enemy != null)
						{
							AnimationEvent ev = character.PlayingEvent;
							if (ev != null)
							{
								character.Move.JumpTo(enemy.transform, ev);
							}
						}
					}
				});
			}

			return Kaneko.s_DummyDisposable;
		}

		private void なし()
		{
			return;
		}

		private void 突進前キャン()
		{
			return;
		}

		private void 後キャン終()
		{
			return;
		}

		private void 攻撃可能範囲()
		{
			return;
		}

		private void 着地()
		{
			return;
		}

		private void 汎用Object()
		{
			return;
		}

		private void Run速度()
		{
			return;
		}

		private void 最終位置()
		{
			return;
		}

		private void 死亡落下()
		{
			return;
		}

		private void 自動生成除外()
		{
			return;
		}

		private void 開発一時停止()
		{
			return;
		}

		private void 再生着地()
		{
			return;
		}

		private void やられ終わり()
		{
			return;
		}

		private void 発射の前兆()
		{
			return;
		}

		private void ノード移動()
		{
			return;
		}

		private void Vec3()
		{
		}

		private void 遷移時間()
		{
			return;
		}

		private void 前キャンセル(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject前キャンセル.OnNext(cp);
		}

		private void 後キャン始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject後キャン始.OnNext(cp);
		}

		private void 相手回避(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject相手回避.OnNext(cp);
		}

		private void 相手動作(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject相手動作.OnNext(cp);
		}

		private void ジャンプ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectジャンプ.OnNext(cp);
		}

		private void 発射(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject発射.OnNext(cp);
		}

		private void 左足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左足接地.OnNext(cp);
		}

		private void 左足上昇(AnimationEvent ev)
		{
			Character character = CP;
			if (character)
			{
				character.PlayingEvent = ev;
			}

			Subject左足上昇.OnNext(character);
		}

		private void 右足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右足接地.OnNext(cp);
		}

		private void 右足上昇(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右足上昇.OnNext(cp);
		}

		private void 左前足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左前足接地.OnNext(cp);
		}

		private void 左前足上昇(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左前足上昇.OnNext(cp);
		}

		private void 右前足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右前足接地.OnNext(cp);
		}

		private void 右前足上昇(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右前足上昇.OnNext(cp);
		}

		private void 左後足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左後足接地.OnNext(cp);
		}

		private void 左後足上昇(AnimationEvent ev)
		{
			Character character = CP;
			if (character)
			{
				character.PlayingEvent = ev;
			}

			Subject左後足上昇.OnNext(character);
		}

		private void 右後足接地(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右後足接地.OnNext(cp);
		}

		private void 右後足上昇(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject右後足上昇.OnNext(cp);
		}

		private void 羽ばたき(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject羽ばたき.OnNext(cp);
		}

		private void カメラ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectカメラ.OnNext(cp);
		}

		private void カメラ戻す(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectカメラ戻す.OnNext(cp);
		}

		private void 重い動作始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject重い動作始.OnNext(cp);
		}

		private void 重い動作終(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject重い動作終.OnNext(cp);
		}

		private void 素早い動作始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject素早い動作始.OnNext(cp);
		}

		private void 素早い動作終(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject素早い動作終.OnNext(cp);
		}

		private void ワールド時間(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectワールド時間.OnNext(cp);
		}

		private void 武器軌跡始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject武器軌跡始.OnNext(cp);
		}

		private void 武器軌跡終(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject武器軌跡終.OnNext(cp);
		}

		private void 左手軌跡始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左手軌跡始.OnNext(cp);
		}

		private void 左手軌跡終(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject左手軌跡終.OnNext(cp);
		}

		private void 残像始(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject残像始.OnNext(cp);
		}

		private void 残像終(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject残像終.OnNext(cp);
		}

		private void 武器アニメ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject武器アニメ.OnNext(cp);
		}

		private void 武器放り投げる(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject武器放り投げる.OnNext(cp);
		}

		private void パーティクル(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectパーティクル.OnNext(cp);
		}

		private void 命中パーティクル(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject命中パーティクル.OnNext(cp);
		}

		private void パーティクル削除(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectパーティクル削除.OnNext(cp);
		}

		private void 地面パーティクル(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject地面パーティクル.OnNext(cp);
		}

		private void 表情(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject表情.OnNext(cp);
		}

		private void 注目率(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject注目率.OnNext(cp);
		}

		private void 画面揺れ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject画面揺れ.OnNext(cp);
		}

		private void アーマー振動(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectアーマー振動.OnNext(cp);
		}

		private void 音汎用(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject音汎用.OnNext(cp);
		}

		private void 音ボイス(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject音ボイス.OnNext(cp);
		}

		private void 音攻撃ボイス(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject音攻撃ボイス.OnNext(cp);
		}

		private void 音必殺ボイス(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject音必殺ボイス.OnNext(cp);
		}

		private void 魔法動作1(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject魔法動作1.OnNext(cp);
		}

		private void 魔法動作2(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject魔法動作2.OnNext(cp);
		}

		private void 魔法動作3(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject魔法動作3.OnNext(cp);
		}

		private void 手綱(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject手綱.OnNext(cp);
		}

		private void フェード(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subjectフェード.OnNext(cp);
		}

		private void 姿を隠す(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject姿を隠す.OnNext(cp);
		}

		private void 再生ジャンプ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject再生ジャンプ.OnNext(cp);
		}

		private void ラジアルブラー(AnimationEvent ev)
		{
			Character character = CP;
			if (character)
			{
				character.PlayingEvent = ev;
			}

			Subjectラジアルブラー.OnNext(character);
		}

		private void 背景暗さ(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject背景暗さ.OnNext(cp);
		}

		private void 体格標準化(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			Subject体格標準化.OnNext(cp);
		}

		private void FootIK(AnimationEvent ev)
		{
			Character cp = CP;
			if (cp)
			{
				cp.PlayingEvent = ev;
			}

			SubjectFootIK.OnNext(cp);
		}

		private void OnDestroy()
		{
			Subject命中 = Kaneko.CompleteDispose<Character>(Subject命中);
			Subject命中直後 = Kaneko.CompleteDispose<Character>(Subject命中直後);
			Subject命中最後 = Kaneko.CompleteDispose<Character>(Subject命中最後);
			Subject前キャンセル = Kaneko.CompleteDispose<Character>(Subject前キャンセル);
			Subject後キャン始 = Kaneko.CompleteDispose<Character>(Subject後キャン始);
			Subject相手回避 = Kaneko.CompleteDispose<Character>(Subject相手回避);
			Subject相手動作 = Kaneko.CompleteDispose<Character>(Subject相手動作);
			Subjectジャンプ = Kaneko.CompleteDispose<Character>(Subjectジャンプ);
			Subject発射 = Kaneko.CompleteDispose<Character>(Subject発射);
			Subject左足接地 = Kaneko.CompleteDispose<Character>(Subject左足接地);
			Subject左足上昇 = Kaneko.CompleteDispose<Character>(Subject左足上昇);
			Subject右足接地 = Kaneko.CompleteDispose<Character>(Subject右足接地);
			Subject右足上昇 = Kaneko.CompleteDispose<Character>(Subject右足上昇);
			Subject左前足接地 = Kaneko.CompleteDispose<Character>(Subject左前足接地);
			Subject左前足上昇 = Kaneko.CompleteDispose<Character>(Subject左前足上昇);
			Subject右前足接地 = Kaneko.CompleteDispose<Character>(Subject右前足接地);
			Subject右前足上昇 = Kaneko.CompleteDispose<Character>(Subject右前足上昇);
			Subject左後足接地 = Kaneko.CompleteDispose<Character>(Subject左後足接地);
			Subject左後足上昇 = Kaneko.CompleteDispose<Character>(Subject左後足上昇);
			Subject右後足接地 = Kaneko.CompleteDispose<Character>(Subject右後足接地);
			Subject右後足上昇 = Kaneko.CompleteDispose<Character>(Subject右後足上昇);
			Subject羽ばたき = Kaneko.CompleteDispose<Character>(Subject羽ばたき);
			Subjectカメラ = Kaneko.CompleteDispose<Character>(Subjectカメラ);
			Subjectカメラ戻す = Kaneko.CompleteDispose<Character>(Subjectカメラ戻す);
			Subject重い動作始 = Kaneko.CompleteDispose<Character>(Subject重い動作始);
			Subject重い動作終 = Kaneko.CompleteDispose<Character>(Subject重い動作終);
			Subject素早い動作始 = Kaneko.CompleteDispose<Character>(Subject素早い動作始);
			Subject素早い動作終 = Kaneko.CompleteDispose<Character>(Subject素早い動作終);
			Subjectワールド時間 = Kaneko.CompleteDispose<Character>(Subjectワールド時間);
			Subject武器軌跡始 = Kaneko.CompleteDispose<Character>(Subject武器軌跡始);
			Subject武器軌跡終 = Kaneko.CompleteDispose<Character>(Subject武器軌跡終);
			Subject左手軌跡始 = Kaneko.CompleteDispose<Character>(Subject左手軌跡始);
			Subject左手軌跡終 = Kaneko.CompleteDispose<Character>(Subject左手軌跡終);
			Subject残像始 = Kaneko.CompleteDispose<Character>(Subject残像始);
			Subject残像終 = Kaneko.CompleteDispose<Character>(Subject残像終);
			Subject武器アニメ = Kaneko.CompleteDispose<Character>(Subject武器アニメ);
			Subject武器放り投げる = Kaneko.CompleteDispose<Character>(Subject武器放り投げる);
			Subjectパーティクル = Kaneko.CompleteDispose<Character>(Subjectパーティクル);
			Subject命中パーティクル = Kaneko.CompleteDispose<Character>(Subject命中パーティクル);
			Subjectパーティクル削除 = Kaneko.CompleteDispose<Character>(Subjectパーティクル削除);
			Subject地面パーティクル = Kaneko.CompleteDispose<Character>(Subject地面パーティクル);
			Subject表情 = Kaneko.CompleteDispose<Character>(Subject表情);
			Subject注目率 = Kaneko.CompleteDispose<Character>(Subject注目率);
			Subject画面揺れ = Kaneko.CompleteDispose<Character>(Subject画面揺れ);
			Subjectアーマー振動 = Kaneko.CompleteDispose<Character>(Subjectアーマー振動);
			Subject音汎用 = Kaneko.CompleteDispose<Character>(Subject音汎用);
			Subject音ボイス = Kaneko.CompleteDispose<Character>(Subject音ボイス);
			Subject音攻撃ボイス = Kaneko.CompleteDispose<Character>(Subject音攻撃ボイス);
			Subject音必殺ボイス = Kaneko.CompleteDispose<Character>(Subject音必殺ボイス);
			Subject魔法動作1 = Kaneko.CompleteDispose<Character>(Subject魔法動作1);
			Subject魔法動作2 = Kaneko.CompleteDispose<Character>(Subject魔法動作2);
			Subject魔法動作3 = Kaneko.CompleteDispose<Character>(Subject魔法動作3);
			Subject手綱 = Kaneko.CompleteDispose<Character>(Subject手綱);
			Subjectフェード = Kaneko.CompleteDispose<Character>(Subjectフェード);
			Subject姿を隠す = Kaneko.CompleteDispose<Character>(Subject姿を隠す);
			Subject再生ジャンプ = Kaneko.CompleteDispose<Character>(Subject再生ジャンプ);
			Subjectラジアルブラー = Kaneko.CompleteDispose<Character>(Subjectラジアルブラー);
			Subject背景暗さ = Kaneko.CompleteDispose<Character>(Subject背景暗さ);
			Subject体格標準化 = Kaneko.CompleteDispose<Character>(Subject体格標準化);
			SubjectFootIK = Kaneko.CompleteDispose<Character>(SubjectFootIK);
		}

		public CharacterSignal()
		{
			;
		}
	}
}
