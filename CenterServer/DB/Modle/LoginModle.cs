using cfg;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 处理登录模块相关的数据库业务
/// </summary>
public class LoginModle
{
    SqlSugarClient _db;
    public LoginModle(SqlSugarClient db)
    {
        _db = db;
    }

    /// <summary>
    /// 创建角色请求处理
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    internal CreateRoleRet CreateRole(CreateRoleReq req)
    {
        CreateRoleRet ret = new CreateRoleRet();

        RoleTable roleTable = _db.Queryable<RoleTable>().Where(v => v.ServerId == req.GameServerId && v.Nickname == req.Nickname).First();
        if (roleTable != null)
        {
            //昵称已经存在
            ret.CmdCode = CmdCode.NicknameExist;
        }
        else
        {
            //获取当前要创建的职业信息
            JobInfo jobInfo = LubanMgr.Instance.GetJobInfoById(req.JobId);
            if (jobInfo != null)
            {
                //创建角色
                RoleTable role = new RoleTable()
                {
                    AccountID = req.AccountId,
                    Money = 10000, //默认是0
                    Nickname = req.Nickname,
                    JobID = req.JobId,
                    Level = 1,//默认1
                    Exp = 0,
                    SkillUpPoint = 6,//用于测试
                    MaxHP = jobInfo.HP,
                    CurrHP = jobInfo.HP,
                    MaxMP = jobInfo.MP,
                    CurrMP = jobInfo.MP,
                    Atk = jobInfo.Atk,
                    Def = jobInfo.Def,
                    Crit = jobInfo.Crit,
                    Dodeg = jobInfo.Dodge,
                    Hit = jobInfo.Hit,
                    Penet = jobInfo.Penet,
                    Pos = jobInfo.BornPos,//角色默认位置
                    CameraOffset = jobInfo.CameraOffset,
                    MapId = 1,
                    ServerId = req.GameServerId,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                };

                ///插入角色数据，返回插入时的ID作为角色ID
                int id = _db.Insertable(role).ExecuteReturnIdentity();
                if (id > 0)
                {
                    //为角色创建技能信息
                    CreateRoleSkillInfo(id, role.JobID);

                    //为角色创建背包信息
                    CreateRoleKnapsackInfo(id);

                    //为角色创建穿戴的装备信息
                    CreateRoleWearEquipInfo(id);

                    ret.RoleId = id;
                    ret.Nickname = role.Nickname;
                    ret.JobId = role.JobID;
                    ret.Level = role.Level;
                }
                else
                {
                    ret.CmdCode = CmdCode.ServerError;
                }
            }
            else
            {
                ret.CmdCode = CmdCode.ReqParamError;
            }
        }

        return ret;
    }

