using System;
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
using System.Windows.Threading;

namespace CS3280Assignment5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Initializes the MainWindow.
        /// </summary>
        public MainWindow()
        {
            try
            {
                InitializeComponent();

                ImageBrush myBrush = new ImageBrush(new BitmapImage(new Uri(@"Images/blender.png", UriKind.Relative)));
                this.Background = myBrush;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Main Menu: " + ex.Message);
            }
        }

        /// <summary>
        /// Validates that user info has been entered, then opens the Game Window.
        /// </summary>
        private void btnPlayGame_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check that the user has submitted their info first
                if (string.IsNullOrWhiteSpace(User.sName))
                {
                    txtMainMenuErrorHandling.Text = " <- Please enter your user information before playing.";
                    txtMainMenuErrorHandling.Foreground = Brushes.White;
                    return;
                }

                txtMainMenuErrorHandling.Text = "";
                GameWindow gameWindow = new GameWindow();
                gameWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Game Window: " + ex.Message);
            }
        }

        /// <summary>
        /// Opens the High Scores window.
        /// </summary>
        private void btnHighScores_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HighScoresWindow highScoresWindow = new HighScoresWindow();
                highScoresWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening High Scores Window: " + ex.Message);
            }
        }

        /// <summary>
        /// Opens the Enter User Data window.
        /// </summary>
        private void btnEnterUserData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EnterUserDataWindow enterUserDataWindow = new EnterUserDataWindow();
                enterUserDataWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Enter User Data Window: " + ex.Message);
            }
        }
    }
}