using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using GameOfLife.Core;

namespace GameOfLife
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Game game;
        private Border[,] cells;
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            game = new Game();
            cells = new Border[game.Rows, game.Cols];
            CreateGameGrid();
            Update();

            timer = new DispatcherTimer()
            {
                Interval = TimeSpan
            }
        }

        private void CreateGameGrid()
        {
            gameGrid.Children.Clear();
            gameGrid.Rows = game.Rows;
            gameGrid.Columns = game.Cols;
            for (int i=0; i<game.Rows; i++)
            {
                for (int j=0; j<game.Cols; j++)
                {
                    Border border = new Border
                    {
                        Background = Brushes.Black,
                        BorderBrush = Brushes.DimGray,
                        BorderThickness = new Thickness(0.3)
                    };


                    int iCaptured = i, jCaptured = j;
                    border.MouseLeftButtonDown += (o, e) => CellClick(iCaptured, jCaptured);
                    cells[i, j] = border;
                    gameGrid.Children.Add(border);
                }
            }
        }
        private void Update()
        {
            for (int i=0; i <game.Rows; i++)
            {
                for (int j=0; j < game.Cols; j++)
                {
                    if (game.Grid[i, j])
                    {

                    }
                }
            }
        }
        private void CellClick(int row, int col)
        {
            if (timer.IsEnabled) return;
            game.ToggleCell(row, col);
            Update();
        }

        private void StartButtonClick(object )
        {
            timer.Start();
        }

        private void StopButtonClick(int row, int col)
        {
            timer.Stop();
        }


    }
}
