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

    public class ModifyShareQuotaModule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Billing module
        /// Valid values:
        /// AKSK: cloud API exception monitoring
        /// DNS: DNS threat monitoring
        /// SDL: log analysis
        /// DSPM: data security posture management
        /// CSPM: cloud security posture management
        /// CWP: host security
        /// IMAGE_SCAN: container image scan
        /// CONTAINER: container security
        /// NET_SCAN: network vulnerability scan
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// Final list of shared account AppIDs for this module (full replacement).
        /// Input limits: Must be member accounts within the organization, up to the number of organization members. Duplicate accounts are automatically deduplicated. Unmanageable accounts are removed with NOT_MANAGED. Accounts may not be in the list selected by MemberId this time, but must be within the manageable scope of the order account. Passing an empty array (or omitting this field) means disabling sharing for this module.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedAppIDList")]
        public long?[] SharedAppIDList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamArraySimple(map, prefix + "SharedAppIDList.", this.SharedAppIDList);
        }
    }
}

