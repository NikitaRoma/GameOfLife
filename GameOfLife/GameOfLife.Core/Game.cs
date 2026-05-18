using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife.Core
{
    public class Game
    {
        public int Rows { get; }
        public int Cols { get; }

        public int Generation { get; private set; }

        private bool[,] _grid;
        private bool[,] _nextGrid;
        public bool[,] Grid => (bool[,])_grid.Clone();

        public Game(int rows = 20, int cols = 30)
        {
            Rows = rows;
            Cols = cols;
            Generation = 1;
            _grid = new bool[Rows, Cols];
            _nextGrid = new bool[Rows, Cols];
        }

        public void NextGeneration()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    int count = CountNeighbor(i, j);

                    if (_grid[i, j])
                    {
                        if (count == 2 || count == 3) _nextGrid[i, j] = true;
                        else _nextGrid[i, j] = false;

                    }
                    else
                    {
                        if (count == 3) _nextGrid[i, j] = true;
                        else _nextGrid[i, j] = false;
                    }
                }
            }

            Array.Copy(_nextGrid, _grid, _grid.Length);
            Generation++;
        }

        private int CountNeighbor(int row, int col)
        {
            int count = 0;

            for (int i=-1; i <= 1; i++)
            {
                for (int j=-1; j <= 1; j++)
                {
                    if (i == 0 && j == 0) continue;
                    int trgRow = row + i, trgCol = col+j;
                    if (IsaValid(trgRow, trgCol)) continue;
                    if (_grid[trgRow, trgCol]) count++;
                }
            }
            return count;
        }

        private bool IsaValid(int row, int col)
        {
            if (row < 0 || col < 0 || row >= Rows || col >= Cols) return false;
            return true;
        }

        public void ToggleCell(int row, int col)
        {
            if (IsaValid(row, col)) return;
            _grid[row, col] = !_grid[row, col];
        }

        public void Clear()
        {
            Array.Clear(_grid, 0, _grid.Length); Generation = 1;
        }
    }
}
