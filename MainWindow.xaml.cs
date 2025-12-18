using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using OG_Fake_Parser.Models;

namespace OG_Fake_Parser
{
    public partial class MainWindow : Window
    {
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
    }
}
