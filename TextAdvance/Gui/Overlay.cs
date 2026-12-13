using Dalamud.Interface.Utility;

namespace TextAdvance.Gui;

internal class Overlay : Window
{
    public Overlay() : base("TextAdvance overlay",
        ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoFocusOnAppearing
        | ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.AlwaysUseWindowPadding | ImGuiWindowFlags.AlwaysAutoResize)
    {
        this.IsOpen = true;
        this.RespectCloseHotkey = false;
    }

    public override bool DrawConditions()
    {
        return C.EnableOverlay && P.IsEnabled(true);
    }

    public override void PreDraw()
    {
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
    }

    public override void Draw()
    {
        var blocked = P.BlockList.Count != 0;
        List<string> l = [];
        var col = blocked ? ImGuiColors.DalamudRed : ImGuiColors.DalamudOrange;
        if (S.IPCProvider.IsInExternalControl() && !blocked)
        {
            col = EColor.GreenBright;
        }
        if (P.IsDisableButtonHeld())
        {
            col = ImGuiColors.DalamudRed;
        }
        ImGuiEx.Text(col, TcLoc.T("TextAdvance: "));
        ImGui.SameLine(0, 0);
        if (!blocked || Environment.TickCount64 % 2000 > 1000)
        {
            ImGuiEx.Text(C.GetEnableQuestAccept() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("QA"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableQuestComplete() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("QC"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableRewardPick() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("RP"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableCutsceneEsc() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("CS"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableCutsceneSkipConfirm() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("CC"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableRequestHandin() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("RH"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableRequestFill() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("RF"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableTalkSkip() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("TS"));
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableAutoInteract() ? col : ImGuiColors.DalamudGrey2, TcLoc.T("IN"));
            /*ImGui.SameLine(0, 0);
            ImGuiEx.Text(ImGuiColors.DalamudGrey, " | ");
            ImGui.SameLine(0, 0);
            ImGuiEx.Text(C.GetEnableAutoSnipe() ? col : ImGuiColors.DalamudGrey2, "SN");*/
        }
        else
        {
            ImGuiEx.Text(ImGuiColors.DalamudRed, TcLoc.T($"paused externally"));
        }

        this.Position = ImGuiHelpers.MainViewport.Pos + new Vector2(ImGuiHelpers.MainViewport.Size.X / 2 - ImGui.GetWindowSize().X / 2, 0) - C.OverlayOffset;
    }

    public override void PostDraw()
    {
        ImGui.PopStyleVar();
    }
}
