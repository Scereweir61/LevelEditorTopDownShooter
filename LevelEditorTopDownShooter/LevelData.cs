using System;
using System.Drawing.Text;
namespace LevelEditorTopDownShooter
{
    public class LevelData
    {
        public int Columns { get; set; }
        public int Rows { get; set; }
        public List<String> Map { get; set; } = new();
    }
}
