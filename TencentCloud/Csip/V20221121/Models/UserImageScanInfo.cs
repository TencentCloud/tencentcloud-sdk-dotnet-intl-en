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

    public class UserImageScanInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Account AppID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// Account UIN. If the account is not a member of the organization, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Account nickname. If the account is not a member of the organization, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Container image scanning quota of the corresponding order, in the unit of times. For a formal order, this parameter indicates the purchased quota. For a trial order, this parameter indicates the trial quota. If no quota is available, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageScanNum")]
        public long? ImageScanNum{ get; set; }

        /// <summary>
        /// Quota used by the corresponding order in the current billing cycle, in the unit of times. This parameter is reset in each billing cycle. If no quota is available, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCount")]
        public long? UsedCount{ get; set; }

        /// <summary>
        /// Whether the corresponding order is a trial order.
        /// Valid values:
        /// 0: Non-trial (formal order, isolated order, or no order)
        /// 1: Trial
        /// The quota fields of trial orders and formal orders have the same semantics. The frontend uses this parameter to identify accounts in trial.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrialStatus")]
        public long? TrialStatus{ get; set; }

        /// <summary>
        /// Whether the container image scanning quota is shared with other accounts.
        /// Valid values:
        /// 1: Shared
        /// 2: Not shared
        /// If the account has purchased the quota independently, this parameter is always 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// Whether the container image scanning quota is purchased independently (including formal, isolated, and trial orders).
        /// Valid values:
        /// 1: Purchased independently
        /// 2: Not purchased independently
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// AppID of the account to which the quota order belongs. If the quota is purchased independently, this parameter is the account itself. If the quota is shared, this parameter is the account that shares the quota. If there is no quota, this parameter is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public long? ShareFromAppID{ get; set; }

        /// <summary>
        /// Nickname of the account corresponding to ShareFromAppID. If there is no quota or the account is not a group member, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromNickName")]
        public string ShareFromNickName{ get; set; }

        /// <summary>
        /// Role of the account in the group
        /// Valid values:
        /// admin: Administrator
        /// delegatedAdmin: Delegated administrator
        /// member: Member
        /// If the account is not a group member, this parameter is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// Department name of the account. If no department is set, this parameter is an empty string.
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
            this.SetParamSimple(map, prefix + "ImageScanNum", this.ImageScanNum);
            this.SetParamSimple(map, prefix + "UsedCount", this.UsedCount);
            this.SetParamSimple(map, prefix + "TrialStatus", this.TrialStatus);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "ShareFromNickName", this.ShareFromNickName);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Department", this.Department);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

