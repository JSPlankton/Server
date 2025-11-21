using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 服务端存储的在线玩家
/// </summary>
internal class OnlineRole
{

    //Unity端用户 与网关服务器连接的sessin Id
    public int UnitySessionId { get; set; }

    public int GateSessionId { get; set; }

    //当前玩家
    public MainRoleInfo MRInfo { get; set; }

    public RoleSkillInfoRet SkillInfo { get; set; }

    public RoleKnapsackInfoRet KnapsackInfo { get; set; }

    public RoleWearEquipInfoRet WearEquipInfo { get; set; }


}
