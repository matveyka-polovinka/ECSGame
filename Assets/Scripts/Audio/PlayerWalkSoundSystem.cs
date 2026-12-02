using Scellecs.Morpeh;
using System.Collections;
using System.Collections.Generic;
namespace Assets.Scripts.Audio
{
    public sealed class PlayerWalkSoundSystem : ISystem
    {
        public PlayerWalkSoundSystem(WalkMonoPlayer p) => _monoPlayer = p;
        private WalkMonoPlayer _monoPlayer;

        private Filter _entities;
        private Stash<WalkFlag> _flags;
        private Stash<WalkSoundSource> _wss;
        private Stash<WalkControllerLink> _wcl;

        public void OnAwake()
        {
            _entities = World.Filter
                    .With<WalkSoundSource>()
                    .With<WalkFlag>()
                    .Build();

            _flags = World.GetStash<WalkFlag>();
            _wss = World.GetStash<WalkSoundSource>();
            _wcl = World.GetStash<WalkControllerLink>();

            foreach (var entity in _entities)
            {
                ref var wcl = ref _wcl.Add(entity);
                wcl.Value = _monoPlayer.Add(_wss.Get(entity).Value);
            }
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _entities)
            {
                var wc = _wcl.Get(entity).Value;
                wc.Value = _flags.Get(entity).Value;
            }
        }













        public World World { get; set; }
        public void Dispose() { }
    }
}