using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CS3280Assignment5
{
    /// <summary>
    /// Interaction logic for FinalScoreWindow.xaml
    /// </summary>
    public partial class FinalScoreWindow : Window
    {
        /// <summary>
        /// Initializes the FinalScoreWindow and populates the score display with the user's results.
        /// </summary>
        public FinalScoreWindow()
        {
            try
            {
                InitializeComponent();
                PopulateScoreDisplay();

                ImageBrush myBrush = new ImageBrush(new BitmapImage(new Uri(@"Images/blender.png", UriKind.Relative)));
                this.Background = myBrush;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Final Score Window: " + ex.Message);
            }
        }

        /// <summary>
        /// Populates the user info and score textboxes with data from the User class.
        /// </summary>
        private void PopulateScoreDisplay()
        {
            try
            {
                txtFinalScoreUserInfo.Text = $"Player: {User.sName}          Age: {User.iAge}";
                txtFinalScoreDetails.Text = $"Correct Answers:    {User.iNumberCorrect} / 10\n" +
                                            $"Incorrect Answers:  {User.iNumberIncorrect} / 10\n" +
                                            $"Time to Complete:   {User.iGameSeconds} seconds";
            }
            catch (Exception ex)
            {
                throw new Exception("Error populating score display: " + ex.Message);
            }
        }

        /// <summary>
        /// Returns the user to the Main Menu when the button is clicked.
        /// </summary>
        private void btnReturnMainMenu_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                this.Closing -= FinalScoreWindow_Closing;
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning to Main Menu: " + ex.Message);
            }
        }

        /// <summary>
        /// Intercepts the window close (X button) and redirects the user to the Main Menu.
        /// </summary>
        private void FinalScoreWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                this.Closing -= FinalScoreWindow_Closing;
                {
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing Final Score Window: " + ex.Message);
            }
        }
    }
}