using NodeCanvas.Framework;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    [ParadoxNotion.Design.Icon("Tasks/StartWaves")]
    public class StartWaves : ActionTask
    {
        protected override void OnExecute()
        {
            WaveService.Instance.StartWave();
            EndAction(true);
        }
    }
}