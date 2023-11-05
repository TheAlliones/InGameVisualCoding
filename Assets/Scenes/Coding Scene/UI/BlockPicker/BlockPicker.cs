using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BlockPicker : MonoBehaviour
{
    private UIDocument m_document;
    private VisualElement m_root;
    private VisualElement m_blockPicker;
    private Button m_blockPickerButton;
    private VisualElement m_leftcategoryPanel;
    private VisualElement m_leftsubCategoryPanel;
    private ScrollView m_leftblockList;
    private VisualElement m_rightcategoryPanel;
    private VisualElement m_rightsubCategoryPanel;
    private ScrollView m_rightblockList;
    private bool open = true;
    public Code m_code;
    public VisualTreeAsset m_categoryButton;
    public CategoryStruct[] m_categories;
    public Dictionary<string,bool> m_flagsDic;
    private bool leftLoaded = false;
    private bool rightLoaded = false;

    void Start()
    {
        m_flagsDic = new Dictionary<string, bool>();
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_leftcategoryPanel = m_root.Q("LeftCategory");
        m_leftsubCategoryPanel = m_root.Q("LeftSubCategory");
        m_leftblockList = m_root.Q<ScrollView>("LeftBlockList");
        m_rightcategoryPanel = m_root.Q("RightCategory");
        m_rightsubCategoryPanel = m_root.Q("RightSubCategory");
        m_rightblockList = m_root.Q<ScrollView>("RightBlockList");
        m_leftcategoryPanel.Clear();
        m_leftsubCategoryPanel.Clear();
        m_rightcategoryPanel.Clear();
        m_rightsubCategoryPanel.Clear();
        m_blockPicker = m_root.Q("BlockPicker");
        m_blockPickerButton = m_root.Q<Button>("BlockPickerCloseButton");
        m_blockPickerButton.RegisterCallback<ClickEvent>(evt => OpenClose());
    }

    public void Init()
    {
        for (int i = 0; i < m_categories.Length; i++)
        {
            addCategory(i);
        }
    }
    private void OpenClose()
    {
        open = !open;
        if (open)
        {
            m_blockPicker.style.display = DisplayStyle.Flex;
        }
        else
        {
            m_blockPicker.style.display = DisplayStyle.None;
        }
    }
    public void loadSubCategory(int index)
    {
        if (m_categories[index].m_left)
        {
            m_leftsubCategoryPanel.Clear();
        }
        else
        {
            m_rightsubCategoryPanel.Clear();
        }

        for (int i = 0; i < m_categories[index].m_subCategories.Length; i++)
        {
            addSubCategory(index,i);
        }
        loadSubCategoryBlocks(index, 0);
    }
    private void loadSubCategoryBlocks(int index, int subIndex)
    {
        if (m_categories[index].m_left)
        {
            m_leftblockList.Clear();
        }
        else
        {
            m_rightblockList.Clear();
        }
        for (int i = 0; i < m_categories[index].m_subCategories[subIndex].m_codeBlocks.Length; i++)
        {
            addSubCategoryBlocks(index, subIndex, i);
        }
    }
    public void addCategory(int index)
    {
        if (m_categories[index].m_flag != "")
        {
            if (!m_flagsDic.TryGetValue(m_categories[index].m_flag, out bool x))
            {
                return;
            }
        }
        VisualElement pButton = m_categoryButton.Instantiate();
        Button pB = pButton.Q<Button>("CategroyButton");
        pB.style.backgroundColor = m_categories[index].m_color;
        pB.text = m_categories[index].m_name;
        pB.style.color = m_categories[index].m_textColor;
        pB.RegisterCallback<ClickEvent>(evt => loadSubCategory(index));
        if(m_categories[index].m_left)
        {
            m_leftcategoryPanel.Add(pButton);
            if (!leftLoaded)
            {
                leftLoaded = true;
                loadSubCategory(index);
            }
        }
        else
        {
            m_rightcategoryPanel.Add(pButton);
            if (!rightLoaded)
            {
                rightLoaded = true;
                loadSubCategory(index);
            }
        }

    }
    private void addSubCategory(int index,int indexSub)
    {
        if (m_categories[index].m_subCategories[indexSub].m_flag != "")
        {
            if (!m_flagsDic.TryGetValue(m_categories[index].m_subCategories[indexSub].m_flag, out bool x))
            {
                return;
            }
        }
        VisualElement pButton = m_categoryButton.Instantiate();
        Button pB = pButton.Q<Button>("CategroyButton");
        pB.text = m_categories[index].m_subCategories[indexSub].m_name;
        pB.style.backgroundColor = m_categories[index].m_color;
        pB.style.color = m_categories[index].m_textColor;
        pB.RegisterCallback<ClickEvent>(evt => loadSubCategoryBlocks(index, indexSub));
        if (m_categories[index].m_left)
        {
            m_leftsubCategoryPanel.Add(pButton);
        }
        else
        {
            m_rightsubCategoryPanel.Add(pButton);
        }
    }
    private void addSubCategoryBlocks(int index, int indexSub, int blockIndex)
    {
        if(m_categories[index].m_subCategories[indexSub].m_codeBlocks[blockIndex].m_flag != "")
        {
            if (!m_flagsDic.TryGetValue(m_categories[index].m_subCategories[indexSub].m_codeBlocks[blockIndex].m_flag, out bool x))
            {
                return;
            }
        }
        Image pBlock = new Image();
        Texture2D img = m_categories[index].m_subCategories[indexSub].m_codeBlocks[blockIndex].m_image;
        float rel = ((float)img.height) / ((float)img.width);
        pBlock.style.width = 130;
        pBlock.style.height = 130*rel;
        pBlock.image = img;
        pBlock.scaleMode = ScaleMode.StretchToFill;
        pBlock.RegisterCallback<MouseDownEvent>(evt => m_code.addBlockMid(m_categories[index].m_subCategories[indexSub].m_codeBlocks[blockIndex].m_name));
        if (m_categories[index].m_left)
        {
            m_leftblockList.Add(pBlock);
        }
        else
        {
            m_rightblockList.Add(pBlock);
        }
    }
}