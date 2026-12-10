/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class OrganizationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Member account name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Department Node Name, Account's Department
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// Member/Admin/DelegatedAdmin/EntityAdmin, corresponding to Member/Administrator/Delegated Administrator/Entity Administrator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// Member Account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// Account Joining Method: Create/Invite.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinType")]
        public string JoinType{ get; set; }

        /// <summary>
        /// Group Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// Admin account name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminName")]
        public string AdminName{ get; set; }

        /// <summary>
        /// Administrator UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminUin")]
        public string AdminUin{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Number of departments
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// Number of members
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberCount")]
        public long? MemberCount{ get; set; }

        /// <summary>
        /// Number of sub-accounts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountCount")]
        public long? SubAccountCount{ get; set; }

        /// <summary>
        /// Number of exceptional sub-accounts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbnormalSubUserCount")]
        public long? AbnormalSubUserCount{ get; set; }

        /// <summary>
        /// Group Relationship Policy Permissions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupPermission")]
        public string[] GroupPermission{ get; set; }

        /// <summary>
        /// Membership Policy Permissions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberPermission")]
        public string[] MemberPermission{ get; set; }

        /// <summary>
        /// Group Payment Mode. 0: Self-payment; 1: Proxy Payment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupPayMode")]
        public long? GroupPayMode{ get; set; }

        /// <summary>
        /// Personal Payment Mode. 0: Self-payment; 1: Proxy payment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberPayMode")]
        public long? MemberPayMode{ get; set; }

        /// <summary>
        /// Not enabled if empty. Otherwise, different strings correspond to different versions. Common for General, regardless of version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFWProtect")]
        public string CFWProtect{ get; set; }

        /// <summary>
        /// Not enabled if empty. Otherwise, different strings correspond to different versions. Common for General, regardless of version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WAFProtect")]
        public string WAFProtect{ get; set; }

        /// <summary>
        /// Not enabled if empty. Otherwise, different strings correspond to different versions. Common for General, regardless of version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CWPProtect")]
        public string CWPProtect{ get; set; }

        /// <summary>
        /// Array of Collections for All Departments
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Departments")]
        public string[] Departments{ get; set; }

        /// <summary>
        /// Member Creation Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberCreateTime")]
        public string MemberCreateTime{ get; set; }

        /// <summary>
        /// Advanced/Enterprise/Ultimate 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CSIPProtect")]
        public string CSIPProtect{ get; set; }

        /// <summary>
        /// 1 indicates the quota consumer.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaConsumer")]
        public long? QuotaConsumer{ get; set; }

        /// <summary>
        /// Number of enabled admins/delegated admins
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAdminCount")]
        public long? EnableAdminCount{ get; set; }

        /// <summary>
        /// Account Multi-Cloud Information Statistics, in array format. Refer to the description of CloudCountDesc for details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudCountDesc")]
        public CloudCountDesc[] CloudCountDesc{ get; set; }

        /// <summary>
        /// Total number of admins/delegated admins
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminCount")]
        public long? AdminCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "JoinType", this.JoinType);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "AdminName", this.AdminName);
            this.SetParamSimple(map, prefix + "AdminUin", this.AdminUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "MemberCount", this.MemberCount);
            this.SetParamSimple(map, prefix + "SubAccountCount", this.SubAccountCount);
            this.SetParamSimple(map, prefix + "AbnormalSubUserCount", this.AbnormalSubUserCount);
            this.SetParamArraySimple(map, prefix + "GroupPermission.", this.GroupPermission);
            this.SetParamArraySimple(map, prefix + "MemberPermission.", this.MemberPermission);
            this.SetParamSimple(map, prefix + "GroupPayMode", this.GroupPayMode);
            this.SetParamSimple(map, prefix + "MemberPayMode", this.MemberPayMode);
            this.SetParamSimple(map, prefix + "CFWProtect", this.CFWProtect);
            this.SetParamSimple(map, prefix + "WAFProtect", this.WAFProtect);
            this.SetParamSimple(map, prefix + "CWPProtect", this.CWPProtect);
            this.SetParamArraySimple(map, prefix + "Departments.", this.Departments);
            this.SetParamSimple(map, prefix + "MemberCreateTime", this.MemberCreateTime);
            this.SetParamSimple(map, prefix + "CSIPProtect", this.CSIPProtect);
            this.SetParamSimple(map, prefix + "QuotaConsumer", this.QuotaConsumer);
            this.SetParamSimple(map, prefix + "EnableAdminCount", this.EnableAdminCount);
            this.SetParamArrayObj(map, prefix + "CloudCountDesc.", this.CloudCountDesc);
            this.SetParamSimple(map, prefix + "AdminCount", this.AdminCount);
        }
    }
}

