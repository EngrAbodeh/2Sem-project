using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PIM.Data {
    public class AddBulkData {
        string file;
        Dictionary<string, object?> parameters;
        public AddBulkData() {
            
        }

        public List<string> ReadFile(string filename) {
            file = new FindPath(filename).GetPath();
            using StreamReader reader = new StreamReader(file);

            Dictionary<string, object> parametersProduct = new Dictionary<string, object>();
            List<string> parametersCategory = new List<string>();

            while (reader.EndOfStream == false) {

                string line = reader.ReadLine();

                string[] lineSplit = new string[11];

                lineSplit = line.Split(";");
                
                parameters.Add("@name", lineSplit[0]);
                parameters.Add("@manufacturer", lineSplit[1]);
                parameters.Add("@retail_price", lineSplit[2]);
                parameters.Add("@sales_price_vat", lineSplit[3]);
                parameters.Add("@name", lineSplit[4]);
                parameters.Add("@height", lineSplit[5]);
                parameters.Add("@width", lineSplit[6]);
                parameters.Add("@depth", lineSplit[7]);
                parameters.Add("@weight", lineSplit[8]);
                parameters.Add("@color", lineSplit[9]);
                parameters.Add("@long_descr", lineSplit[10]);

                string categoryLine = lineSplit[11];

                lineSplit = categoryLine.Split(",");

                foreach(string category in lineSplit) {
                    parametersCategory.Add(lineSplit[category]);
                }
                

            }
            reader.Close();
            return products;
        }
    }
}
