using UnityEngine;

namespace HW7
{
    public sealed class GameDirector : MonoBehaviour
    {
        [Min(1)] public float duration = 60;
        public Camera gameCamera;

        private float endTime;
        private int money;
        private GUIStyle labelStyle;
        private GUIStyle amountStyle;
        private GUIStyle centerStyle;
        private GUIStyle finalAmountStyle;
        private GUIStyle hintStyle;

        public float Remaining => Mathf.Max(0, endTime - Time.time);
        public bool IsPlaying => Remaining > 0;

        private void Awake()
        {
            endTime = Time.time + duration;
            FitCamera();
        }

        private void Update()
        {
            FitCamera();
        }

        private void FitCamera()
        {
            gameCamera.orthographicSize = Mathf.Max(5.5f, 8.6f / gameCamera.aspect);
        }

        public void AddMoney(int value)
        {
            if (IsPlaying)
                money += value;
        }

        private void OnGUI()
        {
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label);
                labelStyle.fontSize = 24;
                labelStyle.fontStyle = FontStyle.Bold;
                labelStyle.normal.textColor = new Color32(255, 222, 241, 255);
                labelStyle.wordWrap = false;
                labelStyle.richText = false;
                labelStyle.alignment = TextAnchor.MiddleLeft;
                amountStyle = new GUIStyle(labelStyle);
                amountStyle.fontSize = 30;
                centerStyle = new GUIStyle(labelStyle);
                centerStyle.alignment = TextAnchor.MiddleCenter;
                finalAmountStyle = new GUIStyle(amountStyle);
                finalAmountStyle.alignment = TextAnchor.MiddleCenter;
                hintStyle = new GUIStyle(centerStyle);
                hintStyle.fontSize = 16;
            }

            Matrix4x4 previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale;
            float height = Screen.height / scale;

            string amount = money.ToString("N0");
            GUI.Box(new Rect(16, 16, 272, 90), "");
            GUI.Label(new Rect(30, 22, 244, 30), "Money", labelStyle);
            GUI.Label(new Rect(30, 52, 244, 44), amount, amountStyle);
            GUI.Box(new Rect(width - 214, 16, 198, 58), "");
            GUI.Label(new Rect(width - 200, 27, 172, 32), $"Timer  {Mathf.CeilToInt(Remaining):00}s", labelStyle);
            GUI.Label(new Rect(0, height - 38, width, 25), "A / D or Arrow Keys to move", hintStyle);

            if (!IsPlaying)
            {
                Rect panel = new Rect(width / 2 - 164, height / 2 - 76, 328, 152);
                GUI.Box(panel, "");
                GUI.Label(new Rect(panel.x, panel.y + 12, panel.width, 42), "TIME'S UP!", centerStyle);
                GUI.Label(new Rect(panel.x, panel.y + 57, panel.width, 31), "Final Money", centerStyle);
                GUI.Label(new Rect(panel.x, panel.y + 90, panel.width, 45), amount, finalAmountStyle);
            }

            GUI.matrix = previous;
        }
    }
}
