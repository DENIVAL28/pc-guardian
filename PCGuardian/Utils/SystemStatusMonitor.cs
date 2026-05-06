using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace PCGuardian.Utils
{
    public sealed class SystemStatusMonitor : IDisposable
    {
        private readonly PerformanceCounter cpuCounter;
        private readonly PerformanceCounter availableMemoryCounter;
        private readonly ulong totalMemoryMb;
        private readonly string? systemDriveRoot;
        private readonly Timer timer;

        public event Action<int, int, int>? StatusUpdated;

        public SystemStatusMonitor()
        {
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            availableMemoryCounter = new PerformanceCounter("Memory", "Available MBytes");
            totalMemoryMb = GetTotalMemoryMb();
            systemDriveRoot = Path.GetPathRoot(Environment.SystemDirectory);
            timer = new Timer(OnTimerTick, null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Start()
        {
            _ = cpuCounter.NextValue();
            timer.Change(0, 1000);
        }

        private void OnTimerTick(object? state)
        {
            try
            {
                var cpuUsage = (int)Math.Round(cpuCounter.NextValue());
                var freeMemoryMb = availableMemoryCounter.NextValue();
                var ramUsedPercent = totalMemoryMb == 0
                    ? 0
                    : (int)Math.Clamp((double)(totalMemoryMb - freeMemoryMb) / totalMemoryMb * 100.0, 0, 100);
                var diskUsedPercent = GetSystemDriveUsagePercent();

                StatusUpdated?.Invoke(cpuUsage, ramUsedPercent, diskUsedPercent);
            }
            catch
            {
                StatusUpdated?.Invoke(0, 0, 0);
            }
        }

        private int GetSystemDriveUsagePercent()
        {
            if (string.IsNullOrWhiteSpace(systemDriveRoot))
            {
                return 0;
            }

            var drive = new DriveInfo(systemDriveRoot);
            if (!drive.IsReady || drive.TotalSize == 0)
            {
                return 0;
            }

            var usedBytes = drive.TotalSize - drive.AvailableFreeSpace;
            return (int)Math.Clamp((double)usedBytes / drive.TotalSize * 100.0, 0, 100);
        }

        private static ulong GetTotalMemoryMb()
        {
            if (GetPhysicallyInstalledSystemMemory(out var totalKb))
            {
                return totalKb / 1024UL;
            }

            return 0;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetPhysicallyInstalledSystemMemory(out ulong totalMemoryInKilobytes);

        public void Dispose()
        {
            timer.Dispose();
            cpuCounter.Dispose();
            availableMemoryCounter.Dispose();
        }
    }
}
