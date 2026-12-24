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

    public class AutoShareOwnerAccount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Account AppID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// Account UIN.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Account nickname. For multi-cloud accounts, the identifier name set by the account is returned first.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Cloud type of the account
        /// Valid values:
        /// 0: Tencent Cloud
        /// 1: AWS
        /// 2: Microsoft Azure
        /// 3: Google Cloud
        /// 4: Alibaba Cloud
        /// 5: Huawei Cloud
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }

        /// <summary>
        /// Indicates whether the account can manage all group members. true: Can manage all members; false: A delegated administrator that can manage only some members and cannot be saved as an order account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManageAllMembers")]
        public bool? ManageAllMembers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "ManageAllMembers", this.ManageAllMembers);
        }
    }
}

