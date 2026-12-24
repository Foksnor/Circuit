using System;

internal static class Program
{
    private static int failures;

    private static void Check(string name, bool condition)
    {
        if (condition)
        {
            Console.WriteLine("PASS " + name);
            return;
        }
        Console.WriteLine("FAIL " + name);
        failures++;
    }

    private static void CheckNear(string name, float expected, float actual)
    {
        Check(name + " (expected " + expected + ", got " + actual + ")", Math.Abs(expected - actual) < 0.0001f);
    }

    private static int Main()
    {
        // Enemy damaged but alive: red fill shows the remaining health
        CheckNear("enemy at 3/4", 0.75f, HealthBarLogic.CalculateFill(4, 3));
        // Player damaged but alive
        CheckNear("player at 9/12", 0.75f, HealthBarLogic.CalculateFill(12, 9));
        // Lethal hit: empty fill
        CheckNear("lethal hit", 0f, HealthBarLogic.CalculateFill(12, 0));
        CheckNear("health below zero clamps to empty", 0f, HealthBarLogic.CalculateFill(12, -3));
        // Edge cases
        CheckNear("full health", 1f, HealthBarLogic.CalculateFill(4, 4));
        CheckNear("heal above max clamps to full", 1f, HealthBarLogic.CalculateFill(4, 9));
        CheckNear("zero max health is empty", 0f, HealthBarLogic.CalculateFill(0, 0));
        CheckNear("negative max health is empty", 0f, HealthBarLogic.CalculateFill(-1, 1));

        // Visibility rules
        Check("hidden enemy is hidden at full health", !HealthBarLogic.ShouldShowHealthBar(false, false, 0));
        Check("enemy shows after damage", HealthBarLogic.ShouldShowHealthBar(false, false, 1));
        Check("hidden enemy stays hidden when healed", !HealthBarLogic.ShouldShowHealthBar(false, false, -2));
        Check("damaged enemy stays visible when healed", HealthBarLogic.ShouldShowHealthBar(true, false, -2));
        Check("player is visible at spawn", HealthBarLogic.ShouldShowHealthBar(false, true, 0));
        Check("lethal damage still shows the bar", HealthBarLogic.ShouldShowHealthBar(false, false, 4));

        Console.WriteLine(failures == 0 ? "All health bar tests passed." : failures + " health bar test(s) failed.");
        return failures == 0 ? 0 : 1;
    }
}
