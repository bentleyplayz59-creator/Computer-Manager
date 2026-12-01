using System.IO;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
namespace ComputerManager.Services;
public sealed class SystemMetricsService : IDisposable
{
 private readonly PerformanceCounter _cpuCounter; private long _lastReceived,_lastSent; private DateTime _lastNetworkSample=DateTime.UtcNow;
 public SystemMetricsService(){_cpuCounter=new PerformanceCounter("Processor","% Processor Time","_Total");_=_cpuCounter.NextValue();var t=GetNetworkTotals();_lastReceived=t.received;_lastSent=t.sent;}
 public SystemSnapshot Read(){var m=new MemoryStatus();m.Length=(uint)Marshal.SizeOf<MemoryStatus>();GlobalMemoryStatusEx(ref m);var ds=DriveInfo.GetDrives().Where(d=>d.IsReady).ToList();long total=ds.Sum(d=>d.TotalSize),free=ds.Sum(d=>d.AvailableFreeSpace);var n=GetNetworkTotals();var now=DateTime.UtcNow;var seconds=Math.Max(.25,(now-_lastNetworkSample).TotalSeconds);double rx=Math.Max(0,n.received-_lastReceived)/seconds,tx=Math.Max(0,n.sent-_lastSent)/seconds;_lastReceived=n.received;_lastSent=n.sent;_lastNetworkSample=now;return new SystemSnapshot(Math.Clamp(_cpuCounter.NextValue(),0,100),m.TotalPhysical==0?0:100.0*(m.TotalPhysical-m.AvailablePhysical)/m.TotalPhysical,m.TotalPhysical,m.AvailablePhysical,total,free,rx,tx,Environment.MachineName,Environment.OSVersion.VersionString);}
 public static IReadOnlyList<DriveSnapshot> ReadDrives()=>DriveInfo.GetDrives().Where(d=>d.IsReady).Select(d=>new DriveSnapshot(d.Name,d.DriveFormat,d.TotalSize,d.AvailableFreeSpace)).ToList();
 private static (long received,long sent) GetNetworkTotals(){long rx=0,tx=0;foreach(var a in NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up)){try{var s=a.GetIPv4Statistics();rx+=s.BytesReceived;tx+=s.BytesSent;}catch{}}return(rx,tx);}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Auto)] private struct MemoryStatus{public uint Length,MemoryLoad;public ulong TotalPhysical,AvailablePhysical,TotalPageFile,AvailablePageFile,TotalVirtual,AvailableVirtual,AvailableExtendedVirtual;}
 [DllImport("kernel32.dll",CharSet=CharSet.Auto,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)] private static extern bool GlobalMemoryStatusEx(ref MemoryStatus buffer);
 public void Dispose()=>_cpuCounter.Dispose();
}
public sealed record SystemSnapshot(double CpuPercent,double MemoryPercent,ulong TotalMemory,ulong AvailableMemory,long TotalStorage,long FreeStorage,double ReceiveBytesPerSecond,double SendBytesPerSecond,string DeviceName,string OsVersion);
public sealed record DriveSnapshot(string Name,string Format,long TotalBytes,long FreeBytes);