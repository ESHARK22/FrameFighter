using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using NaughtyAttributes;

public enum ControlScheme
{
    KeyboardWASD,
    KeyboardArrows,
    Gamepad
}

[Serializable]
public struct PlayerSpawnSlot
{
    public Transform spawnPoint;
    public ControlScheme controlScheme;
}

public class GameManager : MonoBehaviour
{
    [BoxGroup("Spawning")] [Required] [SerializeField]
    private GameObject playerPrefab;

    [BoxGroup("Spawning")] [SerializeField]
    private List<PlayerSpawnSlot> spawnSlots = new List<PlayerSpawnSlot>();

    public List<Fighter> ActiveFighters { get; private set; } = new List<Fighter>();
    public Fighter AdvantageFighter { get; private set; } 

    private void Awake()
    {
        // Set the physics tick rate (60hz)
        Time.fixedDeltaTime = 1.0f / 60.0f;

        Debug.Log($"[GameManager] Physics timestep locked to: {Time.fixedDeltaTime} s (60Hz)");
    }

    private void Start()
    {
        SpawnAllFighters();
    }

    private void SpawnAllFighters()
    {
        var gamepadIndex = 0;

        for (var i = 0; i < spawnSlots.Count; i++)
        {
            var slot = spawnSlots[i];

            if (slot.spawnPoint == null)
            {
                Debug.LogError("[GameManager] Spawn point is null!");
                continue;
            }

            InputDevice device = null;
            if (slot.controlScheme == ControlScheme.Gamepad)
            {
                if (gamepadIndex < Gamepad.all.Count)
                    device = Gamepad.all[gamepadIndex++];
            }
            else
            {
                device = Keyboard.current;
            }

            if (device == null)
            {
                Debug.LogWarning($"[GameManager] No device found for Player {i + 1} ({slot.controlScheme})!");
                continue;
            }

            var playerInput = PlayerInput.Instantiate(
                playerPrefab,
                controlScheme: slot.controlScheme.ToString(),
                pairWithDevice: device
            );

            playerInput.gameObject.name = $"Player {i + 1} ({slot.controlScheme})";
            playerInput.transform.position = slot.spawnPoint.position;

            if (playerInput.TryGetComponent<Fighter>(out var fighter))
            {
                ActiveFighters.Add(fighter);
                fighter.OnHitLanded += attacker => AdvantageFighter = attacker;
            }
        }
    }
}