using TMPro;
using UnityEngine;

// Project enemy markers after Cinemachine has finished positioning the main camera.
[DefaultExecutionOrder(1000)]
public sealed class GameplayHints : MonoBehaviour
{
    private GameManager game;
    private Camera view;
    private TransitionZone[] zones;
    private RespawnPad[] pads;
    private RectTransform prompt;
    private TextMeshProUGUI actionLabel;
    private SpiderChase[] spiders;
    private RectTransform[] alerts;

    public static void Create(GameManager game)
    {
        var viewport = ReachUI.Overlay("Gameplay hints", 20);
        var hints = viewport.gameObject.AddComponent<GameplayHints>();
        hints.game = game;
        hints.view = Camera.main;
        hints.zones = FindObjectsByType<TransitionZone>(FindObjectsInactive.Include);
        hints.pads = FindObjectsByType<RespawnPad>(FindObjectsInactive.Include);
        hints.spiders = game.gameObject.scene.name == "LevelTwo"
            ? FindObjectsByType<SpiderChase>(FindObjectsInactive.Include)
            : System.Array.Empty<SpiderChase>();

        hints.alerts = new RectTransform[hints.spiders.Length];
        for (int i = 0; i < hints.alerts.Length; i++)
            hints.alerts[i] = CreateAlert(viewport);

        hints.prompt = ReachUI.Panel(viewport, "Perspective prompt",
            new Vector2(0, -448), new Vector2(358, 96));
        ReachUI.Key(hints.prompt, "R", new Vector2(-116, 0));
        hints.actionLabel = ReachUI.Label(hints.prompt, "Action", "Enter cave",
            new Vector2(38, 0), new Vector2(238, 64), 37, ReachUI.Cream);
        hints.prompt.gameObject.SetActive(false);
    }

    private static RectTransform CreateAlert(Transform parent)
    {
        var badge = ReachUI.Rect(parent, "Spider alert", Vector2.zero, new Vector2(54, 54));
        ReachUI.Diamond(badge, Vector2.zero, 38, ReachUI.Ink);
        ReachUI.Diamond(badge, Vector2.zero, 34, ReachUI.Gold);
        ReachUI.Diamond(badge, Vector2.zero, 29, new Color32(157, 43, 23, 255));
        ReachUI.Box(badge, "Warning", new Vector2(0, 5), new Vector2(6, 15), ReachUI.Cream);
        ReachUI.Box(badge, "Dot", new Vector2(0, -8), new Vector2(6, 6), ReachUI.Cream);
        badge.gameObject.SetActive(false);
        return badge;
    }

    private void LateUpdate()
    {
        bool side = game.isSideView();
        var camera = side ? game.sideViewCamera : game.topDownCamera;
        bool playing = Time.timeScale > 0 && camera.isActiveAndEnabled;
        bool showPrompt = false;
        if (playing)
        {
            foreach (var zone in zones)
            {
                if (zone != null && zone.isActiveAndEnabled && zone.PlayerIsInside)
                {
                    showPrompt = true;
                    break;
                }
            }
        }

        if (showPrompt)
            actionLabel.text = side ? "Enter cave" : "Leave cave";
        else if (playing && side)
        {
            foreach (var pad in pads)
            {
                if (pad == null || !pad.isActiveAndEnabled || !pad.PlayerIsOnPad) continue;
                actionLabel.text = "Go back";
                showPrompt = true;
                break;
            }
        }
        prompt.gameObject.SetActive(showPrompt);

        for (int i = 0; i < spiders.Length; i++)
        {
            var spider = spiders[i];
            var alert = alerts[i];
            bool visible = playing && !side && spider != null &&
                           spider.isActiveAndEnabled && spider.IsChasing;
            if (visible)
            {
                var point = view.WorldToViewportPoint(spider.transform.position);
                visible = point.z > 0 && point.x >= 0 && point.x <= 1 && point.y >= 0 && point.y <= 1;
                float x = (point.x - 0.5f) * 1920;
                float y = (point.y - 0.5f) * 1080;
                // Keep the badge inside the viewport without covering the spider near the top.
                alert.anchoredPosition = new Vector2(Mathf.Clamp(x, -930, 930), y + (y > 444 ? -66 : 66));
            }
            alert.gameObject.SetActive(visible);
        }
    }
}
