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

    public class AIGWLLMQuotaFallbackTrigger : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Quota awareness threshold percentage (shared by RPM and TPM).</p><p>Value range: [0, 99].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThresholdPercent")]
        public long? ThresholdPercent{ get; set; }

        /// <summary>
        /// <p>Check dimension policy.</p><p>Enumeration values:</p><ul><li>AnyInsufficient: Triggered when either RPM or TPM is insufficient.</li><li>AllInsufficient: Triggered only when both RPM and TPM are insufficient.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckDimension")]
        public string CheckDimension{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ThresholdPercent", this.ThresholdPercent);
            this.SetParamSimple(map, prefix + "CheckDimension", this.CheckDimension);
        }
    }
}

