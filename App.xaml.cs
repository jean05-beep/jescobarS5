using jescobarS5.Clases;

namespace jescobarS5
{
    public partial class App : Application
    {
        public static Clases.PersonRepository personRepo { get; set; }

        public App(PersonRepository PersonRepository)
        {
            InitializeComponent();
            personRepo = PersonRepository;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}
