using NodeCanvas.Framework;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    [ParadoxNotion.Design.Icon("Tasks/StopWaves")]
    public class StopWaves : ActionTask
    {
        protected override void OnExecute()
        {
            WaveService.Instance.StopWave();
            EndAction(true);
        }
    }
}