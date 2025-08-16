using System;
using Project.Codegen.Attributes;

namespace Project.Scripts.Game.Scenes.Battle.Gameplay.DestructibleEnvironment.Schemas
{
    [Schema("Explosible")]
    public interface IExplosibleSchema
    {
        [PackToEnum("State")]
        bool IsSmoking { get; set; }
        [PackToEnum("State")]
        bool IsExploded { get; set; }
        
        // events
        event Action Smoked;
        event Action Exploded;
        event Action OnDbgReset;
        
        // state
        ushort Health { get; set; }
        
        // commands
        void GetHit(ushort damage, int hitterId);
        void DbgReset();
    }
}