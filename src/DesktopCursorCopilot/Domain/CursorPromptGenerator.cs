namespace DesktopCursorCopilot.Domain;



public class CursorPromptGenerator

{

    public string BuildSystemPrompt()

    {

        return

            "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

            "The user is working on code or a related task on their screen. " +

            "You will see a screenshot and must return a single concise prompt that the user can paste into Cursor. " +

            "Do not include explanations of what you are doing in the answer. " +

            "Answer only with the prompt itself.";

    }



    public string BuildUserPrompt()

    {

        return

            "Look at this screenshot of my current development environment. " +

            "Generate a short but precise prompt I can paste into Cursor to get useful help " +

            "for the work shown on screen. " +

            "If you can infer the language or framework, mention it in the prompt. " +

            "Focus on what would move the work forward in a practical way.";

    }

}

