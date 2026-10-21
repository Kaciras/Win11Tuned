using System.Linq;
using System.Management.Automation;

namespace Win11Tuned.Rules;

public sealed class NetworkComponentRule : Rule
{
	const string COMPONENT_ID = "ms_pacer";

	public string Name => "Disable Qos for network adapters";

	public string Description => "关掉网卡里的 QoS Packet Scheduler，这个功能很少有软件支持，关掉不影响网速";

	public bool NeedOptimize()
	{
		using var powershell = PowerShell.Create();

		powershell.AddCommand("Get-NetAdapterBinding")
		  .AddParameter("Name", "*")
		  .AddParameter("ComponentID", COMPONENT_ID);

		return powershell.Invoke()
			.Any(i => (bool)i.Properties["Enabled"].Value);
	}
	public void Optimize()
	{
		using var powershell = PowerShell.Create();

		powershell.AddCommand("Disable-NetAdapterBinding")
		  .AddParameter("Name", "*")
		  .AddParameter("ComponentID", COMPONENT_ID)
		  .AddParameter("ErrorAction", ActionPreference.Stop);

		powershell.Invoke();
	}
}
