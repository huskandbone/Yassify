// Yassify - 0.1.9: Yassify is no longer updated; Tailor takes over. This window pops up once each time you play (until
// "Don't show this again"), with the Husk & Bone link to install Tailor from. /yassify tailor (or link) brings it back.
using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;

namespace Yassify.Ui;

public sealed class LinkWindow : Window
{
    public const string Link = "https://raw.githubusercontent.com/huskandbone/plugins/main/repo.json";
    public const string SwitchSteps = "https://github.com/huskandbone/plugins#already-installed-one-from-its-own-link";
    public const string TailorPage = "https://github.com/huskandbone/Tailor";

    readonly Plugin _p;
    DateTime _copiedAt = DateTime.MinValue;
    static float S => ImGuiHelpers.GlobalScale;

    public LinkWindow(Plugin p) : base("Yassify is now part of Tailor###YassifyLink", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        _p = p;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(440, 0), MaximumSize = new Vector2(580, 2000) };
        ForceMainWindow = true;
    }

    public override void PreDraw() => Theme.Push();
    public override void PostDraw() => Theme.Pop();

    public override void Draw()
    {
        ImGui.PushTextWrapPos(540 * S);
        Theme.Section(FontAwesomeIcon.ExclamationCircle, "Yassify is no longer updated");
        ImGui.TextWrapped("Tailor is its successor. It does everything Yassify does (YAS jiggle, the three fits, Neolithe refits, backups) " +
                          "and a lot more: refits between bodies, hair bones and physics, hats over your hair, and what makes you heavy for other players.");
        ImGui.Spacing();
        Theme.Section(FontAwesomeIcon.Heart, "Switch to Tailor");
        ImGui.TextWrapped("1. Install Tailor from the Husk & Bone link (one link for every Husk & Bone plugin). Already have it? Tailor is in /xlplugins already.");
        DrawLink(_p, ref _copiedAt);
        ImGui.TextWrapped("2. In /xlplugins, switch Yassify off. Pieces you saved with Yassify stay as they are in your mods.");
        ImGui.Spacing();
        if (Theme.SoftButton(FontAwesomeIcon.ExternalLinkAlt, "Tailor's page")) Util.OpenLink(TailorPage);
        ImGui.Spacing();
        Theme.Wrapped("Yassify keeps working as it is if you'd rather keep it for now. /yassify tailor shows this again.", Theme.Muted);
        ImGui.PopTextWrapPos();
        ImGui.Spacing();
        if (Theme.BigButton(FontAwesomeIcon.Heart, "Got it")) IsOpen = false;
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Closes this. It shows once more the next time you play.");
        ImGui.SameLine();
        if (Theme.SoftButton(FontAwesomeIcon.EyeSlash, "Don't show this again"))
        {
            _p.Config.SeenTailorNotice = true;
            _p.SaveConfig();
            IsOpen = false;
        }
    }

    /// <summary>The link in a box you can select, and a Copy button.</summary>
    public static void DrawLink(Plugin p, ref DateTime copiedAt)
    {
        var link = Link;
        ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 540 * S) - 110 * S);
        ImGui.InputText("##hblink", ref link, 200, ImGuiInputTextFlags.ReadOnly);
        ImGui.SameLine();
        bool fresh = (DateTime.UtcNow - copiedAt).TotalSeconds < 2;
        if (Theme.SoftButton(fresh ? FontAwesomeIcon.Check : FontAwesomeIcon.Copy, fresh ? "Copied!" : "Copy"))
        {
            ImGui.SetClipboardText(Link);
            copiedAt = DateTime.UtcNow;
        }
        Theme.Wrapped("Paste it in /xlsettings > Experimental > Custom Plugin Repositories, click +, then Save.", Theme.Muted);
    }
}
