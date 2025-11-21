using NetWork.Socket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _03_GameServer
{
    internal class GameApp
    {
        static void Main(string[] args)
        {
            //游戏逻辑服务器作为客户端  去连接中心服务器
            NetClient client = new NetClient(NetDefine.IPHost, NetDefine.CenterServerPort, ClientType.GameServer);
            client.StartConnect();

            //游戏逻辑服务器  开启服务端
            NetServer server = new NetServer(client);
            server.StartServer(NetDefine.IPHost, NetDefine.GameServerPort);

            Game_Global.Instance.Init();
            LubanMgr.Instance.Init();
            MonsterMgr monsterMgr = new MonsterMgr();
            monsterMgr.Init();

            Game_LoginCtrl loginCtrl = new Game_LoginCtrl();
            Game_RoleCtrl roleCtrl = new Game_RoleCtrl();
            //注册指令集
            server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_RoleExitGameCode, loginCtrl);

            client.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);


            server.RegistCommand(NetDefine.CMD_EnterWroldCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleBuyItemCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackSlotMoveCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackItemSplitCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackClearUpCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RolePutOnEquipCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleUnloadEquipCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleMoveCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleChangeStateCode, roleCtrl);

            client.RegistCommand(NetDefine.CMD_RoleSkillInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleWearEquipInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_EnterWroldCode, roleCtrl);

            while (true)
            {
                monsterMgr.Update();
                Thread.Sleep(1);
            }
        }
    }
}
