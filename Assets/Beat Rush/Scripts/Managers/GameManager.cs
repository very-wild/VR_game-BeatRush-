using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private bool startOnPlay = true;

    public bool IsPlaying { get; private set; }

    private void Start()
    {
        if (startOnPlay)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (IsPlaying)
        {
            return;
        }

        IsPlaying = true;
        Debug.Log("Beat Rush started.");
    }

    public void EndGame()
    {
        if (!IsPlaying)
        {
            return;
        }

        IsPlaying = false;
        Debug.Log("Beat Rush ended.");
    }
}