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

    public class LogAnalysisDeliveryCategory : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Product name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>Log category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCategory")]
        public string LogCategory{ get; set; }

        /// <summary>
        /// <p>Category-level shipping switch. 0: Disabled; 1: Enabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public long? Switch{ get; set; }

        /// <summary>
        /// <p>Category-level aggregation shipping status. Read-only field, ignored when writing. 0: Not configured; 1: Normal; 2: Abnormal; 4: Disabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryStatus")]
        public long? DeliveryStatus{ get; set; }

        /// <summary>
        /// <p>All shipping rule groups under this category. The request is the complete set: Rule groups that exist in the database but are not submitted this time will be deleted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleGroups")]
        public LogAnalysisDeliveryRuleGroup[] RuleGroups{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "LogCategory", this.LogCategory);
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "DeliveryStatus", this.DeliveryStatus);
            this.SetParamArrayObj(map, prefix + "RuleGroups.", this.RuleGroups);
        }
    }
}

