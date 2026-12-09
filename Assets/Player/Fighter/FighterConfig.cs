
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "NewFighterConfig", menuName = "Fighter Config")]
public class FighterConfig : ScriptableObject
{
    [BoxGroup("Movement")] public float moveSpeed = 4f;
    [BoxGroup("Movement")] public float runSpeed = 7f;
    [BoxGroup("Movement")] public float jumpForce = 11.5f;
    [BoxGroup("Movement")] public float groundFriction = 3f;

    [BoxGroup("Gravity")] public float baseGravity = 3.5f;
    [BoxGroup("Gravity")] public float fallMultiplier = 2.5f;
    [BoxGroup("Gravity")] public float fastFallMultiplier = 1.5f;
    [BoxGroup("Gravity")] public float terminalVelocity = 20f;

    [BoxGroup("Fighter Stats")] public int startingStocks = 3;
    [BoxGroup("Fighter Stats")] public float weightMultiplier = 1f;
    [BoxGroup("Fighter Stats")] public float baseAttackForce = 10f;
    [BoxGroup("Fighter Stats")] public float abilityCooldown = 3f;

    [BoxGroup("Combat Hitbox")] public Vector2 hitboxSize = new Vector2(1.2f, 1.2f);
    [BoxGroup("Combat Hitbox")] public Vector2 hitboxOffset = new Vector2(0.8f, 0f);
    [BoxGroup("Combat Hitbox")] public float knockbackLift = 0.35f;
    [BoxGroup("Combat Hitbox")] public float hitstunDuration = 0.25f;
}