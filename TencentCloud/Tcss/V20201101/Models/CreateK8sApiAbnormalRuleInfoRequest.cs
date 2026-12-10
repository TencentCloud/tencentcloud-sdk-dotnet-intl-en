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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class CreateK8sApiAbnormalRuleInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleInfo")]
        public K8sApiAbnormalRuleInfo RuleInfo{ get; set; }

        /// <summary>
        /// The ID of the copy rule (for copy rule scenarios)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopySrcRuleID")]
        public string CopySrcRuleID{ get; set; }

        /// <summary>
        /// Event ID (abandoned, retained for compatibility. To add an event to the allowlist, use the API ModifyK8sApiAbnormalWhitelist).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventID")]
        public ulong? EventID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "RuleInfo.", this.RuleInfo);
            this.SetParamSimple(map, prefix + "CopySrcRuleID", this.CopySrcRuleID);
            this.SetParamSimple(map, prefix + "EventID", this.EventID);
        }
    }
}

