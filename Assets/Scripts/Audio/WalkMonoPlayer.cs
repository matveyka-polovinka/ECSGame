using Scellecs.Morpeh;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class WalkMonoPlayer : MonoBehaviour
    {
        [SerializeField] private float 
            _minVolume, 
            _maxVolume, 
            _minPitch, 
            _maxPitch;

        public WalkController Add(AudioSource source)
        {
            WalkController vc = new();

            StartCoroutine(Walk(source, vc));

            return vc;
        }

        private SoundInstruction _instr =>  new
        (
            "Walk", 
            Random.Range(_minVolume, _maxVolume), 
            Random.Range(_minPitch, _maxPitch)
        );
        private IEnumerator Walk(AudioSource source, WalkController vc)
        {
            while (true)
            {
                while (!vc.Value) yield return null;
                Sound.PlayMain.Invoke(_instr);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
    public class WalkController { public bool Value = false; }
    public struct WalkControllerLink : IComponent { public WalkController Value; }
}