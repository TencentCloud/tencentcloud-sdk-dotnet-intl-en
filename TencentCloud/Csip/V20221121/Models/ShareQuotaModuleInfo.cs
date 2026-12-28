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

    public class ShareQuotaModuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Billing module<br>Valid values:<br>AKSK: Cloud API anomaly monitoring<br>DNS: DNS threat monitoring<br>SDL: Log analysis<br>DSPM: Data security posture management<br>CSPM: Cloud security posture management<br>CWP: Host security<br>IMAGE_SCAN: Container image scan<br>CONTAINER: Container security<br>NET_SCAN: Network vulnerability scan</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// <p>Whether the module has a valid order. true indicates that there is a valid order and it can be shared; false indicates that there is no valid order and it cannot be shared.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasOrder")]
        public bool? HasOrder{ get; set; }

        /// <summary>
        /// <p>List of AppIDs of accounts with which the module is currently shared. The maximum number is the number of organization members, and duplicates are not supported. An empty array is returned when there is no valid order.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedAppIDList")]
        public long?[] SharedAppIDList{ get; set; }

        /// <summary>
        /// <p>List of AppIDs of target accounts with which the module can be shared. The maximum number is the number of organization members, excluding the operator, accounts that have already purchased the module quota, and accounts with which the module quota has been shared by other accounts. An empty array is returned when the operator has no valid order.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareableAppIDList")]
        public long?[] ShareableAppIDList{ get; set; }

        /// <summary>
        /// <p>Reason why the module cannot be shared. Returned only when the target account is a single member. An empty string is returned when the module can be shared. When the module cannot be shared, the value is the same as the exclusion reason of the ModifyShareQuota API:<br>SELF: The target account is the operator.<br>SELF_BOUGHT: The target account has already purchased the module quota.<br>SHARED_BY_OTHER: The module quota has been shared with the target account by another account.<br>NO_ORDER: The operator has no valid order for the module.<br>When the target account consists of multiple members, this parameter is always an empty string. Determine the shareable accounts through ShareableAppIDList.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonShareableReason")]
        public string NonShareableReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "HasOrder", this.HasOrder);
            this.SetParamArraySimple(map, prefix + "SharedAppIDList.", this.SharedAppIDList);
            this.SetParamArraySimple(map, prefix + "ShareableAppIDList.", this.ShareableAppIDList);
            this.SetParamSimple(map, prefix + "NonShareableReason", this.NonShareableReason);
        }
    }
}

