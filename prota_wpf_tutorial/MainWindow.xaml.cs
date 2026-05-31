using System.ComponentModel;
using System.Net.Cache;
using System.Printing;
using System.Runtime.CompilerServices;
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
        private readonly Person person;// フィールドに変更（後でアクセスするため）
        public MainWindow()
        {
            InitializeComponent();

            person = new Person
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

            var counter = new Counter { Count=0};
            CounterGroup.DataContext = counter;

        }
        private void OnDecrementAge(object sender, RoutedEventArgs e)
        {
            person.Age--;
        }

        private void OnIncrementAge(object sender, RoutedEventArgs e)
        {
            person.Age++;
        }

    }

    public class Person : INotifyPropertyChanged
    {
        private string _name = "";
        private int _age;
        private string _job = "";


        public required string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
        public required int Age
        {
            get => _age;
            set
            {
                _age = value;
                OnPropertyChanged();
            }
        }
        public required string Job
        {
            get => _job;
            set
            {
                _job = value;
                OnPropertyChanged();
            }
        }

        //  INotifyPropertyChangedの必須イベント
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Company
    {
        public required string Name { get; set; }
        public required string Department { get; set; }
    }


}