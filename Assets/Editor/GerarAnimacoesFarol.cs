using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

[InitializeOnLoad]
public static class GerarAnimacoesFarol
{
    private const string Origem = "Assets/Sprites/platformer-starter-kit-32x32-free/assets/";
    private const string Destino = "Assets/Resources/AnimacoesFarol";

    static GerarAnimacoesFarol() => EditorApplication.delayCall += GerarQuandoPronto;

    private static void GerarQuandoPronto()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += GerarQuandoPronto;
            return;
        }
        if (!AssetDatabase.LoadAssetAtPath<AnimatorController>(Destino + "/Jogador.controller") ||
            !AssetDatabase.LoadAssetAtPath<AnimatorController>(Destino + "/Slime.controller"))
            Gerar();
    }

    [MenuItem("Eco do Farol/Gerar animações")]
    public static void Gerar()
    {
        if (!AssetDatabase.IsValidFolder(Destino))
            AssetDatabase.CreateFolder("Assets/Resources", "AnimacoesFarol");
        CriarControlador("Jogador", new (string estado, string pasta, string prefixo, int quadros, float fps, bool loop)[]
        {
            ("Idle", "hero", "hero_idle", 4, 6, true),
            ("Run", "hero", "hero_run", 6, 11, true),
            ("Jump", "hero", "hero_jump", 2, 8, false),
            ("Fall", "hero", "hero_fall", 2, 8, true),
            ("Climb", "hero", "hero_climb", 4, 8, true)
        });
        CriarControlador("Slime", new (string estado, string pasta, string prefixo, int quadros, float fps, bool loop)[]
        {
            ("Walk", "enemies", "slime_walk", 4, 8, true),
            ("Death", "enemies", "slime_death", 4, 9, false)
        });
        AssetDatabase.SaveAssets();
        Debug.Log("Animações do Eco do Farol prontas.");
    }

    private static void CriarControlador(string nome, (string estado, string pasta, string prefixo, int quadros, float fps, bool loop)[] estados)
    {
        string caminho = Destino + "/" + nome + ".controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(caminho) != null) return;
        // Valida todos os quadros antes de criar o controlador.
        foreach (var e in estados)
            for (int i = 0; i < e.quadros; i++)
                if (AssetDatabase.LoadAssetAtPath<Sprite>(Origem + e.pasta + "/" + e.prefixo + "_" + i + ".png") == null)
                    throw new InvalidOperationException("Quadro ausente: " + e.prefixo + "_" + i);
        AnimatorController controlador = AnimatorController.CreateAnimatorControllerAtPath(caminho);
        foreach (var e in estados)
        {
            string arquivo = Destino + "/" + e.prefixo + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(arquivo);
            if (clip == null)
            {
                clip = new AnimationClip { name = e.estado, frameRate = e.fps };
                var quadros = new ObjectReferenceKeyframe[e.quadros + 1];
                for (int i = 0; i <= e.quadros; i++)
                {
                    int quadro = i == e.quadros ? (e.loop ? 0 : e.quadros - 1) : i;
                    quadros[i] = new ObjectReferenceKeyframe
                    {
                        time = i / e.fps,
                        value = AssetDatabase.LoadAssetAtPath<Sprite>(Origem + e.pasta + "/" + e.prefixo + "_" + quadro + ".png")
                    };
                }
                AnimationUtility.SetObjectReferenceCurve(clip,
                    EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), quadros);
                var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
                ajustes.loopTime = e.loop;
                AnimationUtility.SetAnimationClipSettings(clip, ajustes);
                AssetDatabase.CreateAsset(clip, arquivo);
            }
            var estado = controlador.layers[0].stateMachine.AddState(e.estado);
            estado.motion = clip;
        }
        EditorUtility.SetDirty(controlador);
    }
}
