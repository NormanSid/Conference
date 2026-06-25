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

namespace Conference
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadConferenceOneDay(DateTime date)
        {
            tb_ConferenceOnDatas.Text = $"Конференция на {date:dd.MM.yyyy}";
            using (Zad5KonfDbContext Context = new Zad5KonfDbContext())
            {
                var conference = Context.Conferences.Where(a => a.Date.Date == date.Date).ToList(); 
                lv_listview.ItemsSource = conference;
            }
        }

        private void LoadData()
        {
            cr_calendar.SelectedDate = DateTime.Today;
            LoadConferenceOneDay(DateTime.Today); 
                using (Zad5KonfDbContext zad5KonfDbContext = new Zad5KonfDbContext())
                {
                    
                }
        }

        private void cr_calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadConferenceOneDay(cr_calendar.SelectedDate.Value);
        }
    }
}