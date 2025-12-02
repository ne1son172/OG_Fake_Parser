using OG_Fake_Parser.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Shapes;

namespace OG_Fake_Parser
{
    public static class MdStatsParser
    {
        public static MdStats ParseMdFile(string path)
        {
            MdStats result = new MdStats();
            string[] mdLines = File.ReadAllLines(path);

            Dictionary<string, string> nbaMap = new Dictionary<string, string> {
                {"Pts","Points"},
                {"Ast","Assists"},
                {"Reb","Rebounds"},
                {"HAst","Hockey Assists"},
                {"Scr","Screen Assists"},
                {"Blk","Blocks"},
                {"Stl","Steals"},
                {"TO","Timeouts"},
                {"TuOv","Turn Overs"},         
                {"Foul","Fouls"}
            };

            // What does it do?            
            foreach (var kv in nbaMap)
            {
                result.NbaStats[kv.Value] = 0.0;
            }

            string[] nutritionCats = new string[] {
                "Brei",
                "Eier",
                "Gemüse",
                "Früchte und Beeren",
                "Milch und Käse",
                "Fleisch",
                "Geflügel",
                "Fisch",
                "Nüsse",
                "Fastfood",
                "Sußigkeiten",
                "Mehlprodukte",
                "Konserven und Halbfertigprodukte",
                "Alkohol",
                "Getränke",
                "Wasser"
            };

            foreach (string nut in nutritionCats)
            {
                result.NutritionStats[nut + " (g)"] = 0.0;
            }

            // What does it do?            
            string content = "";
            foreach (string mdLine in mdLines)
            {
                if (mdLine.Contains("[x]"))
                {
                    //content = string.Join("\n", mdLine);

                    content += mdLine + "\n";
                }
            }           
                        
            foreach (var kv in nbaMap)
            {
                string nbaShortName = kv.Key;
                string nbaDisplayName = kv.Value;
                Regex nbaRegex = new Regex(@"\b" + Regex.Escape(nbaShortName) + @"\b[^\d]*(\d+)"/*, RegexOptions.IgnoreCase*/);
                Regex nbaRegex1 = new Regex(@"^- \[x\].*?\b" + Regex.Escape(nbaShortName) + @"\b[^\d]*(\d+)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

                MatchCollection nbaMatcheCollection = nbaRegex.Matches(content);
                double sum = 0.0;
                foreach (Match currentMatch in nbaMatcheCollection)
                {
                    double resultToWrite = 0;
                    double.TryParse(currentMatch.Groups[1].Value, out resultToWrite);
                    sum += resultToWrite;
                }
                result.NbaStats[nbaDisplayName] = sum;
            }

            // Working with Nutrition stats, I guess
            bool inBlock = false;
            foreach (string line in mdLines)
            {
                // How is it working?
                // I think I can change to while cycle
                // BUT do I need to do that, though?
                if (!inBlock)
                {
                    if (line.IndexOf("# Дневник питания", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        inBlock = true;
                    }
                    continue;
                }
                if (line.Trim().StartsWith("#"))
                {
                    break;
                }
                                
                // How is it working?
                foreach (string nutCat in nutritionCats)
                {
                    string regexPattern = @"\[\s*.\s*\]\s*" + Regex.Escape(nutCat) + @"\s+\(g\)\s*:\s*(\d+)?";
                    Regex currentRegex = new Regex(regexPattern);
                    Match currentMatch = currentRegex.Match(line);
                    if (currentMatch.Success)
                    {
                        double resultToWrite = 0;
                        double.TryParse(currentMatch.Groups[1].Value, out resultToWrite);
                        result.NutritionStats[nutCat + " (g)"] += resultToWrite;
                    }
                }
                
                //// I think I need separate regex for Wasser because there is no Masse part in it
                //var rxW = new Regex(@"\[\s*.\s*\]\s*Wasser\s*\(g\)\s*:\s*(\d+)?");
                //var mw = rxW.Match(line);
                //if (mw.Success)
                //{
                //    double v = 0;
                //    double.TryParse(mw.Groups[1].Value, out v);
                //    result.NutritionStats["Wasser (g)"] += v;
                //}
            }

            return result;
        }

        public static void WriteNbaCsv(string path, Dictionary<string,double> stats)
        {
            using (var sw = new StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                sw.WriteLine("Stat;Value");
                foreach (var kv in stats)
                {
                    sw.WriteLine(kv.Key + ";" + Math.Round(kv.Value,2).ToString(System.Globalization.CultureInfo.CurrentCulture));
                }
            }
        }

        public static void WriteNutritionCsv(string path, Dictionary<string,double> stats)
        {            
            List<string> nutritionCats = new List<string> {
                "Brei (g)",
                "Eier (g)",
                "Gemüse (g)",
                "Früchte und Beeren (g)",
                "Milch und Käse (g)",
                "Fleisch (g)",
                "Geflügel (g)",
                "Fisch (g)",
                "Nüsse (g)",
                "Fastfood (g)",
                "Sußigkeiten (g)",
                "Mehlprodukte (g)",
                "Konserven und Halbfertigprodukte (g)",
                "Alkohol (g)",
                "Getränke (g)",
                "Wasser (g)"
            };

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Category;Value");

            foreach (string nutCat in nutritionCats)
            {
                double nutCatMasse = stats.ContainsKey(nutCat) ? stats[nutCat] : 0;
                stringBuilder.AppendLine($"{nutCat};{nutCatMasse}");
            }

            File.WriteAllText(path, stringBuilder.ToString(), Encoding.UTF8);           

        }
    }
}
