using UnityEngine;

// PropertyAttribute 是所有自定义 Inspector 属性的基类
public class StringInListAttribute : PropertyAttribute
{
    public string[] List { get; private set; }
    // 新增：用于存储类和字段名，以便稍后查找
    public System.Type TargetType { get; private set; }
    public string ArrayFieldName { get; private set; }

    // 构造函数 1: 传入常量 (你目前使用的方式)
    public StringInListAttribute(params string[] list)
    {
        List = list;
    }

    // 构造函数 2: 传入类 Type 和静态字段名 (新的方式)
    public StringInListAttribute(System.Type type, string arrayFieldName)
    {
        TargetType = type;
        ArrayFieldName = arrayFieldName;
    }
}