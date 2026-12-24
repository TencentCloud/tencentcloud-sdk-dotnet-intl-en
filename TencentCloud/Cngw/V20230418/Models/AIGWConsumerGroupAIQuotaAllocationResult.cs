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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWConsumerGroupAIQuotaAllocationResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total of the effective organization quotas of subordinate branches and the enabled quota configurations of all direct members of the current group. Neither custom nor synchronized organizations are filtered by IsPrimary. The total is accumulated based on the first-level effective budget boundary of each branch. If an intermediate node has no effective quota, the expansion continues downward. The same resource rule is counted only once. This does not include the rules of the current group itself and is not the actual usage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocatedQuota")]
        public long? AllocatedQuota{ get; set; }

        /// <summary>
        /// <p>Recommended total configurable quota. For both custom and synchronized organizations, the nearest effective quota ancestor of the same type and period is searched along all parent paths. After deducting the effective allocations of other branches and direct members of each ancestor, the minimum recommended value among all paths is used. The original occupancy of the current subtree is excluded, and shared resources that can still be reached from other branches continue to be counted and deduplicated. This field is omitted when no effective ancestor quota exists on any parent path, indicating that there is no upper-level quota constraint. 0 indicates that the recommended space is exhausted. This is not the additional amount that can be allocated and is not used for save validation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuggestedQuotaLimit")]
        public long? SuggestedQuotaLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllocatedQuota", this.AllocatedQuota);
            this.SetParamSimple(map, prefix + "SuggestedQuotaLimit", this.SuggestedQuotaLimit);
        }
    }
}

