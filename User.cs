using System;
using System.Collections.Generic;
using System.Text;

namespace CS3280Assignment5
{
    internal class User
    {
        /// <summary>
        /// The user's name entered on the main menu.
        /// </summary>
        public static string sName { get; set; } = "";

        /// <summary>
        /// The user's age entered on the main menu.
        /// </summary>
        public static int iAge { get; set; } = 0;

        /// <summary>
        /// The number of correct answers the user has given in the current game.
        /// </summary>
        public static int iNumberCorrect { get; set; } = 0;

        /// <summary>
        /// The number of incorrect answers the user has given in the current game.
        /// </summary>
        public static int iNumberIncorrect { get; set; } = 0;

        /// <summary>
        /// The total number of seconds it took the user to complete the game.
        /// </summary>
        public static int iGameSeconds { get; set; } = 0;

        /// <summary>
        /// Resets all game-related stats so the user can play again cleanly.
        /// </summary>
        public static void ResetGameStats()
        {
            try
            {
                iNumberCorrect = 0;
                iNumberIncorrect = 0;
                iGameSeconds = 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error resetting game stats: " + ex.Message);
            }
        }
    }
}