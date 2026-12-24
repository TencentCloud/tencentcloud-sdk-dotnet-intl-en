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

    public class AIGWLLMTokenUsageStatisticsResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total number of requests within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRequestCount")]
        public long? TotalRequestCount{ get; set; }

        /// <summary>
        /// <p>Total number of input tokens within the query time range (including cached tokens).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalInputTokens")]
        public long? TotalInputTokens{ get; set; }

        /// <summary>
        /// <p>Total number of output tokens within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalOutputTokens")]
        public long? TotalOutputTokens{ get; set; }

        /// <summary>
        /// <p>Total number of cached input tokens within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCachedReadInputTokens")]
        public long? TotalCachedReadInputTokens{ get; set; }

        /// <summary>
        /// <p>Total cost within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public string TotalCost{ get; set; }

        /// <summary>
        /// <p>Currency unit of the cost.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>Consumer with the highest cost within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopConsumers")]
        public AIGWTopConsumersItem[] TopConsumers{ get; set; }

        /// <summary>
        /// <p>Cumulative raw total_tokens within the query time range.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }

        /// <summary>
        /// <p>Indicates whether the organization attribution is incomplete. Returned when the gateway version is 3.9.8 or later and the ConsumerGroup dimension or ConsumerGroupId/ConsumerGroupName filter is used. Omitted for other requests. true indicates that logs with unknown group attribution exist within the time and business filter range. The check is not affected by group filter conditions and is performed even when the result is empty. Group-scoped statistics include only attributable logs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgAttributionIncomplete")]
        public bool? OrgAttributionIncomplete{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalRequestCount", this.TotalRequestCount);
            this.SetParamSimple(map, prefix + "TotalInputTokens", this.TotalInputTokens);
            this.SetParamSimple(map, prefix + "TotalOutputTokens", this.TotalOutputTokens);
            this.SetParamSimple(map, prefix + "TotalCachedReadInputTokens", this.TotalCachedReadInputTokens);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamArrayObj(map, prefix + "TopConsumers.", this.TopConsumers);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamSimple(map, prefix + "OrgAttributionIncomplete", this.OrgAttributionIncomplete);
        }
    }
}

