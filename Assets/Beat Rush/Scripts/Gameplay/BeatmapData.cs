using UnityEngine;

[System.Serializable]
public class BeatCell
{
    public int col;
    public int row;
    public string type; // left / right (hand)
    public string cut;//up / down / left / right / any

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