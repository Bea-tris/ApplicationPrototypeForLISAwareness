using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Stores the static data associated with a sign.
/// Each SignData instance is a separate ScriptableObject asset.
/// </summary>
[CreateAssetMenu(fileName = "NewSign", menuName = "Signs/Sign Data")]
public class SignData : ScriptableObject
{
    [SerializeField] private string signID;
    [SerializeField] private VideoClip videoClip;
    [SerializeField] private string translation;

    public string SignID => signID;

    public VideoClip VideoClip => videoClip;

    public string Translation => translation;
}