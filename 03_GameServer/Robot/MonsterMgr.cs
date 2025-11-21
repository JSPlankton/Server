using cfg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class MonsterMgr
{

    //怪兽ai字典
    private Dictionary<int, MonsterThink> _monsterThinkDic;

    public void Init()
    {
        _monsterThinkDic = new Dictionary<int, MonsterThink>();
        //创建所有的怪兽
        CreateMonster();
    }

    private void CreateMonster()
    {

        //获取所有的怪兽数据
        Dictionary<int, MonsterInfo> monsterInfoDic = LubanMgr.Instance.GetMonsterInfo();

        int id = 1;
        //循环所有的怪兽，进行创建
        foreach (var monsterInfo in monsterInfoDic.Values)
        {
            //当前怪兽 是否激活
            if (monsterInfo.Active)
            {
                for (int i = 0; i < monsterInfo.Count; i++)
                {
                    //创建怪兽的基础信息
                    RoleBaseInfo baseInfo = new RoleBaseInfo()
                    {
                        RoleId = id++,
                        AccountId = monsterInfo.Id,
                        Nickname = monsterInfo.Name,
                        Level = monsterInfo.Level,
                        MaxHp = monsterInfo.HP,
                        CurrHp = monsterInfo.HP,
                        MaxMp = monsterInfo.MP,
                        CurrMp = monsterInfo.MP,
                        Akt = monsterInfo.Atk,
                        Def = monsterInfo.Def,
                        Crit = monsterInfo.Crit,
                        Dodge = monsterInfo.Dodge,
                        Hit = monsterInfo.Hit,
                        Penet = monsterInfo.Penet,
                        Pos = monsterInfo.BornPos,
                    };
                    MonsterThink monsterThink = new MonsterThink(baseInfo);
                    _monsterThinkDic[baseInfo.RoleId] = monsterThink;
                }
            }
        }

    }

    public void Update()
    {
        if (_monsterThinkDic.Count <= 0) { return; }

        foreach (var monsterThink in _monsterThinkDic.Values)
        {
            monsterThink.DoAI();
        }

    }

}
