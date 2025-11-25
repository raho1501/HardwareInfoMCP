using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace HardwareInfoMCP
{
    [McpServerToolType]
    [SupportedOSPlatform("windows")]
    public class MachineMetricsTool
    {
        public MachineMetricsTool()
        {
        }

        [McpServerTool, Description("Get cpu usage"), ]
        public static async Task<string> GetCpuMetric()
        {
            PerformanceCounter totalCpu = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            PerformanceCounter processCpu = new PerformanceCounter("Process", "% Processor Time", "HardwareInfoMCP");
            totalCpu.NextValue();
            processCpu.NextValue();
            await Task.Delay(1000);
            return $"Total CPU Usage: {totalCpu.NextValue()}%, Process CPU Usage: {processCpu.NextValue()}%";
        }

        [McpServerTool, Description("Get memory usage and remaining available RAM")]
        public static async Task<string> GetMemoryMetric()
        {
            PerformanceCounter totalFreeMemory = new PerformanceCounter("Memory", "Available MBytes");
            PerformanceCounter processMemory = new PerformanceCounter("Process", "Working Set", "HardwareInfoMCP");
            totalFreeMemory.NextValue();
            processMemory.NextValue();
            await Task.Delay(1000);
            return $"Process is using: {processMemory.NextValue()} MB with the system having: {totalFreeMemory.NextValue()} MB free";
        }

        [McpServerResource, Description("What is CPU")]
        public static async Task<string> WhatIsCpu()
        {
            await Task.Delay(1000);
            return $"CPU stands for Central Processing Unit";
        }
    }
}
