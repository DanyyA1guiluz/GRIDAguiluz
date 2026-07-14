using Microsoft.Extensions.DependencyInjection;

namespace GRIDAguiluz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploGrid();
        }

       
    }
}