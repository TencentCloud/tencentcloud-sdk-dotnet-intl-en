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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModelFreeTrialInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Recommended sequence. A smaller value indicates a higher position. If empty, the default model weight is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecommendWeight")]
        public long? RecommendWeight{ get; set; }

        /// <summary>
        /// Experience package capacity.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapacitySize")]
        public long? CapacitySize{ get; set; }

        /// <summary>
        /// Capacity unit. Value: token.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// Validity period in days (for example, 90 days). Being empty indicates no deadline.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidityDays")]
        public long? ValidityDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RecommendWeight", this.RecommendWeight);
            this.SetParamSimple(map, prefix + "CapacitySize", this.CapacitySize);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "ValidityDays", this.ValidityDays);
        }
    }
}

