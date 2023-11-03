using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[System.Serializable]
public class SaveProgramm
{
    public string[] m_blockNames;
    public float[] m_blockX;
    public float[] m_blockY;
    public string[] m_blockAddStrings;
    public int[] m_blockAddStringsIndex;
    public int[] m_blockAddStringsAmount;
    public double[] m_blockAddNumbers;
    public int[] m_blockAddNumbersIndex;
    public int[] m_blockAddNumbersAmount;
    public bool[] m_blockAddBooleans;
    public int[] m_blockAddBooleansIndex;
    public int[] m_blockAddBooleansAmount;
    public int[] m_blockInputConnectionIndex;
    public int[] m_blockInputConnectionIndexIndex;
    public int[] m_blockInputConnectionAmount;
    public int[] m_blockFollowingIndex;
    public int[] m_blockFollowingAmount;
    public string[] m_blockFunctionName;

    public int[] m_connectorType;
    public int[] m_connectorStartIndex;
    public int[] m_connectorStartConectorIndex;
    public int[] m_connectorEndIndex;
    public int[] m_connectorEndConectorIndex;


    public SaveProgramm(int blockAmount, int connectorAmount)
    {
        m_blockNames = new string[blockAmount];
        m_blockX = new float[blockAmount];
        m_blockY = new float[blockAmount];
        m_blockAddStringsIndex = new int[blockAmount];
        m_blockAddNumbersIndex = new int[blockAmount];
        m_blockAddBooleansIndex = new int[blockAmount];
        m_blockAddStringsAmount = new int[blockAmount];
        m_blockAddNumbersAmount = new int[blockAmount];
        m_blockAddBooleansAmount = new int[blockAmount];
        m_blockInputConnectionAmount = new int[blockAmount];
        m_blockFollowingAmount = new int[blockAmount];
        m_blockFunctionName = new string[blockAmount];

        m_connectorType = new int[connectorAmount];
        m_connectorStartIndex = new int[connectorAmount];
        m_connectorStartConectorIndex = new int[connectorAmount];
        m_connectorEndIndex = new int[connectorAmount];
        m_connectorEndConectorIndex = new int[connectorAmount];
    }
}
