using System.Reflection;
using UnityEditor;
using UnityEngine;

// 告诉 Unity 这个绘图器是针对 StringInListAttribute 属性的
[CustomPropertyDrawer(typeof(StringInListAttribute))]
public class StringInListDrawer : PropertyDrawer
{
    // 重写 OnGUI 方法来定义 Inspector 中如何绘制这个字段
    public override void OnGUI(Rect rect, SerializedProperty property, GUIContent label)
    {
        StringInListAttribute stringInList = attribute as StringInListAttribute;
        string[] list = stringInList.List;

        // 检查是否使用了新的构造函数
        if (list == null && stringInList.TargetType != null)
        {
            // 使用反射获取静态字段的值
            FieldInfo field = stringInList.TargetType.GetField(
                stringInList.ArrayFieldName,
                BindingFlags.Public | BindingFlags.Static
            );

            if (field != null && field.FieldType == typeof(string[]))
            {
                // 获取静态数组的值 (null 表示静态字段)
                list = (string[])field.GetValue(null);
            }
        }
        // 1. 确保属性类型是字符串 (string)
        if (list != null && property.propertyType == SerializedPropertyType.String)
        {

            // 2. 查找当前值在列表中的索引
            int index = Mathf.Max(0, System.Array.IndexOf(list, property.stringValue));

            // 3. 使用 EditorGUI.Popup 创建下拉菜单
            // EditorGUI.Popup 返回用户选择的索引
            index = EditorGUI.Popup(rect, label.text, index, list);

            // 4. 将用户选择的新值存回属性中
            property.stringValue = list[index];
        }
        else
        {
            // 如果属性不是 string 类型，则回退到默认的绘制方式并显示警告
            EditorGUI.PropertyField(rect, property, label);
            Debug.LogWarning(
                $"{nameof(StringInListAttribute)} 只能用于 string 类型的字段. 字段: {property.name} 属性类型: {property.propertyType}");
        }
    }
}