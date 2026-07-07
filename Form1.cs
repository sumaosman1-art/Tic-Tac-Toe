using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    
    public partial class Form1 : Form
    {
        private Random random = new Random();
        public enum enPlayer
        {
            Player1,Player2 
        }
        enPlayer CurrentPlayer;
        struct stGameStatus { public string Winner; public bool GameOver; };
        stGameStatus GameStatus;

        public Form1()
        {
            InitializeComponent();
            lblTurn.Tag = 0;
            InitializeTags();
            stGameStatus GameStatus;
            GameStatus.Winner = "";
            GameStatus.GameOver = false;


        }
       void InitializeTags()
        {
            foreach(Control control in this.Controls)
            {
                if(control is PictureBox PicB)
                {
                    PicB.Tag = null;
                }
            }
        }
        void drawLines(object sender, PaintEventArgs e)
        {
            System.Drawing.Color color = System.Drawing.Color.Red;
            Pen pen = new Pen(color);
            pen.Width = 20;
            e.Graphics.DrawLine(pen, 400, 300, 1050, 300);
            e.Graphics.DrawLine(pen, 1166, 187, 1166, 938);
            e.Graphics.DrawLine(pen, 404, 439, 1520, 439);
            e.Graphics.DrawLine(pen, 404, 700, 1513, 700);
        }
        void LoadRandomPic(object sender, EventArgs e)
        {
            PictureBox PicB = (PictureBox)(sender);
            int P = random.Next(0, 2);
            if (P == 1)
            {
                PicB.Image = Properties.Resources.ResourceManager.GetObject("X") as Image;
                PicB.Tag = "X";
            }
            else
            {
                PicB.Image = Properties.Resources.ResourceManager.GetObject("O") as Image;
                PicB.Tag = "O";
            }
            PicB.Enabled = false;

        }
        private void pictureBox_Click(object sender, EventArgs e)
        {

            PlayTurn((PictureBox)sender);
        }
       
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            drawLines(sender, e);
        }

       

        void PlayTurn(PictureBox PicB)
        {

            lblTurn.Tag = Convert.ToString((Convert.ToInt16(lblTurn.Tag)) + 1);

            
            switch (CurrentPlayer) 
            {
                case (enPlayer.Player1):
            
                PicB.Image = Properties.Resources.ResourceManager.GetObject("X") as Image;
                PicB.Tag = "X";
                    CheckWinner();
                    if (GameStatus.GameOver == false)
                    {
                        lblTurn.Text = "Player2";
                        CurrentPlayer = enPlayer.Player2;
                    }
                    break;
                case (enPlayer.Player2):
                    
                PicB.Image = Properties.Resources.ResourceManager.GetObject("O") as Image;
                PicB.Tag = "O";
                    CheckWinner();
                    if (GameStatus.GameOver == false)
                    {
                        lblTurn.Text = "Player1";
                        CurrentPlayer = enPlayer.Player1;
                    }
                    break;
            } 
            PicB.Enabled = false;
        
            }

        void CheckWinner()
        {
            if (IsGameOver())
            {
                lblTurn.Text = "-----";
                GameStatus.GameOver = true;  // ← ADD THIS
                lblGameOnOver.Text = "Game Over";
                if (!IsFullLine())
                {
                    lblWinner.Text = "Draw";
                    GameStatus.Winner = "Draw";
                }
                else
                {
                    lblWinner.Text = CurrentPlayer.ToString();
                    GameStatus.Winner = CurrentPlayer.ToString();
                }
            }
            else
            {
                lblGameOnOver.Text = "Game On";
                GameStatus.GameOver = false;
            }


        }
            bool IsGameOver()
            {
                if (Convert.ToInt16(lblTurn.Tag) == 9 || IsFullLine())
                {

                    GameOver();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            bool Checkvalues(PictureBox PicB1, PictureBox PicB2, PictureBox PicB3)
            {

                if (PicB1.Tag != null && PicB1.Tag == PicB2.Tag && PicB2.Tag == PicB3.Tag)
                {
                    PicB1.BackColor = Color.Green;
                    PicB2.BackColor = Color.Green;
                    PicB3.BackColor = Color.Green;
                    return true;
                }
                else return false;
            }
            bool IsFullLine()
            {

                if (Checkvalues(pictureBox1, pictureBox2, pictureBox3))
                    return true;
                if (Checkvalues(pictureBox4, pictureBox5, pictureBox6))
                    return true;
                if (Checkvalues(pictureBox7, pictureBox8, pictureBox9))
                    return true;
                if (Checkvalues(pictureBox1, pictureBox4, pictureBox7))
                    return true;
                if (Checkvalues(pictureBox2, pictureBox5, pictureBox8))
                    return true;
                if (Checkvalues(pictureBox3, pictureBox6, pictureBox9))
                    return true;
                if (Checkvalues(pictureBox1, pictureBox5, pictureBox9))
                    return true;
                if (Checkvalues(pictureBox3, pictureBox5, pictureBox7))
                    return true;
                return false;
            }
            void GameOver()
            {

                foreach (Control control in this.Controls)
                {
                    if (control is PictureBox)
                    {
                        PictureBox picB = (PictureBox)control;
                        picB.Enabled = false; // Disable all picture boxes when game is over
                    }
                }
                lblGameOnOver.Text = "Game Over";
                lblTurn.Text = "---";
                GameStatus.GameOver = true;
            
               // MessageBox.Show("Game Over");
            }
        
        

        private void btnRestartButton_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            { 
                if (control is PictureBox) 
                {
                    PictureBox PicB = (PictureBox)control;
                    PicB.Enabled = true;
                    PicB.Image = Properties.Resources.ResourceManager.GetObject("QuestionMark") as Image;
                    PicB.Tag = null;
                    
                    PicB.BackColor = Color.White;

                }
            }
            lblTurn.Tag = 0;
            lblGameOnOver.Text = "Game On";
            lblTurn.Text = "Player1";
            lblWinner.Text = "----";
            CurrentPlayer = enPlayer.Player1;
        }
    }
}