    /// <summary>
    /// 为角色创建穿戴的装备信息
    /// </summary>
    /// <param name="id"></param>
    private void CreateRoleWearEquipInfo(int roleId)
    {

        //查询穿戴装备表
        RoleWearEquipTable roleWearEquipTable = _db.Queryable<RoleWearEquipTable>().Where(v => v.RoleId == roleId).First();
        if (roleWearEquipTable != null)
        {
            _db.Deleteable(roleWearEquipTable).ExecuteCommand();
        }
        roleWearEquipTable = new RoleWearEquipTable();
        roleWearEquipTable.RoleId = roleId;

        //创建角色默认的穿戴装备信息数据
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 12; i++)
        {
            if (i == 11)
            {
                sb.Append($"{0},{10 + i}");
            }
            else
            {
                sb.Append($"{0},{10 + i}|");
            }
        }
        roleWearEquipTable.WearEquip = sb.ToString();
        _db.Insertable(roleWearEquipTable).ExecuteCommand();
    }

    /// <summary>
    /// 为角色创建背包信息
    /// </summary>
    /// <param name="id"></param>
    private void CreateRoleKnapsackInfo(int roleId)
    {

        RoleKnapsackTable roleKnapsackTable = _db.Queryable<RoleKnapsackTable>().Where(v => v.RoleId == roleId).First();
        if (roleKnapsackTable != null)
        {
            _db.Deleteable(roleKnapsackTable).ExecuteCommand();
        }
        roleKnapsackTable = new RoleKnapsackTable();
        roleKnapsackTable.RoleId = roleId;

        //创建每一个背包格子数据
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++)
        {
            if (i == 99)
            {
                sb.Append($"{0},{0}");
            }
            else
            {
                sb.Append($"{0},{0}|");
            }
        }

        roleKnapsackTable.Knapsack = sb.ToString();
        _db.Insertable(roleKnapsackTable).ExecuteCommand();

    }


    /// <summary>
    /// 为角色创建技能信息
    /// </summary>
    /// <param name="roleId"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void CreateRoleSkillInfo(int roleId, int jobId)
    {

        //删除技能表的数据
        List<RoleSkillTable> roleSkillTables = _db.Queryable<RoleSkillTable>().Where(v => v.RoleId == roleId).ToList();
        if (roleSkillTables != null && roleSkillTables.Count > 0)
        {

            _db.Deleteable(roleSkillTables).ExecuteCommand();
            roleSkillTables.Clear();

        }
        else
        {
            roleSkillTables = new List<RoleSkillTable>();
        }

        //添加技能相关的数据
        Dictionary<int, SkillInfo> skillInfoDic = LubanMgr.Instance.GetSkillInfoByJob(jobId);

        foreach (var item in skillInfoDic)
        {
            RoleSkillTable roleSkillTable = new RoleSkillTable()
            {

                RoleId = roleId,
                SkillId = item.Value.Id,
                Level = 0,
                BindKey = "",
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
            };

            //为角色添加默认的普通攻击技能
            if (roleSkillTable.SkillId == 10010)
            {
                roleSkillTable.Level = 1;
                roleSkillTable.BindKey = "Q";
            }

            roleSkillTables.Add(roleSkillTable);

        }

        _db.Insertable(roleSkillTables).ExecuteCommand();

    }

    /// <summary>
    /// 请求获取服务器列表处理
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    internal GetServerListRet GetServerList(GetServerListReq req)
    {
        GetServerListRet ret = new GetServerListRet();

        if (req.ServerId == 0)
        {
            //查询服务器表
            List<GameServerTable> gameServerTables = _db.Queryable<GameServerTable>().ToList();
            if (gameServerTables != null && gameServerTables.Count > 0)
            {
                for (int i = 0; i < gameServerTables.Count; i++)
                {
                    GameServer gameServer = new GameServer()
                    {
                        ServerId = gameServerTables[i].Id,
                        ServerName = gameServerTables[i].ServerName,
                        RunState = gameServerTables[i].RunState,
                        IsNew = gameServerTables[i].IsNew,
                        IpHost = gameServerTables[i].IPHost,
                        Prot = gameServerTables[i].Port,
                    };
                    ret.GameServers.Add(gameServer);
                }
            }
            else
            {
                ret.CmdCode = CmdCode.ServerError;
            }
        }
        return ret;
    }

    /// <summary>
    /// 登录请求处理
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    internal LoginRet Login(LoginReq req)
    {
        LoginRet ret = new LoginRet();


        AccountTable accountTable = _db.Queryable<AccountTable>().Where(v => v.UserName == req.UserName).First();
        if (accountTable == null)
        {
            ret.CmdCode = CmdCode.AcctNotExist;//账号不存在
        }
        else
        {
            if (accountTable.Passwrod.Equals(req.Password))
            {
                if (accountTable.State != 1)
                {//账号是被禁用
                    ret.CmdCode = CmdCode.AcctDisable;//账号禁用
                }
                else
                {
                    //判断账号是否已经登录。
                    if (!Center_Global.Instance._acctLst.Contains(accountTable.Id))
                    {

                        //登录成功
                        GameServerTable gameServer = _db.Queryable<GameServerTable>().Where(v => v.Id == accountTable.LastLoginServerId).First();
                        if (gameServer != null)
                        {
                            ret.GameServer = new GameServer()
                            {
                                ServerId = gameServer.Id,
                                ServerName = gameServer.ServerName,
                                RunState = gameServer.RunState,
                                IsNew = gameServer.IsNew,
                                IpHost = gameServer.IPHost,
                                Prot = gameServer.Port,
                            };
                        }
                        ret.AccountId = accountTable.Id;
                        Center_Global.Instance._acctLst.Add(accountTable.Id);
                    }
                    else
                    {
                        //用户已经登录..
                        ret.CmdCode = CmdCode.AcctHasLogin;
                    }
                }
            }
            else
            { //密码错误
                ret.CmdCode = CmdCode.PasswordError;
            }
        }
        return ret;
    }

    /// <summary>
    /// 请求登录游戏服务器处理
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    internal LoginGameServerRet LoginGameServer(LoginGameServerReq req)
    {
        LoginGameServerRet ret = new LoginGameServerRet();

        AccountTable accountTable = _db.Queryable<AccountTable>().Where(v => v.Id == req.AccountId).First();
        if (accountTable != null)
        {

            GameServerTable gameServerTable = _db.Queryable<GameServerTable>().Where(v => v.Id == req.GameServerId).First();
            if (gameServerTable != null)
            {

                accountTable.LastLoginServerId = req.GameServerId;
                if (_db.Updateable(accountTable).ExecuteCommand() > 0)
                {
                    //查询角色表， 当前用户是否已经创建了角色， 如果没有创建，那么返回默认数据
                    RoleTable roleTable = _db.Queryable<RoleTable>().Where(v => v.AccountID == req.AccountId).First();
                    if (roleTable != null)
                    {
                        ret.CreateRoleInfo = new CreateRoleRet()
                        {
                            RoleId = roleTable.Id,
                            Nickname = roleTable.Nickname,
                            JobId = roleTable.JobID,
                            Level = roleTable.Level,
                        };
                    }
                }
                else
                {
                    ret.CmdCode = CmdCode.ServerError;//服务端发送错误
                }
            }
            else
            {
                ret.CmdCode = CmdCode.ReqParamError;//请求参数错误
            }
        }
        else
        {
            ret.CmdCode = CmdCode.AcctNotExist;//账户不存在
        }
        return ret;
    }

    /// <summary>
    /// 注册账号
    /// </summary>
    /// <param name="req"></param>
    internal RegistRet RegistAccount(RegistReq req)
    {
        RegistRet ret = new RegistRet();
        //1.判断是否已经注册
        List<AccountTable> accountTables = _db.Queryable<AccountTable>().Where(v => v.UserName == req.UserName).ToList();
        if (accountTables.Count > 0)
        {
            ret.CmdCode = CmdCode.AcctExist;//账号已存在
        }
        else
        {
            //注册
            AccountTable accountTable = new AccountTable()
            {
                UserName = req.UserName,
                PhoneNum = req.PhoneNum,
                Passwrod = req.Password,
                LastLoginServerId = 1,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
            };
            //插入数据
            int id = _db.Insertable(accountTable).ExecuteCommand();
            if (id <= 0)
            {
                ret.CmdCode = CmdCode.ServerError;//暂时..
            }
        }
        return ret;
    }

    /// <summary>
    /// 开始游戏请求处理
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    internal StartGameRet StartGame(StartGameReq req)
    {
        StartGameRet ret = new StartGameRet();


        RoleTable role = _db.Queryable<RoleTable>().Where(v => v.Id == req.RoleId).First();
        if (role != null)
        {
            //角色基础信息
            RoleBaseInfo baseInfo = new RoleBaseInfo()
            {
                RoleId = role.Id,
                AccountId = role.AccountID,
                Nickname = role.Nickname,
                Level = role.Level,
                JobId = role.JobID,
                MaxHp = role.MaxHP,
                CurrHp = role.CurrHP,
                MaxMp = role.MaxMP,
                CurrMp = role.CurrMP,
                Akt = role.Atk,
                Def = role.Def,
                Crit = role.Crit,
                Dodge = role.Dodeg,
                Hit = role.Hit,
                Penet = role.Penet,
                Pos = role.Pos,
                MapId = role.MapId,
            };

            //主角信息
            MainRoleInfo mainRoleInfo = new MainRoleInfo()
            {
                BaseInfo = baseInfo,
                Money = role.Money,
                Exp = role.Exp,
                SkillUpPoint = role.SkillUpPoint,
                CameraOffset = role.CameraOffset,
                ServerId = role.ServerId,
            };

            ret.MainRoleInfo = mainRoleInfo;
            //存储当开始游戏的角色信息数据
            Center_Global.Instance.AddRole(role.Id, mainRoleInfo);
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNotExist;//角色不存在
        }



        return ret;
    }

    /// <summary>
    /// 更新角色的信息  当前角色和用户退出了游戏
    /// </summary>
    /// <param name="mainRoleInfo"></param>
    internal void UpdateRoleInfo(MainRoleInfo mainRoleInfo)
    {
        RoleTable role = _db.Queryable<RoleTable>().Where(v => v.Id == mainRoleInfo.BaseInfo.RoleId).First();
        if (role != null)
        {
            role.Money = mainRoleInfo.Money;
            role.Nickname = mainRoleInfo.BaseInfo.Nickname;
            role.Level = mainRoleInfo.BaseInfo.Level;
            role.Exp = mainRoleInfo.Exp;
            role.SkillUpPoint = mainRoleInfo.SkillUpPoint;

            role.MaxHP = mainRoleInfo.BaseInfo.MaxHp;
            role.CurrHP = mainRoleInfo.BaseInfo.CurrHp;
            role.MaxMP = mainRoleInfo.BaseInfo.MaxMp;
            role.CurrMP = mainRoleInfo.BaseInfo.CurrMp;
            role.Atk = mainRoleInfo.BaseInfo.Akt;
            role.Def = mainRoleInfo.BaseInfo.Def;
            role.Crit = mainRoleInfo.BaseInfo.Crit;
            role.Dodeg = mainRoleInfo.BaseInfo.Dodge;
            role.Hit = mainRoleInfo.BaseInfo.Hit;
            role.Penet = mainRoleInfo.BaseInfo.Penet;

            role.Pos = mainRoleInfo.BaseInfo.Pos;
            role.CameraOffset = mainRoleInfo.CameraOffset;
            role.MapId = mainRoleInfo.BaseInfo.MapId;
            role.ServerId = mainRoleInfo.ServerId;

            role.UpdateDate = DateTime.Now;

            //清除当前玩家信息数据
            Center_Global.Instance.RemoveRole(role.Id);
            //清除当前用户信息数据
            if (Center_Global.Instance._acctLst.Contains(role.AccountID))
            {
                Center_Global.Instance._acctLst.Remove(role.AccountID);
            }

            _db.Updateable(role).ExecuteCommand();
        }
    }

    /// <summary>
    /// 更新角色的技能信息
    /// </summary>
    /// <param name="mainRoleInfo"></param>
    internal void UpdateRoleSkillInfo(RoleSkillInfoRet skillInfo)
    {
    }
    /// <summary>
    /// 更新角色的背包信息
    /// </summary>
    /// <param name="mainRoleInfo"></param>
    internal void UpdateRoleKnapsackInfo(RoleKnapsackInfoRet knapsackInfo)
    {
        RoleKnapsackTable knapsackTable = _db.Queryable<RoleKnapsackTable>().Where(v => v.RoleId == knapsackInfo.RoleId).First();
        if (knapsackTable != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < knapsackInfo.RoleKnapsackSlotLst.Count; i++)
            {

                if (i == knapsackInfo.RoleKnapsackSlotLst.Count - 1)
                {
                    sb.Append($"{knapsackInfo.RoleKnapsackSlotLst[i].ItemId},{knapsackInfo.RoleKnapsackSlotLst[i].Count}");
                }
                else
                {
                    sb.Append($"{knapsackInfo.RoleKnapsackSlotLst[i].ItemId},{knapsackInfo.RoleKnapsackSlotLst[i].Count}|");
                }
            }

            knapsackTable.Knapsack = sb.ToString();
            knapsackTable.UpdateDate = DateTime.Now;
            _db.Updateable(knapsackTable).UpdateColumns("Knapsack", "UpdateDate").ExecuteCommand();
        }
    }
    /// <summary>
    /// 更新角色穿戴的装备信息
    /// </summary>
    /// <param name="mainRoleInfo"></param>
    internal void UpdateRoleWearEquipInfo(RoleWearEquipInfoRet wearEquipInfo)
    {
        RoleWearEquipTable wearEquipTable = _db.Queryable<RoleWearEquipTable>().Where(v => v.RoleId == wearEquipInfo.RoleId).First();
        if (wearEquipTable != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < wearEquipInfo.RoleWearEquipLst.Count; i++)
            {

                if (i == wearEquipInfo.RoleWearEquipLst.Count - 1)
                {
                    sb.Append($"{wearEquipInfo.RoleWearEquipLst[i].ItemId},{wearEquipInfo.RoleWearEquipLst[i].Type}");
                }
                else
                {
                    sb.Append($"{wearEquipInfo.RoleWearEquipLst[i].ItemId},{wearEquipInfo.RoleWearEquipLst[i].Type}|");
                }
            }

            wearEquipTable.WearEquip = sb.ToString();
            wearEquipTable.UpdateDate = DateTime.Now;
            _db.Updateable(wearEquipTable).UpdateColumns("WearEquip", "UpdateDate").ExecuteCommand();
        }
    }
}
