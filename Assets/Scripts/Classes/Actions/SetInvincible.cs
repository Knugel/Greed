using NodeCanvas.Framework;
using ParadoxNotion.Design;
using Thor.Core;
using UnityEngine;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    public class SetInvincible : ActionTask
    {
        [RequiredField]
        [BlackboardOnly]
        [SerializeField]
        [ExposeField]
        private BBSimEntity m_target;
        
        public SetInvincible()
        {
            var bbSimEntity = new BBSimEntity
            {
                name = "Self"
            };
            m_target = bbSimEntity;
        }
        
        protected override void OnExecute()
        {
            if (m_target.IsValid)
            {
                m_target.Value.Inventory.DisableDebit(Services.Resource.HPResourceData);
                EndAction(true);
            }
            else
            { 
                EndAction(false);
            }
        }
    }
}