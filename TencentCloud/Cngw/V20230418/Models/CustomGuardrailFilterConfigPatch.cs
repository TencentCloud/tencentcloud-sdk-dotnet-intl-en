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

    public class CustomGuardrailFilterConfigPatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Streaming filter for the request direction: all (default at creation), streaming, or non_streaming. It is identified based on the streaming intent/protocol of the request. When it cannot be reliably determined, the request conservatively remains eligible for review. This field should not be relied upon for strong isolation.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestStreamMode")]
        public string RequestStreamMode{ get; set; }

        /// <summary>
        /// <p>Streaming filter for the response direction: all (default at creation), streaming, or non_streaming. Enabling output review and selecting streaming can be used for SSE response review. This field does not set the window size or chunking step.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseStreamMode")]
        public string ResponseStreamMode{ get; set; }

        /// <summary>
        /// <p>Keywords that trigger request review. A maximum of 64 items is allowed. Each item must be non-empty and can contain up to 128 characters. Default []. When empty, no keyword filtering is applied. When non-empty, review is triggered only when the conditions of KeywordMatchMode are met. This is not a local blocklist of prohibited words.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestKeywords")]
        public string[] RequestKeywords{ get; set; }

        /// <summary>
        /// <p>Keywords that trigger response review. A maximum of 64 items is allowed. Each item must be non-empty and can contain up to 128 characters. Default []. When empty, no keyword filtering is applied. Streaming review performs filtering by incremental review units, and does not mean waiting for the complete response before making a unified judgment.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseKeywords")]
        public string[] ResponseKeywords{ get; set; }

        /// <summary>
        /// <p>Keyword match mode: any means any keyword is matched (default at creation); all means all keywords are matched. Matching is performed by literal substring, not regular expressions.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeywordMatchMode")]
        public string KeywordMatchMode{ get; set; }

        /// <summary>
        /// <p>Whether keyword matching is case-sensitive. Default value at creation: false.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeywordCaseSensitive")]
        public bool? KeywordCaseSensitive{ get; set; }

        /// <summary>
        /// <p>Whether to enable review sampling. Default value at creation: false (no skipping based on the sampling rate). Sampling is applied together with direction, streaming, and keyword filtering. Enabling low-rate sampling means that content not selected by sampling will not be sent for review.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamplingEnabled")]
        public bool? SamplingEnabled{ get; set; }

        /// <summary>
        /// <p>Sampling ratio for request review. Value range: 0–1. Default value at creation: 1. Used when SamplingEnabled=true. 0 means no sampling, 1 means full sampling, and 0.1 means 10%. Do not enter the integer 10.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestSamplingRate")]
        public float? RequestSamplingRate{ get; set; }

        /// <summary>
        /// <p>Sampling ratio for response review. Value range: 0–1. Default value at creation: 1. Used when SamplingEnabled=true. The same sampling decision is maintained for the entire response stream of a request, rather than sampling each SSE network chunk independently.</p><p>If this field is omitted during modification, the original value is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseSamplingRate")]
        public float? ResponseSamplingRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RequestStreamMode", this.RequestStreamMode);
            this.SetParamSimple(map, prefix + "ResponseStreamMode", this.ResponseStreamMode);
            this.SetParamArraySimple(map, prefix + "RequestKeywords.", this.RequestKeywords);
            this.SetParamArraySimple(map, prefix + "ResponseKeywords.", this.ResponseKeywords);
            this.SetParamSimple(map, prefix + "KeywordMatchMode", this.KeywordMatchMode);
            this.SetParamSimple(map, prefix + "KeywordCaseSensitive", this.KeywordCaseSensitive);
            this.SetParamSimple(map, prefix + "SamplingEnabled", this.SamplingEnabled);
            this.SetParamSimple(map, prefix + "RequestSamplingRate", this.RequestSamplingRate);
            this.SetParamSimple(map, prefix + "ResponseSamplingRate", this.ResponseSamplingRate);
        }
    }
}

