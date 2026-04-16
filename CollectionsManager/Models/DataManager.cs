using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    internal class DataManager
    {
        private static readonly string _fileLocation = Path.Combine(
            Directory.GetParent(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.FullName
            )!.Parent!.FullName,
            "CustomFiles",
            "collections.txt"
        );

        public static string LoadAllData() =>
            File.ReadAllText(_fileLocation);

        public static string LoadCollectionData(string collectionName)
        {
            string data = LoadAllData();
            
            foreach (var collection in data.Split("\r\n\r\n"))
            {
                if(collection.Contains(collectionName))
                    return collection;
            }

            return string.Empty;
        }

        public static string LoadItemData(int itemId, string collectionName)
        {
            string collection = LoadCollectionData(collectionName);

            foreach(var item in collection.Split("\r\n").Skip(1))
            {
                string id = item.Split(";")[0];
                if (id == itemId.ToString())
                    return item;
            }

            return string.Empty;
        }

        public static string SaveNewCollectionAndGetName(string newCollectionName)
        {
            string data = LoadAllData();

            IEnumerable<string> collections = data.Split("\r\n\r\n").Select(collText => collText.Split("{")[0].Split(";")[0].Trim());

            int index = 0;
            string currentNameToCheck = newCollectionName;
            while (collections.Contains(index == 0 ? newCollectionName : currentNameToCheck))
            {
                index++;
                currentNameToCheck = $"{newCollectionName} ({index})";
            }

            string finalInfo = index == 0
                ? newCollectionName
                : $"{newCollectionName} ({index})";
            finalInfo += $";{DateTime.Now:dd.MM.yyyy HH:mm};";

            File.AppendAllText(
                _fileLocation,
                string.IsNullOrEmpty(data)
                    ? $"{finalInfo}{{\r\n}}"
                    : $"\r\n\r\n{finalInfo}{{\r\n}}"
            );

            return finalInfo.Split(";")[0];
        }

        public static void EditCollectionData(Dictionary<string, string> data)
        {
            var collections = LoadAllData().Split("\r\n\r\n").ToList();

            for (int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(data["Name"]))
                {
                    var lines = collections[i].Split("\r\n");
                    lines[0] = $"{data["NewName"]};{data["CreationDate"]};{data["Description"]}" + "{";

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void DeleteCollection(string collectionName)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            var newCollectionsList = collections.Where(collection => !collection.StartsWith(collectionName));

            var updatedData = string.Join("\r\n\r\n", newCollectionsList);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void SaveNewItem(int newItemId, string itemText, string collectionName)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for (int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();
                    var ids = new List<int>();

                    foreach (var line in lines)
                    {
                        if (line.Contains(";"))
                        {
                            var firstPart = line.Split(';')[0];

                            if (int.TryParse(firstPart, out int id))
                                ids.Add(id);
                        }
                    }

                    int newId = ids.Count > 0 ? ids.Max() + 1 : 1;

                    var parts = itemText.Split(';', StringSplitOptions.None);

                    var newItem = $"{newId};{parts[1]};{parts[2]};{parts[3]};{parts[4]};{parts[5]};;";

                    for (int j = 7; j < parts.Length; j++)
                    {
                        if (!string.IsNullOrWhiteSpace(parts[j]))
                            newItem += parts[j] + ";";
                    }

                    int insertIndex = lines.FindIndex(line => line.Trim() == "}");
                    lines.Insert(insertIndex, newItem);

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void EditItem(int itemId, string collectionName, string itemText)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for (int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();

                    int insertIndex = lines.FindIndex(line =>
                    {
                        var parts = line.Split(';');

                        return parts.Length > 0 &&
                               int.TryParse(parts[0], out int id) &&
                               id == itemId;
                    });
                    lines[insertIndex] = itemText;

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void DeleteItem(int itemId, string collectionName)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for(int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();

                    var updatedLines = lines.Where(line =>
                    {
                        var parts = line.Split(';');

                        if (parts.Length > 0 && int.TryParse(parts[0], out int id))
                            return id != itemId;

                        return true;
                    }).ToList();

                    collections[i] = string.Join("\r\n", updatedLines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void AddNewAdditionalInfoToCollection(string collectionName, Dictionary<string, string> newColumnData)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for(int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();

                    for(int j = 1; j < lines.Count - 1; j++)
                    {
                        lines[j] += newColumnData["ColumnName"] + "_" + newColumnData["ColumnDataType"] + ":" + (string.IsNullOrEmpty(newColumnData["ItemsOfEnumerator"]) ? ";" : newColumnData["ItemsOfEnumerator"] + "|;");
                    }

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void ChangeSoldOrUnsold(int itemId, string collectionName)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for (int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();

                    for (int j = 1; j < lines.Count - 1; j++)
                    {
                        var parts = lines[j].Split(";");

                        if (int.Parse(parts[0]) == itemId)
                        {
                            parts[4] = parts[4] == "Yes" ? "No" : "Yes";

                            lines[j] = string.Join(";", parts);
                        }
                    }

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            File.WriteAllText(_fileLocation, updatedData);
        }

        public static void AddToItem(int itemId, string collectionName, string nameType, string value)
        {
            var data = LoadAllData();
            var collections = data.Split("\r\n\r\n").ToList();

            for (int i = 0; i < collections.Count; i++)
            {
                if (collections[i].StartsWith(collectionName))
                {
                    var lines = collections[i].Split("\r\n").ToList();

                    for (int j = 1; j < lines.Count - 1; j++)
                    {
                        var parts = lines[j].Split(';', StringSplitOptions.None);

                        if (parts.Length < 6)
                            continue;

                        if (int.TryParse(parts[0], out int id) && id == itemId)
                        {
                            if (!lines[j].Contains($"{nameType}:"))
                                lines[j] += $"{nameType}:{value};";

                            break;
                        }
                    }

                    collections[i] = string.Join("\r\n", lines);
                    break;
                }
            }

            var updatedData = string.Join("\r\n\r\n", collections);

            Debug.WriteLine(updatedData);
        }
    }
}
