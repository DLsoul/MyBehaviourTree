using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MyBT
{
	public interface IIntervalDo
	{
		uint Interval { get; }
		void Update(uint delta);
		void Start();
		void Stop();
		void Pause();
		void Resume();
		void ReStart();
		IIntervalDo SetInterval(uint newInterval, bool needReplay = false);
		IIntervalDo SetDoTimes(int times, bool needRecount = false);
	}
	public abstract class IntervalDoBase : IIntervalDo
	{
		protected bool running;
		protected uint interval;
		protected uint totalTick;
		protected uint surplusTick;
		protected int times = -1;
		protected int numTimes;

		public uint Interval => interval;

		public IntervalDoBase(uint interval)
		{
			this.interval = interval;
		}

		public void Pause()
		{
			running = false;
		}

		public void ReStart()
		{
			running = true;
			Reset();
		}

		public void Resume()
		{
			running = true;
		}

		public void Start()
		{
			running = true;
		}

		public void Stop()
		{
			running = false;
			Reset();
		}
		void Reset()
		{
			totalTick = 0;
			surplusTick = 0;
			numTimes = 0;
		}
		public void Update(uint delta)
		{
			if (!running || TimesFull()) return;
			totalTick += delta;
			if (interval == 0) { Do(); numTimes++; return; }
			surplusTick += delta;
			while (surplusTick >= interval)
			{
				surplusTick -= interval;
				Do();
				numTimes++;
				if (TimesFull()) 
				{
					surplusTick /= interval;
					return; 
				}
			}
		}

		bool TimesFull() { return times != -1 && numTimes >= times; }

		protected abstract void Do();

		public IIntervalDo SetInterval(uint newInterval, bool needReplay = false)
		{
			interval = newInterval;
			if (needReplay) Reset();
			return this;
		}

		public IIntervalDo SetDoTimes(int times, bool needRecount = false)
		{
			this.times = times;
			if (needRecount) numTimes = 0;
			return this;
		}
	}

	public class IntervalDo : IntervalDoBase
	{
		Action action;
		public IntervalDo(uint interval, Action action) : base(interval)
		{
			this.action = action;
		}

		protected override void Do()
		{
			action.Invoke();
		}
	}

	public class IntervalDo<T> : IntervalDoBase
	{
		Action<T> action;
		T param;
		public IntervalDo(uint interval, Action<T> action, T param) : base(interval)
		{
			this.action = action;
			this.param = param;
		}

		protected override void Do()
		{
			action.Invoke(param);
		}
	}

	public class IntervalDo<T1, T2> : IntervalDoBase
	{
		Action<T1, T2> action;
		T1 parm1;
		T2 parm2;
		public IntervalDo(uint interval, Action<T1, T2> action, T1 parm1, T2 parm2) : base(interval)
		{
			this.action = action;
			this.parm1 = parm1;
			this.parm2 = parm2;
		}
		protected override void Do()
		{
			action.Invoke(parm1, parm2);
		}
	}

	public class IntervalDo<T1, T2, T3> : IntervalDoBase
	{
		Action<T1, T2, T3> action;
		T1 parm1;
		T2 parm2;
		T3 parm3;
		public IntervalDo(uint interval, Action<T1, T2, T3> action, T1 parm1, T2 parm2, T3 parm3) : base(interval)
		{
			this.action = action;
			this.parm1 = parm1;
			this.parm2 = parm2;
			this.parm3 = parm3;
		}
		protected override void Do()
		{
			action.Invoke(parm1, parm2, parm3);
		}
	}
}
