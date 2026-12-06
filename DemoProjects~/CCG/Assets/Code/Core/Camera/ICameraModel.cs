using Kekchpek.DragonData;

namespace CCG.Core.Camera
{
    public interface ICameraModel
    {
        Bindable<UnityEngine.Camera> CurrentCamera { get; }
    }
}
