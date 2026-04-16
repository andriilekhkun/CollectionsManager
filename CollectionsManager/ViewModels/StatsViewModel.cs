using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    class StatsViewModel
    {
        public string CollectionName { get; set; }

        public int TotalItems { get; set; }
        public int SoldItems { get; set; }
        public int UnsoldItems { get; set; }

        public StatsViewModel(ObservableCollection<ItemViewModel> items, string collectionName)
        {
            CollectionName = collectionName;

            TotalItems = items.Count;
            SoldItems = items.Count(item => item.IsSold);
            UnsoldItems = TotalItems - SoldItems;
        }
    }
}
