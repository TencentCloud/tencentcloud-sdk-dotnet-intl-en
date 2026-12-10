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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class PaymentDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Date in YYYYMMDD format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTime")]
        public string DataTime{ get; set; }

        /// <summary>
        /// Mini program count with orders.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderMNPNum")]
        public long? OrderMNPNum{ get; set; }

        /// <summary>
        /// Total orders.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderNum")]
        public long? OrderNum{ get; set; }

        /// <summary>
        /// Paid orders.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderPaidNum")]
        public long? OrderPaidNum{ get; set; }

        /// <summary>
        /// Number of refund orders.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderRefundNum")]
        public long? OrderRefundNum{ get; set; }

        /// <summary>
        /// Total unpaid orders.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderUnpaidNum")]
        public long? OrderUnpaidNum{ get; set; }

        /// <summary>
        /// Number of ordering users (by OpenID).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderUserNum")]
        public long? OrderUserNum{ get; set; }

        /// <summary>
        /// Amount paid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaidAmount")]
        public string PaidAmount{ get; set; }

        /// <summary>
        /// Amount refunded.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefundAmount")]
        public string RefundAmount{ get; set; }

        /// <summary>
        /// Total amount.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAmount")]
        public string TotalAmount{ get; set; }

        /// <summary>
        /// Unpaid amount.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnpaidAmount")]
        public string UnpaidAmount{ get; set; }

        /// <summary>
        /// Data update timestamp.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataTime", this.DataTime);
            this.SetParamSimple(map, prefix + "OrderMNPNum", this.OrderMNPNum);
            this.SetParamSimple(map, prefix + "OrderNum", this.OrderNum);
            this.SetParamSimple(map, prefix + "OrderPaidNum", this.OrderPaidNum);
            this.SetParamSimple(map, prefix + "OrderRefundNum", this.OrderRefundNum);
            this.SetParamSimple(map, prefix + "OrderUnpaidNum", this.OrderUnpaidNum);
            this.SetParamSimple(map, prefix + "OrderUserNum", this.OrderUserNum);
            this.SetParamSimple(map, prefix + "PaidAmount", this.PaidAmount);
            this.SetParamSimple(map, prefix + "RefundAmount", this.RefundAmount);
            this.SetParamSimple(map, prefix + "TotalAmount", this.TotalAmount);
            this.SetParamSimple(map, prefix + "UnpaidAmount", this.UnpaidAmount);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

