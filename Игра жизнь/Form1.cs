using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Игра_жизнь
{
    public partial class Form1 : Form
    {
        private const int Width = 2000;
        private const int Height = 2000;
        private const int CellSize = 10;
        private int[,] lastField = new int[Width + 2, Height + 2];
        private int[,] curField = new int[Width + 2, Height + 2];
        Graphics g;
        Pen p;
        Brush brushWhite, brushGreen;

        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Height = CellSize * Height + Height;
            pictureBox1.Width = CellSize * Width + Width;
            pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(pictureBox1.Image);
            p = new Pen(Color.Black);
            brushGreen = new SolidBrush(Color.Green);
            brushWhite = new SolidBrush(Color.White);
            StartGame();
        }

        private void StartGame()
        {
            FillField();
            DrawField();
            timer1.Enabled = true;
            timer1.Interval = 10;
            timer1.Stop();
        }

        private void FillField()
        {
            var rand = new Random();
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    curField[col, row] = rand.Next(2);
                }
            }
            for (int col = 0; col <= Width + 1; col++)
            {
                curField[col, 0] = 0;
                curField[col, Height + 1] = 0;
                lastField[col, 0] = 0;
                lastField[col, Height + 1] = 0;
            }
            for (int row = 0; row <= Height + 1; row++)
            {
                curField[0, row] = 0;
                curField[Width + 1, row] = 0;
                lastField[0, row] = 0;
                lastField[Width + 1, row] = 0;
            }
        }

        private void DrawField()
        {
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    if (curField[col, row] == 0)
                        DrawEmptyCell(col, row);
                    else
                        DrawFilledCell(col, row);
                }
            }
            this.Refresh();
        }

        private void DrawEmptyCell(int col, int row)
        {
            var x = (col) * CellSize + 1;
            var y = (row) * CellSize + 1;
            g.DrawRectangle(p, x, y, CellSize, CellSize);
            g.FillRectangle(brushWhite, x + 2, y + 2, CellSize - 3, CellSize - 3);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshArrays();
            DrawField();
        }

        private void DrawFilledCell(int col, int row)
        {
            var x = (col) * CellSize + 1;
            var y = (row) * CellSize + 1;
            g.DrawRectangle(p, x, y, CellSize, CellSize);
            g.FillRectangle(brushGreen, x + 2, y + 2, CellSize - 3, CellSize - 3);
        }

        private void RefreshArrays()
        {
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    lastField[col, row] = curField[col, row];
                }
            }
            RefillArray();
        }

        private void RefillArray()
        {
            for (int col = 1; col <= Width; col++)
            {
                for (int row = 1; row <= Height; row++)
                {
                    if (lastField[col, row] == 0)
                    {
                        if (GetEmptyCellStatus(col, row))
                            curField[col, row] = 1;
                    }
                    else
                    {
                        if (!GetAliveCellStatus(col, row))
                            curField[col, row] = 0;
                    }
                }
            }
        }
        private bool GetAliveCellStatus(int col, int row)
        {
            var neighbours = 0;
            for (int i = col - 1; i <= col + 1; i++)
            {
                for (int j = row - 1; j <= row + 1; j++)
                {
                    if (lastField[i, j] != 0)
                        neighbours++;
                }
            }
            neighbours--; //т.к. саму клетку мы считаем тоже
            if (neighbours < 2) return false;
            if (neighbours > 3) return false;
            return true;
        }

        private bool GetEmptyCellStatus(int col, int row)
        {
            var neighbours = 0;
            for (int i = col - 1; i <= col + 1; i++)
            {
                for (int j = row - 1; j <= row + 1; j++)
                {
                    if (lastField[i, j] != 0)
                        neighbours++;
                }
            }
            if (neighbours == 3) return true;
            return false;
        }
    }
}
