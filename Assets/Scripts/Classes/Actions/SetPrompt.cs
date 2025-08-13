using NodeCanvas.Framework;
using ParadoxNotion.Design;
using Thor.Core;
using UnityEngine;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    [ParadoxNotion.Design.Icon("Tasks/SetPrompt")]
    public class SetPrompt : ActionTask
    {
        [RequiredField]
        [BlackboardOnly]
        [SerializeField]
        [ExposeField]
        private BBSimEntity m_target;

        [RequiredField]
        [SerializeField]
        [ExposeField]
        private LocID m_text;
        
        protected override string info => $"Set Prompt\nPrompt: <color=\"{(m_text == 0 ? "red" : "green")}\">{Services.Loc.GetDebugString(m_text, 100)}</color>";
        
        public SetPrompt()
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
                var inputContext = m_target.Value.GetAvatar().GetComponent<InputContext>();
                if (inputContext is IPromptContext promptContext)
                {
                    promptContext.SetPromptText(m_text);
                    EndAction(true);
                    return;
                }
            }
            
            EndAction(false);
        }
    }
}