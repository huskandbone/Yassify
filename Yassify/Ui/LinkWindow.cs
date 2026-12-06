// Yassify - the Husk & Bone install link: pops up once by itself, and /yassify link or the how-to bring it back.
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

    readonly Plugin _p;
    DateTime _copiedAt = DateTime.MinValue;
    static float S => ImGuiHelpers.GlobalScale;

    public LinkWindow(Plugin p) : base("Yassify has a new home###YassifyLink", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        _p = p;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(420, 0), MaximumSize = new Vector2(560, 2000) };
    }

    public override void PreDraw() => Theme.Push();
    public override void PostDraw() => Theme.Pop();

    /// <summary>Closing it counts as seen, however it was closed.</summary>
    public override void OnClose()
    {
        if (_p.Config.SeenNewLink) return;
        _p.Config.SeenNewLink = true;
        _p.SaveConfig();
    }

    public override void Draw()
    {
        ImGui.PushTextWrapPos(520 * S);
        Theme.Section(FontAwesomeIcon.Heart, "One link for every Husk & Bone plugin");
        ImGui.TextWrapped("Yassify now installs from the Husk & Bone link. If you want to see what else Husk & Bone makes, this is the one to add:");
        ImGui.Spacing();
        DrawLink(_p, ref _copiedAt);
        ImGui.Spacing();
        Theme.Section(FontAwesomeIcon.CheckCircle, "Already have Yassify?");
        ImGui.TextWrapped("You don't need to do anything. The link you installed it from keeps working and keeps getting every update.");
        ImGui.TextWrapped("To move to the new link anyway, follow the three steps on the Husk & Bone page, all three in one go.");
        if (Theme.SoftButton(FontAwesomeIcon.ExternalLinkAlt, "Show me the three steps")) Util.OpenLink(SwitchSteps);
        ImGui.Spacing();
        Theme.Wrapped("You can find this again in the how-to (/yassify help) or with /yassify link.", Theme.Muted);
        ImGui.PopTextWrapPos();
        ImGui.Spacing();
        if (Theme.BigButton(FontAwesomeIcon.Heart, "Got it")) IsOpen = false;
    }

    /// <summary>The link in a box you can select, and a Copy button.</summary>
    public static void DrawLink(Plugin p, ref DateTime copiedAt)
    {
        var link = Link;
        ImGui.SetNextItemWidth(Math.Min(ImGui.GetContentRegionAvail().X, 520 * S) - 110 * S);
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
