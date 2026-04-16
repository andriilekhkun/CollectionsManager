using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    internal class TopicCollection
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string CreationDate { get; set; }

        public List<Item> Items { get; set; }

        public TopicCollection()
        {
            Name = Description = CreationDate = string.Empty;

            Items = new List<Item>();
        }

        public static IEnumerable<TopicCollection> LoadAllCollections()
        {
            var data = DataManager.LoadAllData();

            if (string.IsNullOrEmpty(data))
                return [];

            var list = new List<TopicCollection>();
            foreach (var collection in data.Split("\r\n\r\n"))
            {
                string collectionInfo = collection.Split("{")[0];
                list.Add(new TopicCollection
                {
                    Name = collectionInfo.Split(";")[0],
                    CreationDate = collectionInfo.Split(";")[1],
                    Description = collectionInfo.Split(";")[2],
                    Items = []
                });
            }

            return list;
        }

        public static TopicCollection LoadCollection(string collectionName)
        {
            string collection = DataManager.LoadCollectionData(collectionName);

            string collectionInfo = collection.Split('{')[0];
            return collection != string.Empty ? new TopicCollection
            {
                Name = collectionInfo.Split(";")[0],
                CreationDate = collectionInfo.Split(";")[1],
                Description = collectionInfo.Split(";")[2],
            } : new TopicCollection();
        }

        public static void EditCollection(Dictionary<string, string> data) =>
            DataManager.EditCollectionData(data);

        public static void DeleteCollection(string collectionName) =>
            DataManager.DeleteCollection(collectionName);

        public static void AddNewColumnOfDataToCollection(string collectionName, Dictionary<string, string> data) =>
            DataManager.AddNewAdditionalInfoToCollection(collectionName, data);
    }
}
