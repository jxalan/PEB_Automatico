using Autodesk.Revit.Attributes;
using Nice3point.Revit.Toolkit.External;
using PEB_Automatico.RevitAddin.ViewModels;
using PEB_Automatico.RevitAddin.Views;

namespace PEB_Automatico.RevitAddin.Commands
{
    /// <summary>
    ///     External command entry point
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class StartupCommand : ExternalCommand
    {
        public override void Execute()
        {
            var viewModel = new PEB_AutomaticoRevitAddinViewModel();
            viewModel.SetDocumento(Document);
            var view = new PEB_AutomaticoRevitAddinView(viewModel);
            view.ShowDialog();
        }
    }
}