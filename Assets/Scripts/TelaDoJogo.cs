using UnityEngine;

public class TelaDoJogo : MonoBehaviour
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    private bool telaCheia = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        var objeto = new GameObject("TelaDoJogo");
        DontDestroyOnLoad(objeto);
        objeto.AddComponent<TelaDoJogo>();
        Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            return;
        }
        if (Input.GetKeyDown(KeyCode.F11))
        {
            telaCheia = !telaCheia;
            if (telaCheia)
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }
    }
#endif
}
