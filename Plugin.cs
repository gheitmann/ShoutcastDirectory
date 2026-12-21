using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Profile;

namespace ShoutcastDirectory
{
  public class Plugin : GUIWindow, ISetupForm
  {
    private const string Section = "shoutcast";
    [SkinControl(2)] protected GUIControl facadeControl = null;
    private GUIListControl List { get { return facadeControl as GUIListControl; } }
    public override int GetID { get { return 2345; } set { } }
    public string PluginName() { return "Shoutcast Directory"; }
    public string Description() { return "Internet radio directory (Radio Browser API)"; }
    public string Author() { return "Technick; clean-room MediaPortal 1.39 rebuild by gheitmann"; }
    public bool CanEnable() { return true; }
    public bool DefaultEnabled() { return true; }
    public bool HasSetup() { return true; }
    public int GetWindowId() { return GetID; }
    public void ShowPlugin() { using (var f = new ConfigForm()) f.ShowDialog(); }
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = "Shoutcast Directory"; strButtonImage = strButtonImageFocus = strPictureImage = string.Empty; return true;
    }
    internal static string LoadTag()
    {
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
        return xml.GetValueAsString(Section, "tag", "");
    }
    internal static void SaveTag(string tag)
    {
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
        xml.SetValue(Section, "tag", tag ?? "");
    }
    public override bool Init() { return Load(GUIGraphicsContext.Skin + "\\ShoutcastDirectoryListView.xml"); }
    protected override void OnPageLoad()
    {
      base.OnPageLoad();
      GUIPropertyManager.SetProperty("#Shoutcast.Status", "Loading stations...");
      GUIPropertyManager.SetProperty("#Shoutcast.Tag", string.IsNullOrEmpty(LoadTag()) ? "Top stations" : LoadTag());
      LoadStations();
    }
    public override void OnAction(MediaPortal.GUI.Library.Action action)
    {
      if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU ||
          action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CLOSE_DIALOG)
      { g_Player.Stop(); GUIWindowManager.ShowPreviousWindow(); return; }
      base.OnAction(action);
    }
    protected override void OnClicked(int controlId, GUIControl control, MediaPortal.GUI.Library.Action.ActionType actionType)
    {
      base.OnClicked(controlId, control, actionType);
      if (List != null && List.SelectedListItem != null && !string.IsNullOrEmpty(List.SelectedListItem.Path))
      {
        try
        {
          GUIPropertyManager.SetProperty("#Shoutcast.Status", "Playing " + List.SelectedListItem.Label);
          g_Player.Play(List.SelectedListItem.Path, g_Player.MediaType.Music);
        }
        catch (Exception ex)
        {
          Log.Error("ShoutcastDirectory: play failed: {0}", ex.Message);
          GUIPropertyManager.SetProperty("#Shoutcast.Status", "Play failed: " + ex.Message);
        }
      }
    }
    private void LoadStations()
    {
      try
      {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        string tag = LoadTag();
        string url = "https://de1.api.radio-browser.info/json/stations/search?limit=80&hidebroken=true&order=clickcount&reverse=true";
        if (!string.IsNullOrEmpty(tag)) url += "&tag=" + Uri.EscapeDataString(tag);
        string json;
        using (var client = new WebClient())
        {
          client.Encoding = System.Text.Encoding.UTF8;
          client.Headers.Add("User-Agent", "MediaPortal-ShoutcastDirectory/0.9.5.999");
          json = client.DownloadString(url);
        }
        var arr = new JavaScriptSerializer().DeserializeObject(json) as object[];
        if (List != null)
        {
          List.Clear();
          int n = 0;
          if (arr != null)
          {
            foreach (var o in arr)
            {
              var d = o as Dictionary<string, object>;
              if (d == null) continue;
              string name = Convert.ToString(d.ContainsKey("name") ? d["name"] : "");
              string url2 = Convert.ToString(d.ContainsKey("url_resolved") ? d["url_resolved"] : (d.ContainsKey("url") ? d["url"] : ""));
              if (name.Length == 0 || url2.Length == 0) continue;
              if (name.Length > 72) name = name.Substring(0, 71) + "...";
              name = name.Replace("\r", " ").Replace("\n", " ");
              var item = new GUIListItem(name);
              item.Path = url2;
              List.Add(item);
              n++;
            }
          }
          GUIPropertyManager.SetProperty("#Shoutcast.Status", n + " stations loaded");
          GUIPropertyManager.SetProperty("#Shoutcast.Count", n.ToString());
          if (List.Count > 0) { List.SelectedListItemIndex = 0; GUIControl.FocusControl(GetID, List.GetID); }
        }
      }
      catch (Exception ex)
      {
        Log.Error("ShoutcastDirectory: station load failed: {0}", ex.Message);
        GUIPropertyManager.SetProperty("#Shoutcast.Status", "Radio Browser unavailable: " + ex.Message);
      }
    }
  }
  internal class ConfigForm : Form
  {
    private TextBox tag = new TextBox();
    public ConfigForm()
    {
      Text = "Shoutcast Directory setup"; Size = new Size(440, 160); StartPosition = FormStartPosition.CenterScreen;
      var l = new Label { Text = "Tag (empty = top):", Left = 12, Top = 20, Width = 130 };
      tag.SetBounds(145, 18, 260, 24); tag.Text = Plugin.LoadTag();
      var ok = new Button { Text = "OK", Left = 230, Top = 70, Width = 80, DialogResult = DialogResult.OK };
      var cancel = new Button { Text = "Cancel", Left = 320, Top = 70, Width = 80, DialogResult = DialogResult.Cancel };
      Controls.AddRange(new Control[] { l, tag, ok, cancel }); AcceptButton = ok; CancelButton = cancel;
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
      if (DialogResult == DialogResult.OK) Plugin.SaveTag(tag.Text.Trim());
      base.OnFormClosing(e);
    }
  }
}
