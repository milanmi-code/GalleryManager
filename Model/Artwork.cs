using Accessibility;
using CommunityToolkit.Mvvm.Input;
using GalleryManager.ViewModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Navigation;
using static System.Net.Mime.MediaTypeNames;

namespace GalleryManager.Model
{
    public class Artwork : ViewModelBase
    {
        public enum ArtworkType { Painting, Sculpture }
        protected static Random random = new Random();

        private List<string> artworkAdjectives = new List<string> { "Colorful", "Bright", "Dark", "Soft", "Bold", "Calm", "Warm", "Cool", "Simple", "Detailed" };
        private List<string> artworkSubjects = new List<string> { "Landscape", "Portrait", "Still Life", "Seascape", "Cityscape", "Forest Scene", "Mountain View", "Flower Garden", "Sunset Sky", "Abstract Shapes" };

        private string _name { get; set; }
        private ArtworkType _type { get; set; }
        private int _price { get; set; }
        private string _image { get; set; }
        private bool _addable { get; set; }
        private bool _removable { get; set; }


        public string Name => _name;
        public ArtworkType Type => _type;
        public int Price => _price;
        public string Image => _image;  

        public bool Addable
        {
            get { return _addable; }
            set { if (Addable != value) { _addable = value; OnPropertyChanged(nameof(Addable)); } }

        }
        public bool Removable
        {
            get { return _removable; }
            set { if (Removable != value) { _removable = value; OnPropertyChanged(nameof(Removable)); } }

        }

        public RelayCommand AddCommand { get; set; }
        public RelayCommand RemoveCommand { get; set; }

        public Artwork()
        {
            _name = artworkAdjectives[random.Next(artworkAdjectives.Count)]+" " + artworkSubjects[random.Next(artworkSubjects.Count)];
            _type = (ArtworkType)random.Next(2);
            _price = random.Next(100, 2001);
            _image = $"assets/artwork{random.Next(0, 30)}.png";
            _addable = true;
        }
    }

    
}
