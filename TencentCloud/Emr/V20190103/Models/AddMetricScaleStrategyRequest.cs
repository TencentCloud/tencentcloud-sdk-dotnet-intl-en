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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class AddMetricScaleStrategyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 1 indicates scaling by load rules. 2 indicates scaling by time rules. This parameter is required and should match the following rule policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyType")]
        public long? StrategyType{ get; set; }

        /// <summary>
        /// Load-based scale-out rules.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadAutoScaleStrategy")]
        public LoadAutoScaleStrategy LoadAutoScaleStrategy{ get; set; }

        /// <summary>
        /// Time-based scaling rule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeAutoScaleStrategy")]
        public TimeAutoScaleStrategy TimeAutoScaleStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StrategyType", this.StrategyType);
            this.SetParamObj(map, prefix + "LoadAutoScaleStrategy.", this.LoadAutoScaleStrategy);
            this.SetParamObj(map, prefix + "TimeAutoScaleStrategy.", this.TimeAutoScaleStrategy);
        }
    }
}

