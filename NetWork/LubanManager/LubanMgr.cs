using cfg;
using System;
using System.Collections.Generic;
using System.IO;


/// <summary>
/// 数据表管理类
/// </summary>
public class LubanMgr : Singleton<LubanMgr>
{

    private Dictionary<int, SkillInfo> _skillInfoDic;
    private Dictionary<int, NpcInfo> _npcInfoDic;
    private Dictionary<int, ItemInfo> _itemInfoDic;
    private Dictionary<int, JobInfo> _jobInfoDic;
    private Dictionary<int, MonsterInfo> _monsterInfoDic;

    public void Init()
    {

        Tables tables = new Tables((string file) => new Luban.ByteBuf(File.ReadAllBytes($"F:/Unity/MMO/Server/GM_Servers/NetWork/LubanManager/Tb/{file}.bytes")));

        _skillInfoDic = tables.TbSkillInfo.DataMap;
        _npcInfoDic = tables.TbNpcInfo.DataMap;
        _itemInfoDic = tables.TbItemInfo.DataMap;
        _jobInfoDic = tables.TbJobInfo.DataMap;
        _monsterInfoDic = tables.TbMonsterInfo.DataMap;
    }


    #region 技能相关的方法

    /// <summary>
    /// 获取技能数据
    /// </summary>
    /// <returns></returns>
    public Dictionary<int, SkillInfo> GetSkillInfos()
    {
        return _skillInfoDic;
    }

    /// <summary>
    /// 根据技能Id 返回相关的技能数据
    /// </summary>
    /// <param name="skillId"></param>
    /// <returns></returns>
    public SkillInfo GetSkillInfoById(int skillId)
    {

        if (_skillInfoDic.ContainsKey(skillId))
        {
            return _skillInfoDic[skillId];
        }
        return null;
    }

    /// <summary>
    /// 通过职业ID，获取这个职业的技能信息
    /// </summary>
    /// <param name="jobId"></param>
    /// <returns></returns>
    public Dictionary<int, SkillInfo> GetSkillInfoByJob(int jobId)
    {
        Dictionary<int, SkillInfo> jobSkillInfos = new Dictionary<int, SkillInfo>();
        foreach (var item in _skillInfoDic)
        {

            if (item.Value.JobId == jobId)
            {
                jobSkillInfos.Add(item.Key, item.Value);
            }

        }
        return jobSkillInfos;
    }


    #endregion

    #region 获取NPC信息相关的方法

    public Dictionary<int, NpcInfo> GetNpcInfo()
    {
        return _npcInfoDic;
    }

    public NpcInfo GetNpcInfoById(int npcId)
    {
        if (_npcInfoDic.ContainsKey(npcId))
        {
            return _npcInfoDic[npcId];
        }
        return null;
    }


    #endregion

    #region 获取物品信息相关的方法

    public Dictionary<int, ItemInfo> GetItemInfo()
    {
        return _itemInfoDic;
    }


    public ItemInfo GetItemInfoById(int itemId)
    {
        if (_itemInfoDic.ContainsKey(itemId))
        {
            return _itemInfoDic[itemId];
        }
        return null;
    }

    #endregion

    #region 获取职业信息相关的方法

    public Dictionary<int, JobInfo> GetJobInfo()
    {
        return _jobInfoDic;
    }

    public JobInfo GetJobInfoById(int jobId)
    {
        if (_jobInfoDic.ContainsKey(jobId))
        {
            return (_jobInfoDic[jobId]);
        }
        return null;
    }

    #endregion


    #region 获取怪兽相关信息的方法

    public Dictionary<int, MonsterInfo> GetMonsterInfo()
    {
        return _monsterInfoDic;
    }

    public MonsterInfo GetMonsterInfoById(int monsterId)
    {
        if (_monsterInfoDic.ContainsKey(monsterId))
        {
            return _monsterInfoDic[monsterId];
        }
        return null;
    }

    #endregion

}
