using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data {
    public class AddData {
        //Atributes ---------------------------------------------------------------------
        ProductsAPI productsAPI = ProductsAPI.GetProductAPI();
        
        int productAmount;
        List<List<object>> productParameters;
        List<List<string>> categoriesSortedByProduct;
        HashSet<string> allCategories;
        bool allInformationAvalible;
        string mistakesInFile = "";

        //Constructor ---------------------------------------------------------------
        public AddData(string filepath) {
            ReadBulkData readBulkData = new ReadBulkData(filepath);

            productAmount = readBulkData.GetAmountOfProducts();
            categoriesSortedByProduct = readBulkData.GetCategoriesSortedByProduct();
            allCategories = readBulkData.GetAllCategories();
            productParameters = readBulkData.GetProductParameters();
            allInformationAvalible = readBulkData.GetAllInformationAvalible();
            mistakesInFile = string.Join("\n", readBulkData.GetMistakesInFile());
        }
        public AddData(List<object> productInfo, List<string> categories) {
            productParameters = new List<List<object>>();
            categoriesSortedByProduct = new List<List<string>>();
            allCategories = new HashSet<string>();
            
            productAmount = 1;
            productParameters.Add(productInfo);
            categoriesSortedByProduct.Add(categories);
            mistakesInFile = "You are only adding one product";

            foreach (var category in categories) {
                allCategories.Add(category);
            }

            if (productInfo.Count == 10) { allInformationAvalible = true; }
            else { allInformationAvalible = false; }
        }

        //Methodes -------------------------------------------------------------------------
        public async Task AddDataNow() {
            int SKU = await GetSKU();
            (Dictionary<string, int> categoriesInDatebase, HashSet<string> newCategories) = await GetCategories(allCategories);
            
            await AddProduct(productParameters);
            await AddCategory(newCategories);
            await AddTypes(SKU, categoriesSortedByProduct, categoriesInDatebase, productAmount);
        }
        public bool GetAllInformationAvalible() => allInformationAvalible;
        public int GetProductAmount() => productAmount;
        public string GetMistakesInFile() => mistakesInFile;
        public async Task<(Dictionary<string, int>, HashSet<string>)> GetCategories(HashSet<string> allCategories = null) {
                    //Makes a dictionary of all the category in the database (including the new categories), the key is the category and the id. Used when adding to the types table.
                    //It also makes a HashSet of the items that has to be added to the database. Used in AddCategory(newCategories) to add the categories to the database :D

                    HashSet<string> newCategories = new HashSet<string>();
                    Dictionary<string, int> categories = await productsAPI.GetCategories();

                    if (allCategories != null) {
                        foreach (string category in allCategories) {
                            bool containsCategory = categories.ContainsKey(category);
                            if (containsCategory == false) {
                                categories.Add(category, categories.Count + 1);
                                newCategories.Add(category);
                            }
                        }
                    }
                    return (categories, newCategories);
                }


        private async Task<int> GetSKU() {
            int lastSKU = await productsAPI.GetLastSKU() + 1;

            return lastSKU;
        }
        private async Task AddProduct(List<List<object>> allProductParameters) {
            //Adds one new product to the database
            if (allProductParameters.Count == 1) { await productsAPI.AddProduct(allProductParameters[0]); }
            
            //Adds multiple new products to the database
            else { await productsAPI.AddProducts(allProductParameters); }      
        }
        private async Task AddCategory(HashSet<string> newCategories) {
            //Adds one new categories to the database
            if (newCategories.Count == 1) { await productsAPI.AddCategory(newCategories.First()); }
            
            //Adds multiple new categories to the database
            else { await productsAPI.AddCategories(newCategories); }
        }
        private async Task AddTypes(int productSKU, List<List<string>> CategoriesSortedByProduct, Dictionary<string, int> categoriesInDatebase, int productAmount = 1) {
            List<(int, int)> links = new();
            
            for (int i = 0; i < productAmount; i++) {
                for (int j = 0; j < CategoriesSortedByProduct[i].Count; j++) {
                    links.Add((productSKU, categoriesInDatebase[CategoriesSortedByProduct[i][j]]));
                    //i is the product number, so 0 would be the first product from the document
                    //j is the category number for that specific product
                    //categories[2][0] would be "Monitor" for NewProducts.csv, because that is category number 0 for product number 2
                }
                productSKU++;
            }
            //Adds one new row in types
            if (links.Count == 1) { await productsAPI.AddType(links[0].Item1, links[0].Item2); }

            //Adds multiple new rows in types
            else { await productsAPI.AddTypes(links); }
        }
    }
}
