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

    public class AIGWHealthCheckSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Health check type.</p><p>Valid values:</p><ul><li>MCP: Standard MCP.</li><li>HTTP: HTTP.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckType")]
        public string HealthCheckType{ get; set; }

        /// <summary>
        /// <p>Health check interval.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckIntervalSecond")]
        public ulong? HealthCheckIntervalSecond{ get; set; }

        /// <summary>
        /// <p>Health check timeout period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckTimeout")]
        public ulong? HealthCheckTimeout{ get; set; }

        /// <summary>
        /// <p>Failure threshold for health checks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckFailThreshold")]
        public ulong? HealthCheckFailThreshold{ get; set; }

        /// <summary>
        /// <p>Recovery threshold for health checks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckRecoverThreshold")]
        public ulong? HealthCheckRecoverThreshold{ get; set; }

        /// <summary>
        /// <p>Health check path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPath")]
        public string HealthCheckPath{ get; set; }

        /// <summary>
        /// <p>Health check method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckMethod")]
        public string HealthCheckMethod{ get; set; }

        /// <summary>
        /// <p>Custom status code range for health checks. Format of each item: ^\d{3}-\d{3}$. 200 ≤ start ≤ end ≤ 599. Up to 10 items.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyHttpStatusRanges")]
        public string[] HealthyHttpStatusRanges{ get; set; }

        /// <summary>
        /// <p>Custom status code array for health checks. 200 ≤ code ≤ 599. Up to 20 items.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyHttpStatuses")]
        public long?[] HealthyHttpStatuses{ get; set; }

        /// <summary>
        /// <p>Status code mode.</p><p>Enumeration values:</p><ul><li>default: Built-in default determination (2xx). Non-empty sets are not accepted.</li><li>custom: Custom set. An empty set means no match. If not passed, the existing value is retained.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyStatusMode")]
        public string HealthyStatusMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthCheckType", this.HealthCheckType);
            this.SetParamSimple(map, prefix + "HealthCheckIntervalSecond", this.HealthCheckIntervalSecond);
            this.SetParamSimple(map, prefix + "HealthCheckTimeout", this.HealthCheckTimeout);
            this.SetParamSimple(map, prefix + "HealthCheckFailThreshold", this.HealthCheckFailThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckRecoverThreshold", this.HealthCheckRecoverThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckPath", this.HealthCheckPath);
            this.SetParamSimple(map, prefix + "HealthCheckMethod", this.HealthCheckMethod);
            this.SetParamArraySimple(map, prefix + "HealthyHttpStatusRanges.", this.HealthyHttpStatusRanges);
            this.SetParamArraySimple(map, prefix + "HealthyHttpStatuses.", this.HealthyHttpStatuses);
            this.SetParamSimple(map, prefix + "HealthyStatusMode", this.HealthyStatusMode);
        }
    }
}

