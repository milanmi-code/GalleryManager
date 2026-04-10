using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GalleryManager.Model
{
    public class GalleryModel
    {
        private List<Artwork> _artwork;  

        private void GenerateArtworks()
        {
            for (int i = 0; i < 12; i++)
            {
                _artwork.Add(new Artwork()); 
            }
        }
        public Artwork GetArtwork(int index) {
            if (index >= 0 && index < 13)
            {
                return _artwork[index];
            }
            else return null;
        }

        public List<Artwork> GetArtworks() {
            List<Artwork> newlist = _artwork;
            return newlist; 
        }

        public GalleryModel() {
        _artwork = new List<Artwork>();
        GenerateArtworks();
        }
    }
}
