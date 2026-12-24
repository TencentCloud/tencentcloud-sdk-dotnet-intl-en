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

    public class AIGWLLMTokenUsageItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Consumer Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerId")]
        public string ConsumerId{ get; set; }

        /// <summary>
        /// <p>Consumer name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerName")]
        public string ConsumerName{ get; set; }

        /// <summary>
        /// <p>List of consumer group information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroups")]
        public AIGWConsumerGroupBrief[] ConsumerGroups{ get; set; }

        /// <summary>
        /// <p>ModelService ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>ModelService name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceName")]
        public string ModelServiceName{ get; set; }

        /// <summary>
        /// <p>Number of input tokens (including cached tokens).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public long? InputTokens{ get; set; }

        /// <summary>
        /// <p>Number of cached input tokens.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheReadInputTokens")]
        public long? CacheReadInputTokens{ get; set; }

        /// <summary>
        /// <p>Number of output tokens.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokens")]
        public long? OutputTokens{ get; set; }

        /// <summary>
        /// <p>Total number of tokens consumed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }

        /// <summary>
        /// <p>Total number of requests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestCount")]
        public long? RequestCount{ get; set; }

        /// <summary>
        /// <p>Cost.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cost")]
        public string Cost{ get; set; }

        /// <summary>
        /// <p>Cost currency unit.</p><p>Valid values:</p><ul><li>CNY: Chinese Yuan</li></ul><p>Currently, only CNY is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>Dimension key-value pairs aggregated by Dimension. This field is not returned if Dimension is not specified.</p><p>Key order:</p><ul><li>SecretKey: SecretKeyId, SecretKeyName</li><li>Model: ModelName</li><li>ModelAPI: ModelAPIId, ModelAPIName</li><li>ModelService: ModelServiceId, ModelServiceName</li><li>Consumer: ConsumerId, ConsumerName, ConsumerGroupId, ConsumerGroupName, ConsumerGroupPath</li><li>ConsumerGroup group row: ConsumerGroupId, ConsumerGroupName, MemberCount, ConsumerGroupPath</li></ul><p>Starting from version 3.9.8, the ConsumerGroupId, ConsumerGroupName, and ConsumerGroupPath arrays in consumer rows correspond by index, indicating all current direct groups without filtering by IsPrimary. If no group is associated, [] is returned. In group rows, MemberCount indicates the deduplicated number of existing consumers that are not soft-deleted under the current node and its descendants, rather than the number of historically active consumers. If the count is known to be zero, ["0"] is returned; if unknown, [] is returned. The path comes from the current Kong CP directory. For multiple parent nodes, a deterministic display path is used. If metadata is missing, the name falls back to the ID, and the path is []. Earlier versions retain the original fields and omit ConsumerGroupPath.</p><p>For the User dimension, the end user ID is returned through UserId.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionList")]
        public AIGWLLMResourceDimension[] DimensionList{ get; set; }

        /// <summary>
        /// <p>End user ID. If the user is not identified, "Unknown" is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConsumerId", this.ConsumerId);
            this.SetParamSimple(map, prefix + "ConsumerName", this.ConsumerName);
            this.SetParamArrayObj(map, prefix + "ConsumerGroups.", this.ConsumerGroups);
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "ModelServiceName", this.ModelServiceName);
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "CacheReadInputTokens", this.CacheReadInputTokens);
            this.SetParamSimple(map, prefix + "OutputTokens", this.OutputTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamSimple(map, prefix + "RequestCount", this.RequestCount);
            this.SetParamSimple(map, prefix + "Cost", this.Cost);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamArrayObj(map, prefix + "DimensionList.", this.DimensionList);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

