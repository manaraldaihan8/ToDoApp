using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ToDoApp;
using System.Linq;

namespace ToDoApp
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            TaskList.ItemsSource = null;
            TaskList.ItemsSource = ToDoDbContext.Instance.GetAllTasks();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text.Trim()))
            {
                MessageBox.Show("Title cannot be empty.");
                return;
            }

            ToDoDbContext.Instance.AddTask(TitleBox.Text.Trim(), DescriptionBox.Text.Trim());

            TitleBox.Clear();
            DescriptionBox.Clear();
            LoadTasks();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if(TaskList.SelectedItem is TaskItem task)
            {
                ToDoDbContext.Instance.DeleteTask(task.ID);
                LoadTasks();
            }
            else
            {
                MessageBox.Show("Please select a task to delete.");
            }
        }
        private void Done_Click(object sender, RoutedEventArgs e)
        {
            if (TaskList.SelectedItem is TaskItem task)
            {
                ToDoDbContext.Instance.MarkDone(task.ID);
                LoadTasks();
            }
            else
            {
                MessageBox.Show("Please select a task to mark as done.");
            }
        }
    }
}