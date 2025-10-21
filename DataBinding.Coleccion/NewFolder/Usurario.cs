namespace DataBinding.Coleccion.NewFolder
{
    internal class Usurario

    {

        private string _nombre;

        public string Nombre
        {
            get => _nombre;

            set
            {
                if (_nombre != value)
                {
                    _nombre = value;
                }
            }
        }


        public Usurario(string nombre)
        {
            Nombre = nombre;

        }
    }
}
