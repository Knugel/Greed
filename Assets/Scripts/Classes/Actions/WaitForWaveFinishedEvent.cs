using NodeCanvas.Framework;
using ParadoxNotion.Design;
using Thor.Core;
using UnityEngine;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    public class WaitForWaveFinishedEvent : WaitForEvent
    {
        [BlackboardOnly]
        [SerializeField]
        [ExposeField]
        private BBSimEntity m_sourceOutput = new();
        
        protected override void Cleanup()
        {
            m_sourceOutput.Clear();
            base.Cleanup();
        }

        public override void OnGraphStarted()
        {
            mType = EntityEventType.Custom;
            base.OnGraphStarted();
        }

        protected override void Advance()
        {
            m_sourceOutput.SetValue(mEvents.Peek().Source);
            base.Advance();
        }

        protected override bool Validate(EntityEvent entityEvent)
        {
            return entityEvent.StringValue == "wave_finished";
        }
    }
}