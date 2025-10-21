using DataBinding.Coleccion.NewFolder;
using System.Collections.ObjectModel;

namespace DataBinding.Coleccion
{
    public partial class MainPage : ContentPage
    {

        private string _nombre;
        private ObservableCollection<Usurario> _users;

        public string Name
        {
            get => _nombre;
            set
            {
                if (_nombre != value)
                {
                    _nombre = value;
                    OnPropertyChanging(nameof(Name));
                }

            }
        }

        public MainPage()
        {
            InitializeComponent();
            _users = new ObservableCollection<Usurario>();
           this.BindingContext = this;
            this.UsuariosCollectionView.BindingContext = _users;
        }

        private void AgregarButtonClicked(object sender, EventArgs e)

        {

            AgregarUsuario(Name);

        }

        private void AgregarUsuario(string nombre)
        {
            if (!string.IsNullOrEmpty(nombre))
            {
                _users.Add(new Usurario(nombre));
            }


        }
    }
}

