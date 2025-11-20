using System.Windows;
using ToDoApp;

namespace ToDoApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ToDoDbContext.Initialize();
        }
    }

}
