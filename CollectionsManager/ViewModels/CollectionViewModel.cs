using CollectionsManager.Models;
using CollectionsManager.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CollectionsManager.ViewModels
{
    internal class CollectionViewModel : ObservableObject, IQueryAttributable
    {
        private TopicCollection _topicCollection;
        private string _collectionName;

        private int _itemsNumber;

        public ObservableCollection<ItemViewModel> Items { get; private set; }

        public ICommand GoToSeeDetailsCommand { get; }

        public ICommand DeleteCollectionCommand { get; }

        public ICommand GoToEditCollectionCommand { get; }
        public ICommand GenerateStatsCommand { get; }
        public ICommand ExportDataCommand { get; }
        public ICommand ImportDataCommand { get; }

        public ICommand GoToPreviousCommand { get; }
        public ICommand GoToMainCommand { get; }
        public ICommand GoToAddItemCommand { get; }
        public ICommand ShowWrittingRulesCommand { get; }
        public ICommand AddNewColumnCommand { get; }
        public ICommand SaveChangesCommand { get; }

        public Action<CollectionViewModel>? OnDeleted;

        public string Name
        {
            get => _topicCollection.Name;
            set
            {
                if (_topicCollection.Name != value)
                {
                    _topicCollection.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _topicCollection.Description;
            set
            {
                if (_topicCollection.Description != value)
                {
                    _topicCollection.Description = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CreationDate
        {
            get => _topicCollection.CreationDate;
            set
            {
                if (_topicCollection.CreationDate != value)
                {
                    _topicCollection.CreationDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ColumnName { get; set; }
        public string ColumnDataType { get; set; }
        public string ItemsOfEnumerator { get; set; }

        public CollectionViewModel()
        {
            _topicCollection = new TopicCollection();

            GoToSeeDetailsCommand = new AsyncRelayCommand(GoToSeeDetails);

            DeleteCollectionCommand = new AsyncRelayCommand(DeleteCollection);

            GoToEditCollectionCommand = new AsyncRelayCommand(GoToEditCollection);
            ExportDataCommand = new AsyncRelayCommand(ExportData);
            ImportDataCommand = new AsyncRelayCommand(ImportData);

            GoToPreviousCommand = new AsyncRelayCommand(GoToPrevious);
            GoToMainCommand = new AsyncRelayCommand(GoToMain);
            GoToAddItemCommand = new AsyncRelayCommand(GoToAddItem);
            ShowWrittingRulesCommand = new AsyncRelayCommand(ShowWrittingRules);

            AddNewColumnCommand = new AsyncRelayCommand(AddNewColumn);
            SaveChangesCommand = new AsyncRelayCommand(SaveChanges);

            GenerateStatsCommand = new AsyncRelayCommand(GenerateStats);
        }

        public CollectionViewModel(TopicCollection topicCollection)
        {
            _topicCollection = topicCollection;
            _collectionName = topicCollection.Name;

            GoToSeeDetailsCommand = new AsyncRelayCommand(GoToSeeDetails);

            DeleteCollectionCommand = new AsyncRelayCommand(DeleteCollection);

            GoToEditCollectionCommand = new AsyncRelayCommand(GoToEditCollection);
            ExportDataCommand = new AsyncRelayCommand(ExportData);
            ImportDataCommand = new AsyncRelayCommand(ImportData);

            GoToPreviousCommand = new AsyncRelayCommand(GoToPrevious);
            GoToMainCommand = new AsyncRelayCommand(GoToMain);
            GoToAddItemCommand = new AsyncRelayCommand(GoToAddItem);
            ShowWrittingRulesCommand = new AsyncRelayCommand(ShowWrittingRules);

            AddNewColumnCommand = new AsyncRelayCommand(AddNewColumn);
            SaveChangesCommand = new AsyncRelayCommand(SaveChanges);

            GenerateStatsCommand = new AsyncRelayCommand(GenerateStats);
        }

        private async Task GoToSeeDetails() =>
            await Shell.Current.GoToAsync($"{nameof(CollectionPage)}?name={Uri.EscapeDataString(_topicCollection.Name)}");

        private async Task GoToEditCollection() =>
            await Shell.Current.GoToAsync($"{nameof(EditCollectionPage)}?name={Uri.EscapeDataString(_topicCollection.Name)}");

        private async Task GoToAddItem() =>
            await Shell.Current.GoToAsync($"{nameof(AddNewItemPage)}?name={Uri.EscapeDataString(_topicCollection.Name)}&itemsNumber={_itemsNumber}");

        private async Task GoToPrevious() =>
            await Shell.Current.GoToAsync("..");

        private async Task GoToMain() =>
            await Shell.Current.GoToAsync($"//{nameof(MainPage)}");

        private async Task ShowWrittingRules() =>
            await App.Current.MainPage.DisplayAlert("Rules", """
                General rule: DO NOT USE SEPARATORS (such as "_", ";", etc.).
                You can write name of your new column normally, as a normal human.

                To write items of enumerator properly, here are rules of writting:

                1. Here should be at least 2 items to choose.
                2. All items should be separated by "," selector:
                    new,old,deprecated,... etc.
                """, "OK");

        private async Task GenerateStats() =>
            await Application.Current.MainPage.Navigation.PushAsync(new StatsPage(Items, Name));

        private async Task AddNewColumn()
        {
            string dataType = string.Empty;

            switch (ColumnDataType)
            {
                case "Text":
                    dataType = "str";
                    break;
                case "Number":
                    dataType = "int";
                    break;
                case "Enumerator":
                    dataType = "enum";
                    break;
            }

            Dictionary<string, string> data = new Dictionary<string, string>
            {
                { "ColumnName", ColumnName },
                { "ColumnDataType", dataType },
                { "ItemsOfEnumerator", ItemsOfEnumerator }
            };

            if (!string.IsNullOrEmpty(ColumnName) && !string.IsNullOrEmpty(ColumnDataType))
            {
                if (ColumnDataType == "Enumerator")
                {
                    if (ItemsOfEnumerator.Contains(","))
                    {
                        TopicCollection.AddNewColumnOfDataToCollection(_collectionName, data);

                        await Application.Current.MainPage.DisplayAlert("Success", "New column of data has been added!", "OK");
                    }
                    else await Application.Current.MainPage.DisplayAlert("Failed", "Here should be at least 2 items to add. Please try again.", "OK");
                }
                else
                {
                    TopicCollection.AddNewColumnOfDataToCollection(_collectionName, data);

                    await Application.Current.MainPage.DisplayAlert("Success", "New column of data has been added!", "OK");
                }
            } else if(Items.Count == 0) await Application.Current.MainPage.DisplayAlert("Failed", "You should have at least 1 item to add new column", "OK");
            else await Application.Current.MainPage.DisplayAlert("Failed", "You have to fill all info about new column", "OK");
        }

        private async Task SaveChanges()
        {
            Dictionary<string, string> data = new Dictionary<string, string>
            {
                { "Name", _collectionName },
                { "NewName", Name },
                { "CreationDate", CreationDate },
                { "Description", Description }
            };

            TopicCollection.EditCollection(data);

            await Application.Current.MainPage.DisplayAlert("Success!", "Collection has been edited!", "OK");

            await Shell.Current.GoToAsync("..");
        }

        private async Task DeleteCollection()
        {
            TopicCollection.DeleteCollection(_topicCollection.Name);

            await Application.Current.MainPage.DisplayAlert("Success!", "Collection has been deleted!", "OK");

            OnDeleted?.Invoke(this);
        }

        private async Task ExportData()
        {
            var sb = new StringBuilder();

            sb.AppendLine($"{Name};{CreationDate};{Description}{{");

            foreach (var item in Items)
            {
                string IsSoldText = item.IsSold ? "Yes" : "No";
                sb.Append($"{item.Id};{item.Name};{item.State};{item.Opinion};{IsSoldText};{item.ImageName};;");

                if (item.Additionals != null)
                    foreach (var add in item.Additionals)
                        if (add.DataType == "enum") sb.Append($"{add.Name}_{add.DataType}:{string.Join(",", add.Options)}|{add.Value};");
                        else sb.Append($"{add.Name}_{add.DataType}:{add.Value};");

                sb.AppendLine();
            }

            sb.AppendLine("}");

            var path = Path.Combine(FileSystem.AppDataDirectory, $"{Name}.txt");
            File.WriteAllText(path, sb.ToString());

            await Application.Current.MainPage.DisplayAlert("Export", "Collection has been exported!", "OK");
        }

        private async Task ImportData()
        {
            var file = await FilePicker.PickAsync();
            if (file == null) return;

            var lines = File.ReadAllLines(file.FullPath);

            var existing = Item.LoadItemsOf(_topicCollection.Name)
                .Select(x => $"{x.Name}|{x.State}")
                .ToHashSet();

            bool inItems = false;

            foreach (var line in lines)
            {
                if (line.EndsWith("{"))
                {
                    inItems = true;
                    continue;
                }

                if (line == "}")
                {
                    inItems = false;
                    continue;
                }

                if (!inItems) continue;

                var parts = line.Split(';', StringSplitOptions.None);

                if (parts.Length < 6) continue;

                var data = new Dictionary<string, string>
                {
                    { "Id", parts[0] },
                    { "Name", parts[1] },
                    { "State", parts[2] },
                    { "Opinion", parts[3] },
                    { "IsSold", (parts[4] == "Yes").ToString() },
                    { "ImageName", parts[5] }
                };

                if (parts.Length > 7)
                {
                    int index = 1;
                    for(int i = 7; i < parts.Length - 1; i++)
                    {
                        var additionalData = parts[i].Split(":");

                        data.Add($"AdditionalInfo{index}", $"{additionalData[0]}:{additionalData[1]}");

                        index++;
                    }
                }

                string name = parts[1];

                string key = $"{parts[1]}|{parts[2]}";

                int itemId;

                if (!existing.Contains(key))
                {
                    Item.AddNewItem(data, _topicCollection.Name);

                    var addedItem = Item.LoadItemsOf(_topicCollection.Name)
                        .Last(x => x.Name == name && x.State == parts[2]);

                    itemId = addedItem.Id;

                    existing.Add(key);
                }
                else
                {
                    var existingItem = Item.LoadItemsOf(_topicCollection.Name)
                        .First(x => x.Name == name && x.State == parts[2]);

                    itemId = existingItem.Id;
                }
            }

            OnItemsChanged();

            await Application.Current.MainPage.DisplayAlert("Import", "Collection has been imported", "OK");
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("name"))
            {
                _topicCollection = TopicCollection.LoadCollection(Uri.UnescapeDataString(query["name"].ToString()!));
                _collectionName = Uri.UnescapeDataString(query["name"].ToString()!);

                OnItemsChanged();

                _itemsNumber = Items.Count;

                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(CreationDate));
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(Items));
            }
        }

        private void OnItemsChanged()
        {
            var items = Item.LoadItemsOf(_topicCollection.Name);

            Items = new ObservableCollection<ItemViewModel>();
            foreach (var item in items)
            {
                var itemVM = new ItemViewModel(item, _topicCollection.Name);

                itemVM.OnDeleted = (deletedItem) =>
                    Items.Remove(deletedItem);

                itemVM.OnCheckedSoldOrUnsold = (checkedItem) =>
                {
                    var sorted = Items
                        .OrderBy(item => item.IsSold)
                        .ToList();

                    Items.Clear();

                    foreach (var item in sorted)
                        Items.Add(item);
                };

                Items.Add(itemVM);

                var sorted = Items
                        .OrderBy(item => item.IsSold)
                        .ToList();

                Items.Clear();

                foreach (var itemInSorted in sorted)
                    Items.Add(itemInSorted);
            }
            OnPropertyChanged(nameof(Items));
        }
    }
}
