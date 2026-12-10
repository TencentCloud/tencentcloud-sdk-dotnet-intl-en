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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class InstanceConcurrencyConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether intelligent dynamic concurrency is enabled. If set to `FALSE`, static concurrency is used. If set to `''`, the multi-concurrency configuration is canceled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicEnabled")]
        public string DynamicEnabled{ get; set; }

        /// <summary>
        /// Maximum number of concurrent requests per instance. Value range: [1,100]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public ulong? MaxConcurrency{ get; set; }

        /// <summary>
        /// Safety isolation switch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIsolationEnabled")]
        public string InstanceIsolationEnabled{ get; set; }

        /// <summary>
        /// Session-Based or Request-Based. Choose one.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Dynamic concurrency parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixNodeConfig")]
        public MixNodeConfig[] MixNodeConfig{ get; set; }

        /// <summary>
        /// Session configuration parameters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfig")]
        public SessionConfig SessionConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DynamicEnabled", this.DynamicEnabled);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "InstanceIsolationEnabled", this.InstanceIsolationEnabled);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "MixNodeConfig.", this.MixNodeConfig);
            this.SetParamObj(map, prefix + "SessionConfig.", this.SessionConfig);
        }
    }
}

