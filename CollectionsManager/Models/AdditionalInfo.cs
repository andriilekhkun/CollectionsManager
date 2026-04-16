using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    public class AdditionalInfo
    {
        public string Name { get; set; }
        public string DataType { get; set; }
        public string Value { get; set; }

        public List<string> Options { get; set; }

        public AdditionalInfo() 
        {
            Name = DataType = Value = string.Empty;
            Options = [];
        }

        public static IEnumerable<AdditionalInfo> LoadAddInfoOf(int itemId, string collectionName)
        {
            string item = DataManager.LoadItemData(itemId, collectionName);

            if (string.IsNullOrEmpty(item)) return [];

            string additionalData = item.Split(";;").Last();

            if (string.IsNullOrEmpty(additionalData)) return [];

            List<AdditionalInfo> additionals = new();

            foreach (var singleInfo in additionalData.Split(";"))
            {
                if (string.IsNullOrWhiteSpace(singleInfo))
                    continue;

                var infoElements = singleInfo.Split(":");
                if (infoElements.Length < 2)
                    continue;

                var nameType = infoElements[0];
                var valueRaw = infoElements[1];

                var name = nameType.Split("_")[0];
                var type = nameType.Split("_")[1];

                if (type == "enum")
                {
                    var enumParts = valueRaw.Split("|");
                    var options = enumParts[0].Split(",").ToList();
                    var selected = enumParts.Length > 1 ? enumParts[1] : "";

                    additionals.Add(new AdditionalInfo
                    {
                        Name = name,
                        DataType = type,
                        Value = selected,
                        Options = options
                    });
                }
                else
                {
                    additionals.Add(new AdditionalInfo
                    {
                        Name = name,
                        DataType = type,
                        Value = valueRaw
                    });
                }
            }

            return additionals;
        }

        public static void AddToItem(int itemId, string collectionName, string nameType, string value) =>
            DataManager.AddToItem(itemId, collectionName, nameType, value);
    }
}
