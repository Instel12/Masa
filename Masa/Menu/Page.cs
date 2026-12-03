using Masa.Classes;
using MonkeComputer;
using UnityEngine;

namespace Masa.Menu
{
    class Page : MonkePage
    {
        public override string Name => PluginInfo.Title;

        public override void OnPageUpdate()
        {
            string motd = $"Thank you for choosing {PluginInfo.Title}!\n\nIf you use your head and your menu is up to date, you should be fine.\nAll mods: {Buttons.Buttans.Count}\nVersion: {PluginInfo.Version}\n\n<color=red>Nothing that happens to you while using this menu is on me.</color>\n\nStatus: {Main.MenuStatus}";
            MonkeComputerManager.SetText($"<align=\"center\"><color=grey>===========================================\n<color=#{ColorUtility.ToHtmlStringRGB(GradientManager.GetColor())}>{PluginInfo.Title}</color>\n===========================================</color></align>\n\n{motd}");
        }
    }
}
