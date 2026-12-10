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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyRuleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule type
        /// Enumeration values:
        /// Dimension: dimension-level rule
        /// category: Subitem-level rule
        /// Severity: severity-level rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// Dimension ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionId")]
        public string DimensionId{ get; set; }

        /// <summary>
        /// Sub-item ID, category, and severity level are required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public string CategoryId{ get; set; }

        /// <summary>
        /// severity level. Required.
        /// Enumeration values:
        /// critical: severe
        /// High: high risk
        /// Medium: medium-risk
        /// low: low-risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }

        /// <summary>
        /// Deduction limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDeductScore")]
        public long? MaxDeductScore{ get; set; }

        /// <summary>
        /// Points deducted per time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductPerItem")]
        public long? DeductPerItem{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "DimensionId", this.DimensionId);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
            this.SetParamSimple(map, prefix + "MaxDeductScore", this.MaxDeductScore);
            this.SetParamSimple(map, prefix + "DeductPerItem", this.DeductPerItem);
        }
    }
}

