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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class KongActiveHealthCheck : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Probe interval for active health check in seconds. 0 means disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyInterval")]
        public ulong? HealthyInterval{ get; set; }

        /// <summary>
        /// Proactive health check exception probe interval, unit: second. 0 indicates disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnHealthyInterval")]
        public ulong? UnHealthyInterval{ get; set; }

        /// <summary>
        /// Path used in GET HTTP request to run as a proactive health check probe. Default: "/".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpPath")]
        public string HttpPath{ get; set; }

        /// <summary>
        /// Timeout for GET HTTP requests, unit: seconds. Default 60.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public float? Timeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthyInterval", this.HealthyInterval);
            this.SetParamSimple(map, prefix + "UnHealthyInterval", this.UnHealthyInterval);
            this.SetParamSimple(map, prefix + "HttpPath", this.HttpPath);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
        }
    }
}

