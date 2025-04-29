using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using NUnit.Framework;
using PIM.Data;

namespace PIMtest {
    [TestFixture]
    internal class AddBulkDataTest {
        [Test]
        public void ReadFileTest() {
            string path = new FindPath("File\\TestNewProducts.csv").GetPath();
            AddBulkData addBulkData = new AddBulkData(path);

            List <Dictionary<string, object>> data = addBulkData.GetProductParameters();
            List<List<string>> categoryData = addBulkData.GetCategoriesSortedByProduct();

            Assert.That(data[0]["@manufacturer"], Is.EqualTo("SteelSeries"));
            Assert.That(data[2]["@retail_price"], Is.EqualTo(700));
            Assert.That(data[4]["@color"], Is.EqualTo("Black"));

            Assert.That(categoryData[0][0], Is.EqualTo("Headset"));
        }

        [Test]
        public void AllInformationAvalibleTest() {
            string path = new FindPath("File\\TestNewProducts.csv").GetPath();
            AddBulkData addBulkData = new AddBulkData(path);

            Assert.That(addBulkData.GetAllInformationAvalible, Is.EqualTo(false));
        }
    }
}
