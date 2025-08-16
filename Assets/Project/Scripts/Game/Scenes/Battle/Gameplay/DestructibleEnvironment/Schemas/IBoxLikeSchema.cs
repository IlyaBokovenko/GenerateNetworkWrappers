using System;
using Project.Codegen.Attributes;
using UnityEngine;

namespace Project.Scripts.Game.Scenes.Battle.Gameplay.DestructibleEnvironment.Schemas
{
    [Schema("BoxLike")]
    public interface IBoxLikeSchema
    {
        // event delegates
        delegate void DestructionDelegate(Vector3 direction);
        
        // events
        event DestructionDelegate Destruction;
        
        [Teleport]
        event Action OnDbgReset;
        
        // state
        ushort Health { get; set; }
        
        // commands
        void GetHit(ushort damage);
        void Destroy(Vector3 direction);

        void DbgReset();
    }
}