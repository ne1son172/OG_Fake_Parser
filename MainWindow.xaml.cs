using Microsoft.Win32;
using OG_Fake_Parser.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace OG_Fake_Parser
{
    public partial class MainWindow : Window
    {
        public string lastDisplayText { get; set; }
        public string lastCopyText { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            this.Title = "OG Fake Parser - Author: Tonny Mikro";
        }

        private void BtnMdStats_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog mdDialog = new OpenFileDialog();
            mdDialog.Filter = "Markdown files (*.md)|*.md|All files (*.*)|*.*";
            if (mdDialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                textStatus.Text = "Parsing MD...";
                var mdStats = MdStatsParser.ParseMdFile(mdDialog.FileName);
                string mdDate = Path.GetFileNameWithoutExtension(mdDialog.FileName);
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string nbaPath = Path.Combine(desktop, mdDate + "_NBA.csv");
                string nutritionPath = Path.Combine(desktop, mdDate + "_Nutrition.csv");
                MdStatsParser.WriteNbaCsv(nbaPath, mdStats.NbaStats);
                MdStatsParser.WriteNutritionCsv(nutritionPath, mdStats.NutritionStats);
                textStatus.Text = "MD export complete";
                MessageBox.Show("MD CSVs created on Desktop:\n" + nbaPath + "\n" + nutritionPath, "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTogglStats_Click(object sender, RoutedEventArgs e)
        {
            // Open new dialog window for selecting toggl.csv
            OpenFileDialog togglDialog = new OpenFileDialog();
            togglDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (togglDialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                textStatus.Text = "Parsing Toggl...";
                
                List<TogglEntry> togglEntries = TogglStatsParser.ParseTogglCsv(togglDialog.FileName);                
                
                int week = 0;
                if (togglEntries.Count > 0)
                {
                    week = GetIsoWeekOfYear(togglEntries[0].StartDate);
                }
                
                string desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string outputPath = Path.Combine(desktopFolder, "W" + week.ToString("D2") + "_Toggl_Summary.csv");
                TogglStatsParser.WriteSummaryCsv(outputPath, togglEntries);
                
                textStatus.Text = "Toggl export complete";
                MessageBox.Show("Toggl CSV created on Desktop:\n" + outputPath, "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static int GetIsoWeekOfYear(DateTime time)
        {
            var day = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time,
                System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        private void YesterdayNba_Click(object sender, RoutedEventArgs e)
        {
            string file = GetYesterdayFile();
            var nba = MdStatsParser.ParseMdFile(file);
            //string text = FormatNba(nba.NbaStats);
            BuildNbaOutput(nba.NbaStats);
            //ShowPreview(text);
        }

        private void YesterdayNutrition_Click(object sender, RoutedEventArgs e)
        {
            string file = GetYesterdayFile();
            var nut = MdStatsParser.ParseMdFile(file);
            //string text = FormatNutrition(nut.NutritionStats);            
            BuildNutritionOutput(nut.NutritionStats);
            //ShowPreview(text);
        }

        private string GetYesterdayFile()
        {
            string root = @"F:\Mamba_9\02 Areas\_Diary\Daily Notes";
            string day = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
            return Path.Combine(root, $"{day}.md");
        }

        //private string FormatNba(Dictionary<string, double> stats)
        //{
        //    StringBuilder sb = new StringBuilder();            
            
        //    foreach (var kv in stats)
        //        sb.AppendLine($"{kv.Value}");

        //    return sb.ToString();
        //}

        private void BuildNbaOutput(Dictionary<string, double> stats)
        {
            StringBuilder display = new StringBuilder();
            StringBuilder copy = new StringBuilder();

            foreach (var kv in stats)
            {
                display.AppendLine($"{kv.Key}: {kv.Value}");
                copy.AppendLine(kv.Value.ToString());
            }

            lastDisplayText = display.ToString();
            lastCopyText = copy.ToString();

            PreviewBox.Text = lastDisplayText;
            HiddenCopyBox.Text = lastCopyText;

            HiddenCopyBox.SelectAll();
            HiddenCopyBox.Copy();
        }


        //private string FormatNutrition(Dictionary<string, double> stats)
        //{
        //    StringBuilder sb = new StringBuilder();            

        //    foreach (var kv in stats)
        //        sb.AppendLine($"{kv.Value}");

        //    return sb.ToString();
        //}

        private void BuildNutritionOutput(Dictionary<string, double> stats)
        {
            StringBuilder display = new StringBuilder();
            StringBuilder copy = new StringBuilder();

            foreach (var kv in stats)
            {
                display.AppendLine($"{kv.Key}: {kv.Value}");
                copy.AppendLine(kv.Value.ToString());
            }

            lastDisplayText = display.ToString();
            lastCopyText = copy.ToString();

            PreviewBox.Text = lastDisplayText;
            HiddenCopyBox.Text = lastCopyText;

            HiddenCopyBox.SelectAll();
            HiddenCopyBox.Copy();
        }

        private void ShowPreview(string text)
        {
            //PreviewBox.Text = text;
            //PreviewBox.Focus();
            //PreviewBox.SelectAll();                                

        }


    }
}
