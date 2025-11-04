namespace MauiApp1
{
    public partial class App : PrismApplication
    {
        public App(IContainerProvider containerProvider) : base(containerProvider)
        {
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            return new Window(new AppShell());
        }
    }
}