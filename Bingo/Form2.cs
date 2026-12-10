using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bingo
{
    public partial class Form2 : Form
    {
        private readonly Random rng = new Random();
        private Queue<int> drawPool = new Queue<int>();
        private readonly Timer rollTimer = new Timer { Interval = 1000 };
        private readonly List<int> calledNumbers = new List<int>();
        private int round = 1;
        private int playerWins = 0;
        private int computerWins = 0;
        public Form2()
        {
            InitializeComponent();
            rollTimer.Tick += RollTimer_Tick;

            foreach (var panel in new[] { playercard1, playercard2, playercard3, playercard4 })
            {
                foreach (var btn in panel.Controls.OfType<Button>())
                    btn.Click += PlayerNumber_Click;
            }

            btnNewGame_Click(this, EventArgs.Empty);
        }

        protected override Point ScrollToControl(Control activeControl)
        {
            return DisplayRectangle.Location;   // huwag gumalaw
        }

        /*para malaman anong cells may number*/
        private bool[,] GenerateLayout()
        {
            bool[,] filled;
            do
            {
                filled = new bool[3, 9];
                for (int row = 0; row < 3; row++)
                {
                    foreach (int col in Enumerable.Range(0, 9).OrderBy(x => rng.Next()).Take(5))
                        filled[row, col] = true;
                }
            }
            while (!Enumerable.Range(0, 9).All(c => filled[0, c] || filled[1, c] || filled[2, c]));

            return filled;
        }

        private static int ColumnMin(int col) => col == 0 ? 1 : col * 10;
        private static int ColumnMax(int col) => col == 8 ? 90 : col * 10 + 9;

        /*para di magrepeat ang numbers sa 4 na cards*/
        private List<int[,]> GenerateFourCards()
        {
            List<bool[,]> layouts;
            do
            {
                layouts = Enumerable.Range(0, 4).Select(i => GenerateLayout()).ToList();
            }
            while (Enumerable.Range(0, 9).Any(col => layouts.Sum(l => Enumerable.Range(0, 3).Count(r => l[r, col])) > ColumnMax(col) - ColumnMin(col) + 1));

            var cards = Enumerable.Range(0, 4).Select(i => new int[3, 9]).ToList();

            for (int col = 0; col < 9; col++)
            {
                var pool = new Queue<int>(
                    Enumerable.Range(ColumnMin(col), ColumnMax(col) - ColumnMin(col) + 1).OrderBy(x => rng.Next()));

                for (int i = 0; i <4; i++)
                {
                    int count = Enumerable.Range(0, 3).Count(r => layouts[i][r, col]);
                    var numbers = new Queue<int>(
                        Enumerable.Range(0, count).Select(n => pool.Dequeue()).ToList().OrderBy(x => x));

                    for(int row = 0; row < 3; row++)
                    {
                        if (layouts[i][row, col])
                            cards[i][row, col] = numbers.Dequeue();
                    }
                }
            }
            return cards;
        }

        private void FillCard(TableLayoutPanel panel, int[,] ticket)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (panel.GetControlFromPosition(col, row) is Button btn)
                    {
                        int number = ticket[row, col];
                        btn.Text = number == 0 ? "" : number.ToString();
                        btn.Enabled = number != 0;
                        btn.BackColor = SystemColors.Control;
                    }
                }
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {

            round = 1;
            playerWins = 0;
            computerWins = 0;
            roundnum.Text = "Round " + round;

            rollTimer.Stop();

            TableLayoutPanel[] playerPanels = { playercard1, playercard2, playercard3, playercard4 };
            TableLayoutPanel[] computerPanels = { computercard1, computercard2, computercard3, computercard4 };

            var playerCards = GenerateFourCards();
            var computerCards = GenerateFourCards();

            for (int i = 0; i < 4; i++)
            {
                FillCard(playerPanels[i], playerCards[i]);
                FillCard(computerPanels[i], computerCards[i]);
            }

            drawPool = new Queue<int>(Enumerable.Range(1, 90).OrderBy(x => rng.Next()));
            lblNumber.Text = "--";

            calledNumbers.Clear();
            previous.Text = "";
            rollTimer.Start();
        }

        private void MarkCards(TableLayoutPanel[] panels, int number, Color color)
        {
            foreach (var panel in panels)                             
            {
                foreach (var btn in panel.Controls.OfType<Button>())   
                {
                    if (btn.Text == number.ToString())                 
                        btn.BackColor = color;                         
                }
            }
        }

        // Kusang tatakbo every 5 seconds
        private void RollTimer_Tick(object sender, EventArgs e)
        {

            this.ActiveControl = null;

            if (HasWon(new[] { computercard1, computercard2, computercard3, computercard4 }, Color.Salmon))
            {
                EndRound(false);
                return;
            }

            if (drawPool.Count == 0)
            {
                rollTimer.Stop();
                return;
            }

            Control parent = playercard1.Parent;
            while (parent != null && !(parent is ScrollableControl s && s.AutoScroll))
                parent = parent.Parent;

            var scroller = parent as ScrollableControl;
            Point position = scroller != null ? scroller.AutoScrollPosition : Point.Empty;

            int number = drawPool.Dequeue();
            lblNumber.Text = number.ToString();

            previous.Text = string.Join("   ", calledNumbers.Take(15));
            calledNumbers.Insert(0, number);

            MarkCards(new[] { computercard1, computercard2, computercard3, computercard4 }, number, Color.Salmon);

            
            if (scroller != null)
                scroller.AutoScrollPosition = new Point(-position.X, -position.Y);
        }

        private void PlayerNumber_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            Button btn = (Button)sender;

            if (int.TryParse(btn.Text, out int number) && calledNumbers.Contains(number))
            {
                btn.BackColor = Color.LightGreen;

                if (HasWon(new[] { playercard1, playercard2, playercard3, playercard4 }, Color.LightGreen))
                    EndRound(true);
            }
        }

        private bool HasWon(TableLayoutPanel[] panels, Color color)
        {
            foreach (var panel in panels)
            {
                int lines = Enumerable.Range(0, 3).Count(row =>
                    Enumerable.Range(0, 9)
                        .Select(col => panel.GetControlFromPosition(col, row))
                        .OfType<Button>()
                        .Where(b => b.Text != "")
                        .All(b => b.BackColor == color));

                if (lines >= round)
                    return true;
            }
            return false;
        }

        private void EndRound(bool playerWon)
        {
            rollTimer.Stop();

            if (playerWon) playerWins++;
            else computerWins++;

            Form3 congrats = new Form3();
            congrats.Show();

            if (round < 3)
            {
                round++;
                roundnum.Text = "Round " + round;
                rollTimer.Start();  
                return;
            }

            round = 4;   

            if (playerWins > computerWins)
            {
                new Form3().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Game over, panalo ang computer.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            menu.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();

            main.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        { 

            
        }

        private void button21_Click(object sender, EventArgs e)
        {

        }

        private void player_Paint(object sender, PaintEventArgs e)
        {

        }
    }
  }
