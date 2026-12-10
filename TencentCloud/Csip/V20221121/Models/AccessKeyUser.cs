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

    public class AccessKeyUser : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public ulong? ID{ get; set; }

        /// <summary>
        /// Account name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 0 Root account 1 Sub-account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Access method
        /// 0 API
        /// 1 Console and API
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }

        /// <summary>
        /// Security advice. Enumerated values: 0: Normal. 1: Process now. 2: Hardening recommended.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Advice")]
        public long? Advice{ get; set; }

        /// <summary>
        /// Alarm information list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyAlarmList")]
        public AccessKeyAlarmInfo[] AccessKeyAlarmList{ get; set; }

        /// <summary>
        /// Risk information list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyRiskList")]
        public AccessKeyAlarmInfo[] AccessKeyRiskList{ get; set; }

        /// <summary>
        /// APPID of the account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// Main account nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// Sub-account nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubNickname")]
        public string SubNickname{ get; set; }

        /// <summary>
        /// Uin of the main account to which the account belongs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Account's own uin. For a root account, it is the same as the root account uin.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// Login IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginIP")]
        public string LoginIP{ get; set; }

        /// <summary>
        /// Login address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginLocation")]
        public string LoginLocation{ get; set; }

        /// <summary>
        /// Log-in time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginTime")]
        public string LoginTime{ get; set; }

        /// <summary>
        /// ISP name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ISP")]
        public string ISP{ get; set; }

        /// <summary>
        /// Whether operation protection is enabled
        /// 0: not enabled
        /// 1: On.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionFlag")]
        public long? ActionFlag{ get; set; }

        /// <summary>
        /// Whether login protection is enabled
        /// 0: not enabled
        /// 1: On.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFlag")]
        public long? LoginFlag{ get; set; }

        /// <summary>
        /// 0 indicates detected, and 1 indicates in-progress detection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckStatus")]
        public long? CheckStatus{ get; set; }

        /// <summary>
        /// Cloud vendor type. 0: Tencent Cloud. 1: Amazon Web Services. 2: Microsoft Azure. 3: Google Cloud. 4: Alibaba Cloud. 5: Huawei Cloud
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "Advice", this.Advice);
            this.SetParamArrayObj(map, prefix + "AccessKeyAlarmList.", this.AccessKeyAlarmList);
            this.SetParamArrayObj(map, prefix + "AccessKeyRiskList.", this.AccessKeyRiskList);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "SubNickname", this.SubNickname);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "LoginIP", this.LoginIP);
            this.SetParamSimple(map, prefix + "LoginLocation", this.LoginLocation);
            this.SetParamSimple(map, prefix + "LoginTime", this.LoginTime);
            this.SetParamSimple(map, prefix + "ISP", this.ISP);
            this.SetParamSimple(map, prefix + "ActionFlag", this.ActionFlag);
            this.SetParamSimple(map, prefix + "LoginFlag", this.LoginFlag);
            this.SetParamSimple(map, prefix + "CheckStatus", this.CheckStatus);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

