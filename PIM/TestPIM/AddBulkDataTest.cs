namespace PIM.Data.Tests;
    [TestClass]
public sealed class AddBulkDataTest {
    
    [TestMethod]
    public void ReadFileTest() {
        AddBulkData test = new AddBulkData();

        test.ReadFile("TestNewProducts.csv");


    }
}
