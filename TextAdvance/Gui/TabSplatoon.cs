namespace TextAdvance.Gui
{
    public static class TabSplatoon
    {
        public static void Draw()
        {
            ImGuiEx.TextWrapped(TcLoc.T("These functions require Splatoon plugin installed and enabled."));
            if (Svc.PluginInterface.InstalledPlugins.TryGetFirst(x => x.InternalName == "Splatoon", out var plugin))
            {
                if (plugin.IsLoaded)
                {
                    ImGuiEx.TextWrapped(EColor.Green, TcLoc.T($"You have Splatoon v{plugin.Version} installed and enabled."));
                }
                else
                {
                    ImGuiEx.TextWrapped(EColor.Red, TcLoc.T($"You have Splatoon v{plugin.Version} installed but not enabled."));
                }
            }
            else
            {
                ImGuiEx.TextWrapped(EColor.Red, TcLoc.T($"You do not have Splatoon installed."));
                if (ImGui.Button(TcLoc.L("Get Splatoon"))) ShellStart("https://github.com/lilasrepo/Splatoon");
            }
            ImGui.Checkbox(TcLoc.L($"Display quest target indicators"), ref C.MainConfig.QTIQuestEnabled);
            ImGui.ColorEdit4(TcLoc.L($"Quest target indicator color"), ref C.MainConfig.QTIQuestColor, ImGuiColorEditFlags.NoInputs);
            ImGui.Checkbox(TcLoc.L($"Quest target indicator tether"), ref C.MainConfig.QTIQuestTether);
            ImGuiEx.SetNextItemWidthScaled(60f);
            ImGui.DragFloat(TcLoc.L($"Quest target indicator thickness"), ref C.MainConfig.QTIQuestThickness, 0.02f, 1f, 10f);
            ImGui.Separator();
            ImGui.Checkbox(TcLoc.L($"Enable event object finder"), ref C.EObjFinder);
            ImGui.Checkbox(TcLoc.L($"Enable event NPC finder"), ref C.ENpcFinder);
            ImGuiEx.SetNextItemWidthScaled(150f);
            ImGuiEx.EnumCombo(TcLoc.L("Display only while holding key"), ref C.FinderKey);
        }
    }
}
