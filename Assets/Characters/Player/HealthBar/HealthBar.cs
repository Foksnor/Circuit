using Doozy.Runtime.Reactor;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Progressor progressor;
    [SerializeField] private CanvasGroup canvasGroup;
    // True for player and stronger enemies
    [SerializeField] private bool isShowingHealthbarAtSpawn = false;
    private float curHealthFill = 1f;
    private bool isVisible = false;
    private bool hasReceivedHealthUpdate = false;

    private void Start()
    {
        // A saved game can call UpdateHealthBar before Start. Keep that value in that case.
        if (hasReceivedHealthUpdate)
            return;

        curHealthFill = 1f;
        progressor.SetValueAt(curHealthFill);
        SetVisible(isShowingHealthbarAtSpawn);
    }

    public void UpdateHealthBar(int maxHealth, int curHealth, int damageReceived)
    {
        hasReceivedHealthUpdate = true;

        // Update healthbar to display health values (from 0 to 1)
        curHealthFill = HealthBarLogic.CalculateFill(maxHealth, curHealth);
        progressor.SetValueAt(curHealthFill);

        // Set the visibility AFTER updating the progressor. The Doozy UIAnimator on the
        // health bar resets the CanvasGroup alpha to the value it had when it started
        // playing, so setting alpha before SetValueAt gets overwritten and the bar
        // disappears after a hit.
        SetVisible(HealthBarLogic.ShouldShowHealthBar(isVisible, isShowingHealthbarAtSpawn, damageReceived));
    }

    private void SetVisible(bool visible)
    {
        isVisible = visible;
        if (canvasGroup != null)
            canvasGroup.alpha = visible ? 1f : 0f;
    }
}
