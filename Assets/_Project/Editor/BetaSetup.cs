using UnityEditor;

public static class BetaSetup
{
    private const string MenuItemPath = "bip_project/Beta/Criar Menu Inicial";
    private const string PauseMenuItemPath = "bip_project/Beta/Criar Menu de Pausa";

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

    [MenuItem(PauseMenuItemPath)]
    private static void CriarMenuDePausa()
    {
        PauseMenuSetup.CriarNoCanvasDaCenaAberta();
    }

    [MenuItem(PauseMenuItemPath, true)]
    private static bool PodeCriarMenuDePausa()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
