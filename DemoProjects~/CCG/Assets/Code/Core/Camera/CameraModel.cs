using Kekchpek.DragonData;

namespace CCG.Core.Camera
{
    public class CameraModel : ICameraMutableModel
    {
        private readonly Mutable<UnityEngine.Camera> _camera =
            new DragonDataEnvironment().GetReferenceValue<UnityEngine.Camera>("UnityMVVM." + nameof(CurrentCamera));
        public Bindable<UnityEngine.Camera> CurrentCamera => _camera;
        public void SetCamera(UnityEngine.Camera camera)
        {
            _camera.Set(camera);
        }
    }
}
