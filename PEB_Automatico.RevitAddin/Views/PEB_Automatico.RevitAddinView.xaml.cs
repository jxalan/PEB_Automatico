using PEB_Automatico.RevitAddin.ViewModels;

namespace PEB_Automatico.RevitAddin.Views
{
    public sealed partial class PEB_AutomaticoRevitAddinView
    {
        public PEB_AutomaticoRevitAddinView(PEB_AutomaticoRevitAddinViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}
