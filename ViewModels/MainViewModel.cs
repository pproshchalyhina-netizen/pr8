using System.Collections.ObjectModel;
using ClothingCatalog.Models;

namespace ClothingCatalog.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<ClothingItem> Items { get; set; }

        public MainViewModel()
        {
            Items = new ObservableCollection<ClothingItem>();
        }

        public void AddItem(string brand, string model, string size, string color)
        {
            Items.Add(new ClothingItem
            {
                Brand = brand,
                Model = model,
                Size = size,
                Color = color
            });
        }
    }
}
