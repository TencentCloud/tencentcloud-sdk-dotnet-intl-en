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

    public class CustomGuardrailCapabilityLimits : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Maximum number of entries in the Header allowlist.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxHeaderAllowList")]
        public long? MaxHeaderAllowList{ get; set; }

        /// <summary>
        /// <p>Maximum number of keywords in a single direction.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxKeywordsPerDirection")]
        public long? MaxKeywordsPerDirection{ get; set; }

        /// <summary>
        /// <p>Maximum size of the Body for direct inline review, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InlineBodyBytes")]
        public long? InlineBodyBytes{ get; set; }

        /// <summary>
        /// <p>Maximum acceptable request Body size, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAcceptedBodyBytes")]
        public long? MaxAcceptedBodyBytes{ get; set; }

        /// <summary>
        /// <p>Default shard size for oversized request Body, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferChunkBytes")]
        public long? TransferChunkBytes{ get; set; }

        /// <summary>
        /// <p>Maximum shard size for oversized request Body, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTransferChunkBytes")]
        public long? MaxTransferChunkBytes{ get; set; }

        /// <summary>
        /// <p>Maximum number of shards for shard transfer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferTargetMaxChunks")]
        public long? TransferTargetMaxChunks{ get; set; }

        /// <summary>
        /// <p>Maximum Body size for standard response review, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResponseBodyBytes")]
        public long? MaxResponseBodyBytes{ get; set; }

        /// <summary>
        /// <p>Maximum size of a single streaming event, in bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStreamEventBytes")]
        public long? MaxStreamEventBytes{ get; set; }

        /// <summary>
        /// <p>Default concurrent slots for Stream Relay on a single data plane instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamRelayMaxConcurrentRequests")]
        public long? StreamRelayMaxConcurrentRequests{ get; set; }

        /// <summary>
        /// <p>Minimum review timeout, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinTimeoutMs")]
        public long? MinTimeoutMs{ get; set; }

        /// <summary>
        /// <p>Maximum review timeout, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTimeoutMs")]
        public long? MaxTimeoutMs{ get; set; }

        /// <summary>
        /// <p>Default review timeout, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultTimeoutMs")]
        public long? DefaultTimeoutMs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MaxHeaderAllowList", this.MaxHeaderAllowList);
            this.SetParamSimple(map, prefix + "MaxKeywordsPerDirection", this.MaxKeywordsPerDirection);
            this.SetParamSimple(map, prefix + "InlineBodyBytes", this.InlineBodyBytes);
            this.SetParamSimple(map, prefix + "MaxAcceptedBodyBytes", this.MaxAcceptedBodyBytes);
            this.SetParamSimple(map, prefix + "TransferChunkBytes", this.TransferChunkBytes);
            this.SetParamSimple(map, prefix + "MaxTransferChunkBytes", this.MaxTransferChunkBytes);
            this.SetParamSimple(map, prefix + "TransferTargetMaxChunks", this.TransferTargetMaxChunks);
            this.SetParamSimple(map, prefix + "MaxResponseBodyBytes", this.MaxResponseBodyBytes);
            this.SetParamSimple(map, prefix + "MaxStreamEventBytes", this.MaxStreamEventBytes);
            this.SetParamSimple(map, prefix + "StreamRelayMaxConcurrentRequests", this.StreamRelayMaxConcurrentRequests);
            this.SetParamSimple(map, prefix + "MinTimeoutMs", this.MinTimeoutMs);
            this.SetParamSimple(map, prefix + "MaxTimeoutMs", this.MaxTimeoutMs);
            this.SetParamSimple(map, prefix + "DefaultTimeoutMs", this.DefaultTimeoutMs);
        }
    }
}

