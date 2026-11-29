using System.Drawing;
using System.Windows.Forms;

namespace MemoryMatchGame
{
    partial class FrmGame
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlBoard = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblPlayer1 = new System.Windows.Forms.Label();
            this.lblPlayer2 = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();




            this.pnlTop.BackColor = Color.FromArgb(210, 225, 250);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 80;
            this.pnlTop.Controls.Add(this.lblPlayer1);
            this.pnlTop.Controls.Add(this.lblPlayer2);
            this.pnlTop.Controls.Add(this.lblTurn);
            this.pnlTop.Controls.Add(this.btnRestart);




            this.pnlBoard.Dock = DockStyle.Fill;
            this.pnlBoard.BackColor = Color.WhiteSmoke;
            this.pnlBoard.BorderStyle = BorderStyle.FixedSingle;




            this.lblPlayer1.AutoSize = true;
            this.lblPlayer1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPlayer1.ForeColor = Color.FromArgb(50, 100, 200);
            this.lblPlayer1.Location = new Point(40, 28);
            this.lblPlayer1.Name = "lblPlayer1";
            this.lblPlayer1.Text = "Player 1: 0";




            this.lblPlayer2.AutoSize = true;
            this.lblPlayer2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPlayer2.ForeColor = Color.FromArgb(200, 80, 50);
            this.lblPlayer2.Location = new Point(250, 28);
            this.lblPlayer2.Name = "lblPlayer2";
            this.lblPlayer2.Text = "Player 2: 0";




            this.lblTurn.AutoSize = true;
            this.lblTurn.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            this.lblTurn.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblTurn.Location = new Point(500, 28);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Text = "Turn: Player 1";




            this.btnRestart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRestart.BackColor = Color.FromArgb(0, 120, 215);
            this.btnRestart.ForeColor = Color.White;
            this.btnRestart.FlatStyle = FlatStyle.Flat;
            this.btnRestart.FlatAppearance.BorderSize = 0;
            this.btnRestart.Size = new Size(160, 40);
            this.btnRestart.Location = new Point(980, 20);
            this.btnRestart.Cursor = Cursors.Hand;
            this.btnRestart.Text = "↻ Restart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);




            this.ClientSize = new Size(1182, 753);
            this.Controls.Add(this.pnlBoard);
            this.Controls.Add(this.pnlTop);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "🎯 Memory Match Game";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBoard;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblPlayer1;
        private System.Windows.Forms.Label lblPlayer2;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Button btnRestart;
    }
}
