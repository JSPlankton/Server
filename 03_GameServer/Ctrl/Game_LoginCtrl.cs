using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Game_LoginCtrl : IContainer
{

    /// <summary>
    /// 游戏逻辑服务器作为客户端时， 收到中心服务发来的处理结果的数据
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);

        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                OnCreateRoleResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_StartGameCode:
                OnStartGameResultHandle(session, basePackage);
                break;
        }

    }

    public void OnInit()
    {
    }


    /// <summary>
    /// 游戏逻辑服务器 作为服务端的时候，收到客户端发来的数据
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                OnCreateRoleHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_StartGameCode:
                OnStartGameHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleExitGameCode:
                OnRoleExitGameHandle(serverBase, basePackage);
                break;
        }
    }

    /// <summary>
    /// 角色退出游戏
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    private void OnRoleExitGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleExitGameReq req = RoleExitGameReq.Parser.ParseFrom(basePackage.Data);

        LogMsg.Info("OnRoleExitGameHandle::" + req.ToString());

        OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
        if (onlineRole != null)
        {

            //1.发送当前角色信息到中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleInofCode, onlineRole.MRInfo.ToByteString());
            //2.发送当前角色的技能信息到中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleSkillInfoCode, onlineRole.SkillInfo.ToByteString());
            //3.发送当前角色的背包信息到中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleKnapsackInfoCode, onlineRole.KnapsackInfo.ToByteString());
            //4.发送当前角色穿戴的装备信息到中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleWearEquipInfoCode, onlineRole.WearEquipInfo.ToByteString());

            //把当前要退出游戏的角色数据，同步给其他所有在线玩家，
            Game_WorldBC.Instance.RoleExitGameWorldBC(onlineRole.MRInfo);

            //5.移出当前在线玩家
            Game_Global.Instance.RemoveOnlineRole(req.RoleId);
        }
    }

    /// <summary>
    /// 请求登录服务器
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        LoginGameServerReq req = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);

        //就要把收到的数据发送给中心服务器
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnLoginGameServerHandle::" + req.ToString());

    }

    /// <summary>
    /// 登录游戏服务器返回数据
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void OnLoginGameServerResultHandle(Session session, BasePackage basePackage)
    {
        LoginGameServerRet ret = LoginGameServerRet.Parser.ParseFrom(basePackage.Data);
        //把数据发送到网关服务器端。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 创建角色请求 返回数据
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnCreateRoleResultHandle(Session session, BasePackage basePackage)
    {
        CreateRoleRet ret = CreateRoleRet.Parser.ParseFrom(basePackage.Data);
        //把数据发送到网关服务器端。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 请求开始游戏 返回数据
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnStartGameResultHandle(Session session, BasePackage basePackage)
    {
        StartGameRet ret = StartGameRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnStartGameResultHandle::" + ret.ToString());

        //把数据发送到网关服务器。
        session.SendData(basePackage);
    }

    /// <summary>
    /// 请求创建角色
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void OnCreateRoleHandle(ServerBase serverBase, BasePackage basePackage)
    {
        CreateRoleReq req = CreateRoleReq.Parser.ParseFrom(basePackage.Data);
        //就要把收到的数据发送给中心服务器
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnCreateRoleHandle::" + req.ToString());
    }

    /// <summary>
    /// 请求开始游戏
    /// </summary>
    /// <param name="serverBase"></param>
    /// <param name="basePackage"></param>
    private void OnStartGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        StartGameReq req = StartGameReq.Parser.ParseFrom(basePackage.Data);
        //就要把收到的数据发送给中心服务器
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnStartGameHandle::" + req.ToString());
    }
}
