using UnityEngine;

public class PlayDeathAnimation : MonoBehaviour
{
    public string deathClip = "Player_Death";

    void Start()
    {
        var anim = GetComponent<Animator>();
        if (anim != null) anim.Play(deathClip);
    }
}