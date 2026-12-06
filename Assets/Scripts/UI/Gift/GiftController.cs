using Assets.Scripts.UI.Messages;
using System;
using System.Collections;
using UnityEngine;
using YG;

namespace Assets.Scripts.UI.Gift
{
    public class GiftController : MonoBehaviour
    {
        public static Action ADVShowSent;

        private bool _isForcedSent = false;

        private void Start()
        {
            ADVShowSent += ADVShowSentMethod;
            YG2.onCloseInterAdvWasShow += ADVShowCompleted;
        }


        private void ADVShowSentMethod()
        {
            _isForcedSent = true;
        }
        private void ADVShowCompleted(bool value)
        {
            if (value && _isForcedSent)
            {
                GiveGift();
                _isForcedSent = false;
            }
        }
        private void GiveGift()
        {
            StartCoroutine(GiftCoroutine());
        }
        private IEnumerator GiftCoroutine()
        {
            GameMessage.ShowMessage?.Invoke(MessageType.ADVShow);

            yield return new WaitForSeconds(2f);

            YG2.InterstitialAdvShow();
            GameMessage.ShowMessage?.Invoke(MessageType.ADVGift);

            // ВЫДАДИМ ПОДАРОЧЕК

            YG2.SaveProgress();
        }
    }
}