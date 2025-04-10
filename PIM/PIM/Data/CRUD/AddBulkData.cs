using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PIM.Data {
    public class AddBulkData {
        string file;

        List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
        List<string> parametersCategory = new List<string>();


        public AddBulkData() {

        }

        public void ReadFile(string filename) {
            file = new FindPath(filename).GetPath();
            using StreamReader reader = new StreamReader(file);

            Dictionary<string, object> parametersProduct;

            while (reader.EndOfStream == false) {

                parametersProduct = new Dictionary<string, object>();

                string line = reader.ReadLine();

                string[] lineSplit = new string[11];

                lineSplit = line.Split(";");

                parametersProduct.Add("@name", lineSplit[0]);
                parametersProduct.Add("@manufacturer", lineSplit[1]);
                parametersProduct.Add("@retail_price", lineSplit[2]);
                parametersProduct.Add("@sales_price_vat", lineSplit[3]); ;
                parametersProduct.Add("@height", lineSplit[4]);
                parametersProduct.Add("@width", lineSplit[5]);
                parametersProduct.Add("@depth", lineSplit[6]);
                parametersProduct.Add("@weight", lineSplit[7]);
                parametersProduct.Add("@color", lineSplit[8]);
                parametersProduct.Add("@long_descr", lineSplit[9]);

                data.Add(parametersProduct);

                //string categoryLine = lineSplit[10];

                //lineSplit = categoryLine.Split(",");

                //foreach (string category in lineSplit) {
                //    parametersCategory.Add(category);
                //}


            }
            reader.Close();
        }

        public List<Dictionary<string, object>> GetData() => data;
    }
}
