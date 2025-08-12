using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public class CsvService
    {
        public ObservableCollection<CsvData> LoadCsvData(string filePath)
        {
            var data = new ObservableCollection<CsvData>();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|", // Set the delimiter to |
                                 //HeaderValidated = null,
                BadDataFound = context =>
                {
                    Debug.WriteLine($"Bad data found on row {context.RawRecord}");
                }
            };

            try
            {
                using (var reader = new StreamReader(filePath))
                using (var csv = new CsvReader(reader, config))
                {
                    var records = csv.GetRecords<CsvData>();
                    foreach (var record in records)
                    {
                        data.Add(record);
                    }
                }

                // Sort the data alphabetically by a property, e.g., Name
                var sortedData = new ObservableCollection<CsvData>(data.OrderBy(d => d.Column1));
                return sortedData;
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"An IO error occurred: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An error occurred: {ex.Message}");
            }

            return data;
        }
        public void AddCsvData(string filePath, CsvData newData)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|", // Set the delimiter to |
            };

            try
            {
                using (var writer = new StreamWriter(filePath, append: true))
                using (var csv = new CsvWriter(writer, config))
                {
                    csv.WriteRecord(newData);
                    writer.WriteLine(); // Ensure the new record is on a new line
                }
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"An IO error occurred: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
