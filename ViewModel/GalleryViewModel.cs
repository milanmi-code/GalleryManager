using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using GalleryManager.Model;

namespace GalleryManager.ViewModel
{
    public class GalleryViewModel:ViewModelBase
    {
        private GalleryModel _galleryModel;

        public ObservableCollection<Artwork> AllArtworks { get; set; }
        public ObservableCollection<Artwork> SelectedArtworks { get; set; }

        public Artwork Artwork1 => GetSelectedArtwork(0);
        public Artwork Artwork2 => GetSelectedArtwork(1);
        public Artwork Artwork3 => GetSelectedArtwork(2);
        public Artwork Artwork4 => GetSelectedArtwork(3);
        public Artwork Artwork5 => GetSelectedArtwork(4);
        public Artwork Artwork6 => GetSelectedArtwork(5);
        private Artwork GetSelectedArtwork(int index)
        {
            if (index >= 0 && index < SelectedArtworks.Count)
            {
                return SelectedArtworks[index];
            }
            else
            {
                return null;
            }
        }
        private void UpdateDisplay()
        {
            OnPropertyChanged(nameof(Artwork1));
            OnPropertyChanged(nameof(Artwork2));
            OnPropertyChanged(nameof(Artwork3));
            OnPropertyChanged(nameof(Artwork4));
            OnPropertyChanged(nameof(Artwork5));
            OnPropertyChanged(nameof(Artwork6));
        }

        private void UpdateAllArtworks()
        {
            AllArtworks.Clear();
            foreach (var item in _galleryModel.GetArtworks())
            {
                item.AddCommand = new RelayCommand(() =>
                {
                    if (SelectedArtworks.Count < 6)
                    {
                        SelectedArtworks.Add(item); 
                        item.Addable = false;
                        item.Removable = true;
                        UpdateDisplay();
                    }

                });
                item.RemoveCommand = new RelayCommand(() =>
                {
                    if (SelectedArtworks.Contains(item))
                    {
                        SelectedArtworks.Remove(item);
                        item.Addable = true;
                        item.Removable = false;
                        UpdateDisplay();
                    }
                });
                AllArtworks.Add(item);    
            }

        }

        public GalleryViewModel(GalleryModel model)
        {
            _galleryModel = model;

            AllArtworks = new ObservableCollection<Artwork>();
            SelectedArtworks = new ObservableCollection<Artwork>();

            UpdateAllArtworks();
        }
        
        

            
    } 

}

