using System;

namespace Project.Scripts.Game.Scenes.Battle.Gameplay.DestructibleEnvironment.Schemas
{
    
    
    [Codegen.Attributes.Schema("WallLike")]
    public interface IWallSchema
    {
        // event delegates
        delegate void DestructionDelegate(bool isFromBehind);
        
        // events
        event DestructionDelegate Destruction;
        event Action OnDbgReset;
        
        // state
        ushort Health { get; set; }
        
        // commands
        void GetHit(short damageAndSide);
        void DbgReset();
    }
}
