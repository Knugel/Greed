using NodeCanvas.Framework;

namespace Mod_90081064e44148eb97599dd0fa01bd85.Actions
{
    public class IsWaveActive : ConditionTask
    {
        protected override bool OnCheck()
        {
            return WaveService.Instance.IsWaveActive;
        }
    }
}