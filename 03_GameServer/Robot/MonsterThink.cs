using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

internal class MonsterThink
{
    //当前怪兽的基础信息
    RoleBaseInfo _baseInfo;
    //当前怪兽的默认位置信息
    private string _bornPos;
    //当前怪兽视野范围内的角色信息
    private Dictionary<int, OnlineRole> _fovRoleInfo;

    public MonsterThink(RoleBaseInfo baseInfo)
    {
        _baseInfo = baseInfo;
        _bornPos = baseInfo.Pos;
        _fovRoleInfo = new Dictionary<int, OnlineRole>();
    }


    /// <summary>
    /// 执行AI逻辑
    /// </summary>
    public void DoAI()
    {

        //获取到所有的在线玩家数据
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        //循环所有的在线玩家， 和当前怪兽进行AI逻辑
        foreach (var onlineRole in onlineRoleDic.Values)
        {
            RoleBaseInfo currRole = onlineRole.MRInfo.BaseInfo;

            //判断当前怪兽 和循环到的这个玩家的距离小于80  ，在当前循环到的角色的游戏世界中，把当前怪兽给生成出来
            if (!_fovRoleInfo.ContainsKey(currRole.RoleId) &&
                Vector3.Distance(currRole.Pos.ToVector3(), _baseInfo.Pos.ToVector3()) < 80)
            {
                _fovRoleInfo[currRole.RoleId] = onlineRole;
                //生成当前怪兽
                GenearteMonster(onlineRole);
            }

        }

    }

    /// <summary>
    /// 生成怪兽到 循环到的角色的游戏世界中
    /// </summary>
    /// <param name="onlineRole"></param>
    private void GenearteMonster(OnlineRole onlineRole)
    {
        //开始同步
        Session session = SessionMgr.Instance.GetSession(onlineRole.GateSessionId);
        session.SendData(onlineRole.UnitySessionId, NetDefine.CMD_MonsterGenerateCode, _baseInfo.ToByteString());
    }
}
