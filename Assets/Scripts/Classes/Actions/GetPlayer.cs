using NodeCanvas.Framework;
using ParadoxNotion.Design;
using Thor.Core;
using UnityEngine;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    [ParadoxNotion.Design.Icon("Tasks/GetPlayer")]
    public class GetPlayer : ActionTask
    {
        [RequiredField]
        [BlackboardOnly]
        [SerializeField]
        [ExposeField]
        private BBSimEntity m_output;
        
        [RequiredField]
        [SerializeField]
        [ExposeField]
        private IPlayerService.PlayerSlotType m_type;
        
        protected override string info => $"Get Player\nType: {m_type}";
        
        protected override void OnExecute()
        {
            var player = m_type == IPlayerService.PlayerSlotType.Primary ? Services.Players.PrimaryPlayer : Services.Players.SecondaryPlayer;
            if (player.IsValid())
            {
                m_output.SetValue(player.SimEntity);
                EndAction(true);
            }
            else
            {
                EndAction(false);
            }
        }
    }
}