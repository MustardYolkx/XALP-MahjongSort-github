//--------------------------------------------------
// Motion Framework
// Copyright©2018-2021 何冠峰
// Licensed under the MIT license
//--------------------------------------------------
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Threading;

namespace KBM.SDK.Helper
{
	/// <summary>
	/// 同步其它线程里的回调到主线程里
	/// 注意：Unity3D中需要设置Scripting Runtime Version为.NET4.6
	/// </summary>
	public sealed class MainThreadSyncContext : SynchronizationContext
	{
		public static new MainThreadSyncContext Current { get; private set; } = new MainThreadSyncContext();
		
		private readonly ConcurrentQueue<Action> _safeQueue = new ConcurrentQueue<Action>();

		/// <summary>
		/// 更新同步队列
		/// </summary>
		public void Update()
		{
			while (true)
			{
				if (_safeQueue.TryDequeue(out Action action) == false)
					return;
				action.Invoke();
			}
		}

		/// <summary>
		/// 向同步队列里投递一个回调方法
		/// </summary>
		public override void Post(SendOrPostCallback callback, object state)
		{
			Action action = new Action(() => { callback(state); });
			_safeQueue.Enqueue(action);
		}
		
		/// <summary>
		/// 向同步队列里投递一个回调方法
		/// </summary>
		public void Post(Action action)
		{
			_safeQueue.Enqueue(action);
		}
	}
}