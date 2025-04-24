using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using PIM.Models;
using System.Collections;
using Tmds.DBus.Protocol;

namespace PIM.Data {
    public class AddBulkData {
        //Attributes-------------------------------------------------------------------------------
        List<Dictionary<string, object>> parameters = new List<Dictionary<string, object>>();
        List<Dictionary<string, object>> categoryData = new List<Dictionary<string, object>>();
        bool AllInformationAvalible = true;

        //Constructor------------------------------------------------------------------------------
        public AddBulkData(string filename) {
            //Adds File to the path, because the files are going to that folder
            ReadFile($"File\\{filename}");
            if (AllInformationAvalible == true) { //The products will only be added to the data base, if all the information is there
                //AddProductsToDatabase(); 
            }
        }

        //Methodes---------------------------------------------------------------------------------
        private void ReadFile(string filename) {
            //Find and open readable file
            string file = new FindPath(filename).GetPath();
            using StreamReader reader = new StreamReader(file);

            Dictionary<string, object> parametersProduct;
            Dictionary<string, object> parametersCategory;
            int produktNumber = 0;

            while (reader.EndOfStream == false) {
                produktNumber++;

                //Has to be initialized her so that a new is made for each line if the file
                parametersProduct = new Dictionary<string, object>();
                
                //Reads every line of the file and splits them at ;
                string line = reader.ReadLine();
                string[] lineSplit = new string[11];
                lineSplit = line.Split(";");

                try {
                    parametersProduct.Add("@name", lineSplit[0]);
                    parametersProduct.Add("@manufacturer", lineSplit[1]);
                    parametersProduct.Add("@retail_price", double.Parse(lineSplit[2]));
                    parametersProduct.Add("@sales_price_vat", double.Parse(lineSplit[3])); ;
                    parametersProduct.Add("@height", Int32.Parse(lineSplit[4]));
                    parametersProduct.Add("@width", Int32.Parse(lineSplit[5]));
                    parametersProduct.Add("@depth", Int32.Parse(lineSplit[6]));
                    parametersProduct.Add("@weight", double.Parse(lineSplit[7]));
                    parametersProduct.Add("@color", lineSplit[8]);
                    parametersProduct.Add("@long_descr", lineSplit[9]);
                    
                    parameters.Add(parametersProduct);

                    string categoryLine = lineSplit[10];

                    lineSplit = categoryLine.Split(",");

                    foreach (string category in lineSplit) {
                        parametersCategory = new Dictionary<string, object>();

                        parametersCategory.Add("@category", category);
                        categoryData.Add(parametersCategory);
                    }
                    
                }
                catch (FormatException) {
                    Console.WriteLine($"Product on line {produktNumber} has incorrect information");
                    AllInformationAvalible = false;
                }
                catch { 
                    Console.WriteLine($"Product on line {produktNumber} is missing information"); 
                    AllInformationAvalible = false;
                }
            }
            reader.Close();
        }
        //private void AddProductsToDatabase() {
        //    foreach(var dictionary in parameters) {
        //        AddBulkProductsQuery query = new AddBulkProductsQuery(dictionary);

        //        List<ProductDisplay> results = await connection.ExecuteQueryAsync<ProductDisplay>(query);
        //    }
        //}

        public List<Dictionary<string, object>> GetParameters() => parameters;
        public List<Dictionary<string, object>> GetCategoryData() => categoryData;
        public bool GetAllInformationAvalible() => AllInformationAvalible;
        public int GetAmountOfProducts() => parameters.Count();
    }
}
