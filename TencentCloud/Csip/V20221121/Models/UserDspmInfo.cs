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

    public class UserDspmInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>APPID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// <p>UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>Account nickname.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>Number of database assets under the account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetNum")]
        public long? AssetNum{ get; set; }

        /// <summary>
        /// <p>Number of security analysis database assets enabled under the account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedAssetNum")]
        public long? UsedAssetNum{ get; set; }

        /// <summary>
        /// <p>Whether it is shared. 1: shared. 2: not shared.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// <p>Whether to purchase separately. 1: purchased separately; 2: not purchased separately</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// <p>Quota source account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public long? ShareFromAppID{ get; set; }

        /// <summary>
        /// <p>Cloud type (0: Tencent Cloud 1: Amazon Web Services 2: Microsoft Azure 3: Google Cloud 4: Alibaba Cloud 5: Huawei Cloud)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }

        /// <summary>
        /// <p>Whether the account is isolated</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsIsolating")]
        public bool? IsIsolating{ get; set; }

        /// <summary>
        /// <p>Whether data clearing is underway</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDataCleaning")]
        public bool? IsDataCleaning{ get; set; }

        /// <summary>
        /// <p>Group account role (member-ordinary member/admin-admin/delegatedAdmin-delegated admin). It is empty for non-group accounts.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// <p>Department name, empty for unassigned departments or non-group accounts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "AssetNum", this.AssetNum);
            this.SetParamSimple(map, prefix + "UsedAssetNum", this.UsedAssetNum);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "IsIsolating", this.IsIsolating);
            this.SetParamSimple(map, prefix + "IsDataCleaning", this.IsDataCleaning);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
        }
    }
}

