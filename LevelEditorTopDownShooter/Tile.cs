using System;
using System.ComponentModel;
namespace LevelEditorTopDownShooter
{
	public class Tile : INotifyPropertyChanged
	{
		private TileType _type = TileType.Empty;
		public TileType Type
		{
			get => _type;
			set
			{
				if (_type == value) return;
				_type = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Type)));
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;
	}
}
