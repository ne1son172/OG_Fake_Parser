using CsvHelper;
using CsvHelper.Configuration;
using OG_Fake_Parser.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;


namespace OG_Fake_Parser
{
    public static class TogglStatsParser
    {
        public static List<TogglEntry> ParseTogglCsv(string filePath)
        {
            // I THINK I DONT NEED THAT
            //// Result dictionary
            //Dictionary<string, double> resultDictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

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
                List<TogglEntry> togglEntriesList = new List<TogglEntry>();
                using (StreamReader streamReader = new StreamReader(filePath))
                using (CsvReader csvReader = new CsvReader(streamReader, csvConfig))
                {
                    var csvRecords = csvReader.GetRecords<dynamic>().ToList();                    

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

                return togglEntriesList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public static void WriteSummaryCsv(string path, List<TogglEntry> inputEntries)
        {
            Dictionary<string, double> tempDict = new Dictionary<string, double>();

            foreach (TogglEntry currentToggleEntry in inputEntries)
            {
                string projectName = string.IsNullOrWhiteSpace(currentToggleEntry.Project)
                    ? "No Project"
                    : currentToggleEntry.Project;

                if (!tempDict.ContainsKey(projectName))
                {
                    tempDict[projectName] = 0.0;
                }

                tempDict[projectName] += currentToggleEntry.Duration.TotalHours;
            }

            List<string> togglsProjectCats = new List<string>
                {
                    "Chores_Clean",                    
                    "Chores_Misc",
                    "CultRest_Cartoons",
                    "CultRest_Cinema",
                    "CultRest_Concert",
                    "CultRest_Gallery",
                    "CultRest_Movie@Home",
                    "CultRest_NBA",
                    "CultRest_Series",
                    "CultRest_Stand-Up",
                    "CultRest_YouTube",
                    "Gaming_Nintendo",
                    "Gaming_PC",
                    "Gaming_PlayStation",
                    "Health_Basic",
                    "Health_Bike",                    
                    "Health_Run",
                    "Health_Walking",
                    "Job_Leo812",
                    "Job_On.The.Run",
                    "Linguistics",
                    "Music_FLS",
                    "Music_M.I.Play",
                    "Reading_CBR",
                    "Reading_Print",
                    "System_PARA/Obsidian",                    
                    "System_Road"
                };

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Project;Duration");

            foreach (string projectCat in togglsProjectCats)
            {
                double projectCatDuration = tempDict.ContainsKey(projectCat)
                    ? tempDict[projectCat]
                    : 0.0;

                stringBuilder.AppendLine(
                    $"{projectCat};{Math.Round(projectCatDuration, 2)}"
                );
            }

            File.WriteAllText(path, stringBuilder.ToString(), Encoding.UTF8);
        }

        public static void WriteSummaryCsv_oldYear_2025_edition(string path, List<TogglEntry> inputEntries)
        {
            Dictionary<string, double> tempDict = new Dictionary<string, double>();

            foreach (TogglEntry currentToggleEntry in inputEntries)
            {
                string projectName = string.IsNullOrWhiteSpace(currentToggleEntry.Project)
                    ? "No Project"
                    : currentToggleEntry.Project;

                if (!tempDict.ContainsKey(projectName))
                {
                    tempDict[projectName] = 0.0;
                }

                tempDict[projectName] += currentToggleEntry.Duration.TotalHours;
            }

            List<string> togglsProjectCats = new List<string>
                {
                    "Chores_Clean",
                    "Chores_Cook",
                    "Chores_Misc",
                    "CultRest_Cartoons",
                    "CultRest_Cinema",
                    "CultRest_Concert",
                    "CultRest_Galery",
                    "CultRest_Movie@Home",
                    "CultRest_NBA",
                    "CultRest_Series+SU",
                    "CultRest_YT",
                    "Gaming_Nin",
                    "Gaming_PC",
                    "Gaming_PS4",
                    "Health_Basic",
                    "Health_Bike",
                    "Health_Meditation",
                    "Health_Run",
                    "Health_Silent.Walking",
                    "Job_Leo812",
                    "Job_On.The.Run",
                    "Lang_Deu",
                    "Lang_Lat",
                    "Lang_Pol",
                    "Lang_Prog",
                    "Lang_Spa",
                    "Music_FLS",
                    "Music_M.I.Play",
                    "Reading_CBR",
                    "Reading_Print",
                    "System_PARA/Obsidian",
                    "System_Planning",
                    "System_Road"
                };

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Project;Duration");

            foreach (string projectCat in togglsProjectCats)
            {
                double projectCatDuration = tempDict.ContainsKey(projectCat)
                    ? tempDict[projectCat]
                    : 0.0;

                stringBuilder.AppendLine(
                    $"{projectCat};{Math.Round(projectCatDuration, 2)}"
                );
            }

            File.WriteAllText(path, stringBuilder.ToString(), Encoding.UTF8);
        }           


    }
}
