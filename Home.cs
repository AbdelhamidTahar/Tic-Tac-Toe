using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

        class clsPlayer
        {
            //Data Membars.
            string _Name;
            string _Symbol;
            bool _IsTurn;
            Image _SymbolImage;

            //Setrs, Getrs.
            public string Name { get { return _Name; } set { _Name = value; } }
            public bool IsTurn { get { return _IsTurn; } set { _IsTurn = value; } }
            public string Symbol { get { return _Symbol; } }
            public Image SymbolImage { get { return _SymbolImage; } }

            public clsPlayer(string Name, string Synbol, bool IsTurn, Image SymbolImage)
            {
                _Name = Name;
                _Symbol = Synbol;
                _IsTurn = IsTurn;
                _SymbolImage = SymbolImage;
            }
            private void _UpdateTurnPlayer()
            {
                IsTurn = !IsTurn;
            }
            static public void _UpdateTurnPlayers(clsPlayer Player1, clsPlayer Player2)
            {
                Player1._UpdateTurnPlayer();
                Player2._UpdateTurnPlayer();
            }
            static public clsPlayer _GetPlayerRound(clsPlayer Player1, clsPlayer Player2)
            {
                return (Player1.IsTurn == true ? Player1 : Player2);
            }
            static public string _GetPlayerRoundName(clsPlayer Player1, clsPlayer Player2)
            {
                return _GetPlayerRound(Player1, Player2).Name;
            }
            static public void _UpdatePlayerRoundName(clsPlayer Player1, clsPlayer Player2,Label CurrentLabel)
            {
                CurrentLabel.Text = _GetPlayerRoundName(Player1, Player2);
            }
            private void _RestartPlayer()
            {
                IsTurn = false;
            }
            static public void _RestartPlayers(clsPlayer Player1, clsPlayer Player2)
            {
                Player1._RestartPlayer();
                Player2._RestartPlayer();
                Player1.IsTurn = true;
            }
            static public void _RestartPlayerRoundName(clsPlayer Player1, clsPlayer Player2, Label CurrentLabel)
            {
                _UpdatePlayerRoundName(Player1, Player2, CurrentLabel);

            }

        }
        
        class clsCell
        {
            static private bool _IsCellAvailable(object sender)
            {
                return (((PictureBox)sender).Tag.ToString() == "");
            }

            static public void _UpdateImageCell(clsPlayer Player1, clsPlayer Player2, object sender)
            {
                
                ((PictureBox)sender).Image = clsPlayer._GetPlayerRound(Player1, Player2).SymbolImage;

            }
            static public bool _UpdateCell(clsPlayer Player1, clsPlayer Player2, object sender)
            {

                if (_IsCellAvailable(sender))
                {

                    ((PictureBox)sender).Tag = clsPlayer._GetPlayerRound(Player1, Player2).Symbol;
                    return true;
                }
                else
                {
                    return false;
                }

            }

            static public void _SelecteCellsWin(clsPlayer Player1, clsPlayer Player2, List <PictureBox> Cells)
            {
                string SymbolPleyer = clsPlayer._GetPlayerRound(Player1, Player2).Symbol;

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[0], Cells[1], Cells[2]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[0], Cells[1], Cells[2]);
                    return;
                }

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[3], Cells[4], Cells[5]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[3], Cells[4], Cells[5]);
                    return;
                }

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[6], Cells[7], Cells[8]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[6], Cells[7], Cells[8]);
                    return;
                }



                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[0], Cells[3], Cells[6]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[0], Cells[3], Cells[6]);
                    return;
                }

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[1], Cells[4], Cells[7]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[1], Cells[4], Cells[7]);
                    return;
                }

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[2], Cells[5], Cells[8]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[2], Cells[5], Cells[8]);
                    return;
                }



                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[0], Cells[4], Cells[8]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[0], Cells[4], Cells[8]);
                    return;
                }

                if (_IsSameImageInPictureBoxes(SymbolPleyer, Cells[2], Cells[4], Cells[6]))
                {
                    _SelecteSameImageInPictureBoxes(Cells[2], Cells[4], Cells[6]);
                    return;
                }
            }
            static public bool _IsCellSelected(PictureBox CurrectPictureBox)
            {
                return !(CurrectPictureBox.Tag.ToString() == "");
            }
            static public bool _AreAllCellsSelected(List<PictureBox> Cells)
            {
                if (!_IsCellSelected(Cells[0]))
                    return false;

                if (!_IsCellSelected(Cells[1]))
                    return false;

                if (!_IsCellSelected(Cells[2]))
                    return false;

                if (!_IsCellSelected(Cells[3]))
                    return false;

                if (!_IsCellSelected(Cells[4]))
                    return false;

                if (!_IsCellSelected(Cells[5]))
                    return false;

                if (!_IsCellSelected(Cells[6]))
                    return false;

                if (!_IsCellSelected(Cells[7]))
                    return false;

                if (!_IsCellSelected(Cells[8]))
                    return false;

                return true;
            }

        }
         public void _DisabledAllCells()
        {
            _DisabledAllPictureBoxs();
        }
         public void _EnabledAllCells()
        {
            _EnabledAllPictureBoxs();
        }

        clsPlayer Player1 = new clsPlayer("Player1", "X", true, Resources.X);
        clsPlayer Player2 = new clsPlayer("Player2", "O", false, Resources.O);
        private void _DrawRows(Pen CurrentPen, PaintEventArgs e)
        {
            e.Graphics.DrawLine(CurrentPen, 285, 100, 800, 100);
            e.Graphics.DrawLine(CurrentPen, 285, 200, 800, 200);

        }
        private void _DrawCcolumns(Pen CurrentPen, PaintEventArgs e)
        {
            e.Graphics.DrawLine(CurrentPen, 430, 20, 430, 300);
            e.Graphics.DrawLine(CurrentPen, 640, 20, 640, 300);
        }
        private void _DrawGridCells(Pen CurrentPen, PaintEventArgs e)
        {
            CurrentPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            CurrentPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            _DrawRows(CurrentPen, e);
            _DrawCcolumns(CurrentPen, e);
        }
        private void clsfrmHome_Paint(object sender, PaintEventArgs e)
        {
            Color WhiteColor = Color.FromArgb(255, 255, 255, 255);

            Pen WhinePen = new Pen(WhiteColor);
            WhinePen.Width = 10;

            _DrawGridCells(WhinePen, e);


        }
        private void _ShowMessage(string Title, string Message, MessageBoxIcon MessageType)
        {
            switch(MessageType)
            {
                case MessageBoxIcon.Error:
                    {
                        MessageBox.Show(Message,Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                case MessageBoxIcon.Information:
                    {
                        MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }
            }
        }
        private bool _UpdatelblWinnerName(enGameStatus GameStatus, clsPlayer Player1, clsPlayer clsPlayer2)
        {
            if (GameStatus == enGameStatus.Win) 
            {
                lblWinnerName.Text = clsPlayer._GetPlayerRoundName(Player1, clsPlayer2);
                return true;
            }

            if (GameStatus == enGameStatus.InProgress)
            {
                lblWinnerName.Text = "In Progress";
                return false;
            }


            lblWinnerName.Text = "In Draw";
            return false;

        }
        private enGameStatus _UpdateGameStatus()
        {
            return _ChekGameStatus();

        }
         private void _DisabledPictureBox(PictureBox CurrentBox)
        {
            CurrentBox.Enabled = false;
        }
         private void _DisabledAllPictureBoxs()
        {
            _DisabledPictureBox(pictureBox0);
            _DisabledPictureBox(pictureBox1);
            _DisabledPictureBox(pictureBox2);
            _DisabledPictureBox(pictureBox3);
            _DisabledPictureBox(pictureBox4);
            _DisabledPictureBox(pictureBox5);
            _DisabledPictureBox(pictureBox6);
            _DisabledPictureBox(pictureBox7);
            _DisabledPictureBox(pictureBox8);

        }
        private void _EnabledPictureBox(PictureBox CurrentBox)
        {
            CurrentBox.Enabled = true;
        }
         private void _EnabledAllPictureBoxs()
        {
            _EnabledPictureBox(pictureBox0);
            _EnabledPictureBox(pictureBox1);
            _EnabledPictureBox(pictureBox2);
            _EnabledPictureBox(pictureBox3);
            _EnabledPictureBox(pictureBox4);
            _EnabledPictureBox(pictureBox5);
            _EnabledPictureBox(pictureBox6);
            _EnabledPictureBox(pictureBox7);
            _EnabledPictureBox(pictureBox8);
        }
        private void _ChangeCursorToNo()
        {
            this.Cursor = Cursors.No;
        }
        private void _ChangeCursorToDefult()
        {
            this.Cursor = Cursors.Default;
        }

        private List<PictureBox> _GetPictureBoxes()
        {
            List<PictureBox> PictureBox= new List<PictureBox>();
            PictureBox.Add(pictureBox0);
            PictureBox.Add(pictureBox1);
            PictureBox.Add(pictureBox2);
            PictureBox.Add(pictureBox3);
            PictureBox.Add(pictureBox4);
            PictureBox.Add(pictureBox5);
            PictureBox.Add(pictureBox6);
            PictureBox.Add(pictureBox7);
            PictureBox.Add(pictureBox8);

            return PictureBox;
        }

        private List<PictureBox> _GetCells()
        {
            return _GetPictureBoxes();
        }
        private void _PlayTurn(object sender)
        {
            if (clsCell._UpdateCell(Player1, Player2, sender))
            {
                clsCell._UpdateImageCell(Player1, Player2, sender);
                enGameStatus GameStatus = _UpdateGameStatus();

                if (GameStatus == enGameStatus.InProgress) 
                {
                   clsPlayer. _UpdateTurnPlayers(Player1, Player2);
                    clsPlayer._UpdatePlayerRoundName(Player1, Player2,lblPlayerRoundName);
                    _UpdatelblWinnerName(GameStatus, Player1, Player2);
                    return;
                }

                if (GameStatus == enGameStatus.Win)
                {
                    _UpdatelblWinnerName(GameStatus, Player1, Player2);
                    _ChangeCursorToNo();
                    clsCell._SelecteCellsWin(Player1, Player2, _GetCells());

                    _DisabledAllCells();
                    
                    _ShowMessage("Game Over", "Game Over", MessageBoxIcon.Information);
                    
                    return;
                }

                if (GameStatus == enGameStatus.Draw)
                {
                    _UpdatelblWinnerName(GameStatus, Player1, Player2);
                    _ChangeCursorToNo();
                    _DisabledAllCells();
                    _ShowMessage("Game Over", "Game Over", MessageBoxIcon.Information);
                   
                    return;
                }
            }
            else
                _ShowMessage("Error", "Sorry This Cell Is Checked Already. \n Please Checked Another Cell.", MessageBoxIcon.Error);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            _PlayTurn(sender);
        }
        private void clsfrmHome_Load(object sender, EventArgs e)
        {
            _RestartPictureBoxesImages();
            clsPlayer._UpdatePlayerRoundName(Player1,Player2,lblPlayerRoundName);

        }
        private void _RestartPictureBoxeImage(PictureBox CurrentPicturBox)
        {
            CurrentPicturBox.Image = Resources.question_mark_;

        }
        private void _RestartPictureBoxesImages()
        {
            _RestartPictureBoxeImage(pictureBox0);
            _RestartPictureBoxeImage(pictureBox1);
            _RestartPictureBoxeImage(pictureBox2);
            _RestartPictureBoxeImage(pictureBox3);
            _RestartPictureBoxeImage(pictureBox4);
            _RestartPictureBoxeImage(pictureBox5);
            _RestartPictureBoxeImage(pictureBox6);
            _RestartPictureBoxeImage(pictureBox7);
            _RestartPictureBoxeImage(pictureBox8);
        }
        private void _RestartPictureBoxeTage(PictureBox CurrentPicturBox)
        {
            CurrentPicturBox.Tag = "";
        }
        private void _RestartPictureBoxesTags()
        {
            _RestartPictureBoxeTage(pictureBox0);
            _RestartPictureBoxeTage(pictureBox1);
            _RestartPictureBoxeTage(pictureBox2);
            _RestartPictureBoxeTage(pictureBox3);
            _RestartPictureBoxeTage(pictureBox4);
            _RestartPictureBoxeTage(pictureBox5);
            _RestartPictureBoxeTage(pictureBox6);
            _RestartPictureBoxeTage(pictureBox7);
            _RestartPictureBoxeTage(pictureBox8);
        }
        private void _RestartGame()
        {
            _ChangePictureBoxsBackColor();
            _RestartPictureBoxesImages();
            _RestartPictureBoxesTags();

            clsPlayer._RestartPlayers(Player1,Player2);
            clsPlayer._RestartPlayerRoundName(Player1, Player2,lblPlayerRoundName);

            _RestartlblWinnerName();

            _EnabledAllCells();

            _ChangeCursorToDefult();
                
        }
        enum  enGameStatus { Win = 1, Draw = 2, InProgress = 3};
        static private bool _IsSameImageInPictureBoxes(string SymbolPleyer, PictureBox PictureBox1, PictureBox PictureBox2, PictureBox PictureBox3)
        {

            if (
                (PictureBox1.Tag.ToString() == SymbolPleyer) &&
                (PictureBox2.Tag.ToString() == SymbolPleyer) &&
                (PictureBox3.Tag.ToString() == SymbolPleyer)
                )
                return true;

            return false;
        }
        static private void _SelecteSameImageInPictureBoxes(PictureBox PictureBox1, PictureBox PictureBox2, PictureBox PictureBox3)
        {
            PictureBox1.BackColor = Color.Teal;
            PictureBox2.BackColor = Color.Teal;
            PictureBox3.BackColor = Color.Teal;
        }
        private void _ChangePictureBoxBackColor(PictureBox CurrentPictureBox,Color BackColor)
        {
            CurrentPictureBox.BackColor= BackColor;
        }
        private void _ChangePictureBoxsBackColor()
        {
            _ChangePictureBoxBackColor(pictureBox0, Color.Black);
            _ChangePictureBoxBackColor(pictureBox1, Color.Black);
            _ChangePictureBoxBackColor(pictureBox2, Color.Black);
            _ChangePictureBoxBackColor(pictureBox3, Color.Black);
            _ChangePictureBoxBackColor(pictureBox4, Color.Black);
            _ChangePictureBoxBackColor(pictureBox5, Color.Black);
            _ChangePictureBoxBackColor(pictureBox6, Color.Black);
            _ChangePictureBoxBackColor(pictureBox7, Color.Black);
            _ChangePictureBoxBackColor(pictureBox8, Color.Black);
        }
        private bool _IsSameImageInPictureBoxesVertically()
        {
            string Symbol = clsPlayer._GetPlayerRound(Player1,Player2).Symbol;
            if (_IsSameImageInPictureBoxes(Symbol, pictureBox0, pictureBox1, pictureBox2))
                return true;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox3, pictureBox4, pictureBox5))
                return true;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox6, pictureBox7, pictureBox8))
                return true;

            return false;
        }
        private bool _IsSameImageInPictureBoxesHorizontally()
        {
            string Symbol = clsPlayer._GetPlayerRound(Player1, Player2).Symbol;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox0, pictureBox3, pictureBox6))
                return true;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox1, pictureBox4, pictureBox7))
                return true;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox2, pictureBox5, pictureBox8))
                return true;

            return false;
        }
        private bool _IsSameImageInPictureBoxesDiagonally()
        {
            string Symbol = clsPlayer._GetPlayerRound(Player1, Player2).Symbol;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox0, pictureBox4, pictureBox8))
                return true;

            if (_IsSameImageInPictureBoxes(Symbol, pictureBox2, pictureBox4, pictureBox6))
                return true;


            return false;
        }
        private enGameStatus _ChekGameStatus()
        {
            if (_IsSameImageInPictureBoxesVertically())
                return enGameStatus.Win;

            if (_IsSameImageInPictureBoxesHorizontally())
                return enGameStatus.Win;

            if(_IsSameImageInPictureBoxesDiagonally())
                return enGameStatus.Win;

            if (!clsCell._AreAllCellsSelected(_GetCells()))
                return enGameStatus.InProgress;

            return enGameStatus.Draw;

        }
        private void _RestartlblWinnerName()
        {
            lblWinnerName.Text = "Winner Name";
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            _RestartGame();
        }
    }

}
