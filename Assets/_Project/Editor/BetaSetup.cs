using UnityEditor;

public static class BetaSetup
{
    private const string MenuItemPath = "bip_project/Beta/Criar Menu Inicial";

    [MenuItem(MenuItemPath)]
    private static void CriarMenuInicial()
    {
        MainMenuSetup.CriarOuAtualizarCena();
    }

    [MenuItem(MenuItemPath, true)]
    private static bool PodeCriarMenuInicial()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
