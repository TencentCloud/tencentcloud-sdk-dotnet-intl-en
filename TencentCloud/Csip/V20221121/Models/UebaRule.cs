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

    public class UebaRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public string RuleID{ get; set; }

        /// <summary>
        /// Rule name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Policy type.
        /// 0: System policy
        /// 1: Create custom policy
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public long? RuleType{ get; set; }

        /// <summary>
        /// Policy level
        /// 0: Prompt.
        /// 1: low
        /// 2: Medium risk
        /// 3: High risk
        /// 4: Critical
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleLevel")]
        public long? RuleLevel{ get; set; }

        /// <summary>
        /// Policy content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleContent")]
        public string RuleContent{ get; set; }

        /// <summary>
        /// Policy switch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleStatus")]
        public bool? RuleStatus{ get; set; }

        /// <summary>
        /// Number of hits
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitCount")]
        public ulong? HitCount{ get; set; }

        /// <summary>
        /// Appid of the associated account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public string AppID{ get; set; }

        /// <summary>
        /// Multi-account, member ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberID")]
        public string MemberID{ get; set; }

        /// <summary>
        /// Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// Specific content of the custom rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomRuleDetail")]
        public UebaCustomRule CustomRuleDetail{ get; set; }

        /// <summary>
        /// Cloud type
        /// Tencent Cloud: 0
        /// aws:1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RuleLevel", this.RuleLevel);
            this.SetParamSimple(map, prefix + "RuleContent", this.RuleContent);
            this.SetParamSimple(map, prefix + "RuleStatus", this.RuleStatus);
            this.SetParamSimple(map, prefix + "HitCount", this.HitCount);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "MemberID", this.MemberID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamObj(map, prefix + "CustomRuleDetail.", this.CustomRuleDetail);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

