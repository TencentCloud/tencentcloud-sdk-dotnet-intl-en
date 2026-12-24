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

    public class UserSecurityLakeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// APPID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Account nickname.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Affiliated department.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// Log access volume under the account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogIngestion")]
        public long? LogIngestion{ get; set; }

        /// <summary>
        /// Log storage volume under the account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStorage")]
        public long? LogStorage{ get; set; }

        /// <summary>
        /// Whether it is shared. 1: shared; 2: not shared.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// Whether it is purchased separately. 1-Purchased separately; 2-Not purchased separately.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// Quota source account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public long? ShareFromAppID{ get; set; }

        /// <summary>
        /// Whether it is isolated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsIsolating")]
        public bool? IsIsolating{ get; set; }

        /// <summary>
        /// Whether it is being cleaned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDataCleaning")]
        public bool? IsDataCleaning{ get; set; }

        /// <summary>
        /// Cloud type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "LogIngestion", this.LogIngestion);
            this.SetParamSimple(map, prefix + "LogStorage", this.LogStorage);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "IsIsolating", this.IsIsolating);
            this.SetParamSimple(map, prefix + "IsDataCleaning", this.IsDataCleaning);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

