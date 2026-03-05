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

namespace WpfApp_DataGrid
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var employees = new List<Employee>
        {
            new Employee { Id = 1, FirstName = "Иван", LastName = "Иванов", Position = "Разработчик", Salary = 50000 },
            new Employee { Id = 2, FirstName = "Петр", LastName = "Петров", Position = "Менеджер", Salary = 45000 },
            new Employee { Id = 3, FirstName = "Сергей", LastName = "Сергеев", Position = "Дизайнер", Salary = 40000 }
        };

            EmployeesDataGrid.ItemsSource = employees;
        }

        public class Employee
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Position { get; set; }
            public decimal Salary { get; set; }
        }
    }
}