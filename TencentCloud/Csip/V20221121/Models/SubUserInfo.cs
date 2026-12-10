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

    public class SubUserInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Primary key ID, no business significance, used only as a unique key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// <p>Sub-account Appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public string AppID{ get; set; }

        /// <summary>
        /// <p>Sub-account UIn</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>Sub-account name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>Root Account Appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppID")]
        public string OwnerAppID{ get; set; }

        /// <summary>
        /// <p>Root account Uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>Root account name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerNickName")]
        public string OwnerNickName{ get; set; }

        /// <summary>
        /// <p>memberId information belonging to main account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerMemberID")]
        public string OwnerMemberID{ get; set; }

        /// <summary>
        /// <p>Account type. 0: Tencent Cloud account; 1: AWS account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }

        /// <summary>
        /// <p>Number of accessible services</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCount")]
        public long? ServiceCount{ get; set; }

        /// <summary>
        /// <p>Number of accessible APIs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InterfaceCount")]
        public long? InterfaceCount{ get; set; }

        /// <summary>
        /// <p>Number of accessible resources</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public long? AssetCount{ get; set; }

        /// <summary>
        /// <p>Number of access/behavior logs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCount")]
        public long? LogCount{ get; set; }

        /// <summary>
        /// <p>Permission configuration risk</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigRiskCount")]
        public long? ConfigRiskCount{ get; set; }

        /// <summary>
        /// <p>Dangerous behavior alarm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionRiskCount")]
        public long? ActionRiskCount{ get; set; }

        /// <summary>
        /// <p>Whether to access operation audit log</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAccessCloudAudit")]
        public bool? IsAccessCloudAudit{ get; set; }

        /// <summary>
        /// <p>Whether to configure a security check for risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAccessCheck")]
        public bool? IsAccessCheck{ get; set; }

        /// <summary>
        /// <p>Whether to configure a user behavior management policy</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAccessUeba")]
        public bool? IsAccessUeba{ get; set; }

        /// <summary>
        /// <p>Creation time (Unix timestamp).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "OwnerAppID", this.OwnerAppID);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerNickName", this.OwnerNickName);
            this.SetParamSimple(map, prefix + "OwnerMemberID", this.OwnerMemberID);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "ServiceCount", this.ServiceCount);
            this.SetParamSimple(map, prefix + "InterfaceCount", this.InterfaceCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "LogCount", this.LogCount);
            this.SetParamSimple(map, prefix + "ConfigRiskCount", this.ConfigRiskCount);
            this.SetParamSimple(map, prefix + "ActionRiskCount", this.ActionRiskCount);
            this.SetParamSimple(map, prefix + "IsAccessCloudAudit", this.IsAccessCloudAudit);
            this.SetParamSimple(map, prefix + "IsAccessCheck", this.IsAccessCheck);
            this.SetParamSimple(map, prefix + "IsAccessUeba", this.IsAccessUeba);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

