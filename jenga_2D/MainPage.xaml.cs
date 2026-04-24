using Microsoft.Maui.Controls;

namespace jenga_2D;

public partial class MainPage : ContentPage
{
    const int SIZE = 5;
    int[,] grid = new int[SIZE, SIZE];

    bool isPlayer1 = true;
    bool gameOver = false;

    public MainPage()
    {
        InitializeComponent();
        BuildBoard();
    }

    void BuildBoard()
    {
        BoardGrid.Children.Clear();
        BoardGrid.RowDefinitions.Clear();
        BoardGrid.ColumnDefinitions.Clear();

        for (int i = 0; i < SIZE; i++)
        {
            BoardGrid.RowDefinitions.Add(new RowDefinition { Height = 70 });
            BoardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = 70 });
        }

        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                var cell = new Border
                {
                    BackgroundColor = Colors.LightGray,
                    Stroke = Colors.Black,
                    StrokeThickness = 1
                };

                int c = col;

                var tap = new TapGestureRecognizer();
                tap.Tapped += (s, e) => Drop(c);

                cell.GestureRecognizers.Add(tap);

                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, col);

                BoardGrid.Children.Add(cell);
            }
        }
    }

    void Drop(int col)
    {
        if (gameOver) return;

        for (int row = SIZE - 1; row >= 0; row--)
        {
            if (grid[row, col] == 0)
            {
                int player = isPlayer1 ? 1 : 2;
                grid[row, col] = player;

                var piece = new Border
                {
                    BackgroundColor = player == 1 ? Colors.Cyan : Colors.White
                };

                Grid.SetRow(piece, row);
                Grid.SetColumn(piece, col);

                BoardGrid.Children.Add(piece);

                if (CheckWin(row, col, player))
                {
                    gameOver = true;
                    StatusLabel.Text = player == 1 ? "Ciano venceu!" : "Branco venceu!";
                    return;
                }

                isPlayer1 = !isPlayer1;
                StatusLabel.Text = isPlayer1 ? "Vez: Ciano" : "Vez: Branco";

                return;
            }
        }
    }

    bool CheckWin(int r, int c, int p)
    {
        return CheckDir(r, c, p, 1, 0) ||
               CheckDir(r, c, p, 0, 1) ||
               CheckDir(r, c, p, 1, 1) ||
               CheckDir(r, c, p, 1, -1);
    }

    bool CheckDir(int r, int c, int p, int dr, int dc)
    {
        int count = 1;
        count += Count(r, c, p, dr, dc);
        count += Count(r, c, p, -dr, -dc);
        return count >= 4;
    }

    int Count(int r, int c, int p, int dr, int dc)
    {
        int count = 0;
        r += dr;
        c += dc;

        while (r >= 0 && r < SIZE && c >= 0 && c < SIZE && grid[r, c] == p)
        {
            count++;
            r += dr;
            c += dc;
        }

        return count;
    }

    void OnResetClicked(object sender, EventArgs e)
    {
        grid = new int[SIZE, SIZE];
        isPlayer1 = true;
        gameOver = false;

        StatusLabel.Text = "Vez: Ciano";

        BuildBoard();
    }
}