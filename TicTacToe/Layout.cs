using System;
using System.Windows.Forms;

namespace TicTacToe
{
    // Partial class for the Layout using the Windows Forms
    public partial class Layout : Form
    {

        // Fields to track game states
        // Use a 2D array for the board buttons
        private Button[,] boardButtons;

        // Player one goes first so set to true
        private bool isPlayer1Turn = true;

        // Initiialize win counters to 0
        private int player1Wins = 0;
        private int player2Wins = 0;

        public Layout()
        {
            // Form initialization
            InitializeComponent();

            // Remove the blue box from any button even if it is not being selected (didnt work but left just in case I decided to try again)
            //this.ActiveControl = null;
            //this.Load += Layout_Load;

            // Setup board buttons
            SetupBoardButtons();
            UpdateTurnDisplay();

            // Event handlers for control buttons
            // Reset game button
            reset.Click += ResetGame;

            //  Clear stats button
            clearStats.Click += ClearStats;

            //  Quit button
            quit.Click += (s, e) => this.Close();

            // Play again button
            playAgain.Click += PlayAgain;
        }

        private void SetupBoardButtons()
        {
            // Initialize the 2D array with the board buttons
            boardButtons = new Button[3, 3]
            {
                // This is how the buttons will look in the board
                { b11, b12, b13 },
                { b21, b22, b23 },
                { b31, b32, b33 }
            };

            // Attach click event handlers to every button
            foreach (Button btn in boardButtons)
            {
                // Event handler for button clicks
                btn.Click += BoardButton_Click;

                // Ensure buttons are empty at start so all of them can be filled with the players symbol
                btn.Text = "";
            }
        }

        // Event handler for board button clicks
        private void BoardButton_Click(object sender, EventArgs e)
        {
            // Cast sender to Button
            Button clicked = sender as Button;

            // If button already has a symbol, ignore the click since it can not be changed
            if (clicked.Text != "")
            {
                // Just return
                return;
            }

            // Set the symbol based on whose turn it is
            clicked.Text = isPlayer1Turn ? "☆" : "♡";

            // Change the color (also did not work but left just in case)
            //clicked.ForeColor = isPlayer1Turn ? Color.Violet : Color.Pink;

            // Disable the button after it has been clicked
            clicked.Enabled = false;

            // See if there is a winner
            if (CheckForWinner())
            {
                // If player one wins
                if (isPlayer1Turn)
                {
                    // Update player one's win count
                    player1Wins++;

                    // Let them know the updated score
                    p1Wins.Text = "Player 1 Wins: " + player1Wins;

                    // Tell them who won
                    gameStatus.Text = "Player 1 Wins!";

                    // Update and make play again visible
                    playAgain.Visible = true;
                }

                // Otherwise player two wins
                else
                {
                    player2Wins++;
                    p2Wins.Text = "Player 2 Wins: " + player2Wins;
                    gameStatus.Text = "Player 2 Wins!";

                    // Update and make play again visible
                    playAgain.Visible = true;
                }

                // Disable the board since the game is over
                DisableBoard();
                return;
            }

            // Check for tie game
            if (IsBoardFull())
            {
                // Let them know it's a tie
                gameStatus.Text = "Tie Game!";

                // Update and make play again visible
                playAgain.Visible = true;

                // Return after
                return;
            }

            // Switch turns after a move
            isPlayer1Turn = !isPlayer1Turn;

            //  Update the turn display
            UpdateTurnDisplay();
        }

        // Update the display to show whose turn it is
        private void UpdateTurnDisplay()
        {
            // Update the game status label
            // Will be based on whos turn it is
            gameStatus.Text = isPlayer1Turn ? "Player 1's Turn" : "Player 2's Turn";
        }

        // Check if the board is full
        private bool IsBoardFull()
        {
            // Check each button to see if any are still empty
            foreach (Button btn in boardButtons)
            {
                // If any button is empty, then the board is not full
                if (btn.Text == "")
                {
                    // Return false
                    return false;
                }
            }
            // Otherwise the board is full
            return true;
        }

        // Disable all buttons on the board
        private void DisableBoard()
        {
            // Disable each button
            foreach (Button btn in boardButtons)
            {
                // Disable the button
                btn.Enabled = false;
            }
        }

        // Check for a winner
        private bool CheckForWinner()
        {
            // Create a 2D array to represent the board state
            string[,] grid = new string[3, 3];

            // Go through the buttons and fill the grid array
            for (int r = 0; r < 3; r++)
            {
                // Fill each row
                for (int c = 0; c < 3; c++)
                {
                    // Fill each column
                    grid[r, c] = boardButtons[r, c].Text;
                }
            }

            // Check rows and columns for a win
            for (int i = 0; i < 3; i++)
            {
                // Check rows
                if (grid[i, 0] != "" && grid[i, 0] == grid[i, 1] && grid[i, 1] == grid[i, 2]) return true;
                if (grid[0, i] != "" && grid[0, i] == grid[1, i] && grid[1, i] == grid[2, i]) return true;
            }

            if (grid[0, 0] != "" && grid[0, 0] == grid[1, 1] && grid[1, 1] == grid[2, 2]) return true;
            if (grid[0, 2] != "" && grid[0, 2] == grid[1, 1] && grid[1, 1] == grid[2, 0]) return true;

            // Return false
            return false;
        }

        // Reset the game board when needed
        private void ResetGame(object sender, EventArgs e)
        {
            // Loop through the 3 rows
            for (int r = 0; r < 3; r++)
            {
                // Loop through the 3 columns
                for (int c = 0; c < 3; c++)
                {
                    // Reset all the text on the boxesto be blank
                    boardButtons[r, c].Text = "";

                    // Reenable all of the boxes so they can be chosen again
                    boardButtons[r, c].Enabled = true;
                }
            }

            // PLayer one will go first again
            isPlayer1Turn = true;

            // Display who is going
            UpdateTurnDisplay();
        }

        // Clear the player stats from the game
        private void ClearStats(object sender, EventArgs e)
        {
            // Set both players to 0 again
            player1Wins = 0;
            player2Wins = 0;

            // Update the text
            p1Wins.Text = "Player 1 Wins: 0";
            p2Wins.Text = "Player 2 Wins: 0";

            // Call the reset function instead of retyping all of that code again
            ResetGame(sender, e);
        }

        // Handlers for the different events
        // If the game status is clicked
        private void gameStatus_Click(object sender, EventArgs e)
        {

        }

        // Loading the layout
        private void Layout_Load(object sender, EventArgs e)
        {
            // Get rid of the blue select box
            //this.ActiveControl = gameStatus;
        }

        // If the grid button is clicked
        private void b11_Click(object sender, EventArgs e)
        {

        }

        // Making the first line
        private void line1_Paint(object sender, PaintEventArgs e)
        {

        }

        // Handler for if player one wins
        private void player1Wins_Click(object sender, EventArgs e)
        {

        }

        // Handler for if player 2 wins
        private void player2Wins_Click(object sender, EventArgs e)
        {

        }

        // Handler for the quit
        private void quit_Click(object sender, EventArgs e)
        {

        }

        // Handler for restart button
        private void restart_Click(object sender, EventArgs e)
        {

        }

        // Play again handle
        private void PlayAgain(object sender, EventArgs e)
        {
            // So I dont hae to recode I decided to use my reset and just add to it
            ResetGame(sender, e);

           // Although it will be invisible until needed
            playAgain.Visible = false;
        }

        private void playAgain_Click(object sender, EventArgs e)
        {

        }
    }
}