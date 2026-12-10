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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class InferenceResourceConfigForModify : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Scaling method. Valid values: <li>Auto: Automatically adjusts the number of instances based on the request volume;</li><li>Manual: Manually sets a fixed number of instances.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScalingMode")]
        public string ScalingMode{ get; set; }

        /// <summary>
        /// <p>Auto scaling configuration for the inference service. Required when ScalingMode is Auto.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingConfig")]
        public InferenceAutoScalingConfig AutoScalingConfig{ get; set; }

        /// <summary>
        /// <p>Manual instance configuration for the inference service. Required when ScalingMode is Manual.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManualInstanceConfig")]
        public InferenceManualInstanceConfig ManualInstanceConfig{ get; set; }

        /// <summary>
        /// <p>Number of concurrent requests per instance. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public long? Concurrency{ get; set; }

        /// <summary>
        /// <p>Hardware resource configuration for the inference service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HardwareConfig")]
        public InferenceHardwareConfigForModify HardwareConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScalingMode", this.ScalingMode);
            this.SetParamObj(map, prefix + "AutoScalingConfig.", this.AutoScalingConfig);
            this.SetParamObj(map, prefix + "ManualInstanceConfig.", this.ManualInstanceConfig);
            this.SetParamSimple(map, prefix + "Concurrency", this.Concurrency);
            this.SetParamObj(map, prefix + "HardwareConfig.", this.HardwareConfig);
        }
    }
}

