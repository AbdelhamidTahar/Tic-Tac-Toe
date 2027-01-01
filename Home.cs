using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tic_tac_toe.Properties;

namespace tic_tac_toe
{
    public partial class clsfrmHome : Form
    {
        
        public clsfrmHome()
        {
            InitializeComponent();
        }

        enPlayer PlayerTurn = enPlayer.Player1;
        enum enPlayer
        {
            Player1,
            Player2
        }

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;

        }
        stGameStatus GameStatus;

        private void EndGame()
        {
            label1.Text = "game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    {
                        lblStatusGeme.Text = "Player 1";
                        break;
                    }

                case enWinner.Player2:
                    {
                        lblStatusGeme.Text = "Player 2";
                        break;
                    }
                default:
                    {
                        lblStatusGeme.Text = "Draw";
                        break;
                    }
            }

            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                if (btn1.Tag.ToString() == "X")
                {
                     GameStatus.Winner = enWinner.Player1;
                     GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }


            return false;
        }

        public void CheckWinner()
        {


            //checked rows
            //check Row1
            if (CheckValues(button1, button2, button3))
                return;

            //check Row2
            if (CheckValues(button4, button5, button6))
                return;

            //check Row3
            if (CheckValues(button7, button8, button9))
                return;

            //checked cols
            //check col1
            if (CheckValues(button1, button4, button7))
                return;

            //check col2
            if (CheckValues(button2, button5, button8))
                return;

            //check col3
            if (CheckValues(button3, button6, button9))
                return;

            //check Diagonal

            //check Diagonal1
            if (CheckValues(button1, button5, button9))
                return;

            //check Diagonal2
            if (CheckValues(button3, button5, button7))
                return;


        }


        void _UpdateImage(Button btn)
        {
            if(btn.Tag.ToString()=="?")
            {
                if(PlayerTurn == enPlayer.Player1)
                {
                    btn.Image = Resources.X;
                    btn.Tag = "X";
                    PlayerTurn = enPlayer.Player2;
                    lblPlayerRoundname.Text = "Player 2";
                    GameStatus.PlayCount++;
                    CheckWinner();
                }

                else
                {
                    if (PlayerTurn == enPlayer.Player2)

                    btn.Image = Resources.O;
                    btn.Tag = "O";
                    PlayerTurn = enPlayer.Player1;
                    lblPlayerRoundname.Text = "Player 1";
                    GameStatus.PlayCount++;
                    CheckWinner();
                }

            }
            else

            {
                MessageBox.Show("Wrong Choice", "Worng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9)
            {
                GameStatus.Winner = enWinner.Draw;
                GameStatus.GameOver = true;
                EndGame();
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _UpdateImage(button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _UpdateImage(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _UpdateImage(button3);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _UpdateImage(button6);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            _UpdateImage(button5);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _UpdateImage(button4);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            _UpdateImage(button9);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            _UpdateImage(button8);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            _UpdateImage(button7);
        }

        private void RestButton(Button btn)
        {
            btn.Image = Resources.question_mark_;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;

        }
        private void RestartGame()
        {

            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);

            PlayerTurn = enPlayer.Player1;
            lblPlayerRoundname.Text = "Player 1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblStatusGeme.Text = "In Progress";



        }

        private void button10_Click(object sender, EventArgs e)
        {
            RestartGame();
        }


}

}
