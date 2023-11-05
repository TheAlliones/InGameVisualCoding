using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct CategoryStruct
{
    public string m_name;
    public Color m_color;
    public Color m_textColor;
    public SubCategoryStruct[] m_subCategories;
    public string m_flag;
    public bool m_left;
}