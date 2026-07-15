using Microsoft.Extensions.DependencyInjection;

namespace EJERCICIO5_3196324
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new EjemploController();
        }
    }
}