using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Cursor", menuName = "Scriptable Objects/UI/Cursor")]
public class CursorAsset : ScriptableObject
{
    public Texture2D Cursor;
    public Vector2 HotSpot;
}