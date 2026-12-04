using TMPro;
using UnityEngine;

public class PlayerPanel : MonoBehaviour
{
    [SerializeField] TMP_Text _coinsText;
    [SerializeField] Player _player;

    // Shown in the Inspector so you can watch the value while playing.
    // It is only a copy for display: it is overwritten every frame from the player's data,
    // so changing it in the Inspector does not change the real coins.
    [SerializeField] int _coins;

    void Update()
    {
        // Players are spawned at runtime (PlayerInputManager), so find one if none is assigned.
        if (_player == null)
        {
            _player = FindFirstObjectByType<Player>();
            if (_player == null) return;
        }

        _coins = _player.Data.Coins;
        _coinsText.text = _coins.ToString();
    }
}
