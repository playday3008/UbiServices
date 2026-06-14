using System;
using System.IO;
using System.Text.Json;

namespace UbiServices
{
    internal class InternalEx
    {
        public static void WriteEx(Exception ex)
        {
            string ToWrite = "\n";
            ToWrite += DateTime.UtcNow.ToString("yyyy.MM.dd hh:mm:ss") + " (UTC) | " + DateTime.Now.ToString("yyyy.MM.dd hh:mm:ss") + " (LOCAL)";
            ToWrite += $"\nMethod: {(ex.TargetSite == null ? string.Empty : ex.TargetSite.Name)}";
            ToWrite += $"\nInner: {ex.InnerException}";
            ToWrite += $"\nStackTrace: {ex.StackTrace}";
            ToWrite += $"\nMessage: {ex.Message}";
            ToWrite += $"\nSource: {ex.Source}";
            ToWrite += $"\nHResult: {ex.HResult}";
            ToWrite += $"\nHelpLink: {ex.HelpLink}"; 
            try
            {
                ToWrite += $"\nTargetSite: {JsonSerializer.Serialize(ex.TargetSite)}";
                ToWrite += $"\nData: {JsonSerializer.Serialize(ex.Data)}";
            }
            catch
            {
                ToWrite += $"\nData: {JsonSerializer.Serialize(ex.Data)}";
            }
            File.AppendAllText("UbiServices_Ex.txt", ToWrite);
        }
    }
}
