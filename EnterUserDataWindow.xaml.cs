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
    /// Interaction logic for EnterUserDataWindow.xaml
    /// </summary>
    public partial class EnterUserDataWindow : Window
    {
        /// <summary>
        /// Initializes the EnterUserDataWindow.
        /// </summary>
        public EnterUserDataWindow()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Enter User Data Window: " + ex.Message);
            }
        }

        /// <summary>
        /// Returns the user to the Main Menu window when the button is clicked.
        /// </summary>
        private void btnReturnMainMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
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
        /// Validates the user's entered name and age, then saves them to the User class.
        /// </summary>
        private void btnSubmitUserInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string nameInput = txtEnterUserName.Text.Trim();
                string ageInput = txtEnterUserAge.Text.Trim();

                // Validate name: must not be empty or still the placeholder
                if (string.IsNullOrWhiteSpace(nameInput) || nameInput == "Enter Name:")
                {
                    lblEnterUserInfoErrorHandling.Content = "Please enter your name to continue.";
                    lblEnterUserInfoErrorHandling.Foreground = Brushes.Red;
                    return;
                }

                // Validate age: must be a valid number
                if (!int.TryParse(ageInput, out int parsedAge) || ageInput == "Enter Age:")
                {
                    lblEnterUserInfoErrorHandling.Content = "Please enter a valid age to continue.";
                    lblEnterUserInfoErrorHandling.Foreground = Brushes.Red;
                    return;
                }

                // Validate age: must be older than 3 to play the game
                if (parsedAge < 3)
                {
                    lblEnterUserInfoErrorHandling.Content = "Must be older than 3 to continue";
                    lblEnterUserInfoErrorHandling.Foreground = Brushes.Red;
                    return;
                }

                // Validate age: if age is unreasonably high don't allow it
                if (parsedAge > 150)
                {
                    lblEnterUserInfoErrorHandling.Content = "Please enter a valid age to continue. You're not that old...";
                    lblEnterUserInfoErrorHandling.Foreground = Brushes.Red;
                    return;
                }

                // All validation passed
                User.sName = nameInput;
                User.iAge = parsedAge;

                // Clear errors and show confirmation
                lblEnterUserInfoErrorHandling.Content = "";
                lblUserInfoConfirmation.Text = $"Welcome, {User.sName}!";
                lblUserInfoConfirmation.Foreground = Brushes.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting user information: " + ex.Message);
            }
        }

        /// <summary>
        /// Button to play the game directly after the user enters their information. 
        /// Quality of life update to save a trip to the main menu.
        /// </summary>
        private void btnEnterUserInfoPlayGame_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate that user info has been submitted before jumping to the game
                if (string.IsNullOrWhiteSpace(User.sName))
                {
                    lblEnterUserInfoErrorHandling.Content = "Please submit your info before playing!";
                    lblEnterUserInfoErrorHandling.Foreground = Brushes.Red;
                    return;
                }

                GameWindow gameWindow = new GameWindow();
                gameWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Game Window: " + ex.Message);
            }
        }
    }
}