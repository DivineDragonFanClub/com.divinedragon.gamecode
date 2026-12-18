using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal sealed class GrandewBrain : IDisposable
	{
		private Character CP;
		private Character m_Master;
		private Character m_Enemy;
		private CompositeDisposable m_CD;
		public GrandewBrain(Character grandew)
		{
			m_CD = new CompositeDisposable();
			CP = grandew;
			if (!(CP == null) && Side.IsPairedGrandew(CP.Side))
			{
				m_Master = grandew.Master;
				if (!(m_Master == null))
				{
					m_Enemy = m_Master.Enemy;
					if (m_Enemy)
					{
						m_Master.Observable.OnArrivalTimePredicted.Subscribe(pair =>
						{
							if (ActionGranApproach.IsAvailable(CP, pair.Item1))
							{
								CP.FSM.Clear();
								CP.FSM.Add(new ActionGranApproach(CP, pair.Item1));
							}
						}).AddTo(m_CD);
						m_Master.Observable.OnHitTimePredicted.Subscribe(pair =>
						{
							CP.FSM.Clear();
							if (CP.Launcher)
							{
								CP.FSM.Add(new ActionGranFarAttack(CP, pair.Item1));
							}
							else
							{
								CP.FSM.Add(new ActionGranNearAttack(CP, pair.Item1));
							}
						}).AddTo(m_CD);
						m_Enemy.Observable.OnArrivalTimePredicted.Subscribe(pair =>
						{
							CP.FSM.Clear();
							CP.FSM.Add(new ActionGranEnemyApproach(CP, pair.Item1));
						}).AddTo(m_CD);
						m_Enemy.Observable.OnHitTimePredicted.Subscribe(pair =>
						{
							CP.FSM.Clear();
							CP.FSM.Add(new ActionGranEnemyHitTimePredicted(CP, pair.Item1));
						});
						m_Master.Observable.OnActionDamage.Subscribe(ev =>
						{
							CP.FSM.Clear();
							CP.FSM.Add(new ActionGranDamage(CP));
						}).AddTo(m_CD);
						m_Master.Observable.OnPostAttackBackstep.Subscribe(character =>
						{
							CP.FSM.Add(new ActionGranBackstep(CP));
						}).AddTo(m_CD);
						CP.Signal.Subscribeジャンプ(true).AddTo(m_CD);
						m_Enemy.Signal.Subject相手動作.Subscribe(character => // Ghidra: Combat.GrandewBrain$$.ctor reads CharacterSignal+0x60 (Subject相手動作)
						{
							if (CP && CP.IsIdle)
							{
								CP.Play(0x6c18e529, 0, -1f, -1f);
							}
						}).AddTo(m_CD);
					}
				}
			}
		}

		public void Dispose()
		{
			if (CP)
			{
				CP.FSM.Clear();
				CP.Move.Stop();
				CP.Turn.Stop();
			}

			if (m_CD != null)
			{
				m_CD.Dispose();
				m_CD = null;
			}
		}
	}
}
