using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "FilmClipsScripting", menuName = "ScriptableObjects/FilmClipsScriptableObject", order = 1)]
public class FilmClipScriptableObjects : ScriptableObject
{
    [Header("Opening Film Clip")]
    public VideoClip openingClip;

    [Header("Good Clip Options")]
    public VideoClip[] goodOptions;

    [Header("Bad Clip Options")]
    public VideoClip[] badOptions;

    [Header("Buttons")]
    public ButtonOptions[] buttonTexts;
}

[System.Serializable]
public class ButtonOptions
{
    public string[] buttonText;
}