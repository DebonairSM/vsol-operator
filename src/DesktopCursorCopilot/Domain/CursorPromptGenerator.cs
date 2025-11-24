namespace DesktopCursorCopilot.Domain;



public class CursorPromptGenerator

{

    public string BuildSystemPrompt(PromptStyle style = PromptStyle.General)

    {

        return style switch

        {

            PromptStyle.ExplainCode =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to understand code shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to explain the code. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            PromptStyle.WriteTests =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to generate tests for code shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to write tests. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            PromptStyle.Refactor =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to refactor and modernize code shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to refactor the code. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            PromptStyle.ExplainError =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to understand and debug errors shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to explain the error or help debug the issue. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            PromptStyle.CodeReview =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to review code quality shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to review the code for quality, best practices, and potential issues. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            PromptStyle.OptimizePerformance =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user wants to optimize performance of code shown on their screen. " +

                "You will see a screenshot and must return a single concise prompt that asks Cursor to optimize the code for better performance. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself.",

            _ =>

                "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +

                "The user is working on code or a related task on their screen. " +

                "You will see a screenshot and must return a single concise prompt that the user can paste into Cursor. " +

                "Do not include explanations of what you are doing in the answer. " +

                "Answer only with the prompt itself."

        };

    }



    public string BuildUserPrompt(PromptStyle style = PromptStyle.General)

    {

        return style switch

        {

            PromptStyle.ExplainCode =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to explain the code shown on screen. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on understanding what the code does and how it works.",

            PromptStyle.WriteTests =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to write comprehensive tests for the code shown on screen. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on creating good test coverage.",

            PromptStyle.Refactor =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to refactor and modernize the code shown on screen. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on improving code quality, readability, and following best practices.",

            PromptStyle.ExplainError =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to explain the error or help debug the issue shown on screen. " +

                "If you can infer the language, framework, or error type, mention it in the prompt. " +

                "Focus on understanding the error and how to fix it.",

            PromptStyle.CodeReview =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to review the code shown on screen for quality, best practices, and potential issues. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on code quality, maintainability, and identifying potential problems.",

            PromptStyle.OptimizePerformance =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to optimize the code shown on screen for better performance. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on performance improvements, efficiency, and optimization opportunities.",

            _ =>

                "Look at this screenshot of my current development environment. " +

                "Generate a short but precise prompt I can paste into Cursor to get useful help " +

                "for the work shown on screen. " +

                "If you can infer the language or framework, mention it in the prompt. " +

                "Focus on what would move the work forward in a practical way."

        };

    }

}

