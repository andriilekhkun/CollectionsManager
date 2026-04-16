using System.Diagnostics;

namespace CollectionsManager
{
    public partial class MainPage : ContentPage
    {
        private static readonly string _dataFolder = Path.Combine(
            Directory.GetParent(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.FullName
            )!.Parent!.FullName,
            "CustomFiles"
        );

        private static readonly string _fileLocation = Path.Combine(
            _dataFolder,
            "collections.txt"
        );

        public MainPage()
        {
            if (!Directory.Exists(_dataFolder))
            {
                Directory.CreateDirectory(_dataFolder);
                File.Create(_fileLocation);
            }

            string text =
                "\n\n+-" + new string('-', _fileLocation.Length + 1) + "+" +
                "\n| PATH TO THE DATA:" + new string(' ', _fileLocation.Length - 16) + "|" +
                "\n+-" + new string('-', _fileLocation.Length + 1) + "+" +
                "\n| " + _fileLocation + " |" + 
                "\n+-" + new string('-', _fileLocation.Length + 1) + "+\n\n";

            Debug.WriteLine(text);

            InitializeComponent();
        }
    }
}
