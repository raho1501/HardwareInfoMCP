using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace HardwareInfoMCP
{
    [McpServerResourceType]
    [SupportedOSPlatform("windows")]
    public class MachineMetricsResource
    {
        public MachineMetricsResource()
        {
        }

        [McpServerResource(UriTemplate ="hwi://cpu"), Description("What is CPU")]
        public static async Task<string> WhatIsCpu()
        {
            return await Task.FromResult($"CPU stands for Central Processing Unit");
        }

        [McpServerResource(UriTemplate = "hwi://ram"), Description("What is RAM")]
        public static async Task<string> WhatIsRam()
        {
            return await Task.FromResult($"RAM stands for Random Access Memory");
        }
    }
}
