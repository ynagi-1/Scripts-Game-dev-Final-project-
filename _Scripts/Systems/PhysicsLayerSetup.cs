using UnityEngine;

public static class PhysicsLayerSetup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Setup()
    {
        int player = LayerMask.NameToLayer("Player");
        int enemy  = LayerMask.NameToLayer("Enemy");
        if (player >= 0 && enemy >= 0)
            Physics2D.IgnoreLayerCollision(player, enemy, true);
    }
}