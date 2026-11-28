using MGSC;
using ModConfigMenu.Components;
using ModConfigMenu.Services;
using System.IO;
using System.Reflection;
using UnityEngine;

#pragma warning disable IDE0060
namespace ModConfigMenu
{
    public static class Plugin
    {
        public static string ModAssemblyLocation => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        public readonly static string AllModsConfigPath = $"{Application.persistentDataPath}/../Quasimorph_ModConfigs";

        public readonly static string MCMConfigPath = Path.Combine(AllModsConfigPath, "MCM");

        public const string MCM_CONTROLLED_SUFFIX = "_mcm";

        public const string MCM_EMBEDDEDRESOURCE_FILENAME = "ModConfigMenu.mcmassets";

        public const string MCM_FILERESOURCE_FILENAME = "mcmassets";
        public const string MCM_FILERESOURCE_FILENAME_UNITY6 = "mcmassets6";

        [Hook(ModHookType.BeforeBootstrap)]
        public static void BeforeBootstrap(IModContext context)
        {
            Directory.CreateDirectory(MCMConfigPath);
        }

        [Hook(ModHookType.MainMenuStarted)]
        public static void MainMenuButton(IModContext context)
        {
            LocalizationHelper.AddKeyToAllDictionaries("ui.mods.desc", "MODS");

            Logger.LogDebug("Main Menu Started");

            var mainMenu = GameObject.FindObjectOfType<MainMenuScreen>(true);
            var menuButtons = mainMenu.transform.Find("MenuButtons");
            var buttonPrefab = menuButtons.GetChild(0);
            var myButtonInstance = GameObject.Instantiate(buttonPrefab, menuButtons);
            myButtonInstance.SetSiblingIndex(1);

            var mainMenuModsCommonButton = myButtonInstance.GetComponent<CommonButton>();
            mainMenuModsCommonButton.ChangeLabel("ui.mods.desc");
            mainMenuModsCommonButton.OnClick -= mainMenu.StartGameBtnOnClick;
            mainMenuModsCommonButton.OnClick += delegate (CommonButton button, int amount)
            {
                UI.Chain<ModConfigMenu>().HideAll().Show();
            };
            Logger.Flush();
        }

        [Hook(ModHookType.ResourcesLoad)]
        public static object LoadCustomResource(System.String path)
        {
            return LoadFromFileResource(path);
        }

        private static object LoadFromFileResource(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (path.Contains(nameof(ModConfigMenu)))
            {
                var mcm = Importer.LoadFileFromBundle<GameObject>(GetAssetsByVersion(), "MCM");
                mcm.AddComponent<ModConfigMenu>();
                mcm.gameObject.SetActive(false);
                return mcm;
            }
            else if (path.Contains(nameof(ColorPickerController)))
            {
                var colorPickerRoot = Importer.LoadFileFromBundle<GameObject>(GetAssetsByVersion(), "ColorPickerRoot");
                colorPickerRoot.AddComponent<ColorPickerController>();
                colorPickerRoot.SetActive(false);
                return colorPickerRoot;
            }
            else if (path.Contains(nameof(ChangeModConfirmationPanel)))
            {
                var saveModConfirmPanel = Importer.LoadFileFromBundle<GameObject>(GetAssetsByVersion(), "SaveModConfirmPanel");
                saveModConfirmPanel.AddComponent<ChangeModConfirmationPanel>();
                saveModConfirmPanel.gameObject.SetActive(false);
                return saveModConfirmPanel;
            }
            return null;
        }

        public static string GetAssetsByVersion()
        {
            var gameVersion = Application.version;
            var unityVersion = Application.unityVersion;
            Logger.LogDebug($"Game Version: {gameVersion}, Unity Version: {unityVersion}");
            if (gameVersion.Contains("1.0"))
            {
                return MCM_FILERESOURCE_FILENAME;
            }
            else
            {
                return MCM_FILERESOURCE_FILENAME_UNITY6;
            }
        }
    }
}
#pragma warning restore IDE0060