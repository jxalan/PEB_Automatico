using Nice3point.Revit.Toolkit.External;
using PEB_Automatico.RevitAddin.Commands;

namespace PEB_Automatico.RevitAddin
{
    /// <summary>
    ///     Application entry point
    /// </summary>
    [UsedImplicitly]
    public class Application : ExternalApplication
    {
        public override void OnStartup()
        {
            CreateRibbon();
        }

        private void CreateRibbon()
        {
            var panel = Application.CreatePanel("Commands", "PEB_Automatico.RevitAddin");

            panel.AddPushButton<StartupCommand>("Execute")
                .SetImage("/PEB_Automatico.RevitAddin;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/PEB_Automatico.RevitAddin;component/Resources/Icons/RibbonIcon32.png");
        }
    }
}