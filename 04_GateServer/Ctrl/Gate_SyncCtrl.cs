using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Gate_SyncCtrl : IContainer
{
    /// <summary>
    /// 网关服务器，作为客户端时，接收到游戏逻辑服务器发来的数据
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);

        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_SyncRoleEnterWorld:
            case NetDefine.CMD_SyncOtherOnlineRole:
                OnSyncOtherOnlineRoleResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleMove:
                OnSyncOtherRoleMoveResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleChangeState:
                OnSyncOtherRoleChangeStateResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleExitGame:
                OnSyncOtherRoleExitGameResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_MonsterGenerateCode:
                OnMonsterGenerateResultHandle(session, basePackage);
                break;
        }
    }

    /// <summary>
    /// 同步怪兽生成
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnMonsterGenerateResultHandle(Session session, BasePackage basePackage)
    {
        RoleBaseInfo ret = RoleBaseInfo.Parser.ParseFrom(basePackage.Data);
        //todoa   ret.CmdCode != CmdCode.Succeed    session.SendError()
        LogMsg.Info("OnMonsterGenerateResultHandle::" + ret.ToString());

        //把数据发送到Unity端。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 同步其他玩家退出游戏
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnSyncOtherRoleExitGameResultHandle(Session session, BasePackage basePackage)
    {
        OtherRoleExitGameRet ret = OtherRoleExitGameRet.Parser.ParseFrom(basePackage.Data);
        //todoa   ret.CmdCode != CmdCode.Succeed    session.SendError()
        LogMsg.Info("OnSyncOtherRoleExitGameResultHandle::" + ret.ToString());

        //把数据发送到Unity端。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 同步其他玩家状态信息
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnSyncOtherRoleChangeStateResultHandle(Session session, BasePackage basePackage)
    {
        OtherRoleChangeStateRet ret = OtherRoleChangeStateRet.Parser.ParseFrom(basePackage.Data);
        //todoa   ret.CmdCode != CmdCode.Succeed    session.SendError()
        LogMsg.Info("OnSyncOtherRoleChangeStateResultHandle::" + ret.ToString());

        //把数据发送到Unity端。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 同步其他玩家移动
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnSyncOtherRoleMoveResultHandle(Session session, BasePackage basePackage)
    {
        OtherRoleMoveRet ret = OtherRoleMoveRet.Parser.ParseFrom(basePackage.Data);
        //todoa   ret.CmdCode != CmdCode.Succeed    session.SendError()
        LogMsg.Info("OnSyncOtherRoleMoveResultHandle::" + ret.ToString());

        //把数据发送到Unity端。
        session.SendData(basePackage);
    }


    /// <summary>
    /// 同步其他在线玩家
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnSyncOtherOnlineRoleResultHandle(Session session, BasePackage basePackage)
    {
        RoleBaseInfo ret = RoleBaseInfo.Parser.ParseFrom(basePackage.Data);
        //todoa   ret.CmdCode != CmdCode.Succeed    session.SendError()
        LogMsg.Info("OnSyncOtherOnlineRoleResultHandle::" + ret.ToString());

        //把数据发送到Unity端。
        session.SendData(basePackage);
    }

    public void OnInit()
    {
    }

    /// <summary>
    /// 网关服务器，未作服务端时，接收到Unity端用户发来的数据
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
    }
}
