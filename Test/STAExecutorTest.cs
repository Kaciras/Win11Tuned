using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Win11Tuned.Test;

[TestClass]
public sealed class STAExecutorTest
{
	// STAExecutor 是全局的，如果该测试失败可能影响到其他测试。
	[TestMethod]
	public void SetSyncContext()
	{
        Assert.Throws<ArgumentException>(() => STAExecutor.SetSyncContext(new ThreadSyncContext()));
	}

	[TestMethod]
	public void Run()
	{
		var state = ApartmentState.Unknown;
		STAExecutor.Run(() =>
		{
			state = Thread.CurrentThread.GetApartmentState();
		});
		Assert.AreEqual(ApartmentState.STA, state);
	}

	class ThreadSyncContext : SynchronizationContext
	{
		public override void Send(SendOrPostCallback action, object state)
		{
			TestHelper.RunInNewThread(() => action(state));
		}
	}
}
