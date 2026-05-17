global using BTD_Mod_Helper.Extensions;
using System.Collections;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using HarmonyLib;
using MelonLoader;
using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Unity.UI_New.GameOver;
using Il2CppAssets.Scripts.Unity.UI_New;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Unity.Menu;
using NextLevelButton;
using UnityEngine;
using UnityEngine.UI;

[assembly: MelonInfo(typeof(NextLevelButton.NextLevelButton), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace NextLevelButton;

public class NextLevelButton : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<NextLevelButton>("NextLevelButton loaded!");
    }
}

[HarmonyPatch(typeof(VictoryScreen))]
internal static class VictoryScreenPatch
{
    private const string ButtonName = "NextLevelButton";
    private static bool startingNextMode;

    [HarmonyPostfix]
    [HarmonyPatch(nameof(VictoryScreen.Open))]
    private static void Open(VictoryScreen __instance)
    {
        AddOrUpdateNextLevelButton(__instance, __instance.freePlayBtn != null && __instance.freePlayBtn.interactable);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(VictoryScreen.ButtonsInteractive))]
    private static void ButtonsInteractive(VictoryScreen __instance, bool canInteract)
    {
        AddOrUpdateNextLevelButton(__instance, canInteract);
    }

    private static void AddOrUpdateNextLevelButton(VictoryScreen victoryScreen, bool canInteract)
    {
        var freePlayButton = victoryScreen.freePlayBtn;
        if (freePlayButton == null)
        {
            return;
        }

        var nextMode = GetNextMode();
        var nextLevelButton = GetExistingButton(freePlayButton);
        if (nextMode == null)
        {
            nextLevelButton?.gameObject.SetActive(false);
            return;
        }

        if (nextLevelButton == null)
        {
            nextLevelButton = CreateNextLevelButton(freePlayButton);
        }

        nextLevelButton.Button.interactable = canInteract;
        nextLevelButton.Button.SetOnClick(() => OpenNextMode(victoryScreen, nextMode));
        nextLevelButton.gameObject.SetActive(true);
    }

    private static NextMode? GetNextMode()
    {
        var inGame = InGame.instance;
        if (inGame == null)
        {
            return null;
        }

        var difficulty = inGame.SelectedDifficulty;
        var mode = inGame.SelectedMode;
        var map = inGame.SelectedMap;
        if (string.IsNullOrEmpty(map))
        {
            return null;
        }

        if (mode == "Standard" || mode == difficulty)
        {
            return difficulty switch
            {
                "Easy" => new NextMode(map, "Easy", "PrimaryOnly"),
                "Medium" => new NextMode(map, "Medium", "MilitaryOnly"),
                "Hard" => new NextMode(map, "Hard", "MagicOnly"),
                _ => null
            };
        }

        return mode switch
        {
            "PrimaryOnly" => new NextMode(map, "Easy", "Deflation"),
            "Deflation" => new NextMode(map, "Medium", "Standard"),
            "MilitaryOnly" => new NextMode(map, "Medium", "Apopalypse"),
            "Apopalypse" => new NextMode(map, "Medium", "Reverse"),
            "Reverse" => new NextMode(map, "Hard", "Standard"),
            "MagicOnly" => new NextMode(map, "Hard", "DoubleMoabHealth"),
            "DoubleMoabHealth" => new NextMode(map, "Hard", "HalfCash"),
            "HalfCash" => new NextMode(map, "Hard", "AlternateBloonsRounds"),
            "AlternateBloonsRounds" => new NextMode(map, "Hard", "Impoppable"),
            "Impoppable" => new NextMode(map, "Hard", "Clicks"),
            "Clicks" => null,
            _ => null
        };
    }

    private static void OpenNextMode(VictoryScreen victoryScreen, NextMode nextMode)
    {
        if (startingNextMode)
        {
            return;
        }

        startingNextMode = true;
        MelonCoroutines.Start(StartNextModeAfterHome(victoryScreen, nextMode));
    }

    private static ModHelperButton? GetExistingButton(Button freePlayButton)
    {
        var existingTransform = freePlayButton.transform.parent.Find(ButtonName);
        return existingTransform == null ? null : existingTransform.GetComponent<ModHelperButton>();
    }

    private static ModHelperButton CreateNextLevelButton(Button freePlayButton)
    {
        var freePlayRect = freePlayButton.GetComponent<RectTransform>();
        var info = new Info(ButtonName)
        {
            AnchorMin = freePlayRect.anchorMin,
            AnchorMax = freePlayRect.anchorMax,
            Pivot = freePlayRect.pivot,
            Position = freePlayRect.anchoredPosition + new Vector2(0, -105),
            Scale = freePlayRect.localScale,
            SizeDelta = freePlayRect.sizeDelta
        };

        var nextLevelButton = ModHelperButton.Create(info, VanillaSprites.BlueBtnSquare, null);
        nextLevelButton.AddText(new Info("Text", 0, -210, 650, 130), "NEXT LEVEL", 72f);
        nextLevelButton.SetParent(freePlayButton.transform.parent);

        return nextLevelButton;
    }

    private static IEnumerator StartNextModeAfterHome(VictoryScreen victoryScreen, NextMode nextMode)
    {
        victoryScreen.HomeClicked();

        var menuManager = MenuManager.instance;
        if (menuManager == null)
        {
            startingNextMode = false;
            yield break;
        }

        for (var i = 0; i < 300 && (MenuManager.IsIngame || menuManager.IsClosingOrOpeningMenu); i++)
        {
            yield return null;
        }

        if (MenuManager.IsIngame)
        {
            ModHelper.Warning<NextLevelButton>("Timed out waiting for the previous game to close before starting the next level.");
            startingNextMode = false;
            yield break;
        }

        yield return ClearMenusAndPopups(menuManager);

        InGameData.CreateNewInstance();

        var gameData = InGameData.Editable;
        gameData.SetupNormalGame(nextMode.Map, null);
        gameData.selectedMap = nextMode.Map;
        gameData.selectedDifficulty = nextMode.Difficulty;
        gameData.selectedMode = nextMode.Mode;

        if (UI.instance == null)
        {
            ModHelper.Warning<NextLevelButton>("Could not start the next level because UI.instance was null.");
            startingNextMode = false;
            yield break;
        }

        UI.instance.LoadGame(null, null, null, true, false);
        startingNextMode = false;
    }

    private static IEnumerator ClearMenusAndPopups(MenuManager menuManager)
    {
        PopupScreen.instance?.HideAllPopups();
        menuManager.CloseAllMenus();

        for (var i = 0; i < 120 && (menuManager.IsAnyMenuOpen() || menuManager.IsClosingOrOpeningMenu ||
                                    PopupScreen.instance?.IsPopupActiveOrLoading() == true); i++)
        {
            PopupScreen.instance?.HideAllPopups();
            yield return null;
        }
    }

    private sealed class NextMode
    {
        public NextMode(string map, string difficulty, string mode)
        {
            Map = map;
            Difficulty = difficulty;
            Mode = mode;
        }

        public string Map { get; }
        public string Difficulty { get; }
        public string Mode { get; }
    }
}
