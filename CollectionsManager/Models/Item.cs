using CollectionsManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string State { get; set; }
        public string Opinion { get; set; }
        public bool IsSold { get; set; }

        public string ImageName { get; set; }

        public Item()
        {
            Id = 0;
            Name = State = Opinion = string.Empty;
            IsSold = false;

            ImageName = string.Empty;
        }

        public static List<Item> LoadItemsOf(string collectionName)
        {
            string collection = DataManager.LoadCollectionData(collectionName);

            List<Item> items = [];
            foreach(string itemData in collection.Split("\r\n").Skip(1))
            {
                if (itemData == "}") break;

                items.Add(new Item
                {
                    Id = int.Parse(itemData.Split(";")[0]),
                    Name = itemData.Split(";")[1],
                    State = itemData.Split(";")[2],
                    Opinion = itemData.Split(";")[3],
                    IsSold = itemData.Split(";")[4] == "Yes",
                    ImageName = itemData.Split(";")[5]
                });
            }

            return items;
        }

        public static Item LoadItem(string collectionName, int itemId)
        {
            List<Item> items = LoadItemsOf(collectionName);
            return items.FirstOrDefault(item => item.Id == itemId)!;
        }

        public static void AddNewItem(Dictionary<string, string> data, string collectionName)
        {
            string id = data["Id"],
                   name = data["Name"],
                   state = data["State"],
                   opinion = data["Opinion"],
                   isSold = data["IsSold"],
                   imageName = data["ImageName"];

            string isSoldText = bool.Parse(isSold) ? "Yes" : "No";
            string itemText = $"{id};{name};{state};{opinion};{isSoldText};{imageName};;";

            for(int i = 1; i <= data.Count - 6; i++)
                itemText += data[$"AdditionalInfo{i}"] + ";";

            DataManager.SaveNewItem(int.Parse(id), itemText, collectionName);
        }

        public static void EditItem(Dictionary<string, string> data, string collectionName)
        {
            string id = data["Id"],
                   name = data["Name"],
                   state = data["State"],
                   opinion = data["Opinion"],
                   isSold = data["IsSold"],
                   imageName = data["ImageName"];

            string isSoldText = bool.Parse(isSold) ? "Yes" : "No";
            string itemText = $"{id};{name};{state};{opinion};{isSoldText};{imageName};;";

            for (int i = 1; i <= data.Count - 6; i++)
                itemText += data[$"AdditionalInfo{i}"] + ";";

            DataManager.EditItem(int.Parse(id), collectionName, itemText);
        }

        public static void DeleteItem(int itemId, string collectionName) =>
            DataManager.DeleteItem(itemId, collectionName);

    }
}
