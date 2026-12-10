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

    public class DescribeSandboxACLAlertListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of items per page. Default value: 10. Upper limit: 200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Filter criteria.
        /// Supported filter items:
        /// ID: Query a single record by alarm record ID
        /// BelongAssetType: Ownership asset type. Available values: HOST (host) / CONTAINER (container)
        /// RuleName: search by hit rule name
        /// RuleAction: Hit action. Available values: PASS (Allowlist) / BLOCK (Block and alarm) / MONITOR (Alarm)
        /// InstanceId: Precise filtering by Asset Instance ID (used for viewing the alarm list of the asset on the Asset Details Page and other scenarios)
        /// InstanceName: fuzzy search by asset instance name. The relationship between multiple values is "OR".
        /// Status: Processing status. Available values: PENDING (Unprocessed), HANDLED (Processed), IGNORE (Ignored), PASS (Allowlisted), and BLOCK (Blocked).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filters[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

