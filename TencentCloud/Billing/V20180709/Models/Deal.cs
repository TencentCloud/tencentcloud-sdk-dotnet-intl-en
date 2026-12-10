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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class Deal : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Order ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// The status of the order. 1: unpaid; 2: paid; 3: shipping; 4: shipped; 5: shipment failed; 6: refunded; 7: closed case; 8: order expired; 9: order invalidated; 10: product invalidated; 11: third-party payment refused; 12: payment in process
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Payer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payer")]
        public string Payer{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Creator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// Actual payment amount (pent)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealTotalCost")]
        public long? RealTotalCost{ get; set; }

        /// <summary>
        /// Voucher offset amount (pent)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherDecline")]
        public long? VoucherDecline{ get; set; }

        /// <summary>
        /// Project ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// Product category ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GoodsCategoryId")]
        public long? GoodsCategoryId{ get; set; }

        /// <summary>
        /// Product details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductInfo")]
        public ProductInfo[] ProductInfo{ get; set; }

        /// <summary>
        /// Duration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public float? TimeSpan{ get; set; }

        /// <summary>
        /// Time unit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// Currency unit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// Discount rate
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public float? Policy{ get; set; }

        /// <summary>
        /// Unit price (cents)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public float? Price{ get; set; }

        /// <summary>
        /// Original price (cents)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public float? TotalCost{ get; set; }

        /// <summary>
        /// Product code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// Subproduct code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// Large order number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigDealId")]
        public string BigDealId{ get; set; }

        /// <summary>
        /// Refund formula.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Formula")]
        public string Formula{ get; set; }

        /// <summary>
        /// Refund involves order information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefReturnDeals")]
        public string RefReturnDeals{ get; set; }

        /// <summary>
        /// Billing mode: `prePay` (prepaid), `postPay` (pay-as-you-go), `riPay` (reserved instance)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// Transaction type
        /// Modify network mode adjust bandwidth mode.
        /// Adjust bandwidth size.
        /// Refund: refund.
        /// downgrade.
        /// upgrade configuration.
        /// renew.
        /// purchase.
        /// preMoveOut yearly/monthly subscription resource migration out.
        /// preMoveIn specifies the yearly/monthly subscription resources to migrate.
        /// preToPost specifies the prepaid to postpaid conversion.
        /// postMoveOut specifies the pay-as-you-go resources to be migrated out.
        /// postMoveIn specifies the pay-as-you-go resources for inbound migration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Product code chinese name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Sub-Product code chinese name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductName")]
        public string SubProductName{ get; set; }

        /// <summary>
        /// The resource ID corresponding to the order. If the query parameter `Limit` exceeds 200, null will be returned.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string[] ResourceId{ get; set; }

        /// <summary>
        /// Availability zone Id corresponding to the order
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneCode")]
        public string ZoneCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Payer", this.Payer);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "RealTotalCost", this.RealTotalCost);
            this.SetParamSimple(map, prefix + "VoucherDecline", this.VoucherDecline);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "GoodsCategoryId", this.GoodsCategoryId);
            this.SetParamArrayObj(map, prefix + "ProductInfo.", this.ProductInfo);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "Policy", this.Policy);
            this.SetParamSimple(map, prefix + "Price", this.Price);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "BigDealId", this.BigDealId);
            this.SetParamSimple(map, prefix + "Formula", this.Formula);
            this.SetParamSimple(map, prefix + "RefReturnDeals", this.RefReturnDeals);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "SubProductName", this.SubProductName);
            this.SetParamArraySimple(map, prefix + "ResourceId.", this.ResourceId);
            this.SetParamSimple(map, prefix + "ZoneCode", this.ZoneCode);
        }
    }
}

