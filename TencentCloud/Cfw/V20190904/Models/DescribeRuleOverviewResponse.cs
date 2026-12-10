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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class DescribeRuleOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Total number of rules
        /// Note: This field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllTotal")]
        public ulong? AllTotal{ get; set; }

        /// <summary>
        /// Number of blocking rules
        /// Note: This field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyNum")]
        public ulong? StrategyNum{ get; set; }

        /// <summary>
        /// Number of enabled rules
        /// Note: This field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartRuleNum")]
        public ulong? StartRuleNum{ get; set; }

        /// <summary>
        /// Number of disabled rules
        /// Note: This field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopRuleNum")]
        public ulong? StopRuleNum{ get; set; }

        /// <summary>
        /// Remaining quota
        /// Note: This field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainingNum")]
        public long? RemainingNum{ get; set; }

        /// <summary>
        /// The unique request ID, which is returned for each request. RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllTotal", this.AllTotal);
            this.SetParamSimple(map, prefix + "StrategyNum", this.StrategyNum);
            this.SetParamSimple(map, prefix + "StartRuleNum", this.StartRuleNum);
            this.SetParamSimple(map, prefix + "StopRuleNum", this.StopRuleNum);
            this.SetParamSimple(map, prefix + "RemainingNum", this.RemainingNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

