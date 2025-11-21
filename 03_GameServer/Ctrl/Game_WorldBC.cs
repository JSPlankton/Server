using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 在游戏世界中进行广播， 同步
/// </summary>
internal class Game_WorldBC : Singleton<Game_WorldBC>
{


    /// <summary>
    /// 角色进入游戏世界后，进行同步
    /// </summary>
    public void RoleEnterWorldBC(MainRoleInfo currRole)
    {

        //1.获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数据::" + onlineRoleDic.Count);

        //2.循环所有在线玩家， 进行同步
        foreach (var item in onlineRoleDic)
        {
            //3.排除自己，自己不需要同步数据给自己
            if (item.Value.MRInfo.BaseInfo.RoleId == currRole.BaseInfo.RoleId)
            {
                continue;
            }

            //4.判断其他玩家和当前玩家是否在同一地图
            if (item.Value.MRInfo.BaseInfo.MapId != currRole.BaseInfo.MapId)
            {
                continue;
            }
            //5.判断其他玩家和当前玩家 它们的距离是否大于 80
            if (Vector3.Distance(item.Value.MRInfo.BaseInfo.Pos.ToVector3(), currRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            session.SendData(item.Value.UnitySessionId, NetDefine.CMD_SyncRoleEnterWorld, currRole.BaseInfo.ToByteString());
        }
    }


    /// <summary>
    /// 角色进入游戏世界后，同步其他在线玩家的数据给当前玩家
    /// </summary>
    public void OtherOnlineRoleBC(ServerBase serverBase, BasePackage basePackage, MainRoleInfo currRole)
    {

        //1.获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数据::" + onlineRoleDic.Count);

        //2.循环所有在线玩家， 进行同步
        foreach (var item in onlineRoleDic)
        {
            //3.排除自己，自己不需要同步数据给自己
            if (item.Value.MRInfo.BaseInfo.RoleId == currRole.BaseInfo.RoleId)
            {
                continue;
            }

            //4.判断其他玩家和当前玩家是否在同一地图
            if (item.Value.MRInfo.BaseInfo.MapId != currRole.BaseInfo.MapId)
            {
                continue;
            }
            //5.判断其他玩家和当前玩家 它们的距离是否大于 80
            if (Vector3.Distance(item.Value.MRInfo.BaseInfo.Pos.ToVector3(), currRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //开始同步
            serverBase.SendData(basePackage, NetDefine.CMD_SyncOtherOnlineRole, item.Value.MRInfo.BaseInfo.ToByteString());
        }
    }

    /// <summary>
    /// 同步角色位置信息
    /// </summary>
    /// <param name="mRInfo"></param>
    /// <param name="req"></param>
    internal void RoleMoveWorldBC(MainRoleInfo currRole, RoleMoveReq req)
    {
        //1.获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数据::" + onlineRoleDic.Count);

        //2.循环所有在线玩家， 进行同步
        foreach (var item in onlineRoleDic)
        {
            //3.排除自己，自己不需要同步数据给自己
            if (item.Value.MRInfo.BaseInfo.RoleId == currRole.BaseInfo.RoleId)
            {
                continue;
            }

            //4.判断其他玩家和当前玩家是否在同一地图
            if (item.Value.MRInfo.BaseInfo.MapId != currRole.BaseInfo.MapId)
            {
                continue;
            }
            //5.判断其他玩家和当前玩家 它们的距离是否大于 80
            if (Vector3.Distance(item.Value.MRInfo.BaseInfo.Pos.ToVector3(), currRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把移动的玩家的位置信息数据，同步给当前玩家
            OtherRoleMoveRet ret = new OtherRoleMoveRet()
            {
                RoleId = req.RoleId,
                PosX = req.PosX,
                PosY = req.PosY,
                PosZ = req.PosZ,
                RotateY = req.RotateY,
                ServerTime = req.ServerTime,
            };


            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            session.SendData(item.Value.UnitySessionId, NetDefine.CMD_SyncOtherRoleMove, ret.ToByteString());
        }

    }

    /// <summary>
    /// 同步角色状态信息
    /// </summary>
    /// <param name="mRInfo"></param>
    /// <param name="req"></param>
    internal void RoleChangeStateWorldBC(MainRoleInfo mrInfo, RoleChangeStateReq req)
    {

        //1.获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数据::" + onlineRoleDic.Count);

        //2.循环所有在线玩家， 进行同步
        foreach (var item in onlineRoleDic)
        {
            //3.排除自己，自己不需要同步数据给自己
            if (item.Value.MRInfo.BaseInfo.RoleId == mrInfo.BaseInfo.RoleId)
            {
                continue;
            }

            //4.判断其他玩家和当前玩家是否在同一地图
            if (item.Value.MRInfo.BaseInfo.MapId != mrInfo.BaseInfo.MapId)
            {
                continue;
            }
            //5.判断其他玩家和当前玩家 它们的距离是否大于 80
            if (Vector3.Distance(item.Value.MRInfo.BaseInfo.Pos.ToVector3(), mrInfo.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把改变状态的玩家的信息数据，同步给当前玩家
            OtherRoleChangeStateRet ret = new OtherRoleChangeStateRet()
            {
                RoleId = req.RoleId,
                State = req.State
            };


            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            session.SendData(item.Value.UnitySessionId, NetDefine.CMD_SyncOtherRoleChangeState, ret.ToByteString());
        }
    }

    /// <summary>
    /// 同步角色退出游戏
    /// </summary>
    /// <param name="mRInfo"></param>
    internal void RoleExitGameWorldBC(MainRoleInfo mrInfo)
    {

        //1.获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数据::" + onlineRoleDic.Count);

        //2.循环所有在线玩家， 进行同步
        foreach (var item in onlineRoleDic)
        {
            //3.排除自己，自己不需要同步数据给自己
            if (item.Value.MRInfo.BaseInfo.RoleId == mrInfo.BaseInfo.RoleId)
            {
                continue;
            }

            //4.判断其他玩家和当前玩家是否在同一地图
            if (item.Value.MRInfo.BaseInfo.MapId != mrInfo.BaseInfo.MapId)
            {
                continue;
            }
            //5.判断其他玩家和当前玩家 它们的距离是否大于 80
            if (Vector3.Distance(item.Value.MRInfo.BaseInfo.Pos.ToVector3(), mrInfo.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把退出游戏的玩家的信息数据，同步给当前玩家
            OtherRoleExitGameRet ret = new OtherRoleExitGameRet()
            {
                RoleId = mrInfo.BaseInfo.RoleId,
            };


            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            session.SendData(item.Value.UnitySessionId, NetDefine.CMD_SyncOtherRoleExitGame, ret.ToByteString());
        }
    }
}
