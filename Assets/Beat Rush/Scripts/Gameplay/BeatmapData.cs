using UnityEngine;

[System.Serializable]
public class BeatCell
{
    public int col;
    public int row;
    public string type;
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