using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using KamiLib.Classes;
using KamiLib.Window;

namespace SortaKinda.Windows;

public class TutorialWindow : Window {
    private readonly TabBar tabBar;

    public TutorialWindow() : base(Loc.T("SortaKinda - Tutorial"), new Vector2(640.0f, 425.0f)) {

        Flags |= ImGuiWindowFlags.NoScrollbar;
        Flags |= ImGuiWindowFlags.NoScrollWithMouse;

        tabBar = new TabBar("TutorialTabBar", [
            new TutorialAboutTab(),
            new TutorialSortingRules(),
            new TutorialConfiguringInventory(),
            new TutorialAdvancedSorting()
        ]);
    }

    protected override void DrawContents() 
        => tabBar.Draw();

    public override void OnClose() 
        => System.WindowManager.RemoveWindow(this);
}

public class TutorialAboutTab : ITabItem {
    public string Name => Loc.T("About");
    
    public bool Disabled => false;
    
    public void Draw() {
        ImGuiHelpers.ScaledDummy(10.0f);
        
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, 10.0f * ImGuiHelpers.GlobalScale));
        
        ImGui.TextWrapped(AboutText);
        
        ImGui.PopStyleVar();
    }

    private static string AboutText => Loc.T("Welcome to SortaKinda! A highly customizable inventory management tool.\n") +
                                     Loc.T("This plugin was designed for you to define precisely what items you want to always be in specific sections of your inventory.\n\n") +
                                     Loc.T("SortaKinda has no relation to the built in 'isort' function. It does not interact with 'isort' in any way.\n") +
                                     Loc.T("SortaKinda will override any other sorting systems you attempt to use.\n\n") +
                                     Loc.T("Automatic sort triggers are available in the general settings tab, these triggers allow SortaKinda to automatically re-sort your inventory as you are playing.\n\n") +
                                     Loc.T("There may be times where SortaKinda might not catch a change, worry not as triggers should be frequent enough to sort things out on the next change.");
}

public class TutorialSortingRules : ITabItem {
    public string Name => Loc.T("Sorting Rules");
    
    public bool Disabled => false;
    
    public void Draw() {
        ImGuiHelpers.ScaledDummy(10.0f);
        
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, 10.0f * ImGuiHelpers.GlobalScale));
        
        ImGui.TextWrapped(SortingRulesHelp);
        
        ImGui.PopStyleVar();
    }

    private static string SortingRulesHelp => Loc.T("Sorting rules are definitions for what items you want to allow into specific inventory slots.\n") +
                                            Loc.T("Rules are shown on the left side of the configuration window, new rules are added to the bottom of the list.\n\n") +
                                            Loc.T("Rules can be deleted by pressing and holding Shift and Control at the same time, then clicking the trash icon. The 'Unsorted' rule can not be deleted.\n\n") +
                                            Loc.T("If multiple types of filters are used in the same rule, then an item will only be allowed if all filter types permit it.\n\n") +
                                            Loc.T("For example, if you set a rule with ItemType: Miscallany, and ItemRarity: Green, then only items that are both Miscellany AND Green rarity will be allowed in those slots.\n\n") +
                                            Loc.T("Items that don't match any rules will be moved into the 'Unsorted' sections of your inventory. You must always have some inventory slots marked as 'Unsorted'.\n\n") +
                                            Loc.T("If SortaKinda is unable to move an item out of a sorted section into a 'Unsorted' section, then it will act as if that item belongs in the sorted section and order it based on that sections rule.");
}

public class TutorialConfiguringInventory : ITabItem {
    public string Name => Loc.T("Using Rules");
    
    public bool Disabled => false;
    
    public void Draw() {
        ImGuiHelpers.ScaledDummy(10.0f);
        
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, 10.0f * ImGuiHelpers.GlobalScale));
        
        ImGui.TextWrapped(UsingRulesHelp);
        
        ImGui.PopStyleVar();
    }

    private static string UsingRulesHelp => Loc.T("To use rules, you need to first select a rule on the left side of the configuration window.\n") +
                                          Loc.T("The currently selected rule will have a filledin dot next to the color/name of the rule.\n\n") +
                                          Loc.T("Once you have a rule selected you can 'paint' your inventory slots on the right side of the configuration window. Painted slots do not have to be adjacent to each other.\n\n") +
                                          Loc.T("Whenever a sort is triggered, items that match the rules of a painted inventory slot will try to be moved into those inventory slots, and then re-ordered according to the rule's settings.\n") +
                                          Loc.T("Items that don't match a rule but are in a rules inventory slots will be moved out into 'Unsorted' slots.\n\n") +
                                          Loc.T("You must always have some inventory slots marked as 'Unsorted'.");
}

public class TutorialAdvancedSorting : ITabItem {
    public string Name => Loc.T("Advanced Techniques");
    
    public bool Disabled => false;
    
    public void Draw() {
        ImGuiHelpers.ScaledDummy(10.0f);
        
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(ImGui.GetStyle().ItemSpacing.X, 10.0f * ImGuiHelpers.GlobalScale));
        
        ImGui.TextWrapped(AdvancedTech);

        ImGui.PopStyleVar();
    }

    private static string AdvancedTech => Loc.T("SortaKinda evaluates sorting rules in a specific order, ") +
                                        Loc.T("this allows you to define rules in such a way that you can have items that match multiple rules always end up in one specific section of your inventory.\n\n") +
                                        Loc.T("Rules are evaluated from the top of the list (where 'Unsorted' is), to the bottom of the list (where the add new rule button is), ") +
                                        Loc.T("If an item would be allowed by multiple rules, the rule lowest in the list will get the item in the end.\n\n") +
                                        Loc.T("You can use this characteristic of SortaKinda to define generalized sorting rules at the top of the list, and more specific sorting rules at the bottom of the list, ") +
                                        Loc.T("any items that match the more specific rules at the bottom will have the items in the end.\n\n") +
                                        Loc.T("In other words, you can consider the order the rules are in to be a soft-priority system, where the rules on the bottom are more important.");
}