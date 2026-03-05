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
using System.Windows.Threading;

namespace CS3280Assignment5
{
    /// <summary>
    /// Interaction logic for GameWindow.xaml
    /// </summary>
    public partial class GameWindow : Window
    {
        /// <summary>
        /// Timer that ticks every second to track elapsed game time.
        /// </summary>
        private DispatcherTimer gameTimer;

        /// <summary>
        /// Tracks how many questions have been answered so far.
        /// </summary>
        private int iQuestionCount = 0;

        /// <summary>
        /// Tracks whether the game has been started.
        /// </summary>
        private bool bGameStarted = false;

        /// <summary>
        /// Initializes the GameWindow and sets up the timer.
        /// </summary>
        public GameWindow()
        {
            try
            {
                InitializeComponent();
                gameTimer = new DispatcherTimer();
                gameTimer.Interval = TimeSpan.FromSeconds(1);
                gameTimer.Tick += GameTimer_Tick;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Game Window: " + ex.Message);
            }
        }

        /// <summary>
        /// Updated every second, increments elapsed time.
        /// </summary>
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                User.iGameSeconds++;
                txtTimer.Text = "Timer: " + User.iGameSeconds;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating game timer: " + ex.Message);
            }
        }

        /// <summary>
        /// Starts the game, resets stats, generates the first question, and begins the timer.
        /// </summary>
        private void btnStartGame_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate that a game type has been selected
                if (rbtnGameTypeAdd.IsChecked == false &&
                    rbtnGameTypeSubtract.IsChecked == false &&
                    rbtnGameTypeDivision.IsChecked == false &&
                    rbtnGameTypeMultiplication.IsChecked == false)
                {
                    txtAnswerResult.Text = "Please select a game type!";
                    txtAnswerResult.Foreground = Brushes.Red;
                    return;
                }

                // Set the game type based on the selected radio button
                if (rbtnGameTypeAdd.IsChecked == true)
                    Game.eGameType = Game.GameType.Add;
                else if (rbtnGameTypeSubtract.IsChecked == true)
                    Game.eGameType = Game.GameType.Subtract;
                else if (rbtnGameTypeDivision.IsChecked == true)
                    Game.eGameType = Game.GameType.Divide;
                else if (rbtnGameTypeMultiplication.IsChecked == true)
                    Game.eGameType = Game.GameType.Multiply;

                User.ResetGameStats();
                iQuestionCount = 0;
                bGameStarted = true;
                txtAnswerResult.Text = "";
                txtMathGameEnterAnswer.Text = "";
                txtGameQuestions.Text = "";
                txtTimer.Text = "Timer: 0";

                DisplayNextQuestion();
                gameTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting game: " + ex.Message);
            }
        }

        /// <summary>
        /// Generates the next question and appends it to the questions textbox.
        /// </summary>
        private void DisplayNextQuestion()
        {
            try
            {
                Game.MathGameQuestion question = Game.GenerateQuestion();
                string sOperator = GetOperatorSymbol();
                txtGameQuestions.Text += $"Q{iQuestionCount + 1}: {question.iLeftNumber} {sOperator} {question.iRightNumber} = ?\n";
            }
            catch (Exception ex)
            {
                throw new Exception("Error displaying next question: " + ex.Message);
            }
        }

        /// <summary>
        /// Returns the math operator symbol based on the current game type.
        /// </summary>
        /// <returns>A string representing the operator (+, -, *, /).</returns>
        private string GetOperatorSymbol()
        {
            try
            {
                switch (Game.eGameType)
                {
                    case Game.GameType.Add: return "+";
                    case Game.GameType.Subtract: return "-";
                    case Game.GameType.Multiply: return "*";
                    case Game.GameType.Divide: return "/";
                    default: return "?";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting operator symbol: " + ex.Message);
            }
        }

        /// <summary>
        /// Submits the user's answer when the submit button is clicked.
        /// </summary>
        private void btnSubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SubmitAnswer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting answer: " + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Enter key press in the answer textbox to submit an answer.
        /// </summary>
        private void txtMathGameEnterAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                    SubmitAnswer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error handling key press: " + ex.Message);
            }
        }

        /// <summary>
        /// Core logic for submitting an answer: validates input, checks correctness,
        /// updates the score, clears the answer box, and loads the next question or ends the game.
        /// </summary>
        private void SubmitAnswer()
        {
            try
            {
                // Block submission if game hasn't started
                if (!bGameStarted)
                {
                    txtAnswerResult.Text = "Start the game first!";
                    return;
                }

                // Validate that the input is a valid number
                if (!int.TryParse(txtMathGameEnterAnswer.Text.Trim(), out int iGuess))
                {
                    txtAnswerResult.Text = "Enter a valid number!";
                    return;
                }

                // Check the answer and update score
                if (Game.ValidateUsersGuess(iGuess))
                {
                    User.iNumberCorrect++;
                    txtAnswerResult.Text = "Correct! :)";
                    txtAnswerResult.Foreground = Brushes.Green;
                }
                else
                {
                    User.iNumberIncorrect++;
                    txtAnswerResult.Text = "Incorrect! :(";
                    txtAnswerResult.Foreground = Brushes.Red;
                }

                // Clear the answer input for the next question
                txtMathGameEnterAnswer.Text = "";
                txtMathGameEnterAnswer.Focus();
                iQuestionCount++;

                // Check if all 10 questions are done
                if (iQuestionCount >= 10)
                {
                    gameTimer.Stop();
                    bGameStarted = false;

                    FinalScoreWindow finalScoreWindow = new FinalScoreWindow();
                    finalScoreWindow.Show();
                    this.Close();
                }
                else
                {
                    DisplayNextQuestion();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error processing answer submission: " + ex.Message);
            }
        }

        /// <summary>
        /// Ends the current game and returns the user to the Main Menu.
        /// </summary>
        private void btnEndGame_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                gameTimer.Stop();
                bGameStarted = false;
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ending game: " + ex.Message);
            }
        }

        /// <summary>
        /// Returns the user to the Main Menu when the return button is clicked.
        /// </summary>
        private void btnReturnMainMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                gameTimer.Stop();
                bGameStarted = false;
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning to Main Menu: " + ex.Message);
            }
        }
    }
}