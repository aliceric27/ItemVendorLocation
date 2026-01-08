using Dalamud.Interface.Windowing;
using ImGuiNET;
using System;
using System.Numerics;
using Dalamud.Interface.Components;
using Lumina.Excel.Sheets;
using System.Linq;
using Dalamud.Game.ClientState.Keys;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Dalamud.Interface.Style;
using Dalamud.Interface.Colors;

namespace ItemVendorLocation.GUI;

public class SettingsWindow : Window
{
    public SettingsWindow() : base("物品販售位置設定")
    {
        RespectCloseHotkey = true;

        SizeCondition = ImGuiCond.FirstUseEver;
        Size = new Vector2(740, 200);
    }

    public override void Draw()
    {
#if DEBUG
        ImGui.SetNextItemWidth(200f);
        var num = Service.Configuration.BuildDebugVendorInfo;
        if (ImGui.InputInt("NPC ID", ref num))
        {
            Service.Configuration.BuildDebugVendorInfo = num;
            Service.Configuration.Save();
        }
        if (ImGui.Button("建立除錯販售資訊"))
        {
            Service.Plugin.ItemLookup.BuildDebugVendorInfo((uint)num);
        }
        ImGui.SameLine();
        if (ImGui.Button("建立 NPC 位置"))
        {
            Service.Plugin.ItemLookup.BuildDebugNpcLocation((uint)num);
        }
#endif
        var filterDuplicates = Service.Configuration.FilterDuplicates;

        if (ImGui.Checkbox("過濾重複結果", ref filterDuplicates))
        {
            Service.Configuration.FilterDuplicates = filterDuplicates;
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，將依據位置過濾重複的販售NPC");

        var filterGCResults = Service.Configuration.FilterGCResults;

        if (ImGui.Checkbox("過濾軍團結果", ref filterGCResults))
        {
            Service.Configuration.FilterGCResults = filterGCResults;
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，只顯示自己所屬軍團的補給官");

        var filterNPCsWithNoLocation = Service.Configuration.FilterNPCsWithNoLocation;

        if (ImGui.Checkbox("過濾無位置的結果", ref filterNPCsWithNoLocation))
        {
            Service.Configuration.FilterNPCsWithNoLocation = filterNPCsWithNoLocation;
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，只顯示有位置資訊的 NPC");

        var showShopName = Service.Configuration.ShowShopName;

        if (ImGui.Checkbox("顯示商店資訊", ref showShopName))
        {
            Service.Configuration.ShowShopName = showShopName;
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，將顯示商店名稱資訊，例如「購買魔法導師裝備 - 購買裝備 (Lv. 20-29)」");

        var highlightSelectedNpc = Service.Configuration.HighlightSelectedNpc;

        if (ImGui.Checkbox("高亮顯示選取的 NPC", ref highlightSelectedNpc))
        {
            Service.Configuration.HighlightSelectedNpc = highlightSelectedNpc;
            Service.Framework.Run(() => Service.HighlightObject.ToggleHighlight(highlightSelectedNpc));
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，當搜尋的物品販售 NPC 出現在螢幕上時，將高亮顯示該 NPC");
        ImGui.SameLine();
        var highlightColorNames = Enum.GetNames<ObjectHighlightColor>();
        var highlightColorValues = Enum.GetValues<ObjectHighlightColor>();
        var selectedHighlightColor = Array.IndexOf(highlightColorValues, Service.Configuration.HighlightColor);
        ImGui.SetNextItemWidth(150f);
        if (ImGui.Combo("高亮顏色", ref selectedHighlightColor, highlightColorNames, highlightColorNames.Length))
        {
            Service.Configuration.HighlightColor = (ObjectHighlightColor)selectedHighlightColor;
            Service.Configuration.Save();
        }

        var highlightMenuSelections = Service.Configuration.HighlightMenuSelections;

        if (ImGui.Checkbox("高亮選單選項", ref highlightMenuSelections))
        {
            Service.Configuration.HighlightMenuSelections = highlightMenuSelections;
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"若勾選，將高亮選單中的選項，以便更容易找到物品。

注意：若您在已開啟選單時搜尋該 NPC 販售的其他物品，可能會導致多個物品同時高亮。");
        ImGui.SameLine();
        // this part seems dumb to me, but it works
        var selectedShopHighlightColor = Service.Configuration.ShopHighlightColor;
        ImGui.SetNextItemWidth(150f);
        selectedShopHighlightColor = ImGuiComponents.ColorPickerWithPalette(1, "高亮顏色", selectedShopHighlightColor, ImGuiColorEditFlags.NoAlpha);
        if (selectedShopHighlightColor != Service.Configuration.ShopHighlightColor)
        {
            Service.Configuration.ShopHighlightColor = selectedShopHighlightColor;
            Service.Configuration.Save();
        }

        ImGui.SetNextItemWidth(200f);
        int maxSearchResults = Service.Configuration.MaxSearchResults;
        if (ImGui.InputInt("最大搜尋結果數", ref maxSearchResults))
        {
            if (maxSearchResults is <= 50 and >= 1)
            {
                Service.Configuration.MaxSearchResults = (ushort)maxSearchResults;
                Service.Configuration.Save();
            }
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"使用文字指令時的最大搜尋結果數量，以防止洗頻。

最大允許值為 50。");

        var resultsViewTypeNames = Enum.GetNames<ResultsViewType>();
        var resultsViewTypeValues = Enum.GetValues<ResultsViewType>();
        var selectedResultsViewType = Array.IndexOf(resultsViewTypeValues, Service.Configuration.ResultsViewType);
        ImGui.SetNextItemWidth(200f);
        if (ImGui.Combo("結果顯示方式", ref selectedResultsViewType, resultsViewTypeNames, resultsViewTypeNames.Length))
        {
            Service.Configuration.ResultsViewType = resultsViewTypeValues[selectedResultsViewType];
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"插件顯示販售位置結果的方式。

「單一」將選取第一個結果並顯示在聊天視窗中。

「多重」將在彈出視窗中顯示結果。如果保留此設定，插件將像以前一樣運作，沒有變化。");

        var uiColors = Service.DataManager.GetExcelSheet<UIColor>().DistinctBy(i => i.ClassicFF).ToList();
        int npcNameChatColor = Service.Configuration.NPCNameChatColor;
        ImGui.SetNextItemWidth(200f);
        // my lame way to allow selection of colors as defined in the UIColor sheet
        if (ImGui.BeginCombo("NPC 名稱文字顏色", ""))
        {
            foreach (var color in uiColors)
            {
                var isChecked = Service.Configuration.NPCNameChatColor == color.RowId;
                var reversedColors = ImGui.ColorConvertU32ToFloat4(color.ClassicFF);
                // Seems like the above function reverses the order of the bytes
                // There's got to be a better way to do this, but brain no working :P
                Vector4 correctColors = new()
                {
                    X = reversedColors.W,
                    Y = reversedColors.Z,
                    Z = reversedColors.Y,
                    W = reversedColors.X,
                };
                if (ImGui.Checkbox($"###{color.RowId}", ref isChecked))
                {
                    Service.Configuration.NPCNameChatColor = (ushort)uiColors.Find(i => i.ClassicFF == ImGui.ColorConvertFloat4ToU32(reversedColors)).RowId;
                    Service.Configuration.Save();
                }
                ImGui.SameLine();
                _ = ImGui.ColorEdit4($"", ref correctColors, ImGuiColorEditFlags.None | ImGuiColorEditFlags.NoInputs);
            }
            ImGui.EndCombo();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"使用 /pvendor 搜尋時，NPC 名稱的聊天文字顏色。");

        var keyNames = Service.KeyState.GetValidVirtualKeys().Select(i => i.GetFancyName()).ToArray();
        keyNames = [.. keyNames.Prepend("None")];
        var keyValues = Service.KeyState.GetValidVirtualKeys().ToArray();
        keyValues = [.. keyValues.Prepend(VirtualKey.NO_KEY)];
        var selectedKey = Array.IndexOf(keyValues, Service.Configuration.SearchDisplayModifier);
        ImGui.SetNextItemWidth(200f);
        if (ImGui.Combo("結果顯示方式修飾鍵", ref selectedKey, keyNames, keyNames.Length))
        {
            Service.Configuration.SearchDisplayModifier = keyValues[selectedKey];
            Service.Configuration.Save();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(@"按住時更改結果顯示方式。");
    }
}