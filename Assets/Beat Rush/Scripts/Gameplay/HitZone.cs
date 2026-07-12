using UnityEngine;

public class HitZone : MonoBehaviour
{
    [SerializeField] private BeatType saberHand = BeatType.Left;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Beat")) return;

        BeatObject beat = other.GetComponent<BeatObject>();
        if (beat == null) return;

        if (beat.Type != saberHand)
        {
            RegisterMiss(beat);          // wrong hand
            return;
        }

        // Direction check goes here later:
        // if (!DirectionMatches(beat.RequiredCut)) { RegisterMiss(beat); return; }

        RegisterHit(beat);
    }

    private void RegisterHit(BeatObject beat)
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPoint();

        beat.OnHit();
    }

    private void RegisterMiss(BeatObject beat)
    {
        if (MissManager.Instance != null)
            MissManager.Instance.AddMiss();

        beat.OnHit();
    }
}