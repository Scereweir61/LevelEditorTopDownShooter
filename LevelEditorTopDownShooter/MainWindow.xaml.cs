using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
namespace LevelEditorTopDownShooter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int Columns = 20;
        private const int Rows = 15;
        private TileType _currentTool = TileType.Wall;
        private readonly Stack<List<TileChange>> _undo = new();
        private readonly Stack<List<TileChange>> _redo = new();
        private List<TileChange> _stroke = new();
        public ObservableCollection<Tile> Tiles { get; } = new();
        public MainWindow()
        {
            InitializeComponent();

            for (int i = 0; i < (Columns * Rows); i++)
            {
                Tiles.Add(new Tile());
            }

            DataContext = this;
        }
        private void Tool_Checked(object sender, RoutedEventArgs e)
        {
            var button = (RadioButton)sender;
            _currentTool = Enum.Parse<TileType>((string)button.Tag);
        }

        void Tile_Down(object s, MouseButtonEventArgs e)
        {
            _stroke = new();
            Paint(s);
        }
        void Tile_Enter(object s, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) Paint(s);
        }
        void Paint(object s)
        {
            var tile = (Tile)((FrameworkElement)s).DataContext;
            if (_currentTool == TileType.Player)
            {
                foreach(Tile Tile in Tiles)
                {
                    if (Tile.Type == TileType.Player)
                    {
                        SetTile(Tile, TileType.Empty);
                    }
                }
            }
            SetTile(tile, _currentTool);
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var level = new LevelData { Columns = Columns, Rows = Rows };
            for (int y = 0; y < Rows;  y++)
            {
                string line = "";
                for (int x = 0; x < Columns; x++)
                {
                    line += (char)Tiles[y * Columns + x].Type;
                }
                level.Map.Add(line);
            }

            var dialog = new SaveFileDialog { Filter = "Level files|*.json" };
            if (dialog.ShowDialog() == true)
            {
                File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(level));
            }
        }
        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Level files|*.json";
            open.Title = "Select a File";
            if (open.ShowDialog() == true)
            {
                try
                {
                    string fileText = File.ReadAllText(open.FileName);
                    LevelData? level = JsonSerializer.Deserialize<LevelData>(fileText);

                    if (level == null || level.Columns != Columns || level.Rows != Rows)
                    {
                        MessageBox.Show("That level doesn't match the grid size.");
                        return;
                    }
                    _stroke = new();
                    for (int y = 0; y < Rows; y++)
                    {
                        for (int x = 0; x < Columns; x++)
                        {
                            SetTile(Tiles[y * Columns + x], (TileType)level.Map[y][x]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Couldn't load that file: " + ex.Message);
                }
            }
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure?", "Confirm", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _stroke = new();
                foreach (Tile tile in Tiles)
                {
                    SetTile(tile, TileType.Empty);
                }
            }
        }
        private void SetTile(Tile tile, TileType newType)
        {
            if (tile.Type == newType)
            {
                return;
            }
            if (_stroke.Count == 0)
            {
                _undo.Push(_stroke);
                _redo.Clear();
            }

            _stroke.Add(new TileChange(tile, tile.Type, newType));
            tile.Type = newType;
        }
        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if (_undo.Count == 0)
            {
                return;
            }
            _stroke = new();
            var changes = _undo.Pop();

            for (int i = changes.Count - 1; i >= 0; i--)
            {
                changes[i].Tile.Type = changes[i].OldType;
            }

            _redo.Push(changes);
        }
        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            if (_redo.Count == 0)
            {
                return;
            }
            _stroke = new();
            var changes = _redo.Pop();

            for (int i = changes.Count - 1; i >= 0; i--)
            {
                changes[i].Tile.Type = changes[i].NewType;
            }

            _undo.Push(changes);
        }
    }
}