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

    public class AIGWLogConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether to enable request payload logging.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRequestLogPayloads")]
        public bool? EnableRequestLogPayloads{ get; set; }

        /// <summary>
        /// <p>Whether to enable response payload logging.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableResponseLogPayloads")]
        public bool? EnableResponseLogPayloads{ get; set; }

        /// <summary>
        /// <p>Maximum bytes of the request body to be logged.</p><p>Value range: [512, 1048576].</p><p>It is required when EnableRequestLogPayloads is set to true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestLogPayloadMaxSize")]
        public long? RequestLogPayloadMaxSize{ get; set; }

        /// <summary>
        /// <p>Maximum bytes of the response body to be logged.</p><p>Value range: [512, 1048576].</p><p>It is required when EnableResponseLogPayloads is set to true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseLogPayloadMaxSize")]
        public long? ResponseLogPayloadMaxSize{ get; set; }

        /// <summary>
        /// <p>Request payload access log output mode.</p><p>Valid values:</p><ul><li>raw: The body in the access log records the original client request.</li><li>processed: The body in the access log records the OpenAI-compatible content after AI gateway protocol adaptation, rewriting, and normalization.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestLogPayloadMode")]
        public string RequestLogPayloadMode{ get; set; }

        /// <summary>
        /// <p>Upstream original payload access log output mode.</p><p>Valid values:</p><ul><li>raw: The body in the access log records the original upstream response from the client.</li><li>processed: The body in the access log records the OpenAI-compatible content after AI gateway protocol adaptation, rewriting, and normalization.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseLogPayloadMode")]
        public string ResponseLogPayloadMode{ get; set; }

        /// <summary>
        /// <p>Request Body size truncation policy.</p><p>Valid values:</p><ul><li>Bounded: Truncate the size.</li><li>UnBounded: Do not truncate the size.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestLogPayloadTruncationPolicy")]
        public string RequestLogPayloadTruncationPolicy{ get; set; }

        /// <summary>
        /// <p>Response Body size truncation policy.</p><p>Valid values:</p><ul><li>Bounded: Truncate the size.</li><li>UnBounded: Do not truncate the size.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseLogPayloadTruncationPolicy")]
        public string ResponseLogPayloadTruncationPolicy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnableRequestLogPayloads", this.EnableRequestLogPayloads);
            this.SetParamSimple(map, prefix + "EnableResponseLogPayloads", this.EnableResponseLogPayloads);
            this.SetParamSimple(map, prefix + "RequestLogPayloadMaxSize", this.RequestLogPayloadMaxSize);
            this.SetParamSimple(map, prefix + "ResponseLogPayloadMaxSize", this.ResponseLogPayloadMaxSize);
            this.SetParamSimple(map, prefix + "RequestLogPayloadMode", this.RequestLogPayloadMode);
            this.SetParamSimple(map, prefix + "ResponseLogPayloadMode", this.ResponseLogPayloadMode);
            this.SetParamSimple(map, prefix + "RequestLogPayloadTruncationPolicy", this.RequestLogPayloadTruncationPolicy);
            this.SetParamSimple(map, prefix + "ResponseLogPayloadTruncationPolicy", this.ResponseLogPayloadTruncationPolicy);
        }
    }
}

