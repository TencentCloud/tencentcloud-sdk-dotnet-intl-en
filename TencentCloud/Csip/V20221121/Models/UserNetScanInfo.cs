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

    public class UserNetScanInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Account AppID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// Account UIN. If the account is not a group member, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Account nickname. If the account is not a group member, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Network risk scan quota of the order to which the account belongs, in the unit of times. For a trial order, this parameter is the trial quota. If there is no quota, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetScanNum")]
        public long? NetScanNum{ get; set; }

        /// <summary>
        /// Quota used by the order to which the account belongs in the current billing cycle, in the unit of times. It is reset by billing cycle and includes the consumption of shared accounts. If there is no quota, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCount")]
        public long? UsedCount{ get; set; }

        /// <summary>
        /// Indicates whether the network risk scan quota is shared by other accounts
        /// Valid values:
        /// 1: Shared
        /// 2: Not shared
        /// If the account has purchased the quota independently, this parameter is always 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// Indicates whether the account has purchased the network risk scan quota independently (including orders in the official, isolated, and trial states)
        /// Valid values:
        /// 1: Purchased independently
        /// 2: Not purchased independently
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// AppID of the account to which the quota belongs. If the quota is purchased independently, this parameter is the account itself. If the quota is shared, this parameter is the account that shares the quota. If there is no quota, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public long? ShareFromAppID{ get; set; }

        /// <summary>
        /// Role of the account in the group
        /// Valid values:
        /// admin: administrator
        /// delegatedAdmin: delegated administrator
        /// member: member
        /// If the account is not a member of the group, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// Name of the department to which the account belongs. If no department is set, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Department")]
        public string Department{ get; set; }

        /// <summary>
        /// Cloud type of the account
        /// Valid values:
        /// 0: Tencent Cloud
        /// 1: Amazon Web Services
        /// 2: Microsoft Azure
        /// 3: Google Cloud
        /// 4: Alibaba Cloud
        /// 5: Huawei Cloud
        /// 6: Tencent Private Cloud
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
            this.SetParamSimple(map, prefix + "NetScanNum", this.NetScanNum);
            this.SetParamSimple(map, prefix + "UsedCount", this.UsedCount);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Department", this.Department);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

