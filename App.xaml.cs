namespace TelaDeLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Title = "Tela de Login";
            window.Width = 350;
            window.Height = 600;
            return window;
        }
    }
}
