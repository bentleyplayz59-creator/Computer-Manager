using Microsoft.Win32;
namespace ComputerManager.Services;
public sealed record StartupEntry(string Name,string Command,string Source);
public static class StartupService
{
 public static IReadOnlyList<StartupEntry> ReadEntries(){var e=new List<StartupEntry>();ReadKey(Registry.CurrentUser,@"Software\Microsoft\Windows\CurrentVersion\Run","Current user",e);ReadKey(Registry.LocalMachine,@"Software\Microsoft\Windows\CurrentVersion\Run","All users",e);ReadKey(Registry.LocalMachine,@"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run","All users (32-bit)",e);return e.OrderBy(x=>x.Name,StringComparer.OrdinalIgnoreCase).ToList();}
 private static void ReadKey(RegistryKey root,string path,string source,List<StartupEntry> entries){try{using var key=root.OpenSubKey(path,writable:false);if(key is null)return;foreach(var name in key.GetValueNames())entries.Add(new StartupEntry(name,key.GetValue(name)?.ToString()??"",source));}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}}
}