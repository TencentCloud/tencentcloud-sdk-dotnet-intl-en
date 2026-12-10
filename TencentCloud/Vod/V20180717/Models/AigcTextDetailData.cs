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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AigcTextDetailData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Request start time (RFC3339)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// <p>Gateway layer request ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqId")]
        public string ReqId{ get; set; }

        /// <summary>
        /// <p>Dialogue ID returned by the backend model</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatId")]
        public string ChatId{ get; set; }

        /// <summary>
        /// <p>HTTP status code returned to the client</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCode")]
        public ulong? StatusCode{ get; set; }

        /// <summary>
        /// <p>Model name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>Application ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>Masked api_key: first 8 characters + **** (returned without modification if length ≤ 8)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKey")]
        public string ApiKey{ get; set; }

        /// <summary>
        /// <p>Whether to return in streaming mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stream")]
        public bool? Stream{ get; set; }

        /// <summary>
        /// <p>Input token count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public long? InputTokens{ get; set; }

        /// <summary>
        /// <p>Output token count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokens")]
        public long? OutputTokens{ get; set; }

        /// <summary>
        /// <p>Number of tokens for cache hits in prompt cache</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheInputTokens")]
        public long? CacheInputTokens{ get; set; }

        /// <summary>
        /// <p>Total token count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }

        /// <summary>
        /// <p>tokens per second in the generation stage</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPS")]
        public float? TPS{ get; set; }

        /// <summary>
        /// <p>Time To First Token</p><p>Unit: second</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTFT")]
        public float? TTFT{ get; set; }

        /// <summary>
        /// <p>End-to-end total time</p><p>Unit: seconds</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public float? Total{ get; set; }

        /// <summary>
        /// <p>Entry protocol: completions / responses / anthropic</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiType")]
        public string ApiType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "ReqId", this.ReqId);
            this.SetParamSimple(map, prefix + "ChatId", this.ChatId);
            this.SetParamSimple(map, prefix + "StatusCode", this.StatusCode);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "ApiKey", this.ApiKey);
            this.SetParamSimple(map, prefix + "Stream", this.Stream);
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "OutputTokens", this.OutputTokens);
            this.SetParamSimple(map, prefix + "CacheInputTokens", this.CacheInputTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamSimple(map, prefix + "TPS", this.TPS);
            this.SetParamSimple(map, prefix + "TTFT", this.TTFT);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "ApiType", this.ApiType);
        }
    }
}

