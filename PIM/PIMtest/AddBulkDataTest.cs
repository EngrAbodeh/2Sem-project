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
        public void ReadFile() {
            AddBulkData addBulkData = new AddBulkData("TestNewProducts.csv");
            List <Dictionary<string, object>> data = addBulkData.GetData();
            List<Dictionary<string, object>> categoryData = addBulkData.GetCategoryData();

            Assert.That(data[0]["@manufacturer"], Is.EqualTo("SteelSeries"));
            Assert.That(data[2]["@retail_price"], Is.EqualTo("700"));
            Assert.That(data[4]["@color"], Is.EqualTo("Black"));

            Assert.That(categoryData[0]["@category"], Is.EqualTo("Headset"));
        }
    }
}
