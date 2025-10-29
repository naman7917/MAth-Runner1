using System.IO;
using UnityEngine;

public static class Analytics
{
    static string csvPath = Path.Combine(Application.persistentDataPath, "gbl_analytics.csv");
    static bool headerWritten = false;

    public static void LogEvent(string eventType, string payload)
    {
        try
        {
            if (!headerWritten)
            {
                File.AppendAllText(csvPath, "timestamp,eventType,payload\n");
                headerWritten = true;
            }
            string line = System.DateTime.UtcNow.ToString("o") + "," + Escape(eventType) + "," + Escape(payload) + "\n";
            File.AppendAllText(csvPath, line);
            Debug.Log($"Analytics: {eventType} | {payload}");
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("Analytics log failed: " + ex.Message);
        }
    }

    static string Escape(string s)
    {
        if (s == null) return "";
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
}
