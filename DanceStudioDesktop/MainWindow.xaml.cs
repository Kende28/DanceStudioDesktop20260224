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

namespace DanceStudioDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Course> courses;
        public MainWindow()
        {
            InitializeComponent();
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                courses = Database.GetCourses();
                dgCourses.ItemsSource = courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült kapcsolódni az adatbázishoz!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

		private void btn_delete_Click(object sender, RoutedEventArgs e)
		{
            if (dgCourses.SelectedItem == null)
            {
                MessageBox.Show("Törléshez előbb válasszon ki kurzust!", "Figyelmeztetés!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Course selectedCourse = (Course)dgCourses.SelectedItem;

            var result = MessageBox.Show("Biztos szeretné törölni a kiválasztott kurzust?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            else
            {
                try
                {
                    bool success = Database.DeleteCourse(selectedCourse.Id);
                    if (success)
                    {
                        courses.Remove(selectedCourse);
                        dgCourses.Items.Refresh();
                        MessageBox.Show("A kurzus sikeresen törölve lett.", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Törlés nem sikerült!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
				}
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba történt a törlés közben!");
                }
            }
		}
	}
}