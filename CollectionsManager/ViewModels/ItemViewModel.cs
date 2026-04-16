using CollectionsManager.Models;
using CollectionsManager.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CollectionsManager.ViewModels
{
    public class ItemViewModel : ObservableObject, IQueryAttributable
    {
        private Item _item;

        private string _collectionName;
        private int _itemsNumber;

        private ImageSource _image;

        public ObservableCollection<AdditionalInfoViewModel> Additionals { get; set; }

        public ICommand GoToSeeInfoCommand { get; }
        public ICommand GoToEditInfoCommand { get; }

        public ICommand CheckAsSoldOrUnsoldCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand AddImageCommand { get; }

        public ICommand EditItemCommand { get; }

        public ICommand AddNewItemCommand { get; }

        public string IsSoldText { get; set; }

        public Action<ItemViewModel>? OnDeleted;
        public Action<ItemViewModel>? OnCheckedSoldOrUnsold;

        public int Id
        {
            get => _item.Id;
            set
            {
                if(_item.Id != value)
                {
                    _item.Id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _item.Name;
            set
            {
                if(_item.Name != value)
                {
                    _item.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string State
        {
            get => _item.State;
            set
            {
                if (_item.State != value)
                {
                    _item.State = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Opinion
        {
            get => _item.Opinion;
            set
            {
                if(_item.Opinion != value)
                {
                    _item.Opinion = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSold
        {
            get => _item.IsSold;
            set
            {
                if(_item.IsSold != value)
                {
                    _item.IsSold = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImageName
        {
            get => _item.ImageName;
            set
            {
                if(_item.ImageName != value)
                {
                    _item.ImageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public ImageSource Image
        {
            get => _image;
            set
            {
                _image = value;
                OnPropertyChanged();
            }
        }

        public ItemViewModel()
        {
            _item = new Item();

            Image = "no_image.png";
            ImageName = "no_image.png";

            GoToSeeInfoCommand = new AsyncRelayCommand(GoToSeeInfo);
            GoToEditInfoCommand = new AsyncRelayCommand(GoToEditInfo);

            CheckAsSoldOrUnsoldCommand = new RelayCommand(CheckAsSoldOrUnsold);
            DeleteItemCommand = new AsyncRelayCommand(DeleteItem);

            AddImageCommand = new AsyncRelayCommand(AddImage);
            AddNewItemCommand = new AsyncRelayCommand(AddNewItem);

            EditItemCommand = new AsyncRelayCommand(EditItem);
        }

        public ItemViewModel(Item item, string collectionName)
        {
            _item = item;
            _collectionName = collectionName;

            Additionals = new ObservableCollection<AdditionalInfoViewModel>(
                AdditionalInfo.LoadAddInfoOf(item.Id, collectionName)
                    .Select(x => new AdditionalInfoViewModel(x))
            );

            ImageName = item.ImageName;
            if (!string.IsNullOrEmpty(ImageName))
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, ImageName);

                Image = File.Exists(path)
                    ? ImageSource.FromFile(path)
                    : "no_image.png";
            }
            else
            {
                Image = "no_image.png";
            }

            GoToSeeInfoCommand = new AsyncRelayCommand(GoToSeeInfo);
            GoToEditInfoCommand = new AsyncRelayCommand(GoToEditInfo);

            CheckAsSoldOrUnsoldCommand = new RelayCommand(CheckAsSoldOrUnsold);
            DeleteItemCommand = new AsyncRelayCommand(DeleteItem);

            AddImageCommand = new AsyncRelayCommand(AddImage);

            AddNewItemCommand = new AsyncRelayCommand(AddNewItem);

            EditItemCommand = new AsyncRelayCommand(EditItem);
        }

        private async Task GoToSeeInfo() =>
            await Shell.Current.GoToAsync($"{nameof(ItemPage)}?id={_item.Id}&name={Uri.EscapeDataString(_collectionName)}");

        private async Task GoToEditInfo() =>
            await Shell.Current.GoToAsync($"{nameof(EditItemPage)}?id={_item.Id}&name={Uri.EscapeDataString(_collectionName)}");

        private async Task AddImage()
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz zdjęcie",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(result.FileName)}";
                var newPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using var stream = await result.OpenReadAsync();
                using var newStream = File.OpenWrite(newPath);
                await stream.CopyToAsync(newStream);

                ImageName = fileName;

                Image = ImageSource.FromFile(newPath);
            }
        }

        private async Task AddNewItem()
        {
            var data = CreateDictionaryWithValues("add");

            var lines = DataManager.LoadCollectionData(_collectionName).Split("\r\n").ToList();

            bool isNameExists = false;
            for(int i = 1; i < lines.Count - 1; i++)
            {
                if (lines[i].Split(";")[1] == data["Name"])
                {
                    isNameExists = true;
                    break; 
                }
            }

            if (isNameExists)
            {
                bool result = await Application.Current.MainPage.DisplayAlert("Question", "Are you sure you want to add item with the same name?", "Yes", "No");

                if (result)
                {
                    Item.AddNewItem(data, _collectionName);
                    await Application.Current.MainPage.DisplayAlert("Success!", "New item has been added!", "OK");
                }
            }
            else
            {
                Item.AddNewItem(data, _collectionName);
                await Application.Current.MainPage.DisplayAlert("Success!", "New item has been added!", "OK");
            }

            await Shell.Current.GoToAsync("..");
        }

        private async Task EditItem()
        {
            Dictionary<string, string> data = CreateDictionaryWithValues("edit");

            Item.EditItem(data, _collectionName);

            await Application.Current.MainPage.DisplayAlert("Success!", "New item has been edited!", "OK");
            await Shell.Current.GoToAsync("..");
        }

        private void CheckAsSoldOrUnsold()
        {
            IsSold = !IsSold;
            OnPropertyChanged(nameof(IsSold));

            DataManager.ChangeSoldOrUnsold(Id, _collectionName);

            OnCheckedSoldOrUnsold?.Invoke(this);
        }

        private async Task DeleteItem()
        {
            Item.DeleteItem(Id, _collectionName);

            await Application.Current.MainPage.DisplayAlert("Success!", "Item has been deleted!", "OK");
            OnDeleted?.Invoke(this);
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("id") && query.ContainsKey("name"))
            {
                string name = Uri.UnescapeDataString(query["name"].ToString()!);
                int id = int.Parse(query["id"].ToString()!);

                _collectionName = name;

                _item = Item.LoadItem(name, id);

                Additionals = new ObservableCollection<AdditionalInfoViewModel>(
                    AdditionalInfo.LoadAddInfoOf(id, name).Select(additional => new AdditionalInfoViewModel(additional))
                );

                IsSoldText = _item.IsSold ? "Yes" : "No";

                ImageName = _item.ImageName;
                if (!string.IsNullOrEmpty(ImageName))
                {
                    var path = Path.Combine(FileSystem.AppDataDirectory, ImageName);

                    Image = File.Exists(path)
                        ? ImageSource.FromFile(path)
                        : "no_image.png";
                }
                else
                {
                    Image = "no_image.png";
                }

                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(Opinion));
                OnPropertyChanged(nameof(IsSold));
                OnPropertyChanged(nameof(IsSoldText));

                OnPropertyChanged(nameof(Additionals));
            } 
            else if(query.ContainsKey("name") && query.ContainsKey("itemsNumber"))
            {
                string name = Uri.UnescapeDataString(query["name"].ToString()!);
                int itemsNumber = int.Parse(query["itemsNumber"].ToString()!);

                _itemsNumber = itemsNumber;
                _collectionName = name;

                var lines = DataManager.LoadCollectionData(_collectionName)
                    .Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

                var firstItemLine = lines
                    .Skip(1)
                    .FirstOrDefault(line =>
                        line.Contains(";") &&
                        int.TryParse(line.Split(";")[0], out _)
                    );

                if (firstItemLine != null)
                {
                    int firstIdInList = int.Parse(firstItemLine.Split(";")[0]);

                    Additionals = new ObservableCollection<AdditionalInfoViewModel>(
                        AdditionalInfo.LoadAddInfoOf(firstIdInList, _collectionName)
                            .Select(x => new AdditionalInfoViewModel(x))
                    );
                }
                else
                {
                    Additionals = new ObservableCollection<AdditionalInfoViewModel>();
                }

                OnPropertyChanged(nameof(Additionals));

                if (!string.IsNullOrEmpty(ImageName))
                {
                    var path = Path.Combine(FileSystem.AppDataDirectory, ImageName);

                    Image = File.Exists(path)
                        ? ImageSource.FromFile(path)
                        : "no_image.png";
                }
                else
                {
                    Image = "no_image.png";
                }
            }
        }

        public Dictionary<string, string> CreateDictionaryWithValues(string whatDoYouWantToDo)
        {
            Dictionary<string, string> data = new Dictionary<string, string>
            {
                { "Id", whatDoYouWantToDo == "add" ? (_itemsNumber + 1).ToString() : _item.Id.ToString() },
                { "Name", Name },
                { "State", State },
                { "Opinion", Opinion },
                { "IsSold", (IsSoldText == "Yes").ToString() },
                { "ImageName", ImageName }
            };

            if (Additionals.Count > 0)
            {
                int index = 1;
                foreach (var additional in Additionals)
                {
                    string additionalValue = string.Empty;
                    if (additional.DataType == "enum")
                    {
                        for (int i = 0; i < additional.Options.Count; i++)
                        {
                            additionalValue += additional.Options[i].ToString();
                            if (i != additional.Options.Count - 1) additionalValue += ",";
                            else additionalValue += $"|{additional.Value}";
                        }
                    }
                    else additionalValue = additional.Value;

                    data.Add($"AdditionalInfo{index}", $"{additional.Name}_{additional.DataType}:{additionalValue}");

                    index++;
                }
            }

            return data;
        }
    }
}
