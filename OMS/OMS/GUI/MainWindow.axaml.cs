using Avalonia.Controls;
using OMS.Process;

namespace OMSAvaloniaApplication.GUI
{
    public partial class MainWindow : Window
    {
        private Process process_instance;
            public MainWindow()
            {
                InitializeComponent();

                // . 
                process_instance = Process.GetInstance();
            }



    }

}