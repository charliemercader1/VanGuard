using UnityEngine;
using UnityEngine.Formats.Alembic.Importer;

public class AlembicLoop : MonoBehaviour
{
    private AlembicStreamPlayer streamPlayer;

    void Start()
    {
        streamPlayer = GetComponent<AlembicStreamPlayer>();
    }

    void Update()
    {
        if (streamPlayer != null)
        {
            // Gamitin ang CurrentTime at Duration (Capital letters)
            float newTime = streamPlayer.CurrentTime + Time.deltaTime;

            if (newTime >= streamPlayer.Duration)
            {
                streamPlayer.CurrentTime = 0f; // Reset sa simula
            }
            else
            {
                streamPlayer.CurrentTime = newTime;
            }
        }
    }
}