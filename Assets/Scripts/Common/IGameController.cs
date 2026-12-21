namespace Azulon.Collection
{
    public interface IGameController
    {
        void Initialize();
        void Tick(float deltaTime);
        void Dispose();
    }
}
