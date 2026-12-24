/// <summary>
/// Pure health bar rules, kept free of UnityEngine so they can be tested headlessly.
/// </summary>
public static class HealthBarLogic
{
    /// <summary> Returns the red fill amount (0 to 1) for the given health values. </summary>
    public static float CalculateFill(int maxHealth, int curHealth)
    {
        if (maxHealth <= 0)
            return 0f;

        float fill = (float)curHealth / (float)maxHealth;
        if (fill < 0f)
            return 0f;
        if (fill > 1f)
            return 1f;
        return fill;
    }

    /// <summary>
    /// Returns true when the health bar of an actor must be visible.
    /// Once visible it stays visible, even when the actor is healed.
    /// </summary>
    public static bool ShouldShowHealthBar(bool isVisible, bool isShowingHealthbarAtSpawn, int damageReceived)
    {
        if (isVisible)
            return true;
        if (isShowingHealthbarAtSpawn)
            return true;
        return damageReceived > 0;
    }
}
