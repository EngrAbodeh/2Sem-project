using Avalonia.Controls;
using OMS;
using PIM;
using PIM.Data;

namespace OMS.GUI
{

    public partial class MainWindow : Window
    {
        private Process.Process process_instance;

        private ProductsAPI productsAPI;

        private readonly string connString = "Host=localhost;Port=5432;Database=oms;Username=postgres;Password=1234";

        public MainWindow()
        {
            InitializeComponent();


            // . 
            process_instance = Process.Process.GetInstance(connString);

            productsAPI = ProductsAPI.GetProductAPI();

            DatabaseConnection? connection = new DatabaseConnection(connString);

            connection.StartAsync(); 
            
            productsAPI.SetConnection(connection);


        }



    }

}