using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using NUnit.Framework;
using PIM.Data;
using System.Reflection;

namespace PIMtest {
    [TestFixture]
    internal class AddBulkDataTest {
        [Test]
        public void ReadFileTest() {
            string pathNoMistake = new FindPath("File\\TestNewProducts.csv").GetPath();
            AddBulkData noMistakes = new AddBulkData(pathNoMistake);

            List <Dictionary<string, object>> data = noMistakes.GetProductParameters();
            List<List<string>> categoryData = noMistakes.GetCategoriesSortedByProduct();

            Assert.That(data[0]["@manufacturer"], Is.EqualTo("SteelSeries"));
            Assert.That(data[2]["@retail_price"], Is.EqualTo(700));
            Assert.That(data[4]["@color"], Is.EqualTo("Black"));

            Assert.That(categoryData[0][0], Is.EqualTo("Headset"));
            Assert.That(categoryData[2][2], Is.EqualTo("Work"));
            Assert.That(categoryData[4][1], Is.EqualTo("Gaming"));
        }

        [Test]
        public void AllInformationAvalibleTest() {
            string pathNoMistake = new FindPath("File\\TestNewProducts.csv").GetPath();
            AddBulkData noMistakes = new AddBulkData(pathNoMistake);

            Assert.That(noMistakes.GetAllInformationAvalible, Is.EqualTo(true));

            string pathWithMistake = new FindPath("File\\TestNewProductsWithMistakes.csv").GetPath();
            AddBulkData WithMistakes = new AddBulkData(pathWithMistake);

            Assert.That(WithMistakes.GetAllInformationAvalible, Is.EqualTo(false));
        }

        [Test]
        public void GetAmountOfProductsTest() {
            string pathNoMistake = new FindPath("File\\TestNewProducts.csv").GetPath();
            AddBulkData noMistakes = new AddBulkData(pathNoMistake);

            Assert.That(noMistakes.GetAmountOfProducts, Is.EqualTo(6));
        }

        [Test]
        public void GetMistakesInFileTest() {
            string pathWithMistake = new FindPath("File\\TestNewProductsWithMistakes.csv").GetPath();
            AddBulkData WithMistakes = new AddBulkData(pathWithMistake);

            Assert.That(WithMistakes.GetMistakesInFile()[0], Is.EqualTo("Line 1 is missing information"));
            Assert.That(WithMistakes.GetMistakesInFile()[1], Is.EqualTo("Line 2 has incorrect information"));
            Assert.That(WithMistakes.GetMistakesInFile()[2], Is.EqualTo("Line 6 is missing information"));
        }
    }
}
