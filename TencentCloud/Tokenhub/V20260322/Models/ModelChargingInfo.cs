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

    public class ModelChargingInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Billing type. Valid values: Uniform (unified billing), Tiered (tiered billing).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Billing item name. For tiered billing, it indicates the interval flag. For unified billing, it is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Billing scenario, used to distinguish billing for different features of the same product.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scenario")]
        public string Scenario{ get; set; }

        /// <summary>
        /// Billing entry list. The sequence is the frontend display order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargingItems")]
        public ModelChargingItem[] ChargingItems{ get; set; }

        /// <summary>
        /// Billing unit. Values: TOKEN, COUNT, CREDIT, PICTURE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeUnit")]
        public string ChargeUnit{ get; set; }

        /// <summary>
        /// Billing reference link.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reference")]
        public string Reference{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Scenario", this.Scenario);
            this.SetParamArrayObj(map, prefix + "ChargingItems.", this.ChargingItems);
            this.SetParamSimple(map, prefix + "ChargeUnit", this.ChargeUnit);
            this.SetParamSimple(map, prefix + "Reference", this.Reference);
        }
    }
}

