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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class ItemPrice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Original price of the total prepaid fees, used in prepaid mode, in the unit of CNY.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalPrice")]
        public float? OriginalPrice{ get; set; }

        /// <summary>
        /// Discounted price of the total prepaid fees, used in prepaid mode, in the unit of CNY.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountPrice")]
        public float? DiscountPrice{ get; set; }

        /// <summary>
        /// Discount, such as 20.0 representing 80% off.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Discount")]
        public float? Discount{ get; set; }

        /// <summary>
        /// Original price of the total subsequent fees, used in postpaid mode, in the unit of CNY.
        /// 
        /// If other time range items are returned, such as UnitPriceSecondStep, this item represents the time range of (0, 96) hours; if no other time range items are returned, this item represents the full time range, that is, (0, ∞) hours.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPrice")]
        public float? UnitPrice{ get; set; }

        /// <summary>
        /// Discounted price of the total subsequent fees, used in postpaid mode, in the unit of CNY.
        /// 
        /// If other time range items are returned, such as DiscountUnitPriceSecondStep, this item represents the time range of (0, 96) hours; if no other time range items are returned, this item represents the full time range, that is, (0, ∞) hours.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountUnitPrice")]
        public float? DiscountUnitPrice{ get; set; }

        /// <summary>
        /// Subsequent billing unit, used in postpaid mode. Valid values:
        /// 
        /// HOUR: indicates that the billing unit is calculated on an hourly basis. Currently, the scenarios involving this billing unit include: instances billed by hour (POSTPAID_BY_HOUR) and bandwidth billed by hour (BANDWIDTH_POSTPAID_BY_HOUR):
        /// GB: indicates that the billing unit is calculated on a per-GB basis. Currently, the scenario involving this billing unit is: traffic billed by hour (TRAFFIC_POSTPAID_BY_HOUR).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeUnit")]
        public string ChargeUnit{ get; set; }

        /// <summary>
        /// Discounted price of the total subsequent fees, used in postpaid mode, in the unit of CNY.
        /// 
        /// If other time range items are returned, such as UnitPriceDiscount
        /// float, this item represents the time range of (0, 96) hours; if no other time range items are returned, this item represents the full time range, that is, (0, ∞) hours.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPriceDiscount")]
        public float? UnitPriceDiscount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OriginalPrice", this.OriginalPrice);
            this.SetParamSimple(map, prefix + "DiscountPrice", this.DiscountPrice);
            this.SetParamSimple(map, prefix + "Discount", this.Discount);
            this.SetParamSimple(map, prefix + "UnitPrice", this.UnitPrice);
            this.SetParamSimple(map, prefix + "DiscountUnitPrice", this.DiscountUnitPrice);
            this.SetParamSimple(map, prefix + "ChargeUnit", this.ChargeUnit);
            this.SetParamSimple(map, prefix + "UnitPriceDiscount", this.UnitPriceDiscount);
        }
    }
}

