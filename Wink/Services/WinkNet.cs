using Photon.Pun;
using UnityEngine;

namespace Wink
{
    // Rides PunManager's stable, shared PhotonView (attached in a PunManager.Awake postfix), so the
    // RPC needs no ViewID plumbing. Modded clients play the real wink on the sender's Semibot;
    // unmodded clients ignore the name and instead see the vanilla blink we send alongside.
    internal class WinkNet : MonoBehaviour
    {
        // Long enough for remote weights to lerp visibly up (~0.1s at 60fps) and read as a blink,
        // short enough that the face is open again well before the wink overlay finishes.
        private const float BlinkSeconds = 0.3f;

        private static float _blinkStopAt;

        // Local player just winked: tell modded clients which flavor, and flash the stock closed-eyes
        // face briefly so unmodded clients see a blink (the closest face their game can render).
        public static void Send(PlayerAvatar avatar, WinkStyle style)
        {
            if (!PhotonNetwork.InRoom || PhotonNetwork.CurrentRoom.PlayerCount <= 1) return;

            PunManager.instance.photonView.RPC(nameof(WinkRPC), RpcTarget.Others,
                SemiFunc.PhotonViewIDPlayerAvatarLocal(), (int)style);

            if (WinkConfig.BlinkForOthers.Value)
            {
                avatar.PlayerExpressionSet(WinkConfig.BlinkSlot, 100f);
                _blinkStopAt = Time.time + BlinkSeconds;
            }
        }

        [PunRPC]
        public void WinkRPC(int _avatarViewID, int _style, PhotonMessageInfo _info = default)
        {
            var avatar = SemiFunc.PlayerAvatarGetFromPhotonID(_avatarViewID);
            if (avatar == null || avatar.playerExpression == null) return;
            // Only the Semibot's owner gets to wink it - no third-party puppeteering.
            if (_info.Sender == null || avatar.photonView == null || avatar.photonView.Owner != _info.Sender) return;

            WinkAnim.Start(avatar.playerExpression,
                _style == (int)WinkStyle.Seductive ? WinkStyle.Seductive : WinkStyle.Normal);
        }

        private void Update()
        {
            // End the vanilla blink shortly after it starts - without a stop, remote clients
            // hold the closed-eyes face until the dict entry clears.
            if (_blinkStopAt > 0f && Time.time >= _blinkStopAt)
            {
                _blinkStopAt = 0f;
                if (PlayerAvatar.instance != null)
                    PlayerAvatar.instance.PlayerExpressionStop(WinkConfig.BlinkSlot);
            }
        }
    }
}
