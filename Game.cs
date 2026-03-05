using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace CS3280Assignment5
{
    /// <summary>
    /// Handles all game logic including question generation and answer validation.
    /// </summary>
    internal class Game
    {
        /// <summary>
        /// Enum representing the four possible game types.
        /// </summary>
        public enum GameType { Add, Subtract, Multiply, Divide }

        /// <summary>
        /// The current game type selected by the user.
        /// </summary>
        public static GameType eGameType { get; set; }

        /// <summary>
        /// The current question being displayed to the user.
        /// </summary>
        private static MathGameQuestion currentQuestion { get; set; }

        /// <summary>
        /// Random number generator used for question generation.
        /// </summary>
        private static Random rand = new Random();

        /// <summary>
        /// Generates a random math question based on the current game type.
        /// Addition and multiplication use two random numbers between 1 and 10.
        /// Subtraction ensures the answer is never negative.
        /// Division ensures the answer is always a whole number.
        /// </summary>
        /// <returns>A MathGameQuestion with left number, right number, and answer.</returns>
        public static MathGameQuestion GenerateQuestion()
        {
            try
            {
                int iLeftNumber = 0;
                int iRightNumber = 0;
                int iAnswer = 0;

                switch (eGameType)
                {
                    case GameType.Add:
                        iLeftNumber = rand.Next(1, 11);
                        iRightNumber = rand.Next(1, 11);
                        iAnswer = iLeftNumber + iRightNumber;
                        break;

                    case GameType.Subtract:
                        // Generate two numbers, assign larger to left so answer is never negative
                        iLeftNumber = rand.Next(1, 11);
                        iRightNumber = rand.Next(1, 11);
                        if (iRightNumber > iLeftNumber)
                        {
                            int temp = iLeftNumber;
                            iLeftNumber = iRightNumber;
                            iRightNumber = temp;
                        }
                        iAnswer = iLeftNumber - iRightNumber;
                        break;

                    case GameType.Multiply:
                        iLeftNumber = rand.Next(1, 11);
                        iRightNumber = rand.Next(1, 11);
                        iAnswer = iLeftNumber * iRightNumber;
                        break;

                    case GameType.Divide:
                        // Multiply two randoms together to guarantee whole number division
                        int iFactorA = rand.Next(1, 11);
                        int iFactorB = rand.Next(1, 11);
                        iLeftNumber = iFactorA * iFactorB;
                        iRightNumber = iFactorB;
                        iAnswer = iFactorA;
                        break;
                }

                currentQuestion = new MathGameQuestion(iLeftNumber, iRightNumber, iAnswer);
                return currentQuestion;
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating question: " + ex.Message);
            }
        }

        /// <summary>
        /// Validates the user's guess against the current question's answer.
        /// </summary>
        /// <param name="iUsersGuess">The integer answer submitted by the user.</param>
        /// <returns>True if the guess matches the answer, false otherwise.</returns>
        public static bool ValidateUsersGuess(int iUsersGuess)
        {
            try
            {
                return iUsersGuess == currentQuestion.iAnswer;
            }
            catch (Exception ex)
            {
                throw new Exception("Error validating user's guess: " + ex.Message);
            }
        }

        /// <summary>
        /// Represents a single math question with a left number, right number, and answer.
        /// </summary>
        public class MathGameQuestion
        {
            /// <summary>
            /// The left-hand number displayed in the question.
            /// </summary>
            public int iLeftNumber { get; set; }

            /// <summary>
            /// The right-hand number displayed in the question.
            /// </summary>
            public int iRightNumber { get; set; }

            /// <summary>
            /// The correct answer to the question.
            /// </summary>
            public int iAnswer { get; set; }

            /// <summary>
            /// Constructs a new MathGameQuestion with the given values.
            /// </summary>
            /// <param name="iLeftNumber">The left-hand number.</param>
            /// <param name="iRightNumber">The right-hand number.</param>
            /// <param name="iAnswer">The correct answer.</param>
            public MathGameQuestion(int iLeftNumber, int iRightNumber, int iAnswer)
            {
                try
                {
                    this.iLeftNumber = iLeftNumber;
                    this.iRightNumber = iRightNumber;
                    this.iAnswer = iAnswer;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error creating math question: " + ex.Message);
                }
            }

            /// <summary>
            /// Default constructor for MathGameQuestion.
            /// </summary>
            public MathGameQuestion() { }
        }
    }
}