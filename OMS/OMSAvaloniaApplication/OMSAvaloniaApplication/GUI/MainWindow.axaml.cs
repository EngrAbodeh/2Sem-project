using Avalonia.Controls;
using OMSAvaloniaApplication;

namespace OMSAvaloniaApplication.GUI
{

    public partial class MainWindow : Window
    {
        private Process.Process process_instance;
        private Access.Access access_instance;

        public MainWindow()
        {
            InitializeComponent();

            // . 
            process_instance = Process.Process.GetInstance();

            // . 
            access_instance = Access.Access.GetInstance();
        }



    }

}