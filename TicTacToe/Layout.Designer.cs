using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    // Create a partial class for the Layout form
    partial class Layout
    {
        // Required for the designer variable
        private System.ComponentModel.IContainer components = null;

        // Define the different UI components
        // Table grid for the Tic-Tac-Toe board
        private System.Windows.Forms.TableLayoutPanel grid;

        // Buttons for each square on the board
        // Numbered based on row and column like a matrix
        private System.Windows.Forms.Button b11;
        private System.Windows.Forms.Button b12;
        private System.Windows.Forms.Button b13;
        private System.Windows.Forms.Button b21;
        private System.Windows.Forms.Button b22;
        private System.Windows.Forms.Button b23;
        private System.Windows.Forms.Button b31;
        private System.Windows.Forms.Button b32;
        private System.Windows.Forms.Button b33;

        // Player one win label
        private System.Windows.Forms.Label p1Wins;

        // Player two win label
        private System.Windows.Forms.Label p2Wins;

        // Game status label
        private System.Windows.Forms.Label gameStatus;

        // Restart button
        private System.Windows.Forms.Button reset;

        // Clear stats button
        private System.Windows.Forms.Button clearStats;

        // Quit button
        private System.Windows.Forms.Button quit;

        // Play again button
        private System.Windows.Forms.Button playAgain;

        // Clean up any resources being used
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Initialize the components and layout of the form
        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.TableLayoutPanel();
            this.b11 = new System.Windows.Forms.Button();
            this.b12 = new System.Windows.Forms.Button();
            this.b13 = new System.Windows.Forms.Button();
            this.b21 = new System.Windows.Forms.Button();
            this.b22 = new System.Windows.Forms.Button();
            this.b23 = new System.Windows.Forms.Button();
            this.b31 = new System.Windows.Forms.Button();
            this.b32 = new System.Windows.Forms.Button();
            this.b33 = new System.Windows.Forms.Button();
            this.p1Wins = new System.Windows.Forms.Label();
            this.p2Wins = new System.Windows.Forms.Label();
            this.gameStatus = new System.Windows.Forms.Label();
            this.reset = new System.Windows.Forms.Button();
            this.clearStats = new System.Windows.Forms.Button();
            this.quit = new System.Windows.Forms.Button();
            this.playAgain = new System.Windows.Forms.Button();
            this.line1 = new System.Windows.Forms.Panel();
            this.line2 = new System.Windows.Forms.Panel();
            this.line3 = new System.Windows.Forms.Panel();
            this.line4 = new System.Windows.Forms.Panel();
            this.grid.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.ColumnCount = 3;
            this.grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.Controls.Add(this.b11, 0, 0);
            this.grid.Controls.Add(this.b12, 1, 0);
            this.grid.Controls.Add(this.b13, 2, 0);
            this.grid.Controls.Add(this.b21, 0, 1);
            this.grid.Controls.Add(this.b22, 1, 1);
            this.grid.Controls.Add(this.b23, 2, 1);
            this.grid.Controls.Add(this.b31, 0, 2);
            this.grid.Controls.Add(this.b32, 1, 2);
            this.grid.Controls.Add(this.b33, 2, 2);
            this.grid.Location = new System.Drawing.Point(50, 30);
            this.grid.Name = "grid";
            this.grid.RowCount = 3;
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.Size = new System.Drawing.Size(390, 390);
            this.grid.TabIndex = 0;
            // 
            // b11
            // 
            this.b11.BackColor = System.Drawing.Color.White;
            this.b11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b11.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b11.Location = new System.Drawing.Point(3, 3);
            this.b11.Name = "b11";
            this.b11.Size = new System.Drawing.Size(124, 124);
            this.b11.TabIndex = 0;
            this.b11.UseVisualStyleBackColor = false;
            this.b11.Click += new System.EventHandler(this.b11_Click);
            // 
            // b12
            // 
            this.b12.BackColor = System.Drawing.Color.White;
            this.b12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b12.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b12.Location = new System.Drawing.Point(133, 3);
            this.b12.Name = "b12";
            this.b12.Size = new System.Drawing.Size(124, 124);
            this.b12.TabIndex = 1;
            this.b12.UseVisualStyleBackColor = false;
            // 
            // b13
            // 
            this.b13.BackColor = System.Drawing.Color.White;
            this.b13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b13.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b13.Location = new System.Drawing.Point(263, 3);
            this.b13.Name = "b13";
            this.b13.Size = new System.Drawing.Size(124, 124);
            this.b13.TabIndex = 2;
            this.b13.UseVisualStyleBackColor = false;
            // 
            // b21
            // 
            this.b21.BackColor = System.Drawing.Color.White;
            this.b21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b21.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b21.Location = new System.Drawing.Point(3, 133);
            this.b21.Name = "b21";
            this.b21.Size = new System.Drawing.Size(124, 124);
            this.b21.TabIndex = 3;
            this.b21.UseVisualStyleBackColor = false;
            // 
            // b22
            // 
            this.b22.BackColor = System.Drawing.Color.White;
            this.b22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b22.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b22.Location = new System.Drawing.Point(133, 133);
            this.b22.Name = "b22";
            this.b22.Size = new System.Drawing.Size(124, 124);
            this.b22.TabIndex = 4;
            this.b22.UseVisualStyleBackColor = false;
            // 
            // b23
            // 
            this.b23.BackColor = System.Drawing.Color.White;
            this.b23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b23.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b23.Location = new System.Drawing.Point(263, 133);
            this.b23.Name = "b23";
            this.b23.Size = new System.Drawing.Size(124, 124);
            this.b23.TabIndex = 5;
            this.b23.UseVisualStyleBackColor = false;
            // 
            // b31
            // 
            this.b31.BackColor = System.Drawing.Color.White;
            this.b31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b31.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b31.Location = new System.Drawing.Point(3, 263);
            this.b31.Name = "b31";
            this.b31.Size = new System.Drawing.Size(124, 124);
            this.b31.TabIndex = 6;
            this.b31.UseVisualStyleBackColor = false;
            // 
            // b32
            // 
            this.b32.BackColor = System.Drawing.Color.White;
            this.b32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b32.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b32.Location = new System.Drawing.Point(133, 263);
            this.b32.Name = "b32";
            this.b32.Size = new System.Drawing.Size(124, 124);
            this.b32.TabIndex = 7;
            this.b32.UseVisualStyleBackColor = false;
            // 
            // b33
            // 
            this.b33.BackColor = System.Drawing.Color.White;
            this.b33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.b33.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b33.Location = new System.Drawing.Point(263, 263);
            this.b33.Name = "b33";
            this.b33.Size = new System.Drawing.Size(124, 124);
            this.b33.TabIndex = 8;
            this.b33.UseVisualStyleBackColor = false;
            // 
            // p1Wins
            // 
            this.p1Wins.AutoSize = true;
            this.p1Wins.BackColor = System.Drawing.Color.White;
            this.p1Wins.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p1Wins.Location = new System.Drawing.Point(502, 81);
            this.p1Wins.Name = "p1Wins";
            this.p1Wins.Size = new System.Drawing.Size(255, 38);
            this.p1Wins.TabIndex = 1;
            this.p1Wins.Text = "Player 1 Wins: 0";
            // 
            // p2Wins
            // 
            this.p2Wins.AutoSize = true;
            this.p2Wins.BackColor = System.Drawing.Color.White;
            this.p2Wins.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p2Wins.Location = new System.Drawing.Point(502, 156);
            this.p2Wins.Name = "p2Wins";
            this.p2Wins.Size = new System.Drawing.Size(255, 38);
            this.p2Wins.TabIndex = 2;
            this.p2Wins.Text = "Player 2 Wins: 0";
            // 
            // gameStatus
            // 
            this.gameStatus.AutoSize = true;
            this.gameStatus.BackColor = System.Drawing.Color.White;
            this.gameStatus.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gameStatus.Location = new System.Drawing.Point(80, 471);
            this.gameStatus.Name = "gameStatus";
            this.gameStatus.Size = new System.Drawing.Size(336, 56);
            this.gameStatus.TabIndex = 3;
            this.gameStatus.Text = "Active Game";
            this.gameStatus.Click += new System.EventHandler(this.gameStatus_Click);
            // 
            // reset
            // 
            this.reset.BackColor = System.Drawing.Color.White;
            this.reset.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(534, 317);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(204, 43);
            this.reset.TabIndex = 4;
            this.reset.Text = "Reset Board";
            this.reset.UseVisualStyleBackColor = false;
            this.reset.Click += new System.EventHandler(this.restart_Click);
            // 
            // clearStats
            // 
            this.clearStats.BackColor = System.Drawing.Color.White;
            this.clearStats.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearStats.Location = new System.Drawing.Point(534, 381);
            this.clearStats.Name = "clearStats";
            this.clearStats.Size = new System.Drawing.Size(204, 43);
            this.clearStats.TabIndex = 0;
            this.clearStats.Text = "Clear Stats";
            this.clearStats.UseVisualStyleBackColor = false;
            // 
            // quit
            // 
            this.quit.BackColor = System.Drawing.Color.White;
            this.quit.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quit.Location = new System.Drawing.Point(534, 446);
            this.quit.Name = "quit";
            this.quit.Size = new System.Drawing.Size(204, 43);
            this.quit.TabIndex = 0;
            this.quit.Text = "Quit";
            this.quit.UseVisualStyleBackColor = false;
            this.quit.Click += new System.EventHandler(this.quit_Click);
            // 
            // playAgain
            // 
            this.playAgain.BackColor = System.Drawing.Color.White;
            this.playAgain.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playAgain.Location = new System.Drawing.Point(534, 255);
            this.playAgain.Name = "playAgain";
            this.playAgain.Size = new System.Drawing.Size(204, 43);
            this.playAgain.TabIndex = 5;
            this.playAgain.Text = "Play Again";
            this.playAgain.UseVisualStyleBackColor = false;
            this.playAgain.Visible = false;
            this.playAgain.Click += new System.EventHandler(this.playAgain_Click);
            // 
            // line1
            // 
            this.line1.BackColor = System.Drawing.Color.Plum;
            this.line1.Location = new System.Drawing.Point(37, 282);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(413, 17);
            this.line1.TabIndex = 0;
            this.line1.Paint += new System.Windows.Forms.PaintEventHandler(this.line1_Paint);
            // 
            // line2
            // 
            this.line2.BackColor = System.Drawing.Color.Plum;
            this.line2.Location = new System.Drawing.Point(30, 152);
            this.line2.Name = "line2";
            this.line2.Size = new System.Drawing.Size(413, 17);
            this.line2.TabIndex = 0;
            // 
            // line3
            // 
            this.line3.BackColor = System.Drawing.Color.Plum;
            this.line3.Location = new System.Drawing.Point(171, 22);
            this.line3.Name = "line3";
            this.line3.Size = new System.Drawing.Size(17, 413);
            this.line3.TabIndex = 0;
            // 
            // line4
            // 
            this.line4.BackColor = System.Drawing.Color.Plum;
            this.line4.Location = new System.Drawing.Point(304, 22);
            this.line4.Name = "line4";
            this.line4.Size = new System.Drawing.Size(17, 413);
            this.line4.TabIndex = 0;
            // 
            // Layout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.quit);
            this.Controls.Add(this.playAgain);
            this.Controls.Add(this.line1);
            this.Controls.Add(this.line2);
            this.Controls.Add(this.line3);
            this.Controls.Add(this.line4);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.p1Wins);
            this.Controls.Add(this.p2Wins);
            this.Controls.Add(this.gameStatus);
            this.Controls.Add(this.reset);
            this.Controls.Add(this.clearStats);
            this.Name = "Layout";
            this.Text = "Tic-Tac-Toe";
            this.Load += new System.EventHandler(this.Layout_Load);
            this.grid.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        // Line Panels for the Tic-Tac-Toe board lines
        private Panel line1;
        private Panel line2;
        private Panel line3;
        private Panel line4;
    }
}
           