using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MemoryMatchGame
{
    public partial class FrmGame : Form
    {
        private const int TotalPairs = 20;
        private const int TotalCards = 40;

        private List<Image> originalImages = new List<Image>();
        private List<Image> images = new List<Image>();
        private PictureBox[] boxes;
        private Image backImage;

        private int firstIndex = -1;
        private int secondIndex = -1;
        private int currentPlayer = 1;
        private int player1Score = 0;
        private int player2Score = 0;

        private Timer timerHideMismatch = new Timer();
        private Timer timerShowAll = new Timer();

        public FrmGame()
        {
            InitializeComponent();
            this.Load += FrmGame_Load;
        }

        private void FrmGame_Load(object sender, EventArgs e)
        {
            pnlBoard.Controls.Clear();
            pnlBoard.BackColor = Color.WhiteSmoke;
            pnlBoard.Dock = DockStyle.Fill;

            backImage = CardArt.CreateBack();

            originalImages.Clear();
            for (int i = 1; i <= TotalPairs; i++)
            {
                originalImages.Add(CardArt.CreateFace(i));
            }

            boxes = new PictureBox[TotalCards];

            for (int i = 0; i < TotalCards; i++)
            {
                PictureBox pb = new PictureBox
                {
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = backImage,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = i,
                    Cursor = Cursors.Hand
                };

                pb.Click += PictureBox_Click;
                pnlBoard.Controls.Add(pb);
                boxes[i] = pb;
            }


            LayoutCards();


            pnlBoard.Resize += (s, ev) => LayoutCards();

            StartNewGame();
        }
        private void LayoutCards()
        {
            if (boxes == null || boxes.Length == 0) return;

            int cols = 8;
            int rows = 5;
            int padding = 10;

            int boxWidth = (pnlBoard.ClientSize.Width - padding * (cols - 1)) / cols;
            int boxHeight = (pnlBoard.ClientSize.Height - padding * (rows - 1)) / rows;
            int boxSize = Math.Min(boxWidth, boxHeight);

            int offsetX = (pnlBoard.ClientSize.Width - (cols * boxSize + (cols - 1) * padding)) / 2;
            int offsetY = (pnlBoard.ClientSize.Height - (rows * boxSize + (rows - 1) * padding)) / 2;

            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Width = boxSize;
                boxes[i].Height = boxSize;
                boxes[i].Left = offsetX + (i % cols) * (boxSize + padding);
                boxes[i].Top = offsetY + (i / cols) * (boxSize + padding);
            }
        }
        private void FrmGame_Resize(object sender, EventArgs e)
        {
            if (boxes == null || boxes.Length == 0)
                return;

            int cols = 8;
            int rows = 5;
            int padding = 10;


            int boxWidth = (pnlBoard.Width - padding * (cols - 1)) / cols;
            int boxHeight = (pnlBoard.Height - padding * (rows - 1)) / rows;
            int boxSize = Math.Min(boxWidth, boxHeight);


            int offsetX = (pnlBoard.Width - (cols * boxSize + (cols - 1) * padding)) / 2;
            int offsetY = (pnlBoard.Height - (rows * boxSize + (rows - 1) * padding)) / 2;

            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Width = boxSize;
                boxes[i].Height = boxSize;
                boxes[i].Left = offsetX + (i % cols) * (boxSize + padding);
                boxes[i].Top = offsetY + (i / cols) * (boxSize + padding);
            }
        }
        private void StartNewGame()
        {
            timerHideMismatch.Stop();
            timerShowAll.Stop();
            player1Score = player2Score = 0;
            lblPlayer1.Text = "Player 1: 0";
            lblPlayer2.Text = "Player 2: 0";
            currentPlayer = 1;
            lblTurn.Text = "Turn: Player 1";


            images = originalImages.Concat(originalImages)
                .OrderBy(x => Guid.NewGuid())
                .ToList();

            for (int i = 0; i < TotalCards; i++)
            {
                boxes[i].Enabled = true;
                boxes[i].Image = images[i];
            }

            firstIndex = secondIndex = -1;


            timerShowAll.Interval = 5000;
            timerShowAll.Tick -= TimerShowAll_Tick;
            timerShowAll.Tick += TimerShowAll_Tick;
            timerShowAll.Start();
        }

        private void TimerShowAll_Tick(object sender, EventArgs e)
        {
            timerShowAll.Stop();
            for (int i = 0; i < TotalCards; i++)
                boxes[i].Image = backImage;
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (timerHideMismatch.Enabled || timerShowAll.Enabled) return;

            PictureBox clicked = sender as PictureBox;
            int index = (int)clicked.Tag;

            if (!boxes[index].Enabled || boxes[index].Image != backImage) return;

            clicked.Image = images[index];

            if (firstIndex == -1)
            {
                firstIndex = index;
                return;
            }

            if (secondIndex == -1 && index != firstIndex)
            {
                secondIndex = index;

                if (images[firstIndex] == images[secondIndex])
                {

                    if (currentPlayer == 1) player1Score++;
                    else player2Score++;

                    lblPlayer1.Text = $"Player 1: {player1Score}";
                    lblPlayer2.Text = $"Player 2: {player2Score}";

                    boxes[firstIndex].Enabled = boxes[secondIndex].Enabled = false;
                    firstIndex = secondIndex = -1;
                    CheckGameOver();
                }
                else
                {

                    timerHideMismatch.Interval = 1000;
                    timerHideMismatch.Tick -= TimerHideMismatch_Tick;
                    timerHideMismatch.Tick += TimerHideMismatch_Tick;
                    timerHideMismatch.Start();
                }
            }
        }

        private void TimerHideMismatch_Tick(object sender, EventArgs e)
        {
            timerHideMismatch.Stop();


            boxes[firstIndex].Image = backImage;
            boxes[secondIndex].Image = backImage;

            firstIndex = secondIndex = -1;


            currentPlayer = (currentPlayer == 1) ? 2 : 1;
            lblTurn.Text = $"Turn: Player {currentPlayer}";
        }

        private void CheckGameOver()
        {
            int totalFound = boxes.Count(b => !b.Enabled);
            if (totalFound == TotalCards)
            {
                string winner = "";
                if (player1Score > player2Score) winner = "🏆 Player 1 wins!";
                else if (player2Score > player1Score) winner = "🏆 Player 2 wins!";
                else winner = "Draw!";

                MessageBox.Show($"Game over!\n{winner}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void btnRestart_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Starting a new game...");
            timerHideMismatch.Stop();
            timerShowAll.Stop();
            StartNewGame();
        }
    }
}
