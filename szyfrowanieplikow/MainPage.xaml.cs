using System.Threading.Tasks;

namespace szyfrowaniePlikow
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

       private async void LoadImage_Button(object sender, EventArgs e)
        {
            // Zmienna naszym z wyborem pliku 
            var plik = await FilePicker.PickAsync(new PickOptions() {
                //jaki typ pliku
            FileTypes = FilePickerFileType.Images, 

            //tytul naszego okna
            PickerTitle = "Wybierz plik obrazu"

            }); //PickMultipleAsync dla wielu plikow

            //otworz plik
            var stream = await plik.OpenReadAsync();

            ImageView.Source = ImageSource.FromStream(() => stream);

        }

        private async void LoadText_Button(object sender, EventArgs e)
        {

            FilePickerFileType textType = new(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    {DevicePlatform.WinUI, [".txt"] }
                }
            );

            var plik = await FilePicker.PickAsync(new PickOptions()
            {
                PickerTitle = "Wybierz plik tekstowy",
                FileTypes = textType
            }
            );
            if (plik == null)
                return;
            //var stream = await plik.OpenReadAsync();
            string path = plik.FullPath;
            string content = File.ReadAllText(path);

            FileContent.Text = content;
        }
    }
}
