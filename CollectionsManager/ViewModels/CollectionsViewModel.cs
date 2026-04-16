using CollectionsManager.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CollectionsManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Diagnostics;

namespace CollectionsManager.ViewModels
{
    internal class CollectionsViewModel : ObservableObject
    {
        public ObservableCollection<CollectionViewModel> AllCollections { get; }

        public ICommand AddNewCollectionCommand { get; }

        public string CollectionNameToAdd { get; set; }

        public CollectionsViewModel()
        {
            AllCollections = new ObservableCollection<CollectionViewModel>();

            var collections = TopicCollection.LoadAllCollections();

            foreach (var collection in collections)
            {
                var collectionVM = new CollectionViewModel(collection);

                collectionVM.OnDeleted = (deletedCollection) =>
                {
                    AllCollections.Remove(deletedCollection);
                };

                AllCollections.Add(collectionVM);
            }

            AddNewCollectionCommand = new AsyncRelayCommand(AddNewCollection);
            CollectionNameToAdd = string.Empty;
        }

        private async Task AddNewCollection()
        {
            string newName = string.Empty;
            if(AllCollections.Any(collection => collection.Name == CollectionNameToAdd))
            {
                bool result = await Application.Current.MainPage.DisplayAlert("Question", "Are you sure you want add collection with the same name?", "Yes", "No");

                if(result)
                {
                    newName = DataManager.SaveNewCollectionAndGetName(CollectionNameToAdd);

                    CollectionNameToAdd = string.Empty;
                    OnPropertyChanged(nameof(CollectionNameToAdd));

                    ManageAddingNewCollection(newName);
                }
            } else
            {
                newName = DataManager.SaveNewCollectionAndGetName(CollectionNameToAdd);

                CollectionNameToAdd = string.Empty;
                OnPropertyChanged(nameof(CollectionNameToAdd));

                ManageAddingNewCollection(newName);
            }
        }

        private void ManageAddingNewCollection(string newName)
        {
            var newCollectionVM = new CollectionViewModel(new TopicCollection
            {
                Name = newName,
                CreationDate = DateTime.Now.ToString("dd.MM.yy HH:mm"),
                Description = string.Empty,
                Items = []
            });

            newCollectionVM.OnDeleted = (deletedCollection) =>
            {
                AllCollections.Remove(deletedCollection);
            };

            AllCollections.Add(newCollectionVM);
        }
    }
}
