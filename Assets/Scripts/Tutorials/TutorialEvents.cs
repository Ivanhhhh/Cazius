using System;

public static class TutorialEvents
{
    public static event Action<TutorialData> OnTutorialRequested;
    public static event Action<string> OnTutorialCompleted;

    public static void RequestTutorial(TutorialData data)
    {
        OnTutorialRequested?.Invoke(data);
    }

    public static void CompleteTutorial(string tutorialId)
    {
        OnTutorialCompleted?.Invoke(tutorialId);
    }
}