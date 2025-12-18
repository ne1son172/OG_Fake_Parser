using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OG_Fake_Parser.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Windows;


namespace OG_Fake_Parser
{
    public static class TogglStatsParser
    {
        public static Dictionary<string, double> ParseTogglCsv(string filePath)
        {
            // Result dictionary
            Dictionary<string, double> resultDictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            try
            {
                // Detect delimiter (; || ,)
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

                // Reading CSV
                using (StreamReader streamReader = new StreamReader(filePath))
                using (CsvReader csvReader = new CsvReader(streamReader, csvConfig))
                {
                    var csvRecords = csvReader.GetRecords<dynamic>().ToList();
                    List<TogglEntry> togglEntriesList = new List<TogglEntry>();

                    foreach (var currentRecord in csvRecords)
                    {
                        var tempDict = (IDictionary<string, object>)currentRecord;                                               

                        DateTime.TryParse(tempDict["Start date"]?.ToString(), out var startDate);
                        DateTime.TryParse(tempDict["Start time"]?.ToString(), out var startTime);
                        DateTime.TryParse(tempDict["End date"]?.ToString(), out var endDate);
                        DateTime.TryParse(tempDict["End time"]?.ToString(), out var endTime);
                        TimeSpan duration = TimeSpan.Zero;
                        TimeSpan.TryParse(tempDict["Duration"]?.ToString(), out duration);
                        
                        togglEntriesList.Add(new TogglEntry
                        {                                                   
                            Project = tempDict["Project"]?.ToString(),
                            Description = tempDict["Description"]?.ToString(),
                            StartDate = startDate,
                            StartTime = startTime,
                            EndDate = endDate,
                            EndTime = endTime,
                            Duration = duration,
                            Tag = tempDict["Tags"]?.ToString()
                        });

                    }
                }

                return resultDictionary;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
