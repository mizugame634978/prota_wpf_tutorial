using System.Net.Cache;
using System.Printing;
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

namespace prota_wpf_tutorial
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var person = new Person
            {
                Name = "田中太郎",
                Age = 30,
                Job = "ソフトウェアエンジニア"
            };

            var company = new Company
            {
                Name = "株式会社サンプル",
                Department = "開発部"
            };

            // 1. Window全体(this)にPersonを設定
            this.DataContext = person;
            // → この時点で、すべての子コントロールがPersonを参照

            // 2. 特定のコントロールに別のデータを設定
            CompanyGroup.DataContext = company;
            // → xaml上のName=CompanyGroup内のコントロールだけが、Companyを参照するように上書きしている
            // → 他の部分は引き続きPersonを参照

        }
    }

    public class Person
    {
        public required string Name { get; set; }
        public required int Age { get; set; }
        public required string Job { get; set; }
    }

    public class Company
    {
        public required string Name { get; set; }
        public required string Department { get; set; }
    }
}