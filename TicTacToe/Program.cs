// Abby Bentley
// 11/10/25
// Tic-Tac-Toe

using System;
using System.Windows.Forms;

namespace TicTacToe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Taken from the Microsoft website linked in another program
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Layout());
        }
    }
}