using Dalamud.Interface.Components;
using ECommons.SplatoonAPI;
using Lumina.Excel.Sheets;
using NightmareUI.PrimaryUI;

namespace TextAdvance.Gui;

internal static class TabConfig
{
    public static string Filter = "";
    internal static void Draw()
    {
        if (P.BlockList.Count > 0)
        {
            ImGuiEx.TextWrapped(EColor.RedBright, TcLoc.T($"TextAdvance is stopped by these plugins: {string.Join(",", P.BlockList)}"));
            if (ImGui.SmallButton(TcLoc.L("Remove all locks")))
            {
                P.BlockList.Clear();
            }
        }

        if (S.IPCProvider.IsInExternalControl())
        {
            ImGuiEx.TextWrapped(EColor.RedBright, TcLoc.T($"TextAdvance is externally controlled by {S.IPCProvider.Requester}. All your settings are being ignored."));
            if (ImGui.SmallButton(TcLoc.L("Cancel external control")))
            {
                S.IPCProvider.Requester = null;
                S.IPCProvider.ExternalConfig = null;
            }
        }

        new NuiBuilder()
        .Section(TcLoc.T("Plugin operation"))
        .Widget(() =>
        {
            ImGui.Checkbox(TcLoc.L("Enable plugin (non-persistent)"), ref P.Enabled);
            ImGui.Checkbox(TcLoc.L($"Don't auto-disable plugin on logout"), ref C.DontAutoDisable);
            ImGui.Checkbox(TcLoc.L($"Enable quest target indicators (global, persistent)"), ref C.QTIEnabled);
            ImGui.Indent();
            ImGui.Checkbox(TcLoc.L("Enable indicators when plugin is disabled"), ref C.QTAEnabledWhenTADisable);
            ImGui.Checkbox(TcLoc.L("Enable finder when plugin is disabled"), ref C.QTAFinderEnabledWhenTADisable);
            if (C.QTIEnabled)
            {
                if (!Splatoon.IsConnected())
                {
                    ImGuiEx.TextWrapped(EColor.PurpleBright, TcLoc.T("You need to have Splatoon plugin installed and enabled for quest target indicators to work"));
                }
            }
            ImGui.Unindent();
            ImGui.SetNextItemWidth(150f);
            ImGui.SliderFloat(TcLoc.L("Auto-interact max radius"), ref C.AutoInteractMaxRadius, 3f, 10f);
            ImGuiEx.HelpMarker(TcLoc.T("Lowering this radius may cause issues"), ImGuiColors.DalamudOrange, FontAwesomeIcon.ExclamationTriangle.ToIconString());
        })

        .Section(TcLoc.T("Keybinds"))
        .Widget(() =>
        {
            ImGui.Text(TcLoc.T("Button to hold to temporarily disable plugin when active:"));
            ImGui.SetNextItemWidth(200f);
            ImGuiEx.EnumCombo("##HoldDisable", ref C.TempDisableButton);
            ImGui.Text(TcLoc.T("Button to hold to temporarily enable plugin when inactive:"));
            ImGui.SetNextItemWidth(200f);
            ImGuiEx.EnumCombo("##HoldEnable", ref C.TempEnableButton);
        })

        .Section(TcLoc.T("Functions"))
        .Widget(() =>
        {
            ImGui.Checkbox(TcLoc.L("Automatic quest accept (QA)"), ref C.MainConfig.EnableQuestAccept);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically accepts new quests when talking to quest initiating NPC"));
            ImGui.Checkbox(TcLoc.L("Automatic quest complete (QC)"), ref C.MainConfig.EnableQuestComplete);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically completes quests when talking to NPC that completes quest"));
            ImGui.Checkbox(TcLoc.L("Automatic reward pick (RP)"), ref C.MainConfig.EnableRewardPick);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically picks quest completion reward based on simple rules that are configured below"));
            ImGui.Checkbox(TcLoc.L("Automatic talk skip (TS)"), ref C.MainConfig.EnableTalkSkip);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically advances most of the subtitles. Some subtitles may only be advanced manually still."));
            ImGui.Checkbox(TcLoc.L("Auto-confirm request handins (RH)"), ref C.MainConfig.EnableRequestHandin);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically confirms most of item requests once filled. Some requests may not be automatically confirmed."));
            ImGui.Checkbox(TcLoc.L("Automatic request fill (RF)"), ref C.MainConfig.EnableRequestFill);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically fills item request window. Some requests may not be automatically filled."));
            if (C.MainConfig.EnableRequestFill)
            {
                ImGui.Indent();
                ImGui.SetNextItemWidth(200f);
                if (ImGui.BeginCombo("##RequestFillQuality", C.MainConfig.RequestFillQualityPreference.ToString()))
                {
                    if (ImGui.Selectable(TcLoc.L("NQ"), C.MainConfig.RequestFillQualityPreference == RequestFillQualityPreference.NQ))
                        C.MainConfig.RequestFillQualityPreference = RequestFillQualityPreference.NQ;
                    if (ImGui.Selectable(TcLoc.L("HQ"), C.MainConfig.RequestFillQualityPreference == RequestFillQualityPreference.HQ))
                        C.MainConfig.RequestFillQualityPreference = RequestFillQualityPreference.HQ;
                    if (ImGui.Selectable(TcLoc.L("Any"), C.MainConfig.RequestFillQualityPreference == RequestFillQualityPreference.Any))
                        C.MainConfig.RequestFillQualityPreference = RequestFillQualityPreference.Any;
                    ImGui.EndCombo();
                }
                ImGui.SameLine();
                ImGuiComponents.HelpMarker(TcLoc.T("NQ: Use Normal Quality items first, preserving valuable HQ items.\nHQ: Use High Quality items first.\nAny: Use first available (game default)."));
                ImGui.Unindent();
            }
            ImGui.Checkbox(TcLoc.L("Automatic ESC press during cutscene (CS)"), ref C.MainConfig.EnableCutsceneEsc);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically presses ESC key during cutscene when cutscene is skippable. Does not skips normally unskippable cutscenes."));
            ImGui.Checkbox(TcLoc.L("Automatic cutscene skip confirmation (CC)"), ref C.MainConfig.EnableCutsceneSkipConfirm);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically confirms cutscene skips upon pressing ESC."));
            ImGui.Checkbox(TcLoc.L("Automatic interaction with quest-related object (IN)"), ref C.MainConfig.EnableAutoInteract);
            ImGuiComponents.HelpMarker(TcLoc.T("Automatically interacts with nearby quest-related NPCs and objects."));
        })

        .Section(TcLoc.T("Overlay"))
        .Widget(() =>
        {
            ImGui.Checkbox(TcLoc.L("Enable overlay when plugin is enabled"), ref C.EnableOverlay);
            if (C.EnableOverlay)
            {
                ImGui.SetNextItemWidth(100f);
                ImGui.DragFloat2(TcLoc.L("Overlay offset"), ref C.OverlayOffset);
            }
        })

        .Section(TcLoc.T("Notifications"))
        .Widget(() =>
        {
            ImGui.Checkbox(TcLoc.L($"Disable manual plugin state change notification"), ref C.NotifyDisableManualState);
            ImGui.Checkbox(TcLoc.L($"Disable notification upon login if character has auto-enable on"), ref C.NotifyDisableOnLogin);
            ImGui.Checkbox(TcLoc.L($"Disable reward pick chat notification"), ref C.PickRewardSilent);
        })

        .Section(TcLoc.T("Reward picking order"))
        .Widget(() =>
        {
            ImGuiEx.TextWrapped(TcLoc.T($"Please note: precision is not guaranteed. "));
            ImGuiEx.EnumOrderer("", C.PickRewardOrder);
        })

        .Section(TcLoc.T("Navigation"))
        .Widget(() =>
        {
            ImGui.Checkbox(TcLoc.L("Enabled##autointeract"), ref C.Navmesh);
            ImGuiEx.PluginAvailabilityIndicator([new("vnavmesh")]);
            ImGui.Checkbox(TcLoc.L($"Auto-interact upon arrival"), ref C.NavmeshAutoInteract);
            ImGui.SetNextItemWidth(200f);
            var current = C.Mount == -1 ? "Use no mount" : (C.Mount == 0 ? "Mount roulette" : $"{Utils.GetMountName(C.Mount)}");
            if (ImGui.BeginCombo($"##mount", current))
            {
                ImGui.InputTextWithHint($"##fltr", "Search", ref Filter, 50);
                if (ImGui.Selectable(TcLoc.L("Use no mount"), C.Mount == -1)) C.Mount = -1;
                if (ImGui.Selectable(TcLoc.L("Mount roulette"), C.Mount == 0)) C.Mount = 0;
                foreach (var x in Svc.Data.GetExcelSheet<Mount>())
                {
                    var n = x.Singular.ExtractText();
                    if (n == "") continue;
                    if (Filter != "" && !n.Contains(Filter, StringComparison.OrdinalIgnoreCase)) continue;
                    if (C.Mount == x.RowId && ImGui.IsWindowAppearing()) ImGui.SetScrollHereY();
                    if (ImGui.Selectable($"{n}##{x.RowId}", C.Mount == x.RowId))
                    {
                        C.Mount = (int)x.RowId;
                    }
                }
                ImGui.EndCombo();
            }
            ImGui.Checkbox(TcLoc.L("Use sprint and peloton if possible"), ref C.UseSprintPeloton);
            ImGui.Checkbox(TcLoc.L($"Print navigation status into chat"), ref C.NavStatusChat);
            ImGui.Checkbox(TcLoc.L("(very experimental) Allow flight"), ref C.EnableFlight);
            //ImGui.Checkbox($"Allow teleporting to the nearest Aetheryte to a flag", ref C.EnableTeleportToFlag);
        })

        .Draw();
    }
}
