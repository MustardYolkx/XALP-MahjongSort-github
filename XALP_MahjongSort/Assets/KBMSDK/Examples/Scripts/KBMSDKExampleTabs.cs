using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 示例界面 Tab 切换：点击顶部 Tab 显示对应模块的按钮面板，避免多模块堆叠重叠。
/// </summary>
public class KBMSDKExampleTabs : MonoBehaviour
{
    public Button[] tabButtons;
    public GameObject[] panels;
    public Color tabNormalColor = new Color(0.4f, 0.4f, 0.45f, 1f);
    public Color tabSelectedColor = new Color(0.2f, 0.5f, 0.9f, 1f);

    private void Awake()
    {
        if (tabButtons == null || panels == null || tabButtons.Length != panels.Length)
            return;
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => ShowPanel(index));
        }
        ShowPanel(0);
    }

    public void ShowPanel(int index)
    {
        if (panels == null || index < 0 || index >= panels.Length) return;
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
                panels[i].SetActive(i == index);
        }
        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] != null && tabButtons[i].targetGraphic is Image img)
                img.color = (i == index) ? tabSelectedColor : tabNormalColor;
        }
    }
}
