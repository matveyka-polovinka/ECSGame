using Assets.Scripts.InputProcessing;
using Assets.Scripts.Movement;
using Scellecs.Morpeh;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    public sealed class PlayerSoundSystem : ISystem
    {    
        public World World { get; set; }
        private Filter _filter;
        private Stash<RigidbodyComponent> _rb;
        private Stash<InputComponent> _input;
        private Stash<WalkFlag> _flags;

        private readonly Dictionary<PlayerSoundState, SoundInstruction> SOUNDS = new()
        {
            {PlayerSoundState.Jump, new("Jump") },
            {PlayerSoundState.Fall, new("Fall") },
        };
        public PlayerSoundState State { set => Sound.Play.Invoke(SOUNDS[value]); }

        public void Dispose() { }

        public void OnAwake()
        {
            _filter = World.Filter
                .With<RigidbodyComponent>()
                .With<InputComponent>()
                .Build();

            _rb = World.GetStash<RigidbodyComponent>();
            _input = World.GetStash<InputComponent>();
            _flags = World.GetStash<WalkFlag>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach(Entity entity in _filter)
            {
                Vector3 velocity = _rb.Get(entity).Value.velocity;
                Vector3 input = _input.Get(entity).Value;

                ref WalkFlag wflag = ref _flags.Get(entity);
                wflag.Value = false;

                //if(velocity.y < 0) _entities.State = PlayerSoundState.Fall;
                if (false) { }

                else if (velocity.y > 0) State = PlayerSoundState.Jump;

                else if (input != Vector3.zero && velocity.y == 0f) wflag.Value = true;

                else Sound.StopPlayMain.Invoke();
            }
        }

        public enum PlayerSoundState
        {
            Idle, Fall, Jump, Walk,
        }
    }
}