namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public class PlayerProgressService
    {
        public int CurrentLevel { get; private set; } = 1;
        
        public void CompleteLevel(int completedLevel)
        {
            var nextLevel = completedLevel + 1;
            
            if (nextLevel > completedLevel)
                CurrentLevel = nextLevel;
        }
    }
}