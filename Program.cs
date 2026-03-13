using System;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.Write("Introduce el artista: ");
        string artist = Console.ReadLine();

        Console.Write("Introduce la canción: ");
        string song = Console.ReadLine();

        OpenYoutube(artist, song);

        Console.WriteLine("Preparando karaoke...");
        Thread.Sleep(3000);

        string query = $"{artist} {song}";
        string url = $"https://lrclib.net/api/search?q={Uri.EscapeDataString(query)}";

        HttpClient client = new HttpClient();

        try
        {
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Error HTTP: " + response.StatusCode);
                return;
            }

            string json = response.Content.ReadAsStringAsync().Result;
            JsonDocument doc = JsonDocument.Parse(json);

            var root = doc.RootElement;

            if (root.GetArrayLength() == 0)
            {
                Console.WriteLine("No se encontró la canción.");
                return;
            }

            var songData = root[0];

            if (songData.TryGetProperty("syncedLyrics", out JsonElement synced))
            {
                string syncedLyrics = synced.GetString();

                var lyricsList = ParseSyncedLyrics(syncedLyrics);

                SimulateSong(lyricsList);
            }
            else
            {
                Console.WriteLine("No hay letras sincronizadas.");
                string lyrics = songData.GetProperty("plainLyrics").GetString();
                Console.WriteLine(lyrics);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void OpenYoutube(string artist, string song)
    {
        string apiKey = "AIzaSyAKe2xZX6yoIQnHijT-yyPQSDd2hGNynhA";

        string query = $"{artist} {song} official";

        string url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={Uri.EscapeDataString(query)}&type=video&maxResults=1&key={apiKey}";

        HttpClient client = new HttpClient();

        try
        {
            string json = client.GetStringAsync(url).Result;

            JsonDocument doc = JsonDocument.Parse(json);

            string videoId = doc.RootElement
                .GetProperty("items")[0]
                .GetProperty("id")
                .GetProperty("videoId")
                .GetString();

            string videoUrl = $"https://www.youtube.com/watch?v={videoId}&t=0s";

            Process.Start(new ProcessStartInfo(videoUrl) { UseShellExecute = true });

            Console.WriteLine("Abriendo video oficial...");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error abriendo YouTube: " + ex.Message);
        }
    }

   static List<(int time, string line)> ParseSyncedLyrics(string lyrics)
{
    var list = new List<(int, string)>();
    var lines = lyrics.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    foreach (var l in lines)
    {
        if (l.StartsWith("[") && l.Contains("]"))
        {
            // tiempo del texto 
            int closingBracketIndex = l.IndexOf(']');
            string timePart = l.Substring(1, closingBracketIndex - 1); 
            string textPart = l.Substring(closingBracketIndex + 1).Trim(); // Extrae "El texto de la canción"

            // 2.  minutos y segundos  ':'
            string[] timeComponents = timePart.Split(':');
            if (timeComponents.Length >= 2)
            {
                int minutes = int.Parse(timeComponents[0]);
                
            
                double seconds = double.Parse(timeComponents[1], System.Globalization.CultureInfo.InvariantCulture);

                int totalSeconds = (minutes * 60) + (int)seconds;

                list.Add((totalSeconds, textPart));
            }
        }
    }
    return list;
}
//timing de la cancion//
    static void SimulateSong(List<(int time, string line)> lyrics)
    {
        var startTime = DateTime.Now;
        int index = 0;

        while (index < lyrics.Count)
        {
            int elapsed = (int)(DateTime.Now - startTime).TotalSeconds;

            while (index < lyrics.Count && lyrics[index].time <= elapsed)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(lyrics[index].line);
                Console.ResetColor();

                index++;
            }

            Thread.Sleep(400);
        }

        Console.WriteLine("\nFin de la canción.");
    }
}