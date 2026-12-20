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

    public class SubPackageBalance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Exclusive limit. Measurement units are as follows:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is enterprise-auto, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveQuota")]
        public string ExclusiveQuota{ get; set; }

        /// <summary>
        /// <p>Used amount of the dedicated limit. The measurement units are as follows:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is lite, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveUsed")]
        public string ExclusiveUsed{ get; set; }

        /// <summary>
        /// <p>Remaining exclusive quota. Units are as follows:</p><ul><li>For the Professional package type, the unit is points;</li><li>For the Light package type, the unit is tokens.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveRemain")]
        public string ExclusiveRemain{ get; set; }

        /// <summary>
        /// <p>Shared quota limit. -1 means unlimited. Measurement units are as follows:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is enterprise-auto, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedQuota")]
        public string SharedQuota{ get; set; }

        /// <summary>
        /// <p>Used amount of the shared quota. The measurement units are as follows:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is lite, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedUsed")]
        public string SharedUsed{ get; set; }

        /// <summary>
        /// <p>Remaining shared quota. Units are as follows:</p><ul><li>For the Professional package type, the unit is points;</li><li>For the Light package type, the unit is tokens.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedRemain")]
        public string SharedRemain{ get; set; }

        /// <summary>
        /// <p>Total used capacity in the current cycle: exclusive_used + shared_used + overflow_used</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalUsed")]
        public string TotalUsed{ get; set; }

        /// <summary>
        /// <p>API Key quota package status. Value: 0 (normal), 1 (exhausted).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExclusiveQuota", this.ExclusiveQuota);
            this.SetParamSimple(map, prefix + "ExclusiveUsed", this.ExclusiveUsed);
            this.SetParamSimple(map, prefix + "ExclusiveRemain", this.ExclusiveRemain);
            this.SetParamSimple(map, prefix + "SharedQuota", this.SharedQuota);
            this.SetParamSimple(map, prefix + "SharedUsed", this.SharedUsed);
            this.SetParamSimple(map, prefix + "SharedRemain", this.SharedRemain);
            this.SetParamSimple(map, prefix + "TotalUsed", this.TotalUsed);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

