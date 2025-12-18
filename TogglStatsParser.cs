using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OG_Fake_Parser.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;


namespace OG_Fake_Parser
{
    public static class TogglStatsParser
    {
        public static Dictionary<string, double> ParseTogglCsv(string filePath)
        {
            // Result dictionary
            Dictionary<string, double> projectDurations = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            try
            {
                // Detect delimiter
                var firstLine = File.ReadLines(filePath).FirstOrDefault() ?? "";
                var delimiter = firstLine.Contains(';') ? ";" : ",";

                // Configure CSV reading
                CsvConfiguration csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = delimiter,
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    BadDataFound = null
                };

                using (var reader = new StreamReader(filePath))
                using (var csv = new CsvReader(reader, csvConfig))
                {
                    var csvRecords = csv.GetRecords<dynamic>().ToList();
                    List<TogglEntry> togglEntriesList = new List<TogglEntry>();

                    foreach (var currentRecord in csvRecords)
                    {
                        var dict = (IDictionary<string, object>)currentRecord;

                        DateTime.TryParse(dict["Start date"]?.ToString(), out var start);
                        DateTime.TryParse(dict["End date"]?.ToString(), out var end);
                        TimeSpan duration = TimeSpan.Zero;
                        TimeSpan.TryParse(dict["Duration"]?.ToString(), out duration);

                        // I NEED ALSO START TIME END END TIME
                        // ALSO THERE IS A POSIBILLITY TO PARSE TAGS
                        togglEntriesList.Add(new TogglEntry
                        {
                            Description = dict["Description"]?.ToString(),
                            Project = dict["Project"]?.ToString(),
                            StartDate = start,
                            EndDate = end,
                            Duration = duration
                        });

                    }
                }

                return projectDurations;
            }
            catch (Exception ex)
            {
                //textStatus.Text = ex.Message;
                return new Dictionary<string, double>();
            }
        }


        public static void WriteSummaryCsv(string path, List<TogglEntry> entries)
        {
            Dictionary<string, double> dict = new Dictionary<string, double>();
            foreach (var eee in entries)
            {
                var key = string.IsNullOrEmpty(eee.Project) ? "No Project" : eee.Project;
                if (!dict.ContainsKey(key))
                {
                    dict[key] = 0.0;
                }
                dict[key] += eee.Duration.TotalHours;
            }

            using (var sw = new StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                sw.WriteLine("Project;Total Hours");
                foreach (var kv in dict.OrderByDescending(xxx => xxx.Value))
                {
                    sw.WriteLine(kv.Key + ";" + Math.Round(kv.Value,2).ToString(System.Globalization.CultureInfo.CurrentCulture));
                }
            }
        }
        
    }
}
