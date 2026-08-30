using UnityEngine;

[System.Serializable]
public class BeatCell
{
    public int col;
    public int row;
    public string type;   // Slice: left / right
    public string cut;    // Slice: up / down / left / right / any

    // Empty or "slice" keeps the existing slicing gameplay.
    // "grabThrow" creates the new Catch & Return object.
    public string action;

    // Grab & Throw only: any / left / right.
    // If omitted, type is used as a backwards-compatible fallback.
    public string hand;

    // A value <= 0 uses the defaults configured on BeatSpawner.
    public int grabWindowBeats;
    public int throwWindowBeats;
    public int scoreValue;
}

[System.Serializable]
public class Note
{
    public BeatCell[] beats;
}

[System.Serializable]
public class Beatmap
{
    public bool loop = true;
    public Note[] notes;
}
