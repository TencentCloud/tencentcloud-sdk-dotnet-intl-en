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

    public class ModifyShareQuotaModuleResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Billing module
        /// Valid values:
        /// AKSK: Cloud API exception monitoring
        /// DNS: DNS threat monitoring
        /// SDL: Log analysis
        /// DSPM: Data security posture management
        /// CSPM: Cloud security posture management
        /// CWP: Host security
        /// IMAGE_SCAN: Container image scanning
        /// CONTAINER: Container security
        /// NET_SCAN: Network vulnerability scanning
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// Indicates whether the module is written successfully. true indicates success, and false indicates failure. For the failure cause, see Msg.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// Module-level result description. If the write is successful, the value is success; if all incoming accounts are removed, the value is all shared appids skipped; if the write fails, the value is the failure cause (for example, no active order).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Msg")]
        public string Msg{ get; set; }

        /// <summary>
        /// List of account AppIDs that are actually written to sharing for this module (conflicting accounts are removed). The maximum number is the number of organization members. Duplicate values are not supported. If the module fails, this parameter is an empty array.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessAppIDList")]
        public long?[] SuccessAppIDList{ get; set; }

        /// <summary>
        /// List of accounts removed from this module and the removal reasons. The maximum number is the number of organization members. If no account is removed, this parameter is an empty array.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkippedAppIDList")]
        public SkippedAppInfo[] SkippedAppIDList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Msg", this.Msg);
            this.SetParamArraySimple(map, prefix + "SuccessAppIDList.", this.SuccessAppIDList);
            this.SetParamArrayObj(map, prefix + "SkippedAppIDList.", this.SkippedAppIDList);
        }
    }
}

