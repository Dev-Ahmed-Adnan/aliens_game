using TMPro;
using UnityEngine;

public class PlayerPanel : MonoBehaviour
{
    [SerializeField] TMP_Text _coinsText;
    [SerializeField] Player _player;

    void Update()
    {
        // Players are spawned at runtime (PlayerInputManager), so find one if none is assigned.
        if (_player == null)
        {
            _player = FindFirstObjectByType<Player>();
            if (_player == null) return;
        }

        _coinsText.text = _player.Data.Coins.ToString();
    }
}
