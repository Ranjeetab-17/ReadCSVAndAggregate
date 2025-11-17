using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CodingTest
{
    public class LookupCSVRow
    {
        public void LookupRow(string postalCode)
        {
            // Implementation goes 

            string filePath = "C:\\Interview\\CodingTest\\pp-monthly-update-new-version.csv";

            using (var fileStream = File.OpenRead(filePath))
            {
                List<CSV_Output> cSV_Outputs = new List<CSV_Output>();

                var resuilt = GetCSVOutputs(fileStream, postalCode).GroupBy(s => s.Prefix)
                    .Select(g => new
                    {
                        PrefixCode = g.Key,
                        Total = g.Average(x => x.AmountPaid)
                    }).FirstOrDefault();

                Console.WriteLine($"Prefix Code : {resuilt?.PrefixCode} , AverageAmount :{Convert.ToInt32(resuilt?.Total)}");
                Console.ReadLine();
            }

        }

        public List<CSV_Output> GetCSVOutputs(Stream stream, string postCode, char delimeter = ',')
        {
            List<CSV_Output> cSV_Outputs = new List<CSV_Output>();

            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {

                    var data = line.ToGetValue(3).Split(' ')[0];

                    if (data == postCode)
                    {
                        cSV_Outputs.Add(
                            new CSV_Output
                            {
                                AmountPaid = int.Parse(line.ToGetValue(1)),
                                Prefix = data
                            });
                    }
                }
            }

            return cSV_Outputs;
        }
    }
}
